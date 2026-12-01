using Cowain_AutoMotion.UI;
using Cowain_AutoMotion.Machine;
using Cowain_AutoMotion.Mes;
using Cowain_AutoMotion.Infrastructure;
using Cowain_AutoMotion.Shared;
using ICSharpCode.SharpZipLib.Zip;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Cowain_AutoMotion.Mes
{
    public static class myZIPHelper
    {
        /// <summary>
        /// 复制文件夹
        /// </summary>
        /// <param name="filepath1">源文件</param>
        /// <param name="filepath2">目标文件</param>
        public static void CopyDir(string filepath1, string filepath2)
        {
            try
            {
                Directory.CreateDirectory(filepath2);//船舰目标文件夹
                foreach (string file in Directory.GetFiles(filepath1))//复制文件夹
                {
                    string desfile = Path.Combine(filepath2, Path.GetFileName(file));
                    File.Copy(file, desfile, true);
                }
                foreach (string file in Directory.GetDirectories(filepath1))//复制文件
                {
                    string desfile = Path.Combine(filepath2, Path.GetFileName(file));
                    File.Copy(file, desfile, true);
                }
            }
            catch
            {
                MessageBox.Show("文件夹复制错误");
            }
        }

        public static bool ZIP(string photoPath, string ZIPFileFullPath,ref string errorMSG)
        {
            try
            {
                string[] paths = null;
                paths = Directory.GetFiles(photoPath);
                string currentTime = DateTime.Now.ToString("yyyyMMddHHmmss");
                int index = ZIPFileFullPath.LastIndexOf('\\');
                string dirPath = ZIPFileFullPath.Substring(0, index);
                if (!Directory.Exists(dirPath))
                {
                    Directory.CreateDirectory(dirPath);
                }

                if (MachineDataDefine.settingData.Site == "GTK")
                {
                    CopyDir(photoPath, ZIPFileFullPath.Replace(".zip", ""));
                }

                ZipFiles(paths, ZIPFileFullPath, 1, "", currentTime);
                //DirectoryInfo subdir = new DirectoryInfo(photoPath);
                //subdir.Delete(true);
            }
            catch(Exception e)
            {
                errorMSG=e.Message;
                return false;
            }
            return true;
        }
        /// <summary>
        /// 制作压缩包（多个文件压缩到一个压缩包，支持加密、注释）
        /// </summary>
        /// <param name="fileNames">要压缩的文件</param>
        /// <param name="topDirectoryName">压缩文件目录</param>
        /// <param name="zipedFileName">压缩包文件名</param>
        /// <param name="compresssionLevel">压缩级别 1-9</param>
        /// <param name="password">密码</param>
        /// <param name="comment">注释</param>
        private static void ZipFiles(string[] fileNames, string zipedFileName, int? compresssionLevel, string password = "", string comment = "")
        {
            using (ZipOutputStream zos = new ZipOutputStream(File.Open(zipedFileName, FileMode.OpenOrCreate)))
            {
                if (compresssionLevel.HasValue)
                {
                    zos.SetLevel(compresssionLevel.Value);//设置压缩级别
                }

                if (!string.IsNullOrEmpty(password))
                {
                    zos.Password = password;//设置zip包加密密码
                }

                if (!string.IsNullOrEmpty(comment))
                {
                    zos.SetComment(comment);//设置zip包的注释
                }

                foreach (string file in fileNames)
                {
                    // string fileName = string.Format("{0}/{1}", topDirectoryName, file);
                    if (File.Exists(file))
                    {
                        FileInfo item = new FileInfo(file);
                        FileStream fs = File.OpenRead(item.FullName);
                        byte[] buffer = new byte[fs.Length];
                        fs.Read(buffer, 0, buffer.Length);
                        fs.Close();
                        fs.Dispose();
                        ZipEntry entry = new ZipEntry(item.Name);
                        zos.PutNextEntry(entry);
                        zos.Write(buffer, 0, buffer.Length);
                    }
                }
            }
        }
    }
}
