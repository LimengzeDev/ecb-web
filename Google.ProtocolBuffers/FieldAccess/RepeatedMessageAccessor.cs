using System;
using System.Reflection;

namespace Google.ProtocolBuffers.FieldAccess
{
	// Token: 0x0200009C RID: 156
	internal sealed class RepeatedMessageAccessor<TMessage, TBuilder> : RepeatedPrimitiveAccessor<TMessage, TBuilder> where TMessage : IMessage<TMessage, TBuilder> where TBuilder : IBuilder<TMessage, TBuilder>
	{
		// Token: 0x06000B2B RID: 2859 RVA: 0x0001A7BC File Offset: 0x000189BC
		internal RepeatedMessageAccessor(string name) : base(name)
		{
			MethodInfo method = base.ClrType.GetMethod("CreateBuilder", RepeatedPrimitiveAccessor<TMessage, TBuilder>.EmptyTypes);
			if (method == null)
			{
				throw new ArgumentException("No public static CreateBuilder method declared in " + base.ClrType.Name);
			}
			this.createBuilderDelegate = ReflectionUtil.CreateStaticUpcastDelegate(method);
		}

		// Token: 0x06000B2C RID: 2860 RVA: 0x0001A810 File Offset: 0x00018A10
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

		// Token: 0x06000B2D RID: 2861 RVA: 0x0001A850 File Offset: 0x00018A50
		public override void SetRepeated(TBuilder builder, int index, object value)
		{
			base.SetRepeated(builder, index, this.CoerceType(value));
		}

		// Token: 0x06000B2E RID: 2862 RVA: 0x0001A861 File Offset: 0x00018A61
		public override IBuilder CreateBuilder()
		{
			return this.createBuilderDelegate();
		}

		// Token: 0x06000B2F RID: 2863 RVA: 0x0001A86E File Offset: 0x00018A6E
		public override void AddRepeated(TBuilder builder, object value)
		{
			base.AddRepeated(builder, this.CoerceType(value));
		}

		// Token: 0x04000298 RID: 664
		private readonly Func<IBuilder> createBuilderDelegate;
	}
}
