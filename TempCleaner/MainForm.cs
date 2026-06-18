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

                UpdateUiAndProgress(14, @"C:\Windows\Temp");

                await CleanUserTempAsync();

                UpdateUiAndProgress(29, Path.GetTempPath().ToString());

                await CleanPrefetchAsync();

                UpdateUiAndProgress(43, @"C:\Windows\Prefetch");

                await CleanWindowsUpdateCacheAsync();

                UpdateUiAndProgress(59, @"C:\Windows\SoftwareDistribution\Download");

                await CleanDirectXShaderCacheAsync();

                UpdateUiAndProgress(82, Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                    "D3DSCache"));

                await CleanMinidumpAsync();

                UpdateUiAndProgress(100, @"C:\Windows\Minidump");

                ShowSuccessMessage();
            }
            catch (Exception ex)
            {
                ShowErrorMessage(ex.Message);
            }

        }

        private void StartCleaningUI()
        {
            btnCleanTemporaryFiles.Enabled = false;

            progressBar1.Value = 0;

            labelPercent.Text = "0%";
        }

        private void UpdateUiAndProgress(int value, string filePath)
        {
            lblCleaningFilePath.Text = filePath;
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

        private async Task CleanWindowsUpdateCacheAsync()
        {
            string updateCache =
                @"C:\Windows\SoftwareDistribution\Download";

            await Task.Run(() =>
            {
                CleanerService.Clean(updateCache);
            });
        }

        private async Task CleanDirectXShaderCacheAsync()
        {
            string directXCache =
                Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                    "D3DSCache");

            await Task.Run(() =>
            {
                CleanerService.Clean(directXCache);
            });
        }

        private async Task CleanMinidumpAsync()
        {
            string minidump =
                @"C:\Windows\Minidump";

            await Task.Run(() =>
            {
                CleanerService.Clean(minidump);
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

            this.Close();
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