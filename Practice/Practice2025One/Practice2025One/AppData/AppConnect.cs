using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Practice2025One.AppData
{
    internal class AppConnect
    {
        public static VideoRentalSystemEntities Model1;
        
        static AppConnect()
        {
            Model1 = new VideoRentalSystemEntities();
        }
    }
}
