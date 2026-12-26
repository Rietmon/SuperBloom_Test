using System.Collections.Generic;
using NUnit.Framework;
using TreasureHunt.Core;

namespace TreasureHunt.Tests
{
    public sealed class RewardTests
    {
        private static readonly RewardDropModel[] Drops =
        {
            new RewardDropModel("coins", 10, 50),
            new RewardDropModel("gems", 1, 5)
        };

        [Test]
        public void Roll_CanGiveBothEndsOfTheRange()
        {
            var lowest = new RewardController(Drops, (min, max) => min).Roll();
            var highest = new RewardController(Drops, (min, max) => max - 1).Roll();

            Assert.AreEqual(("coins", 10), (lowest.Id, lowest.Amount));
            Assert.AreEqual(("gems", 5), (highest.Id, highest.Amount));
        }

        [Test]
        public void Wallet_AddsToTheSavedBalance_AndSavesTheResult()
        {
            var storage = new FakeStorage();
            storage.Saved["coins"] = 7;
            var wallet = new WalletController(storage);

            Assert.IsTrue(wallet.Add(new Reward("coins", 10)));

            Assert.AreEqual(17, wallet.GetBalance("coins"));
            Assert.AreEqual(17, storage.Saved["coins"]);
        }

        [Test]
        public void Wallet_KeepsTheReward_WhenSavingFails()
        {
            var wallet = new WalletController(new FakeStorage { IsBroken = true });

            Assert.IsFalse(wallet.Add(new Reward("gems", 3)));

            Assert.AreEqual(3, wallet.GetBalance("gems"));
        }

        [Test]
        public void Wallet_StopsAtTheMaximum()
        {
            var wallet = new WalletController(new FakeStorage());

            wallet.Add(new Reward("coins", int.MaxValue));
            wallet.Add(new Reward("coins", 1));

            Assert.AreEqual(int.MaxValue, wallet.GetBalance("coins"));
        }

        private sealed class FakeStorage : IWalletStorage
        {
            public bool IsBroken { get; set; }
            public Dictionary<string, int> Saved { get; private set; } = new Dictionary<string, int>();

            public IReadOnlyDictionary<string, int> Load()
            {
                return Saved;
            }

            public bool TrySave(IReadOnlyDictionary<string, int> balances)
            {
                if (IsBroken) return false;

                Saved = new Dictionary<string, int>(balances);
                return true;
            }
        }
    }
}
