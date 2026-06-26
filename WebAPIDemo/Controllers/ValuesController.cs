using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WebAPIDemo.Repositories;

namespace WebAPIDemo.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ValuesController : ControllerBase
    {
        private readonly IValueRepository _repository;

        public ValuesController()
        {
            _repository = new ValueRepository();
        }

        [HttpGet]
        public IActionResult Get()
        {
            //return new JsonResult(_repository.getValues());

            return Ok(_repository.getValues());
        }

        [HttpGet("{id}")]
        public IActionResult Get(int id)
        {
            var values = _repository.getValues();

            if (id < 0 || id >= values.Count)
            {
                return NotFound("This resource is not available");
            }
            else
            {
                return Ok(values[id]);
            }
        }

    }
}
