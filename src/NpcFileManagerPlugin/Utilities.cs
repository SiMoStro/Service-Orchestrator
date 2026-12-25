using System.Text.Json;

namespace NpcFileManagerPlugin
{
    internal class Utilities
    {
        public static ActivityOfTheDay? GetActivityOfTheDay(DateTime day)
        {
            if (NpcFileManagerPlugin.Application == null)
            {
                return null;
            }

            string npcTodayDir = Path.Combine(NpcFileManagerPlugin.Application.Environment.NpcDirectory, day.ToString("yyyyMMdd"));
            if (!Directory.Exists(npcTodayDir))
            {
                return null;
            }

            string filename = Path.Combine(npcTodayDir, "ActivityOfTheDay.json");
            if (!File.Exists(filename))
            {
                return null;
            }
            try
            {
                string content = File.ReadAllText(filename);
                ActivityOfTheDay? activity = JsonSerializer.Deserialize<ActivityOfTheDay>(content);
                return activity;
            }
            catch (Exception e)
            {
                // Log the exception or handle it as needed
                return null;
            }
        }

    }
}
