using System;
using System.Collections;
using System.Collections.Generic;
using Google.ProtocolBuffers.Collections;
using Google.ProtocolBuffers.Descriptors;

namespace Google.ProtocolBuffers.FieldAccess
{
	// Token: 0x0200009A RID: 154
	internal sealed class RepeatedEnumAccessor<TMessage, TBuilder> : RepeatedPrimitiveAccessor<TMessage, TBuilder> where TMessage : IMessage<TMessage, TBuilder> where TBuilder : IBuilder<TMessage, TBuilder>
	{
		// Token: 0x06000B22 RID: 2850 RVA: 0x0001A5A4 File Offset: 0x000187A4
		internal RepeatedEnumAccessor(FieldDescriptor field, string name) : base(name)
		{
			this.enumDescriptor = field.EnumType;
		}

		// Token: 0x06000B23 RID: 2851 RVA: 0x0001A5BC File Offset: 0x000187BC
		public override object GetValue(TMessage message)
		{
			List<EnumValueDescriptor> list = new List<EnumValueDescriptor>();
			foreach (object obj in ((IEnumerable)base.GetValue(message)))
			{
				int number = (int)obj;
				list.Add(this.enumDescriptor.FindValueByNumber(number));
			}
			return Lists.AsReadOnly<EnumValueDescriptor>(list);
		}

		// Token: 0x06000B24 RID: 2852 RVA: 0x0001A634 File Offset: 0x00018834
		public override object GetRepeatedValue(TMessage message, int index)
		{
			int number = (int)base.GetRepeatedValue(message, index);
			return this.enumDescriptor.FindValueByNumber(number);
		}

		// Token: 0x06000B25 RID: 2853 RVA: 0x0001A65B File Offset: 0x0001885B
		public override void AddRepeated(TBuilder builder, object value)
		{
			ThrowHelper.ThrowIfNull(value, "value");
			base.AddRepeated(builder, ((EnumValueDescriptor)value).Number);
		}

		// Token: 0x06000B26 RID: 2854 RVA: 0x0001A67F File Offset: 0x0001887F
		public override void SetRepeated(TBuilder builder, int index, object value)
		{
			ThrowHelper.ThrowIfNull(value, "value");
			base.SetRepeated(builder, index, ((EnumValueDescriptor)value).Number);
		}

		// Token: 0x04000295 RID: 661
		private readonly EnumDescriptor enumDescriptor;
	}
}
