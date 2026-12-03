using System;
using System.IO;

namespace NewProject.Machine
{
    /// <summary>
    /// 新项目的运行时路径解析。
    ///
    /// 真机模式使用 NewProject\Data\Machine.mdb 和 WorkData，
    /// 构建时会复制到程序输出目录的 Data\ 下；
    /// 如果从仓库内运行，也会从 exe 目录向上查找 NewProject\Data。
    /// </summary>
    public sealed class MachinePaths
    {
        /// <summary>仓库根目录（包含 DataBaseData 的目录）。</summary>
        public string RepoRoot { get; private set; }

        /// <summary>Machine.mdb 路径。</summary>
        public string MachineMdb { get; private set; }

        /// <summary>WorkData 目录。</summary>
        public string WorkDataDirectory { get; private set; }

        /// <summary>WorkData\MYTEST.xml 路径。</summary>
        public string WorkDataFile { get; private set; }

        /// <summary>
        /// 从当前 exe 所在目录向上查找 Data\Machine.mdb。
        /// 找不到时抛出 FileNotFoundException，避免运行到一半才发现路径错误。
        /// </summary>
        public static MachinePaths Resolve()
        {
            string directory = AppDomain.CurrentDomain.BaseDirectory;

            for (int i = 0; i < 12; i++)
            {
                string mdb = Path.Combine(directory, "Data", "Machine.mdb");
                if (File.Exists(mdb))
                {
                    string workDirectory = Path.Combine(directory, "Data", "WorkData");
                    return new MachinePaths
                    {
                        RepoRoot = directory,
                        MachineMdb = mdb,
                        WorkDataDirectory = workDirectory,
                        WorkDataFile = Path.Combine(workDirectory, "MYTEST.xml"),
                    };
                }

                DirectoryInfo parent = Directory.GetParent(directory);
                if (parent == null)
                {
                    break;
                }

                directory = parent.FullName;
            }

            throw new FileNotFoundException(
                "未找到 Data\\Machine.mdb。请从仓库目录运行，或把 NewProject\\Data 复制到程序目录。");
        }
    }
}
