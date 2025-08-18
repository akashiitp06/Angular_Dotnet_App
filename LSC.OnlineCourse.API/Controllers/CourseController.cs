using LSC.OnlineCourse.Core.Models;
using LSC.OnlineCourse.Service;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace LSC.OnlineCourse.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CourseController : ControllerBase
    {
        private readonly ICourseService courseService;
        public CourseController(ICourseService courseService)
        {
            this.courseService = courseService;
        }
        //GET api/Course
        [HttpGet]
        public async Task<ActionResult<List<CourseModel>>> GetAllCoursesAsync()
        {
            //we need to call the service layer to get the data
            var courses = await courseService.GetAllCoursesAsync();
            //always when a list is returned without any specific resource, Not found is not needed
            //That's why we are not checking for null here, if it empty, it will retun empty array
            return Ok(courses); //ok means 200 status code
        }
        [HttpGet("Category/{categoryId}")]
        public async Task<ActionResult<List<CourseModel>>> GetAllCoursesByCategoryIdAsync([FromRoute] int categoryId)
        {
            //we need to call the service layer to get the data
            var courses = await courseService.GetAllCoursesAsync(categoryId);
            return Ok(courses);
        }
        [HttpGet("Detail/{courseId}")]
        public async Task<ActionResult<CourseDetailModel>> GetCourseDetailAsync([FromRoute] int courseId)
        {
            //we need to call the service layer to get the data
            var courseDetail = await courseService.GetCourseDetailAsync(courseId);
            if (courseDetail == null)
            {
                return NotFound(); //if no course found, return 404
            } 
            return Ok(courseDetail); //ok means 200 status code
        }

    }
}
