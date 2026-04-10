int n;
Console.Write("Ingrese la cantidad de numeros");
while (!int.TryParse(Console.ReadLine(), out n)) { }

int[] numeros = new int[n];

for (int i = 0; i < n; i++)
{
    Console.Write($"{i + 1}: ");
    while (!int.TryParse(Console.ReadLine(), out numeros[i])) { }
}

Console.WriteLine("Pares:");
for (int i = 0; i < n; i++)
{
    if (numeros[i] % 2 == 0)
        Console.WriteLine(numeros[i]);
}

Console.WriteLine("Impares:");
for (int i = 0; i < n; i++)
{
    if (numeros[i] % 2 != 0)
        Console.WriteLine(numeros[i]);
}