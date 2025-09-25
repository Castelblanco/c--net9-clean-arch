using ServerCleanArch.Src.Modules.Common.Interfaces;
using ServerCleanArch.Src.Modules.Users.Domain.Entities;

public class UserWrappers : IWrappers<UserDOM, UserDAL>
{
    public UserDOM DalToDom(UserDAL item)
    {
        return new UserDOM
        {
            Id = item._id,
            FirstName = item.first_name,
            LastName = item.last_name,
            Email = item.email,
            Password = item.password,
            CreatedAt = item.created_at,
            UpdatedAt = item.updated_at,
            DeletedAt = item.deleted_at,
        };
    }

    public UserDAL DomToDal(UserDOM item)
    {
        return new UserDAL
        {
            _id = item.Id,
            first_name = item.FirstName,
            last_name = item.LastName,
            email = item.Email,
            password = item.Password,
            created_at = item.CreatedAt,
            updated_at = item.UpdatedAt,
            deleted_at = item.DeletedAt,
        };
    }
}