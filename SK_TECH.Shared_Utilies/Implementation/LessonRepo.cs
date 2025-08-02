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
    public class LessonRepo : Repo<CourseLesson>, ILessonRepo
    {
        private AppDbContext dbContext { get { return _db as AppDbContext; } }
        public LessonRepo(AppDbContext db) : base(db)
        {
        }

        public IEnumerable<CourseLesson> GetLessonByTopic(int id)
        {
            var lessons =(from topics in dbContext.CourseTopics
                          join lesson in dbContext.CourseLessons
                          on topics.Id equals lesson.CourseTopicId
                          where lesson.Id==id select lesson).ToList();
            return lessons;
        }
    }
}
