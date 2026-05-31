using System;
using SentenceTransformers;
using SentenceTransformers.MiniLM;

class Program 
{
    static void Main() 
    {
        Console.WriteLine("Hello");
        var model = new MiniLM();
        var emb = model.Encode("Experienced software engineer with C# and .NET.");
        Console.WriteLine(emb.Length);
    }
}
