using System;
using System.Reflection;

namespace Google.ProtocolBuffers.FieldAccess
{
	// Token: 0x02000096 RID: 150
	internal class SinglePrimitiveAccessor<TMessage, TBuilder> : IFieldAccessor<TMessage, TBuilder> where TMessage : IMessage<TMessage, TBuilder> where TBuilder : IBuilder<TMessage, TBuilder>
	{
		// Token: 0x17000368 RID: 872
		// (get) Token: 0x06000B01 RID: 2817 RVA: 0x00019FE3 File Offset: 0x000181E3
		protected Type ClrType
		{
			get
			{
				return this.clrType;
			}
		}

		// Token: 0x06000B02 RID: 2818 RVA: 0x00019FEC File Offset: 0x000181EC
		internal SinglePrimitiveAccessor(string name)
		{
			PropertyInfo property = typeof(TMessage).GetProperty(name);
			PropertyInfo property2 = typeof(TBuilder).GetProperty(name);
			if (property2 == null)
			{
				property2 = typeof(TBuilder).GetProperty(name);
			}
			PropertyInfo property3 = typeof(TMessage).GetProperty("Has" + name);
			MethodInfo method = typeof(TBuilder).GetMethod("Clear" + name, SinglePrimitiveAccessor<TMessage, TBuilder>.EmptyTypes);
			if (property == null || property2 == null || property3 == null || method == null)
			{
				throw new ArgumentException("Not all required properties/methods available");
			}
			this.clrType = property.PropertyType;
			this.hasDelegate = (Func<TMessage, bool>)Delegate.CreateDelegate(typeof(Func<TMessage, bool>), null, property3.GetGetMethod());
			this.clearDelegate = (Func<TBuilder, IBuilder>)Delegate.CreateDelegate(typeof(Func<TBuilder, IBuilder>), null, method);
			this.getValueDelegate = ReflectionUtil.CreateUpcastDelegate<TMessage>(property.GetGetMethod());
			this.setValueDelegate = ReflectionUtil.CreateDowncastDelegate<TBuilder>(property2.GetSetMethod());
		}

		// Token: 0x06000B03 RID: 2819 RVA: 0x0001A0F2 File Offset: 0x000182F2
		public bool Has(TMessage message)
		{
			return this.hasDelegate(message);
		}

		// Token: 0x06000B04 RID: 2820 RVA: 0x0001A100 File Offset: 0x00018300
		public void Clear(TBuilder builder)
		{
			this.clearDelegate(builder);
		}

		// Token: 0x06000B05 RID: 2821 RVA: 0x0001A10F File Offset: 0x0001830F
		public virtual IBuilder CreateBuilder()
		{
			throw new InvalidOperationException();
		}

		// Token: 0x06000B06 RID: 2822 RVA: 0x0001A116 File Offset: 0x00018316
		public virtual object GetValue(TMessage message)
		{
			return this.getValueDelegate(message);
		}

		// Token: 0x06000B07 RID: 2823 RVA: 0x0001A124 File Offset: 0x00018324
		public virtual void SetValue(TBuilder builder, object value)
		{
			this.setValueDelegate(builder, value);
		}

		// Token: 0x06000B08 RID: 2824 RVA: 0x0001A133 File Offset: 0x00018333
		public int GetRepeatedCount(TMessage message)
		{
			throw new InvalidOperationException();
		}

		// Token: 0x06000B09 RID: 2825 RVA: 0x0001A13A File Offset: 0x0001833A
		public object GetRepeatedValue(TMessage message, int index)
		{
			throw new InvalidOperationException();
		}

		// Token: 0x06000B0A RID: 2826 RVA: 0x0001A141 File Offset: 0x00018341
		public void SetRepeated(TBuilder builder, int index, object value)
		{
			throw new InvalidOperationException();
		}

		// Token: 0x06000B0B RID: 2827 RVA: 0x0001A148 File Offset: 0x00018348
		public void AddRepeated(TBuilder builder, object value)
		{
			throw new InvalidOperationException();
		}

		// Token: 0x06000B0C RID: 2828 RVA: 0x0001A14F File Offset: 0x0001834F
		public object GetRepeatedWrapper(TBuilder builder)
		{
			throw new InvalidOperationException();
		}

		// Token: 0x04000284 RID: 644
		private readonly Type clrType;

		// Token: 0x04000285 RID: 645
		private readonly Func<TMessage, object> getValueDelegate;

		// Token: 0x04000286 RID: 646
		private readonly Action<TBuilder, object> setValueDelegate;

		// Token: 0x04000287 RID: 647
		private readonly Func<TMessage, bool> hasDelegate;

		// Token: 0x04000288 RID: 648
		private readonly Func<TBuilder, IBuilder> clearDelegate;

		// Token: 0x04000289 RID: 649
		internal static readonly Type[] EmptyTypes = new Type[0];
	}
}
