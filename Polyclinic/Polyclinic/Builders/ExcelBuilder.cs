using System;
using System.Collections.Generic;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;

namespace Polyclinic.Builders
{
    public class ExcelBuilder
    {
        private readonly SpreadsheetDocument _document;
        private readonly SheetData _sheetData;

        public ExcelBuilder(string filePath)
        {
            _document = SpreadsheetDocument.Create(filePath, SpreadsheetDocumentType.Workbook);
            var workbookPart = _document.AddWorkbookPart();
            workbookPart.Workbook = new Workbook();
            var worksheetPart = workbookPart.AddNewPart<WorksheetPart>();
            _sheetData = new SheetData();
            worksheetPart.Worksheet = new Worksheet(_sheetData);

            var sheets = workbookPart.Workbook.AppendChild(new Sheets());
            var sheet = new Sheet() { Id = workbookPart.GetIdOfPart(worksheetPart), SheetId = 1, Name = "Отчет" };
            sheets.Append(sheet);
        }

        public ExcelBuilder AddHeader(string text)
        {
            var row = new Row();
            row.AppendChild(new Cell() { CellValue = new CellValue(text), DataType = CellValues.String });
            _sheetData.AppendChild(row);
            return this;
        }

        public ExcelBuilder AddTable(IEnumerable<string[]> rows, string[] headers)
        {
            var headerRow = new Row();
            foreach (var h in headers)
                headerRow.AppendChild(new Cell() { CellValue = new CellValue(h), DataType = CellValues.String });
            _sheetData.AppendChild(headerRow);

            foreach (var row in rows)
            {
                var dataRow = new Row();
                foreach (var cell in row)
                    dataRow.AppendChild(new Cell() { CellValue = new CellValue(cell), DataType = CellValues.String });
                _sheetData.AppendChild(dataRow);
            }
            return this;
        }

        public ExcelBuilder AddTotal(string label, double total)
        {
            var row = new Row();
            row.AppendChild(new Cell() { CellValue = new CellValue(label), DataType = CellValues.String });
            row.AppendChild(new Cell() { CellValue = new CellValue(total.ToString()), DataType = CellValues.Number });
            _sheetData.AppendChild(row);
            return this;
        }

        public void Save()
        {
            _document.WorkbookPart.Workbook.Save();
            _document.Dispose();
        }
    }
}