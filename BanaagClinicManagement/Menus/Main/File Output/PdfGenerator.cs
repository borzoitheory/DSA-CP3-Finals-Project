using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using QuestPDF.Fluent;  

namespace BanaagClinicManagement.Menus.Main.File_Output
{
    public class PdfGenerator
    {
        public void GeneratePdf(string filePath, string content)
        {
        //    var document = Document.Create(container =>
        //    {
        //        container.Page(page =>
        //        {
        //            page.Size(PageSizes.A4);
        //            page.Margin(2, Unit.Centimetre);
        //            page.PageColor(Colors.White);
        //            page.DefaultTextStyle(x => x.FontSize(12));
        //            page.Header()
        //                .Text("Banaag Clinic Management System")
        //                .SemiBold().FontSize(20).FontColor(Colors.Blue.Medium);
        //            page.Content()
        //                .PaddingVertical(1, Unit.Centimetre)
        //                .Column(column =>
        //                {
        //                    column.Spacing(5);
        //                    column.Item().Text(content);
        //                });
        //            page.Footer()
        //                .AlignCenter()
        //                .Text(x =>
        //                {
        //                    x.Span("Page ");
        //                    x.CurrentPageNumber();
        //                    x.Span(" of ");
        //                    x.TotalPages();
        //                });
        //        });
        //    });
        //    document.GeneratePdf(filePath);
        }
    }
}
