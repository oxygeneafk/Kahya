using MediatR;
using Microsoft.Extensions.Logging;
using Kahya.Domain.Common;
using Kahya.Domain.Entities;
using Kahya.Domain.Interfaces.Repositories;
using Kahya.Application.DTOs;

namespace Kahya.Application.Features.Users.Commands.UpdateUser;

public class UpdateUserCommandHandler : IRequestHandler<UpdateUserCommand, Result<UserDto>>
{
    private readonly IRepository<User> _userRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<UpdateUserCommandHandler> _logger;

    public UpdateUserCommandHandler(
        IRepository<User> userRepository,
        IUnitOfWork unitOfWork,
        ILogger<UpdateUserCommandHandler> logger)
    {
        _userRepository = userRepository;
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    public async Task<Result<UserDto>> Handle(UpdateUserCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var user = await _userRepository.FirstOrDefaultAsync(u => u.Id == request.Id && !u.IsDeleted, cancellationToken);
            if (user == null)
                return Result<UserDto>.Failure("Kullanıcı bulunamadı.");

            var emailExists = await _userRepository.AnyAsync(
                u => u.Email.ToLower() == request.Email.ToLower() && u.Id != request.Id && !u.IsDeleted, cancellationToken);
            if (emailExists)
                return Result<UserDto>.Failure("Bu e-posta adresi başka bir kullanıcı tarafından kullanılıyor.");

            user.FullName = request.FullName;
            user.Email = request.Email;
            user.Phone = request.Phone;
            user.Role = request.Role;
            user.IsActive = request.IsActive;

            if (!string.IsNullOrWhiteSpace(request.NewPassword))
            {
                using var sha = System.Security.Cryptography.SHA256.Create();
                user.PasswordHash = Convert.ToBase64String(sha.ComputeHash(System.Text.Encoding.UTF8.GetBytes(request.NewPassword)));
            }

            _userRepository.Update(user);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            var dto = new UserDto
            {
                Id = user.Id,
                FullName = user.FullName,
                Email = user.Email,
                Phone = user.Phone,
                Role = user.Role.ToString(),
                IsActive = user.IsActive,
                LastLoginAt = user.LastLoginAt,
                CreatedAt = user.CreatedAt
            };

            return Result<UserDto>.Success(dto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating user {Id}", request.Id);
            return Result<UserDto>.Failure("Kullanıcı güncellenirken hata oluştu.");
        }
    }
}
