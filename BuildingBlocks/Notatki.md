### Co to jest Nonce w Bloku?
Nonce (Number used once) to unikalna wartość liczbową, która jest używana tylko raz w kontekście kryptografii i 
bezpieczeństwa informacji. W kontekście blockchaina i kryptowalut, nonce jest często używany w procesie 
wydobywania (miningu) bloków.

#####Proces wygląda tak:
1. Tworzysz blok z danymi, poprzednim hashem i timestampem.
2. Obliczasz hash bloku.
3.Jeśli hash nie spełnia warunku trudności (np. nie zaczyna się od “0000”),
 → zwiększasz Nonce o 1.
4. Obliczasz hash ponownie.
5. Powtarzasz, aż znajdziesz poprawny hash.

To właśnie jest „kopanie”.


### Dlaczego blockchain potrzebuje poziomu trudności?
Poziom trudności w blockchainie jest kluczowym elementem mechanizmu konsensusu Proof of Work (PoW). 
Jego główne cele to:
1. **Regulacja czasu bloków**: Utrzymanie stałego czasu generowania nowych bloków (np. co 10 minut w Bitcoinie) 
   poprzez dostosowywanie trudności w zależności od mocy obliczeniowej sieci.
2. **Zabezpieczenie sieci**: Utrudnienie ataków typu 51%, gdzie złośliwy aktor mógłby przejąć kontrolę nad siecią,
   manipulując blokami.
3. **Stabilizacja ekonomiczna**: Zapewnienie stabilności nagród za wydobycie poprzez kontrolowanie tempa 
   tworzenia nowych monet.
4. **Zachęcanie do decentralizacji**: Utrudnienie wydobycia dla pojedynczych podmiotów, co promuje 
   udział wielu uczestników w sieci.


### Jak działa mechanizm Proof of Work (PoW)?
Mechanizm Proof of Work (PoW) to metoda konsensusu używana w wielu kryptowalutach, takich jak Bitcoin,
aby zabezpieczyć sieć i zatwierdzać transakcje. Działa na zasadzie rozwiązywania skomplikowanych problemów
kryptograficznych przez uczestników sieci, zwanych górnikami. Oto jak to działa:
1. **Tworzenie bloku**: Górnicy zbierają transakcje i tworzą nowy blok danych.
2. **Dodanie Nonce**: Górnicy dodają do bloku wartość zwaną Nonce, która jest liczbą używaną tylko raz.
3. **Obliczanie hasha**: Górnicy obliczają hash bloku, który jest unikalnym identyfikatorem 
   opartym na zawartości bloku, w tym Nonce.
