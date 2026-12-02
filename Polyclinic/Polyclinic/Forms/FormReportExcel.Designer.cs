namespace Polyclinic.Forms
{
    partial class FormReportExcel
    {
        private System.ComponentModel.IContainer components = null;
        private DateTimePicker dateTimePickerFrom;
        private DateTimePicker dateTimePickerTo;
        private Button buttonSave;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.dateTimePickerFrom = new DateTimePicker();
            this.dateTimePickerTo = new DateTimePicker();
            this.buttonSave = new Button();
            this.SuspendLayout();

            this.dateTimePickerFrom.Location = new System.Drawing.Point(20, 20);
            this.dateTimePickerFrom.Size = new System.Drawing.Size(200, 23);
            this.dateTimePickerFrom.Format = DateTimePickerFormat.Short;

            this.dateTimePickerTo.Location = new System.Drawing.Point(20, 60);
            this.dateTimePickerTo.Size = new System.Drawing.Size(200, 23);
            this.dateTimePickerTo.Format = DateTimePickerFormat.Short;

            this.buttonSave.Location = new System.Drawing.Point(20, 110);
            this.buttonSave.Size = new System.Drawing.Size(200, 40);
            this.buttonSave.Text = "Сохранить в Excel";
            this.buttonSave.Click += new System.EventHandler(this.buttonSave_Click);

            this.ClientSize = new System.Drawing.Size(250, 180);
            this.Controls.Add(this.dateTimePickerFrom);
            this.Controls.Add(this.dateTimePickerTo);
            this.Controls.Add(this.buttonSave);
            this.Text = "Отчет: Операции (Excel)";
            this.ResumeLayout(false);
        }
    }
}