using BloodDonationAPI.Models;
using System;
using System.Linq;

namespace BloodDonationAPI.Data
{
    public static class DbInitializer
    {
        public static void Initialize(ApplicationDbContext context)
        {
            if (!context.Users.Any())
            {
                var adminUser = new User
                {
                    Username = "admin",
                    Email = "admin@blooddonation.com",
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin@123"),
                    BloodType = "O+",
                    DateOfBirth = new DateTime(1990, 1, 1),
                    Gender = "Male",
                    PhoneNumber = "1234567890",
                    Address = "123 Health Ave, Medical City",
                    Role = "admin"
                };

                var regularUser = new User
                {
                    Username = "john_donor",
                    Email = "john@example.com",
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("User@123"),
                    BloodType = "A+",
                    DateOfBirth = new DateTime(1995, 5, 15),
                    Gender = "Male",
                    PhoneNumber = "9876543210",
                    Address = "456 Donor St, Life Town",
                    Role = "user"
                };

                context.Users.AddRange(adminUser, regularUser);
                context.SaveChanges();
            }

            if (!context.Events.Any())
            {
                var event1 = new Event
                {
                    Title = "City Community Blood Drive 2026",
                    Description = "Join us for our annual blood donation camp to support local hospital blood banks.",
                    Location = "Community Center Hall A, Central District",
                    EventDate = DateTime.UtcNow.AddDays(7),
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                };

                var event2 = new Event
                {
                    Title = "University Campus Blood Donation Day",
                    Description = "Calling all university students and faculty to donate blood and save lives.",
                    Location = "University Student Union Building",
                    EventDate = DateTime.UtcNow.AddDays(14),
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                };

                var pastEvent = new Event
                {
                    Title = "Metro Health Emergency Drive",
                    Description = "Emergency replenishment blood drive for regional trauma centers.",
                    Location = "City General Hospital Auditorium",
                    EventDate = DateTime.UtcNow.AddDays(-10),
                    CreatedAt = DateTime.UtcNow.AddDays(-20),
                    UpdatedAt = DateTime.UtcNow.AddDays(-10)
                };

                context.Events.AddRange(event1, event2, pastEvent);
                context.SaveChanges();

                if (!context.EventReports.Any())
                {
                    var report = new EventReport
                    {
                        EventId = pastEvent.Id,
                        ParticipatedPeopleCount = 45,
                        Cost = 1200.00m,
                        APositive = 12,
                        BPositive = 10,
                        ABPositive = 5,
                        OPositive = 15,
                        ANegative = 1,
                        BNegative = 1,
                        ABNegative = 0,
                        ONegative = 1
                    };
                    context.EventReports.Add(report);
                    context.SaveChanges();
                }
            }
        }
    }
}
