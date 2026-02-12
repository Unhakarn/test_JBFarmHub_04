using Jbfarmhubbend.Database;
using Jbfarmhubbend.Models.Auth;
using Jbfarmhubbend.Models.Facility;
using Jbfarmhubbend.Models.MasterData;
using Jbfarmhubbend.Models.Workflow;
using Microsoft.EntityFrameworkCore;

namespace Jbfarmhubbend.Database
{
    public static class DbInitializer
    {
        public static async Task SeedAsync(AppDbContext context)
        {
            // 1. Roles (Professional Mapping)
            var requiredRoles = new[] { "Admin", "Executive", "FarmManager", "Supervisor", "Staff", "Viewer" };
            foreach (var roleName in requiredRoles)
            {
                if (!await context.Roles.AnyAsync(r => r.Name == roleName))
                {
                    context.Roles.Add(new Role 
                    { 
                        Name = roleName, 
                        Description = $"{roleName} position in the farm" 
                    });
                }
            }
            await context.SaveChangesAsync();

            // 2. Default Users for Testing (Always Ensure Pass123! in Seed)
            var usersToSeed = new[]
            {
                new { Username = "admin", Email = "admin@jbfarmhub.com", First = "System", Last = "Administrator", Role = "Admin" },
                new { Username = "manager01", Email = "manager@jbfarmhub.com", First = "Chonburi", Last = "Manager", Role = "FarmManager" },
                new { Username = "supervisor01", Email = "supervisor@jbfarmhub.com", First = "Vichai", Last = "Supervisor", Role = "Supervisor" },
                new { Username = "staff01", Email = "staff@jbfarmhub.com", First = "Somchai", Last = "Staff", Role = "Staff" }
            };

            foreach (var u in usersToSeed)
            {
                var user = await context.Users.FirstOrDefaultAsync(usr => usr.Username == u.Username);
                if (user == null)
                {
                    user = new User
                    {
                        Username = u.Username,
                        Email = u.Email,
                        FirstName = u.First,
                        LastName = u.Last,
                        IsActive = true
                    };
                    context.Users.Add(user);
                    await context.SaveChangesAsync();

                    var role = await context.Roles.FirstAsync(r => r.Name == u.Role);
                    context.UserRoles.Add(new UserRole { UserId = user.Id, RoleId = role.Id });
                }
                
                // Always force reset password in seed for dev reliability
                user.PasswordHash = BCrypt.Net.BCrypt.HashPassword("Pass123!");
            }
            await context.SaveChangesAsync();

            // 3. Facility (Farm)
            if (!await context.FacilityNodes.AnyAsync(f => f.Code == "HQ"))
            {
                var root = new FacilityNode { Name = "JBFarm HQ", Type = "Organization", Code = "HQ" };
                context.FacilityNodes.Add(root);
                await context.SaveChangesAsync();

                var farm = new FacilityNode { Name = "JBFarm Chonburi 01", Type = "Farm", Code = "FRM-CH01", ParentId = root.Id };
                context.FacilityNodes.Add(farm);
                await context.SaveChangesAsync();

                context.Warehouses.Add(new Models.Warehouse.Warehouse
                {
                    Name = "Main Warehouse", Code = "WH-01", FacilityNodeId = farm.Id, Description = "Central stock"
                });
                await context.SaveChangesAsync();
            }

            // 4. Master Data
            if (!await context.UOMs.AnyAsync(u => u.Code == "KG"))
            {
                context.UOMs.AddRange(
                    new UOM { Name = "Kilogram", Code = "KG" },
                    new UOM { Name = "Bag", Code = "BAG" }
                );
                await context.SaveChangesAsync();

                var feedCat = new ItemCategory { Name = "Animal Feed", Code = "FEED" };
                context.ItemCategories.Add(feedCat);
                await context.SaveChangesAsync();

                context.Items.Add(new Item 
                { 
                    Name = "Starter Feed P01", Code = "ITM-F01", ItemCategoryId = feedCat.Id, BaseUomId = (await context.UOMs.FirstAsync(u => u.Code == "BAG")).Id, Price = 850 
                });
                await context.SaveChangesAsync();
            }

            // 5. Workflow Configuration (Syncing to Professional Steps)
            var workflowName = "Professional PR Approval Flow"; // Unique name for new flow
            var prWorkflow = await context.ApprovalWorkflows.FirstOrDefaultAsync(w => w.DocumentType == "PurchaseRequest");
            
            if (prWorkflow == null)
            {
                prWorkflow = new ApprovalWorkflow
                {
                    Name = workflowName,
                    DocumentType = "PurchaseRequest",
                    Description = "2-Step Approval: Supervisor -> Farm Manager"
                };
                context.ApprovalWorkflows.Add(prWorkflow);
            }
            else 
            {
                prWorkflow.Name = workflowName; // Ensure the name is updated
            }
            await context.SaveChangesAsync();

            // ALWAYS clear and re-add steps in Development to ensure synchronization with roles
            var existingSteps = await context.ApprovalWorkflowSteps
                .Where(s => s.ApprovalWorkflowId == prWorkflow.Id)
                .ToListAsync();
            context.ApprovalWorkflowSteps.RemoveRange(existingSteps);
            await context.SaveChangesAsync();

            var supervisorRole = await context.Roles.FirstAsync(r => r.Name == "Supervisor");
            var managerRole = await context.Roles.FirstAsync(r => r.Name == "FarmManager");

            context.ApprovalWorkflowSteps.AddRange(
                new ApprovalWorkflowStep 
                { 
                    ApprovalWorkflowId = prWorkflow.Id, StepOrder = 1, Name = "Supervisor Review", RoleId = supervisorRole.Id, IsFinalStep = false 
                },
                new ApprovalWorkflowStep 
                { 
                    ApprovalWorkflowId = prWorkflow.Id, StepOrder = 2, Name = "Farm Manager Approval", RoleId = managerRole.Id, IsFinalStep = true 
                }
            );
            await context.SaveChangesAsync();
        }
    }
}
