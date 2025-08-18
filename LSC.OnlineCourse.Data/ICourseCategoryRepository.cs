using LSC.OnlineCourse.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LSC.OnlineCourse.Data
{
    /*
    public interface ICourseCategoryRepository
    {
        CourseCategory? GetById(int id);
        List<CourseCategory> GetCourseCategories();
    }
    */
    public interface ICourseCategoryRepository
    {
        //asynchronous methods to be used in the repositoryit always returns a Task<T> and its methos named as Asnync at suffix
        Task<CourseCategory?> GetByIdAsync(int id); // Method to get a course category by its ID
        Task<List<CourseCategory>> GetCourseCategoriesAsync(); // Method to get all course categories
    } 
}
