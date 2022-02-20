using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RMSCore5.Helper
{
    public class Global
    {
        private static int _loginUserId = 0;

        public static int LoginUserId
        {
            get { return _loginUserId; }
            set { _loginUserId = value; }
        }

        private static string _userName = "";

        public static string UserName
        {
            get { return _userName; }
            set { _userName = value; }
        }

        private static string _userType = "";

        public static string UserType
        {
            get { return _userType; }
            set { _userType = value; }
        }

        private static string _globalVar = "";

        public static string GlobalVar
        {
            get { return _globalVar; }
            set { _globalVar = value; }
        }

        private static bool _isFestiveMenu = false;

        public static bool IsFestiveMenu
        {
            get { return _isFestiveMenu; }
            set { _isFestiveMenu = value; }
        }
    }
}
