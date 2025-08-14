### [Innago\.Shared\.AsyncLazy](../index.md 'Innago\.Shared\.AsyncLazy').[AsyncLazy&lt;T&gt;](index.md 'Innago\.Shared\.AsyncLazy\.AsyncLazy\<T\>')

## AsyncLazy\<T\> Constructors

| Overloads | |
| :--- | :--- |
| [AsyncLazy\(Func&lt;Task&lt;T&gt;&gt;\)](AsyncLazy_T_.md#Innago.Shared.AsyncLazy.AsyncLazy_T_.AsyncLazy(System.Func_System.Threading.Tasks.Task_T__) 'Innago\.Shared\.AsyncLazy\.AsyncLazy\<T\>\.AsyncLazy\(System\.Func\<System\.Threading\.Tasks\.Task\<T\>\>\)') | Initializes a new instance of the [AsyncLazy&lt;T&gt;](index.md 'Innago\.Shared\.AsyncLazy\.AsyncLazy\<T\>') class that uses a specified task initialization function\. |
| [AsyncLazy\(Func&lt;T&gt;\)](AsyncLazy_T_.md#Innago.Shared.AsyncLazy.AsyncLazy_T_.AsyncLazy(System.Func_T_) 'Innago\.Shared\.AsyncLazy\.AsyncLazy\<T\>\.AsyncLazy\(System\.Func\<T\>\)') | Initializes a new instance of the [AsyncLazy&lt;T&gt;](index.md 'Innago\.Shared\.AsyncLazy\.AsyncLazy\<T\>') class that uses a specified initialization function\. |

<a name='Innago.Shared.AsyncLazy.AsyncLazy_T_.AsyncLazy(System.Func_System.Threading.Tasks.Task_T__)'></a>

## AsyncLazy\(Func\<Task\<T\>\>\) Constructor

Initializes a new instance of the [AsyncLazy&lt;T&gt;](index.md 'Innago\.Shared\.AsyncLazy\.AsyncLazy\<T\>') class
that uses a specified task initialization function\.

```csharp
public AsyncLazy(System.Func<System.Threading.Tasks.Task<T>> taskFactory);
```
#### Parameters

<a name='Innago.Shared.AsyncLazy.AsyncLazy_T_.AsyncLazy(System.Func_System.Threading.Tasks.Task_T__).taskFactory'></a>

`taskFactory` [System\.Func&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.func-1 'System\.Func\`1')[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[T](index.md#Innago.Shared.AsyncLazy.AsyncLazy_T_.T 'Innago\.Shared\.AsyncLazy\.AsyncLazy\<T\>\.T')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.func-1 'System\.Func\`1')

The [System\.Func&lt;&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.func-1 'System\.Func\`1') invoked to produce a lazily\-initialized [System\.Threading\.Tasks\.Task&lt;&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1') when needed\.

### Example

```csharp
private readonly AsyncLazy<int> lazyInt = new AsyncLazy<int>(() => new AsyncIntMaker().GetValueAsync());
```

<a name='Innago.Shared.AsyncLazy.AsyncLazy_T_.AsyncLazy(System.Func_T_)'></a>

## AsyncLazy\(Func\<T\>\) Constructor

Initializes a new instance of the [AsyncLazy&lt;T&gt;](index.md 'Innago\.Shared\.AsyncLazy\.AsyncLazy\<T\>') class
that uses a specified initialization function\.

```csharp
public AsyncLazy(System.Func<T> valueFactory);
```
#### Parameters

<a name='Innago.Shared.AsyncLazy.AsyncLazy_T_.AsyncLazy(System.Func_T_).valueFactory'></a>

`valueFactory` [System\.Func&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.func-1 'System\.Func\`1')[T](index.md#Innago.Shared.AsyncLazy.AsyncLazy_T_.T 'Innago\.Shared\.AsyncLazy\.AsyncLazy\<T\>\.T')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.func-1 'System\.Func\`1')

The [System\.Func&lt;&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.func-1 'System\.Func\`1') is invoked
to produce the lazily initialized value when needed\.