### [Innago\.Shared\.AsyncLazy](../index.md 'Innago\.Shared\.AsyncLazy').[AsyncLazy&lt;T&gt;](index.md 'Innago\.Shared\.AsyncLazy\.AsyncLazy\<T\>')

## AsyncLazy\<T\>\.implicit operator AsyncLazy\<T\>\(Func\<Task\<T\>\>\) Operator

Allows for assignment without the constructor\.

```csharp
public static Innago.Shared.AsyncLazy.AsyncLazy<T> implicit operator Innago.Shared.AsyncLazy.AsyncLazy<T>(System.Func<System.Threading.Tasks.Task<T>> taskFactory);
```
#### Parameters

<a name='Innago.Shared.AsyncLazy.AsyncLazy_T_.op_ImplicitInnago.Shared.AsyncLazy.AsyncLazy_T_(System.Func_System.Threading.Tasks.Task_T__).taskFactory'></a>

`taskFactory` [System\.Func&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.func-1 'System\.Func\`1')[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[T](index.md#Innago.Shared.AsyncLazy.AsyncLazy_T_.T 'Innago\.Shared\.AsyncLazy\.AsyncLazy\<T\>\.T')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.func-1 'System\.Func\`1')

The task factory\.

#### Returns
[Innago\.Shared\.AsyncLazy\.AsyncLazy&lt;](index.md 'Innago\.Shared\.AsyncLazy\.AsyncLazy\<T\>')[T](index.md#Innago.Shared.AsyncLazy.AsyncLazy_T_.T 'Innago\.Shared\.AsyncLazy\.AsyncLazy\<T\>\.T')[&gt;](index.md 'Innago\.Shared\.AsyncLazy\.AsyncLazy\<T\>')  
An [AsyncLazy&lt;T&gt;](index.md 'Innago\.Shared\.AsyncLazy\.AsyncLazy\<T\>')\.

### Example

```csharp
AsyncLazy<int> lazyInt = (Func<Task<int>>)aim.GetValueAsync;
AsyncLazy<int> lazyInt = (Func<Task<int>>)(() => aim.GetValueAsync());
```