using iText.IO.Image;
using iText.Kernel.Geom;
using iText.Kernel.Pdf;
using iText.Layout;
using iText.Layout.Element;

namespace TIFFtoPDF
{
    public static class Program
    {
        public static void Main()
        {
            foreach (string Filename in Directory.GetFiles(Directory.GetCurrentDirectory()))
            {
                using var writer = new PdfWriter(Filename.Split(".ti")[0] + ".pdf");
                using var pdf = new PdfDocument(writer);
                using var doc = new Document(pdf);

                byte[] tiffBytes = File.ReadAllBytes(Filename);
                ImageData imageData = null!;
                int page = 1;

                while (true)
                {
                    try
                    {
                        imageData = ImageDataFactory.CreateTiff(tiffBytes, false, page, false);
                    }
                    catch
                    {
                        break;
                    }

                    var img = new Image(imageData);
                    var pageSize = new PageSize(img.GetImageWidth(), img.GetImageHeight());

                    pdf.AddNewPage(pageSize);
                    img.SetFixedPosition(pdf.GetNumberOfPages(), 0, 0);
                    doc.Add(img);

                    page++;
                }
            }
        }
    }
}