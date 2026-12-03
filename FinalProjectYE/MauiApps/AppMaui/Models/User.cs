using SQLite;

namespace Models;

[Table("Users")]

public class User
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    [NotNull, Unique]
    public string UserName { get; set; } = string.Empty;

    [NotNull]
    public string Password { get; set; } = string.Empty;

    /// <summary>
    /// אינדקס נוסף לסינון מהיר של סרטונים שנצפו לעומת סרטונים שלא נצפו
    /// </summary>
    [Indexed, NotNull]
    public int UserDetailsId { get; set; }

    [NotNull]
    public string Role { get; set; } = "guest";


    
}

