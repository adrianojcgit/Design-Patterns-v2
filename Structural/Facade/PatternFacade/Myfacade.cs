using facade.SubSystem;

namespace facade.PatternFacade
{
    //Facade
    public class Myfacade
    {
        private LimiteCredito limite;
        private Serasa serasa;
        private Cadin cadin;
        private Cadastro cadastro;

        public Myfacade()
        {
            this.limite = new LimiteCredito();
            this.serasa = new Serasa();
            this.cadin = new Cadin();
            this.cadastro = new Cadastro();
        }

        public bool ConcederEmprestimo(Cliente cliente, double valor)
        {
            Console.WriteLine($"{cliente.Nome} esta solicitando um empréstimo no valor de {valor:C}\n");
            bool ConcederEmprestimo = true;
            if (serasa.EstaNoSerasa(cliente))
            {
                Console.WriteLine($"Cliente {cliente.Nome} possui restrição no SERASA");
                ConcederEmprestimo = false;
            }
            else if (cadin.EstaNoCadin(cliente))
            {
                Console.WriteLine($"Cliente {cliente.Nome} possui restrição no CADIN");
                ConcederEmprestimo = false;
            }
            else if (!limite.PossuiLimiteCredito(cliente, valor))
            {
                Console.WriteLine($"O Cliente {cliente.Nome} possuí limite de crédito inferior a {valor:C}\n");
                ConcederEmprestimo = false;
            }
            return ConcederEmprestimo;
        }
    }
}