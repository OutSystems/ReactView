using System.Threading.Tasks;

namespace ReactViewControl {

    public interface IExecutionEngine {
        /// <summary>
        /// Evaluates the method and waits for its result. Returns the default value when the view is disposed.
        /// When called from the UI thread, the application events (input, timers, other commands) are processed while waiting,
        /// so handlers can be re-entered before this call returns. Prefer <see cref="EvaluateMethodAsync{T}"/> when that is not safe.
        /// </summary>
        T EvaluateMethod<T>(IViewModule module, string functionName, params object[] args);
        Task<T> EvaluateMethodAsync<T>(IViewModule module, string functionName, params object[] args);
        void ExecuteMethod(IViewModule module, string functionName, params object[] args);
        void MergeWorkload(IExecutionEngine executionEngine);
    }
}
