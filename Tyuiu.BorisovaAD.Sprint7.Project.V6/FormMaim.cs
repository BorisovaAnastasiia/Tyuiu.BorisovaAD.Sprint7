using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using Tyuiu.BorisovaAD.Sprint7.Project.V6.Lib;
using static Tyuiu.BorisovaAD.Sprint7.Project.V6.Lib.DataService;

namespace Tyuiu.KorolkovDS.Sprint7.Project.V6
{
    public partial class FormMain_KDS : Form
    {
        private PatientRepository patientRepository;
        public FormMain_KDS()
        {
            InitializeComponent();
            patientRepository = new PatientRepository();
        }
        DataService ds = new DataService();
        private Patient GetPatientFromForm()
        {
            try
            {
                return new Patient
                {
                    Surname = textBoxSurname_KDS.Text.Trim(),
                    Name = textBoxName_KDS.Text.Trim(),
                    Otchestvo = textBoxOtchestvo_KDS.Text.Trim(),
                    BDay = ParseBirthDate(textBoxBDay_KDS.Text.Trim()),
                    DocFIO = textBoxFIO_KDS.Text.Trim(),
                    Spec = textBoxSpec_KDS.Text.Trim(),
                    Diagnoz = textBoxDiagnoz_KDS.Text.Trim(),
                    AmbHeal = checkBoxAmbHeal_KDS.Checked,
                    BolList = textBoxBolList_KDS.Text.Trim(),
                    Note = textBoxNote_KDS.Text.Trim()
                };
            }
            catch (FormatException ex)
            {
                MessageBox.Show($"Íåêîððåêòíûé ôîðìàò äàòû: {ex.Message}", "Îøèáêà",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Îøèáêà â äàííûõ: {ex.Message}", "Îøèáêà",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }
        }

        private DateTime ParseBirthDate(string dateText)
        {
            if (string.IsNullOrWhiteSpace(dateText))
                throw new FormatException("Äàòà ðîæäåíèÿ íå ìîæåò áûòü ïóñòîé");

            if (DateTime.TryParse(dateText, out DateTime result))
                return result;
            else
                throw new FormatException("Íåâåðíûé ôîðìàò äàòû. Èñïîëüçóéòå ÄÄ.ÌÌ.ÃÃÃÃ");
        }

        private void ClearForm()
        {
            textBoxSurname_KDS.Clear();
            textBoxName_KDS.Clear();
            textBoxOtchestvo_KDS.Clear();
            textBoxBDay_KDS.Clear();
            textBoxFIO_KDS.Clear();
            textBoxSpec_KDS.Clear();
            textBoxDiagnoz_KDS.Clear();
            textBoxBolList_KDS.Clear();
            textBoxNote_KDS.Clear();
            checkBoxAmbHeal_KDS.Checked = false;
        }
        private void RefreshDataGridView()
        {

            dataGridView1.Rows.Clear();


            var patients = patientRepository.GetAllPatients();
            foreach (var patient in patients)
            {
                AddPatientToDataGridView(patient);
            }
        }


        private void AddPatientToDataGridView(Patient patient)
        {
            int rowIndex = dataGridView1.Rows.Add();
            UpdateDataGridViewRow(rowIndex, patient);
        }
        private void UpdateDataGridViewRow(int rowIndex, Patient patient)
        {
            if (rowIndex < 0  rowIndex >= dataGridView1.Rows.Count)
                return;

            DataGridViewRow row = dataGridView1.Rows[rowIndex];

            row.Cells["ColumnSurname"].Value = patient.Surname;
            row.Cells["ColumnName"].Value = patient.Name;
            row.Cells["ColumnOtchestvo"].Value = patient.Otchestvo;
            row.Cells["ColumnBDay"].Value = patient.BDay;
            row.Cells["ColumnFIO"].Value = patient.DocFIO;
            row.Cells["ColumnSpec"].Value = patient.Spec;
            row.Cells["ColumnDiagnoz"].Value = patient.Diagnoz;
            row.Cells["ColumnBollist"].Value = patient.BolList;
            row.Cells["ColumnNote"].Value = patient.Note;


            row.Tag = patient;
        }



        private void buttonSave_KDS_Click(object sender, EventArgs e)
        {
            try
            {
                var patient = GetPatientFromForm();
                if (patient == null) return;

                patientRepository.AddPatient(patient);
                AddPatientToDataGridView(patient);
                ClearForm();
                UpdateChartFromDataGridView();

                MessageBox.Show("Ïàöèåíò óñïåøíî äîáàâëåí", "Óñïåõ",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Îøèáêà âàëèäàöèè",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Îøèáêà: {ex.Message}", "Îøèáêà",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonChange_KDS_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null  dataGridView1.CurrentRow.Index < 0)
            {
                MessageBox.Show("Âûáåðèòå ïàöèåíòà äëÿ èçìåíåíèÿ", "Ïðåäóïðåæäåíèå",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                int selectedIndex = dataGridView1.CurrentRow.Index;
                var patient = GetPatientFromForm();
                if (patient == null) return;

                if (patientRepository.UpdatePatient(selectedIndex, patient))
                {
                    UpdateDataGridViewRow(selectedIndex, patient);
                    UpdateChartFromDataGridView();
                    MessageBox.Show("Äàííûå ïàöèåíòà îáíîâëåíû", "Óñïåõ",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Îøèáêà: {ex.Message}", "Îøèáêà",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonDelete_KDS_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null || dataGridView1.CurrentRow.Index < 0)
            {
                MessageBox.Show("Âûáåðèòå ïàöèåíòà äëÿ óäàëåíèÿ", "Ïðåäóïðåæäåíèå",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var result = MessageBox.Show("Âû óâåðåíû, ÷òî õîòèòå óäàëèòü ïàöèåíòà?", "Ïîäòâåðæäåíèå",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                int selectedIndex = dataGridView1.CurrentRow.Index;
                if (patientRepository.DeletePatient(selectedIndex))
                {
                    dataGridView1.Rows.RemoveAt(selectedIndex);
                    ClearForm();
                    UpdateChartFromDataGridView();
                    MessageBox.Show("Ïàöèåíò óäàëåí", "Óñïåõ",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }
        private Dictionary<string, int> GetDiagnosisStatistics()
        {
            Dictionary<string, int> stats = new Dictionary<string, int>();

            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (row.Cells["ColumnDiagnoz"].Value != null)
                {
                    string diagnosis = row.Cells["ColumnDiagnoz"].Value.ToString().Trim();

                    if (!string.IsNullOrEmpty(diagnosis))
                    {
                        if (stats.ContainsKey(diagnosis))
                        {
                            stats[diagnosis]++;
                        }
                        else
                        {
                            stats[diagnosis] = 1;
                        }
                    }
                }
            }

            return stats;
        }

        private void UpdateChartFromDataGridView()
        {
            try
            {

                var diagnosisStats = GetDiagnosisStatistics();

                if (diagnosisStats.Count == 0)
                {

                    chartINF_KDS.Series.Clear();
                    chartINF_KDS.Titles.Clear();
                    chartINF_KDS.Titles.Add("Íåò äàííûõ î äèàãíîçàõ");
                    return;
                }


                chartINF_KDS.Series.Clear();


                Series series = new Series("Äèàãíîçû");
                series.ChartType = SeriesChartType.Column;


                series.IsValueShownAsLabel = true;
                series.LabelFormat = "{#}";
                series.Color = Color.FromArgb(65, 105, 225);


                foreach (var stat in diagnosisStats.OrderByDescending(x => x.Value))
                {
                    DataPoint point = new DataPoint();
                    point.SetValueXY(stat.Key, stat.Value);
                    point.Label = stat.Value.ToString();
                    point.ToolTip = $"{stat.Key}: {stat.Value} ïàöèåíòîâ";


                    series.Points.Add(point);
                }

                chartINF_KDS.Series.Add(series);


                if (chartINF_KDS.ChartAreas.Count > 0)
                {
                    chartINF_KDS.ChartAreas[0].AxisX.Title = "Äèàãíîçû";
                    chartINF_KDS.ChartAreas[0].AxisY.Title = "Êîëè÷åñòâî ïàöèåíòîâ";
                    chartINF_KDS.ChartAreas[0].AxisX.Interval = 1;
                    chartINF_KDS.ChartAreas[0].AxisX.LabelStyle.Angle = -45;
                    chartINF_KDS.ChartAreas[0].AxisX.LabelStyle.Font = new Font("Arial", 9);
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show($"Îøèáêà ïðè îáíîâëåíèè ãðàôèêà: {ex.Message}", "Îøèáêà",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonSaveFile_KDS_Click(object sender, EventArgs e)
        {
            SaveCsvFile();
        }

        private void SaveCsvFile()
        {
            DataService ds = new DataService();
            try
            {
                if (patientRepository.PatientCount == 0)
                {
                    MessageBox.Show("Íåò äàííûõ äëÿ ñîõðàíåíèÿ", "Èíôîðìàöèÿ",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                using (SaveFileDialog saveFileDialog = new SaveFileDialog())
                {
                    saveFileDialog.Filter = "CSV ôàéëû (*.csv)|*.csv|Òåêñòîâûå ôàéëû (*.txt)|*.txt|Âñå ôàéëû (*.*)|*.*";
                    saveFileDialog.FilterIndex = 1;
                    saveFileDialog.Title = "Ñîõðàíèòü äàííûå ïàöèåíòîâ â CSV ôàéë";
                    saveFileDialog.InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
                    saveFileDialog.RestoreDirectory = true;
                    saveFileDialog.FileName = $"Ïàöèåíòû_{DateTime.Now:yyyyMMdd_HHmm}.csv";
                    saveFileDialog.OverwritePrompt = true;
                    if (saveFileDialog.ShowDialog() == DialogResult.OK)
                    {
                        string filePath = saveFileDialog.FileName;


                        var patientsToSave = patientRepository.GetAllPatients();


                        patientRepository.SaveToCsv(filePath, patientsToSave);


                    }
                }
            }
            catch (UnauthorizedAccessException)
            {
                MessageBox.Show("Íåò ïðàâ äëÿ ñîõðàíåíèÿ ôàéëà â âûáðàííóþ ïàïêó", "Îøèáêà äîñòóïà",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Îøèáêà ïðè ñîõðàíåíèè ôàéëà: {ex.Message}", "Îøèáêà",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonOpenFile_KDS_Click(object sender, EventArgs e)
        {
            OpenCsvFile();
        }

        private void OpenCsvFile()
        {
            DataService ds = new DataService();
            try
            {
                using (OpenFileDialog openFileDialog = new OpenFileDialog())
                {
                    openFileDialog.Filter = "CSV ôàéëû (*.csv)|*.csv|Òåêñòîâûå ôàéëû (*.txt)|*.txt|Âñå ôàéëû (*.*)|*.*";
                    openFileDialog.FilterIndex = 1;
                    openFileDialog.Title = "Âûáåðèòå CSV ôàéë ñ äàííûìè ïàöèåíòîâ";
                    openFileDialog.InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
                    openFileDialog.RestoreDirectory = true;


                    openFileDialog.ShowPreview = true;

                    if (openFileDialog.ShowDialog() == DialogResult.OK)
                    {
                        string filePath = openFileDialog.FileName;


                        DialogResult confirmResult = MessageBox.Show(
                            "Òåêóùèå äàííûå áóäóò çàìåíåíû. Ïðîäîëæèòü?",
                            "Ïîäòâåðæäåíèå çàãðóçêè",
                            MessageBoxButtons.YesNo,
                            MessageBoxIcon.Question);

                        if (confirmResult == DialogResult.Yes)
                        {

                            var loadedPatients = patientRepository.LoadFromCsv(filePath);


                            patientRepository.ReplaceAllPatients(loadedPatients);


                            RefreshDataGridView();


                            UpdateChartFromDataGridView();


                        }
                    }
                }
            }
            catch (FileNotFoundException ex)
            {
                MessageBox.Show($"Ôàéë íå íàéäåí: {ex.Message}", "Îøèáêà",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Îøèáêà ïðè çàãðóçêå ôàéëà: {ex.Message}", "Îøèáêà",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonAbout_KDS_Click(object sender, EventArgs e)
        {
            MessageBox.Show($"Ðàçðàáîòàë: Êîðîëüêîâ Ä.Ñ. {Environment.NewLine}Ïðîãðàììà äëÿ ðàáîòû ñ äàííûìè ïî òèïó Ïîëèêëèíèêè{Environment.NewLine}Ñ ðàçðàáîòêîé Front-end  è Back-End ÷àñòåé", "Î ïðîãðàììå", MessageBoxButtons.OK);
        }
        private void buttonSpravka_KDS_Click(object sender, EventArgs e)
        {
            MessageBox.Show($"Êíîïêà 'Äîáàâèòü' äîáàâëÿåò äàííûå ïàöèàåíòà êîòîðûå âû ââåëè {Environment.NewLine}" +
                $"Êíîïêà 'Óäàëèòü' óäàëÿåò âûáðàííîãî âàìè ïàöèåíòà{Environment.NewLine}" +
                $"Êíîïêà 'Èçìåíèòü' èçìåíÿåò äàííûå âûáðàííîãî ïàöèåíòà, ïðåäâàðèòåëüíî ââåäèòå äàííûå êîòîðûå íóæíî èçìåíèòü â ïîëÿ ââîäà, òå êîòîðûå âû íå õîòèòå èçìåíÿòü çàïîëíèòå äàííûìè êîòîðûå óæå åñòü ó ïàöèåíòà{Environment.NewLine}" +
                $"Êíîïêà 'Ñîõðàíèòü' ñîõðàíÿåò äàííûå ðàíåå äîáàâëåííûõ ïàöèåíòîâ â ôàéë ôîðìàòà .CSV{Environment.NewLine}" +
                $"Êíîïêà 'Îòêðûòü' îòêðûâàåò ïàïêó ñ âîçìîæíîñòü âûáîðà íóæíîãî âàì ôàéëà ôîðìàòà .CSV ", "Ðóêîâîäñòâî ïîëüçîâàòåëÿ", MessageBoxButtons.OK);
        }
    }
}
