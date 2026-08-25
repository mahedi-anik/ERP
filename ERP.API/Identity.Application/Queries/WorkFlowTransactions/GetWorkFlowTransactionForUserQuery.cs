using Base.Application.DTOs.Requests;
using Base.Application.DTOs.Responses;
using MediatR;

namespace Identity.Application.Queries.WorkFlowTransactions;

public class GetWorkFlowTransactionForUserQuery
    : WorkFlowTransactionRequest,
        IRequest<QueryRecordResponse<WorkFlowForUserResponse>> { }
