using BuildingBlocks.Model;

namespace BuildingBlocks.Extensions;

public static class BlockExtensions
{
    /// <summary>
    /// Generuje hash bloku przy użyciu algorytmu SHA-512.
    /// Hash powstaje na podstawie: danych bloku, nonce, hasha poprzedniego bloku oraz timestampu.
    /// Zmiana któregokolwiek z tych elementów powoduje powstanie zupełnie innego hasha.
    /// </summary>
    /// <param name="block">Blok, dla którego generowany jest hash.</param>
    /// <returns>Tablica bajtów reprezentująca hash SHA-512.</returns>
    public static byte[] GenerateHash(this IBlock block)
    {
        using var sha512 = System.Security.Cryptography.SHA512.Create();
        using var ms = new System.IO.MemoryStream();
        using var bw = new System.IO.BinaryWriter(ms);

        // Zapisujemy wszystkie elementy determinujące hash w ściśle ustalonej kolejności:
        bw.Write(block.Data);
        bw.Write(block.Nonce);
        bw.Write(block.PreviousHash);
        bw.Write(block.Timestamp.ToString());

        return sha512.ComputeHash(ms.ToArray());
    }

    /// <summary>
    /// Kopie hash (Proof-of-Work), inkrementując wartość Nonce,
    /// aż hash zacznie się od określonego wzorca trudności.
    /// </summary>
    /// <param name="block">Blok poddawany kopaniu.</param>
    /// <param name="difficulty">
    /// Tablica bajtów określająca trudność.
    /// Np. { 0x00, 0x00 } wymusza hash zaczynający się od 00 00.
    /// </param>
    /// <returns>Hash spełniający wymagania trudności.</returns>
    public static byte[] MineHash(this IBlock block, byte[] difficulty)
    {
        if (difficulty is null || !difficulty.Any())
        {
            throw new ArgumentException("Difficulty cannot be null or empty", nameof(difficulty));
        }

        byte[] hash = new byte[0];
        while (!hash.Take(2).SequenceEqual(difficulty))
        {
            block.Nonce++;
            hash = block.GenerateHash();
        }

        return hash;
    }

    /// <summary>
    /// Sprawdza, czy hash zapisany w bloku jest zgodny z hash wygenerowanym na podstawie jego zawartości.
    /// Zapobiega manipulacji blokiem (zmiana danych powoduje zmianę wygenerowanego hash).
    /// </summary>
    /// <param name="block">Blok do walidacji.</param>
    /// <returns>true jeśli hash bloku jest poprawny, w przeciwnym razie false.</returns>
    public static bool IsHashValid(this IBlock block)
    {
        var hash = block.GenerateHash();
        return block.Hash.SequenceEqual(hash);
    }

    /// <summary>
    /// Sprawdza, czy dany blok faktycznie następuje po poprzednim bloku.
    /// Weryfikuje poprawność hasha poprzedniego bloku oraz 
    /// czy bieżący PreviousHash odpowiada hashowi poprzedniego bloku.
    /// </summary>
    /// <param name="block">Blok, który ma być sprawdzony.</param>
    /// <param name="previousBlock">Deklarowany poprzedni blok.</param>
    /// <returns>true jeśli poprzedni blok jest poprawny i powiązanie łańcucha jest zachowane.</returns>
    public static bool IsPrevBlock(this IBlock block, IBlock previousBlock)
    {
        if (previousBlock == null) throw new ArgumentNullException(nameof(previousBlock));
        return previousBlock.IsHashValid() && block.PreviousHash.SequenceEqual(previousBlock.Hash);
    }

    /// <summary>
    /// Sprawdza, czy cały łańcuch bloków jest poprawny.
    /// Każdy blok musi:
    /// 1. mieć poprawny hash,
    /// 2. wskazywać na prawidłowy poprzedni blok.
    /// </summary>
    /// <param name="chain">Zbiór bloków reprezentujący łańcuch.</param>
    /// <returns>true jeśli cały łańcuch jest spójny i poprawny.</returns>
    public static bool IsValid(this IEnumerable<IBlock> chain)
    {
        var blocks = chain.ToList();
        for (int i = 1; i < blocks.Count; i++)
        {
            var currentBlock = blocks[i];
            var previousBlock = blocks[i - 1];
            if (!currentBlock.IsHashValid() || !currentBlock.IsPrevBlock(previousBlock))
            {
                return false;
            }
        }
        return true;
    }

}
