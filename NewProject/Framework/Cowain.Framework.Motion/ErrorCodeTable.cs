using System;
using System.Collections.Generic;

namespace Common.Excel
{
    /// <summary>
    /// ERROR.xls 缓存。
    ///
    /// DrvMotor / DrvValve 在初始化时都需要读取同一份 ERROR.xls。
    /// 原实现每个电机/阀都会重新读一次 Excel，启动很慢；
    /// 这里按文件路径缓存一次解析结果，所有驱动共享。
    /// </summary>
    public static class ErrorCodeTable
    {
        private static readonly object Gate = new object();
        private static string _path;
        private static List<string[]> _rows;

        /// <summary>
        /// 读取 ERROR 工作表；同一路径只解析一次。
        /// </summary>
        public static List<string[]> Read(string path)
        {
            lock (Gate)
            {
                if (_rows != null && string.Equals(_path, path, StringComparison.OrdinalIgnoreCase))
                {
                    return _rows;
                }

                _rows = ExcelHelper_.ReadFromExcel(path, "ERROR");
                _path = path;
                return _rows;
            }
        }

        /// <summary>清空缓存（例如切换配方或重新加载硬件时）。</summary>
        public static void Clear()
        {
            lock (Gate)
            {
                _rows = null;
                _path = null;
            }
        }
    }
}
