namespace WebApplication1.Controllers
{
    using Microsoft.AspNetCore.Mvc;

    using Models;

    [Route("api/[controller]")]
    [Produces("application/json")]
    public class PersonController : ControllerBase
    {
        [HttpPost]
        public ActionResult CreatePerson([FromBody] Person person)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            return Ok(person);
        }
    }
}
