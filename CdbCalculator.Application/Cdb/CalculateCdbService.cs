using CdbCalculator.Domain.Cdb;
using CdbCalculator.Domain.Cdb.ValueObjects;

namespace CdbCalculator.Application.Cdb;

public sealed class CalculateCdbService : ICalculateCdbService
{
    private readonly CdbInvestmentCalculator _calculator;

    public CalculateCdbService(CdbInvestmentCalculator calculator)
    {
        _calculator = calculator;
    }

    public CdbInvestmentResult Calculate(CalculateCdbCommand command)
    {
        return _calculator.Calculate(
            command.InitialInvestmentAmount,
            new InvestmentTerm(command.InvestmentTermInMonths));
    }
}
