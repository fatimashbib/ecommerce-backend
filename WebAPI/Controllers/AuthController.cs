using Application.Auth.Commands;
using Application.Common.Dtos;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IMediator _mediator;

        public AuthController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost("login")]
        public async Task<ActionResult<AuthResponseDto>> Login(LoginDto loginDto)
        {
            var command = new LoginCommand { Email = loginDto.Email, Password = loginDto.Password };
            var result = await _mediator.Send(command);

            if (result.Succeeded)
            {
                return Ok(result.Data);
            }

            return Unauthorized(result.Errors);
        }

        [HttpPost("register")]
        public async Task<ActionResult<int>> Register(RegisterDto registerDto)
        {
            var command = new RegisterCommand 
            { 
                Email = registerDto.Email, 
                Password = registerDto.Password,
                FirstName = registerDto.FirstName,
                LastName = registerDto.LastName
            };
            
            var result = await _mediator.Send(command);

            if (result.Succeeded)
            {
                return Ok(result.Data);
            }

            return BadRequest(result.Errors);
        }
    }
}