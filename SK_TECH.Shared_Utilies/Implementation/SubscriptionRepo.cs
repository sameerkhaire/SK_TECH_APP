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
    public class SubscriptionRepo : Repo<Subscription>, ISubscriptionRepo
    {
        private AppDbContext AppDbContext { get { return _db as AppDbContext; } }
        public SubscriptionRepo(AppDbContext db) : base(db)
        {
        }

        public IEnumerable<Course> GetSubscribedCourses(int UserId)
        {
            return (from subs in AppDbContext.Subscriptions
                    join cor in AppDbContext.Courses on subs.CourseId equals cor.Id
                    where subs.UserId == UserId
                    select cor).ToList();
        }

        public Subscription GetUserSubscription(int UserId, int CourseId)
        {
            return AppDbContext.Subscriptions.Where(x=>x.UserId==UserId && x.CourseId==CourseId).FirstOrDefault();
        }
    }
}
