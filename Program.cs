do
{
   Console.Clear();

    Console.WriteLine("Enter your salary: ");

    var grossSalary = Convert.ToDecimal(Console.ReadLine());
    
    var salarySlip = salaryCalculator.processSalarySlip(grossSalary);

    Console.WriteLine($"Gross Salary: {salarySlip.grossSalary.ToString("C")} ");
    Console.WriteLine($"Federal Tax (20%): {salarySlip.FederalTax.ToString("C")} ");
    Console.WriteLine($"Social Security (7%): {salarySlip.socialSecurity.ToString("C")} ");
    Console.WriteLine($"Health Insurance: {salarySlip.healthInsuance.ToString("C")} ");
    Console.WriteLine("============================");
    Console.WriteLine($"Net Salary: {salarySlip.NetSalary.ToString("C")} ");

    Console.ReadKey();
}
while (true);