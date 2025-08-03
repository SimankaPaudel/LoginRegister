using Models.Model;
using Service.Interface;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Models.Model.BlogCategory;
using Dapper;
using Helper.Dapper;


namespace Service.Services
{
    public class BlogCategoryService: IBlogCategoryInterface
    {
      

        public async Task<BlogCategoryResponse> ManageBlogCategory(BlogCategory req)
        {
            var response = new BlogCategoryResponse();

            var sql = "sp_BlogCategory";
            var parameters = new DynamicParameters();

            parameters.Add("@Flag", req.Flag);
            parameters.Add("@ID", req.ID);
            parameters.Add("@user_id", req.UserId);
            parameters.Add("@category_name", req.CategoryName);
            parameters.Add("@slug", req.slug);
            parameters.Add("@category_icon", req.CategoryIcon);
            parameters.Add("@is_primary", req.IsPrimary);
            parameters.Add("@status", req.Status);

            var data = await Dbhelper.RunProc<dynamic>(sql, parameters);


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
                response.Message = "No Data";
                response.Blog = null;
            }

            return response;
        }
    }

}
