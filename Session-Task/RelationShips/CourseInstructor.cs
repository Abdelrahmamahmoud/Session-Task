using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Session_Task.RelationShips
{
    internal class CourseInstructor
    {
        public int CourseId { get; set; }
        public int InsId { get; set; }
        public int Evaluation { get; set; }
        public Instructor Instructor { get; set; }
        public Course? Course { get; set; }

        public ICollection<Instructor> Instructor{ get; set; }
    }
}
