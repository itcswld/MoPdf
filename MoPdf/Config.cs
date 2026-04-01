using System;
using System.Collections.Generic;
using System.Text;

namespace MoPdf
{
    internal class Config
    {

        public class ConfigRoot
        {
            public List<Connection> ConnectionString { get; set; }
            public List<Query> Queries { get; set; }
        }

        public class Connection
        {
            public string DataSource { get; set; }
            public string Database { get; set; }
            public string UserID { get; set; }
            public string Password { get; set; }
        }

        public class Query
        {
            public string GetFilesCommand { get; set; }
        }
    }
}
