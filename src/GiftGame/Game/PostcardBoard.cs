namespace GiftGame.Game;

public sealed class PostcardBoard
{
    public const int Side = 6;
    public const int TileCount = Side * Side;

    private readonly int[] _tiles = Enumerable.Range(0, TileCount).ToArray();

    public PostcardBoard()
    {
        Tiles = Array.AsReadOnly(_tiles);
        do
        {
            Random.Shared.Shuffle(_tiles);
        } while (PlacedCount > 0);
    }

    public IReadOnlyList<int> Tiles { get; }
    public int? Selected { get; private set; }
    public int PlacedCount => _tiles.Where((tile, position) => tile == position).Count();
    public bool IsSolved => PlacedCount == TileCount;

    public void Pick(int position)
    {
        if (position < 0 || position >= TileCount || _tiles[position] == position)
            return;

        if (Selected is not int first)
        {
            Selected = position;
            return;
        }

        Selected = null;
        if (first != position)
            (_tiles[first], _tiles[position]) = (_tiles[position], _tiles[first]);
    }
}
