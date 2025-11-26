using Manufacture_DE.Model;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;

namespace Manufacture_DE
{
    /// <summary>
    /// Логика взаимодействия для App.xaml
    /// </summary>
    public partial class App : Application
    {
        public static popitka2Entities context = new popitka2Entities();
        public static User CurrentUser { get; set; }
    }
}
