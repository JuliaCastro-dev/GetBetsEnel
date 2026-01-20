

using BotEnel.Selenium;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Iniciando bot...");

        var bot = new GetDebts();
        bot.Executar();

        Console.WriteLine("Finalizado.");
    }
}
