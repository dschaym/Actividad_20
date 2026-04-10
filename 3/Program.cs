int n;
Console.Write("Ingrese la cantidad de números: ");
n = int.Parse(Console.ReadLine());

int[] numeros = new int[n];
int suma = 0;

for (int i = 0; i < n; i++)
{
    Console.WriteLine($"Numero {i + 1}: ");
    while (!int.TryParse(Console.ReadLine(), out numeros[i])) { }
    suma += numeros[i];
}

Console.WriteLine("Suma: " + suma);