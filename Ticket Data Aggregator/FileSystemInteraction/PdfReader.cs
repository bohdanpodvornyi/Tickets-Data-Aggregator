using UglyToad.PdfPig.DocumentLayoutAnalysis.WordExtractor;
using UglyToad.PdfPig;
using UglyToad.PdfPig.DocumentLayoutAnalysis.PageSegmenter;

namespace Ticket_Data_Aggregator.FileSystemInteraction
{
    public class PdfReader : IPdfReader
    {
        public IEnumerable<string> ReadAndReturnBlocks(string pathToFile)
        {
            using (PdfDocument document = PdfDocument.Open(pathToFile))
            {
                var page = document.GetPages().First();
                var letters = page.Letters;

                var wordExtractor = NearestNeighbourWordExtractor.Instance;
                var words = wordExtractor.GetWords(letters);

                var pageSegmenter = DocstrumBoundingBoxes.Instance;
                var textBlocks = pageSegmenter.GetBlocks(words);

                return textBlocks.Select(n => n.Text).ToList();
            }
        }
    }
}
