using System.Collections.Generic;

namespace Cowain.Framework.Infrastructure
{
    /// <summary>
    /// 内存配置存储（占位实现）。
    ///
    /// 当前只用于骨架联调：程序退出后配置丢失。
    /// 后续应替换为 JSON 文件 + 开机备份的实现。
    /// </summary>
    public sealed class InMemoryConfigStore : IConfigStore
    {
        /// <summary>按逻辑名保存的配置对象。</summary>
        private readonly Dictionary<string, object> _values = new Dictionary<string, object>();

        /// <summary>
        /// 读取配置。
        /// 如果名称不存在或类型不匹配，返回 T 的新实例，避免调用方拿到 null。
        /// </summary>
        public T Load<T>(string name) where T : class, new()
        {
            object value;
            if (_values.TryGetValue(name, out value))
            {
                T typed = value as T;
                if (typed != null)
                {
                    return typed;
                }
            }

            return new T();
        }

        /// <summary>保存配置，同名覆盖。</summary>
        public void Save<T>(string name, T value) where T : class
        {
            _values[name] = value;
        }
    }
}
