using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace VibrantLib
{
    public enum MessageType { Exception, Logical, Warning, None };
    public class DBMessages
    {
        public static MessageType messagetype = MessageType.None;
        public static string message = null;
        public static string fullmessage = null;


        //-------------------------------
    }
}
