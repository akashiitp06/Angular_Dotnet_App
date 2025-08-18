using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

//this is used to build the model layer, which is used to transfer data between layers
//the table or data we want to expose to the client side
namespace LSC.OnlineCourse.Core.Models
{
    public class CourseCategoryModel
    {
        public int CategoryId { get; set; }
        public string CategoryName { get; set; } = null!;
        public string? Description { get; set; }

    }
}
