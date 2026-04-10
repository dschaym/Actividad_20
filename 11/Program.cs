int n, pos, nuevo;
Console.Write("Ingrese la cantidad de números: ");
while (!int.TryParse(Console.ReadLine(), out n)) { }

int[] numeros = new int[n];

for (int i = 0; i < n; i++)
{
    Console.Write($"Numero {i +1}: ");
    while (!int.TryParse(Console.ReadLine(), out numeros[i])) { }
}

Console.Write("Posición (recuerde empieza desde 0): ");
while (!int.TryParse(Console.ReadLine(), out pos)) { }

Console.Write("Nuevo valor: ");
while (!int.TryParse(Console.ReadLine(), out nuevo)) { }

numeros[pos] = nuevo;

for (int i = 0; i < n; i++)
{
    Console.WriteLine(numeros[i]);
}