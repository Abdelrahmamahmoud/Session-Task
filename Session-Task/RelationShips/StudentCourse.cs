using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Session_Task.RelationShips
{
    internal class StudentCourse
    {
        
        public int StudId { get; set; }
        public int CourseId { get; set; }

        public int Grade { get; set; }


    }
}
