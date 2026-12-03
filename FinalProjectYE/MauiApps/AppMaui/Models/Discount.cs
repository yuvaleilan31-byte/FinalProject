using SQLite;

namespace Models;

[Table("Discount")]

public class Discount
{

    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    [NotNull]
    public string StoreName { get; set; } = string.Empty;

    
    public string AdditionalDetails { get; set; } = string.Empty;

    /// <summary>
    /// אינדקס נוסף לסינון מהיר של סרטונים שנצפו לעומת סרטונים שלא נצפו
    /// </summary>
    [NotNull]
    public bool IsPrecent { get; set; }

    [NotNull]
    public int Number {  get; set; }

}

