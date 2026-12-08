using HimmelbarProjekt.Models;
using System.Data;

namespace HimmelbarProjekt.Interfaces
{
    public interface IUserRepository
    {
        public void CreateUser(UserModel user);
        


        //mtode til at hente alle users
        public List<UserModel> ReadAllUsers();
        
    }
}
