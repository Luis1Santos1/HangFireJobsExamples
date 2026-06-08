using System;
using System.Collections.Generic;
using System.Text;

namespace HangFireJobsExamples.Repositories.Interfaces
{
    public interface IUserRepository
    {
        void UserInsert(string name, string email);
    }
}
