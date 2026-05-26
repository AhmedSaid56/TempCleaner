using System;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Forms;
using TempCleaner_Business.Services;

namespace TempCleaner
{
    public partial class MainForm : Form
    {

        public MainForm()
        {
            InitializeComponent();
        }

        private async void btnCleanTemporaryFiles_Click(object sender, EventArgs e)
        {
            await RunCleaningProcessAsync();
        }

        #region Helper Methods

        private async Task RunCleaningProcessAsync()
        {
            try
            {
                StartCleaningUI();

                await CleanWindowsTempAsync();

                UpdateProgress(33);

                await CleanUserTempAsync();

                UpdateProgress(66);

                await CleanPrefetchAsync();

                UpdateProgress(100);

                ShowSuccessMessage();
            }
            catch (Exception ex)
            {
                ShowErrorMessage(ex.Message);
            }
            finally
            {
                FinishCleaningUI();
            }
        }

        private void StartCleaningUI()
        {
            btnCleanTemporaryFiles.Enabled = false;

            progressBar1.Value = 0;

            labelPercent.Text = "0%";
        }

        private void FinishCleaningUI()
        {
            btnCleanTemporaryFiles.Enabled = true;
        }

        private void UpdateProgress(int value)
        {
            progressBar1.Value = value;

            labelPercent.Text = $"{value}%";
        }

        private async Task CleanWindowsTempAsync()
        {
            string windowsTemp =
                @"C:\Windows\Temp";

            await Task.Run(() =>
            {
                CleanerService.Clean(windowsTemp);
            });
        }

        private async Task CleanUserTempAsync()
        {
            string userTemp =
                Path.GetTempPath();

            await Task.Run(() =>
            {
                CleanerService.Clean(userTemp);
            });
        }

        private async Task CleanPrefetchAsync()
        {
            string prefetch =
                @"C:\Windows\Prefetch";

            await Task.Run(() =>
            {
                CleanerService.Clean(prefetch);
            });
        }

        private void ShowSuccessMessage()
        {
            MessageBox.Show(
                "Cleaning completed successfully.",
                "Success",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }

        private void ShowErrorMessage(string message)
        {
            MessageBox.Show(
                message,
                "Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error
            );
        }

        #endregion
       
    }
}