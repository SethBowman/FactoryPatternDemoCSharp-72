namespace FactoryPatternDemoCSharp_72;

public class ApplePhone : IMobilePhone
{
    public void Call()
    {
        Console.WriteLine("Making a call with an IPhone.");
    }

    public void Text()
    {
        Console.WriteLine("Texting with an IPhone.");
    }
}