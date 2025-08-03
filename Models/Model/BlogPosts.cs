using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Models.Model
{
    public class BlogPosts
    {
        public int? UserId {  get; set; }
        public int? CategoryId {  get; set; }
        public int? BlogPostId {  get; set; }
        public string? Title {  get; set; }
        public string? Slug {  get; set; }
        public string? Post {  get; set; }
        public string? FeatImg {  get; set; }
        public int? IsVideoFeat {  get; set; }
        public int? IsPublished {  get; set; }
        public int? Status { get; set; }
        public string? Flag {  get; set; }
        public List<Product> Products { get; set; }
        

    }
    public class Product
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; }
       
    }
    public class BlogPostsResponse
    {
        public int StatusCode {  get; set; }
        public string Message {  get; set; }
        public List<dynamic> Blog { get; set; }
    }
}
