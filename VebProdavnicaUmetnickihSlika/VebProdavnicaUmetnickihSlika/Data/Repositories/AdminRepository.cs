using VebProdavnicaUmetnickihSlika.Data.Repositories;
using VebProdavnicaUmetnickihSlika.Models;
using Microsoft.EntityFrameworkCore;
using VebProdavnicaUmetnickihSlika.Models.Confirmation;
using VebProdavnicaUmetnickihSlika.Data.Repositories.IRepository;
using System.Security.Cryptography;
using AutoMapper;

namespace VebProdavnicaUmetnickihSlika.Data.Repositories
{
    public class AdminRepository : IAdminRepository
    {
        public static List<Admin> Admins {  get; set; } = new List<Admin>();
        private readonly ApplicationDBContext context;
        private readonly IMapper mapper;
        private readonly static int iterations = 1000;

        public AdminRepository(ApplicationDBContext context, IMapper mapper)
        {
            this.context = context;
            this.mapper = mapper;
        }

        //public AdminRepository()
        //{
        //    FillData();
        //}

        //private void FillData()
        //{
        //    var admin1 = HashPassword("testpassword");

        //    Admins.AddRange(new List<Admin>
        //    {
        //        new Admin
        //        {
        //            AdminId = Guid.Parse("CFD7FA84-8A27-4119-B6DB-5CFC1B0C94E1"),
        //            FirstName = "Petar",
        //            LastName = "Petrovic",
        //            UserName = "petar.petrovic",
        //            State = "Serbia",
        //            City = "Novi Sad",
        //            StreetAddress = "Radnicka 31",
        //            PostalCode = "22000",
        //            Role = RoleEnum.Admin,
        //            Email = "petar.petrovic@testmail.com",
        //            PhoneNumber = "01142342",
        //            Password = admin1.Item1,
        //            Salt = admin1.Item2
        //        }
        //    });
        //}

        //public bool AdminWithCredentialsExists(string username, string password)
        //{
        //    //Ukoliko je username jedinstveno ovo je uredu
        //    Admin admin = Admins.FirstOrDefault(u => u.UserName == username);

        //    if (admin == null)
        //    {
        //        return false;
        //    }

        //    //Ako smo našli korisnika sa tim korisničkim imenom proveravamo lozinku
        //    if (VerifyPassword(password, admin.Password, admin.Salt))
        //    {
        //        return true;
        //    }
        //    return false;
        //}

        public Admin GetAdminByUsernameAndPassword(string username, string password)
        {
            List<Admin> admin = context.Admins.ToList();

            for (int i = 0; i < admin.Count - 1; i++)
            {
                if (admin[i].UserName == username)
                {

                    if (BCrypt.Net.BCrypt.Verify(password, admin[i].Password))
                    {
                        return admin[i];
                    }
                }
            }
            return null;
            //return context.korisnik.FirstOrDefault(e => e.username == username && BCrypt.Net.BCrypt.Verify(password, e.pasword));
        }


        public AdminConfirmation CreateAdmin(Admin admin)
        {
            var createdEntity = context.Add(admin);
            return mapper.Map<AdminConfirmation>(createdEntity.Entity);
        }

        public void DeleteAdmin(Guid adminId)
        {
            var admin = GetAdminById(adminId);
            context.Remove(admin);
        }

        public Admin GetAdminById(Guid adminId)
        {
            return context.Admins.FirstOrDefault(e => e.AdminId == adminId);
        }

        public Admin GetAdminByUserName(string userName)
        {
            return context.Admins.FirstOrDefault(u => u.UserName == userName);
        }

        public List<Admin> GetAdmins()
        {
            return context.Admins.ToList();
        }

        public bool SaveChanges()
        {
            return context.SaveChanges() > 0;
        }

        public void UpdateAdmin(Admin admin)
        {
            //Nije potrebna implementacija jer EF core prati entitet koji smo izvukli iz baze
            //i kada promenimo taj objekat i odradimo SaveChanges sve izmene će biti perzistirane
        }

        public IEnumerable<Admin> FindAdmins(string? firstName, string? lastName, string? state, string? city, string? street, string? postalCode, string? email, string? phone)
        {
            var admins = context.Admins.AsQueryable();

            if (!string.IsNullOrEmpty(firstName))
            {
                admins = admins.Where(a => a.FirstName == firstName);
            }

            if (!string.IsNullOrEmpty(lastName))
            {
                admins = admins.Where(a => a.LastName == lastName);
            }

            if (!string.IsNullOrEmpty(state))
            {
                admins = admins.Where(a => a.State == state);
            }

            if (!string.IsNullOrEmpty(city))
            {
                admins = admins.Where(a => a.City == city);
            }

            if (!string.IsNullOrEmpty(street))
            {
                admins = admins.Where(a => a.StreetAddress == street);
            }

            if (!string.IsNullOrEmpty(postalCode))
            {
                admins = admins.Where(a => a.PostalCode == postalCode);
            }

            if (!string.IsNullOrEmpty(email))
            {
                admins = admins.Where(a => a.Email == email);
            }

            if (!string.IsNullOrEmpty(phone))
            {
                admins = admins.Where(a => a.PhoneNumber == phone);
            }
            

            return admins.ToList();
        }

        //public Tuple<string, string> HashPassword(string password)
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
    }
}
