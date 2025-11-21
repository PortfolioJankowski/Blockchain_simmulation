# Dokumentacja Mechanizmu Blockchain i Komunikacji Sieciowej (P2P)

Ten dokument wyjaśnia architekturę i logikę działania prostej implementacji blockchain oraz sieci peer-to-peer (P2P) do jego obsługi. Kod źródłowy znajduje się w projektach `BuildingBlocks` i `Node.Server`.

## 1. Podstawy Blockchaina: Bloki i Łańcuch

Fundamentem każdej sieci blockchain jest łańcuch bloków – rozproszona, niezmienna baza danych (rejestr).

### 1.1. Blok (`BuildingBlocks/Model/Block.cs`)

**Blok** to podstawowa struktura danych, która przechowuje informacje. W tej implementacji każdy blok składa się z:
-   `Data`: Dowolne dane transakcyjne w formie tablicy bajtów.
-   `Timestamp`: Czas utworzenia bloku.
-   `PreviousHash`: **Kluczowy element!** Jest to skrót (hash) poprzedniego bloku w łańcuchu. To właśnie to pole łączy bloki ze sobą, tworząc łańcuch.
-   `Hash`: Unikalny identyfikator (skrót) bieżącego bloku, wygenerowany na podstawie jego zawartości (`Data`, `Timestamp`, `PreviousHash` oraz `Nonce`).
-   `Nonce`: ("Number only used once") - specjalna liczba używana w procesie "kopania" bloku (patrz: Proof-of-Work).

### 1.2. Hash i Niezmienność (`BuildingBlocks/Extensions/BlockExtensions.cs`)

Hash jest kryptograficznym odciskiem palca bloku. Funkcja `GenerateHash()` tworzy skrót SHA-512 na podstawie wszystkich kluczowych pól bloku.

> **Dlaczego to jest ważne?** Zmiana nawet jednego bajta w danych bloku (np. w `Data` lub `Timestamp`) spowoduje wygenerowanie **zupełnie innego hasha**.

To prowadzi do kluczowej cechy blockchaina – **niezmienności**. Rozważmy łańcuch `A -> B -> C`.
- Blok `C` przechowuje hash bloku `B`.
- Blok `B` przechowuje hash bloku `A`.

Jeśli ktoś spróbuje zmienić dane w bloku `A`, jego hash również się zmieni. To zrywa łańcuch, ponieważ nowy hash bloku `A` nie będzie już pasował do wartości `PreviousHash` zapisanej w bloku `B`. Aby oszustwo się udało, atakujący musiałby przeliczyć (ponownie "wykopać") hash dla bloku `A` **oraz wszystkich kolejnych bloków** (`B`, `C`, itd.), co jest obliczeniowo bardzo kosztowne.

### 1.3. Mechanizm Proof-of-Work (Dowód Pracy)

Aby dodatkowo zabezpieczyć sieć i kontrolować tempo dodawania nowych bloków, stosuje się **Proof-of-Work (PoW)**.

- **Cel**: Uczynienie procesu tworzenia nowego bloku trudnym i czasochłonnym.
- **Implementacja**: Funkcja `MineHash()` w `BlockExtensions.cs`.

Proces "kopania" (`mining`) wygląda następująco:
1.  Sieć ustala pewien **poziom trudności** (`Difficulty`), np. "znajdź hash, który zaczyna się od dwóch zer (`00-00`)".
2.  Węzeł, który chce dodać blok, wchodzi w pętlę:
    a. Zwiększa wartość pola `Nonce` o 1.
    b. Generuje nowy `Hash` dla bloku z nową wartością `Nonce`.
    c. Sprawdza, czy hash spełnia warunek trudności.
3.  Pętla powtarza się tysiące lub miliony razy, aż w końcu zostanie znaleziony "szczęśliwy" `Nonce`, który da pożądany hash.

Ten proces jest trudny do wykonania, ale **bardzo łatwy do zweryfikowania**. Każdy węzeł w sieci może błyskawicznie sprawdzić (`IsHashValid()`), czy podany hash faktycznie odpowiada zawartości bloku i spełnia poziom trudności.

### 1.4. Łańcuch Bloków (`BuildingBlocks/Model/BlockChain.cs`)

Klasa `BlockChain` zarządza kolekcją bloków.
-   Przechowuje listę bloków (`_items`).
-   Przechowuje `Difficulty` dla całej sieci.
-   Podczas tworzenia, generuje **blok genezy** (pierwszy blok w łańcuchu), który jest natychmiast kopany.
-   Metoda `Add()` dodaje nowy blok, automatycznie ustawiając jego `PreviousHash` na hash ostatniego bloku w łańcuchu i uruchamiając proces kopania (`MineHash`).

---

## 2. Architektura Węzła P2P (`Node.cs` i `Node.MessageHandler.cs`)

Węzeł (`Node`) to program, który uczestniczy w sieci, przechowuje kopię łańcucha bloków i komunikuje się z innymi węzłami (peerami).

