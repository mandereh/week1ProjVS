while (true)
{
    Console.WriteLine("Enter your first number:");
    double num1 = Convert.ToDouble(Console.ReadLine());
    Console.WriteLine("Enter your second number:");
    double num2 = Convert.ToDouble(Console.ReadLine());
    Console.WriteLine("Enter your Operator(+,-,/,*):");
    string myOperator = Console.ReadLine();

    if (myOperator.Length > 1)
    {
        Console.WriteLine("Please enter a valid operator");
        myOperator = Console.ReadLine();
    }
    if (myOperator == "+")
    {
        Console.WriteLine(num1 + num2);
    }
    else if (myOperator == "-")
    {
        Console.WriteLine(num1 - num2);
    }
    else if (myOperator == "*")
    {
        Console.WriteLine(num1 * num2);
    }
    else if (myOperator == "/")
    {
        Console.WriteLine(num1 / num2);
    }
    else
    {
        Console.WriteLine("Invalid Operator");
    }

    Console.WriteLine("Do you want to perform another calculation? (yes/no)");
    string answer = Console.ReadLine();
    if (answer.Trim().ToLower() != "yes")
    {
        Console.WriteLine("Calculator terminated.");
        break;
    }
}