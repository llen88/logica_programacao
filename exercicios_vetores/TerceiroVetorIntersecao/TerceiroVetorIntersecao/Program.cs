int[] vetor1 = { 1, 2, 3, 4 };
int[] vertor2 = { 2, 4, 6, 8 };
int[] vetor3 = new int[4];
int qntrepetidos = 0;

for (int i = 0; i< 4; i++)
{
    for (int j = 0; j < 4; j++)
    {
        int k;
        if (vetor1[i] == vertor2[j])
        {
           
            for ( k = 0; k < qntrepetidos; k++)
            { 

                if(vetor3[k] == vetor1[i])
                {
                  break;
                }
                
            }
            if(k == qntrepetidos)
            {
                vetor3[qntrepetidos] = vetor1[i];
                qntrepetidos++;
            }
        }
    }
}
for (int k = 0; k < qntrepetidos; k++)
{
    Console.WriteLine("Numero: " + vetor3[k]);
}
