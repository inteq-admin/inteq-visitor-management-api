using QuestPDF.Infrastructure;
using QuestPDF.Fluent;
using QuestPDF.Helpers;


namespace VisitorManagement.Infrastructure.Utilities
{
    public class QrPdfDocument : IDocument
    {
        private readonly byte[] _qrImageBytes;

        public QrPdfDocument(byte[] qrImageBytes)
        {
            _qrImageBytes = qrImageBytes;
        }

        public DocumentMetadata GetMetadata() => DocumentMetadata.Default;

        public void Compose(IDocumentContainer container)
        {
            //container.Page(page =>
            //{
            //    page.Size(PageSizes.A4);
            //    page.Margin(30);
            //    page.Content().AlignCenter().Image(_qrImageBytes);
            //});

            //container.Page(page =>
            //{
            //    page.Size(PageSizes.A4);
            //    page.Margin(10); // 10 points margin all around
            //    page.Content()
            //        .PaddingTop(100)
            //        .AlignCenter().Height(350).Width(250)
            //        .Image(_qrImageBytes);
            //});


            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(10);
                page.Content().Column(col =>
                {
                    col.Item().PaddingTop(100); // Equivalent of SpacingBefore
                    col.Item().AlignCenter().Height(350).Width(250).Image(_qrImageBytes);
                    col.Item().PaddingBottom(20); // Optional spacing after image
                });
            });
        }
    }
}
