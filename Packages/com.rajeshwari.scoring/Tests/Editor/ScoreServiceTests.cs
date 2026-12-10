using System;
using System.Collections.Generic;
using NUnit.Framework;

namespace Rajeshwari.Scoring.Tests
{
    public sealed class ScoreServiceTests
    {
        private FakeScoreStorage storage;
        private ScoreService service;
        private List<ScoreChanged> events;

        [SetUp]
        public void SetUp()
        {
            storage = new FakeScoreStorage();
            service = new ScoreService(storage);
            events = new List<ScoreChanged>();
            service.Changed += events.Add;
        }

        [Test]
        public void Constructor_NullStorage_ThrowsArgumentNullException()
        {
            Assert.Throws<ArgumentNullException>(() => new ScoreService(null));
        }

        [Test]
        public void Constructor_ValidStorage_LoadsNothing()
        {
            Assert.That(storage.LoadCount, Is.EqualTo(0));
        }

        [Test]
        public void Get_NeverSavedId_ReturnsZero()
        {
            int value = service.Get("score");

            Assert.That(value, Is.EqualTo(0));
        }

        [Test]
        public void Get_StoredValue_ReturnsStoredValue()
        {
            storage.Values["score"] = 12;

            int value = service.Get("score");

            Assert.That(value, Is.EqualTo(12));
        }

        [Test]
        public void Get_CalledTwice_LoadsFromStorageOnce()
        {
            storage.Values["score"] = 12;
            service.Get("score");
            storage.Values["score"] = 99;

            int second = service.Get("score");

            Assert.That(second, Is.EqualTo(12));
            Assert.That(storage.LoadCount, Is.EqualTo(1));
        }

        [Test]
        public void Get_MissingValueReadTwice_CachesZeroAfterOneLoad()
        {
            service.Get("score");

            service.Get("score");

            Assert.That(storage.LoadCount, Is.EqualTo(1));
        }

        [Test]
        public void Set_NewValue_SavesAndReturnsNewValue()
        {
            service.Set("score", 7);

            Assert.That(service.Get("score"), Is.EqualTo(7));
            Assert.That(storage.Values["score"], Is.EqualTo(7));
        }

        [TestCase(5, 3, 8)]
        [TestCase(5, -3, 2)]
        [TestCase(0, -4, -4)]
        public void Add_Amount_ReturnsAndSavesSum(int start, int amount, int expected)
        {
            storage.Values["score"] = start;

            int result = service.Add("score", amount);

            Assert.That(result, Is.EqualTo(expected));
            Assert.That(storage.Values["score"], Is.EqualTo(expected));
        }

        [Test]
        public void Reset_NonZeroScore_SavesZero()
        {
            storage.Values["score"] = 4;

            service.Reset("score");

            Assert.That(service.Get("score"), Is.EqualTo(0));
            Assert.That(storage.Values["score"], Is.EqualTo(0));
        }

        [Test]
        public void Operations_OnOneId_LeaveOtherIdsUnchanged()
        {
            storage.Values["first"] = 1;
            storage.Values["second"] = 10;

            service.Add("first", 5);
            service.Reset("first");
            service.Set("first", 3);

            Assert.That(service.Get("second"), Is.EqualTo(10));
        }

        [Test]
        public void Ids_DifferingOnlyByCase_AreIndependent()
        {
            service.Set("score", 1);

            service.Set("Score", 2);

            Assert.That(service.Get("score"), Is.EqualTo(1));
            Assert.That(service.Get("Score"), Is.EqualTo(2));
        }

        [TestCase(null)]
        [TestCase("")]
        [TestCase("   ")]
        [TestCase("\t")]
        public void Operations_InvalidId_ThrowArgumentExceptionWithoutTouchingStorage(string id)
        {
            Assert.Throws<ArgumentException>(() => service.Get(id));
            Assert.Throws<ArgumentException>(() => service.Set(id, 1));
            Assert.Throws<ArgumentException>(() => service.Add(id, 1));
            Assert.Throws<ArgumentException>(() => service.Reset(id));
            Assert.That(storage.LoadCount, Is.EqualTo(0));
            Assert.That(storage.SaveCount, Is.EqualTo(0));
        }

