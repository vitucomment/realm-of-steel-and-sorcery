namespace Realm.Foundation.Abstractions
{
    /// <summary>Na thread principal, capture a raiz no passo e interpole só o filho visual no fim do quadro.</summary>
    public interface IInterpolated
    {
        /// <summary>Salva a pose lógica. Ex.: visual.Capture().</summary>
        void Capture();

        /// <summary>Escreve o deslocamento visual. Ex.: visual.Interpolate(loop.Alpha).</summary>
        void Interpolate(float alpha);
    }
}
