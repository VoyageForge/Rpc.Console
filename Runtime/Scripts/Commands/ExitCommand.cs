using System.Threading.Tasks;

namespace VoyageForge.Terminal.Commands
{
    /// <summary>内置命令：exit。</summary>
    [ConsoleCommand("exit", "退出（隐藏）控制台")]
    public sealed class ExitCommand
    {
        /// <summary>执行 exit：隐藏控制台面板（不退出应用）。</summary>
        /// <param name="invocation">本次命令调用的上下文与参数。</param>
        /// <returns>始终成功完成的任务。</returns>
        [RootCommand]
        public Task<object> Execute(CommandInvocation invocation)
        {
            invocation.Context.Executor.Local<ConsolePanelController>().Hide();
            return Task.FromResult<object>(null);
        }
    }
}