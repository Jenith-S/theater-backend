using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using theater.theater;

namespace theater.Controllers
{
 
    public class theater : ControllerBase
    {
        [HttpGet]
        public IActionResult GetTheaters()
        {
            List<ticket> mg = new List<ticket>();
            return Ok();
        }
        [HttpGet]
        public IActionResult GetTheaterId(int mark)
        {
            ticket tc = new ticket();
            return Ok();
        }
        [HttpPost]
        public IActionResult PostTheater(ticket mg)
        {
            return Ok();
        }
        [HttpPut]
        public IActionResult PutTheater(ticket mg)
        {
            return Ok();
        }
        [HttpDelete]
        public IActionResult DeleteTheater(int id)
        {
            return Ok();
        }
    }
}
