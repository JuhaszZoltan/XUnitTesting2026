#nullable disable
// Fotókidolgozás ára: a számolás ablak és konzol nélkül, külön osztályban.
public class PhotoOrder
{
    public const int UnitPrice = 90;
    public const int DiscountPrice = 60;
    public const int DiscountFrom = 50;                 // 50 képtől minden kép olcsóbb

    public int Count { get; private set; }

    public int Total => Count * (Count >= DiscountFrom ? DiscountPrice : UnitPrice);

    public void Add(int photos)
    {
        if (photos <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(photos));
        }
        Count += photos;
    }
}
