namespace ChainOfResponsability
{
    public abstract class Autorizador
    {
        //Handler
        protected Autorizador? autorizador;

        public void ProximoAutorizador(Autorizador autorizador)
        {
            this.autorizador = autorizador;
        }
        public abstract void AutorizarLicenca(string nome, int dias);
    }
}