using System.Diagnostics;

namespace MediaDrops.Services
{
   public class ProcessService
   {
      public async Task<(int ExitCode, string Output, string Error)> ExecuteAsync(
         string fileName,
         string arguments)
      {
         ProcessStartInfo startInfo = new()
         {
            FileName = fileName,
            Arguments = arguments,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
            CreateNoWindow = true
         };

         using Process process = new()
         {
            StartInfo = startInfo
         };

         process.Start();

         string output = await process.StandardOutput.ReadToEndAsync();
         string error = await process.StandardError.ReadToEndAsync();

         await process.WaitForExitAsync();

         return (process.ExitCode, output, error);
      }
   }
}