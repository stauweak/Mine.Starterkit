using AutoMapper;
using Mine.StarterKit.Sample.Api.Controllers.Models;
using Mine.StarterKit.Sample.Application.DataTransfertObjects;
using Mine.StarterKit.Sample.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace Mine.StarterKit.Sample.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PricerController(ILogger<PricerController> logger, PricerService pricerService, IMapper mapper) : ControllerBase
    {
        private const string _message = "Used route {controllerName}.{Method} with param {param}";
        private readonly ILogger<PricerController> _logger = logger;

        public PricerService PricerService { get; } = pricerService ?? throw new ArgumentNullException(nameof(pricerService));
        public IMapper Mapper { get; } = mapper ?? throw new ArgumentNullException(nameof(mapper));

        [HttpPost]        
        public async Task<IActionResult> Create(CreatePricerModel pricerModel)
        {
            _logger.LogDebug(_message, nameof(PricerController), nameof(Create), pricerModel.ToString());

            var pricerId = await PricerService.CreatePricerAsync(Mapper.Map<PricerDto>(pricerModel));

            return CreatedAtAction(nameof(Create), new { Id = pricerId }, pricerModel);
        }

        [HttpGet]
        public async Task<IActionResult> GetById(Guid id)
        {
            _logger.LogDebug(_message, nameof(PricerController), nameof(GetById), id);

            var pricer = await PricerService.GetPricerAsync(id);

            return Ok(Mapper.Map<PricerModel>(pricer));
        }
    }
}
