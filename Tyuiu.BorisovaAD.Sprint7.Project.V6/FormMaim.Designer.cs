using System.Windows.Forms.DataVisualization.Charting;
using System.Drawing;
using System.Windows.Forms;
using System.Xml.Linq;
using static System.Net.Mime.MediaTypeNames;

namespace Tyuiu.KorolkovDS.Sprint7.Project.V6
{
    partial class FormMain_KDS
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.panelDataPatient_BAD = new System.Windows.Forms.Panel();
            this.groupBoxDoctor_BAD = new System.Windows.Forms.GroupBox();
            this.buttonChange_BAD = new System.Windows.Forms.Button();
            this.buttonDelete_BAD = new System.Windows.Forms.Button();
            this.buttonSave_BAD = new System.Windows.Forms.Button();
            this.groupBoxNote_BAD = new System.Windows.Forms.GroupBox();
            this.textBoxNote_BAD = new System.Windows.Forms.TextBox();
            this.groupBoxDispY_BAD = new System.Windows.Forms.GroupBox();
            this.checkBoxDispY_BAD = new System.Windows.Forms.CheckBox();
            this.groupBoxBolList_BAD = new System.Windows.Forms.GroupBox();
            this.textBoxBolList_BAD = new System.Windows.Forms.TextBox();
            this.groupBoxAmbHeal_BAD = new System.Windows.Forms.GroupBox();
            this.checkBoxAmbHeal_BAD = new System.Windows.Forms.CheckBox();
            this.groupBoxDiagnoz_BAD = new System.Windows.Forms.GroupBox();
            this.textBoxDiagnoz_BAD = new System.Windows.Forms.TextBox();
            this.groupBoxSpec_BAD = new System.Windows.Forms.GroupBox();
            this.textBoxSpec_BAD = new System.Windows.Forms.TextBox();
            this.groupBoxFIO_BAD = new System.Windows.Forms.GroupBox();
            this.textBoxFIO_BAD = new System.Windows.Forms.TextBox();
            this.groupBoxDataPatient_BAD = new System.Windows.Forms.GroupBox();
            this.groupBoxBDay_BAD = new System.Windows.Forms.GroupBox();
            this.textBoxBDay_BAD = new System.Windows.Forms.TextBox();
            this.groupBoxOtschestvo__BAD = new System.Windows.Forms.GroupBox();
            this.textBoxOtchestvo_BAD = new System.Windows.Forms.TextBox();
            this.groupBoxName_BAD = new System.Windows.Forms.GroupBox();
            this.textBoxName_BAD = new System.Windows.Forms.TextBox();
            this.groupBoxSurName = new System.Windows.Forms.GroupBox();
            this.textBoxSurname_BAD = new System.Windows.Forms.TextBox();
            this.panelPatient_BAD = new System.Windows.Forms.Panel();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.ColumnSurname = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColumnName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColumnOtchestvo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColumnBDay = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColumnFIO = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColumnSpec = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColumnDiagnoz = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColumnBolList = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColumnNote = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.panelINF_BAD = new System.Windows.Forms.Panel();
            this.panelWorkFile_BAD = new System.Windows.Forms.Panel();
            this.groupBoxSpravka_BAD = new System.Windows.Forms.GroupBox();
            this.buttonSpravka_BAD = new System.Windows.Forms.Button();
            this.buttonAbout_BAD = new System.Windows.Forms.Button();
            this.groupBoxWorkWFile_BAD = new System.Windows.Forms.GroupBox();
            this.buttonOpenFile_BAD = new System.Windows.Forms.Button();
            this.buttonSaveFile_BAD = new System.Windows.Forms.Button();
            this.chartINF_BAD = new System.Windows.Forms.DataVisualization.Charting.Chart();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartINF_BAD)).BeginInit();
            this.SuspendLayout();
            // 
            // panelDataPatient_BAD
            // 
            this.panelDataPatient_BAD.Location = new System.Drawing.Point(0, 0);
            this.panelDataPatient_BAD.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.panelDataPatient_BAD.Name = "panelDataPatient_BAD";
            this.panelDataPatient_BAD.Size = new System.Drawing.Size(200, 80);
            this.panelDataPatient_BAD.TabIndex = 2;
            // 
            // groupBoxDoctor_BAD
            // 
            this.groupBoxDoctor_BAD.Location = new System.Drawing.Point(0, 0);
            this.groupBoxDoctor_BAD.Name = "groupBoxDoctor_BAD";
            this.groupBoxDoctor_BAD.Size = new System.Drawing.Size(200, 100);
            this.groupBoxDoctor_BAD.TabIndex = 0;
            this.groupBoxDoctor_BAD.TabStop = false;
            // 
            // buttonChange_BAD
            // 
            this.buttonChange_BAD.Location = new System.Drawing.Point(0, 0);
            this.buttonChange_BAD.Name = "buttonChange_BAD";
            this.buttonChange_BAD.Size = new System.Drawing.Size(75, 23);
            this.buttonChange_BAD.TabIndex = 0;
            // 
            // buttonDelete_BAD
            // 
            this.buttonDelete_BAD.Location = new System.Drawing.Point(0, 0);
            this.buttonDelete_BAD.Name = "buttonDelete_BAD";
            this.buttonDelete_BAD.Size = new System.Drawing.Size(75, 23);
            this.buttonDelete_BAD.TabIndex = 0;
            // 
            // buttonSave_BAD
            // 
            this.buttonSave_BAD.Location = new System.Drawing.Point(0, 0);
            this.buttonSave_BAD.Name = "buttonSave_BAD";
            this.buttonSave_BAD.Size = new System.Drawing.Size(75, 23);
            this.buttonSave_BAD.TabIndex = 0;
            // 
            // groupBoxNote_BAD
            // 
            this.groupBoxNote_BAD.Location = new System.Drawing.Point(0, 0);
            this.groupBoxNote_BAD.Name = "groupBoxNote_BAD";
            this.groupBoxNote_BAD.Size = new System.Drawing.Size(200, 100);
            this.groupBoxNote_BAD.TabIndex = 0;
            this.groupBoxNote_BAD.TabStop = false;
            // 
            // textBoxNote_BAD
            // 
            this.textBoxNote_BAD.Location = new System.Drawing.Point(0, 0);
            this.textBoxNote_BAD.Name = "textBoxNote_BAD";
            this.textBoxNote_BAD.Size = new System.Drawing.Size(100, 22);
            this.textBoxNote_BAD.TabIndex = 0;
            // 
            // groupBoxDispY_BAD
            // 
            this.groupBoxDispY_BAD.Location = new System.Drawing.Point(0, 0);
            this.groupBoxDispY_BAD.Name = "groupBoxDispY_BAD";
            this.groupBoxDispY_BAD.Size = new System.Drawing.Size(200, 100);
            this.groupBoxDispY_BAD.TabIndex = 0;
            this.groupBoxDispY_BAD.TabStop = false;
            // 
            // checkBoxDispY_BAD
            // 
            this.checkBoxDispY_BAD.Location = new System.Drawing.Point(0, 0);
            this.checkBoxDispY_BAD.Name = "checkBoxDispY_BAD";
            this.checkBoxDispY_BAD.Size = new System.Drawing.Size(104, 24);
            this.checkBoxDispY_BAD.TabIndex = 0;
            // 
            // groupBoxBolList_BAD
            // 
            this.groupBoxBolList_BAD.Location = new System.Drawing.Point(0, 0);
            this.groupBoxBolList_BAD.Name = "groupBoxBolList_BAD";
            this.groupBoxBolList_BAD.Size = new System.Drawing.Size(200, 100);
            this.groupBoxBolList_BAD.TabIndex = 0;
            this.groupBoxBolList_BAD.TabStop = false;
            // 
            // textBoxBolList_BAD
            // 
            this.textBoxBolList_BAD.Location = new System.Drawing.Point(0, 0);
            this.textBoxBolList_BAD.Name = "textBoxBolList_BAD";
            this.textBoxBolList_BAD.Size = new System.Drawing.Size(100, 22);
            this.textBoxBolList_BAD.TabIndex = 0;
            // 
            // groupBoxAmbHeal_BAD
            // 
            this.groupBoxAmbHeal_BAD.Location = new System.Drawing.Point(0, 0);
            this.groupBoxAmbHeal_BAD.Name = "groupBoxAmbHeal_BAD";
            this.groupBoxAmbHeal_BAD.Size = new System.Drawing.Size(200, 100);
            this.groupBoxAmbHeal_BAD.TabIndex = 0;
            this.groupBoxAmbHeal_BAD.TabStop = false;
            // 
            // checkBoxAmbHeal_BAD
            // 
            this.checkBoxAmbHeal_BAD.Location = new System.Drawing.Point(0, 0);
            this.checkBoxAmbHeal_BAD.Name = "checkBoxAmbHeal_BAD";
            this.checkBoxAmbHeal_BAD.Size = new System.Drawing.Size(104, 24);
            this.checkBoxAmbHeal_BAD.TabIndex = 0;
            // 
            // groupBoxDiagnoz_BAD
            // 
            this.groupBoxDiagnoz_BAD.Location = new System.Drawing.Point(0, 0);
            this.groupBoxDiagnoz_BAD.Name = "groupBoxDiagnoz_BAD";
            this.groupBoxDiagnoz_BAD.Size = new System.Drawing.Size(200, 100);
            this.groupBoxDiagnoz_BAD.TabIndex = 0;
            this.groupBoxDiagnoz_BAD.TabStop = false;
            // 
            // textBoxDiagnoz_BAD
            // 
            this.textBoxDiagnoz_BAD.Location = new System.Drawing.Point(0, 0);
            this.textBoxDiagnoz_BAD.Name = "textBoxDiagnoz_BAD";
            this.textBoxDiagnoz_BAD.Size = new System.Drawing.Size(100, 22);
            this.textBoxDiagnoz_BAD.TabIndex = 0;
            // 
            // groupBoxSpec_BAD
            // 
            this.groupBoxSpec_BAD.Location = new System.Drawing.Point(0, 0);
            this.groupBoxSpec_BAD.Name = "groupBoxSpec_BAD";
            this.groupBoxSpec_BAD.Size = new System.Drawing.Size(200, 100);
            this.groupBoxSpec_BAD.TabIndex = 0;
            this.groupBoxSpec_BAD.TabStop = false;
            // 
            // textBoxSpec_BAD
            // 
            this.textBoxSpec_BAD.Location = new System.Drawing.Point(0, 0);
            this.textBoxSpec_BAD.Name = "textBoxSpec_BAD";
            this.textBoxSpec_BAD.Size = new System.Drawing.Size(100, 22);
            this.textBoxSpec_BAD.TabIndex = 0;
            // 
            // groupBoxFIO_BAD
            // 
            this.groupBoxFIO_BAD.Location = new System.Drawing.Point(0, 0);
            this.groupBoxFIO_BAD.Name = "groupBoxFIO_BAD";
            this.groupBoxFIO_BAD.Size = new System.Drawing.Size(200, 100);
            this.groupBoxFIO_BAD.TabIndex = 0;
            this.groupBoxFIO_BAD.TabStop = false;
            // 
            // textBoxFIO_BAD
            // 
            this.textBoxFIO_BAD.Location = new System.Drawing.Point(0, 0);
            this.textBoxFIO_BAD.Name = "textBoxFIO_BAD";
            this.textBoxFIO_BAD.Size = new System.Drawing.Size(100, 22);
            this.textBoxFIO_BAD.TabIndex = 0;
            // 
            // groupBoxDataPatient_BAD
            // 
            this.groupBoxDataPatient_BAD.Location = new System.Drawing.Point(0, 0);
            this.groupBoxDataPatient_BAD.Name = "groupBoxDataPatient_BAD";
            this.groupBoxDataPatient_BAD.Size = new System.Drawing.Size(200, 100);
            this.groupBoxDataPatient_BAD.TabIndex = 0;
            this.groupBoxDataPatient_BAD.TabStop = false;
            // 
            // groupBoxBDay_BAD
            // 
            this.groupBoxBDay_BAD.Location = new System.Drawing.Point(0, 0);
            this.groupBoxBDay_BAD.Name = "groupBoxBDay_BAD";
            this.groupBoxBDay_BAD.Size = new System.Drawing.Size(200, 100);
            this.groupBoxBDay_BAD.TabIndex = 0;
            this.groupBoxBDay_BAD.TabStop = false;
            // 
            // textBoxBDay_BAD
            // 
            this.textBoxBDay_BAD.Location = new System.Drawing.Point(0, 0);
            this.textBoxBDay_BAD.Name = "textBoxBDay_BAD";
            this.textBoxBDay_BAD.Size = new System.Drawing.Size(100, 22);
            this.textBoxBDay_BAD.TabIndex = 0;
            // 
            // groupBoxOtschestvo__BAD
            // 
            this.groupBoxOtschestvo__BAD.Location = new System.Drawing.Point(0, 0);
            this.groupBoxOtschestvo__BAD.Name = "groupBoxOtschestvo__BAD";
            this.groupBoxOtschestvo__BAD.Size = new System.Drawing.Size(200, 100);
            this.groupBoxOtschestvo__BAD.TabIndex = 0;
            this.groupBoxOtschestvo__BAD.TabStop = false;
            // 
            // textBoxOtchestvo_BAD
            // 
            this.textBoxOtchestvo_BAD.Location = new System.Drawing.Point(0, 0);
            this.textBoxOtchestvo_BAD.Name = "textBoxOtchestvo_BAD";
            this.textBoxOtchestvo_BAD.Size = new System.Drawing.Size(100, 22);
            this.textBoxOtchestvo_BAD.TabIndex = 0;
            // 
            // groupBoxName_BAD
            // 
            this.groupBoxName_BAD.Location = new System.Drawing.Point(0, 0);
            this.groupBoxName_BAD.Name = "groupBoxName_BAD";
            this.groupBoxName_BAD.Size = new System.Drawing.Size(200, 100);
            this.groupBoxName_BAD.TabIndex = 0;
            this.groupBoxName_BAD.TabStop = false;
            // 
            // textBoxName_BAD
            // 
            this.textBoxName_BAD.Location = new System.Drawing.Point(0, 0);
            this.textBoxName_BAD.Name = "textBoxName_BAD";
            this.textBoxName_BAD.Size = new System.Drawing.Size(100, 22);
            this.textBoxName_BAD.TabIndex = 0;
            // 
            // groupBoxSurName
            // 
            this.groupBoxSurName.Location = new System.Drawing.Point(0, 0);
            this.groupBoxSurName.Name = "groupBoxSurName";
            this.groupBoxSurName.Size = new System.Drawing.Size(200, 100);
            this.groupBoxSurName.TabIndex = 0;
            this.groupBoxSurName.TabStop = false;
            // 
            // textBoxSurname_BAD
            // 
            this.textBoxSurname_BAD.Location = new System.Drawing.Point(0, 0);
            this.textBoxSurname_BAD.Name = "textBoxSurname_BAD";
            this.textBoxSurname_BAD.Size = new System.Drawing.Size(100, 22);
            this.textBoxSurname_BAD.TabIndex = 0;
            // 
            // panelPatient_BAD
            // 
            this.panelPatient_BAD.Location = new System.Drawing.Point(0, 0);
            this.panelPatient_BAD.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.panelPatient_BAD.Name = "panelPatient_BAD";
            this.panelPatient_BAD.Size = new System.Drawing.Size(200, 80);
            this.panelPatient_BAD.TabIndex = 1;
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeight = 29;
            this.dataGridView1.Location = new System.Drawing.Point(0, 0);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.Size = new System.Drawing.Size(240, 150);
            this.dataGridView1.TabIndex = 0;
            // 
            // ColumnSurname
            // 
            this.ColumnSurname.MinimumWidth = 6;
            this.ColumnSurname.Name = "ColumnSurname";
            this.ColumnSurname.Width = 125;
            // 
            // ColumnName
            // 
            this.ColumnName.MinimumWidth = 6;
            this.ColumnName.Name = "ColumnName";
            this.ColumnName.Width = 125;
            // 
            // ColumnOtchestvo
            // 
            this.ColumnOtchestvo.MinimumWidth = 6;
            this.ColumnOtchestvo.Name = "ColumnOtchestvo";
            this.ColumnOtchestvo.Width = 125;
            // 
            // ColumnBDay
            // 
            this.ColumnBDay.MinimumWidth = 6;
            this.ColumnBDay.Name = "ColumnBDay";
            this.ColumnBDay.Width = 125;
            // 
            // ColumnFIO
            // 
            this.ColumnFIO.MinimumWidth = 6;
            this.ColumnFIO.Name = "ColumnFIO";
            this.ColumnFIO.Width = 125;
            // 
            // ColumnSpec
            // 
            this.ColumnSpec.MinimumWidth = 6;
            this.ColumnSpec.Name = "ColumnSpec";
            this.ColumnSpec.Width = 125;
            // 
            // ColumnDiagnoz
            // 
            this.ColumnDiagnoz.MinimumWidth = 6;
            this.ColumnDiagnoz.Name = "ColumnDiagnoz";
            this.ColumnDiagnoz.Width = 125;
            // 
            // ColumnBolList
            // 
            this.ColumnBolList.MinimumWidth = 6;
            this.ColumnBolList.Name = "ColumnBolList";
            this.ColumnBolList.Width = 125;
            // 
            // ColumnNote
            // 
            this.ColumnNote.MinimumWidth = 6;
            this.ColumnNote.Name = "ColumnNote";
            this.ColumnNote.Width = 125;
            // 
            // panelINF_BAD
            // 
            this.panelINF_BAD.Location = new System.Drawing.Point(0, 0);
            this.panelINF_BAD.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.panelINF_BAD.Name = "panelINF_BAD";
            this.panelINF_BAD.Size = new System.Drawing.Size(200, 80);
            this.panelINF_BAD.TabIndex = 0;
            this.panelINF_BAD.Paint += new System.Windows.Forms.PaintEventHandler(this.panelINF_BAD_Paint);
            // 
            // panelWorkFile_BAD
            // 
            this.panelWorkFile_BAD.Location = new System.Drawing.Point(0, 0);
            this.panelWorkFile_BAD.Name = "panelWorkFile_BAD";
            this.panelWorkFile_BAD.Size = new System.Drawing.Size(200, 100);
            this.panelWorkFile_BAD.TabIndex = 0;
            // 
            // groupBoxSpravka_BAD
            // 
            this.groupBoxSpravka_BAD.Location = new System.Drawing.Point(0, 0);
            this.groupBoxSpravka_BAD.Name = "groupBoxSpravka_BAD";
            this.groupBoxSpravka_BAD.Size = new System.Drawing.Size(200, 100);
            this.groupBoxSpravka_BAD.TabIndex = 0;
            this.groupBoxSpravka_BAD.TabStop = false;
            // 
            // buttonSpravka_BAD
            // 
            this.buttonSpravka_BAD.Location = new System.Drawing.Point(0, 0);
            this.buttonSpravka_BAD.Name = "buttonSpravka_BAD";
            this.buttonSpravka_BAD.Size = new System.Drawing.Size(75, 23);
            this.buttonSpravka_BAD.TabIndex = 0;
            // 
            // buttonAbout_BAD
            // 
            this.buttonAbout_BAD.Location = new System.Drawing.Point(0, 0);
            this.buttonAbout_BAD.Name = "buttonAbout_BAD";
            this.buttonAbout_BAD.Size = new System.Drawing.Size(75, 23);
            this.buttonAbout_BAD.TabIndex = 0;
            // 
            // groupBoxWorkWFile_BAD
            // 
            this.groupBoxWorkWFile_BAD.Location = new System.Drawing.Point(0, 0);
            this.groupBoxWorkWFile_BAD.Name = "groupBoxWorkWFile_BAD";
            this.groupBoxWorkWFile_BAD.Size = new System.Drawing.Size(200, 100);
            this.groupBoxWorkWFile_BAD.TabIndex = 0;
            this.groupBoxWorkWFile_BAD.TabStop = false;
            // 
            // buttonOpenFile_BAD
            // 
            this.buttonOpenFile_BAD.Location = new System.Drawing.Point(0, 0);
            this.buttonOpenFile_BAD.Name = "buttonOpenFile_BAD";
            this.buttonOpenFile_BAD.Size = new System.Drawing.Size(75, 23);
            this.buttonOpenFile_BAD.TabIndex = 0;
            // 
            // buttonSaveFile_BAD
            // 
            this.buttonSaveFile_BAD.Location = new System.Drawing.Point(0, 0);
            this.buttonSaveFile_BAD.Name = "buttonSaveFile_BAD";
            this.buttonSaveFile_BAD.Size = new System.Drawing.Size(75, 23);
            this.buttonSaveFile_BAD.TabIndex = 0;
            // 
            // chartINF_BAD
            // 
            this.chartINF_BAD.Location = new System.Drawing.Point(0, 0);
            this.chartINF_BAD.Name = "chartINF_BAD";
            this.chartINF_BAD.Size = new System.Drawing.Size(300, 300);
            this.chartINF_BAD.TabIndex = 0;
            // 
            // FormMaim
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1295, 508);
            this.Controls.Add(this.panelINF_BAD);
            this.Controls.Add(this.panelPatient_BAD);
            this.Controls.Add(this.panelDataPatient_BAD);
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "FormMaim";
            this.Text = "Поликлиника";
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartINF_BAD)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private Panel panelDataPatient_BAD;
        private GroupBox groupBoxDataPatient_BAD;
        private GroupBox groupBoxOtschestvo__BAD;
        private GroupBox groupBoxName_BAD;
        private GroupBox groupBoxSurName;
        private GroupBox groupBoxBDay_BAD;
        private GroupBox groupBoxDoctor_BAD;
        private GroupBox groupBoxSpec_BAD;
        private GroupBox groupBoxFIO_BAD;
        private Button buttonSave_BAD;
        private GroupBox groupBoxNote_BAD;
        private GroupBox groupBoxDispY_BAD;
        private GroupBox groupBoxBolList_BAD;
        private GroupBox groupBoxAmbHeal_BAD;
        private GroupBox groupBoxDiagnoz_BAD;
        private TextBox textBoxSurname_BAD;
        private TextBox textBoxNote_BAD;
        private TextBox textBoxBolList_BAD;
        private CheckBox checkBoxAmbHeal_BAD;
        private TextBox textBoxDiagnoz_BAD;
        private TextBox textBoxSpec_BAD;
        private TextBox textBoxFIO_BAD;
        private TextBox textBoxBDay_BAD;
        private TextBox textBoxOtchestvo_BAD;
        private TextBox textBoxName_BAD;
        private Button buttonChange_BAD;
        private Button buttonDelete_BAD;
        private Panel panelPatient_BAD;
        private DataGridView dataGridView1;
        private DataGridViewTextBoxColumn ColumnSurname;
        private DataGridViewTextBoxColumn ColumnName;
        private DataGridViewTextBoxColumn ColumnOtchestvo;
        private DataGridViewTextBoxColumn ColumnBDay;
        private DataGridViewTextBoxColumn ColumnFIO;
        private DataGridViewTextBoxColumn ColumnSpec;
        private DataGridViewTextBoxColumn ColumnDiagnoz;
        private DataGridViewTextBoxColumn ColumnBolList;
        private DataGridViewTextBoxColumn ColumnNote;
        private Panel panelINF_BAD;
        private CheckBox checkBoxDispY_BAD;
        private Panel panelWorkFile_BAD;
        private GroupBox groupBoxWorkWFile_BAD;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartINF_BAD;
        private Button buttonOpenFile_BAD;
        private Button buttonSaveFile_BAD;
        private GroupBox groupBoxSpravka_BAD;
        private Button buttonSpravka_BAD;
        private Button buttonAbout_BAD;
    }
}