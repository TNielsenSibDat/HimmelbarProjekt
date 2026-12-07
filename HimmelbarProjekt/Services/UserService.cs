using HimmelbarProjekt.Models;
using HimmelbarProjekt.Repositories;

namespace HimmelbarProjekt.Services
{
    public class UserService
    {
        UserRepository userRepository;
        public UserService(UserRepository userRepository)
        {
            this.userRepository = userRepository;
        }

        public void SaveUser(UserModel user)
        {
            userRepository.CreateUser(user);
        }

    }
}
