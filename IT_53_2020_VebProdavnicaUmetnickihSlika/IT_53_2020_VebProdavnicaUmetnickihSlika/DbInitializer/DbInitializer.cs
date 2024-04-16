using IT_53_2020_VebProdavnicaUmetnickihSlika.Data;
using IT_53_2020_VebProdavnicaUmetnickihSlika.Models;
using IT_53_2020_VebProdavnicaUmetnickihSlika.Utility;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace IT_53_2020_VebProdavnicaUmetnickihSlika.DbInitializer
{
    public class DbInitializer : IDbInitializer
    {
        private readonly UserManager<IdentityUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly ApplicationDBContext _db;

        public DbInitializer(
            UserManager<IdentityUser> userManager,
            RoleManager<IdentityRole> roleManager,
            ApplicationDBContext db )
        {
            _roleManager = roleManager;
            _userManager = userManager;
            _db = db;
        }

        public void Initialize()
        {
            //Primenjuje migracije na bazu za one koje još nisu primenjene
            try
            {
                if (_db.Database.GetPendingMigrations().Count() > 0)
                {
                    _db.Database.Migrate();
                }
            }
            catch ( Exception ex )
            {

            }
            //Kreira uloge ukoliko nisu kreirane
            if (!_roleManager.RoleExistsAsync(SD.Role_Admin).GetAwaiter().GetResult())
            {
                _roleManager.CreateAsync(new IdentityRole(SD.Role_Admin)).GetAwaiter().GetResult();
                _roleManager.CreateAsync(new IdentityRole(SD.Role_Employee)).GetAwaiter().GetResult();
                _roleManager.CreateAsync(new IdentityRole(SD.Role_User_Cust)).GetAwaiter().GetResult();

                //kreira administratora, ako nije kreiran

                _userManager.CreateAsync(new Admin
                {
                    FirstName = "Djordje",
                    LastName = "Radivojsic",
                    Email = "admin@gmail.com",
                    UserName = "DjordjeRadivojsic",
                    PhoneNumber = "111222333",
                    StreetAddress = "temp 123",
                    State = "Serbia",
                    PostalCode = "22000",
                    City = "Novi Sad"

                }, "Admin123*").GetAwaiter().GetResult();

                Admin admin = _db.Admins.FirstOrDefault(a => a.Email == "admin@gmail.com");

                _userManager.AddToRoleAsync(admin, SD.Role_Admin).GetAwaiter().GetResult();
            }
            return;
        }

    }
}
