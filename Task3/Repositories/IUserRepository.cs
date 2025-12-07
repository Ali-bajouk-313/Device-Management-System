using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task3.Repositories
{
    public interface IUserRepository
    {
        bool IsValidUser(string username, string hashedPassword);

        void HashAllPlainPasswords();  // <-- add this line
    }

}

