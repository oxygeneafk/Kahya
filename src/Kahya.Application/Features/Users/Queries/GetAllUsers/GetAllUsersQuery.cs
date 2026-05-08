using MediatR;
using Kahya.Domain.Common;
using Kahya.Application.DTOs;

namespace Kahya.Application.Features.Users.Queries.GetAllUsers;

public class GetAllUsersQuery : IRequest<Result<List<UserDto>>>
{
}
