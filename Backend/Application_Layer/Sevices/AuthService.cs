using Application_Layer.DTOs;
using Application_Layer.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application_Layer.Sevices
{
    public class AuthService:IAuthService
    {
        private readonly IAuthRepository _repo;

        public AuthService(IAuthRepository repo)
        {
            _repo = repo;
        }

        public LoginResultDTO Login(LoginDTO login)
        {
            return _repo.Login(login);
        }
    }
}
