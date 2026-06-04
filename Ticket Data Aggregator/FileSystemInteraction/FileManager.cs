namespace Ticket_Data_Aggregator.FileSystemInteraction
{
    public class FileManager : IFileManager
    {
        public void SaveStringAsTxt(string pathToFile, string content)
        {
            File.WriteAllText(pathToFile, content);
        }
    }
}
