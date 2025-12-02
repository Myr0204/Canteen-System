using SQLite;
using AltCo_Canteen_System.Models;

namespace AltCo_Canteen_System.Services
{
    public class DatabaseService
    {
        private SQLiteAsyncConnection _database;
        private readonly string _dbPath;

        public DatabaseService()
        {
            _dbPath = Path.Combine(FileSystem.AppDataDirectory, "altco.db3");
            System.Diagnostics.Debug.WriteLine($"Database path: {_dbPath}");
        }

        private async Task Init()
        {
            try
            {
                if (_database != null)
                    return;

                System.Diagnostics.Debug.WriteLine("Initializing database...");
                _database = new SQLiteAsyncConnection(_dbPath);

                await _database.CreateTableAsync<User>();
                await _database.CreateTableAsync<ConcessionaireModel>();
                await _database.CreateTableAsync<MenuItemModel>();
                await _database.CreateTableAsync<Order>();
                await _database.CreateTableAsync<OrderItem>();

                System.Diagnostics.Debug.WriteLine("Database tables created");

                // Create default admin
                var adminExists = await _database.Table<User>()
                    .Where(u => u.Role == UserRole.Admin)
                    .CountAsync() > 0;

                if (!adminExists)
                {
                    System.Diagnostics.Debug.WriteLine("Creating default admin...");
                    await _database.InsertAsync(new User
                    {
                        Username = "admin",
                        Password = "admin123",
                        FullName = "System Admin",
                        Email = "admin@altco.com",
                        Role = UserRole.Admin,
                        CreatedAt = DateTime.Now
                    });
                    System.Diagnostics.Debug.WriteLine("Default admin created");
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Database initialization error: {ex.Message}");
                System.Diagnostics.Debug.WriteLine($"Stack trace: {ex.StackTrace}");
                throw;
            }
        }

        // USER METHODS
        public async Task<User> LoginAsync(string username, string password)
        {
            try
            {
                await Init();
                return await _database.Table<User>()
                    .Where(u => u.Username == username && u.Password == password)
                    .FirstOrDefaultAsync();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Login error: {ex.Message}");
                return null;
            }
        }

        public async Task<int> SaveUserAsync(User user)
        {
            try
            {
                await Init();
                if (user.Id != 0)
                    return await _database.UpdateAsync(user);
                else
                {
                    user.CreatedAt = DateTime.Now;
                    return await _database.InsertAsync(user);
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Save user error: {ex.Message}");
                throw;
            }
        }

        public async Task<User> GetUserByUsernameAsync(string username)
        {
            try
            {
                await Init();
                return await _database.Table<User>()
                    .Where(u => u.Username == username)
                    .FirstOrDefaultAsync();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Get user error: {ex.Message}");
                return null;
            }
        }

        public async Task<User> GetUserByEmailAsync(string email)
        {
            try
            {
                await Init();
                return await _database.Table<User>()
                    .Where(u => u.Email == email)
                    .FirstOrDefaultAsync();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Get user by email error: {ex.Message}");
                return null;
            }
        }

        public async Task<User> GetUserBySchoolIdAsync(string schoolId)
        {
            try
            {
                await Init();
                return await _database.Table<User>()
                    .Where(u => u.SchoolId == schoolId)
                    .FirstOrDefaultAsync();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Get user by school ID error: {ex.Message}");
                return null;
            }
        }

        // CONCESSIONAIRE METHODS
        public async Task<int> SaveConcessionaireAsync(ConcessionaireModel concessionaire)
        {
            try
            {
                await Init();
                if (concessionaire.Id != 0)
                    return await _database.UpdateAsync(concessionaire);
                else
                {
                    concessionaire.DateCreated = DateTime.Now;
                    return await _database.InsertAsync(concessionaire);
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Save concessionaire error: {ex.Message}");
                throw;
            }
        }

        public async Task<ConcessionaireModel> LoginConcessionaireAsync(string username, string password)
        {
            try
            {
                await Init();
                return await _database.Table<ConcessionaireModel>()
                    .Where(c => c.Username == username && c.Password == password)
                    .FirstOrDefaultAsync();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Concessionaire login error: {ex.Message}");
                return null;
            }
        }

        public async Task<ConcessionaireModel> GetConcessionaireByNameAsync(string name)
        {
            try
            {
                await Init();
                return await _database.Table<ConcessionaireModel>()
                    .Where(c => c.ConcessionName == name)
                    .FirstOrDefaultAsync();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Get concessionaire error: {ex.Message}");
                return null;
            }
        }

        public async Task<ConcessionaireModel> GetConcessionaireByUsernameAsync(string username)
        {
            try
            {
                await Init();
                return await _database.Table<ConcessionaireModel>()
                    .Where(c => c.Username == username)
                    .FirstOrDefaultAsync();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Get concessionaire by username error: {ex.Message}");
                return null;
            }
        }

        public async Task<List<ConcessionaireModel>> GetAllConcessionairesAsync()
        {
            try
            {
                await Init();
                return await _database.Table<ConcessionaireModel>().ToListAsync();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Get all concessionaires error: {ex.Message}");
                return new List<ConcessionaireModel>();
            }
        }

        // MENU ITEM METHODS
        public async Task<int> SaveMenuItemAsync(MenuItemModel item)
        {
            try
            {
                await Init();
                item.UpdatedAt = DateTime.Now;
                if (item.Id != 0)
                    return await _database.UpdateAsync(item);
                else
                {
                    item.CreatedAt = DateTime.Now;
                    item.IsAvailable = item.QuantityAvailable > 0;
                    return await _database.InsertAsync(item);
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Save menu item error: {ex.Message}");
                throw;
            }
        }

        public async Task<List<MenuItemModel>> GetMenuItemsByConcessionaireAsync(int concessionaireId)
        {
            try
            {
                await Init();
                return await _database.Table<MenuItemModel>()
                    .Where(m => m.ConcessionaireId == concessionaireId)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Get menu items error: {ex.Message}");
                return new List<MenuItemModel>();
            }
        }

        public async Task<List<MenuItemModel>> GetAvailableMenuItemsAsync()
        {
            try
            {
                await Init();
                return await _database.Table<MenuItemModel>()
                    .Where(m => m.IsAvailable && m.QuantityAvailable > 0)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Get available menu items error: {ex.Message}");
                return new List<MenuItemModel>();
            }
        }

        // ORDER METHODS
        public async Task<int> SaveOrderAsync(Order order)
        {
            try
            {
                await Init();
                if (order.Id != 0)
                    return await _database.UpdateAsync(order);
                else
                {
                    order.OrderDate = DateTime.Now;
                    return await _database.InsertAsync(order);
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Save order error: {ex.Message}");
                throw;
            }
        }

        public async Task<List<Order>> GetOrdersByCustomerAsync(int customerId)
        {
            try
            {
                await Init();
                return await _database.Table<Order>()
                    .Where(o => o.CustomerId == customerId)
                    .OrderByDescending(o => o.OrderDate)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Get customer orders error: {ex.Message}");
                return new List<Order>();
            }
        }

        public async Task<List<Order>> GetOrdersByConcessionaireAsync(int concessionaireId)
        {
            try
            {
                await Init();
                return await _database.Table<Order>()
                    .Where(o => o.ConcessionaireId == concessionaireId)
                    .OrderByDescending(o => o.OrderDate)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Get concessionaire orders error: {ex.Message}");
                return new List<Order>();
            }
        }
    }
}