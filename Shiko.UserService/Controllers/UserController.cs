using Microsoft.AspNetCore.Mvc;

namespace Shiko.UserService.Controllers;

[ApiController]
[Route("api/[controller]")] 
public class UserController : ControllerBase
{
    [HttpGet("{id}")]
    public IActionResult GetUserProfile(string id)
    {
        return Ok(new
        {
            Id = id,
            Name = "John Doe",
            Email = "john@example.com"
        });
    }

    [HttpPut("{id}")]
    public IActionResult UpdateProfile(string id, [FromBody] UpdateUserDto updatedData)
    {
        
        if (updatedData == null) return BadRequest();

        return Ok(new
        {
            Message = $"Profilen för användare {id} har uppdaterats!",
            NewName = $"{updatedData.FirstName} {updatedData.LastName}"
        });
    }

    [HttpPatch("{id}/password")]
    public IActionResult ChangePassword(string id, [FromBody] string newPassword)
    {
        return Ok(new { Message = "Lösenordet har uppdaterats säkert." });
    }
}
