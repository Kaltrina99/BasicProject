using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Logging;
using Models.DataAccess;
using Services.IService;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace UI.Pages
{
    public class IndexModel : PageModel
    {
        private readonly ILogger<IndexModel> _logger;
        private readonly IBaseService _baseService;
        public List<BaseClass> Items { get; private set; } = new List<BaseClass>();

        public IndexModel(ILogger<IndexModel> logger, IBaseService baseService)
        {
            _logger = logger;
            _baseService = baseService;
        }

        public async Task<IActionResult> OnGetAsync(CancellationToken cancellationToken)
        {
            Items = (await _baseService.GetAll(cancellationToken)).ToList();
            return Page();
        }
    }
}
