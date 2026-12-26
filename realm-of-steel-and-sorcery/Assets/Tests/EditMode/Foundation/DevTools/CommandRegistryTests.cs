using System;
using System.Collections.Generic;
using NUnit.Framework;
using Realm.Foundation.Abstractions;
using Realm.Foundation.DevTools;
using Realm.Shared;

namespace Realm.Tests.EditMode.Foundation.DevTools
{
    /// <summary>debug-002: registro e execução de comandos do console (GDD 56, regra 3).</summary>
    public sealed class CommandRegistryTests
    {
        private sealed class Diagnostics : IDiagnosticSink
        {
            public readonly List<DiagnosticCode> Codes = new List<DiagnosticCode>();
            public void Report(DiagnosticCode code, ActorId actor, int detail) => Codes.Add(code);
        }

        private sealed class Spy
        {
            public readonly List<string[]> Calls = new List<string[]>();
            public readonly string Reply;
            public Spy(string reply) => Reply = reply;
            public DevCommandResult Handle(IReadOnlyList<string> args)
            {
                var copy = new string[args.Count];
                for (int i = 0; i < copy.Length; i++) copy[i] = args[i];
                Calls.Add(copy);
                return new DevCommandResult(Reply);
            }
        }

        private Diagnostics _diagnostics;
        private DevRegistry _registry;
        private DevConsole _console;

        [SetUp]
        public void SetUp()
        {
            _diagnostics = new Diagnostics();
            _registry = new DevRegistry(_diagnostics);
            _console = new DevConsole(_registry, new ConsoleHistory());
        }

        [Test]
        public void Execute_CallsHandlerOnceWithArgsAndRecordsLineThenReply()
        {
            // Arrange
            var spy = new Spy("feito");
            _registry.AddCommand("eco", "ajuda", spy.Handle);

            // Act
            _console.Execute("eco a b");

            // Assert
            Assert.AreEqual(1, spy.Calls.Count);
            CollectionAssert.AreEqual(new[] { "a", "b" }, spy.Calls[0]);
            Assert.AreEqual(2, _console.History.Count);
            Assert.AreEqual(("eco a b", true), (_console.History[0].Text, _console.History[0].IsInput));
            Assert.AreEqual(("feito", false), (_console.History[1].Text, _console.History[1].IsInput));
        }

        [Test]
        public void RepeatedName_IsRejectedWithDiagnosticAndFirstStays()
        {
            // Arrange
            var first = new Spy("um");
            var second = new Spy("dois");
            _registry.AddCommand("eco", "ajuda", first.Handle);

            // Act
            _registry.AddCommand("eco", "outra", second.Handle);
            _console.Execute("eco x");

            // Assert
            CollectionAssert.AreEqual(new[] { DiagnosticCode.DevCommandRejected }, _diagnostics.Codes);
            Assert.AreEqual(1, first.Calls.Count);
            Assert.AreEqual(0, second.Calls.Count);
        }

        [Test]
        public void UnknownName_RepliesWithoutCallingHandlers()
        {
            // Arrange
            var spy = new Spy("x");
            _registry.AddCommand("eco", "", spy.Handle);

            // Act
            _console.Execute("zzz 1");

            // Assert
            Assert.AreEqual("comando desconhecido: zzz", _console.History[1].Text);
            Assert.AreEqual(0, spy.Calls.Count);
        }

        [Test]
        public void NameIsCaseInsensitive()
        {
            // Arrange
            var spy = new Spy("x");
            _registry.AddCommand("eco", "", spy.Handle);

            // Act
            _console.Execute("ECO a");

            // Assert
            Assert.AreEqual(1, spy.Calls.Count);
        }

        [Test]
        public void QuotesGroupOneArgument()
        {
            // Arrange
            var spy = new Spy("x");
            _registry.AddCommand("eco", "", spy.Handle);

            // Act
            _console.Execute("eco \"a b\" c");

            // Assert
            CollectionAssert.AreEqual(new[] { "a b", "c" }, spy.Calls[0]);
        }

        [TestCase("")]
        [TestCase("   ")]
        public void BlankLine_CallsNothing(string line)
        {
            // Arrange
            var spy = new Spy("x");
            _registry.AddCommand("eco", "", spy.Handle);

            // Act
            bool ran = _console.Execute(line);

            // Assert
            Assert.IsFalse(ran);
            Assert.AreEqual(0, spy.Calls.Count);
            Assert.AreEqual(0, _console.History.Count);
        }

        [Test]
        public void ThrowingHandler_BecomesErrorReplyAndNextLineRuns()
        {
            // Arrange
            var spy = new Spy("ok");
            _registry.AddCommand("quebra", "", _ => throw new InvalidOperationException("falhou"));
            _registry.AddCommand("eco", "", spy.Handle);

            // Act
            _console.Execute("quebra");
            _console.Execute("eco a");

            // Assert
            ConsoleEntry error = _console.History[1];
            Assert.AreEqual(DevCommandSeverity.Error, error.Severity);
            StringAssert.Contains("quebra", error.Text);
            Assert.AreEqual(1, spy.Calls.Count);
        }

        [Test]
        public void History_KeepsMostRecent200WithoutReallocating()
        {
            // Arrange
            var history = new ConsoleHistory();
            var storage = typeof(ConsoleHistory).GetField("_entries", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
            object before = storage.GetValue(history);

            // Act
            for (int i = 0; i < 201; i++) history.Add(new ConsoleEntry("l" + i, true, DevCommandSeverity.Ok));

            // Assert
            Assert.AreEqual(200, history.Count);
            Assert.AreEqual("l1", history[0].Text);
            Assert.AreEqual("l200", history[199].Text);
            Assert.AreSame(before, storage.GetValue(history));
        }
    }
}
