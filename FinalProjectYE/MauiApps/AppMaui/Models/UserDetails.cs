using SQLite;

namespace Models;

[Table("UserDetails")]

public class UserDetails
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    [Indexed, NotNull]
    public string FirstName { get; set; } = string.Empty;

    [Indexed, NotNull]
    public string LastName { get; set; } = string.Empty;

    [Indexed, NotNull]
    public string Mail { get; set; } = string.Empty;


    [Indexed, NotNull]
    public string PhoneNumber{ get; set; }

    [Ignore]
    public string FullName => LastName.Equals(string.Empty) && FirstName.Equals(string.Empty) ? FirstName + LastName : throw new NullReferenceException("error - no name specipied");
    
}
