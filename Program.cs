namespace DZ_ISRPO_LABA_6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //{
            //    //Задание 1
            //    Console.WriteLine("Поддерживаемые операции: +, -, *, /, ^");
            //    Console.WriteLine("Введите 'exit' для выхода.");

            //    while (true)
            //    {
            //        Console.Write("Введите первое число: ");
            //        string input1 = Console.ReadLine();
            //        if (input1?.ToLower() == "exit") break;

            //        Console.Write("Введите операцию (+, -, *, /, ^): ");
            //        string op = Console.ReadLine();
            //        if (op?.ToLower() == "exit") break;

            //        Console.Write("Введите второе число: ");
            //        string input2 = Console.ReadLine();
            //        if (input2?.ToLower() == "exit") break;


            //        if (!double.TryParse(input1, out double a) || !double.TryParse(input2, out double b))
            //        {
            //            Console.WriteLine("Ошибка: введите корректные числа.");
            //            continue;
            //        }


            //        double? result = null;
            //        switch (op)
            //        {
            //            case "+":
            //                result = Add(a, b);
            //                break;
            //            case "-":
            //                result = Subtract(a, b);
            //                break;
            //            case "*":
            //                result = Multiply(a, b);
            //                break;
            //            case "/":
            //                if (b == 0)
            //                {
            //                    Console.WriteLine("Ошибка: деление на ноль!");
            //                    continue;
            //                }
            //                result = Divide(a, b);
            //                break;
            //            case "^":
            //                result = Power(a, b);
            //                break;
            //            default:
            //                Console.WriteLine("Ошибка: неизвестная операция. Используйте +, -, *, /, ^");
            //                continue;
            //        }

            //        if (result.HasValue)
            //        {
            //            Console.WriteLine($"Результат: {a} {op} {b} = {result}");
            //        }
            //    }

            //    Console.WriteLine("Калькулятор завершён. До свидания!");
            //}

            //static double Add(double a, double b) => a + b;
            //static double Subtract(double a, double b) => a - b;
            //static double Multiply(double a, double b) => a * b;
            //static double Divide(double a, double b) => a / b;
            //static double Power(double a, double b) => Math.Pow(a, b);



            //Задание 3
            //Console.Write("Введите делимое: ");
            //string input = Console.ReadLine();

            //if (!double.TryParse(input, out double dividend))
            //{
            //    Console.WriteLine("Ошибка: делимое должно быть числом.");
            //    return;
            //}

            //double divisor;
            //while (true)
            //{
            //    Console.Write("Введите делитель: ");
            //    string inputD = Console.ReadLine();

            //    if (!double.TryParse(inputD, out divisor))
            //    {
            //        Console.WriteLine("Ошибка: делитель должен быть числом. Повторите ввод.");
            //        continue;
            //    }

            //    if (divisor == 0)
            //    {
            //        Console.Write("На ноль делить нельзя. Повторите ввод делителя: ");
            //        continue;
            //    }


            //    break;
            //}

            //double result = dividend / divisor;
            //Console.WriteLine($"Результат: {dividend} / {divisor} = {result}");



            //Задание 4
            //int number = 0;
            //bool isValid = false;

            //while (!isValid)
            //{
            //    Console.Write("Введите целое число: ");
            //    string input = Console.ReadLine();

            //    try
            //    {

            //        if (string.IsNullOrWhiteSpace(input))
            //        {

            //            throw new FormatException("Пустой ввод.");
            //        }

            //        number = int.Parse(input);
            //        isValid = true; 
            //    }
            //    catch (FormatException)
            //    {
            //        Console.WriteLine("Ошибка: введено не число. Повторите ввод.");
            //    }
            //    catch (OverflowException)
            //    {
            //        Console.WriteLine("Ошибка: число слишком большое или слишком маленькое. Повторите ввод.");
            //    }
            //}

            //Console.WriteLine($"Вы ввели корректное число: {number}");

        }
    }
}

   
