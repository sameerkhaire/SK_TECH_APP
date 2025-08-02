using SK_TECH.DomainModels.Entites;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SK_TECH.Shared_Utilies.Interface
{
    public interface ISubscriptionRepo:IRepo<Subscription>
    {
        Subscription GetUserSubscription(int UserId,int CourseId);
        IEnumerable<Course> GetSubscribedCourses(int UserId);
    }
}
