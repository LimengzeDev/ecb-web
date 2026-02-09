using System;
using System.Reflection;

namespace Google.ProtocolBuffers.FieldAccess
{
	// Token: 0x02000098 RID: 152
	internal sealed class SingleMessageAccessor<TMessage, TBuilder> : SinglePrimitiveAccessor<TMessage, TBuilder> where TMessage : IMessage<TMessage, TBuilder> where TBuilder : IBuilder<TMessage, TBuilder>
	{
		// Token: 0x06000B11 RID: 2833 RVA: 0x0001A1D4 File Offset: 0x000183D4
		internal SingleMessageAccessor(string name) : base(name)
		{
			MethodInfo method = base.ClrType.GetMethod("CreateBuilder", SinglePrimitiveAccessor<TMessage, TBuilder>.EmptyTypes);
			if (method == null)
			{
				throw new ArgumentException("No public static CreateBuilder method declared in " + base.ClrType.Name);
			}
			this.createBuilderDelegate = ReflectionUtil.CreateStaticUpcastDelegate(method);
		}

		// Token: 0x06000B12 RID: 2834 RVA: 0x0001A228 File Offset: 0x00018428
		private object CoerceType(object value)
		{
			ThrowHelper.ThrowIfNull(value, "value");
			if (base.ClrType.IsInstanceOfType(value))
			{
				return value;
			}
			IMessageLite message = (IMessageLite)value;
			return this.CreateBuilder().WeakMergeFrom(message).WeakBuild();
		}

		// Token: 0x06000B13 RID: 2835 RVA: 0x0001A268 File Offset: 0x00018468
		public override void SetValue(TBuilder builder, object value)
		{
			base.SetValue(builder, this.CoerceType(value));
		}

		// Token: 0x06000B14 RID: 2836 RVA: 0x0001A278 File Offset: 0x00018478
		public override IBuilder CreateBuilder()
		{
			return this.createBuilderDelegate();
		}

		// Token: 0x0400028B RID: 651
		private readonly Func<IBuilder> createBuilderDelegate;
	}
}
