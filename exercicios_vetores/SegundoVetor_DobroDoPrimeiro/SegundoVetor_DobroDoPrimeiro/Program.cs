    // See https://aka.ms/new-console-template for more information
    int[] PrimeiroVetor = new int[4];
    int[] SegundoVetor = new int[4];
//criar primeiro vetor
    for (int i = 0; i<=3; i++)
    {
    Console.WriteLine("Digite um numero");
    PrimeiroVetor[i]=  int.Parse(Console.ReadLine());   
    }                                       
    //guardar valores dobrados em um  segundo
    for (int i = 0; i <= 3; i++)
    {
    SegundoVetor[i]= PrimeiroVetor[i]*2;
    }
    //imprimir
Console.WriteLine("Primeiro Vetor");

    for (int i = 0; i <= 3; i++)
    {
       Console.WriteLine( PrimeiroVetor[i]);
    }
Console.WriteLine("Segundo Vetor(dobrado do primeiro");
Console.WriteLine("Primeiro Vetor");

for (int i = 0; i <= 3; i++)
{
    Console.WriteLine(SegundoVetor[i]);
}



