namespace Polyclinic.Forms
{
    partial class FormReportWord
    {
        private System.ComponentModel.IContainer components = null;
        private Button buttonSave;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.buttonSave = new Button();
            this.SuspendLayout();
            this.buttonSave.Location = new System.Drawing.Point(50, 50);
            this.buttonSave.Size = new System.Drawing.Size(200, 40);
            this.buttonSave.Text = "Сохранить в Word";
            this.buttonSave.Click += new System.EventHandler(this.buttonSave_Click);
            this.ClientSize = new System.Drawing.Size(300, 150);
            this.Controls.Add(this.buttonSave);
            this.Text = "Отчет: Справочники (Word)";
            this.ResumeLayout(false);
        }
    }
}