
using ceTe.DynamicPDF;
using ceTe.DynamicPDF.LayoutEngine;
using ceTe.DynamicPDF.LayoutEngine.LayoutElements;

namespace SimpleSubReport
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Executing SimpleSubReport Example!");
            // Create the document's layout from a DLEX template
            DocumentLayout layoutReport = new DocumentLayout("../../../SimpleSubReport.dlex");
            RecordBox rb1 = (RecordBox)layoutReport.GetElementById("RecordBox1");
            RecordBox rb2 = (RecordBox)layoutReport.GetElementById("RecordBox2");
            RecordBox rb3 = (RecordBox)layoutReport.GetElementById("RecordBox3"); 
            RecordBox rb = (RecordBox)layoutReport.GetElementById("RecordBox5");
            if (rb != null)
            {
                rb.LayingOut += (sender, e) =>
                {
                    String severityBox = (String)e.LayoutWriter.Data["Severity"];
                    bool isOwner = severityBox.Contains("owner");
                    if (isOwner)
                    {
                        rb.TextColor = RgbColor.Red;
                        rb1.TextColor = RgbColor.Red;
                        rb2.TextColor = RgbColor.Red;
                        rb3.TextColor = RgbColor.Red;
                    }
                    else
                    {
                        rb.TextColor = RgbColor.Black;
                        rb1.TextColor = RgbColor.Black;
                        rb2.TextColor = RgbColor.Black;
                        rb3.TextColor = RgbColor.Black;
                    }
                };
            }
            NameValueLayoutData layoutData = new NameValueLayoutData();
            layoutData.Add("ProductsByCategory", SimpleSubReportExampleData.ProductsByCategory);

            // Layout the document and set it's properties
            Document document = layoutReport.Layout(layoutData);
            document.Author = "DynamicPDF ReportWriter";
            document.Title = "Simple SubReport Example";

            // Outputs the document to a file
            document.Draw("simplesubreport.pdf");
        }
    }
}
