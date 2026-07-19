using MediaDrops.Controllers;
using MediaDrops.Model;

namespace MediaDrops.Views
{
   public partial class MainForm : Form
   {
      private readonly DownloadController _downloadController;
      private readonly SettingsController _settingsController;
      private readonly UpdateController _updateController;

      public MainForm(
          DownloadController downloadController,
          SettingsController settingsController,
          UpdateController updateController)
      {
         InitializeComponent();

         _downloadController = downloadController;
         _settingsController = settingsController;
         _updateController = updateController;

         LoadSettings();
      }

      private void LoadSettings()
      {
         Settings settings = _settingsController.Load();

         txtOutputPath.Text = settings.DownloadFolder;
      }

      private async void btnDownload_Click(object sender, EventArgs e)
      {
         Download download = new()
         {
            URL = txtUrl.Text,
            OutPutPath = txtOutputPath.Text
         };

         DownloadResult result = await _downloadController.DownloadAsync(download);

         MessageBox.Show(
             result.Message,
             "MediaDrops",
             MessageBoxButtons.OK,
             result.Success
                 ? MessageBoxIcon.Information
                 : MessageBoxIcon.Error);
      }

      private async void btnUpdate_Click(object sender, EventArgs e)
      {
         bool success = await _updateController.UpdateAsync();

         MessageBox.Show(
             success
                 ? "yt-dlp updated successfully."
                 : "Failed to update yt-dlp.",
             "MediaDrops");
      }

      private void btnSettings_Click(object sender, EventArgs e)
      {
         Settings settings = new()
         {
            DownloadFolder = txtOutputPath.Text
         };

         _settingsController.Save(settings);

         MessageBox.Show("Settings saved.");
      }

      private void btnBrowse_Click(object sender, EventArgs e)
      {
         using FolderBrowserDialog dialog = new();

         if (dialog.ShowDialog() == DialogResult.OK)
         {
            txtOutputPath.Text = dialog.SelectedPath;
         }
      }
   }
}