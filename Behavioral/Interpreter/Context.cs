namespace Interpreter
{
    //Context
    public class Context
    {
        public string Expressao { get; set; }
        public DateTime Data { get; set; }
        public Context(DateTime data)
        {
            this.Data = data;
        }
    }
}