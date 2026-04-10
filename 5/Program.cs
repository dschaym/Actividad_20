int n;
Console.Write("Ingrese la cantidad de números: ");
n = int.Parse(Console.ReadLine());

int[] numeros = new int[n];

for (int i = 0; i < n; i++)
{
    Console.WriteLine($"Numero {i + 1}: ");
    while (!int.TryParse(Console.ReadLine(), out numeros[i])) { }
}

int mayor = numeros[0];

for (int i = 1; i < n; i++)
{
    if (numeros[i] > mayor)
        mayor = numeros[i];
}

Console.WriteLine("Mayor: " + mayor);