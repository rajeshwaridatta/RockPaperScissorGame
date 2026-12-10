using NUnit.Framework;

namespace Rajeshwari.Scoring.Tests
{
    public sealed class InMemoryScoreStorageTests
    {
        private InMemoryScoreStorage storage;

        [SetUp]
        public void SetUp()
        {
            storage = new InMemoryScoreStorage();
        }

        [Test]
        public void TryLoad_NeverSavedId_ReturnsFalseAndZero()
        {
            bool found = storage.TryLoad("score", out int value);

            Assert.That(found, Is.False);
            Assert.That(value, Is.EqualTo(0));
        }

        [Test]
        public void TryLoad_AfterSave_ReturnsSavedValue()
        {
            storage.Save("score", 6);

            bool found = storage.TryLoad("score", out int value);

            Assert.That(found, Is.True);
            Assert.That(value, Is.EqualTo(6));
        }

        [Test]
        public void Save_ExistingId_OverwritesValue()
        {
            storage.Save("score", 6);

            storage.Save("score", 2);

            storage.TryLoad("score", out int value);
            Assert.That(value, Is.EqualTo(2));
        }

        [Test]
        public void Flush_AfterSave_KeepsValue()
        {
            storage.Save("score", 6);

            storage.Flush();

            storage.TryLoad("score", out int value);
            Assert.That(value, Is.EqualTo(6));
        }

        [Test]
        public void NewService_SameStorage_ReadsEarlierServiceValue()
        {
            new ScoreService(storage).Add("score", 4);

            int value = new ScoreService(storage).Get("score");

            Assert.That(value, Is.EqualTo(4));
        }
    }
}
