namespace proxy
{
    //Proxy
    public class PastaCompartilhadaProxy
    {
        private IPastaCompartilhada pasta;
        private Funcionario funcionario;
        public PastaCompartilhadaProxy(Funcionario funci)
        {
            funcionario = funci;
        }

        public void OperacaoDeLeituraGravacao()
        {
            if (funcionario.Perfil.ToUpper() == "CEO")
            {
                pasta = new PastaCompartilhada();
                Console.WriteLine("O proxy 'Pasta Compartilhada' invoca a pasta Real: 'Método usado: OperacaoDeLeituraGravacao()\n");
                pasta.OperacaoDeLeituraGravacao();
            }
            else
            {
                Console.WriteLine("O proxy 'Pasta Compartilhada' avisa: 'Você não tem permissão para acessar esta pasta'\n");
            }
        }        
    }
}