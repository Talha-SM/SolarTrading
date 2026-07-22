using SolarTrading.DTOs;
using SolarTrading.Models;

namespace SolarTrading.Interfaces
{
    public interface IAuthRepo
    {
        tblUser Login(string email, string password);
        bool Signup(UserDTO dto);
    }
}
