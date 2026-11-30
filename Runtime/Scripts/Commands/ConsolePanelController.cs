using VoyageForge.Rpc.Executor;

namespace VoyageForge.Terminal.Commands
{
    /// <summary>
    /// 控制台面板的本地 Controller：把“清空日志、隐藏面板”这类 UI 操作收口到一处，
    /// 供命令层（clear 等）通过 <see cref="LocalExecutor"/> 调用。
    /// 每次取得都是新的无状态实例，实际操作转给 <see cref="Console"/> 单例。
    /// </summary>
    internal sealed class ConsolePanelController : ControllerBase
    {
        /// <summary>清空控制台日志缓冲并刷新界面；控制台尚未初始化时静默忽略。</summary>
        public void Clear() => Console.Instance?.Clear();

        /// <summary>隐藏控制台面板；控制台尚未初始化时静默忽略。</summary>
        public void Hide() => Console.Instance?.Hide();

        /// <summary>
        /// 创建只登记本 Controller 的执行器。
        /// 命令层与控制台共享它，确保命令处理器拿到的是同一套 Controller 工厂配置。
        /// </summary>
        internal static LocalExecutor CreateExecutor()
        {
            var executor = new LocalExecutor();
            executor.Register(() => new ConsolePanelController());
            return executor;
        }
    }
}
