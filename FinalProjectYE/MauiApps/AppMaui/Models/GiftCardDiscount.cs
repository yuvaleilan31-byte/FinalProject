using SQLite;
namespace Models;

public class GiftCardDiscount
{
    [NotNull]
    public int IdDiscount {  get; set; }

    [NotNull]
    public int IdGiftCard { get; set; }
}
