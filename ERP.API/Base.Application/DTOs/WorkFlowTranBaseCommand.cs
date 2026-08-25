using Base.Application.DTOs.Responses;

namespace Base.Application.DTOs;

public abstract class WorkFlowTranBaseCommand
{
    public WorkFlowTransactionResponse WFTransactionModel { get; set; }

    public abstract bool EvaluateExpression(string expression);

    public dynamic? Entity { get; set; }
}
