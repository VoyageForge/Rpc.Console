using System.Threading.Tasks;

namespace VoyageForge.Terminal.Commands
{
    /// <summary>内置命令：clear。</summary>
    [ConsoleCommand("clear", "清空控制台日志")]
    public sealed class ClearCommand
    {
        /// <summary>执行 clear：通过本地执行器取得面板控制器并清空日志。</summary>
        /// <param name="invocation">本次命令调用的上下文与参数。</param>
        /// <returns>始终成功完成的任务。</returns>
        [RootCommand]
        public Task<object> Execute(CommandInvocation invocation)
        {
            invocation.Context.Executor.Local<ConsolePanelController>().Clear();
            return Task.FromResult<object>(null);
        }
    }
}