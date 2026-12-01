using Cowain_AutoMotion.UI;
using Cowain_AutoMotion.Machine;
using Cowain_AutoMotion.Mes;
using Cowain_AutoMotion.Infrastructure;
using Cowain_AutoMotion.Shared;
using MySql.Data.MySqlClient;
using SqlSugar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Cowain_AutoMotion.Infrastructure
{
    public class MySqlSQLSugar
    {

        public static SqlSugarScope mDb;

        public static void InitMysql()
        {  //通过这个可以直接连接数据库
            MySqlConnectionStringBuilder builder = new MySqlConnectionStringBuilder();
            //用户名
            builder.UserID = MachineDataDefine.MachineCfgS.MySQLUserID;
            //密码
            builder.Password = MachineDataDefine.MachineCfgS.MySQLPassword;
            //服务器地址
            builder.Server = MachineDataDefine.MachineCfgS.MySQLIP;
            //连接时的数据库
            builder.Database = MachineDataDefine.MachineCfgS.MySQLDatabase;

            builder.AllowPublicKeyRetrieval = true;

            builder.Port = 3306;

            builder.SslMode = MySqlSslMode.Disabled;
            //字符集
            //builder.CharacterSet = "utf8";

            mDb = new SqlSugarScope(new ConnectionConfig()
            {
                ConnectionString = builder.ConnectionString,
                DbType = SqlSugar.DbType.MySql,
                IsAutoCloseConnection = true,//自动关闭连接
                InitKeyType = InitKeyType.Attribute
            });
            //调式代码 用来打印SQL
            mDb.Aop.OnLogExecuting = (sql, pars) =>
            {
                Console.WriteLine(sql + "\r\n" +
                    mDb.Utilities.SerializeObject(pars.ToString()));
                Console.WriteLine();
            };
        }

    }
}
