using MediaDrops.Controllers;
using MediaDrops.Model;
using MediaDrops.Services;
using MediaDrops.Views;

namespace MediaDrops
{
   internal static class Program
   {
      [STAThread]
      static void Main()
      {
         ApplicationConfiguration.Initialize();

         // Services
         SettingsService settingsService = new();

         // Load settings
         Settings settings = settingsService.Load();

         // Services
         ProcessService processService = new();
         YtDlpService ytDlpService = new(processService, settings);
         FFmpegService ffmpegService = new(processService, settings);
         DownloadService downloadService = new(ytDlpService);

         // Controllers
         DownloadController downloadController = new(downloadService);
         SettingsController settingsController = new(settingsService);
         UpdateController updateController = new(ytDlpService);

         // Views
         Application.Run(new MainForm(
             downloadController,
             settingsController,
             updateController));
      }
   }
}