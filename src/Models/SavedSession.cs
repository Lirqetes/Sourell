using SQLite;

namespace Sourell.Models;

[Table("saved_sessions")]
public class SavedSessions {

    #pragma warning disable

    [PrimaryKey]
    [Column("id")]
    [NotNull]
    public int Id { get; set; }
    
    [Column("location")]
    [NotNull]
    public string Location { get; set; } // Virtual path location of saved session

    [Column("host")]
    [NotNull]
    public string Host { get; set; }

    [Column("port")]
    [NotNull]
    public int Port { get; set; }

    [Column("user")]
    public string User { get; set; }

    [Column("password")]
    public string Password { get; set; } // Note: STORING PASSWORDS ONLY WITH ENCRYPTION

    [Column("need_key")]
    [NotNull]
    public bool NeedKey { get; set; } // Note: If true - handle keys in folder "keys" with encrypted titles

}