using CdbCalculator.Domain.Cdb;

namespace CdbCalculator.Application.Cdb;

public interface ICalculateCdbService
{
    CdbInvestmentResult Calculate(CalculateCdbCommand command);
}
