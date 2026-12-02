using System;
using System.Collections.Generic;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;

namespace Polyclinic.Builders
{
    public class WordBuilder
    {
        private readonly WordprocessingDocument _document;
        private readonly Body _body;

        public WordBuilder(string filePath)
        {
            _document = WordprocessingDocument.Create(filePath, DocumentFormat.OpenXml.WordprocessingDocumentType.Document);
            var mainPart = _document.AddMainDocumentPart();
            mainPart.Document = new Document();
            _body = mainPart.Document.AppendChild(new Body());
        }

        public WordBuilder AddHeader(string text)
        {
            var para = new Paragraph(new Run(new Text(text) { Space = SpaceProcessingModeValues.Preserve }));
            para.ParagraphProperties = new ParagraphProperties(new Justification() { Val = JustificationValues.Center });
            _body.AppendChild(para);
            return this;
        }

        public WordBuilder AddText(string text)
        {
            _body.AppendChild(new Paragraph(new Run(new Text(text))));
            return this;
        }

        public WordBuilder AddTable(IEnumerable<string[]> rows, string[] headers)
        {
            var table = new Table();
            var tblProps = new TableProperties(new TableBorders(
                new TopBorder { Val = BorderValues.Single, Size = 4 },
                new BottomBorder { Val = BorderValues.Single, Size = 4 },
                new LeftBorder { Val = BorderValues.Single, Size = 4 },
                new RightBorder { Val = BorderValues.Single, Size = 4 },
                new InsideHorizontalBorder { Val = BorderValues.Single, Size = 4 },
                new InsideVerticalBorder { Val = BorderValues.Single, Size = 4 }));
            table.AppendChild(tblProps);

            var headerRow = new TableRow();
            foreach (var h in headers)
                headerRow.AppendChild(new TableCell(new Paragraph(new Run(new Text(h)))));
            table.AppendChild(headerRow);

            foreach (var row in rows)
            {
                var tableRow = new TableRow();
                foreach (var cell in row)
                    tableRow.AppendChild(new TableCell(new Paragraph(new Run(new Text(cell)))));
                table.AppendChild(tableRow);
            }

            _body.AppendChild(table);
            return this;
        }

        public void Save()
        {
            _document.MainDocumentPart.Document.Save();
            _document.Dispose();
        }
    }
}
