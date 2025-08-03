using Dapper;
using Helper.Dapper;
using Models.Model;
using Service.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service.Services
{
    public class LoginService : ILoginInterface
    {
        public async Task<UserResponse> LoginUser(User req)
        {
            var response = new UserResponse();
            var parameters = new DynamicParameters();

            parameters.Add("@user_name", req.UserName);
            parameters.Add("@password", req.Password);
            parameters.Add("@flag", req.Flag);

            var data = await Dbhelper.RunProc<dynamic>("sp_login", parameters);

            if (data.Any() && data.FirstOrDefault()?.Message == null)
            {
                response.StatusCode = 200;
                response.Message = "Successful";
                response.Users = data.ToList();
            }
            else if (data.Count() == 1 && data.FirstOrDefault()?.Message != null)
            {
                response.StatusCode = data.FirstOrDefault().StatusCode;
                response.Message = data.FirstOrDefault().Message;
                response.Users = null;
            }
            else
            {
                response.StatusCode = 400;
                response.Message = "Empty validation";
                response.Users = null;
            }
            return response;


        }

        
    }
}
