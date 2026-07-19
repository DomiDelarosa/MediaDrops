using MediaDrops.Model;

namespace MediaDrops.Services
{
   public class DownloadService
   {
      private readonly YtDlpService _ytDlpService;

      public DownloadService(YtDlpService ytDlpService)
      {
         _ytDlpService = ytDlpService;
      }

      public async Task<DownloadResult> DownloadAsync(Download download)
      {
         var result = await _ytDlpService.DownloadAsync(download);

         return new DownloadResult
         {
            Success = result.ExitCode == 0,
            Message = result.ExitCode == 0
                 ? "Download completed successfully."
                 : result.Error
         };
      }
   }
}