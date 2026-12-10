namespace ClinicaVet.Domain.Exceptions
{
    public class NaoEncontradoException : Exception
    {
        public NaoEncontradoException(string mensagem) : base(mensagem)
        {
        }
    }
}
