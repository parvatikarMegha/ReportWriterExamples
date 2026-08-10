using ceTe.DynamicPDF;
using ceTe.DynamicPDF.LayoutEngine;
//using System.Reflection.Metadata;

namespace ContactList
{
    /// <summary>
    /// Entry point for the Contact List application that generates a PDF document
    /// containing contact information using DynamicPDF's layout engine.
    /// </summary>
    internal class Program
    {
        /// <summary>
        /// Loads a layout template, populates it with contact group data, 
        /// and generates the output PDF file.
        /// </summary>
        static void Main(string[] args)
        {
            Console.WriteLine("Executing Contact List Example");
            DocumentLayout documentLayout = new DocumentLayout("../../../ContactList.dlex");

            NameValueLayoutData layoutData = new NameValueLayoutData();
            layoutData.Add("ContactGroups", ContactListExampleData.ContactGroups);

            // Layout the document using the parameters and set it's properties
            Document document = documentLayout.Layout(layoutData);
            document.Author = "DynamicPDF ReportWriter";
            document.Title = "Contact List Example";

            // Outputs the document to a file
            document.Draw("contactlist.pdf");
        }
    }
}
