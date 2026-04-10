int n;
Console.Write("Ingrese la cantidad de números: ");
n = int.Parse(Console.ReadLine());

int[] numeros = new int[n];

for (int i = 0; i < n; i++)
{
    Console.Write($"Número {i + 1}: ");
    numeros[i] = int.Parse(Console.ReadLine());
}

Console.WriteLine("Números ingresados:");
for (int i = n - 1; i >= 0; i--)
{
    Console.WriteLine(numeros[i]);
}