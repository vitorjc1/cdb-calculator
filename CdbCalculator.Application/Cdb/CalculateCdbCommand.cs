namespace CdbCalculator.Application.Cdb;

public sealed record CalculateCdbCommand(decimal InitialInvestmentAmount, int InvestmentTermInMonths);