### 2.1. Główne Komponenty Węzła (`Node.cs`)

-   `LocalChain`: Lokalna kopia blockchaina.
-   `ActivePeerConnections`: Słownik przechowujący aktywne połączenia WebSocket z innymi peerami.
-   `ConnectToPeer()`: Metoda pozwalająca węzłowi na aktywne łączenie się z innym peerem po podaniu jego adresu URI. Po nawiązaniu połączenia rozpoczyna nasłuchiwanie (`ReceiveLoop`).
-   `HandleIncomingConnection()`: Metoda serwerowa. Uruchamia się, gdy inny peer łączy się **do nas**. Akceptuje połączenie i również rozpoczyna nasłuchiwanie.
-   `ReceiveLoop()`: Niezwykle ważna pętla, która asynchronicznie czeka na wiadomości od danego peera. Gdy wiadomość nadejdzie, jest dekodowana i przekazywana do `HandleIncomingMessage()`. Zarządza też zamknięciem połączenia.

### 2.2. Protokół Komunikacji i Obsługa Wiadomości (`Node.MessageHandler.cs`)

Logika komunikacji jest zorganizowana w `partial class Node` i opiera się na prostym protokole zdefiniowanym przez `MessageType`.

Oto cykl życia wiadomości:
1.  `ReceiveLoop()` odbiera tekstową wiadomość JSON.
2.  `HandleIncomingMessage()` deserializuje ją do obiektu `P2PMessage`.
3.  Na podstawie pola `Type` wiadomości podejmowana jest odpowiednia akcja:

    -   `QUERY_PEERS`: Peer pyta: "Kogo znasz?".
        -   **Odpowiedź**: Wysyłamy mu listę adresów URI wszystkich naszych aktywnych połączeń (oprócz niego samego).
    
    -   `RESPONSE_PEERS`: Peer odpowiada: "Oto lista peerów, których znam".
        -   **Akcja**: Iterujemy po otrzymanej liście. Jeśli znajdziemy adres, z którym jeszcze nie jesteśmy połączeni, próbujemy nawiązać połączenie (`ConnectToPeer`). **Tak działa mechanizm odkrywania sieci (peer discovery).**

    -   `QUERY_LATEST`: Peer pyta: "Jaki jest twój ostatni blok?".
        -   **Odpowiedź**: Wysyłamy mu nasz najnowszy blok (`LocalChain.Items.Last()`) w wiadomości `RESPONSE_BLOCK`.

    -   `QUERY_CHAIN`: Peer pyta: "Jaki jest twój cały łańcuch?".
        -   **Odpowiedź**: Wysyłamy mu cały nasz obiekt `LocalChain` w wiadomości `RESPONSE_CHAIN`.

    -   `RESPONSE_BLOCK`: Otrzymaliśmy od peera pojedynczy blok. Może to być odpowiedź na nasze `QUERY_LATEST` lub peer rozgłasza nowo wykopany blok.
        -   **Akcja**: Próbujemy dodać blok do naszego `LocalChain` (`TryAddBlock`).
            -   **Sukces**: Blok pasuje do naszego łańcucha. Rozgłaszamy go (`BroadcastNewBlock`) do **wszystkich innych** peerów, aby informacja rozeszła się po sieci.
            -   **Porażka**: Blok nie pasuje (prawdopodobnie jego `PreviousHash` nie zgadza się z hashem naszego ostatniego bloku). Oznacza to, że nasz łańcuch jest nieaktualny. **Wysyłamy `QUERY_CHAIN`** do peera, który wysłał nam ten blok, aby pobrać jego, prawdopodobnie dłuższą, wersję łańcucha.

    -   `RESPONSE_CHAIN`: Otrzymaliśmy od peera cały łańcuch bloków.
        -   **Akcja**: Uruchamiamy mechanizm konsensusu `ResolveConflicts()`.

---

## 3. Komunikacja przez WebSockets: Warstwa Transportowa

Technologia WebSocket została wybrana jako warstwa transportowa dla komunikacji P2P ze względu na jej zdolność do utrzymywania stałych, dwukierunkowych połączeń między klientem a serwerem, co jest idealne dla sieci peer-to-peer.

### 3.1. Zarządzanie Połączeniami
Wszystkie aktywne połączenia są przechowywane i zarządzane w klasie `Node`.
- **Struktura danych**: Sercem zarządzania połączeniami jest pole `ActivePeerConnections`. Jest to `ConcurrentDictionary<string, PeerConnection>`, które mapuje unikalny identyfikator połączenia na obiekt `PeerConnection`.
  - Użycie `ConcurrentDictionary` jest kluczowe dla bezpieczeństwa wątkowego, ponieważ operacje na połączeniach (dodawanie, usuwanie) mogą dziać się równolegle z różnych zadań asynchronicznych.
