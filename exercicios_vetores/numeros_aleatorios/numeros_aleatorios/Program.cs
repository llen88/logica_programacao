int[] NumerosAleatorio = new int[16];
int numerosPares = 0, numerosImpares=0;


Random aleatorio = new Random();
//criar vetor com numeros aleatorios
for (int i = 0; i <=15; i++)
{
    NumerosAleatorio[i] = aleatorio.Next(1,100);
}
//imprimir vetor
for(int i = 0; i <= 15; i++){
    Console.WriteLine(NumerosAleatorio[i]);
}

//verificar quantos são pares e impares
for (int i = 0;i <= 15; i++)
{
    if(NumerosAleatorio[i]%2== 0)
    {
        numerosPares = numerosPares + 1;
    }
    else
    {
        numerosImpares = numerosImpares + 1;
    }
}

 Console.WriteLine("numeros pares: "+numerosPares+" numeros impares:"+ numerosImpares);