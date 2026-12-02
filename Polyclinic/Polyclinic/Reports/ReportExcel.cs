using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Polyclinic.Builders;
using Polyclinic.Repositories;

namespace Polyclinic.Reports
{
    public class ReportExcel
    {
        private readonly IVisitRepository _visitRepo;
        private readonly IDoctorRepository _doctorRepo;

        public ReportExcel(IVisitRepository visitRepo, IDoctorRepository doctorRepo)
        {
            _visitRepo = visitRepo;
            _doctorRepo = doctorRepo;
        }

        public void Generate(string filePath, DateTime from, DateTime to)
        {
            var builder = new ExcelBuilder(filePath);
            builder.AddHeader($"Отчет по посещениям с {from:dd.MM.yyyy} по {to:dd.MM.yyyy}");

            var visits = _visitRepo.ReadVisits(from, to).ToList();
            var doctors = _doctorRepo.ReadDoctors().ToList();

            var rows = visits.Select(v => new[]
            {
                v.Id.ToString(),
                v.VisitDate.ToShortDateString(),
                doctors.FirstOrDefault(d => d.Id == v.DoctorId)?.FullName ?? "Неизвестно",
                v.Symptoms.ToString()
            });

            builder.AddTable(rows, new[] { "ID", "Дата", "Врач", "Симптомы" });
            builder.AddTotal("Всего посещений:", visits.Count);

            builder.Save();
        }
    }
}