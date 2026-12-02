using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Polyclinic.Reports;
using Polyclinic.Repositories;

namespace Polyclinic.Forms
{
    public partial class FormReportWord : Form
    {
        private readonly IPatientRepository _patientRepo;
        private readonly IDoctorRepository _doctorRepo;

        public FormReportWord(IPatientRepository patientRepo, IDoctorRepository doctorRepo)
        {
            InitializeComponent();
            _patientRepo = patientRepo;
            _doctorRepo = doctorRepo;
        }

        private void buttonSave_Click(object sender, EventArgs e)
        {
            using (SaveFileDialog sfd = new SaveFileDialog { Filter = "Word Document|*.docx" })
            {
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        var report = new ReportWord(_patientRepo, _doctorRepo);
                        report.Generate(sfd.FileName);
                        MessageBox.Show("Отчет Word сохранен!", "Успех");
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Ошибка: " + ex.Message, "Ошибка");
                    }
                }
            }
        }
    }
}
