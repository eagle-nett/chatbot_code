using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using System.IO;
using System.Text;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;
using UglyToad.PdfPig;


namespace QuanLy.Services
{
    public interface IDocumentReaderService
    {
        string ReadPdf(string filePath);
        string ReadWord(string filePath);
        string ReadExcel(string filePath);
    }

    public class DocumentReaderService : IDocumentReaderService
    {
        public string ReadPdf(string filePath)
        {
            var fullPath = GetFullPath(filePath);
            if (!File.Exists(fullPath))
                return $"[Không tìm thấy file: {fullPath}]";

            var sb = new StringBuilder();

            using (var document = PdfDocument.Open(fullPath))
            {
                foreach (var page in document.GetPages())
                {
                    sb.AppendLine(page.Text);
                }
            }

            return sb.ToString();
        }

        public string ReadWord(string filePath)
        {
            var fullPath = GetFullPath(filePath);
            if (!File.Exists(fullPath))
                return $"[Không tìm thấy file: {fullPath}]";

            var sb = new StringBuilder();
            using (WordprocessingDocument wordDoc = WordprocessingDocument.Open(fullPath, false))
            {
                var body = wordDoc.MainDocumentPart.Document.Body;
                sb.Append(body.InnerText);
            }
            return sb.ToString();
        }

        public string ReadExcel(string filePath)
        {
            var fullPath = GetFullPath(filePath);
            if (!File.Exists(fullPath))
                return $"[Không tìm thấy file: {fullPath}]";

            var sb = new StringBuilder();
            using (var fs = new FileStream(fullPath, FileMode.Open, FileAccess.Read))
            {
                IWorkbook workbook = new XSSFWorkbook(fs);
                for (int i = 0; i < workbook.NumberOfSheets; i++)
                {
                    var sheet = workbook.GetSheetAt(i);
                    sb.AppendLine($"--- Sheet: {sheet.SheetName} ---");

                    for (int r = sheet.FirstRowNum; r <= sheet.LastRowNum; r++)
                    {
                        var row = sheet.GetRow(r);
                        if (row == null) continue;

                        for (int c = row.FirstCellNum; c < row.LastCellNum; c++)
                        {
                            var cell = row.GetCell(c);
                            if (cell != null)
                                sb.Append(cell.ToString()).Append(" ");
                        }
                        sb.AppendLine();
                    }
                }
            }
            return sb.ToString();
        }

        private string GetFullPath(string fileName)
        {
            return Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads", fileName);
        }
    }
}
