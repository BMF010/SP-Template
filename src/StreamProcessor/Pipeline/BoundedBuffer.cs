using System.Diagnostics;
using Microsoft.VisualBasic;
using System;
using System.Runtime.InteropServices;

namespace StreamProcessor.Pipeline;

public sealed class BoundedBuffer<T> : IPipelineBuffer<T>
{
    /*
     * ┌─────────────────────────────────────────────────────────────────────┐
     * │ TODO-3.1  BoundedBuffer core implementation            [20 pts ★]  │
     * │ TODO-4.1  Add two SemaphoreSlim fields                  [7 pts]    │
     * │ TODO-4.2  Replace Monitor with SemaphoreSlim            [8 pts]    │
     * ├─────────────────────────────────────────────────────────────────────┤
     * │ TODO-3.1: add Queue<T> _queue, object _gate, bool _completed.      │
     * │   Add() — block caller when Count >= Capacity, then enqueue.       │
     * │   Take() — block caller when Count == 0, then dequeue.             │
     * │   TryTake() — wait up to timeoutMs, return false on timeout.       │
     * │   Blocking mechanism for 3.1: lock + Monitor.Wait + Monitor.Pulse  │
     * │   Forbidden: BlockingCollection, ConcurrentQueue                   │
     * │                                                                     │
     * │ TODO-4.1: declare two SemaphoreSlim fields (names are your choice).│
     * │   Hint: one counts empty slots, the other counts filled slots.     │
     * │                                                                     │
     * │ TODO-4.2: replace Monitor.Wait / Monitor.PulseAll with the two    │
     * │   SemaphoreSlim fields. Producers Wait on one, Release the other.  │
     * │   Consumers do the opposite. The lock stays but only guards        │
     * │   the Queue<T> enqueue/dequeue, not the blocking.                  │
     * └─────────────────────────────────────────────────────────────────────┘
     */

    public int  Capacity    { get; }
    public bool IsCompleted { get; private set; }
    private readonly SemaphoreSlim _empty;

    public int Count =>
        throw new NotImplementedException(
            "TODO-3.1: implement Count — return _queue.Count inside a lock");
    private readonly SemaphoreSlim _filled;
    private bool _completed;
    private readonly object _gate;
    private readonly Queue<T> _queue;
    public bool IsCompleted
    {
        get
        {
            lock (_gate)
            {
                return _completed; 
            }
        }
    }
    public int Count
    {
        get{
            lock(_gate){
                return _queue.Count;
            }
        }
    }
        //throw new NotImplementedException(
        //    "TODO-3.1: implement Count — return _queue.Count inside a lock");

    public BoundedBuffer(int capacity)
    {
        if (capacity <= 0) throw new ArgumentOutOfRangeException(nameof(capacity));
        Capacity = capacity;
        throw new NotImplementedException(
            "TODO-3.1: initialise _queue and _gate here, then remove this throw.\n" +
            "TODO-4.1: also initialise your two SemaphoreSlim fields here.");
        _queue = new Queue<T>(capacity);
        _gate = new();
        _completed = false;

        //throw new NotImplementedException(
        //    "TODO-3.1: initialise _queue and _gate here, then remove this throw.\n" +
        //    "TODO-4.1: also initialise your two SemaphoreSlim fields here.");
        _empty = new SemaphoreSlim(capacity,capacity);
        _filled = new SemaphoreSlim(0);
 
    }

    public void Add(T item) =>
        throw new NotImplementedException("TODO-3.1");

    public T Take() =>
        throw new NotImplementedException("TODO-3.1");
    public void Add(T item)
    {
        _empty.Wait();
        lock (_gate)
        {
            _queue.Enqueue(item);
        }
        _filled.Release();
    }
        //throw new NotImplementedException("TODO-3.1");

    public bool TryTake(out T item, int timeoutMs)

    public T Take()
    {
        item = default!;
        throw new NotImplementedException("TODO-3.1");
        _filled.Wait();
        T item;
        lock (_gate)
        {
         item = _queue.Dequeue();
                
        }
        _empty.Release();
        return item;
    }
        //throw new NotImplementedException("TODO-3.1");

    public void Complete() => IsCompleted = true;
    public bool TryTake(out T item, int timeoutMs)
    {
        
       
        if (!_filled.Wait(timeoutMs))
        {
            item = default!;
            return false;

        }
        lock (_gate)
        {
            if (_queue.Count == 0 && _completed)
            {
                _filled.Release(); // Wake volgende wachtende thread
                item = default!;
                return false;
            }
            item = _queue.Dequeue();
        }
        _empty.Release();
        return true;
        
        //throw new NotImplementedException("TODO-3.1");
    }
    public void Complete()
    {
        lock (_gate)
        {
            if(_completed) return;
            _completed = true;
            
        }
        _filled.Release();
    }
}

    //lock 
    // public void Add(T item)
    // {

    //     lock (_gate)
    //     {
    //         while(_queue.Count >= Capacity && !_completed)
    //         {
    //             Monitor.Wait(_gate);
    //         }
            
    //             _queue.Enqueue(item);
    //             Monitor.PulseAll(_gate);
    //     }
    // }
    
    // public T Take()
    // {
    //     lock (_gate)
    //     {
    //         while(_queue.Count == 0 && !_completed)
    //         {
    //             Monitor.Wait(_gate);
    //         }
    //         // buffer heef item en is nog niet complete.
                
    //             Monitor.PulseAll(_gate);
    //             return _queue.Dequeue();
                
    //     }
    // }

    // public bool TryTake(out T item, int timeoutMs)
    // {
    //     Stopwatch sw = Stopwatch.StartNew();
    //     lock (_gate)
    //     {
    //         while(_queue.Count == 0 && !_completed)
    //         {
    //             int remaining = (timeoutMs - (int)sw.ElapsedMilliseconds);
    //             if (remaining <= 0)
    //             {
    //                 item = default!;
    //                 return false;
    //             }
    //             Monitor.Wait(_gate,remaining);
    //         }
    //         if (_queue.Count > 0)
    //         {
    //             item =_queue.Dequeue();
    //             Monitor.PulseAll(_gate);
    //             return true;
    //         }
    //         item = default!;
    //         return false;

    //     }
        
    //     //throw new NotImplementedException("TODO-3.1");
    // }

    //public void Complete() => IsCompleted = true;
//     public void Complete()
//     {
//         lock (_gate)
//         {
//             _completed = true;
//             Monitor.PulseAll(_gate);
//         }
//     }
// }
