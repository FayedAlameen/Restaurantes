

namespace Restaurantes.Domain.Exceptions;

public class NotFoundException(string resourceType, string resourceIdentifire) 
    : Exception($"{resourceType} with Id {resourceIdentifire} doesn't exist")
{

}
