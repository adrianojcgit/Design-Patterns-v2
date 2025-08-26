using System.Xml.Serialization;
using bridge.Domain;
using bridge.Implementor;

namespace bridge.ConcreteImplementor
{
    public class GeraXML : IGeraArquivo
    {
        private string nomeArquivo = "SalarioFuncionario.xml";
        private XmlSerializer xmlSerializer = new XmlSerializer(typeof(Funcionario));
        private FileStream? fileStream;
        public void GravaArquivo(Funcionario funcionario)
        {
            fileStream = new FileStream(nomeArquivo, FileMode.OpenOrCreate);
            xmlSerializer.Serialize(fileStream, funcionario);
            Console.WriteLine($"Salario para o funcionario : { funcionario.Nome } gerado com sucesso em : {nomeArquivo}");
        }
    }
}