using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PrayerTextHub.Application.Interfaces;
using PrayerTextHub.Infrastructure.Entities;
using PrayerTextHub.Infrastructure;
using Microsoft.AspNetCore.Authorization;

namespace PrayerTextHub.Controllers.PrayerHeader
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class PrayCategoryController : ControllerBase
    {
      private readonly IBaseRepository<PrayCategory> _prayCategoryrepository;

        public PrayCategoryController(IBaseRepository<PrayCategory> prayCategoryrepository)
        {
            _prayCategoryrepository = prayCategoryrepository;
        }
        [HttpGet]
        public IActionResult GetById()
        {
            return Ok(_prayCategoryrepository.GetById(1));
        }
    }
}
