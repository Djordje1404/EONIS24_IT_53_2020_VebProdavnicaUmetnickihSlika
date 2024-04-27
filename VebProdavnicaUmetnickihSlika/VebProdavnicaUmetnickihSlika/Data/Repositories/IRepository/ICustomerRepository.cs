using VebProdavnicaUmetnickihSlika.Models;
using VebProdavnicaUmetnickihSlika.Models.Confirmation;

namespace VebProdavnicaUmetnickihSlika.Data.Repositories.IRepository
{
    public interface ICustomerRepository
    {
        List<Customer> GetCustomers();

        Customer GetCustomerById(Guid customerId);

        CustomerConfirmation CreateCustomer(Customer customer);

        void UpdateCustomer(Customer customer);

        void DeleteCustomer(Guid customerId);

        bool SaveChanges();

        public Customer GetCustomerByUserName(string userName);
        //public bool CustomerWithCredentialsExists(string username, string password);

        public Customer GetCustomerByUsernameAndPassword(string username, string password);
        IEnumerable<Customer> FindCustomers(String? firstName, String? lastName, String? state, String? city, String? street, String? postalCode, String? email, String? phone);

        
    }
}
