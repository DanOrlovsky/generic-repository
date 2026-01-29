namespace GenericRepositoryExample.Web.Controllers
{
    using GenericRepositoryExample.Application.Authors;
    using GenericRepositoryExample.Common.Authors;
    using Microsoft.AspNetCore.Mvc;

    [Route("api/[controller]")]
    [ApiController]
    public class AuthorsController(AuthorsService authors) : ControllerBase
    {
        [HttpPost]
        public async Task<ActionResult<AuthorDto>> Create([FromBody] CreateAuthorDto createAuthorDto)
        {
            try
            {
                return Ok(await authors.Create(createAuthorDto.Name));
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
