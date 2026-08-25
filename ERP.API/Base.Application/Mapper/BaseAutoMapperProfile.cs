using AutoMapper;
using Base.Application.DTOs.Responses;
using Base.Domain.Entities.System;
using Base.Domain.Entities.Workflows;

namespace Base.Application.Mapper;

public class BaseAutoMapperProfile : Profile
{
    public BaseAutoMapperProfile()
    {
        CreateMap<Dashboard, DashboardResponse>();
        CreateMap<DashboardDetail, DashboardDetailResponse>();

        CreateMap<WorkFlowStatus, WorkFlowStatusResponse>();
        CreateMap<WorkFlow, WorkFlowResponse>();
        CreateMap<WorkFlowStep, WorkFlowStepResponse>();
        CreateMap<WorkFlowAction, WorkFlowActionResponse>();
    }
}
