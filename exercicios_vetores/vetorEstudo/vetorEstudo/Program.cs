int[] meusNumeros = {1,2,3,4,5 };
int menorNum = meusNumeros[0], maiorNum= meusNumeros[0];


for(int i = 0; i < meusNumeros.Length; i++)
{
    if(meusNumeros[i] > maiorNum)
    {
        maiorNum = meusNumeros[i];

    }

    if (meusNumeros[i] < menorNum)
    {
        menorNum = meusNumeros[i];
    }
}
Console.WriteLine("maior numero:" + maiorNum);
Console.WriteLine("menor numero:" + menorNum);