using MediatR;
using Kahya.Domain.Common;
using Kahya.Application.DTOs;

namespace Kahya.Application.Features.Users.Queries.GetUserById;

public class GetUserByIdQuery : IRequest<Result<UserDto>>
{
    public Guid Id { get; set; }
}
