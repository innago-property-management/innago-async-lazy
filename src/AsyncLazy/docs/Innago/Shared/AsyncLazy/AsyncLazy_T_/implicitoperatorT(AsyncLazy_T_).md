### [Innago\.Shared\.AsyncLazy](../index.md 'Innago\.Shared\.AsyncLazy').[AsyncLazy&lt;T&gt;](index.md 'Innago\.Shared\.AsyncLazy\.AsyncLazy\<T\>')

## AsyncLazy\<T\>\.implicit operator T\(AsyncLazy\<T\>\) Operator

Allows assignment of a [AsyncLazy&lt;T&gt;](index.md 'Innago\.Shared\.AsyncLazy\.AsyncLazy\<T\>') to a [T](index.md#Innago.Shared.AsyncLazy.AsyncLazy_T_.T 'Innago\.Shared\.AsyncLazy\.AsyncLazy\<T\>\.T')\.

```csharp
public static T implicit operator T(Innago.Shared.AsyncLazy.AsyncLazy<T> lazy);
```
#### Parameters

<a name='Innago.Shared.AsyncLazy.AsyncLazy_T_.op_ImplicitT(Innago.Shared.AsyncLazy.AsyncLazy_T_).lazy'></a>

`lazy` [Innago\.Shared\.AsyncLazy\.AsyncLazy&lt;](index.md 'Innago\.Shared\.AsyncLazy\.AsyncLazy\<T\>')[T](index.md#Innago.Shared.AsyncLazy.AsyncLazy_T_.T 'Innago\.Shared\.AsyncLazy\.AsyncLazy\<T\>\.T')[&gt;](index.md 'Innago\.Shared\.AsyncLazy\.AsyncLazy\<T\>')

The lazy\.

#### Returns
[T](index.md#Innago.Shared.AsyncLazy.AsyncLazy_T_.T 'Innago\.Shared\.AsyncLazy\.AsyncLazy\<T\>\.T')  
The value\.

### Example

```csharp
private readonly AsyncLazy<int> lazyInt = new AsyncLazy<int>(() => new AsyncIntMaker().GetValueAsync());
public int? IntValue => this.lazyInt;
```

### Remarks
This is the same as calling lazy\.GetValue\(\);