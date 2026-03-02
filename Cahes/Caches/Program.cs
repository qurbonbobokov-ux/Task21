using System;
using Caches;




User user1 = new User { Id = 1, Name = "Ali" };

Cache<User>.Add(user1);

var user = Cache<User>.Get(1);

if (user != null)
{
    user.ShowInfo();
}

Cache<User>.Remove(1);
