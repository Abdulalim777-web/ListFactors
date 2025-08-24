  static   void Factor(int number)
{

    for (int i = 1; i <= number; i++)
    {

        if (number % i == 0)
        {
            Console.Write(i + " ");
        }
    }
}
int number =int.Parse(Console.ReadLine()!);
Factor(number); 