

using ceTe.DynamicPDF;
using ceTe.DynamicPDF.LayoutEngine;

namespace SimpleReportWithCoverPage
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Executing SimpleReportWithCoverPage Example!");
            DocumentLayout layoutReport = new DocumentLayout("../../../SimpleReportWithCoverPage.dlex");

            NameValueLayoutData layoutData = new NameValueLayoutData();
            layoutData.Add("ReportCreatedFor", "Alex Smith");
            layoutData.Add("Products", SimpleReportWithCoverPageExampleData.Products);

            // Layout the document and set it's properties
            Document document = layoutReport.Layout(layoutData);
            document.Author = "DynamicPDF ReportWriter";
            document.Title = "Simple Report Example";

            // Outputs the document to a file
            document.Draw("simpleReportWithCoverPage.pdf");
        }
    }
}
