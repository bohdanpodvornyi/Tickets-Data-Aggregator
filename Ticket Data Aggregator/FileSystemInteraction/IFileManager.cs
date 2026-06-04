namespace Ticket_Data_Aggregator.FileSystemInteraction
{
    public interface IFileManager
    {
        void SaveStringAsTxt(string pathToFile, string content);
    }
}
