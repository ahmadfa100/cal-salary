public class salaryCalculator
{
    public static SalarySlip processSalarySlip(decimal grossSalary)
    {
        var federaltax = .2m;
        var socialSecurityTax = .07m; ;
        var healthInsuance = 200m;

        var fedralTax = grossSalary * federaltax;
        var socialSecurity = grossSalary * socialSecurityTax;

        var deducation = federaltax + socialSecurity + healthInsuance;
        var netSalary = grossSalary - deducation;

        return new SalarySlip
        {
            grossSalary = grossSalary,
            FederalTax = fedralTax,
            socialSecurity = socialSecurity,
            healthInsuance = healthInsuance,
            NetSalary = netSalary
        };

    }
}

public class SalarySlip
{
    public decimal grossSalary{ get; set; }
    public decimal FederalTax{ get; set; }
    public decimal socialSecurity{ get; set; }
    public decimal healthInsuance {get; set; }
    public decimal NetSalary{ get; set; }
}