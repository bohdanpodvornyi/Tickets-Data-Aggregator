namespace Ticket_Data_Aggregator.FileSystemInteraction
{
    public interface IPdfReader
    {
        IEnumerable<string> ReadAndReturnBlocks(string pathToFile);
    }
}
