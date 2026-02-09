using System;
using System.Collections;
using System.Reflection;

namespace Google.ProtocolBuffers.FieldAccess
{
	// Token: 0x02000099 RID: 153
	internal class RepeatedPrimitiveAccessor<TMessage, TBuilder> : IFieldAccessor<TMessage, TBuilder> where TMessage : IMessage<TMessage, TBuilder> where TBuilder : IBuilder<TMessage, TBuilder>
	{
		// Token: 0x17000369 RID: 873
		// (get) Token: 0x06000B15 RID: 2837 RVA: 0x0001A285 File Offset: 0x00018485
		protected Type ClrType
		{
			get
			{
				return this.clrType;
			}
		}

		// Token: 0x06000B16 RID: 2838 RVA: 0x0001A290 File Offset: 0x00018490
		internal RepeatedPrimitiveAccessor(string name)
		{
			PropertyInfo property = typeof(TMessage).GetProperty(name + "List");
			PropertyInfo property2 = typeof(TBuilder).GetProperty(name + "List");
			PropertyInfo property3 = typeof(TMessage).GetProperty(name + "Count");
			MethodInfo method = typeof(TBuilder).GetMethod("Clear" + name, RepeatedPrimitiveAccessor<TMessage, TBuilder>.EmptyTypes);
			this.getElementMethod = typeof(TMessage).GetMethod("Get" + name, new Type[]
			{
				typeof(int)
			});
			this.clrType = this.getElementMethod.ReturnType;
			MethodInfo method2 = typeof(TBuilder).GetMethod("Add" + name, new Type[]
			{
				this.ClrType
			});
			this.setElementMethod = typeof(TBuilder).GetMethod("Set" + name, new Type[]
			{
				typeof(int),
				this.ClrType
			});
			if (property == null || property2 == null || property3 == null || method == null || method2 == null || this.getElementMethod == null || this.setElementMethod == null)
			{
				throw new ArgumentException("Not all required properties/methods available");
			}
			this.clearDelegate = (Func<TBuilder, IBuilder>)Delegate.CreateDelegate(typeof(Func<TBuilder, IBuilder>), null, method);
			this.countDelegate = (Func<TMessage, int>)Delegate.CreateDelegate(typeof(Func<TMessage, int>), null, property3.GetGetMethod());
			this.getValueDelegate = ReflectionUtil.CreateUpcastDelegate<TMessage>(property.GetGetMethod());
			this.addValueDelegate = ReflectionUtil.CreateDowncastDelegateIgnoringReturn<TBuilder>(method2);
			this.getRepeatedWrapperDelegate = ReflectionUtil.CreateUpcastDelegate<TBuilder>(property2.GetGetMethod());
		}

		// Token: 0x06000B17 RID: 2839 RVA: 0x0001A466 File Offset: 0x00018666
		public bool Has(TMessage message)
		{
			throw new InvalidOperationException();
		}

		// Token: 0x06000B18 RID: 2840 RVA: 0x0001A46D File Offset: 0x0001866D
		public virtual IBuilder CreateBuilder()
		{
			throw new InvalidOperationException();
		}

		// Token: 0x06000B19 RID: 2841 RVA: 0x0001A474 File Offset: 0x00018674
		public virtual object GetValue(TMessage message)
		{
			return this.getValueDelegate(message);
		}

		// Token: 0x06000B1A RID: 2842 RVA: 0x0001A484 File Offset: 0x00018684
		public void SetValue(TBuilder builder, object value)
		{
			this.Clear(builder);
			foreach (object value2 in ((IEnumerable)value))
			{
				this.AddRepeated(builder, value2);
			}
		}

		// Token: 0x06000B1B RID: 2843 RVA: 0x0001A4E0 File Offset: 0x000186E0
		public void Clear(TBuilder builder)
		{
			this.clearDelegate(builder);
		}

		// Token: 0x06000B1C RID: 2844 RVA: 0x0001A4EF File Offset: 0x000186EF
		public int GetRepeatedCount(TMessage message)
		{
			return this.countDelegate(message);
		}

		// Token: 0x06000B1D RID: 2845 RVA: 0x0001A500 File Offset: 0x00018700
		public virtual object GetRepeatedValue(TMessage message, int index)
		{
			return this.getElementMethod.Invoke(message, new object[]
			{
				index
			});
		}

		// Token: 0x06000B1E RID: 2846 RVA: 0x0001A530 File Offset: 0x00018730
		public virtual void SetRepeated(TBuilder builder, int index, object value)
		{
			ThrowHelper.ThrowIfNull(value, "value");
			this.setElementMethod.Invoke(builder, new object[]
			{
				index,
				value
			});
		}

		// Token: 0x06000B1F RID: 2847 RVA: 0x0001A56F File Offset: 0x0001876F
		public virtual void AddRepeated(TBuilder builder, object value)
		{
			ThrowHelper.ThrowIfNull(value, "value");
			this.addValueDelegate(builder, value);
		}

		// Token: 0x06000B20 RID: 2848 RVA: 0x0001A589 File Offset: 0x00018789
		public object GetRepeatedWrapper(TBuilder builder)
		{
			return this.getRepeatedWrapperDelegate(builder);
		}

		// Token: 0x0400028C RID: 652
		private readonly Type clrType;

		// Token: 0x0400028D RID: 653
		private readonly Func<TMessage, object> getValueDelegate;

		// Token: 0x0400028E RID: 654
		private readonly Func<TBuilder, IBuilder> clearDelegate;

		// Token: 0x0400028F RID: 655
		private readonly Action<TBuilder, object> addValueDelegate;

		// Token: 0x04000290 RID: 656
		private readonly Func<TBuilder, object> getRepeatedWrapperDelegate;

		// Token: 0x04000291 RID: 657
		private readonly Func<TMessage, int> countDelegate;

		// Token: 0x04000292 RID: 658
		private readonly MethodInfo getElementMethod;

		// Token: 0x04000293 RID: 659
		private readonly MethodInfo setElementMethod;

		// Token: 0x04000294 RID: 660
		internal static readonly Type[] EmptyTypes = new Type[0];
	}
}
