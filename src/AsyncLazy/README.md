# AsyncLazy #

This class is intended for the following use cases:
- The need to use an `async` method in a constructor or a property.
- The desire to move a slow evaluation to another thread to allow the runtime to schedule it and return when complete.

## Examples ##

```c#
public class MyClass
{
    private readonly AsyncLazy<int> lazy;
    
    public int Value => this.lazy.GetValue();
    
    public MyClass(){
        static Task<int> ValueFactory() => Task.FromResult(42);
        
        this.lazy = new AsyncLazy<int>(ValueFactory);
    }
} 
```

Same as above, but using implicit conversions. NOTE: the variable types on the left are required (i.e. no `var`).

```c#
public class MyClass
{
    private readonly AsyncLazy<int> lazy;
    
    public int Value => this.lazy;
    
    public MyClass(){
        static Task<int> ValueFactory() => Task.FromResult(42);
        
        this.lazy = (Func<Task<int>>)ValueFactory;
    }
} 
```
