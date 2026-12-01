using Analogy.LogViewer.Template.Managers;
using Microsoft.Extensions.Logging;
using System;
using System.IO;
using System.Text.Json;

namespace Analogy.LogViewer.gRPC.Managers
{
    public class UserSettingsManager
    {
        private static readonly Lazy<UserSettingsManager> _instance =
            new Lazy<UserSettingsManager>(() => new UserSettingsManager());
        public static UserSettingsManager UserSettings { get; set; } = _instance.Value;
        public string GRPCFileSetting { get; private set; } = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Analogy.LogViewer", "AnalogyGRPCSettings.json");
        public GRPCSettings Settings { get; set; }

        public UserSettingsManager()
        {
            if (File.Exists(GRPCFileSetting))
            {
                try
                {
                    string data = File.ReadAllText(GRPCFileSetting);
                    Settings = JsonSerializer.Deserialize(data, GRPCSettingsJsonSerializerContext.Default.GRPCSettings) ?? new GRPCSettings();
                }
                catch (Exception ex)
                {
                    LogManager.Instance.LogError(ex, "Error loading user setting file: {error}", ex);
                    Settings = new GRPCSettings();
                }
            }
            else
            {
                Settings = new GRPCSettings();
            }
        }
        public void Save()
        {
            try
            {
                File.WriteAllText(GRPCFileSetting, JsonSerializer.Serialize(Settings, GRPCSettingsJsonSerializerContext.Default.GRPCSettings));
            }
            catch (Exception ex)
            {
                LogManager.Instance.LogCritical($"Unable to save file {GRPCFileSetting}: {ex}");
            }
        }
    }
}