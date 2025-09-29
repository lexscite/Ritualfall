using System;
using Cysharp.Threading.Tasks;

namespace Ritualfall.Utility
{
public static class DelayedUniTask
{
    public static async UniTask Await(float delay, Func<UniTask> func)
    {
        await UniTask.Delay(TimeSpan.FromSeconds(delay));
        await func.Invoke();
    }
}
}