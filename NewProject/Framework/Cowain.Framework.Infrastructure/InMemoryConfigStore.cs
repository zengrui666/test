using System.Collections.Generic;

namespace Cowain.Framework.Infrastructure
{
    /// <summary>
    /// 第一版占位实现。后续替换为 JSON + 开机备份（参考旧项目 JsonHelper）。
    /// </summary>
    public sealed class InMemoryConfigStore : IConfigStore
    {
        private readonly Dictionary<string, object> _values = new Dictionary<string, object>();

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

        public void Save<T>(string name, T value) where T : class
        {
            _values[name] = value;
        }
    }
}
