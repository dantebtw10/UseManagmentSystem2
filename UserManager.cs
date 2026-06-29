using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UseManagmentSystem1
{
    internal class UserManager
    {
    }
}
public class UserManager
{
    private List _users = new List();

    public void AddUser(string username)
    {
        _users.Add(username);
    }
}