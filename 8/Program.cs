int n;
int impares = 0;
Console.Write("Ingrese la cantidad de números: ");
while (!int.TryParse(Console.ReadLine(), out n)) { }

int[] numeros = new int[n];

for (int i = 0; i < n; i++)
{
    Console.Write($"Numero {i + 1}: ");
    while (!int.TryParse(Console.ReadLine(), out numeros[i])) { }
    if (numeros[i] % 2 != 0)
        impares++;
}

Console.WriteLine("Imares: " + impares);