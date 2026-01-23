using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using $ext_safeprojectname$.Application;
using $ext_safeprojectname$.Domain;
using $ext_safeprojectname$.Controllers.v1.Models;

namespace $ext_safeprojectname$.Controllers.v1
{
    [ApiController]
    [Route("[controller]")]
    public class DomainController : ControllerBase
    {
        public ILogger<DomainController> Logger { get; }
        public IMapper Mapper { get; }
        public DomainService DomainService { get; }

        public DomainController(
            ILogger<DomainController> logger,
            DomainService domainService,
            IMapper mapper)
        {
            Logger = logger ?? throw new ArgumentNullException(nameof(logger));
            DomainService = domainService ?? throw new ArgumentNullException(nameof(domainService));
            Mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
        }

        [HttpGet]
        public async Task<IActionResult> GetDomain(Guid id)
        {
            var domain = await DomainService.GetDomainAsync(id);

            return Ok(Mapper.Map<DomainModel>(domain));
        }

        [HttpPost]
        public async Task<IActionResult> CreateDomain(CreateDomainModel createDomainModel)
        {
            var domainId = await DomainService.CreateDomainAsync(Mapper.Map<DomainEntity>(createDomainModel));

            return CreatedAtAction(nameof(CreateDomain), domainId, createDomainModel);
        }
    }
}
