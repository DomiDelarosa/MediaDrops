using MediaDrops.Model;
using MediaDrops.Services;

namespace MediaDrops.Controllers
{
   public class DownloadController
   {
      private readonly DownloadService _downloadService;

      public DownloadController(DownloadService downloadService)
      {
         _downloadService = downloadService;
      }

      public async Task<DownloadResult> DownloadAsync(Download download)
      {
         if (string.IsNullOrWhiteSpace(download.URL))
         {
            return new DownloadResult
            {
               Success = false,
               Message = "The URL cannot be empty."
            };
         }

         return await _downloadService.DownloadAsync(download);
      }
   }
}