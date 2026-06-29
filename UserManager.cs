using System;
using System.Collections.Generic;

public class UserManager
{
    private List<string> _users = new List<string>();
    private int _count = 0;
    public void AddUser(string username)
    {
        _users.Add(username);
        _count = _users.Count;
    }
}
public bool RemoveUser(string username)
{
    return _users.Remove(username);
}