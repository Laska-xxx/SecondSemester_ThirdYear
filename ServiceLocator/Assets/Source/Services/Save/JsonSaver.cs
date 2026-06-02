using Features.Score;
using System.IO;
using UnityEngine;

namespace Services.Save
{
    public class JsonSaver : ISaver
    {
        private readonly Score _score;

        public JsonSaver(Score score)
        {
            _score = score;
        }

        public void SaveScore(string path = null)
        {
            if (string.IsNullOrEmpty(path))
                path = Path.Combine(Application.persistentDataPath, "save.json");

            SaveData data = new SaveData { score = _score.CurrentScore };

            string json = JsonUtility.ToJson(data);

            File.WriteAllText(path, json);

            Debug.Log($"JsonSaver: Score value{{{_score.CurrentScore}}} was saved..\nPath: {path}");
        }

        [System.Serializable]
        private class SaveData
        {
            public int score;
        }
    }
}