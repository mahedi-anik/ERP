using Base.Application.Attributes;
using Base.Application.DTOs.Responses;
using Base.Shared.Constants;
using InventoryManagement.Application.Commands.StudentTransactions;
using InventoryManagement.Application.DTOs;
using InventoryManagement.Application.Queries.StudentTransactions;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace InventoryManagement.Presentation.Controllers.Transaction;

[ApiController]
[AuthorizationNotRequired]
[Route("api/[controller]")]
public class PaymentScheduleController(IMediator mediator, IHttpContextAccessor httpContextAccessor)
{
    #region Methods

    [HttpGet(EndpointRoutes.Action_GetStudentTransactionsByStudentId)]
    public async Task<QueryRecordsResponse<StudentTransactionResponse>> GetStudentTransactionsByStudentId([FromQuery] GetStudentTransactionsByStudentIdQuery query)
    {
        return await mediator.Send(query);
    }
    [HttpGet(EndpointRoutes.Action_GetDuePaymentByStudentId)]
    public async Task<QueryRecordsResponse<StudentTransactionResponse>> GetDuePaymentByStudentId([FromQuery] GetDuePaymentByStudentIdQuery query)
    {
        return await mediator.Send(query);
    }

    [HttpPost(EndpointRoutes.Action_CreateStudentTransaction)]
    public async Task<ServiceResponse> CreateStudentTransaction(CreateStudentTransactionCommand command)
    {
        return await mediator.Send(command);
    }
    #endregion
}
