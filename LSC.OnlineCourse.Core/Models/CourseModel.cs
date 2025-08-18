using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LSC.OnlineCourse.Core.Models
{
    //We need to bulid model for our course related to API's
    //besed on the course category model, we can build the course model

    //now building the course deatils. where i need more imformation specific to the course
    public class CourseDetailModel : CourseModel
    {
        public List<sessionDetailModel> SessionDetails { get; set; } = new List<sessionDetailModel>();
      
    }
    //this bring all the session for a given course

    public  class sessionDetailModel
    {
        public int SessionId { get; set; }
        public int CourseId { get; set; }
        public string? Title { get; set; } = null!;
        public string? Description { get; set; } = null!;
        public string? VideoUrl { get; set; } = null!;
        public int VideoOrder { get; set; }


    }
    public class CourseModel
    {
        public int CourseId { get; set; }
        public string Title { get; set; } = null!;
        public string Description { get; set; } = null!;
        public decimal Price { get; set; }
        public string CourseType { get; set; } = null!;
        public int? SeatsAvailable { get; set; }
        public decimal Duration { get; set; }
        public int CategoryId { get; set; } // Foreign key to CourseCategory
        public int InstructorId { get; set; } // Foreign key to Instructor
        public DateTime? StartDate { get; set; } // Nullable DateTime for start date
        public DateTime? EndDate { get; set; } // Nullable DateTime for end date
        public CourseCategoryModel Category { get; set; } = null!; // Navigation property to CourseCategory
        







    }
}
