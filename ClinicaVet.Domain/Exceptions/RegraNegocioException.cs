namespace ClinicaVet.Domain.Exceptions
{
    // lançada quando alguma regra de negócio é violada
    public class RegraNegocioException : Exception
    {
        public RegraNegocioException(string mensagem) : base(mensagem)
        {
        }
    }
}
