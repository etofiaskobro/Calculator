Console.Write("write first num:");
int n1 = int.Parse(Console.ReadLine());

Console.Write("write second num:");
int n2 = int.Parse(Console.ReadLine());

Console.Write("write operator:");
char op = Console.ReadKey().KeyChar;

Console.WriteLine();

int result = 0;
bool valid = true;

switch(op)
{
    case '+':
        result = n1 + n2;
        break;
    case '-':
        result = n1 - n2;
        break;
    case '*':
        result = n1 * n2; 
        break;
    case '/':
        if (n2 != 0)
        {
            result = n1 / n2;
        }
       else
        {
            Console.WriteLine("Wrong num");
            valid = false;
        }
        break;
    default:
        Console.WriteLine("Unknown operation");
        valid = false;
        break;
}
if (valid) ;
{
    Console.WriteLine($"Result:{op} {n2} = {result}");
}