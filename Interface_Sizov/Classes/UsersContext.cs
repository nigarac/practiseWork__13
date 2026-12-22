using Interface_Sizov.Interfaces;
using Interface_Sizov.Models;
using System.Collections.Generic;

namespace Interface_Sizov.Classes
{
    public class UsersContext : Users, IUsers
    {
        public List<Users> AllUsers;

        public UsersContext() => All(out AllUsers);

        public void All(out List<Users> Users)
        {
            Users = new List<Users>();
            Users.Add(new Users(1, "Аликина Ольга"));
            Users.Add(new Users(2, "Бояркин Данил"));
            Users.Add(new Users(3, "Бурмантов Владислав"));
            Users.Add(new Users(4, "Дылдин Максим"));
            Users.Add(new Users(5, "Евдокимов Даниил"));
            Users.Add(new Users(6, "Костюнин Никита"));
            Users.Add(new Users(7, "Кучин Данил"));
            Users.Add(new Users(9, "Мотырев Александр"));
            Users.Add(new Users(10, "Мухридинов Далер"));
            Users.Add(new Users(11, "Олейник Владимир"));
            Users.Add(new Users(12, "Саблин Константин"));
            Users.Add(new Users(13, "Субботин Валерий"));
            Users.Add(new Users(14, "Сукрушев Егор"));
            Users.Add(new Users(15, "Торсунов Даниил"));
            Users.Add(new Users(16, "Хабибрахманов Никита"));
            Users.Add(new Users(17, "Хикматулин Григорий"));
            Users.Add(new Users(18, "Черенев Сергей"));
            Users.Add(new Users(19, "Чупин Дмитрий"));
            Users.Add(new Users(20, "Шилов Дмитрий"));
        }
    }
}
