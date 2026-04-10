int n, aux;
Console.Write("Ingrese la cantidad de numeros: ");
while (!int.TryParse(Console.ReadLine(), out n)) { }

int[] numeros = new int[n];

for (int i = 0; i < n; i++)
{
    Console.Write($"{i+1}: ");
    while (!int.TryParse(Console.ReadLine(), out numeros[i])) { }
}

for (int i = 0; i < n - 1; i++)
{
    for (int j = i + 1; j < n; j++)
    {
        if (numeros[i] > numeros[j])
        {
            aux = numeros[i];
            numeros[i] = numeros[j];
            numeros[j] = aux;
        }
    }
}

for (int i = 0; i < n; i++)
{
    Console.WriteLine(numeros[i]);
}