using FootballFieldBooking_New.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace FootballFieldBooking_New.Data
{
    public static class SeedData
    {
        public static async Task InitializeAsync(IServiceProvider serviceProvider)
        {
            var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = serviceProvider.GetRequiredService<UserManager<IdentityUser>>();
            var context = serviceProvider.GetRequiredService<ApplicationDbContext>();

            // Tạo Roles
            string[] roleNames = { "Admin", "Customer" };
            foreach (var roleName in roleNames)
            {
                var roleExist = await roleManager.RoleExistsAsync(roleName);
                if (!roleExist)
                {
                    await roleManager.CreateAsync(new IdentityRole(roleName));
                }
            }

            // Tạo Admin User
            var adminEmail = "admin@footballbooking.com";
            var adminPassword = "Admin@123456";

            var adminUser = await userManager.FindByEmailAsync(adminEmail);
            if (adminUser == null)
            {
                var newAdmin = new IdentityUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    EmailConfirmed = true
                };

                var result = await userManager.CreateAsync(newAdmin, adminPassword);
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(newAdmin, "Admin");

                    // Create admin profile
                    var adminProfile = new UserProfile
                    {
                        UserId = newAdmin.Id,
                        FullName = "Quản Trị Viên",
                        PhoneNumber = "0123456789",
                        Address = "Quận 1, TP.HCM",
                        DateOfBirth = new DateTime(1990, 1, 1),
                        Gender = "Male",
                        AvatarUrl = "/images/avatars/admin.jpg",
                        CreatedDate = DateTime.Now
                    };
                    context.UserProfiles.Add(adminProfile);
                    await context.SaveChangesAsync();
                }
            }

            // Thêm role Customer cho các user hiện tại (nếu chưa có role)
            var allUsers = await userManager.Users.ToListAsync();
            foreach (var user in allUsers)
            {
                var roles = await userManager.GetRolesAsync(user);
                if (!roles.Any())
                {
                    await userManager.AddToRoleAsync(user, "Customer");
                }
            }

            // =============================================
            // 3. SEED CUSTOMER USERS
            // =============================================
            var customers = new[]
            {
                new { Email = "nguyenvana@gmail.com", FullName = "Nguyễn Văn A", Phone = "0987654321", Address = "Quận 3, TP.HCM", DOB = new DateTime(1995, 5, 15), Gender = "Male" },
                new { Email = "tranthib@gmail.com", FullName = "Trần Thị B", Phone = "0976543210", Address = "Quận 5, TP.HCM", DOB = new DateTime(1998, 8, 20), Gender = "Female" },
                new { Email = "levanc@gmail.com", FullName = "Lê Văn C", Phone = "0965432109", Address = "Quận 7, TP.HCM", DOB = new DateTime(1992, 3, 10), Gender = "Male" },
                new { Email = "phamthid@gmail.com", FullName = "Phạm Thị D", Phone = "0954321098", Address = "Quận Bình Thạnh, TP.HCM", DOB = new DateTime(1996, 11, 25), Gender = "Female" },
                new { Email = "hoangvane@gmail.com", FullName = "Hoàng Văn E", Phone = "0943210987", Address = "Quận Tân Bình, TP.HCM", DOB = new DateTime(1994, 7, 30), Gender = "Male" }
            };

            foreach (var customer in customers)
            {
                var existingUser = await userManager.FindByEmailAsync(customer.Email);
                if (existingUser == null)
                {
                    var user = new IdentityUser
                    {
                        UserName = customer.Email,
                        Email = customer.Email,
                        EmailConfirmed = true,
                        PhoneNumber = customer.Phone
                    };

                    var result = await userManager.CreateAsync(user, "Customer@123");
                    if (result.Succeeded)
                    {
                        await userManager.AddToRoleAsync(user, "Customer");

                        // Create customer profile
                        var profile = new UserProfile
                        {
                            UserId = user.Id,
                            FullName = customer.FullName,
                            PhoneNumber = customer.Phone,
                            Address = customer.Address,
                            DateOfBirth = customer.DOB,
                            Gender = customer.Gender,
                            AvatarUrl = $"/images/avatars/{customer.Email.Split('@')[0]}.jpg",
                            CreatedDate = DateTime.Now
                        };
                        context.UserProfiles.Add(profile);
                    }
                }
            }
            await context.SaveChangesAsync();

            // =============================================
            // 4. SEED FIELD CATEGORIES
            // =============================================
            // Ensure all FieldCategories exist
            var catBongDa = await context.FieldCategories.FirstOrDefaultAsync(c => c.Name == "Bóng đá");
            if (catBongDa == null) { catBongDa = new FieldCategory { Name = "Bóng đá", Description = "Sân bóng đá cỏ nhân tạo và cỏ tự nhiên", SortOrder = 1 }; context.FieldCategories.Add(catBongDa); }
            
            var catFutsal = await context.FieldCategories.FirstOrDefaultAsync(c => c.Name == "Futsal");
            if (catFutsal == null) { catFutsal = new FieldCategory { Name = "Futsal", Description = "Sân futsal trong nhà", SortOrder = 2 }; context.FieldCategories.Add(catFutsal); }
            
            var catCauLong = await context.FieldCategories.FirstOrDefaultAsync(c => c.Name == "Cầu lông");
            if (catCauLong == null) { catCauLong = new FieldCategory { Name = "Cầu lông", Description = "Sân cầu lông trong nhà và ngoài trời", SortOrder = 3 }; context.FieldCategories.Add(catCauLong); }
            
            var catPickleball = await context.FieldCategories.FirstOrDefaultAsync(c => c.Name == "Pickleball");
            if (catPickleball == null) { catPickleball = new FieldCategory { Name = "Pickleball", Description = "Sân pickleball", SortOrder = 4 }; context.FieldCategories.Add(catPickleball); }
            
            var catBongRo = await context.FieldCategories.FirstOrDefaultAsync(c => c.Name == "Bóng rổ");
            if (catBongRo == null) { catBongRo = new FieldCategory { Name = "Bóng rổ", Description = "Sân bóng rổ", SortOrder = 5 }; context.FieldCategories.Add(catBongRo); }
            
            var catTennis = await context.FieldCategories.FirstOrDefaultAsync(c => c.Name == "Tennis");
            if (catTennis == null) { catTennis = new FieldCategory { Name = "Tennis", Description = "Sân tennis", SortOrder = 6 }; context.FieldCategories.Add(catTennis); }

            await context.SaveChangesAsync();

            // =============================================
            // 5. SEED / FIX FIELD TYPES CATEGORY MAPPING
            // =============================================
            var defaultFieldTypes = new[]
            {
                new { Name = "Sân 5 người", PlayerCount = 5, Desc = "Sân bóng đá mini dành cho 5 người mỗi đội", CatId = catBongDa.Id },
                new { Name = "Sân 7 người", PlayerCount = 7, Desc = "Sân bóng đá trung bình dành cho 7 người mỗi đội", CatId = catBongDa.Id },
                new { Name = "Sân 11 người", PlayerCount = 11, Desc = "Sân bóng đá chuẩn dành cho 11 người mỗi đội", CatId = catBongDa.Id },
                new { Name = "Sân Futsal tiêu chuẩn", PlayerCount = 5, Desc = "Sân futsal trong nhà tiêu chuẩn", CatId = catFutsal.Id },
                new { Name = "Sân Futsal mini", PlayerCount = 4, Desc = "Sân futsal mini 4 người mỗi đội", CatId = catFutsal.Id },
                new { Name = "Sân đơn", PlayerCount = 2, Desc = "Sân cầu lông đơn (1 vs 1)", CatId = catCauLong.Id },
                new { Name = "Sân đôi", PlayerCount = 4, Desc = "Sân cầu lông đôi (2 vs 2)", CatId = catCauLong.Id },
                new { Name = "Sân Pickleball đơn", PlayerCount = 2, Desc = "Sân pickleball dành cho đánh đơn", CatId = catPickleball.Id },
                new { Name = "Sân Pickleball đôi", PlayerCount = 4, Desc = "Sân pickleball dành cho đánh đôi", CatId = catPickleball.Id },
                new { Name = "Sân bóng rổ full", PlayerCount = 10, Desc = "Sân bóng rổ tiêu chuẩn full court", CatId = catBongRo.Id },
                new { Name = "Sân bóng rổ half", PlayerCount = 6, Desc = "Sân bóng rổ half court 3x3", CatId = catBongRo.Id },
                new { Name = "Sân đất nện", PlayerCount = 2, Desc = "Sân tennis mặt đất nện (clay)", CatId = catTennis.Id },
                new { Name = "Sân cứng", PlayerCount = 2, Desc = "Sân tennis mặt cứng (hard court)", CatId = catTennis.Id },
                new { Name = "Sân cỏ", PlayerCount = 2, Desc = "Sân tennis mặt cỏ (grass court)", CatId = catTennis.Id }
            };

            foreach (var item in defaultFieldTypes)
            {
                var ft = await context.FieldTypes.FirstOrDefaultAsync(f => f.Name == item.Name);
                if (ft == null)
                {
                    context.FieldTypes.Add(new FieldType
                    {
                        Name = item.Name,
                        PlayerCount = item.PlayerCount,
                        Description = item.Desc,
                        CategoryId = item.CatId
                    });
                }
                else
                {
                    ft.CategoryId = item.CatId;
                }
            }
            await context.SaveChangesAsync();

            // =============================================
            // 6. SEED / FIX FOOTBALL FIELDS (10 sân cho MỖI loại sân)
            // =============================================
            var allFieldTypes = await context.FieldTypes.Include(ft => ft.Category).ToListAsync();

            var fieldNamesByCategory = new Dictionary<string, string[]>()
            {
                ["Bóng đá"] = new[]
                {
                    "Sân bóng Chảo Lửa Tân Bình", "Sân bóng Tao Đàn", "Sân bóng Rạch Miễu", "Sân bóng Hoa Lư", "Sân bóng Kỳ Hòa",
                    "Sân bóng Celadon City", "Sân bóng Thống Nhất Mini", "Sân bóng K34 Cộng Hòa", "Sân bóng Thành Long", "Sân bóng Thới Hòa",
                    "Sân bóng Chu Văn An", "Sân bóng An Sương", "Sân bóng Gia Định", "Sân bóng Phú Thọ", "Sân bóng HCA Center"
                },
                ["Futsal"] = new[]
                {
                    "Sân Futsal Hưng Thạnh", "Sân Futsal Lãnh Binh Thắng", "Sân Futsal ĐH Tôn Đức Thắng", "Sân Futsal QK7 Arena", "Sân Futsal HVT Sport Center",
                    "Sân Futsal Rạch Miễu Indoor", "Sân Futsal Bách Khoa", "Sân Futsal Sư Phạm", "Sân Futsal Tân Bình Park", "Sân Futsal Hoàng Long Arena"
                },
                ["Cầu lông"] = new[]
                {
                    "CLB Cầu Lông Kỳ Hòa", "Sân Cầu Lông Sân Thống Nhất", "Sân Cầu Lông Tám Thảm", "Sân Cầu Lông Khang An", "Sân Cầu Lông Viettel Q10",
                    "Sân Cầu Lông Thới An", "Sân Cầu Lông Tân Sơn", "Sân Cầu Lông Hoàng Hoa Thám", "Sân Cầu Lông Bình Thạnh Hub", "Sân Cầu Lông Sunrise Park"
                },
                ["Pickleball"] = new[]
                {
                    "Sân Pickleball D-Sports Central", "Sân Pickleball Saigon Club", "Sân Pickleball Thảo Điền Pro", "Sân Pickleball Phu My Hung", "Sân Pickleball Landmark Court",
                    "Sân Pickleball District 2 Arena", "Sân Pickleball Tân Bình Star", "Sân Pickleball Bình Thạnh Master", "Sân Pickleball Green Park", "Sân Pickleball V-Pickle Center"
                },
                ["Bóng rổ"] = new[]
                {
                    "Sân Bóng Rổ Saigon Heat Arena", "Sân Bóng Rổ SSG Center", "Sân Bóng Rổ Phan Đình Phùng", "Sân Bóng Rổ Phú Thọ Dome", "Sân Bóng Rổ RMIT Sports Hall",
                    "Sân Bóng Rổ Hoà Bình Park", "Sân Bóng Rổ Nam Sài Gòn", "Sân Bóng Rổ Thảo Điền Court", "Sân Bóng Rổ Bình Tân Streetball", "Sân Bóng Rổ City Hoop"
                },
                ["Tennis"] = new[]
                {
                    "CLB Tennis Lan Anh", "Sân Tennis Phú Thọ Hub", "Sân Tennis Thảo Điền Country Club", "Sân Tennis Kỳ Hòa Park", "Sân Tennis Sài Gòn Pearl", "Sân Tennis Him Lam",
                    "Sân Tennis Khách Sạn Rex Court", "Sân Tennis Tân Bình Star", "Sân Tennis An Phú Center", "Sân Tennis Bình Thạnh Pro"
                }
            };

            var locations = new[]
            {
                "Khu A - 30 Cộng Hòa, Q. Tân Bình, TP.HCM",
                "Khu B - 1 Trịnh Hoài Đức, Q. Bình Thạnh, TP.HCM",
                "Khu C - 219 Lý Thường Kiệt, Q. 11, TP.HCM",
                "Khu D - 130 Hai Bà Trưng, Q. 1, TP.HCM",
                "Khu E - 268 Lý Thường Kiệt, Q. 10, TP.HCM",
                "Khu F - 15 Quốc Hương, Thảo Điền, Q. 2, TP.HCM",
                "Khu G - 1057 Nguyễn Văn Linh, Q. 7, TP.HCM",
                "Khu H - 55 D2, Q. Bình Thạnh, TP.HCM",
                "Khu I - 450 Lê Văn Sỹ, Q. 3, TP.HCM",
                "Khu K - 88 Nguyễn Thị Minh Khai, Q. 3, TP.HCM"
            };

            // Fix CategoryId cho tất cả sân hiện có trước
            var existingFieldsList = await context.FootballFields.Include(f => f.FieldType).ToListAsync();
            foreach (var f in existingFieldsList)
            {
                if (f.FieldType != null && f.FieldType.CategoryId.HasValue)
                {
                    f.CategoryId = f.FieldType.CategoryId.Value;
                }
            }
            await context.SaveChangesAsync();

            // Tạo thêm sân cho đủ 10 sân / loại sân
            var newFields = new List<FootballField>();

            foreach (var ft in allFieldTypes)
            {
                var existingCount = await context.FootballFields.CountAsync(f => f.FieldTypeId == ft.Id);
                var needed = 10 - existingCount;

                if (needed > 0)
                {
                    var catName = ft.Category?.Name ?? "Bóng đá";
                    var namePool = fieldNamesByCategory.ContainsKey(catName) ? fieldNamesByCategory[catName] : fieldNamesByCategory["Bóng đá"];

                    for (int i = 0; i < needed; i++)
                    {
                        var baseName = namePool[(existingCount + i) % namePool.Length];
                        var fieldName = $"{baseName} ({ft.Name} #{existingCount + i + 1})";
                        var location = locations[(existingCount + i) % locations.Length];

                        newFields.Add(new FootballField
                        {
                            Name = fieldName,
                            Description = $"Sân {ft.Name} chất lượng cao, bề mặt thi đấu tiêu chuẩn, hệ thống chiếu sáng hiện đại.",
                            Location = location,
                            ImageUrl = $"/images/fields/default-field.jpg",
                            IsAvailable = true,
                            FieldTypeId = ft.Id,
                            CategoryId = ft.CategoryId ?? catBongDa.Id
                        });
                    }
                }
            }

            if (newFields.Any())
            {
                context.FootballFields.AddRange(newFields);
                await context.SaveChangesAsync();
                Console.WriteLine($"✅ Đã seed thêm {newFields.Count} sân mới!");
            }

            // =============================================
            // 7. SEED TIME SLOTS
            // =============================================
            var activeFields = await context.FootballFields.Where(f => f.IsAvailable).ToListAsync();
            var timeSlotsToAdd = new List<TimeSlot>();

            foreach (var field in activeFields)
            {
                var existingSlotsCount = await context.TimeSlots.CountAsync(ts => ts.FootballFieldId == field.Id);
                
                if (existingSlotsCount == 0)
                {
                    var basePrice = field.FieldTypeId switch
                    {
                        1 => 200000, // Sân 5
                        2 => 600000, // Sân 7
                        3 => 1500000, // Sân 11
                        _ => 150000
                    };

                    // Sáng (6h-12h)
                    for (int hour = 6; hour < 12; hour++)
                    {
                        timeSlotsToAdd.Add(new TimeSlot
                        {
                            FootballFieldId = field.Id,
                            StartTime = new TimeSpan(hour, 0, 0),
                            EndTime = new TimeSpan(hour + 1, 0, 0),
                            PricePerHour = basePrice + (hour >= 8 ? 30000 : 0),
                            IsWeekend = false
                        });
                    }

                    // Chiều (14h-18h)
                    for (int hour = 14; hour < 18; hour++)
                    {
                        timeSlotsToAdd.Add(new TimeSlot
                        {
                            FootballFieldId = field.Id,
                            StartTime = new TimeSpan(hour, 0, 0),
                            EndTime = new TimeSpan(hour + 1, 0, 0),
                            PricePerHour = basePrice + 50000,
                            IsWeekend = false
                        });
                    }

                    // Tối (18h-22h)
                    for (int hour = 18; hour < 22; hour++)
                    {
                        timeSlotsToAdd.Add(new TimeSlot
                        {
                            FootballFieldId = field.Id,
                            StartTime = new TimeSpan(hour, 0, 0),
                            EndTime = new TimeSpan(hour + 1, 0, 0),
                            PricePerHour = basePrice + 100000,
                            IsWeekend = false
                        });
                    }
                }
            }

            if (timeSlotsToAdd.Any())
            {
                context.TimeSlots.AddRange(timeSlotsToAdd);
                await context.SaveChangesAsync();
                Console.WriteLine($"✅ Đã seed thêm {timeSlotsToAdd.Count} khung giờ mới!");
            }

            // =============================================
            // 8. SEED AMENITIES
            // =============================================
            var allFieldsForAmenities = await context.FootballFields.ToListAsync();
            var amenitiesToAdd = new List<Amenity>();

            foreach (var field in allFieldsForAmenities)
            {
                var existingAmenityCount = await context.Amenities.CountAsync(a => a.FootballFieldId == field.Id);
                if (existingAmenityCount == 0)
                {
                    // Dụng cụ
                    amenitiesToAdd.Add(new Amenity { FootballFieldId = field.Id, Name = "Giày / Vợt thể thao", Description = "Cho thuê dụng cụ thi đấu đạt chuẩn", Price = 30000, Category = AmenityCategory.Equipment, IconClass = "bi-boot-fill", IsAvailable = true });
                    amenitiesToAdd.Add(new Amenity { FootballFieldId = field.Id, Name = "Áo bib / Trang phục phân đội", Description = "Bộ 10 áo phân đội màu nổi bật", Price = 20000, Category = AmenityCategory.Equipment, IconClass = "bi-tsunami", IsAvailable = true });
                    amenitiesToAdd.Add(new Amenity { FootballFieldId = field.Id, Name = "Bóng / Vợt thi đấu tiêu chuẩn", Description = "Bóng hoặc vợt thi đấu đạt chuẩn", Price = 25000, Category = AmenityCategory.Equipment, IconClass = "bi-dribbble", IsAvailable = true });

                    // Nước uống
                    amenitiesToAdd.Add(new Amenity { FootballFieldId = field.Id, Name = "Nước suối Aquafina 500ml", Description = "Chai 500ml ướp lạnh", Price = 10000, Category = AmenityCategory.Drink, IconClass = "bi-cup-straw", IsAvailable = true });
                    amenitiesToAdd.Add(new Amenity { FootballFieldId = field.Id, Name = "Nước điện giải Revive 500ml", Description = "Bổ sung muối khoáng và năng lượng", Price = 15000, Category = AmenityCategory.Drink, IconClass = "bi-lightning-charge-fill", IsAvailable = true });
                    amenitiesToAdd.Add(new Amenity { FootballFieldId = field.Id, Name = "Trà đá bình lớn (5L)", Description = "Bình trà đá 5L siêu mát lạnh", Price = 30000, Category = AmenityCategory.Drink, IconClass = "bi-cup-hot-fill", IsAvailable = true });

                    // Snack
                    amenitiesToAdd.Add(new Amenity { FootballFieldId = field.Id, Name = "Snack Oishi / Poca", Description = "Bịch lớn nhiều vị", Price = 12000, Category = AmenityCategory.Snack, IconClass = "bi-cookie", IsAvailable = true });
                    amenitiesToAdd.Add(new Amenity { FootballFieldId = field.Id, Name = "Xúc xích Đức nướng", Description = "Xúc xích nóng hổi kèm tương ớt", Price = 15000, Category = AmenityCategory.Snack, IconClass = "bi-egg-fried", IsAvailable = true });
                }
            }

            if (amenitiesToAdd.Any())
            {
                context.Amenities.AddRange(amenitiesToAdd);
                await context.SaveChangesAsync();
                Console.WriteLine($"✅ Đã seed thêm {amenitiesToAdd.Count} tiện ích mới!");
            }

            Console.WriteLine("✅ Seeding completed successfully!");
        }
    }
}