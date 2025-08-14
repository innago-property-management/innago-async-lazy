namespace Innago.Shared.AsyncLazy;

using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;

using JetBrains.Annotations;

//// inspired by Stephen Toub's  https://devblogs.microsoft.com/pfxteam/asynclazyt/

/// <summary>
///     Provides support for async lazy initialization.
/// </summary>
/// <typeparam name="T">Specifies the type of element being lazily initialized.</typeparam>
/// <remarks>
///     Use cases:
///     <list type="bullet">
///         <item>The non-async factory is slow, and awaiting it is desirable.</item>
///         <item></item>
///     </list>
/// </remarks>
[PublicAPI]
public class AsyncLazy<T> : Lazy<Task<T>>
{
    /// <summary>
    ///     Initializes a new instance of the <see cref="AsyncLazy{T}" /> class
    ///     that uses a specified initialization function.
    /// </summary>
    /// <param name="valueFactory">
    ///     The <see cref="Func{T}" /> is invoked
    ///     to produce the lazily initialized value when needed.
    /// </param>
    public AsyncLazy(Func<T> valueFactory)
        : base(() => Task.Factory.StartNew(valueFactory))
    {
    }

    /// <summary>
    ///     Initializes a new instance of the <see cref="AsyncLazy{T}" /> class
    ///     that uses a specified task initialization function.
    /// </summary>
    /// <param name="taskFactory">
    ///     The <see cref="Func{U}" /> invoked to produce a lazily-initialized <see cref="Task{T}" /> when needed.
    /// </param>
    /// <example>
    /// <code>
    /// private readonly AsyncLazy&lt;int> lazyInt = new AsyncLazy&lt;int>(() => new AsyncIntMaker().GetValueAsync());
    /// </code>
    /// </example>
    public AsyncLazy(Func<Task<T>> taskFactory)
        : base(() => Task.Factory.StartNew(taskFactory).Unwrap())
    {
    }

    /// <summary>
    ///     Allows <c>await foo</c> in lieu of `await foo.Value`.
    /// </summary>
    /// <returns>A <see cref="TaskAwaiter{T}" />.</returns>
    public TaskAwaiter<T> GetAwaiter()
    {
        return this.Value.GetAwaiter();
    }

    /*
     * this.Value is Task<T>
     */

    /// <summary>
    ///     Gets the value.
    /// </summary>
    /// <returns>
    ///     The <typeparamref name="T"/>.
    /// </returns>
    /// <remarks>
    ///     This method is intended for scenarios
    ///     where <code>await foo</code> is not viable
    ///     (e.g., in properties).
    /// </remarks>
    /// <example>
    /// <code>
    /// private readonly AsyncLazy&lt;int> lazyInt = new AsyncLazy&lt;int>(() => new AsyncIntMaker().GetValueAsync());
    /// public int? IntValue => this.lazyInt.GetValue();
    /// </code>
    /// </example>
    public T GetValue()
    {
        return this.GetAwaiter().GetResult();
    }

    /// <summary>
    ///     Allows assignment of a <see cref="AsyncLazy{T}"/> to a <typeparamref name="T"/>.
    /// </summary>
    /// <param name="lazy">
    ///     The lazy.
    /// </param>
    /// <returns>
    ///     The value.
    /// </returns>
    /// <remarks>
    ///     This is the same as calling lazy.GetValue();
    /// </remarks>
    /// <example>
    /// <code>
    /// private readonly AsyncLazy&lt;int> lazyInt = new AsyncLazy&lt;int>(() => new AsyncIntMaker().GetValueAsync());
    /// public int? IntValue => this.lazyInt;
    /// </code>
    /// </example>
    public static implicit operator T(AsyncLazy<T> lazy)
    {
        return lazy.GetValue();
    }

    /// <summary>
    ///     Allows for assignment without the constructor.
    /// </summary>
    /// <param name="taskFactory">
    ///     The task factory.
    /// </param>
    /// <returns>
    ///     An <see cref="AsyncLazy{T}"/>.
    /// </returns>
    /// <example>
    /// <code>
    /// AsyncLazy&lt;int> lazyInt = (Func&lt;Task&lt;int>>)aim.GetValueAsync;
    /// AsyncLazy&lt;int> lazyInt = (Func&lt;Task&lt;int>>)(() => aim.GetValueAsync());
    /// </code>
    /// </example>
    public static implicit operator AsyncLazy<T>(Func<Task<T>> taskFactory)
    {
        return new AsyncLazy<T>(taskFactory);
    }
}
