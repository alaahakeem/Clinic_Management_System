using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using MediCareMVC.Data;
using MediCareMVC.Models;

var builder = WebApplication.CreateBuilder(args);

// ─── Database ───
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// ─── Identity ───
builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
{
    // Password settings (relaxed for development)
    options.Password.RequireDigit = false;
    options.Password.RequireLowercase = false;
    options.Password.RequireUppercase = false;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequiredLength = 6;
})
.AddEntityFrameworkStores<ApplicationDbContext>()
.AddDefaultTokenProviders();

// ─── Cookie configuration ───
builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Account/Login";
    options.AccessDeniedPath = "/Account/AccessDenied";
    options.LogoutPath = "/Account/Logout";
});

// ─── MVC ───
builder.Services.AddControllersWithViews();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

//app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Account}/{action=Login}/{id?}");

// ─── Seed Roles and Admin User ───
using (var scope = app.Services.CreateScope())
{
    var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
    var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();

    // Create roles
    string[] roles = { "Admin", "Patient", "Doctor" };
    foreach (var role in roles)
    {
        if (!await roleManager.RoleExistsAsync(role))
            await roleManager.CreateAsync(new IdentityRole(role));
    }

    // Create default admin user
    var adminEmail = "admin@medicare.com";
    var adminPhone = "01000000000";
    var adminPassword = "Admin@123";

    if (await userManager.FindByEmailAsync(adminEmail) == null)
    {
        var admin = new ApplicationUser
        {
            UserName = adminPhone,
            Email = adminEmail,
            PhoneNumber = adminPhone,
            FullName = "System Admin",
            EmailConfirmed = true
        };

        var result = await userManager.CreateAsync(admin, adminPassword);
        if (result.Succeeded)
        {
            await userManager.AddToRoleAsync(admin, "Admin");
        }
    }

    // Seed Doctors
    var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    if (!dbContext.Doctors.Any(d => d.ApplicationUserId != null))
    {
        dbContext.Doctors.RemoveRange(dbContext.Doctors);
        await dbContext.SaveChangesAsync();

        string[] specialties = { "Internal Medicine", "Surgery", "Cosmetic", "Neurology", "Psychiatry", "Ophthalmology" };
        string[] firstNames = { "Ahmed", "Sara", "Omar", "Layla", "Khaled", "Mona", "Ali", "Fatima", "Hassan", "Nour", "Mahmoud", "Yasmine", "Tarek", "Salma", "Kareem", "Heba", "Mostafa", "Dina", "Youssef", "Rana", "Ziad", "Habiba", "Amr", "Noha" };
        string[] lastNames = { "Hassan", "Mostafa", "Farouk", "Mahmoud", "Ibrahim", "Ali", "Osman", "Tawfik", "Salem", "Fouad", "Gaber", "Nassar", "Zaki", "El-Din", "Kamal", "Mansour", "Amin", "Saad", "Ezz", "Fahmy" };
        string[] areas = { "Tahrir St, Cairo", "Nasr City, Cairo", "Heliopolis Ave, Cairo", "Dokki St, Giza", "Maadi St, Cairo", "Mohandiseen, Giza", "Zamalek, Cairo", "New Cairo", "6th of October, Giza", "Sheikh Zayed, Giza" };
        
        var random = new Random();
        var doctors = new List<Doctor>();

        foreach (var specialty in specialties)
        {
            for (int i = 0; i < 20; i++)
            {
                var fName = firstNames[random.Next(firstNames.Length)];
                var lName = lastNames[random.Next(lastNames.Length)];
                var area = areas[random.Next(areas.Length)];
                var phone = $"01{random.Next(0, 3)}{random.Next(0, 10)}{random.Next(100, 1000):D3}{random.Next(1000, 10000):D4}";
                
                var docUser = new ApplicationUser
                {
                    UserName = phone,
                    Email = $"dr{fName.ToLower()}{lName.ToLower()}{i}{random.Next(10, 99)}@medicare.com",
                    PhoneNumber = phone,
                    FullName = $"Dr. {fName} {lName}",
                    EmailConfirmed = true
                };

                var userResult = await userManager.CreateAsync(docUser, "Doctor@123");
                if (userResult.Succeeded)
                {
                    await userManager.AddToRoleAsync(docUser, "Doctor");
                }

                var days = new[] { "Sat", "Sun", "Mon", "Tue", "Wed", "Thu" };
                var day1 = days[random.Next(days.Length)];
                var day2 = days[random.Next(days.Length)];
                while(day1 == day2) day2 = days[random.Next(days.Length)];
                
                var time1 = $"{day1} 9:00 AM - 11:00 AM";
                var time2 = $"{day1} 1:00 PM - 3:00 PM";
                var time3 = $"{day2} 10:00 AM - 12:00 PM";
                var time4 = $"{day2} 4:00 PM - 6:00 PM";
                
                doctors.Add(new Doctor 
                { 
                    Name = $"Dr. {fName} {lName}", 
                    Specialty = specialty, 
                    Phone = phone, 
                    Address = $"{random.Next(1, 100)} {area}", 
                    AvailableTimes = $"{time1} / {time2} / {time3} / {time4}",
                    ApplicationUserId = docUser.Id
                });
            }
        }
        
        dbContext.Doctors.AddRange(doctors);
        await dbContext.SaveChangesAsync();
    }
}


app.Run();
