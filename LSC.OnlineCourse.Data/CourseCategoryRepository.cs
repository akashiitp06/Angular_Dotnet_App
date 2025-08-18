using LSC.OnlineCourse.Core.Entities;
using LSC.OnlineCourse.Data.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LSC.OnlineCourse.Data
{
    /*
    //All this are call synchronous methods, we will learn about asynchronous
    //this is primary constructor injection
    public class CourseCategoryRepository(OnlineCourseDbContext dbContext): ICourseCategoryRepository
    {
        private readonly OnlineCourseDbContext dbContext = dbContext;

        //this(?) means if a record not found, it will return null
        public CourseCategory? GetById(int id)
        {
            //find is a synchronous method that retrieves an entity by its primary key
            var data = dbContext.CourseCategories.Find(id); 
            return data;
        }

        public List<CourseCategory> GetCourseCategories()
        {
            var data = dbContext.CourseCategories.ToList();
            return data;
        }
    }
    */

    public class CourseCategoryRepository : ICourseCategoryRepository
    {
        private readonly OnlineCourseDbContext dbContext;
        public CourseCategoryRepository(OnlineCourseDbContext dbContext)
        {
            this.dbContext = dbContext;
        }
        public async Task<CourseCategory?> GetByIdAsync(int id)
        {
            //as long as we not need the data immediately, we can return a Task itself.
            var data = await dbContext.CourseCategories.FindAsync(id).AsTask();
            return data;
        }
        public async Task<List<CourseCategory>> GetCourseCategoriesAsync()
        {
            var data = await dbContext.CourseCategories.ToListAsync();
            return data;
        } 
    }
}
