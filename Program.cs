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

int opcion;
float num1;
float num2;
Console.WriteLine("Escriba la opcion a realizar: \n1-Sumar\n2-Restar\n3-Multiplicar\n4-Dividir\n5-Salir");
int.TryParse(Console.ReadLine(), out opcion);

while (opcion != 5)
{
    do
    {
        Console.WriteLine("Num1: ");    
    } while (!float.TryParse(Console.ReadLine(), out num1));
    do
    {
        Console.WriteLine("Num2: ");    
    } while (!float.TryParse(Console.ReadLine(), out num2));
    switch (opcion)
    {
        case 1:
            Console.WriteLine("El resultado es: "+(num1+num2));
            break;
        case 2:
            Console.WriteLine("El resultado es: "+(num1-num2));
            break;
        case 3:
            Console.WriteLine("El resultado es: "+(num1*num2));
            break;
        case 4:
            Console.WriteLine("El resultado es: "+(num1/num2));
            break;
        default:
            Console.WriteLine("Eliga una operacion valida");
            break;
    }
    Console.WriteLine("Escriba la opcion a realizar: \n1-Sumar\n2-Restar\n3-Multiplicar\n4-Dividir\n5-Salir");
    int.TryParse(Console.ReadLine(), out opcion);
} 