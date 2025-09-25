using Microsoft.AspNetCore.Mvc;
using ServerCleanArch.Src.Infrastructure.Middlewaares.Filters;
using ServerCleanArch.Src.Modules.Common.Dto.Errors;
using ServerCleanArch.Src.Modules.Products.App.Mappers;
using ServerCleanArch.Src.Modules.Products.App.Services;
using ServerCleanArch.Src.Modules.Products.Domain.Dto;
using ServerCleanArch.Src.Modules.Products.Domain.Entities;

namespace ServerCleanArch.Src.Infrastructure.Controllers;

[ApiController]
[Route("/v1/products")]
public class ProductControllers : ControllerBase
{

    private readonly ProductServices _services;
    private readonly ProductMappers _mappers = new ProductMappers();

    public ProductControllers(ProductServices services)
    {
        _services = services;
    }

    [HttpGet]
    [FiltersProducts]
    public async Task<ResponseList<ProductAPI>> GetAll([FromQuery] ProductFDOM filters)
    {
        var taskProducts = _services.GetAll(filters);
        var TaskCount = _services.Count(filters);

        await Task.WhenAll(taskProducts, TaskCount);

        var products = await taskProducts;
        var count = await TaskCount;
        return new ResponseList<ProductAPI>(products.Select(_mappers.DomToApi).ToList(), count);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ResponseAPI<ProductAPI>>> GetById(string id)
    {
        try
        {
            var product = await _services.GetById(id);
            return new ResponseAPI<ProductAPI>(_mappers.DomToApi(product));
        }
        catch (ErrorStorages err)
        {
            return BadRequest(new ErrorApi(err.Message, err.Code));
        }
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] ProductAPI body)
    {
        var product = await _services.Create(_mappers.ApiToDom(body));
        return CreatedAtAction(
            nameof(GetById),
            new { id = product.Id },
            new ResponseAPI<ProductAPI>(_mappers.DomToApi(product))
        );
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<ResponseAPI<ProductAPI>>> Update(string id, [FromBody] ProductAPI body)
    {
        body._id = id;
        var product = await _services.Update(_mappers.ApiToDom(body));
        return new ResponseAPI<ProductAPI>(_mappers.DomToApi(product));
    }
}