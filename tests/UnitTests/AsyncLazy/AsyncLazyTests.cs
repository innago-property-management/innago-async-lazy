namespace UnitTests.AsyncLazy;

using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

using AwesomeAssertions;

using Innago.Shared.AsyncLazy;

using JetBrains.Annotations;

using Xunit.OpenCategories;

[UnitTest(nameof(AsyncLazy<object>))]
public class AsyncLazyTests
{
    [Fact]
    public void ItShouldBeDerivedFromLazy()
    {
        var target = new AsyncLazy<int>(() => 42);
        target.Should().BeAssignableTo<Lazy<Task<int>>>();
    }

    [Fact]
    public async Task Liskov_ValueShouldBehaveAsLazyBase_ValueFunc()
    {
        Task<int> actualTask = new AsyncLazy<int>(ValueFactory).Value;
        Task<int> expectedTask = new Lazy<Task<int>>(() => Task.Factory.StartNew(ValueFactory)).Value;

        int actual = await actualTask;
        int expected = await expectedTask;
        
        actual.Should().Be(expected);
        
        // ReSharper disable once SeparateLocalFunctionsWithJumpStatement
        static int ValueFactory() => 42;
    }

    [Fact]
    public async Task Liskov_ValueShouldBehaveAsLazyBase_Task()
    {
        Task<int> actualTask = new AsyncLazy<int>(ValueFactory).Value;
        Task<int> expectedTask = new Lazy<Task<int>>(ValueFactory).Value;

        int actual = await actualTask;
        int expected = await expectedTask;
        
        actual.Should().Be(expected);
        
        // ReSharper disable once SeparateLocalFunctionsWithJumpStatement
        static Task<int> ValueFactory() => Task.FromResult(42);
    }

    [Fact]
    public void GetAwaiterShouldReturnTheAwaiterOfTheTaskPassedInConstructor()
    {
        // ReSharper disable once MoveLocalFunctionAfterJumpStatement
        static Task<int> ValueFactory() => Task.FromResult(42);

        var lazy = new AsyncLazy<int>(ValueFactory);

        TaskAwaiter<int> expected = lazy.Value.GetAwaiter();
        TaskAwaiter<int> actual = lazy.GetAwaiter();

        actual.Should().Be(expected);
    }

    [Fact]
    public async Task GetValueShouldReturnTheValueOfTheTask()
    {
        // ReSharper disable once MoveLocalFunctionAfterJumpStatement
        static Task<int> ValueFactory() => Task.FromResult(42);

        AsyncLazy<int> lazy = (Func<Task<int>>)ValueFactory;

        int actual = lazy.GetValue();
        int expected = await ValueFactory();
        actual.Should().Be(expected);
    }

    [Fact]
    public async Task ItShouldBeUsableInConstructors_Implicit()
    {
        int value = new Random().Next();
        int expected = await new AsyncIntMaker(value).GetValueAsync();
        int? actual = new ConstructorUsage(value).IntValueOpImplicit;

        actual.Should().Be(expected);
    }

    [Fact]
    public async Task ItShouldBeUsableInConstructors_GetValue()
    {
        int value = new Random().Next();
        int expected = await new AsyncIntMaker(value).GetValueAsync();
        int? actual = new ConstructorUsage(value).IntValueGetValue;

        actual.Should().Be(expected);
    }

    [Fact]
    public void ValueFuncCtorShouldBehaveEquivalentToLazyTask()
    {
        // ReSharper disable once MoveLocalFunctionAfterJumpStatement
        static int IntFunc() => 42;
        var asyncLazy = new AsyncLazy<int>((Func<int>)IntFunc);

        Lazy<Task<int>> lazy = asyncLazy;

        lazy.Should().BeEquivalentTo(asyncLazy);
    }
}

[ExcludeFromCodeCoverage]
internal class ConstructorUsage
{
    private readonly AsyncLazy<int> lazyInt;
    public int? IntValueOpImplicit => this.lazyInt;
    public int? IntValueGetValue => this.lazyInt.GetValue();

    public ConstructorUsage(int value)
    {
        var aim = new AsyncIntMaker(value);
        this.lazyInt = (Func<Task<int>>)aim.GetValueAsync;
        this.lazyInt = new AsyncLazy<int>(() => aim.GetValueAsync());
    }
}

[ExcludeFromCodeCoverage]
internal class AsyncIntMaker(int value)
{
    [Pure]
    public Task<int> GetValueAsync()
    {
        return Task.FromResult(value);
    }
}
