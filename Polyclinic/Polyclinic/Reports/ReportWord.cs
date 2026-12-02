using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Polyclinic.Builders;
using Polyclinic.Repositories;

namespace Polyclinic.Reports
{
    public class ReportWord
    {
        private readonly IPatientRepository _patientRepo;
        private readonly IDoctorRepository _doctorRepo;

        public ReportWord(IPatientRepository patientRepo, IDoctorRepository doctorRepo)
        {
            _patientRepo = patientRepo;
            _doctorRepo = doctorRepo;
        }

        public void Generate(string filePath)
        {
            var builder = new WordBuilder(filePath);
            builder.AddHeader("Отчет по справочникам");

            var patients = _patientRepo.ReadPatients().ToList();
            if (patients.Any())
            {
                builder.AddText("Пациенты:");
                var rows = patients.Select(p => new[] { p.FullName, p.Phone, p.BirthDate.ToShortDateString() });
                builder.AddTable(rows, new[] { "ФИО", "Телефон", "Дата рождения" });
            }

            var doctors = _doctorRepo.ReadDoctors().ToList();
            if (doctors.Any())
            {
                builder.AddText("Врачи:");
                var rows = doctors.Select(d => new[] { d.FullName, d.Specialization.ToString(), d.Phone });
                builder.AddTable(rows, new[] { "ФИО", "Специализация", "Телефон" });
            }

            builder.Save();
        }
    }
}