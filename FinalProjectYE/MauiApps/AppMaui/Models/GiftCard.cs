using SQLite;

namespace Models;

[Table("GiftCard")]

public class GiftCard
{

    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    [NotNull, Unique]
    public string Name { get; set; } = string.Empty;

    
    public DateTime ExpirationDate { get; set; }
}




