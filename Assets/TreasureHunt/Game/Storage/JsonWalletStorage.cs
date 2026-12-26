using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using TreasureHunt.Core;
using UnityEngine;

namespace TreasureHunt.Game
{
    /// <summary>Keeps the balances in a JSON file.</summary>
    public sealed class JsonWalletStorage : IWalletStorage
    {
        private const int CurrentVersion = 1;

        private readonly string _path;
        private readonly string _temporaryPath;

        public JsonWalletStorage(string path)
        {
            _path = path;
            _temporaryPath = path + ".tmp";
        }

        /// <summary>Throws ArgumentException when the JSON is broken or is not a wallet of the current version.</summary>
        private static IReadOnlyDictionary<string, int> Parse(string json)
        {
            var save = JsonUtility.FromJson<WalletSave>(json) ?? throw new ArgumentException("The file is empty");

            // JsonUtility silently skips unknown and missing fields, so valid JSON is not enough.
            if (save.version != CurrentVersion) throw new ArgumentException($"Unknown version {save.version}");
            if (save.balances.Count == 0) throw new ArgumentException("There are no balances");
            if (save.balances.Any(balance => string.IsNullOrEmpty(balance.id) || balance.amount < 0))
            {
                throw new ArgumentException("A balance has no id or is negative");
            }

            return save.balances.ToDictionary(balance => balance.id, balance => balance.amount);
        }

        private static string Format(IReadOnlyDictionary<string, int> balances)
        {
            var save = new WalletSave { version = CurrentVersion };
            save.balances.AddRange(balances.Select(pair => new BalanceSave { id = pair.Key, amount = pair.Value }));
            return JsonUtility.ToJson(save, true);
        }

        public bool TryLoad(out IReadOnlyDictionary<string, int> balances)
        {
            balances = new Dictionary<string, int>();
            if (!File.Exists(_path)) return true;

            // Outside of the try: a file that cannot be read is not the same as a corrupted one.
            var json = File.ReadAllText(_path);

            try
            {
                balances = Parse(json);
                return true;
            }
            catch (ArgumentException exception)
            {
                Debug.LogWarning($"The wallet file is corrupted, starting from zero: {exception.Message}");
                return false;
            }
        }

        public bool TrySave(IReadOnlyDictionary<string, int> balances)
        {
            try
            {
                Write(Format(balances));
                return true;
            }
            catch (Exception exception) when (exception is IOException || exception is UnauthorizedAccessException)
            {
                Debug.LogException(exception);
                return false;
            }
        }

        // The old file stays whole until the new one is fully written, so a crash cannot leave half of a save.
        private void Write(string json)
        {
            File.WriteAllText(_temporaryPath, json);

            if (File.Exists(_path)) File.Replace(_temporaryPath, _path, null);
            else File.Move(_temporaryPath, _path);
        }

        // JsonUtility cannot write dictionaries, so the file holds a list of pairs. Field names are the JSON keys.
        [Serializable]
        private sealed class WalletSave
        {
            // No default value: a file without a version must not look like a current one.
            public int version;
            public List<BalanceSave> balances = new List<BalanceSave>();
        }

        [Serializable]
        private sealed class BalanceSave
        {
            public string id;
            public int amount;
        }
    }
}
