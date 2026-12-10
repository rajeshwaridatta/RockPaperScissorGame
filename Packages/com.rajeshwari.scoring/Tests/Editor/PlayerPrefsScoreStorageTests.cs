using System;
using System.Collections.Generic;
using NUnit.Framework;
using Rajeshwari.Scoring.UnityIntegration;
using UnityEngine;

namespace Rajeshwari.Scoring.Tests
{
    /// <summary>
    /// Runs against the real PlayerPrefs, which the Editor shares with the game. Every key used here contains a new
    /// GUID, is recorded, and is the only thing deleted afterwards. Never use PlayerPrefs.DeleteAll here.
    /// </summary>
    public sealed class PlayerPrefsScoreStorageTests
    {
        private readonly List<string> ownedKeys = new List<string>();
        private string keyPrefix;

        [SetUp]
        public void SetUp()
        {
            ownedKeys.Clear();
            keyPrefix = "scoring.tests." + Guid.NewGuid().ToString("N") + ".";
        }

        [TearDown]
        public void TearDown()
        {
            foreach (string key in ownedKeys) PlayerPrefs.DeleteKey(key);
            PlayerPrefs.Save();
        }

        [Test]
        public void TryLoad_NeverSavedId_ReturnsFalseAndZero()
        {
            var storage = new PlayerPrefsScoreStorage();

            bool found = storage.TryLoad(NewId(), out int value);

            Assert.That(found, Is.False);
            Assert.That(value, Is.EqualTo(0));
        }

        [Test]
        public void Save_DefaultMapping_WritesToPrefixedKey()
        {
            var storage = new PlayerPrefsScoreStorage();
            string id = NewId();

            storage.Save(id, 11);

            Assert.That(PlayerPrefs.GetInt("score." + id), Is.EqualTo(11));
        }

        [Test]
        public void TryLoad_AfterSaveAndFlush_ReturnsSavedValue()
        {
            var storage = new PlayerPrefsScoreStorage();
            string id = NewId();
            storage.Save(id, -5);
            storage.Flush();

            bool found = storage.TryLoad(id, out int value);

            Assert.That(found, Is.True);
            Assert.That(value, Is.EqualTo(-5));
        }

        [Test]
        public void TryLoad_CustomMapping_ReadsExistingKey()
        {
            string existingKey = NewKey("existing");
            PlayerPrefs.SetInt(existingKey, 21);
            var storage = new PlayerPrefsScoreStorage(_ => existingKey);

            bool found = storage.TryLoad("any", out int value);

            Assert.That(found, Is.True);
            Assert.That(value, Is.EqualTo(21));
        }

        [Test]
        public void Save_CustomMapping_WritesOnlyToMappedKey()
        {
            string id = NewId();
            var storage = new PlayerPrefsScoreStorage(scoreId => keyPrefix + scoreId);

            storage.Save(id, 3);

            Assert.That(PlayerPrefs.GetInt(keyPrefix + id), Is.EqualTo(3));
            Assert.That(PlayerPrefs.HasKey("score." + id), Is.False);
        }

        [TestCase(null)]
        [TestCase("")]
        [TestCase("   ")]
        public void Operations_InvalidId_ThrowArgumentException(string id)
        {
            var storage = new PlayerPrefsScoreStorage();

            Assert.Throws<ArgumentException>(() => storage.TryLoad(id, out _));
            Assert.Throws<ArgumentException>(() => storage.Save(id, 1));
        }

        [TestCase(null)]
        [TestCase("")]
        [TestCase("   ")]
        public void Operations_MappingReturnsInvalidKey_ThrowScoreStorageException(string mappedKey)
        {
            var storage = new PlayerPrefsScoreStorage(_ => mappedKey);

            Assert.Throws<ScoreStorageException>(() => storage.TryLoad("any", out _));
            Assert.Throws<ScoreStorageException>(() => storage.Save("any", 1));
        }

        [Test]
        public void Save_MappingThrows_ThrowsScoreStorageExceptionWithInnerException()
        {
            var mappingError = new InvalidOperationException("mapping");
            var storage = new PlayerPrefsScoreStorage(_ => throw mappingError);

            var thrown = Assert.Throws<ScoreStorageException>(() => storage.Save("any", 1));

            Assert.That(thrown.InnerException, Is.SameAs(mappingError));
        }

        [Test]
        public void Save_MappingResultChanges_KeepsFirstKeyAndMapsOnce()
        {
            string firstKey = NewKey("first");
            string secondKey = NewKey("second");
            string currentKey = firstKey;
            int mappingCalls = 0;
            var storage = new PlayerPrefsScoreStorage(_ =>
            {
                mappingCalls++;
                return currentKey;
            });
            storage.Save("any", 1);
            currentKey = secondKey;

            storage.Save("any", 2);

            Assert.That(mappingCalls, Is.EqualTo(1));
            Assert.That(PlayerPrefs.GetInt(firstKey), Is.EqualTo(2));
            Assert.That(PlayerPrefs.HasKey(secondKey), Is.False);
        }

        [Test]
        public void Save_SecondIdMapsToUsedKey_ThrowsAndDoesNotOverwrite()
        {
            string sharedKey = NewKey("shared");
            var storage = new PlayerPrefsScoreStorage(_ => sharedKey);
            storage.Save("first", 1);

            Assert.Throws<ScoreStorageException>(() => storage.Save("second", 2));

            Assert.That(PlayerPrefs.GetInt(sharedKey), Is.EqualTo(1));
        }

        [Test]
        public void Collision_AfterRejection_StaysRejectedAndOwnerStillWorks()
        {
            string sharedKey = NewKey("shared");
            var storage = new PlayerPrefsScoreStorage(_ => sharedKey);
            storage.Save("first", 1);
            Assert.Throws<ScoreStorageException>(() => storage.Save("second", 2));

            Assert.Throws<ScoreStorageException>(() => storage.TryLoad("second", out _));
            storage.Save("first", 3);

            Assert.That(PlayerPrefs.GetInt(sharedKey), Is.EqualTo(3));
        }

        [Test]
        public void NewStorageAndService_DefaultMapping_ReadsFlushedValue()
        {
            string id = NewId();
            var first = new ScoreService(new PlayerPrefsScoreStorage());
            first.Add(id, 9);
            first.Flush();

            var second = new ScoreService(new PlayerPrefsScoreStorage());

            Assert.That(second.Get(id), Is.EqualTo(9));
        }

        [Test]
        public void NewStorageAndService_SameCustomMapping_ReadsFlushedValue()
        {
            string id = NewId();
            Func<string, string> mapping = scoreId => keyPrefix + scoreId;
            var first = new ScoreService(new PlayerPrefsScoreStorage(mapping));
            first.Set(id, 14);
            first.Flush();

            var second = new ScoreService(new PlayerPrefsScoreStorage(mapping));

            Assert.That(second.Get(id), Is.EqualTo(14));
        }

        // A unique score id. Both keys it can produce in these tests are registered for cleanup.
        private string NewId()
        {
            string id = "scoringtest_" + Guid.NewGuid().ToString("N");
            ownedKeys.Add("score." + id);
            ownedKeys.Add(keyPrefix + id);
            return id;
        }

        // A unique PlayerPrefs key, registered for cleanup.
        private string NewKey(string name)
        {
            string key = keyPrefix + name;
            ownedKeys.Add(key);
            return key;
        }
    }
}
