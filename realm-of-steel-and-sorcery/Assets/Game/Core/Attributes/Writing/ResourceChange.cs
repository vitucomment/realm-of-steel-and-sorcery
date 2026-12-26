namespace Realm.Core.Attributes.Writing
{
    /// <summary>Resultado síncrono de <see cref="IResourceWriter.Alter"/> (ADR-008 §4). A morte vem daqui, nunca do evento.</summary>
    public readonly struct ResourceChange
    {
        /// <summary>Falso para ator ou recurso inválido (nada mudou).</summary>
        public readonly bool IsValid;
        /// <summary>O recurso chegou a zero nesta escrita.</summary>
        public readonly bool Zeroed;
        /// <summary>O recurso saiu do zero nesta escrita.</summary>
        public readonly bool LeftZero;
        /// <summary>Valor antes.</summary>
        public readonly float Before;
        /// <summary>Valor depois.</summary>
        public readonly float After;
        /// <summary>Máximo do recurso.</summary>
        public readonly float Max;

        /// <summary>Cria o resultado. Uso esperado: só o serviço de atributos e os testes.</summary>
        public ResourceChange(bool isValid, bool zeroed, bool leftZero, float before, float after, float max)
        {
            IsValid = isValid;
            Zeroed = zeroed;
            LeftZero = leftZero;
            Before = before;
            After = after;
            Max = max;
        }
    }
}
