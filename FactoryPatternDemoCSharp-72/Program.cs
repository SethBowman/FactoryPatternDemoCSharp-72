namespace FactoryPatternDemoCSharp_72;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("What type of phone do you have? (google, android, iphone)");
        var phoneType = Console.ReadLine();
        var phone = PhoneFactory.CreatePhone(phoneType);
        phone.Call();
        phone.Text();
    }
}
