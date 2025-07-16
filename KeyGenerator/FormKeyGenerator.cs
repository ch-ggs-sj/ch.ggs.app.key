using CH.GGS.App.Security;
using CH.GGS.Base;
using CH.GGS.Base.App;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace KeyGenerator
{
    public partial class FormKeyGenerator : Form
    {
        private readonly License license = new License();

        public FormKeyGenerator()
        {
            InitializeComponent();

            CH.GGS.DGM.View.Environment.InitializeCoreData();

            CoreDataContext.KeepContextAlive = true;
            ClientDataContext.PersistantData = false;

            SetDataBinding();
        }

        private void SetDataBinding()
        {
            string[] licenseProducts = LicenseProduct.GetList().Where(lic => lic.SoftwareProduct.Name == "SimplyShipping").Select(lic => lic.LicenseType.Name.ToUpper()).Distinct().ToArray();

            comboBoxLicenseType.Items.AddRange(licenseProducts.Where(lic => !lic.Contains(License.DEMO_EXPRESSION)).ToArray());

            if (comboBoxLicenseType.Items.Count > 0)
                comboBoxLicenseType.SelectedIndex = 0;

            labelServerEditionLogin.DataBindings.Add(nameof(Label.Enabled), checkBoxServerEdition, nameof(CheckBox.Checked));
            checkBoxServerEditionLogin.DataBindings.Add(nameof(Label.Enabled), checkBoxServerEdition, nameof(CheckBox.Checked));
        }

        private void buttonCreateLicenseData_Click(object sender, System.EventArgs e)
        {
            license.ProductName = "SimplyShipping";
            license.InstallationType = checkBoxServerEdition.Checked ? License.InstallationTypes.Server : License.InstallationTypes.Desktop;
            license.LicenseType = comboBoxLicenseType.Text;
            license.TrialEnabled = false;
            license.ServerInstallationLogin = checkBoxServerEditionLogin.Checked;
            license.MaximumCountOfUsers = int.Parse(numericUpDown1.Value.ToString());
            license.HasOptionTransportRules = checkBoxOptionTransportRules.Checked;
            license.HasOptionPackageMarking = checkBoxOptionPackageMarking.Checked;
            license.ActivationDate = dateTimePicker1.Value;
            license.PeriodTimeInMonths = Convert.ToInt32(numericUpDownLicenseTimePeriod.Value);

            SaveFileDialog saveFileDialog = new SaveFileDialog
            {
                InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
                Filter = $"{Properties.Resources.SaveDialogFilter_XmlFiles}|",
                FilterIndex = 0,
                FileName = "license.xml",
                RestoreDirectory = true
            };

            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                Cursor = Cursors.WaitCursor;

                License.CreateLicenseFile(license, maskedTextBoxProductId.Text.Replace("-", string.Empty), saveFileDialog.FileName);

                Cursor = Cursors.Default;

                MessageBox.Show(Properties.Resources.Message_LicenseFileSaved, Application.ProductName, MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

            maskedTextBoxLicenseKey.Text = license.ActivationKey;
        }

        private void comboBoxLicenseType_SelectedIndexChanged(object sender, EventArgs e)
        {
            numericUpDownLicenseTimePeriod.Value = LicenseProduct.GetList(new Dictionary<string, object>() {
                { nameof(LicenseProduct.SoftwareProductId), SoftwareProduct.Get(nameof(SoftwareProduct.Name), license.ProductName).ID },
                { nameof(LicenseProduct.LicenseTypeId), LicenseType.Get(nameof(LicenseType.Name), comboBoxLicenseType.Text).ID }
            }).First().PeriodTimeInMonths;
        }
    }
}