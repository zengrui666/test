using Cowain_AutoMotion.UI;
using Cowain_AutoMotion.Machine;
using Cowain_AutoMotion.Mes;
using Cowain_AutoMotion.Infrastructure;
using Cowain_AutoMotion.Shared;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using Get_SHA1_Help;

namespace Cowain_AutoMotion.Mes
{
    /// <summary>
    /// 提供对哈希键的快速访问和管理。
    /// </summary>
    public class HashKeyQuickAccess
    {
        /// <summary>
        /// 获取静态实例的 <see cref="HashKeyQuickAccess"/>。
        /// </summary>
        public static HashKeyQuickAccess HashKeyInstance { get; } = new HashKeyQuickAccess();
        /// <summary>
        /// 存储哈希键对的并发字典。
        /// </summary>
        private ConcurrentDictionary<string, HashKeyItem> HashKeyPairs = new ConcurrentDictionary<string, HashKeyItem>();

        private static readonly object LockObject = new object();
        /// <summary>
        /// 初始化哈希键对，基于提供的字符串集合。并发执行生成哈希键对的任务。
        /// </summary>
        /// <param name="values">一个字符串集合，用于生成哈希键对。</param>
        /// <remarks>
        /// 该方法首先清空当前的哈希键对，然后为每个文件路径创建一个新的 <see cref="HashKeyItem"/> 实例。
        /// 重新存储到 <see cref="ConcurrentDictionary{TKey, TValue}"/> 。
        /// 使用多线程来提高性能，所有任务将并发执行，并在完成后更新哈希键对。
        /// </remarks>
        public void InitializeHashKeysPro(IEnumerable<string> values)
        {
            HashKeyPairs.Clear();
            Task[] tasks = values.Select(item => Task.Run(() =>
            {
                HashKeyItem hashKeyItem = new HashKeyItem(item);
                HashKeyPairs.TryAdd(item, hashKeyItem);
            })).ToArray();
            Task.WhenAll(tasks).Wait(); // 等待所有任务完成
        }
        /// <summary>
        /// 初始化哈希键对，基于提供的字符串集合。串行执行生成哈希键对的任务。
        /// </summary>
        /// <param name="values">一个字符串集合，用于生成哈希键对。</param>
        /// <remarks>
        /// 该方法首先清空当前的哈希键对，然后为每个文件路径创建一个新的 <see cref="HashKeyItem"/> 实例。
        /// 重新存储到 <see cref="ConcurrentDictionary{TKey, TValue}"/> 。
        /// 所有任务将按顺序执行，适用于较小的数据集或对顺序处理有要求的场景。
        /// </remarks>
        public void InitialHashKeys(IEnumerable<string> values)
        {
            HashKeyPairs.Clear();
            foreach (string item in values)
            {
                HashKeyItem hashKeyItem = new HashKeyItem(item);
                HashKeyPairs.TryAdd(item, hashKeyItem);
            }
        }
        /// <summary>
        /// 异步初始化哈希键对，处理指定的文件路径集合。
        /// </summary>
        /// <param name="values">要初始化的文件路径集合。</param>
        /// <remarks>
        /// 该方法首先清空当前的哈希键对，然后为每个文件路径创建一个新的 <see cref="HashKeyItem"/> 实例。
        /// 重新存储到 <see cref="ConcurrentDictionary{TKey, TValue}"/> 。
        /// 每个文件路径将在独立的任务中处理，以提高效率，并在所有任务完成后更新哈希键对。
        /// </remarks>
        /// <returns>一个代表异步操作的任务。</returns>
        public async Task InitializeHashKeysAsync(IEnumerable<string> values)
        {
            HashKeyPairs.Clear();
            Task[] tasks = values.Select(item => Task.Run(() =>
            {
                if(item!=null)
                {
                    HashKeyItem hashKeyItem = new HashKeyItem(item);
                    HashKeyPairs.TryAdd(item, hashKeyItem);
                }
            })).ToArray();
            await Task.WhenAll(tasks); // 等待所有任务完成
        }
        /// <summary>
        /// 刷新哈希键对，使用并发方式处理指定的文件路径集合。
        /// </summary>
        /// <param name="values">要刷新的文件路径集合。</param>
        /// <remarks>
        /// 该方法将不清空现有的哈希键对 <see cref="ConcurrentDictionary{TKey, TValue}"/> 只对改变的哈希键对刷新。
        /// 使用多线程来提高性能，并在所有任务完成后更新主哈希键对。
        /// </remarks>
        public void RefreshHashKeysPro(IEnumerable<string> values)
        {
            ConcurrentDictionary<string, HashKeyItem> RefreshHashKeyPairs = new ConcurrentDictionary<string, HashKeyItem>();
            Task[] tasks = values.Select(item => Task.Run(() =>
            {
                HashKeyItem hashKeyItem = new HashKeyItem(item, this);
                RefreshHashKeyPairs.TryAdd(item, hashKeyItem);
            })).ToArray();
            Task.WhenAll(tasks).Wait(); // 等待所有任务完成

            lock (LockObject) // 
            {
                HashKeyPairs = RefreshHashKeyPairs;
            }
        }
        /// <summary>
        /// 刷新哈希键对，使用串行方式处理指定的文件路径集合。
        /// </summary>
        /// <param name="values">要刷新的文件路径集合。</param>
        /// <remarks>
        /// 该方法将不清空现有的哈希键对 <see cref="ConcurrentDictionary{TKey, TValue}"/> 只对改变的哈希键对刷新。
        /// 所有文件路径将按顺序处理，适用于较小的数据集或需要顺序处理的场景。
        /// </remarks>
        public void RefreshHashKeys(IEnumerable<string> values)
        {
            ConcurrentDictionary<string, HashKeyItem> RefreshHashKeyPairs = new ConcurrentDictionary<string, HashKeyItem>();

            foreach (var item in values)
            {
                HashKeyItem hashKeyItem = new HashKeyItem(item, this);
                RefreshHashKeyPairs.TryAdd(item, hashKeyItem);
            }
            lock (LockObject) // 
            {
                HashKeyPairs = RefreshHashKeyPairs;
            }
        }
        /// <summary>
        /// 异步刷新哈希键对，处理指定的文件路径集合。
        /// </summary>
        /// <param name="values">要刷新的文件路径集合。</param>
        /// <remarks>
        /// 该方法将不清空现有的哈希键对 <see cref="ConcurrentDictionary{TKey, TValue}"/> 只对改变的哈希键对刷新。
        /// 每个文件路径将在独立的任务中处理，以提高效率，并在所有任务完成后更新主哈希键对。
        /// </remarks>
        /// <returns>一个代表异步操作的任务。</returns>
        public async Task RefreshHashKeysAsync(IEnumerable<string> values)
        {
            ConcurrentDictionary<string, HashKeyItem> RefreshHashKeyPairs = new ConcurrentDictionary<string, HashKeyItem>();
            Task[] tasks = values.Select(item => Task.Run(() =>
            {
                HashKeyItem hashKeyItem = new HashKeyItem(item, this);
                RefreshHashKeyPairs.TryAdd(item, hashKeyItem);
            })).ToArray();
            await Task.WhenAll(tasks); // 等待所有任务完成
            lock (LockObject)
            {
                HashKeyPairs = RefreshHashKeyPairs;
            }
        }
        public async Task RefreshHashKeyAsync(string file)
        {
            await Task.Run(() =>
             {
                 Get_SHA1(file);
             });
        }
        /// <summary>
        /// 获取指定文件的 SHA1 哈希值。
        /// </summary>
        /// <param name="FilePath">文件的完整路径。</param>
        /// <returns>文件的 SHA1 哈希值，如果文件不存在则返回空字符串。</returns>
        public string Get_SHA1(string FilePath)
        {
            if (!File.Exists(FilePath))
            {
                return string.Empty;
            }
            HashKeyItem keyItem;
            if (HashKeyPairs.TryGetValue(FilePath, out keyItem))
            {
                try
                {
                    DateTime dateTime = File.GetLastWriteTime(FilePath);
                    if (keyItem.CreatTime == dateTime)
                    {
                        return keyItem.HashCode;
                    }
                    else
                    {
                        HashKeyItem _;
                        HashKeyPairs.TryRemove(FilePath, out _);
                    }
                }
                catch
                {
                    return GetHash(FilePath);
                }
            }
            HashKeyItem hashKeyItem = new HashKeyItem(FilePath);
            HashKeyPairs.TryAdd(FilePath, hashKeyItem);
            return hashKeyItem.HashCode;
        }
        /// <summary>
        /// 表示哈希键项的类。
        /// </summary>
        public class HashKeyItem
        {
            public DateTime CreatTime { get; } = DateTime.Now;
            public string HashCode { get; } = "";
            /// <summary>
            /// 初始化 <see cref="HashKeyItem"/> 类的新实例。
            /// </summary>
            /// <param name="path">文件路径。</param>
            public HashKeyItem(string path)
            {
                if (File.Exists(path))
                {
                    try
                    {
                        CreatTime = File.GetLastWriteTime(path);
                    }
                    catch
                    {
                        CreatTime = DateTime.Now;
                    }
                    HashCode = GetHashCode(path);
                }
            }
            internal HashKeyItem(string path, HashKeyQuickAccess HashKey)
            {
                if (File.Exists(path))
                {
                    try
                    {
                        CreatTime = File.GetLastWriteTime(path);
                    }
                    catch
                    {
                        CreatTime = DateTime.Now;
                    }
                    HashCode = HashKey.Get_SHA1(path);
                }
            }
            private string GetHashCode(string filepath)
            {
                string StrSHA1_NAME = "";
                if (File.Exists(filepath))
                {
                    try
                    {
                        using (SHA1 sha1 = SHA1.Create())
                        using (FileStream stream = File.OpenRead(filepath))
                        {
                            byte[] hash = sha1.ComputeHash(stream);
                            StrSHA1_NAME = BitConverter.ToString(hash).Replace("-", "").ToLowerInvariant();
                        }
                    }
                    catch
                    {
                        try
                        {
                            string SHA1NAME = Get_SHA1_Help_Class.GetFileSHA1Name("\"" + filepath + "\"");
                            string[] tempsha1name = SHA1NAME.Replace("哈希:", "$").Split('$');
                            string[] tempsha1name002 = tempsha1name[1].Replace("\r\n", "$").Split('$');
                            StrSHA1_NAME = tempsha1name002[1];
                        }
                        catch
                        {
                            StrSHA1_NAME = "";
                        }
                    }
                }
                return StrSHA1_NAME;
            }
        }
        private string GetHash(string filepath)
        {
            string StrSHA1_NAME = "";
            if (File.Exists(filepath))
            {
                try
                {
                    using (SHA1 sha1 = SHA1.Create())
                    using (FileStream stream = File.OpenRead(filepath))
                    {
                        byte[] hash = sha1.ComputeHash(stream);
                        StrSHA1_NAME = BitConverter.ToString(hash).Replace("-", "").ToLowerInvariant();
                    }
                }
                catch
                {
                    try
                    {
                        string SHA1NAME = Get_SHA1_Help_Class.GetFileSHA1Name("\"" + filepath + "\"");
                        string[] tempsha1name = SHA1NAME.Replace("哈希:", "$").Split('$');
                        string[] tempsha1name002 = tempsha1name[1].Replace("\r\n", "$").Split('$');
                        StrSHA1_NAME = tempsha1name002[1];
                    }
                    catch
                    {
                        StrSHA1_NAME = "";
                    }
                }
            }
            return StrSHA1_NAME;
        }
    }
}

