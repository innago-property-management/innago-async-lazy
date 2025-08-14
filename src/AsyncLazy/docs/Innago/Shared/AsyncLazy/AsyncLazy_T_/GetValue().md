### [Innago\.Shared\.AsyncLazy](../index.md 'Innago\.Shared\.AsyncLazy').[AsyncLazy&lt;T&gt;](index.md 'Innago\.Shared\.AsyncLazy\.AsyncLazy\<T\>')

## AsyncLazy\<T\>\.GetValue\(\) Method

Gets the value\.

```csharp
public T GetValue();
```

#### Returns
[T](index.md#Innago.Shared.AsyncLazy.AsyncLazy_T_.T 'Innago\.Shared\.AsyncLazy\.AsyncLazy\<T\>\.T')  
The [T](index.md#Innago.Shared.AsyncLazy.AsyncLazy_T_.T 'Innago\.Shared\.AsyncLazy\.AsyncLazy\<T\>\.T')\.

### Example

```csharp
private readonly AsyncLazy<int> lazyInt = new AsyncLazy<int>(() => new AsyncIntMaker().GetValueAsync());
public int? IntValue => this.lazyInt.GetValue();
```

### Remarks
This method is intended for scenarios
where 

```csharp
await foo
``` is not viable
\(e\.g\., in properties\)\.