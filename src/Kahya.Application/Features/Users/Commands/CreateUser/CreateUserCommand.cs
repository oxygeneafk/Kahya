using MediatR;
using Kahya.Domain.Common;
using Kahya.Domain.Enums;
using Kahya.Application.DTOs;

namespace Kahya.Application.Features.Users.Commands.CreateUser;

public class CreateUserCommand : IRequest<Result<UserDto>>
{
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public UserRole Role { get; set; } = UserRole.Employee;
    public Guid? RoleId { get; set; }
}
