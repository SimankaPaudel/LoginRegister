using Dapper;
using Helper;
using Helper.Dapper;
using Models.Model;
using Service.Interface;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;

namespace Service.Services
{
    public class BlogPostsService : IBlogPostsInterface
    {
        

        public async Task<BlogPostsResponse> ManageBlogPosts(BlogPosts req)
        {
            var response = new BlogPostsResponse();
            var parameters = new DynamicParameters();

            parameters.Add("@flag", req.Flag);
            parameters.Add("@user_id", req.UserId);
            parameters.Add("@category_id", req.CategoryId);
            parameters.Add("@blog_id", req.BlogPostId);
            parameters.Add("@title", req.Title);
            parameters.Add("@slug", req.Slug);
            parameters.Add("@post", req.Post);
            parameters.Add("@is_video_feat", req.IsVideoFeat);
            parameters.Add("@is_published", req.IsPublished);
            parameters.Add("@status", req.Status);
            parameters.Add("@image", PathConstant.file_Url());
            parameters.Add("@ProductData", XmlConverter.GetXMLFromObject(req.Products));



            if (!string.IsNullOrEmpty(req.FeatImg))
            {
                var img = Convert.FromBase64String(req.FeatImg);
                var imagename = DateTime.Now.Ticks + ".jpg";
                var image = Image.FromStream(new MemoryStream(img));
                if (!Directory.Exists(PathConstant.file_loc() + "photo\\slider"))
                {
                    Directory.CreateDirectory(PathConstant.file_loc() + "photo\\slider");
                }
                image.Save(PathConstant.file_loc() + "photo\\slider\\" + imagename, ImageFormat.Jpeg);
                parameters.Add("@feat_img", imagename);
            }


            var data = await Dbhelper.RunProc<dynamic>("sp_blog_post",parameters);


            if (data.Any() && data.FirstOrDefault()?.Message == null)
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
                response.Message = "NO data";
                response.Blog = null;
            }
            return response;
        }
         
    }
}
