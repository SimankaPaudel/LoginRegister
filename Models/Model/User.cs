using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Models.Model
{
    public class User
    {
        public int? ID { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? UserName {  get; set; }
        public  string? Password { get; set; }
        public string? Email { get; set; }
        public string? Contact { get; set; }
        public string? Address {  get; set; }
        public string? Flag { get; set; }


    }

    public class UserResponse
    {
        public int StatusCode {  get; set; }
        public string Message {  get; set; }
        public List<dynamic> Users {  get; set; }
    }
}
