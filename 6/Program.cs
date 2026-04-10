int n;
Console.Write("Ingrese la cantidad de números: ");
while (!int.TryParse(Console.ReadLine(), out n)) { }

int[] numeros = new int[n];

for (int i = 0; i < n; i++)
{
    Console.Write($"Numero {i +1}: ");
    while (!int.TryParse(Console.ReadLine(), out numeros[i])) { }
}

int menor = numeros[0];

for (int i = 1; i < n; i++)
{
    if (numeros[i] < menor)
        menor = numeros[i];
}

Console.WriteLine("Menor: " + menor);