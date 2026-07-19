using MediaDrops.Model;

namespace MediaDrops.Services
{
   public class YtDlpService
   {
      private readonly ProcessService _processService;
      private readonly Settings _settings;

      public YtDlpService(ProcessService processService, Settings settings)
      {
         _processService = processService;
         _settings = settings;
      }

      public async Task<(int ExitCode, string Output, string Error)> DownloadAsync(Download download)
      {
         string arguments = BuildArguments(download);

         return await _processService.ExecuteAsync(
             _settings.YtDlpPath,
             arguments);
      }

      public async Task<(int ExitCode, string Output, string Error)> UpdateAsync()
      {
         return await _processService.ExecuteAsync(
             _settings.YtDlpPath,
             "-U");
      }

      private string BuildArguments(Download download)
      {
         return $"\"{download.URL}\"";
      }
   }
}