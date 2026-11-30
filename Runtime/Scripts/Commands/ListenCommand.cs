using System.Threading.Tasks;

namespace VoyageForge.Terminal.Commands
{
    /// <summary>内置命令：listen &lt;on/off&gt; 与 listen autostart &lt;on/off&gt;。</summary>
    [ConsoleCommand("listen", "控制日志监听开关与自启动")]
    public sealed class ListenCommand
    {
        /// <summary>参数补全候选：on/off。</summary>
        public System.Collections.Generic.IEnumerable<string> GetModes(CompletionContext context)
        {
            return new[] { "on", "off" };
        }

        /// <summary>执行 listen 或 listen &lt;on/off&gt;：无参数时输出当前状态。</summary>
        /// <param name="mode">on/off；空字符串表示查看状态。</param>
        /// <param name="invocation">本次命令调用的上下文与参数。</param>
        [RootCommand]
        public Task<object> Execute(
            [CompletionSource("GetModes")] string mode, CommandInvocation invocation)
        {
            ListenLogBridge.HandleMode(mode);
            return Task.FromResult<object>(null);
        }

        /// <summary>执行 listen autostart &lt;on/off&gt;：控制下次初始化是否自动开启监听。</summary>
        /// <param name="value">on/off；空字符串表示查看状态。</param>
        /// <param name="invocation">本次命令调用的上下文与参数。</param>
        [ConsoleCommand("autostart", "日志监听自启动")]
        public Task<object> AutoStart(
            [CompletionSource("GetModes")] string value, CommandInvocation invocation)
        {
            ListenLogBridge.HandleAutoStart(value);
            return Task.FromResult<object>(null);
        }
    }
}