using SEP490_G161_Fall2025_HRMS.Helpers;
using SEP490_G161_Fall2025_HRMS.Interfaces.Repositories;
using SEP490_G161_Fall2025_HRMS.Interfaces.Services;
using SEP490_G161_Fall2025_HRMS.Interfaces.UnitOfWork;
using SEP490_G161_Fall2025_HRMS.Models;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace SEP490_G161_Fall2025_HRMS.Services
{
    public class UserService : IUserService
    {
        private readonly IUnitOfWork _unitOfWork;
        public UserService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        public User? Login(string username, string password)
        {
            var hash = HashPasswordSHA512(password);
            return _unitOfWork.Users.GetByCredentials(username, hash);
        }

        public void AddNewUser(string username, string password)
        {
            try
            {
                if(_unitOfWork.Users.Exsist(username))
                {
                    throw new Exception(MessageProvider.GetContent("MSG04"));
                }
                if (!IsValidPassword(password))
                {
                    throw new Exception(MessageProvider.GetContent("MSG05"));
                }
                var defaultRole = _unitOfWork.Roles.SetDefault();

                User newUser = new User()
                {
                    Username = username,
                    Email = username + "@gmail.com",
                    PasswordHash = HashPasswordSHA512(password),
                    Status = "Active",
                    CreatedAt = DateTime.Now,
                    Roles = new List<Role> { defaultRole }
                };
                _unitOfWork.Users.AddNewUser(newUser);
                _unitOfWork.Complete();
            }
            catch (Exception ex)
            {
                throw new Exception("");
            }
        }
        //SHA-512 Standard Encryption
        private string HashPasswordSHA512(string password)
        {
            using var sha512 = System.Security.Cryptography.SHA512.Create();
            var bytes = System.Text.Encoding.UTF8.GetBytes(password);
            var hashBytes = sha512.ComputeHash(bytes);
            return Convert.ToBase64String(hashBytes);
        }
        private bool IsValidPassword(string password)
        {
            //Rule:
            // (?=.*[A-Z]) - Must contain at least one uppercase letter (A–Z).
            // (?=.*[a-z]) — Must contain at least one lowercase letter (a–z).
            // (?=.*\d) — Must contain at least one digit (0–9).
            // (?=.*[\W_]) — Must contain at least one special character (\W = non-alphanumeric, _ also counts).
            //.{ 8,} — String must be at least 8 characters long(any character is valid).
            return Regex.IsMatch(password, @"^(?=.*[A-Z])(?=.*[a-z])(?=.*\d)(?=.*[\W_]).{8,}$");
        }
    }
}