        [TestCase(int.MaxValue, 1, int.MaxValue)]
        [TestCase(int.MaxValue - 1, int.MaxValue, int.MaxValue)]
        [TestCase(int.MinValue, -1, int.MinValue)]
        [TestCase(int.MinValue + 1, int.MinValue, int.MinValue)]
        public void Add_ResultOutsideIntRange_ClampsToLimit(int start, int amount, int expected)
        {
            storage.Values["score"] = start;

            int result = service.Add("score", amount);

            Assert.That(result, Is.EqualTo(expected));
            Assert.That(service.Get("score"), Is.EqualTo(expected));
        }

        [Test]
        public void Add_OppositeExtremes_ReturnsExactSum()
        {
            storage.Values["score"] = int.MaxValue;

            int result = service.Add("score", int.MinValue);

            Assert.That(result, Is.EqualTo(-1));
        }

        [Test]
        public void Changed_ValueChanges_ReportsIdPreviousAndCurrent()
        {
            storage.Values["score"] = 2;

            service.Set("score", 9);

            Assert.That(events.Count, Is.EqualTo(1));
            Assert.That(events[0].Id, Is.EqualTo("score"));
            Assert.That(events[0].Previous, Is.EqualTo(2));
            Assert.That(events[0].Current, Is.EqualTo(9));
        }

        [Test]
        public void Changed_SeveralChanges_RaisesOneEventPerChangeInOrder()
        {
            service.Add("score", 1);
            service.Add("score", 2);
            service.Reset("score");

            Assert.That(events.Count, Is.EqualTo(3));
            Assert.That(events[0].Current, Is.EqualTo(1));
            Assert.That(events[1].Current, Is.EqualTo(3));
            Assert.That(events[2].Current, Is.EqualTo(0));
        }

        [Test]
        public void Changed_InsideHandler_NewValueIsAlreadySavedAndReadable()
        {
            int readInHandler = -1;
            int savedInHandler = -1;
            service.Changed += change =>
            {
                readInHandler = service.Get(change.Id);
                savedInHandler = storage.Values[change.Id];
            };

            service.Set("score", 5);

            Assert.That(readInHandler, Is.EqualTo(5));
            Assert.That(savedInHandler, Is.EqualTo(5));
        }

        [Test]
        public void Set_SameValue_DoesNotSaveOrRaiseEvent()
        {
            storage.Values["score"] = 3;

            service.Set("score", 3);

            AssertNothingSavedOrRaised();
        }

        [Test]
        public void Add_Zero_DoesNotSaveOrRaiseEvent()
        {
            storage.Values["score"] = 3;

            int result = service.Add("score", 0);

            Assert.That(result, Is.EqualTo(3));
            AssertNothingSavedOrRaised();
        }

        [Test]
        public void Add_AtMaximum_DoesNotSaveOrRaiseEvent()
        {
            storage.Values["score"] = int.MaxValue;

            service.Add("score", 1);

            AssertNothingSavedOrRaised();
        }

        [Test]
        public void Reset_NeverSavedId_DoesNotSaveOrRaiseEvent()
        {
            service.Reset("score");

            AssertNothingSavedOrRaised();
        }

        [Test]
        public void Changed_HandlerThrows_PropagatesSkipsLaterHandlersAndKeepsValue()
        {
            var handlerError = new InvalidOperationException("handler");
            bool laterHandlerRan = false;
            service.Changed += _ => throw handlerError;
            service.Changed += _ => laterHandlerRan = true;

            var thrown = Assert.Throws<InvalidOperationException>(() => service.Add("score", 1));

            Assert.That(thrown, Is.SameAs(handlerError));
            Assert.That(laterHandlerRan, Is.False);
            Assert.That(service.Get("score"), Is.EqualTo(1));
            Assert.That(storage.Values["score"], Is.EqualTo(1));
        }

        private void AssertNothingSavedOrRaised()
        {
            Assert.That(storage.SaveCount, Is.EqualTo(0));
            Assert.That(events, Is.Empty);
        }
    }
}
