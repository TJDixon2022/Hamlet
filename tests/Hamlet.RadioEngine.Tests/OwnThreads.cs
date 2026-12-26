using System.Collections.Concurrent;

namespace Hamlet.RadioEngine.Tests;

/// <summary>
/// **LONG WORK ON THREADS OF ITS OWN** (work instruction 610, HM-OPEN-099). The scoreboards read minutes of sound, and on the shared pool they held every worker
/// thread, so that a test beside them waited up to a minute for one. What runs here takes none of them, and gives way to whatever else wants a processor.
/// </summary>
internal static class OwnThreads
{
    /// <summary>Does something for each of many, several at a time, and waits for all of them.</summary>
    /// <typeparam name="T">What they are.</typeparam>
    /// <param name="items">They.</param>
    /// <param name="body">What is done for each.</param>
    /// <param name="workers">How many at a time.</param>
    /// <exception cref="AggregateException">What went wrong, once every worker has stopped.</exception>
    public static void ForEach<T>(IEnumerable<T> items, Action<T> body, int workers = 8)
    {
        var waiting = new ConcurrentQueue<T>(items);
        var failed = new ConcurrentQueue<Exception>();
        var threads = Enumerable.Range(0, Math.Min(workers, waiting.Count)).Select(_ => Start(() =>
        {
            // Nothing new is begun once one has failed.
            while (failed.IsEmpty && waiting.TryDequeue(out var item))
            {
                try
                {
                    body(item);
                }
                catch (Exception e)
                {
                    failed.Enqueue(e);
                }
            }
        })).ToList();

        threads.ForEach(t => t.Join());

        if (!failed.IsEmpty)
        {
            throw new AggregateException(failed);
        }
    }

    /// <summary>Starts one long piece of work and gives its answer when it is asked for.</summary>
    /// <typeparam name="T">The answer.</typeparam>
    /// <param name="work">The work.</param>
    public static Lazy<T> Run<T>(Func<T> work)
    {
        T answer = default!;
        Exception? failed = null;
        var thread = Start(() =>
        {
            try
            {
                answer = work();
            }
            catch (Exception e)
            {
                failed = e;
            }
        });

        return new Lazy<T>(() =>
        {
            thread.Join();

            return failed is null ? answer : throw new AggregateException(failed);
        });
    }

    private static Thread Start(Action work)
    {
        var thread = new Thread(() => work()) { IsBackground = true, Priority = ThreadPriority.BelowNormal };

        thread.Start();

        return thread;
    }
}
