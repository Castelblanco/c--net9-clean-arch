namespace ServerCleanArch.Src.Modules.Users.Domain.Dto;

public interface IUserAPI
{
    string? _id { get; set; }
    string first_name { get; set; }
    string last_name { get; set; }
    string email { get; set; }
    string password { get; set; }
    DateTimeOffset? created_at { get; set; }
    DateTimeOffset? updated_at { get; set; }
    DateTimeOffset? deleted_at { get; set; }
}

public class UserAPI : IUserAPI
{
    public string? _id { get; set; } = null!;
    public string first_name { get; set; } = null!;
    public string last_name { get; set; } = null!;
    public string email { get; set; } = null!;
    public string password { get; set; } = null!;
    public DateTimeOffset? created_at { get; set; }
    public DateTimeOffset? updated_at { get; set; }
    public DateTimeOffset? deleted_at { get; set; }
}