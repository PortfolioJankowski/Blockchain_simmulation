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

