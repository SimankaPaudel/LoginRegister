using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Models.Model
{
    public class BlogCategory
    {
        public int? UserId {  get; set; }
        public int? ID { get; set; }
        public string? CategoryName { get; set; }
        public string? slug { get; set; }
        public string? CategoryIcon { get; set; }
        public int? IsPrimary { get; set; }
        public int? Status { get; set; }
        public string Flag { get; set; }        
    }
    public class BlogCategoryResponse
    {
        public int? StatusCode { get; set; }
        public string Message { get; set; }
        public List<dynamic> Blog { get; set; }
    }

}

