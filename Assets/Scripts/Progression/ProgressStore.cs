using System;
using System.IO;
using UnityEngine;

namespace FunkyMonkey
{
    /// <summary>
    /// Reads and writes one progress file. Writes go to a temporary file first and keep the previous file
    /// as a backup, so a crash while saving cannot destroy progress. A save from the original prototype is
    /// read once as a starting point and is never modified.
    /// </summary>
    public class ProgressStore
    {
        private readonly string path;
        private readonly string legacyPath;

        public ProgressStore(string filePath, string legacyFilePath = null)
        {
            path = filePath;
            legacyPath = legacyFilePath;
        }

        public string BackupPath => path + ".bak";
        public bool Exists => TryReadAny(out _);

        /// <returns>Null when there is no readable save.</returns>
        public ProgressData Load()
        {
            if (!TryReadAny(out ProgressData data)) return null;
            data.Sanitize();
            return data;
        }

        public void Save(ProgressData data)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(path));
            data.Sanitize();
            string temp = path + ".tmp";
            File.WriteAllText(temp, JsonUtility.ToJson(data, true));
            if (TryRead(path, out _)) File.Copy(path, BackupPath, true);   // never back up a damaged file
            File.Copy(temp, path, true);
            File.Delete(temp);
        }

        private bool TryReadAny(out ProgressData data) =>
            TryRead(path, out data) || TryRead(BackupPath, out data) || TryRead(legacyPath, out data);

        private static bool TryRead(string file, out ProgressData data)
        {
            data = null;
            if (string.IsNullOrEmpty(file) || !File.Exists(file)) return false;
            try
            {
                string json = File.ReadAllText(file);
                if (string.IsNullOrWhiteSpace(json)) return false;
                data = new ProgressData { version = 0 };
                JsonUtility.FromJsonOverwrite(json, data);
                return true;
            }
            catch (Exception e) when (e is ArgumentException || e is IOException || e is UnauthorizedAccessException)
            {
                Debug.LogWarning($"Could not read save file '{file}': {e.Message}");
                data = null;
                return false;
            }
        }
    }
}
