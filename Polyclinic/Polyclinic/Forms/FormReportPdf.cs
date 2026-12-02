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
    public partial class FormReportPdf : Form
    {
        private readonly IVisitRepository _visitRepo;

        public FormReportPdf(IVisitRepository visitRepo)
        {
            InitializeComponent();
            _visitRepo = visitRepo;
        }

        private void buttonSave_Click(object sender, EventArgs e)
        {
            using (SaveFileDialog sfd = new SaveFileDialog { Filter = "PDF Document|*.pdf" })
            {
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        var report = new ReportPdf(_visitRepo);
                        report.Generate(sfd.FileName);
                        MessageBox.Show("Отчет PDF сохранен!", "Успех");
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