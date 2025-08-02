using SK_TECH.DAL;
using SK_TECH.DomainModels.Entites;
using SK_TECH.Shared_Utilies.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SK_TECH.Shared_Utilies.Implementation
{
    public class CourseRepo : Repo<Course>, ICourseRepo
    {

        private AppDbContext dbContext { get { return _db as AppDbContext; } }
        public CourseRepo(AppDbContext db) : base(db)
        {
        }

        public Course GetCourseUrlByUrl(string url)
        {
            return dbContext.Courses.FirstOrDefault(x => x.Url.Equals(url));
        }
    }
}
