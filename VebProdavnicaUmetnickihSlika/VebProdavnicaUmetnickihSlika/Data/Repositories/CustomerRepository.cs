using AutoMapper;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Security.Cryptography;
using VebProdavnicaUmetnickihSlika.Data.Repositories.IRepository;
using VebProdavnicaUmetnickihSlika.Models;
using VebProdavnicaUmetnickihSlika.Models.Confirmation;
using VebProdavnicaUmetnickihSlika.Models.DTO;

namespace VebProdavnicaUmetnickihSlika.Data.Repositories
{
    public class CustomerRepository : ICustomerRepository
    {
        private readonly ApplicationDBContext context;
        private readonly IMapper mapper;
        public static List<Customer> Customers { get; set; } = new List<Customer>();
        private readonly static int iterations = 1000;

        public CustomerRepository(ApplicationDBContext context, IMapper mapper)
        {
            this.context = context;
            this.mapper = mapper;
        }

        public Customer GetCustomerByUsernameAndPassword(string username, string password)
        {
            List<Customer> customer = context.Customers.ToList();

            for (int i = 0; i < customer.Count - 1; i++)
            {
                if (customer[i].UserName == username)
                {

                    if (BCrypt.Net.BCrypt.Verify(password, customer[i].Password))
                    {
                        return customer[i];
                    }
                }
            }
            return null;
        }

        public CustomerConfirmation CreateCustomer(Customer customer)
        {
            var createdCustomer = context.Add(customer);
            return mapper.Map<CustomerConfirmation>(createdCustomer.Entity);
        }

        

        public void DeleteCustomer(Guid customerId)
        {
            var customer = GetCustomerById(customerId);
            context.Remove(customer);
        }

        public Customer GetCustomerById(Guid customerId)
        {
            return context.Customers.FirstOrDefault(e => e.CustomerId == customerId);
        }

        public Customer GetCustomerByUserName(string userName)
        {
            return context.Customers.FirstOrDefault(u => u.UserName == userName);
        }

        public List<Customer> GetCustomers()
        {
            return context.Customers.ToList();
        }


        public bool SaveChanges()
        {
            return context.SaveChanges() > 0;
        }

        public void UpdateCustomer(Customer customer)
        {
            
        }

        public IEnumerable<Customer> FindCustomers(string? firstName, string? lastName, string? state, string? city, string? street, string? postalCode, string? email, string? phone)
        {
            var customers = context.Customers.AsQueryable();

            if (!string.IsNullOrEmpty(firstName))
            {
                customers = customers.Where(a => a.FirstName == firstName);
            }

            if (!string.IsNullOrEmpty(lastName))
            {
                customers = customers.Where(a => a.LastName == lastName);
            }

            if (!string.IsNullOrEmpty(state))
            {
                customers = customers.Where(a => a.State == state);
            }

            if (!string.IsNullOrEmpty(city))
            {
                customers = customers.Where(a => a.City == city);
            }

            if (!string.IsNullOrEmpty(street))
            {
                customers = customers.Where(a => a.StreetAddress == street);
            }

            if (!string.IsNullOrEmpty(postalCode))
            {
                customers = customers.Where(a => a.PostalCode == postalCode);
            }

            if (!string.IsNullOrEmpty(email))
            {
                customers = customers.Where(a => a.Email == email);
            }

            if (!string.IsNullOrEmpty(phone))
            {
                customers = customers.Where(a => a.PhoneNumber == phone);
            }


            return customers.ToList();
        }

        //private Tuple<string, string> HashPassword(string password)
        //{
        //    var sBytes = new byte[password.Length];
        //    new RNGCryptoServiceProvider().GetNonZeroBytes(sBytes);
        //    var salt = Convert.ToBase64String(sBytes);

        //    var derivedBytes = new Rfc2898DeriveBytes(password, sBytes, iterations);

        //    return new Tuple<string, string>
        //    (
        //        Convert.ToBase64String(derivedBytes.GetBytes(256)),
        //        salt
        //    );
        //}

        //public bool VerifyPassword(string password, string savedHash, string savedSalt)
        //{
        //    var saltBytes = Convert.FromBase64String(savedSalt);
        //    var rfc2898DeriveBytes = new Rfc2898DeriveBytes(password, saltBytes, iterations);
        //    if (Convert.ToBase64String(rfc2898DeriveBytes.GetBytes(256)) == savedHash)
        //    {
        //        return true;
        //    }
        //    return false;
        //}

        //public bool CustomerWithCredentialsExists(string username, string password)
        //{
        //    //Ukoliko je username jedinstveno ovo je uredu
        //    Customer customer = Customers.FirstOrDefault(u => u.UserName == username);

        //    if (customer == null)
        //    {
        //        return false;
        //    }

        //    //Ako smo našli korisnika sa tim korisničkim imenom proveravamo lozinku
        //    if (VerifyPassword(password, customer.Password, customer.Salt))
        //    {
        //        return true;
        //    }
        //    return false;
        //}
    }
}
