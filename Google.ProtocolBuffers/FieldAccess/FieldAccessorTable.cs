using System;
using Google.ProtocolBuffers.Descriptors;

namespace Google.ProtocolBuffers.FieldAccess
{
	// Token: 0x0200009B RID: 155
	public sealed class FieldAccessorTable<TMessage, TBuilder> where TMessage : IMessage<TMessage, TBuilder> where TBuilder : IBuilder<TMessage, TBuilder>
	{
		// Token: 0x1700036A RID: 874
		// (get) Token: 0x06000B27 RID: 2855 RVA: 0x0001A6A4 File Offset: 0x000188A4
		public MessageDescriptor Descriptor
		{
			get
			{
				return this.descriptor;
			}
		}

		// Token: 0x06000B28 RID: 2856 RVA: 0x0001A6AC File Offset: 0x000188AC
		public FieldAccessorTable(MessageDescriptor descriptor, string[] propertyNames)
		{
			this.descriptor = descriptor;
			this.accessors = new IFieldAccessor<TMessage, TBuilder>[descriptor.Fields.Count];
			for (int i = 0; i < this.accessors.Length; i++)
			{
				this.accessors[i] = FieldAccessorTable<TMessage, TBuilder>.CreateAccessor(descriptor.Fields[i], propertyNames[i]);
			}
		}

		// Token: 0x06000B29 RID: 2857 RVA: 0x0001A70C File Offset: 0x0001890C
		private static IFieldAccessor<TMessage, TBuilder> CreateAccessor(FieldDescriptor field, string name)
		{
			if (field.IsRepeated)
			{
				switch (field.MappedType)
				{
				case MappedType.Message:
					return new RepeatedMessageAccessor<TMessage, TBuilder>(name);
				case MappedType.Enum:
					return new RepeatedEnumAccessor<TMessage, TBuilder>(field, name);
				default:
					return new RepeatedPrimitiveAccessor<TMessage, TBuilder>(name);
				}
			}
			else
			{
				switch (field.MappedType)
				{
				case MappedType.Message:
					return new SingleMessageAccessor<TMessage, TBuilder>(name);
				case MappedType.Enum:
					return new SingleEnumAccessor<TMessage, TBuilder>(field, name);
				default:
					return new SinglePrimitiveAccessor<TMessage, TBuilder>(name);
				}
			}
		}

		// Token: 0x1700036B RID: 875
		internal IFieldAccessor<TMessage, TBuilder> this[FieldDescriptor field]
		{
			get
			{
				if (field.ContainingType != this.descriptor)
				{
					throw new ArgumentException("FieldDescriptor does not match message type.");
				}
				if (field.IsExtension)
				{
					throw new ArgumentException("This type does not have extensions.");
				}
				return this.accessors[field.Index];
			}
		}

		// Token: 0x04000296 RID: 662
		private readonly IFieldAccessor<TMessage, TBuilder>[] accessors;

		// Token: 0x04000297 RID: 663
		private readonly MessageDescriptor descriptor;
	}
}
