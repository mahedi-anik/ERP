using Base.Application.DTOs.Responses;
using Base.Application.Extensions;
using Base.Application.Providers.Interfaces;
using FluentValidation;
using MediatR;
using Microsoft.Extensions.Logging;
using Reporting.Application.DTOs.Responses;
using Reporting.Application.Services.Interface;
using Reporting.Application.Utility;

namespace Reporting.Application.Queries;

public class ReportQueryHandler(
    ILogger<ReportQueryHandler> logger,
    IValidator<ReportQuery> validator,
    IAuthenticationContextProvider authenticationContext,
    IReportService reportService
) : IRequestHandler<ReportQuery, QueryRecordResponse<FileResponse>>
{
    private readonly ILogger<ReportQueryHandler> _logger = logger;
    private readonly IValidator<ReportQuery> _validator = validator;
    private readonly IReportService _reportService = reportService;
    private readonly IAuthenticationContextProvider _authenticationContextProvider =
        authenticationContext;

    public async Task<QueryRecordResponse<FileResponse>> Handle(
        ReportQuery request,
        CancellationToken cancellationToken
    )
    {
        try
        {
            var validationResult = await _validator.ValidateAsync(request, cancellationToken);
            validationResult.EnsureValidation();

            var authCtx = _authenticationContextProvider.GetAuthenticationContext();
            var reportFileByte = _reportService.GenerateReportAsync(
                new(
                    ReportName: request.ReportName,
                    ReportType: request.ReportType,
                    lang: request.lang,
                    ReportParameters: [],
                    DataSources: []
                )
            );

            var fileResponse = new FileResponse()
            {
                ReportName = ReportNameBuilderUtility.GetReportName(
                    request.ReportName,
                    request.ReportType
                ),
                ReportType = request.ReportType.ToString(),
                Bytes = reportFileByte,
            };

            return QueryRecordResponse<FileResponse>.BuildSuccessResponse(
                fileResponse,
                authCtx.RequestUri
            );
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, ex.Message);
            return QueryRecordResponse<FileResponse>.BuildErrorResponse(
                ex.Message,
                _authenticationContextProvider.GetAuthenticationContext().RequestUri
            );
        }
    }
}
