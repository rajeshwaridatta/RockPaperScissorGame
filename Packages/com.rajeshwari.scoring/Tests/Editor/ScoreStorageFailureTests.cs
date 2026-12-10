using System;
using NUnit.Framework;

namespace Rajeshwari.Scoring.Tests
{
    public sealed class ScoreStorageFailureTests
    {
        private FakeScoreStorage storage;
        private ScoreService service;
        private int eventCount;
        private Exception storageError;

        [SetUp]
        public void SetUp()
        {
            storage = new FakeScoreStorage();
            service = new ScoreService(storage);
            eventCount = 0;
            service.Changed += _ => eventCount++;
            storageError = new InvalidOperationException("storage");
        }

        [Test]
        public void Get_LoadFails_ThrowsScoreStorageExceptionWithInnerException()
        {
            storage.LoadError = storageError;

            var thrown = Assert.Throws<ScoreStorageException>(() => service.Get("score"));

            Assert.That(thrown.InnerException, Is.SameAs(storageError));
        }

        [Test]
        public void Writes_LoadFails_SaveNothingAndRaiseNoEvent()
        {
            storage.Values["score"] = 8;
            storage.LoadError = storageError;

            Assert.Throws<ScoreStorageException>(() => service.Add("score", 1));
            Assert.Throws<ScoreStorageException>(() => service.Set("score", 1));
            Assert.Throws<ScoreStorageException>(() => service.Reset("score"));

            Assert.That(storage.SaveCount, Is.EqualTo(0));
            Assert.That(storage.Values["score"], Is.EqualTo(8));
            Assert.That(eventCount, Is.EqualTo(0));
        }

        [Test]
        public void Get_AfterFailedLoad_RetriesAndReturnsStoredValue()
        {
            storage.Values["score"] = 8;
            storage.LoadError = storageError;
            Assert.Throws<ScoreStorageException>(() => service.Get("score"));
            storage.LoadError = null;

            int value = service.Get("score");

            Assert.That(value, Is.EqualTo(8));
            Assert.That(storage.LoadCount, Is.EqualTo(2));
        }

        [Test]
        public void Add_SaveFails_ThrowsScoreStorageExceptionWithInnerException()
        {
            storage.SaveError = storageError;

            var thrown = Assert.Throws<ScoreStorageException>(() => service.Add("score", 1));

            Assert.That(thrown.InnerException, Is.SameAs(storageError));
        }

        [Test]
        public void Writes_SaveFails_KeepCachedValueAndRaiseNoEvent()
        {
            storage.Values["score"] = 8;
            storage.SaveError = storageError;

            Assert.Throws<ScoreStorageException>(() => service.Add("score", 1));
            Assert.Throws<ScoreStorageException>(() => service.Set("score", 1));
            Assert.Throws<ScoreStorageException>(() => service.Reset("score"));

            Assert.That(service.Get("score"), Is.EqualTo(8));
            Assert.That(eventCount, Is.EqualTo(0));
        }

        [Test]
        public void Add_AfterFailedSave_SavesFromOriginalValue()
        {
            storage.Values["score"] = 8;
            storage.SaveError = storageError;
            Assert.Throws<ScoreStorageException>(() => service.Add("score", 1));
            storage.SaveError = null;

            int result = service.Add("score", 1);

            Assert.That(result, Is.EqualTo(9));
            Assert.That(storage.Values["score"], Is.EqualTo(9));
            Assert.That(eventCount, Is.EqualTo(1));
        }

        [Test]
        public void Add_Succeeds_DoesNotFlushAutomatically()
        {
            service.Add("score", 1);

            Assert.That(storage.FlushCount, Is.EqualTo(0));
        }

        [Test]
        public void Flush_StorageSucceeds_FlushesStorageOnce()
        {
            service.Flush();

            Assert.That(storage.FlushCount, Is.EqualTo(1));
        }

        [Test]
        public void Flush_StorageFails_ThrowsScoreStorageExceptionWithInnerException()
        {
            storage.FlushError = storageError;

            var thrown = Assert.Throws<ScoreStorageException>(() => service.Flush());

            Assert.That(thrown.InnerException, Is.SameAs(storageError));
        }

        [Test]
        public void Flush_RetriedAfterFailure_SucceedsAndKeepsValue()
        {
            service.Add("score", 5);
            storage.FlushError = storageError;
            Assert.Throws<ScoreStorageException>(() => service.Flush());
            storage.FlushError = null;

            Assert.DoesNotThrow(() => service.Flush());

            Assert.That(storage.FlushCount, Is.EqualTo(2));
            Assert.That(service.Get("score"), Is.EqualTo(5));
            Assert.That(storage.Values["score"], Is.EqualTo(5));
        }

        [Test]
        public void Get_StorageThrowsScoreStorageException_PassesItThroughUnwrapped()
        {
            var original = new ScoreStorageException("load");
            storage.LoadError = original;

            var thrown = Assert.Throws<ScoreStorageException>(() => service.Get("score"));

            Assert.That(thrown, Is.SameAs(original));
        }

        [Test]
        public void Set_StorageThrowsScoreStorageException_PassesItThroughUnwrapped()
        {
            var original = new ScoreStorageException("save");
            storage.SaveError = original;

            var thrown = Assert.Throws<ScoreStorageException>(() => service.Set("score", 1));

            Assert.That(thrown, Is.SameAs(original));
        }

        [Test]
        public void Flush_StorageThrowsScoreStorageException_PassesItThroughUnwrapped()
        {
            var original = new ScoreStorageException("flush");
            storage.FlushError = original;

            var thrown = Assert.Throws<ScoreStorageException>(() => service.Flush());

            Assert.That(thrown, Is.SameAs(original));
        }
    }
}
