namespace Ticket_Data_Aggregator
{
    internal class Program
    {
        static void Main(string[] args)
        {
            const string inputPath = @"C:\Users\user\Downloads\Tickets\Tickets";
            const string outputPath = @"C:\Users\user\Downloads\Tickets\Tickets\aggregatedTickets.txt";

            var aggregator = new TicketAggregator(inputPath, outputPath);
            aggregator.Run();

            Console.WriteLine("Press any key to close.");
            Console.ReadKey();
        }
    }
}
