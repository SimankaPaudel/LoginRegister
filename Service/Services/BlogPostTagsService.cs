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
    public class BlogPostTagsService : IBlogPostTagsInterface
    {
        public async Task<BlogPostTagsResponse> ManageBlogPostTags(BlogPostTags req)
        {
            var response = new BlogPostTagsResponse();
            var parameters = new DynamicParameters();

            parameters.Add("@Flag", req.Flag);
            parameters.Add("user_id", req.UserId);
            parameters.Add("post_tags_id", req.BlogPostTagsId);
            parameters.Add("tags_id", req.TagId);
            parameters.Add("post_id",req.PostId);
            parameters.Add("status", req.Status);

            var data = await Dbhelper.RunProc<dynamic>("sp_blog_post_tags", parameters);

            if(data.Any() && data.FirstOrDefault()?.Message == null)
            {
                response.StatusCode = 200;
                response.Message = "Success";
                response.Blog = data.ToList();
            }
            else if(data.Count() == 1 && data.FirstOrDefault()?.Message != null)
            {
                response.StatusCode = data.FirstOrDefault().StatusCode;
                response.Message = data.FirstOrDefault().Message;
                response.Blog = null;
            }
            else
            {
                response.StatusCode = 400;
                response.Message = "No data";
                response.Blog = null;
            }
            return response;
        }
    }
}
