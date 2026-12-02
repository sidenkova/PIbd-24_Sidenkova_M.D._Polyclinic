using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using MigraDoc.DocumentObjectModel;
using MigraDoc.DocumentObjectModel.Shapes.Charts;
using MigraDoc.Rendering;
using System.Collections.Generic;

namespace Polyclinic.Builders
{
    public class PdfBuilder
    {
        private readonly Document _document;
        private readonly Section _section;

        public PdfBuilder()
        {
            _document = new Document();
            _section = _document.AddSection();
        }

        public PdfBuilder AddHeader(string text)
        {
            var para = _section.AddParagraph(text);
            para.Format.Font.Bold = true;
            para.Format.Font.Size = 16;
            para.Format.Alignment = ParagraphAlignment.Center;
            return this;
        }

        public PdfBuilder AddText(string text)
        {
            _section.AddParagraph(text);
            return this;
        }

        public PdfBuilder AddPieChart(Dictionary<string, double> data, string title)
        {
            AddHeader(title);

            var chart = _section.AddChart(ChartType.Pie2D);

            chart.Width = Unit.FromCentimeter(16);
            chart.Height = Unit.FromCentimeter(12);

            var series = chart.SeriesCollection.AddSeries();
            foreach (var item in data)
                series.Add(item.Value);

            var xSeries = chart.XValues.AddXSeries();
            foreach (var item in data)
                xSeries.Add(item.Key);

            chart.DataLabel.Type = DataLabelType.Percent;

            return this;
        }

        public void Save(string filePath)
        {
            var renderer = new PdfDocumentRenderer(true) { Document = _document };
            renderer.RenderDocument();
            renderer.PdfDocument.Save(filePath);
        }
    }
}