using Dapper;
using Helper.Dapper;
using Microsoft.EntityFrameworkCore.Query;
using Models.Model;
using Service.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service.Services
{
    public class RegistrationService : IUserInterface
    {
        public async Task<UserResponse> ManageUser(User req)
        {
            var response = new UserResponse();
            var parameters = new DynamicParameters();

            parameters.Add("@flag", req.Flag);
            parameters.Add("@first_name", req.FirstName);
            parameters.Add("@last_name", req.LastName);
            parameters.Add("@user_name", req.UserName);
            parameters.Add("@email", req.Email);
            parameters.Add("@address", req.Address);
            parameters.Add("@contact", req.Contact);
            parameters.Add("@password", req.Password);

            var data = await Dbhelper.RunProc<dynamic>("sp_register", parameters);

            if(data.Any() && data.FirstOrDefault()?.Message == null)
            {
                response.StatusCode = 200;
                response.Message = "Success";
                response.Users = data.ToList();
            }
            else if(data.Count() == 1 && data.FirstOrDefault()?.Message != null)
            {
                response.StatusCode = data.FirstOrDefault().StatusCode;
                response.Message = data.FirstOrDefault().Message;
                response.Users = null;
            }
            else
            {
                response.StatusCode = 400;
                response.Message = "Invalid";
                response.Users = null;
            }
            return response;

        }

        
    }
}
