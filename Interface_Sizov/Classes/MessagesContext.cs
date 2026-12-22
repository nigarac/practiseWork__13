using Interface_Sizov.Interfaces;
using Interface_Sizov.Models;
using System.Collections.Generic;
using System;

namespace Interface_Sizov.Classes
{
    public class MessagesContext : Messages, IMessages
    {
        public static List<Messages> AllMessages;

        public MessagesContext() => All(out AllMessages);

        public MessagesContext(string Message, DateTime Create, int IdUser)
            : base(Message, Create, IdUser) { }

        public void All(out List<Messages> Messages) =>
            Messages = new List<Messages>();

        public void Delete() => AllMessages.Remove(this);

        public void Save(bool Update = false)
        {
            if (Update == false)
                AllMessages.Add(this);
        }
    }
}