- **Obiekt `PeerConnection`**: Jest to prosta klasa-opakowanie, która przechowuje referencję do obiektu `WebSocket` oraz oryginalny `Uri` peera, co ułatwia identyfikację i zarządzanie.

### 3.2. Nawiązywanie Połączeń
Węzeł może zarówno inicjować połączenia, jak i je akceptować.
- **Połączenia Wychodzące (`ConnectToPeer`)**:
  1. Węzeł tworzy instancję `ClientWebSocket`.
  2. Wywołuje `ConnectAsync()`, podając adres URI peera docelowego (np. `ws://localhost:5001/ws`).
  3. Po pomyślnym połączeniu, tworzy obiekt `PeerConnection`, dodaje go do słownika `ActivePeerConnections` (używając URI jako klucza) i uruchamia dla niego dedykowaną pętlę nasłuchującą `ReceiveLoop`.
- **Połączenia Przychodzące (`HandleIncomingConnection`)**:
  1. Serwer ASP.NET Core (w `Node.Server`) nasłuchuje na zdefiniowanym punkcie końcowym (np. `/ws`). Gdy nowy klient się łączy, serwer akceptuje połączenie WebSocket.
  2. Obiekt `WebSocket` dla tego połączenia jest przekazywany do metody `HandleIncomingConnection`.
  3. Metoda tworzy obiekt `PeerConnection`, dodaje go do `ActivePeerConnections` (używając wygenerowanego `Guid` jako klucza, ponieważ nie znamy URI nasłuchującego klienta) i również uruchamia dla niego `ReceiveLoop`.
  4. Co ważne, po zaakceptowaniu połączenia, nasz węzeł natychmiast wysyła do nowego peera `QUERY_LATEST` i `QUERY_PEERS`, aby rozpocząć proces synchronizacji i odkrywania dalszej części sieci.

### 3.3. Cykl Życia Komunikacji
- **Nasłuchiwanie (`ReceiveLoop`)**: Dla każdego aktywnego połączenia w tle działa dedykowane zadanie `ReceiveLoop`. Jest to w praktyce nieskończona pętla (`while (webSocket.State == WebSocketState.Open)`), która asynchronicznie oczekuje na dane za pomocą `ReceiveAsync`. Gdy dane nadejdą, są przetwarzane i przekazywane do `HandleIncomingMessage`.
- **Rozłączanie**: Jeśli połączenie zostanie zamknięte przez którąkolwiek ze stron lub wystąpi błąd, `ReceiveAsync` zgłosi wyjątek lub zwróci status zamknięcia. Pętla `ReceiveLoop` zostaje przerwana, a w bloku `finally` następuje kluczowa operacja: połączenie jest usuwane ze słownika `ActivePeerConnections`. Zapewnia to porządek i zapobiega próbom wysyłania danych do nieaktywnych peerów.

### 3.4. Wysyłanie Wiadomości
- **Wiadomość do jednego peera (`SendMessage`)**: Ta metoda serializuje obiekt `P2PMessage` do formatu JSON, konwertuje go na bajty i wysyła przez podany obiekt `WebSocket` za pomocą `SendAsync`.
- **Rozgłaszanie do wszystkich (`BroadcastNewBlock`)**: Ta metoda demonstruje siłę sieci P2P. Iteruje ona po wszystkich wartościach w słowniku `ActivePeerConnections` i wywołuje `SendMessage` dla każdego aktywnego połączenia. W ten sposób nowa informacja (np. świeżo wykopany blok) jest błyskawicznie propagowana po całej sieci.


---

## 4. Konsensus: Zasada Najdłuższego Łańcucha (`ResolveConflicts()`)

W zdecentralizowanej sieci może dojść do sytuacji, w której dwa węzły niemal jednocześnie wykopią nowy blok, tworząc tymczasowe "rozwidlenie" (fork) łańcucha. Która wersja jest prawdziwa?

Odpowiedzią jest **zasada najdłuższego łańcucha**, zaimplementowana w `ResolveConflicts()`:
1.  Gdy węzeł otrzymuje łańcuch od innego peera, najpierw sprawdza, czy jest on poprawny (`receivedChain.IsValid()`), czyli czy wszystkie hashe i powiązania między blokami się zgadzają.
2.  Jeśli łańcuch jest poprawny, porównuje jego długość (`Count`) ze swoim lokalnym łańcuchem.
3.  **Jeśli otrzymany łańcuch jest dłuższy, węzeł odrzuca swoją krótszą wersję i zastępuje ją tą dłuższą.**

> **Dlaczego to działa?** Dłuższy łańcuch reprezentuje większą skumulowaną pracę (Proof-of-Work). Sieć naturalnie dąży do konsensusu, ponieważ węzły zawsze będą preferować wersję historii, w której stworzenie włożono więcej wysiłku obliczeniowego, a krótsze, porzucone gałęzie "obumierają". To gwarantuje, że po pewnym czasie wszystkie uczciwe węzły w sieci będą miały identyczną kopię rejestru.
