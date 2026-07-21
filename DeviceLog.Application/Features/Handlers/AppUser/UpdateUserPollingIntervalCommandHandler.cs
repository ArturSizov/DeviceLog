using DeviceLog.Application.Features.Commands.AppUser;
using DeviceLog.Application.Interfaces.Repositories;
using DeviceLog.Contracts.Contracts.Response;
using DeviceLog.Contracts.Errors;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace DeviceLog.Application.Features.Handlers.AppUser
{
    public class UpdateUserPollingIntervalCommandHandler : IRequestHandler<UpdateUserPollingIntervalCommand, BaseIdResponse>
    {
        private readonly IUnitOfWork _unitOfWork;
        public UpdateUserPollingIntervalCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<BaseIdResponse> Handle(UpdateUserPollingIntervalCommand request, CancellationToken ct)
        {
            var updated = await _unitOfWork.UsersRepository.UpdateFieldPollingIntervalAsync(
               request.UserId, request.Seconds, ct);

            if (!updated)
                return BaseIdResponse.ValidationError("UserId", ErrorCodes.UserNotFound, "User not found");

            await _unitOfWork.CompleteAsync(ct);
            return BaseIdResponse.Success(request.UserId);
        }
    }
}
