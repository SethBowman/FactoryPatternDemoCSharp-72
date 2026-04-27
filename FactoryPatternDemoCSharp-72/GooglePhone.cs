namespace FactoryPatternDemoCSharp_72;

public class GooglePhone: IMobilePhone
{
    public void Call()
    {
        Console.WriteLine("Making a call with a Google phone.");
    }

    public void Text()
    {
        Console.WriteLine("Texting with a Google phone.");
    }
}