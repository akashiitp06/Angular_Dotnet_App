using LSC.OnlineCourse.Service;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace LSC.OnlineCourse.API.Controllers
{
    //this means, prefix 'api/CourseCategory'/actionmothod will be used to access this controller
    [Route("api/[controller]")]
    [ApiController]
    public class CourseCategoryController : ControllerBase
    {
        private readonly ICourseCategoryService categoryService;

        public CourseCategoryController(ICourseCategoryService categoryService)
        {
            this.categoryService = categoryService;

        }
        //building end point to get all course categories
        [HttpGet("{id}")]
        public async Task<IActionResult> Get()
        {
            //we need to get the id from the route
            var id = Convert.ToInt32(RouteData.Values["id"]);
            //we need to call the service layer to get the data
            var data = await categoryService.GetByIdAsync(id);
            if (data == null)
            {
                return NotFound(); // not found means 404 status code
            }
            return Ok(data); //ok means 200 status code 
        }
        //building end point to get all course categories
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            //we need to call the service layer to get the data
            var categories = await categoryService.GetCourseCategoriesAsync();
            //always when a list is returned without any specific resource, Not found is not needed
            //That's why we are not checking for null here, if it empty, it will retun empty array
            return Ok(categories); //ok means 200 status code 
        }
    }
} 
