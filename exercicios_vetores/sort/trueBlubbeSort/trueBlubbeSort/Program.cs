

int[] numeros = { 3, 4, 5, 8, 1 };

for (int i = 0; i < numeros.Length - 1; i++)
{
    for (int j = 0; j < numeros.Length - 1 - i; j++)
    {
        if (numeros[j] > numeros[j + 1])
        {
            int aux = numeros[j];
            numeros[j] = numeros[j + 1];
            numeros[j + 1] = aux;
        }
    }
}

for (int i = 0; i < numeros.Length; i++)
{
    Console.WriteLine(numeros[i]);
}