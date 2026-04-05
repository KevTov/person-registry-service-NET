using PersonRegistry.Domain.Entities;

namespace PersonRegistry.Domain.Interfaces
{
    public interface IPersonRepository
    {
        bool ExistsByDocumentId(string documentId);
        void Register(Person person);
    }
}
