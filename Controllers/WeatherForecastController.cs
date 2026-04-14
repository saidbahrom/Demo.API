using Demo.API.Models;
using Microsoft.AspNetCore.Mvc;

namespace Demo.API.Controllers;

[ApiController]
[Route("[controller]")]
public class WeatherForecastController : ControllerBase
{
    private static readonly string[] Summaries =
    [
        "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
    ];

    [HttpGet(Name = "GetWeatherForecast")]
    public IEnumerable<WeatherForecast> Get()
    {
        return Enumerable.Range(1, 5).Select(index => new WeatherForecast
        {
            Date = DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
            TemperatureC = Random.Shared.Next(-20, 55),
            Summary = Summaries[Random.Shared.Next(Summaries.Length)]
        })
        .ToArray();
    }

    public ActionResult<WeatherForecast> GetWithError()
    {
        // throw new Exception("This is a test exception");
        return Ok(new WeatherForecast
        {
            Date = DateOnly.FromDateTime(DateTime.Now),
            TemperatureC = 25,
            Summary = "Sunny"
        });
    }

    [HttpGet("{id}")]
    public ActionResult<ApiResponse<ProductDto>> Get(int id)
    {
        var product = Find(id);

        if (product == null)
        {
            return NotFound(ApiResponse<ProductDto>.Failure("Product not found"));
        }

        return ApiResponse<ProductDto>.Success(product, "Success");
    }

    private ProductDto Find(int id)
    {
        throw new NotImplementedException();
    }
}

public class ProductDto
{
}