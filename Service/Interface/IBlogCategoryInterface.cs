using Models.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Models.Model.BlogCategory;

namespace Service.Interface
{
    public interface IBlogCategoryInterface
    {
        Task<BlogCategoryResponse> ManageBlogCategory(BlogCategory req);
    }
}
