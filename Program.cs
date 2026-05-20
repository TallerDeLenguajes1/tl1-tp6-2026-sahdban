// Console.WriteLine("Hello, World!");

// int a;
// int b;
// a = 10;
// b = a;

// Console.WriteLine("Valor de a: "+a);
// Console.WriteLine("Valor de b: "+b);

string? entrada = Console.ReadLine();
int i;
if (int.TryParse(entrada, out i))
{
    if (i > 0)
    {
        char[] invertir = entrada.ToCharArray();
        Array.Reverse(invertir);
        int.TryParse(invertir, out i);
        Console.WriteLine("El resultado es: "+i);          
    } 
    else
    {
        Console.WriteLine("El numero ingresado es menor que 0");          
    } 
} 
else
{
    Console.WriteLine("El valopr ingresado no es un numero");          
}