using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace Models.Model
{
    public class PathConstant
    {
        public static string file_loc()
        {
            return "C:\\Images\\Cat";
            //return "E:\\assets\\hamichhimeki\\"; //TEST_URL
            //return "C:\\easysoft\\assets\\hamichhimeki\\"; //Live url
        }
        // Method to get the base URL for Hamichhimeki
        public static string file_Url()
        {
            // Returns the testing base URL for Hamichhimeki
            // return "https://testing.esnep.com/assets/hamichhimeki/"; //test url

            return "C:\\Images\\Cat"; //live url
        }
    }
}
