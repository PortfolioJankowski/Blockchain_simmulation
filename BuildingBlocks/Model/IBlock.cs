namespace BuildingBlocks.Model
{
    /// <summary>
    /// Reprezentuje podstawową strukturę bloku w łańcuchu bloków (blockchain).
    /// Zawiera dane bloku, skróty kryptograficzne, wartość Nonce oraz znacznik czasu.
    /// </summary>
    public interface IBlock
    {
        /// <summary>
        /// Zawartość bloku (np. dane transakcji). Właściwość tylko do odczytu.
        /// </summary>
        byte[] Data { get; }

        /// <summary>
        /// Skrót kryptograficzny bieżącego bloku, obliczany na podstawie jego danych.
        /// </summary>
        byte[] Hash { get; set; }

        /// <summary>
        /// Wartość używana podczas procesu wydobywania (Proof-of-Work),
        /// wpływa na wynikowy hash bloku.
        /// </summary>
        int Nonce { get; set; }

        /// <summary>
        /// Skrót kryptograficzny poprzedniego bloku w łańcuchu,
        /// dzięki czemu bloki tworzą spójny łańcuch.
        /// </summary>
        byte[] PreviousHash { get; set; }

        /// <summary>
        /// Znacznik czasu określający moment utworzenia bloku.
        /// </summary>
        DateTime Timestamp { get; set; }
    }
}
