using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Models.DataAccess;
using Models.DTO;
using Repositories.IRepository;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace API.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class BaseClassController : ControllerBase
    {
        private readonly IBaseClassRepository _baseC;
        public BaseClassController(IBaseClassRepository baseC)
        {
            _baseC = baseC;
        }

        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<BaseClass>), StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<BaseClass>>> GetAll(CancellationToken cancellationToken)
        {
            return Ok(await _baseC.GetAll(cancellationToken));
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        public async Task<IActionResult> CreateBase(BaseClassDTO baseClass, CancellationToken cancellationToken)
        {
            await _baseC.CreateBase(baseClass, cancellationToken);
            return StatusCode(StatusCodes.Status201Created);
        }
    }
}
