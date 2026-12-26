using System;

namespace Realm.Foundation.DevTools
{
    /// <summary>Uma linha do histórico: o que foi digitado ou a resposta.</summary>
    public readonly struct ConsoleEntry
    {
        /// <summary>Cria a linha.</summary>
        public ConsoleEntry(string text, bool isInput, DevCommandSeverity severity)
        {
            Text = text;
            IsInput = isInput;
            Severity = severity;
        }

        /// <summary>Texto.</summary>
        public string Text { get; }
        /// <summary>Linha digitada (falso = resposta).</summary>
        public bool IsInput { get; }
        /// <summary>Severidade da resposta.</summary>
        public DevCommandSeverity Severity { get; }
    }

    /// <summary>Histórico do console num buffer circular de tamanho fixo, alocado uma vez (padrão 200).</summary>
    public sealed class ConsoleHistory
    {
        /// <summary>Capacidade padrão (GDD 56).</summary>
        public const int DefaultCapacity = 200;

        private readonly ConsoleEntry[] _entries;
        private int _start;

        /// <summary>Cria o histórico.</summary>
        public ConsoleHistory(int capacity = DefaultCapacity)
        {
            if (capacity <= 0) throw new ArgumentOutOfRangeException(nameof(capacity));
            _entries = new ConsoleEntry[capacity];
        }

        /// <summary>Capacidade.</summary>
        public int Capacity => _entries.Length;

        /// <summary>Linhas guardadas.</summary>
        public int Count { get; private set; }

        /// <summary>Linha i, da mais antiga (0) para a mais recente.</summary>
        public ConsoleEntry this[int index]
        {
            get
            {
                if ((uint)index >= (uint)Count) throw new ArgumentOutOfRangeException(nameof(index));
                return _entries[(_start + index) % _entries.Length];
            }
        }

        /// <summary>Acrescenta; cheio, descarta a mais antiga.</summary>
        public void Add(in ConsoleEntry entry)
        {
            if (Count < _entries.Length)
            {
                _entries[(_start + Count) % _entries.Length] = entry;
                Count++;
                return;
            }
            _entries[_start] = entry;
            _start = (_start + 1) % _entries.Length;
        }
    }
}
