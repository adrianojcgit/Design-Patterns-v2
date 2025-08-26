namespace ChainOfResponsability
{
    //ConcreteHandler
    public class SupervisorEquipe : Autorizador
    {
        private int alcada_dias = 15;
        public override void AutorizarLicenca(string nome, int dias)
        {
            if (dias <= alcada_dias)
                AprovarLicenca(nome, dias);
            else
                autorizador?.AutorizarLicenca(nome, dias);
        }

        private void AprovarLicenca(string nome, int dias)
        {
            Console.WriteLine($"O Supervisor da equipe aprovou {dias} de licença remunerada para: {nome}\n");
        }
    }
}