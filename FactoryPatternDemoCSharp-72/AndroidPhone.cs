namespace FactoryPatternDemoCSharp_72;

public class AndroidPhone : IMobilePhone
{
    public void Call()
    {
        Console.WriteLine("Making a call with an Android.");
    }

    public void Text()
    {
        Console.WriteLine("Texting with an Android.");
    }
}