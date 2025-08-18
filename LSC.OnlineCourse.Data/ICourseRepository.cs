using LSC.OnlineCourse.Core.Entities;
using LSC.OnlineCourse.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace LSC.OnlineCourse.Data
{
    public interface ICourseRepository
    {
        //This will returns just list of course models, course high level details for us to show for user to select
        //this method is alsoble to filter the course bade on categoryId
        Task<List<CourseModel>> GetAllCoursesAsync(int? categoryId = null);
        Task<CourseDetailModel> GetCourseDetailAsync(int courseId);


    }
}
