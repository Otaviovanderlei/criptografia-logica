class criptografia
{
    static char Tcripto(char num)
    {
        return (char)(num + 3);
    }
    static char Acripto(char num)
    {
        return (char)(num - 1);
    }
    static void Main(string[] args)
    {
        string palavra;
        Console.WriteLine("diigte a palavra pra ser crptografada:");
        palavra = Console.ReadLine();
        char[] word = new char[palavra.Length];
        for (int i = 0; i < palavra.Length; i++)
        {
            char num = palavra[i];
            if (char.IsLetter(num))
            {
                word[i] = Tcripto(num);
            }
            else
                word[i] = num;
        }
        Array.Reverse(word);
        for (int i = word.Length / 2; i < word.Length; i++)
        {
            char num = word[i];
            word[i] = Acripto(num);
        }
        Console.WriteLine(word);

    }

}



class descriptografia
{
    static char Tcripto(char num)
    {
        return (char)(num - 3);
    }
    static char Acripto(char num)
    {
        return (char)(num + 1);
    }
    static void Main(string[] args)
    {
        string palavra;
        Console.WriteLine("diigte a palavra pra ser crptografada:");
        palavra = Console.ReadLine();

        char[] word = palavra.ToCharArray();


        for (int i = word.Length / 2; i < word.Length; i++)
        {
            
            word[i] = Acripto(word[i]);
        }

        Array.Reverse(word);

        for (int i = 0; i < word.Length; i++)
        {
            
            if (char.IsLetter(word[i]))
            {
                word[i] = Tcripto(word[i]);
            }
            
        }
        Console.WriteLine(new string(word));

    }

}
