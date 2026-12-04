using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using NUnit.Framework;
using VoyageForge.Terminal.Generated;

namespace VoyageForge.Terminal.Tests
{
    /// <summary>通过生成的根命令与子命令处理器验证非泛型 Task 的完成语义。</summary>
    public sealed class GeneratedTaskCommandTests
    {
        [ConsoleCommand("task-handler-test")]
        public sealed class TaskCommand
        {
            [RootCommand]
            public Task Execute(CommandInvocation invocation) => (Task)invocation.Arguments[0];

            [ConsoleCommand("child")]
            public Task Child(CommandInvocation invocation) => Execute(invocation);
        }

        [TestCase(false)]
        [TestCase(true)]
        public void 非泛型任务完成后返回空并传递异常和取消(bool child)
        {
            var catalog = new VoyageForge_Terminal_Tests_EditModeCommandCatalog();
            var root = catalog.GetCommands().Single(command => command.Name == "task-handler-test");
            var handler = (child ? root.Subcommands.Single() : root).Handler;
            Task<object> Invoke(Task task) => handler(new CommandInvocation { Arguments = new object[] { task } });

            var pending = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
            var result = Invoke(pending.Task);
            Assert.IsFalse(result.IsCompleted);
            pending.SetResult(true);
            Assert.IsNull(result.GetAwaiter().GetResult());

            var error = new InvalidOperationException();
            var failed = Invoke(Task.FromException(error));
            Assert.AreSame(error, Assert.Throws<InvalidOperationException>(() => failed.GetAwaiter().GetResult()));

            var cancelled = Invoke(Task.FromCanceled(new CancellationToken(true)));
            Assert.Catch<OperationCanceledException>(() => cancelled.GetAwaiter().GetResult());
            Assert.IsTrue(cancelled.IsCanceled);
        }
    }
}
