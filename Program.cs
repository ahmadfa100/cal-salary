do
{
    Console.Clear();

    Console.WriteLine("Enter your salary: ");

    var grossSalary = Convert.ToDecimal(Console.ReadLine());
    var federaltax = .2m;
    var socialSecurityTax = .07m; ;
    var healthInsuance = 200m;

    var fedralTax = grossSalary * federaltax;
    var socialSecurity = grossSalary * socialSecurityTax;

    var deducation = federaltax + socialSecurity + healthInsuance;
    var netSalary = grossSalary - deducation;

    Console.WriteLine($"Gross Salary: {grossSalary.ToString("C")} ");
    Console.WriteLine($"Federal Tax (20%): {federaltax.ToString("C")} ");
    Console.WriteLine($"Social Security (7%): {socialSecurity.ToString("C")} ");
    Console.WriteLine($"Health Insurance: {healthInsuance.ToString("C")} ");
    Console.WriteLine("============================");
    Console.WriteLine($"Net Salary: {netSalary.ToString("C")} ");

    Console.ReadKey();
}
while (true);