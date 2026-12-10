using IMS_Test_RizalSihombing.Models;

namespace IMS_Test_RizalSihombing.Services;

public class LoanCalculatorService
{
  public LoanCalculation Calculate(decimal otrPrice, decimal downPaymentPercentage, int tenorMonths)
  {
    if (otrPrice <= 0)
    {
      throw new ArgumentException("Harga mobil harus lebih dari 0.");
    }

    if (downPaymentPercentage < 0 || downPaymentPercentage > 100)
    {
      throw new ArgumentException("DP harus berada antara 0% dan 100%.");
    }

    if (tenorMonths <= 0)
    {
      throw new ArgumentException("Tenor harus lebih dari 0 bulan.");
    }

    // Calculate down payment
    decimal downPaymentAmount =
        otrPrice * downPaymentPercentage / 100;

    // Calculate principal amount
    decimal principalAmount =
        otrPrice - downPaymentAmount;

    // Determine interest rate
    decimal interestRate = tenorMonths switch
    {
      <= 12 => 0.12m,
      <= 24 => 0.14m,
      _ => 0.165m
    };

    // Calculate total payment
    decimal totalPayment =
        principalAmount + (principalAmount * interestRate);

    // Calculate monthly installment
    decimal monthlyInstallment =
        totalPayment / tenorMonths;

    return new LoanCalculation
    {
      OTRPrice = otrPrice,
      DownPaymentPercentage = downPaymentPercentage,
      TenorMonths = tenorMonths,
      DownPaymentAmount = downPaymentAmount,
      PrincipalAmount = principalAmount,
      InterestRate = interestRate * 100,
      TotalPayment = totalPayment,
      MonthlyInstallment = monthlyInstallment
    };
  }
}