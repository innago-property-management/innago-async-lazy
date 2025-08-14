### [Innago\.Shared\.AsyncLazy](../index.md 'Innago\.Shared\.AsyncLazy').[AsyncLazy&lt;T&gt;](index.md 'Innago\.Shared\.AsyncLazy\.AsyncLazy\<T\>')

## AsyncLazy\<T\>\.GetAwaiter\(\) Method

Allows `await foo` in lieu of \`await foo\.Value\`\.

```csharp
public System.Runtime.CompilerServices.TaskAwaiter<T> GetAwaiter();
```

#### Returns
[System\.Runtime\.CompilerServices\.TaskAwaiter&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.runtime.compilerservices.taskawaiter-1 'System\.Runtime\.CompilerServices\.TaskAwaiter\`1')[T](index.md#Innago.Shared.AsyncLazy.AsyncLazy_T_.T 'Innago\.Shared\.AsyncLazy\.AsyncLazy\<T\>\.T')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.runtime.compilerservices.taskawaiter-1 'System\.Runtime\.CompilerServices\.TaskAwaiter\`1')  
A [System\.Runtime\.CompilerServices\.TaskAwaiter&lt;&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.runtime.compilerservices.taskawaiter-1 'System\.Runtime\.CompilerServices\.TaskAwaiter\`1')\.