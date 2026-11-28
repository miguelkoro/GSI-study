namespace GSI.Domain.Common;
//Centralizaremos los errores de validación en una excepción propia
public class DomainException : Exception
{
    public DomainException(string message)
        : base(message)
    {
    }
}