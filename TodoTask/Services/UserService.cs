using TodoTask.Data;
using TodoTask.Models;

namespace TodoTask.Services
{
    public class UserService
    {
        private readonly TodoTaskContext _context;

        public UserService(TodoTaskContext context)
        {
            _context = context;
        }

        #region GetUserById
        public async Task<UserModel?> GetUserByIdAsync(int id)
        {
            return await _context.Users.FindAsync(id);
        }
        #endregion

        #region UpdateUser
        public async Task UpdateUser(UserModel userToUpdate)
        {
            _context.Users.Update(userToUpdate);
            await _context.SaveChangesAsync();
        }
        #endregion

        #region DeleteUser
        public async Task DeleteUser(int id)
        {
            var user = await _context.Users.FindAsync(id);

            if(user != null)
            {
                _context.Users.Remove(user);
                await _context.SaveChangesAsync();
            }
        }
        #endregion
    }
}
