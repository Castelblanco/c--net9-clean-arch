using ServerCleanArch.Src.Modules.Common.Interfaces;
using ServerCleanArch.Src.Modules.Users.Domain.Dto;
using ServerCleanArch.Src.Modules.Users.Domain.Entities;

namespace ServerCleanArch.Src.Modules.Users.App.Mappers;

public class UserMappers : IMappers<UserDOM, UserAPI>
{
    public UserDOM ApiToDom(UserAPI item)
    {
        return new UserDOM
        {
            Id = item._id ?? "",
            FirstName = item.first_name,
            LastName = item.last_name,
            Email = item.email,
            Password = item.password,
            CreatedAt = item.created_at ?? DateTimeOffset.UtcNow,
            UpdatedAt = item.updated_at ?? DateTimeOffset.UtcNow,
        };
    }

    public UserAPI DomToApi(UserDOM item)
    {
        return new UserAPI
        {
            _id = item.Id,
            first_name = item.FirstName,
            last_name = item.LastName,
            email = item.Email,
            created_at = item.CreatedAt,
            updated_at = item.UpdatedAt,
            deleted_at = item.DeletedAt,
        };
    }
}