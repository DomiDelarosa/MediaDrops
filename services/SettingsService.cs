using MediaDrops.Model;

namespace MediaDrops.Services
{
   public class SettingsService
   {
      public Settings Load()
      {
         return new Settings();
      }

      public void Save(Settings settings)
      {
         // TODO: Save configuration to JSON.
      }
   }
}