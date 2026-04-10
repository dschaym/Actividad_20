int n, valor, contador = 0;
Console.Write("Ingrese la cantidad de números: ");
while (!int.TryParse(Console.ReadLine(), out n)) { }

int[] numeros = new int[n];

for (int i = 0; i < n; i++)
{
    Console.Write($"Numero {i + 1}: ");
    while (!int.TryParse(Console.ReadLine(), out numeros[i])) { }
}

Console.Write("Valor: ");
while (!int.TryParse(Console.ReadLine(), out valor)) { }

for (int i = 0; i < n; i++)
{
    if (numeros[i] == valor)
        contador++;
}

Console.WriteLine("Repeticiones: " + contador);