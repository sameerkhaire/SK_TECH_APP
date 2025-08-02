using Microsoft.EntityFrameworkCore;
using SK_TECH.DAL;
using SK_TECH.DomainModels.Entites;
using SK_TECH.Shared_Utilies.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Threading.Tasks;

namespace SK_TECH.Shared_Utilies.Implementation
{
    public class TopicRepo : Repo<CourseTopic>, ITopicRepo
    {
        private AppDbContext dbContext { get { return _db as AppDbContext; } }
        public TopicRepo(AppDbContext db) : base(db)
        {
        }

        public IEnumerable<CourseTopic> GetAllTopics()
        {
            var topics = (from topic in dbContext.CourseTopics
                          join course in dbContext.Courses
                          on topic.CourseId equals course.Id
                          select new CourseTopic
                          {
                              Id = topic.Id,
                              TopicName = topic.TopicName,
                              CourseName = course.Name,
                              IsActive = topic.IsActive

                          }).ToList();
            return topics;
        }

        public IEnumerable<CourseTopic> GetTopicByCourse(int id)
        {
            return dbContext.CourseTopics.Where(x=>x.CourseId == id).Include("Lessons").ToList();
        }

        public IEnumerable<CourseTopic> GetTopicWithLesson(int id)
        {
            return (from topics in dbContext.CourseTopics where topics.CourseId==id select topics).ToList();
        }
    }
}
