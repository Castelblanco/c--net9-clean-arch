using Microsoft.AspNetCore.Mvc;
using ServerCleanArch.Src.Modules.Common.Dto.Errors;
using ServerCleanArch.Src.Modules.Users.App.Mappers;
using ServerCleanArch.Src.Modules.Users.App.Services;
using ServerCleanArch.Src.Modules.Users.Domain.Dto;
using ServerCleanArch.Src.Modules.Users.Domain.Entities;

namespace ServerCleanArch.Src.Infrastructure.Controllers;

[ApiController]
[Route("/v1/users")]
public class UserControllers : ControllerBase
{
    private readonly UserServices _services;
    private readonly UserMappers _mappers = new UserMappers();

    public UserControllers(UserServices services)
    {
        _services = services;
    }

    [HttpGet]
    public async Task<ResponseList<UserAPI>> GetAll([FromQuery] UserFDOM filters)
    {
        var taskUsers = _services.GetAll(filters);
        var taskCount = _services.Count(filters);

        await Task.WhenAll(taskUsers, taskCount);

        var users = await taskUsers;
        var count = await taskCount;
        return new ResponseList<UserAPI>(users.Select(_mappers.DomToApi).ToList(), count);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ResponseAPI<UserAPI>>> GetById(string id)
    {
        try
        {
            var user = await _services.GetById(id);
            return new ResponseAPI<UserAPI>(_mappers.DomToApi(user));
        }
        catch (ErrorStorages err)
        {
            return BadRequest(new ErrorApi(err.Message, err.Code));
        }
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] UserAPI body)
    {
        var user = await _services.Create(_mappers.ApiToDom(body));
        return CreatedAtAction(
            nameof(GetById),
            new { id = user.Id },
            new ResponseAPI<UserAPI>(_mappers.DomToApi(user))
        );
    }
}