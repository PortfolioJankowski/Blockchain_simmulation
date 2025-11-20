using BuildingBlocks.Extensions;
using System.Collections;

namespace BuildingBlocks.Model;

public class BlockChain : IEnumerable<IBlock>
{
    private List<IBlock> _items = new List<IBlock>();
    public BlockChain(byte[] difficulty, IBlock genesis)
    {
        Difficulty = difficulty ?? throw new ArgumentNullException(nameof(difficulty));
        if (genesis is null)
        {
            throw new ArgumentNullException(nameof(genesis));
        }
        genesis.Hash = genesis.MineHash(Difficulty);
        _items.Add(genesis);
    }

    public byte[] Difficulty { get; }
    public List<IBlock> Items 
    {
        get => _items;
        set => _items = value;

    }
    public int Count => _items.Count;
    public IBlock this[int index]
    {
        get => _items[index];
        set => _items[index] = value;
    }

    public void Add(IBlock block)
    {
        if (_items.LastOrDefault() != null)
        {
            block.PreviousHash = _items.Last().Hash;
        }

        block.Hash = block.MineHash(Difficulty);
        _items.Add(block);
    }
    public IEnumerator<IBlock> GetEnumerator()
    {
        return _items.GetEnumerator();
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return _items.GetEnumerator();
    }
}
