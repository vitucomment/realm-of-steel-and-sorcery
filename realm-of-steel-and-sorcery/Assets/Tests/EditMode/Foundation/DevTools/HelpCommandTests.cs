using NUnit.Framework;
using Realm.Foundation.DevTools;

namespace Realm.Tests.EditMode.Foundation.DevTools
{
    /// <summary>debug-003: <c>ajuda</c> lista os comandos e mostra a ajuda de um (GDD debug, regra 3).</summary>
    public sealed class HelpCommandTests
    {
        private DevRegistry _registry;
        private DevConsole _console;

        [SetUp]
        public void SetUp()
        {
            _registry = new DevRegistry();
            HelpCommand.Register(_registry);
            _registry.AddCommand("tempo", "muda a escala de tempo\nuso: tempo <0..4>", _ => default);
            _registry.AddCommand("curar", "enche vida e mana", _ => default);
            _console = new DevConsole(_registry, new ConsoleHistory());
        }

        private ConsoleEntry Run(string line)
        {
            _console.Execute(line);
            return _console.History[_console.History.Count - 1];
        }

        [Test]
        public void Ajuda_ListsAllCommandsAlphabeticallyWithFirstLine()
        {
            ConsoleEntry reply = Run("ajuda");

            Assert.AreEqual(DevCommandSeverity.Ok, reply.Severity);
            Assert.AreEqual("ajuda — lista os comandos ou mostra a ajuda de um\ncurar — enche vida e mana\ntempo — muda a escala de tempo", reply.Text);
        }

        [Test]
        public void AjudaComando_ShowsFullHelp()
        {
            ConsoleEntry reply = Run("ajuda tempo");

            Assert.AreEqual(DevCommandSeverity.Ok, reply.Severity);
            StringAssert.Contains("muda a escala de tempo", reply.Text);
            StringAssert.Contains("uso: tempo <0..4>", reply.Text);
        }

        [Test]
        public void AjudaInexistente_RespondsUnknownCommand()
        {
            ConsoleEntry reply = Run("ajuda voar");

            Assert.AreEqual(DevCommandSeverity.Error, reply.Severity);
            Assert.AreEqual("comando desconhecido: voar", reply.Text);
        }

        [Test]
        public void CommandRegisteredLater_AppearsWithoutExtraStep()
        {
            _registry.AddCommand("matar", "mata o alvo", _ => default);

            StringAssert.Contains("matar — mata o alvo", Run("ajuda").Text);
        }
    }
}
