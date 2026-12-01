namespace Cowain.Framework
{
    /// <summary>
    /// 参数持久化抽象。
    ///
    /// 第一版使用 InMemoryConfigStore 占位；
    /// 后续可替换为 JSON + 开机备份（参考旧项目 JsonHelper）。
    ///
    /// 约定：
    /// - name 是配置逻辑名（通常等于类名）；
    /// - T 必须是可无参构造的引用类型；
    /// - 实现应保证读写线程安全。
    /// </summary>
    public interface IConfigStore
    {
        /// <summary>读取配置；不存在时返回 T 的默认实例。</summary>
        T Load<T>(string name) where T : class, new();

        /// <summary>保存配置，覆盖同名配置。</summary>
        void Save<T>(string name, T value) where T : class;
    }
}
