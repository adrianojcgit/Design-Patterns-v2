namespace ChainOfResponsability
{
    //ConcreteHandler
    public class SetorRH : Autorizador
    {
        private int alcada_dias = 15;
        public override void AutorizarLicenca(string nome, int dias)
        {
            if (dias <= alcada_dias)
                AprovarLicenca(nome, dias);
            else
                Console.WriteLine($"Não foi possicel autorizar a licença de {dias} para {nome}.\nComunique a diretoria");
        }

        private void AprovarLicenca(string nome, int dias)
        {
            Console.WriteLine($"O Setor RHaprovou {dias} de licença remunerada para: {nome}\n");
        }
    }
}