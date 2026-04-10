int n;
Console.Write("Ingrese la cantidad de numeros: ");
while (!int.TryParse(Console.ReadLine(), out n)) { }
int[] a = new int[n];
int[] b = new int[n];
for (int i = 0; i < n; i++)
{
    Console.Write($"{i + 1}: ");
    while (!int.TryParse(Console.ReadLine(), out  a[i])) { }
    b [i] = a[i];
}
for (int i = 0;i < n;i++)
{
    Console.WriteLine(b[i]);
}