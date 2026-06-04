using System.Globalization;
using Ticket_Data_Aggregator.DataTypes;
using Ticket_Data_Aggregator.FileSystemInteraction;
using UglyToad.PdfPig.DocumentLayoutAnalysis;

namespace Ticket_Data_Aggregator
{
    internal class TicketAggregator
    {
        private readonly string _inputPath;
        private readonly string _outputPath;
        private IPdfReader _pdfReader = new PdfReader();
        private IFileManager _fileManager = new FileManager();
        private List<Ticket> _tickets = new();
        private Dictionary<string, CultureInfo> _cultureInfoDictionary = new()
            {
                { ".jp", new CultureInfo("ja-JP") },
                { ".fr", new CultureInfo("fr-FR") },
                { ".com", new CultureInfo("en-US") },
            };
        public TicketAggregator(string inputPath, string outputPath)
        {
            _inputPath = inputPath;
            _outputPath = outputPath;
        }
        public void Run()
        {
            CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

            DirectoryInfo inputDirectory = new DirectoryInfo(_inputPath);
            FileInfo[] inputDirectoryFiles = inputDirectory.GetFiles();
            foreach (var inputFile in inputDirectoryFiles)
            {
                if (inputFile.ToString().EndsWith(".pdf"))
                {
                    var textBlocksPdf = _pdfReader.ReadAndReturnBlocks(inputFile.FullName);
                    ConvertBlocksToTickets(textBlocksPdf);
                }
            }

            var ticketsString = string.Join("\n", _tickets);
            _fileManager.SaveStringAsTxt(_outputPath, ticketsString);
            Console.WriteLine($"Result saved to {_outputPath}");
        }
        private string ExtractCountryCode(string lastBlockPdf)
        {
            string toBeSearched = "ourCinema";
            int indexStart = lastBlockPdf.IndexOf(toBeSearched) + toBeSearched.Length;
            int indexEnd = lastBlockPdf.Length - 1 - lastBlockPdf.IndexOf(toBeSearched) - toBeSearched.Length;
            string countryCode = lastBlockPdf.Substring(indexStart, indexEnd);

            return countryCode;
        }
        private void ConvertBlocksToTickets(IEnumerable<string> textBlocksPdf)
        {
            var textBlocksTickets = textBlocksPdf.TakeLast(textBlocksPdf.Count() - 1).Take(textBlocksPdf.Count() - 2);
            var textBlockCode = textBlocksPdf.Last();

            var countryCode = ExtractCountryCode(textBlockCode);

            var toBeSearched = new Dictionary<string, string>() {
                        { "title", "Title: "},
                        { "date", "Date: "},
                        { "time", "Time: "}
                    };
            //string[] toBeSearched2 = { "Title: ", "Date: ", "Time: " };
            var stringsHolder = new Dictionary<string, string>() {
                        { "title", ""},
                        { "date", ""},
                        { "time", ""}
                    };

            foreach (var block in textBlocksTickets)
            {
                var ticketInfo = block.Split("\n");

                foreach (var info in ticketInfo)
                {
                    foreach (var key in toBeSearched.Keys)
                    {
                        if (info.IndexOf(toBeSearched[key]) != -1)
                        {
                            stringsHolder[key] = info.Substring(info.IndexOf(toBeSearched[key]) + toBeSearched[key].Length);
                        }
                    }
                }

                string title = stringsHolder["title"];
                DateTime date = DateTime.Parse(stringsHolder["date"], _cultureInfoDictionary[countryCode]);
                DateTime time = DateTime.Parse(stringsHolder["time"], _cultureInfoDictionary[countryCode]);

                _tickets.Add(new Ticket(title, date, time));
            }
        }
    }
}
