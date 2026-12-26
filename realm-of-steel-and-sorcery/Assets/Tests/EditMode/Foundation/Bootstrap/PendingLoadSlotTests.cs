using NUnit.Framework;
using Realm.Foundation.Abstractions;
using Realm.Foundation.Bootstrap;

namespace Realm.Tests.EditMode.Foundation.Bootstrap
{
    /// <summary>bootstrap-017: vaga única de carga pendente durante Carregando (critério 7 do GDD 59).</summary>
    public sealed class PendingLoadSlotTests
    {
        private static readonly TransitionRequest Complete = new TransitionRequest(TransitionReason.LoadComplete);

        private FakeSceneTransitioner _transitioner;
        private DiagnosticLog _log;
        private GameStateMachine _machine;
        private int _changes;

        [SetUp]
        public void SetUp()
        {
            _changes = 0;
            _transitioner = new FakeSceneTransitioner();
            _log = new DiagnosticLog();
            _machine = new GameStateMachine(GameStateId.Playing, new GameClock(), _log, transitioner: _transitioner);
            _machine.RequestTransition(TransitionRequest.Load("Atual"));
            _machine.ResolvePending();
            _machine.StateChanged += (from, to, reason) => _changes++;
            Assert.AreEqual(GameStateId.Loading, _machine.Current);
        }

        [Test]
        public void TwoLoadsInSuccessiveFrames_OnlyLastIsLoadedAfterCurrent()
        {
            _machine.RequestTransition(TransitionRequest.Load("A"));
            _machine.ResolvePending();
            _machine.RequestTransition(TransitionRequest.Load("B"));
            _machine.ResolvePending();
            CollectionAssert.AreEqual(new[] { "Atual" }, _transitioner.Loads, "A carga em curso nunca é abortada.");

            _machine.RequestTransition(Complete);
            _machine.ResolvePending();

            CollectionAssert.AreEqual(new[] { "Atual", "B" }, _transitioner.Loads);
            Assert.AreEqual(GameStateId.Loading, _machine.Current, "A nova carga não passa por Jogando.");
            Assert.AreEqual(0, _changes);
            Assert.AreEqual(1, _log.Count(DiagnosticCode.PendingLoadDiscarded));
            Assert.AreEqual(TransitionRequest.Load("A").DiagnosticDetail, _log.Entries[0].detail);
        }

        [Test]
        public void TwoLoadsInSameFrame_LastArrivalWins()
        {
            _machine.RequestTransition(TransitionRequest.Load("B"));
            _machine.RequestTransition(TransitionRequest.Load("A"));
            _machine.ResolvePending();

            Assert.AreEqual("A", _machine.PendingLoadScene);
            Assert.AreEqual(1, _log.Count(DiagnosticCode.PendingLoadDiscarded));
        }

        [Test]
        public void SingleLoad_IsLoadedAndSlotEmptiesAfterUse()
        {
            _machine.RequestTransition(TransitionRequest.Load("A"));
            _machine.ResolvePending();
            _machine.RequestTransition(Complete);
            _machine.ResolvePending();
            Assert.IsNull(_machine.PendingLoadScene);

            _machine.RequestTransition(Complete);
            _machine.ResolvePending();

            CollectionAssert.AreEqual(new[] { "Atual", "A" }, _transitioner.Loads);
            Assert.AreEqual(GameStateId.Playing, _machine.Current);
            CollectionAssert.IsEmpty(_log.Entries);
        }

        [Test]
        public void LoadOfSceneBeingLoaded_StillOccupiesSlot()
        {
            _machine.RequestTransition(TransitionRequest.Load("Atual"));
            _machine.ResolvePending();
            _machine.RequestTransition(Complete);
            _machine.ResolvePending();

            CollectionAssert.AreEqual(new[] { "Atual", "Atual" }, _transitioner.Loads);
            Assert.AreEqual(GameStateId.Loading, _machine.Current);
        }

        [Test]
        public void FailureWithPendingLoad_GoesToErrorAndDiscardsSlot()
        {
            _machine.RequestTransition(TransitionRequest.Load("A"));
            _machine.ResolvePending();
            _machine.RequestTransition(new TransitionRequest(TransitionReason.Failure));
            _machine.ResolvePending();

            Assert.AreEqual(GameStateId.Error, _machine.Current);
            Assert.IsNull(_machine.PendingLoadScene);
            Assert.AreEqual(1, _log.Count(DiagnosticCode.PendingLoadDiscarded));
            CollectionAssert.AreEqual(new[] { "Atual" }, _transitioner.Loads);
        }
    }
}
