using Cowain_AutoMotion.UI;
using Cowain_AutoMotion.Machine;
using Cowain_AutoMotion.Mes;
using Cowain_AutoMotion.Infrastructure;
using Cowain_AutoMotion.Shared;
using SqlSugar.Access;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using SqlSugar;
using Newtonsoft.Json;
using System.Windows.Forms;

namespace Cowain_AutoMotion.Infrastructure
{
    public class SQLSugarHelper
    {
        public class DBContext<T> where T : class, new()
        {
            public SqlSugarClient Db;
            private static DBContext<T> mSingle = null;
            private static DBContext<T> m_Source = null;
            public static DBContext<T> GetInstance(string path)
            {
                if (m_Source == null)
                    m_Source = new DBContext<T>(path);
                return m_Source;
            }
            public static DBContext<T> GetInstance()
            {
                string path = Application.StartupPath.Replace(@"Cowain_AutoMotion\bin\x64\Debug", @"DataBaseData\Machine.mdb");         // @"D:\Cowain_AutoMotion\DataBaseData\Machine.mdb";
                if (mSingle == null)
                    mSingle = new DBContext<T>(path);
                return mSingle;
            }
            protected DBContext(string path)
            {  //通过这个可以直接连接数据库
                Db = new SqlSugarClient(new ConnectionConfig()
                {
                    // ConnectionString = "provider=Microsoft.Jet.OLEDB.12.0;" + @"Data Source=D:\Cowain_AutoMotion\DataBaseData\Machine.mdb",
                    //ConnectionString = "Provider = Microsoft.ACE.OLEDB.12.0;" + @"Data Source=D:\Cowain_AutoMotion\DataBaseData\Machine.mdb",
                    ConnectionString = "Provider = Microsoft.ACE.OLEDB.12.0;" + @"Data Source="+ path,

                    DbType = SqlSugar.DbType.Access,
                    IsAutoCloseConnection = true,//自动关闭连接
                    InitKeyType = InitKeyType.Attribute
                });
                //调式代码 用来打印SQL
                //Db.Aop.OnLogExecuting = (Access, pars) =>
                //{
                //    Console.WriteLine(Access + "\r\n" +
                //        Db.Utilities.SerializeObject(pars.ToDictionary(it => it.ParameterName, it => it.Value)));
                //    Console.WriteLine();
                //};
            }

            public void Dispose()
            {
                if (Db != null)
                {
                    Db.Dispose();
                }

              
            }
            
            public SimpleClient<T> CurrentDb { get { return new SimpleClient<T>(Db); } }

            /// <summary>
            /// 获取所有
            /// </summary>
            /// <returns></returns>
            public virtual List<T> GetList()
            {
                return CurrentDb.GetList();
            }

            /// <summary>
            /// 根据表达式查询
            /// </summary>
            /// <returns></returns>
            public virtual List<T> GetList(Expression<Func<T, bool>> whereExpression)
            {
                return CurrentDb.GetList(whereExpression);
            }


            /// <summary>
            /// 根据表达式查询分页
            /// </summary>
            /// <returns></returns>
            public virtual List<T> GetPageList(Expression<Func<T, bool>> whereExpression, PageModel pageModel)
            {
                return CurrentDb.GetPageList(whereExpression, pageModel);
            }

            /// <summary>
            /// 根据表达式查询分页并排序
            /// </summary>
            /// <param name="whereExpression">it</param>
            /// <param name="pageModel"></param>
            /// <param name="orderByExpression">it=>it.id或者it=>new{it.id,it.name}</param>
            /// <param name="orderByType">OrderByType.Desc</param>
            /// <returns></returns>
            public virtual List<T> GetPageList(Expression<Func<T, bool>> whereExpression, PageModel pageModel, Expression<Func<T, object>> orderByExpression = null, OrderByType orderByType = OrderByType.Asc)
            {
                return CurrentDb.GetPageList(whereExpression, pageModel, orderByExpression, orderByType);
            }


            /// <summary>
            /// 根据主键删除
            /// </summary>
            /// <param name="id"></param>
            /// <returns></returns>
            public virtual bool Delete(dynamic id)
            {
                if (string.IsNullOrEmpty(id.ObjToString))
                {
                    Console.WriteLine(string.Format("要删除的主键id不能为空值！"));
                }
                return CurrentDb.Delete(id);
            }


            /// <summary>
            /// 根据实体删除
            /// </summary>
            /// <param name="id"></param>
            /// <returns></returns>
            public virtual bool Delete(T data)
            {
                if (data == null)
                {
                    Console.WriteLine(string.Format("要删除的实体对象不能为空值！"));
                }
               bool b= CurrentDb.Delete(data);
                return b;//CurrentDb.Delete(data);
            }

            /// <summary>
            /// 根据主键删除
            /// </summary>
            /// <param name="id"></param>
            /// <returns></returns>
            public virtual bool Delete(dynamic[] ids)
            {
                if (ids.Count() <= 0)
                {
                    Console.WriteLine(string.Format("要删除的主键ids不能为空值！"));
                }
                return CurrentDb.AsDeleteable().In(ids).ExecuteCommand() > 0;
            }

