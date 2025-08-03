using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Models.Model
{
    public class BlogTags
    {
        public int? UserId { get; set; }
        public int? Id { get; set; }
        public string? TagsName { get; set; }
        public string? Slug { get; set; }
        public int? IsTrending { get; set; }
        public int? Status { get; set; }
        public string? Flag { get; set; }
    }
    public class BlogTagsResponse
    {
        public int? StatusCode { get; set; }
        public string Message { get; set; }
        public List<dynamic> Blog { get; set; }
    }
}
