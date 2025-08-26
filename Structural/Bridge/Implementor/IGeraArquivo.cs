using bridge.Domain;

namespace bridge.Implementor
{
    //Implementor (Bridge)
    public interface IGeraArquivo
    {
        void GravaArquivo(Funcionario funcionario);
    }
}