using Base.Application.DTOs.Responses;
using Identity.Application.Commands.Users.Bases;
using MediatR;

namespace Identity.Application.Commands.Users;

public class UpdateLoggedInUserCommand : UserBaseCommand, IRequest<ServiceResponse>
{

}
