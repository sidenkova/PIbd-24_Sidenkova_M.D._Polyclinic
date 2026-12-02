using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Polyclinic.Builders;
using Polyclinic.Repositories;

namespace Polyclinic.Reports
{
    public class ReportPdf
    {
        private readonly IVisitRepository _visitRepo;

        public ReportPdf(IVisitRepository visitRepo)
        {
            _visitRepo = visitRepo;
        }

        public void Generate(string filePath)
        {
            var visits = _visitRepo.ReadVisits().ToList();

            var data = visits
                .GroupBy(v => v.Symptoms.ToString())
                .Select(g => new { Symptom = g.Key, Count = g.Count() })
                .ToDictionary(x => x.Symptom, x => (double)x.Count);

            var builder = new PdfBuilder();
            builder.AddHeader("Статистика посещений по симптомам");
            builder.AddPieChart(data, "Распределение симптомов");
            builder.Save(filePath);
        }
    }
}
