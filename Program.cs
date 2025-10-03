
////1

static double Add(double a, double b) { return a + b; }
static double Subtract(double a, double b) { return a - b; }
static double Umn(double a, double b) { return a * b; }
static double Del(double a, double b) { return a / b; }
static double Step(double a, double b) { return Math.Pow(a, b); }

while (true)
{
    try
    {
        Console.WriteLine("Введите первое число ");
        double number1 = double.Parse(Console.ReadLine());
        Console.WriteLine("Введите второе число ");
        double number2 = double.Parse(Console.ReadLine());
        Console.WriteLine("Введите операцию ");
        string? operation = Console.ReadLine();
        double result = 0;
        switch (operation)
        {
            case "+":
                result = Add(number1, number2);
                break;
            case "-":
                result = Subtract(number1, number2);
                break;
            case "*":
                result = Umn(number2, number1);
                break;
            case "/":
                if (number2 == 0)
                    throw new DivideByZeroException("Делить на 0 нельзя");
                result = Del(number1, number2);
                break;
            case "^":
                result = Step(number1, number2);
                break;
            default:
                Console.WriteLine("Неизвестная операция");
                break;
        }
        Console.WriteLine(result);
        Console.WriteLine("Введите exit для выхода");
        string aa = Console.ReadLine();
        if (aa == "exit") break;
        else continue;

    }
    catch (FormatException)
    {
        Console.WriteLine("Нужно число");
    }
    catch (DivideByZeroException ex)
    {
        Console.WriteLine(ex.Message);
    }
    catch (Exception ex)
    {
        Console.WriteLine(ex.Message);
    }
    finally { }
}


//3
while (true)
{
    try
    {
        Console.Write("Введите делимое ");
        double delim = double.Parse(Console.ReadLine());
        double delit;
        while (true)
        {
            Console.Write("Введите делителm ");
            delit = double.Parse(Console.ReadLine());
            if (delit == 0)
            {
                Console.WriteLine("На ноль делить нельзя. Повторите ввод делителя ");
                continue;
            }
            double result = delim / delit;
            Console.WriteLine(result);
            break;
        }

        break; 
    }
    catch (FormatException)
    {
        Console.WriteLine("Введено не число");
    }
    catch (Exception ex)
    {
        Console.WriteLine(ex.Message);
    }
}


//4
while (true)
{
    try
    {

        Console.WriteLine("Введите целое число ");
        int chisl = int.Parse(Console.ReadLine());
        break;
    }
    catch
    {
        Console.WriteLine("Нужно целое число ");
    }

}

//5
// Калькулятор с ошибками

//static double Add(double a, double b) { return a + b; }
//static double Subtract(double a, double b) { return a - b; }
//static double Umn(double a, double b) { return a * b; }
//static double Del(double a, double b) { return a / b; }
//static double Step(double a, double b) { return Math.Pow(a, b); }

//while (true)
//{
//    try
//    {
//        Console.WriteLine("Введите первое число ");
//        //используем Convert.ToInt32 без проверки
//        int number1 = Convert.ToInt32(Console.ReadLine());

//        Console.WriteLine("Введите второе число ");
//        int number2 = Convert.ToInt32(Console.ReadLine());

//        Console.WriteLine("Введите операцию ");
//        string? operation = Console.ReadLine();
//        double result = 0;

//        switch (operation)
//        {
//            case "+";
//                //умножение вместо сложения
//                result = Umn(number1, number2);
//                break;
//            case "-":
//                result = Subtract(number1, number2);
//                break;
//            case "*":
//                result = Umn(number1, number2);
//                break;
//            case "/":
//                //нет проверки делителя на 0
//                result = Del(number1, number2);
//                break;
//            case "^":
//                result = Step(number1, number2);
//                break;
//            default:
//                Console.WriteLine("Неизвестная операция");
//                break;
//        }

//        Console.WriteLine(result);
//        break;
//    }
//    catch (Exception ex)
//    {
//        Console.WriteLine($"Ошибка: {ex.Message}");
//        break;
//    }
//}

//// Исправленный калькулятор

//static double Add(double a, double b) { return a + b; }
//static double Subtract(double a, double b) { return a - b; }
//static double Umn(double a, double b) { return a * b; }
//static double Del(double a, double b) { return a / b; }
//static double Step(double a, double b) { return Math.Pow(a, b); }

//while (true)
//{
//    try
//    {
//        Console.WriteLine("Введите первое число ");
//        //исправлено. обработка формата
//        double number1 = double.Parse(Console.ReadLine());

//        Console.WriteLine("Введите второе число ");
//        double number2 = double.Parse(Console.ReadLine());

//        Console.WriteLine("Введите операцию (+, -, *, /, ^) ");
//        string? operation = Console.ReadLine();
//        double result = 0;

//        switch (operation)
//        {
//            case "+":
//                //правильное сложение
//                result = Add(number1, number2);
//                break;
//            case "-":
//                result = Subtract(number1, number2);
//                break;
//            case "*":
//                result = Umn(number1, number2);
//                break;
//            case "/":
//                //добавлена проверка делителя
//                if (number2 == 0)
//                    throw new DivideByZeroException("Делить на 0 нельзя");
//                result = Del(number1, number2);
//                break;
//            case "^":
//                result = Step(number1, number2);
//                break;
//            default:
//                Console.WriteLine("Неизвестная операция");
//                continue;
//        }

//        Console.WriteLine(result);
//        break;
//    }
//    catch (FormatException)
//    {
//        Console.WriteLine("Ошибка: нужно ввести число!");
//    }
//    catch (DivideByZeroException ex)
//    {
//        Console.WriteLine(ex.Message);
//    }
//    catch (Exception ex)
//    {
//        Console.WriteLine($"Неизвестная ошибка: {ex.Message}");
//    }
//}