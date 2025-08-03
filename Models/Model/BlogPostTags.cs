using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Models.Model
{
    public class BlogPostTags
    {
        public int? UserId { get; set; }
        public int? BlogPostTagsId { get; set; }
        public int? PostId {  get; set; }
        public int? TagId {  get; set; }
        public int? Status {  get; set; }
        public string? Flag {  get; set; }
        
    }
    public class BlogPostTagsResponse
    {
        public int StatusCode {  get; set; }
        public string Message { get; set;}
        public List<dynamic> Blog {  get; set; }
    }
}
