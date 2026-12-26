using System;
using System.Collections.Generic;
using System.Text;

namespace LearnApi.Common.Model
{
    public class Course
    {
        public int CourseId { get; set; }
        public string CourseName { get; set; }
        public int Duration { get; set; }
        public decimal Fees { get; set; }
    }
}
