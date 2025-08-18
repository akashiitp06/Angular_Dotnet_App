using LSC.OnlineCourse.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LSC.OnlineCourse.Data;
using Microsoft.EntityFrameworkCore.Metadata.Internal; // Importing the Data layer for repository access


//used to buit business logic and service layer
namespace LSC.OnlineCourse.Service
{
    public interface ICourseCategoryService
    {
        Task<CourseCategoryModel?> GetByIdAsync(int id); // Method to get a course category by its ID
        Task<List<CourseCategoryModel>> GetCourseCategoriesAsync(); // Method to get all course categories

    }
    public class CourseCategoryService : ICourseCategoryService
    {
        private readonly ICourseCategoryRepository categoryRepository;

        public CourseCategoryService(ICourseCategoryRepository categoryRepository)
        {
            this.categoryRepository = categoryRepository;
            // Constructor logic can be added here if needed
        }
        public async Task<CourseCategoryModel?> GetByIdAsync(int id)
        {
            // we can't return the model directly our repository returns the entity model
            // so we need to map the entity model to the model layer
            //we need to use asnc awit to get the data from the repository 
            var data = await categoryRepository.GetByIdAsync(id);
            return data==null? null:  new CourseCategoryModel()
            {
                CategoryId = data.CategoryId,
                CategoryName = data.CategoryName,
                Description = data.Description
            };
        }

        public async Task<List<CourseCategoryModel>> GetCourseCategoriesAsync()
        {
            var data = await categoryRepository.GetCourseCategoriesAsync();

            //we need to map the entity model to the model layer
            //we need to use asnc awit to get the data from the repository 
             var modelData = data.Select(x => new CourseCategoryModel()
            {
                CategoryId = x.CategoryId,
                CategoryName = x.CategoryName,
                Description = x.Description
            }).ToList();
           return modelData;

        }
    }
}
