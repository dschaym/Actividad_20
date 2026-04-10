int n;
Console.Write("Ingrese la cantidad de números: ");
n = int.Parse(Console.ReadLine());

int[] numeros = new int[n];

for (int i = 0; i < n; i++)
{
    Console.Write("Ingrese un número: ");
    numeros[i] = int.Parse(Console.ReadLine());
}

Console.WriteLine("Números ingresados:");
for (int i = 0; i < n; i++)
{
    Console.WriteLine(numeros[i]);
}