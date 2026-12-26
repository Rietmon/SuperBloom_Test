using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using NUnit.Framework;
using TreasureHunt.Game;
using UnityEngine;
using UnityEngine.TestTools;

namespace TreasureHunt.Tests
{
    public sealed class JsonWalletStorageTests
    {
        private string _directory;
        private string _path;

        // A folder of its own, so the tests never touch the real save.
        [SetUp]
        public void SetUp()
        {
            _directory = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName());
            _path = Path.Combine(_directory, "wallet.json");
            Directory.CreateDirectory(_directory);
        }

        [TearDown]
        public void TearDown()
        {
            if (Directory.Exists(_directory)) Directory.Delete(_directory, true);
        }

        [Test]
        public void FirstLaunch_StartsFromZero()
        {
            Assert.IsTrue(new JsonWalletStorage(_path).TryLoad(out var loaded));
            CollectionAssert.IsEmpty(loaded);
        }

        [Test]
        public void SavedBalances_AreLoadedByTheNextLaunch()
        {
            var first = new JsonWalletStorage(_path);
            Assert.IsTrue(first.TrySave(new Dictionary<string, int> { ["coins"] = 1 }));

            // The second save replaces the file instead of creating it.
            var balances = new Dictionary<string, int> { ["coins"] = 37, ["gems"] = 5 };
            Assert.IsTrue(first.TrySave(balances));

            Assert.IsTrue(new JsonWalletStorage(_path).TryLoad(out var loaded));
            CollectionAssert.AreEquivalent(balances, loaded);
        }

        [TestCase("", TestName = "Corrupted_Empty")]
        [TestCase("{\"version\":1,\"bala", TestName = "Corrupted_CutInHalf")]
        [TestCase("{}", TestName = "Corrupted_NoVersion")]
        [TestCase("{\"version\":1,\"balances\":[{\"id\":\"coins\",\"amount\":-1}]}", TestName = "Corrupted_Negative")]
        [TestCase("{\"version\":1,\"balances\":[{\"id\":\"a\",\"amount\":1},{\"id\":\"a\",\"amount\":2}]}", TestName = "Corrupted_Duplicate")]
        public void CorruptedFile_StartsFromZero_AndIsReported(string json)
        {
            File.WriteAllText(_path, json);
            LogAssert.Expect(LogType.Warning, new Regex("corrupted"));

            Assert.IsFalse(new JsonWalletStorage(_path).TryLoad(out var loaded));
            CollectionAssert.IsEmpty(loaded);
        }

        [Test]
        public void FailedSave_IsReported()
        {
            var storage = new JsonWalletStorage(_path);
            Directory.Delete(_directory);
            LogAssert.Expect(LogType.Exception, new Regex("DirectoryNotFoundException"));

            Assert.IsFalse(storage.TrySave(new Dictionary<string, int> { ["coins"] = 1 }));
        }
    }
}
