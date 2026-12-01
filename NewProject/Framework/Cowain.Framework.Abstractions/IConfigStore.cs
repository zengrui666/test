namespace Cowain.Framework
{
    /// <summary>
    /// 参数持久化抽象。第一版为内存实现，后续替换为 JSON + 开机备份。
    /// </summary>
    public interface IConfigStore
    {
        T Load<T>(string name) where T : class, new();
        void Save<T>(string name, T value) where T : class;
    }
}
