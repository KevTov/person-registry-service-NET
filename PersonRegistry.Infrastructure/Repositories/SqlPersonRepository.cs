using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using PersonRegistry.Domain.Entities;
using PersonRegistry.Domain.Interfaces;

namespace PersonRegistry.Infrastructure.Repositories
{
    public class SqlPersonRepository : IPersonRepository
    {
        private readonly string _connectionString;

        public SqlPersonRepository()
        {
            _connectionString = ConfigurationManager.ConnectionStrings["PersonRegistryConnection"].ConnectionString;
        }

        public bool ExistsByDocumentId(string documentId)
        {
            const string query = "SELECT COUNT(1) FROM registry.Persons WHERE DocumentId = @DocumentId";

            using (var connection = new SqlConnection(_connectionString))
            using (var command = new SqlCommand(query, connection))
            {
                command.Parameters.Add("@DocumentId", SqlDbType.NVarChar, 50).Value = documentId;
                connection.Open();
                return (int)command.ExecuteScalar() > 0;
            }
        }

        public void Register(Person person)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                connection.Open();
                using (var transaction = connection.BeginTransaction())
                {
                    try
                    {
                        int personId = InsertPerson(person, connection, transaction);
                        InsertPhoneNumbers(person, personId, connection, transaction);
                        InsertEmailAddresses(person, personId, connection, transaction);
                        InsertPhysicalAddresses(person, personId, connection, transaction);

                        transaction.Commit();
                    }
                    catch
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
        }

        private int InsertPerson(Person person, SqlConnection connection, SqlTransaction transaction)
        {
            const string query = @"
                INSERT INTO registry.Persons (DocumentId, FirstNames, LastNames, DateOfBirth)
                VALUES (@DocumentId, @FirstNames, @LastNames, @DateOfBirth);
                SELECT SCOPE_IDENTITY();";

            using (var command = new SqlCommand(query, connection, transaction))
            {
                command.Parameters.Add("@DocumentId", SqlDbType.NVarChar, 50).Value = person.DocumentId;
                command.Parameters.Add("@FirstNames", SqlDbType.NVarChar, 150).Value = person.FirstNames;
                command.Parameters.Add("@LastNames", SqlDbType.NVarChar, 150).Value = person.LastNames;
                command.Parameters.Add("@DateOfBirth", SqlDbType.Date).Value = person.DateOfBirth;

                return (int)(decimal)command.ExecuteScalar();
            }
        }

        private void InsertPhoneNumbers(Person person, int personId, SqlConnection connection, SqlTransaction transaction)
        {
            const string query = @"
                INSERT INTO registry.PhoneNumbers (PersonId, Number)
                VALUES (@PersonId, @Number)";

            foreach (var phone in person.PhoneNumbers)
            {
                using (var command = new SqlCommand(query, connection, transaction))
                {
                    command.Parameters.Add("@PersonId", SqlDbType.Int).Value = personId;
                    command.Parameters.Add("@Number", SqlDbType.NVarChar, 20).Value = phone.Number;
                    command.ExecuteNonQuery();
                }
            }
        }

        private void InsertEmailAddresses(Person person, int personId, SqlConnection connection, SqlTransaction transaction)
        {
            const string query = @"
                INSERT INTO registry.EmailAddresses (PersonId, Address)
                VALUES (@PersonId, @Address)";

            foreach (var email in person.EmailAddresses)
            {
                using (var command = new SqlCommand(query, connection, transaction))
                {
                    command.Parameters.Add("@PersonId", SqlDbType.Int).Value = personId;
                    command.Parameters.Add("@Address", SqlDbType.NVarChar, 255).Value = email.Address;
                    command.ExecuteNonQuery();
                }
            }
        }

        private void InsertPhysicalAddresses(Person person, int personId, SqlConnection connection, SqlTransaction transaction)
        {
            const string query = @"
                INSERT INTO registry.PhysicalAddresses (PersonId, AddressLine, City, State, Country)
                VALUES (@PersonId, @AddressLine, @City, @State, @Country)";

            foreach (var address in person.PhysicalAddresses)
            {
                using (var command = new SqlCommand(query, connection, transaction))
                {
                    command.Parameters.Add("@PersonId", SqlDbType.Int).Value = personId;
                    command.Parameters.Add("@AddressLine", SqlDbType.NVarChar, 500).Value = address.AddressLine;
                    command.Parameters.Add("@City", SqlDbType.NVarChar, 100).Value = (object)address.City ?? System.DBNull.Value;
                    command.Parameters.Add("@State", SqlDbType.NVarChar, 100).Value = (object)address.State ?? System.DBNull.Value;
                    command.Parameters.Add("@Country", SqlDbType.NVarChar, 100).Value = (object)address.Country ?? System.DBNull.Value;
                    command.ExecuteNonQuery();
                }
            }
        }
    }
}
