using Microsoft.AspNetCore.Mvc;
using ServerCleanArch.Src.Infrastructure.Middlewaares.Filters;
using ServerCleanArch.Src.Modules.Common.Dto.Errors;
using ServerCleanArch.Src.Modules.Orders.App.Services;
using ServerCleanArch.Src.Modules.Orders.Domain.Dto;
using ServerCleanArch.Src.Modules.Orders.Domain.Entities;

namespace ServerCleanArch.Src.Infrastructure.Controllers;

[ApiController]
[Route("/v1/orders")]
public class OrderControllers : ControllerBase
{
    private readonly OrderServices _services;
    private readonly OrderMappers _mappers = new OrderMappers();

    public OrderControllers(OrderServices services)
    {
        _services = services;
    }

    [HttpGet]
    [FiltersOrders]
    public async Task<ResponseList<OrderAPI>> GetAll([FromQuery] OrderFDOM filters)
    {
        var taskOrders = _services.GetAll(filters);
        var taskCount = _services.Count(filters);

        await Task.WhenAll(taskOrders, taskCount);
        var orders = await taskOrders;
        var count = await taskCount;
        return new ResponseList<OrderAPI>(orders.Select(_mappers.DomToApi).ToList(), count);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ResponseAPI<OrderAPI>>> GetById(string id)
    {
        try
        {
            var order = await _services.GetById(id);
            return new ResponseAPI<OrderAPI>(_mappers.DomToApi(order));
        }
        catch (ErrorStorages err)
        {
            return BadRequest(new ErrorApi(err.Message, err.Code));
        }
    }

    [HttpPost]
    public async Task<ActionResult<ResponseAPI<OrderAPI>>> Create([FromBody] OrderAPI body)
    {
        try
        {
            var order = await _services.Create(_mappers.ApiToDom(body));
            return new ResponseAPI<OrderAPI>(_mappers.DomToApi(order));
        }
        catch (ErrorStorages err)
        {
            return BadRequest(new ErrorApi(err.Message, err.Code));
        }
    }
}