using System;
using Google.ProtocolBuffers.Descriptors;

namespace Google.ProtocolBuffers.FieldAccess
{
	// Token: 0x02000097 RID: 151
	internal sealed class SingleEnumAccessor<TMessage, TBuilder> : SinglePrimitiveAccessor<TMessage, TBuilder> where TMessage : IMessage<TMessage, TBuilder> where TBuilder : IBuilder<TMessage, TBuilder>
	{
		// Token: 0x06000B0E RID: 2830 RVA: 0x0001A163 File Offset: 0x00018363
		internal SingleEnumAccessor(FieldDescriptor field, string name) : base(name)
		{
			this.enumDescriptor = field.EnumType;
		}

		// Token: 0x06000B0F RID: 2831 RVA: 0x0001A178 File Offset: 0x00018378
		public override object GetValue(TMessage message)
		{
			int number = (int)base.GetValue(message);
			return this.enumDescriptor.FindValueByNumber(number);
		}

		// Token: 0x06000B10 RID: 2832 RVA: 0x0001A1A0 File Offset: 0x000183A0
		public override void SetValue(TBuilder builder, object value)
		{
			ThrowHelper.ThrowIfNull(value, "value");
			EnumValueDescriptor enumValueDescriptor = (EnumValueDescriptor)value;
			base.SetValue(builder, enumValueDescriptor.Number);
		}

		// Token: 0x0400028A RID: 650
		private readonly EnumDescriptor enumDescriptor;
	}
}
