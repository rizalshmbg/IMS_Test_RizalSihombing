namespace IMS_Test_RizalSihombing.Models;

public class LoanCalculation
{
  // INPUT
  public decimal OTRPrice { get; set; }
  public decimal DownPaymentPercentage { get; set; }
  public int TenorMonths { get; set; }

  // CALCULATION RESULTS
  public decimal DownPaymentAmount { get; set; }
  public decimal PrincipalAmount { get; set; }
  public decimal InterestRate { get; set; }
  public decimal TotalPayment { get; set; }
  public decimal MonthlyInstallment { get; set; }
}