// Console.WriteLine("Hello, World!");

// int a;
// int b;
// a = 10;
// b = a;

// Console.WriteLine("Valor de a: "+a);
// Console.WriteLine("Valor de b: "+b);

// string? entrada = Console.ReadLine();
// int i;
// if (int.TryParse(entrada, out i))
// {
//     if (i > 0)
//     {
//         char[] invertir = entrada.ToCharArray();
//         Array.Reverse(invertir);
//         int.TryParse(invertir, out i);
//         Console.WriteLine("El resultado es: "+i);          
//     } 
//     else
//     {
//         Console.WriteLine("El numero ingresado es menor que 0");          
//     } 
// } 
// else
// {
//     Console.WriteLine("El valopr ingresado no es un numero");          
// }

double num;
do
{
    Console.WriteLine("Ingrese un numero: ");
} while (!double.TryParse(Console.ReadLine(), out num));
Console.WriteLine("Su valor absoluto es: "+Math.Abs(num));
Console.WriteLine("Su cuadrado es: "+Math.Pow(num, 2));
if (num >= 0)
{
    Console.WriteLine("Su raiz cuadrada es: "+Math.Sqrt(num));
} 
else
{
    Console.WriteLine("No tiene raiz cuadrada.");
}
Console.WriteLine("Su Seno es: "+Math.Sin(num));
Console.WriteLine("Su Coseno es: "+Math.Cos(num));
Console.WriteLine("Su parte entera es: "+(int)num);
Console.WriteLine("A continuaion ingrese dos numeros: ");

double num1;
double num2;

do
{
    Console.WriteLine("Num1: ");
} while (!double.TryParse(Console.ReadLine(), out num1));
do
{
    Console.WriteLine("Num2: ");
} while (!double.TryParse(Console.ReadLine(), out num2));
Console.WriteLine("El maximo entre ambos es: "+Math.Max(num1,num2));
Console.WriteLine("El minimo entre ambos es: "+Math.Min(num1,num2));