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
    public partial class FormReportExcel : Form
    {
        private readonly IVisitRepository _visitRepo;
        private readonly IDoctorRepository _doctorRepo;

        public FormReportExcel(IVisitRepository visitRepo, IDoctorRepository doctorRepo)
        {
            InitializeComponent();
            _visitRepo = visitRepo;
            _doctorRepo = doctorRepo;
        }

        private void buttonSave_Click(object sender, EventArgs e)
        {
            using (SaveFileDialog sfd = new SaveFileDialog { Filter = "Excel Document|*.xlsx" })
            {
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        var report = new ReportExcel(_visitRepo, _doctorRepo);
                        report.Generate(sfd.FileName, dateTimePickerFrom.Value, dateTimePickerTo.Value);
                        MessageBox.Show("Отчет Excel сохранен!", "Успех");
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