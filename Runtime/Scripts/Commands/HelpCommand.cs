using System.Text;
using System.Threading.Tasks;

namespace VoyageForge.Terminal.Commands
{
    /// <summary>内置命令：help（列出所有已注册命令）。</summary>
    [ConsoleCommand("help", "列出所有可用命令")]
    public sealed class HelpCommand
    {
        /// <summary>执行 help：收集所有已生成的命令并按名称列出，供用户发现可用能力。</summary>
        /// <param name="invocation">本次命令调用的上下文与参数。</param>
        /// <returns>始终成功完成的任务。</returns>
        [RootCommand]
        public Task<object> Execute(CommandInvocation invocation)
        {
            // 不依赖父链：直接从聚合器重建根命令列表，测试/宿主都能拿到完整命令集。
            ConsoleCommand root = new ConsoleCommand("console");
            ConsoleCommandCatalogAggregator aggregator = new ConsoleCommandCatalogAggregator();
            foreach (ConsoleCommand command in aggregator.Collect())
            {
                root.Subcommands.Add(command);
            }

            StringBuilder builder = new StringBuilder("[Console] 可用命令：");
            foreach (ConsoleCommand command in root.Subcommands)
            {
                builder.Append('\n').Append("  ").Append(command.Name);
                if (!string.IsNullOrWhiteSpace(command.Description))
                {
                    builder.Append("    ").Append(command.Description);
                }
            }

            invocation.Context.Renderer.WriteLine(builder.ToString());
            return Task.FromResult<object>(null);
        }
    }
}