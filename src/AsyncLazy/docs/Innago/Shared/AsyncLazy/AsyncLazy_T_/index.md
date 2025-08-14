### [Innago\.Shared\.AsyncLazy](../index.md 'Innago\.Shared\.AsyncLazy')

## AsyncLazy\<T\> Class

Provides support for async lazy initialization\.

```csharp
public class AsyncLazy<T> : System.Lazy<System.Threading.Tasks.Task<T>>
```
#### Type parameters

<a name='Innago.Shared.AsyncLazy.AsyncLazy_T_.T'></a>

`T`

Specifies the type of element being lazily initialized\.

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') &#129106; [System\.Lazy&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.lazy-1 'System\.Lazy\`1')[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[T](index.md#Innago.Shared.AsyncLazy.AsyncLazy_T_.T 'Innago\.Shared\.AsyncLazy\.AsyncLazy\<T\>\.T')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.lazy-1 'System\.Lazy\`1') &#129106; AsyncLazy\<T\>

### Remarks
Use cases:
- The non-async factory is slow, and awaiting it is desirable.
-

| Constructors | |
| :--- | :--- |
| [AsyncLazy\(Func&lt;Task&lt;T&gt;&gt;\)](AsyncLazy_T_.md#Innago.Shared.AsyncLazy.AsyncLazy_T_.AsyncLazy(System.Func_System.Threading.Tasks.Task_T__) 'Innago\.Shared\.AsyncLazy\.AsyncLazy\<T\>\.AsyncLazy\(System\.Func\<System\.Threading\.Tasks\.Task\<T\>\>\)') | Initializes a new instance of the [AsyncLazy&lt;T&gt;](index.md 'Innago\.Shared\.AsyncLazy\.AsyncLazy\<T\>') class that uses a specified task initialization function\. |
| [AsyncLazy\(Func&lt;T&gt;\)](AsyncLazy_T_.md#Innago.Shared.AsyncLazy.AsyncLazy_T_.AsyncLazy(System.Func_T_) 'Innago\.Shared\.AsyncLazy\.AsyncLazy\<T\>\.AsyncLazy\(System\.Func\<T\>\)') | Initializes a new instance of the [AsyncLazy&lt;T&gt;](index.md 'Innago\.Shared\.AsyncLazy\.AsyncLazy\<T\>') class that uses a specified initialization function\. |

| Methods | |
| :--- | :--- |
| [GetAwaiter\(\)](GetAwaiter().md 'Innago\.Shared\.AsyncLazy\.AsyncLazy\<T\>\.GetAwaiter\(\)') | Allows `await foo` in lieu of \`await foo\.Value\`\. |
| [GetValue\(\)](GetValue().md 'Innago\.Shared\.AsyncLazy\.AsyncLazy\<T\>\.GetValue\(\)') | Gets the value\. |

| Operators | |
| :--- | :--- |
| [implicit operator AsyncLazy&lt;T&gt;\(Func&lt;Task&lt;T&gt;&gt;\)](implicitoperatorAsyncLazy_T_(Func_Task_T__).md 'Innago\.Shared\.AsyncLazy\.AsyncLazy\<T\>\.op\_Implicit Innago\.Shared\.AsyncLazy\.AsyncLazy\<T\>\(System\.Func\<System\.Threading\.Tasks\.Task\<T\>\>\)') | Allows for assignment without the constructor\. |
| [implicit operator T\(AsyncLazy&lt;T&gt;\)](implicitoperatorT(AsyncLazy_T_).md 'Innago\.Shared\.AsyncLazy\.AsyncLazy\<T\>\.op\_Implicit T\(Innago\.Shared\.AsyncLazy\.AsyncLazy\<T\>\)') | Allows assignment of a [AsyncLazy&lt;T&gt;](index.md 'Innago\.Shared\.AsyncLazy\.AsyncLazy\<T\>') to a [T](index.md#Innago.Shared.AsyncLazy.AsyncLazy_T_.T 'Innago\.Shared\.AsyncLazy\.AsyncLazy\<T\>\.T')\. |