            /// <summary>
            /// 根据表达式删除
            /// </summary>
            /// <param name="id"></param>
            /// <returns></returns>
            public virtual bool Delete(Expression<Func<T, bool>> whereExpression)
            {
                return CurrentDb.Delete(whereExpression);
            }


            /// <summary>
            /// 根据实体更新，实体需要有主键
            /// </summary>
            /// <param name="id"></param>
            /// <returns></returns>
            public virtual bool Update(T obj)
            {
                if (obj == null)
                {
                    Console.WriteLine(string.Format("要更新的实体不能为空，必须带上主键！"));
                }
                return CurrentDb.Update(obj);
            }
            public virtual T GetID(T id)
            {
                if (id == null)
                {
                    Console.WriteLine(string.Format("要删除的实体对象不能为空值！"));
                }
                T b = CurrentDb.GetById(id);
                return b;//CurrentDb.Delete(data);
            }
            /// <summary>
            ///批量更新
            /// </summary>
            /// <param name="id"></param>
            /// <returns></returns>
            public virtual bool Update(List<T> objs)
            {
                if (objs.Count <= 0)
                {
                    Console.WriteLine(string.Format("要批量更新的实体不能为空，必须带上主键！"));
                }
                return CurrentDb.UpdateRange(objs);
            }


            // 更新操作的代码
            //public void UpdateSampleData(SqlSugarClient db, string newSn, DateTime newdatetime, int newID, string oldSn)
            //{
            //    var updateObj = new NoEnterHolderCaChe { UCID = newSn ,datetime= newdatetime, ID= newID }; // 新的数据
            //    var updateCount = db.Updateable(updateObj)
            //                         .Where(it => it.UCID == oldSn) // 更新条件
            //                         .ExecuteCommand(); // 执行更新

            //    Console.WriteLine($"更新了 {updateCount} 行数据。");
            //}
            /// <summary>
            /// 插入
            /// </summary>
            /// <param name="id"></param>
            /// <returns></returns>
            public virtual bool Insert(T obj)
            {
                return CurrentDb.Insert(obj);
            }


            /// <summary>
            /// 批量
            /// </summary>
            /// <param name="id"></param>
            /// <returns></returns>
            public virtual bool Insert(List<T> objs)
            {
              bool b=  CurrentDb.InsertRange(objs);
                return b;
                    
            }

           
            //可以扩展更多方法 
        }


        [SugarTable("PWD")]//指定数据库中的表名，要对应数据库的表名，否则会出错
        public class PWD
        {
            [SugarColumn(IsPrimaryKey = true, IsIdentity = false)]//指定主键和自动增长
            public int ID { get; set; }
            public string CName { get; set; }
            public string EName { get; set; }
            public string  UserName { get; set; }
            public string thePassWord { get; set; }
            public string UserID { get; set; }
            public string CardID { get; set; }
        }
        [SugarTable("MachineData")]//指定数据库中的表名，要对应数据库的表名，否则会出错
        public class MachineData
        {
            [SugarColumn(IsPrimaryKey = true, IsIdentity = false)]//指定主键和自动增长
            public int ID { get; set; }
            public string CName { get; set; } = "未命名";
            public double Enable { get; set; } = 1;
            public double Data1 { get; set; } = 0;
            public double Data2 { get; set; } = 0;
            public double Data3 { get; set; } = 0;
            public double Data4 { get; set; } = 0;
            public double Data5 { get; set; } = 0;
            public double Data1Speed { get; set; } = 100;
            public double Data2Speed { get; set; } = 100;
            public double Data3Speed { get; set; } = 100;
            public double Data4Speed { get; set; } = 100;
            public double Data5Speed { get; set; } = 100;
            public double Data1NoUse { get; set; } = 0;
            public double Data2NoUse { get; set; } = 0;
            public double Data3NoUse { get; set; } = 0;
            public double Data4NoUse { get; set; } = 0;
            public double Data5NoUse { get; set; } = 0;
            public string EName { get; set; } = "";
            public string StationName { get; set; } = "";
            public double PriorityData1 { get; set; } = 1;
            public double PriorityData2 { get; set; } = 1;
            public double PriorityData3 { get; set; } = 1;
            public double PriorityData4 { get; set; } = 1;
            public double PriorityData5 { get; set; } = 1;
            public double ZToSafe { get; set; } = 0;
            public double ZSafePosion { get; set; } = 0;
        }
        [SugarTable("StationParam")]//指定数据库中的表名，要对应数据库的表名，否则会出错
        public class StationParam
        {
            [SugarColumn(IsPrimaryKey = true, IsIdentity = false)]//指定主键和自动增长
            public int ID { get; set; }
            public string CName { get; set; } = "";
            public string EName { get; set; } = "";
            public string XData1 { get; set; } = "null";
            public string YData2 { get; set; } = "null";
            public string ZData3 { get; set; } = "null";
            public string RData4 { get; set; } = "null";
            public string AData5 { get; set; } = "null";
        }

    }
}
