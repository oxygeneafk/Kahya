using MediatR;
using Kahya.Domain.Common;
using Kahya.Domain.Enums;
using Kahya.Application.DTOs;

namespace Kahya.Application.Features.Users.Commands.UpdateUser;

public class UpdateUserCommand : IRequest<Result<UserDto>>
{
    public Guid Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public UserRole Role { get; set; }
    public bool IsActive { get; set; }
    public string? NewPassword { get; set; }
    public Guid? RoleId { get; set; }
}
