using ServerCleanArch.Src.Modules.Auth.Domain.Entities;
using ServerCleanArch.Src.Modules.Common.Interfaces;

public class AuthKeysWrappers : IWrappers<AuthKeysDOM, AuthKeysDAL>
{
    public AuthKeysDOM DalToDom(AuthKeysDAL item)
    {
        return new AuthKeysDOM
        {
            Id = item._id,
            ResourceId = item.resource_id,
            PublicKey = item.public_key,
            PrivateKey = item.private_key,
        };
    }

    public AuthKeysDAL DomToDal(AuthKeysDOM item)
    {
        return new AuthKeysDAL
        {
            _id = item.Id,
            resource_id = item.ResourceId,
            public_key = item.PublicKey,
            private_key = item.PrivateKey,
        };
    }
}