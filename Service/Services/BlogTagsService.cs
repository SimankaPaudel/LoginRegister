using Dapper;
using Helper.Dapper;
using Models.Model;
using Service.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Threading.Tasks;

namespace Service.Services
{
    public class BlogTagsService : IBlogTagsInterface
    {
        public async Task<BlogTagsResponse> ManageBlogTags(BlogTags req)
        {
            var response = new BlogTagsResponse();
            var parameters = new DynamicParameters();

            parameters.Add("@tags_id", req.Id);
            parameters.Add("@Flag", req.Flag);
            parameters.Add("@user_id", req.UserId);
            parameters.Add("tag_name", req.TagsName);
            parameters.Add("slug",req.Slug);
            parameters.Add("@is_trending", req.IsTrending);
            parameters.Add("@status", req.Status);

            var data = await Dbhelper.RunProc<dynamic>("sp_BlogTags", parameters);

            if (data.Any() && data.FirstOrDefault()?.Message == null)
            {
                response.StatusCode = 200;
                response.Message = "Success";
                response.Blog = data.ToList();
            }
            else if (data.Count() == 1 && data.FirstOrDefault()?.Message != null)
            {
                response.StatusCode = data.FirstOrDefault().StatusCode;
                response.Message = data.FirstOrDefault().Message;
                response.Blog = null;
            }
            else
            {
                response.StatusCode = 400;
                response.Message = "no data";
                response.Blog = null;
            }
            return response;
        }

        
    }
}
