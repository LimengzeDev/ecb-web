using System;
using System.Collections.Generic;
using Google.ProtocolBuffers.Descriptors;

namespace Google.ProtocolBuffers
{
	// Token: 0x0200009F RID: 159
	public class GeneratedExtensionLite<TContainingType, TExtensionType> : IGeneratedExtensionLite where TContainingType : IMessageLite
	{
		// Token: 0x06000B58 RID: 2904 RVA: 0x0001B435 File Offset: 0x00019635
		protected GeneratedExtensionLite(TContainingType containingTypeDefaultInstance, TExtensionType defaultValue, IMessageLite messageDefaultInstance, ExtensionDescriptorLite descriptor)
		{
			this.containingTypeDefaultInstance = containingTypeDefaultInstance;
			this.messageDefaultInstance = messageDefaultInstance;
			this.defaultValue = defaultValue;
			this.descriptor = descriptor;
		}

		// Token: 0x06000B59 RID: 2905 RVA: 0x0001B45C File Offset: 0x0001965C
		public GeneratedExtensionLite(string fullName, TContainingType containingTypeDefaultInstance, TExtensionType defaultValue, IMessageLite messageDefaultInstance, IEnumLiteMap enumTypeMap, int number, FieldType type) : this(containingTypeDefaultInstance, defaultValue, messageDefaultInstance, new ExtensionDescriptorLite(fullName, enumTypeMap, number, type, defaultValue, false, false))
		{
		}

		// Token: 0x06000B5A RID: 2906 RVA: 0x0001B488 File Offset: 0x00019688
		protected GeneratedExtensionLite(string fullName, TContainingType containingTypeDefaultInstance, TExtensionType defaultValue, IMessageLite messageDefaultInstance, IEnumLiteMap enumTypeMap, int number, FieldType type, bool isPacked) : this(containingTypeDefaultInstance, defaultValue, messageDefaultInstance, new ExtensionDescriptorLite(fullName, enumTypeMap, number, type, GeneratedExtensionLite<TContainingType, TExtensionType>.Empty, true, isPacked))
		{
		}

		// Token: 0x1700037F RID: 895
		// (get) Token: 0x06000B5B RID: 2907 RVA: 0x0001B4B3 File Offset: 0x000196B3
		public IFieldDescriptorLite Descriptor
		{
			get
			{
				return this.descriptor;
			}
		}

		// Token: 0x17000380 RID: 896
		// (get) Token: 0x06000B5C RID: 2908 RVA: 0x0001B4BB File Offset: 0x000196BB
		public TExtensionType DefaultValue
		{
			get
			{
				return this.defaultValue;
			}
		}

		// Token: 0x17000381 RID: 897
		// (get) Token: 0x06000B5D RID: 2909 RVA: 0x0001B4C3 File Offset: 0x000196C3
		object IGeneratedExtensionLite.ContainingType
		{
			get
			{
				return this.ContainingTypeDefaultInstance;
			}
		}

		// Token: 0x17000382 RID: 898
		// (get) Token: 0x06000B5E RID: 2910 RVA: 0x0001B4D0 File Offset: 0x000196D0
		public TContainingType ContainingTypeDefaultInstance
		{
			get
			{
				return this.containingTypeDefaultInstance;
			}
		}

		// Token: 0x17000383 RID: 899
		// (get) Token: 0x06000B5F RID: 2911 RVA: 0x0001B4D8 File Offset: 0x000196D8
		public int Number
		{
			get
			{
				return this.descriptor.FieldNumber;
			}
		}

		// Token: 0x17000384 RID: 900
		// (get) Token: 0x06000B60 RID: 2912 RVA: 0x0001B4E5 File Offset: 0x000196E5
		public IMessageLite MessageDefaultInstance
		{
			get
			{
				return this.messageDefaultInstance;
			}
		}

		// Token: 0x06000B61 RID: 2913 RVA: 0x0001B4ED File Offset: 0x000196ED
		public virtual object ToReflectionType(object value)
		{
			return this.SingularToReflectionType(value);
		}

		// Token: 0x06000B62 RID: 2914 RVA: 0x0001B4F6 File Offset: 0x000196F6
		public object SingularToReflectionType(object value)
		{
			if (this.descriptor.MappedType != MappedType.Enum)
			{
				return value;
			}
			return this.descriptor.EnumType.FindValueByNumber((int)value);
		}

		// Token: 0x06000B63 RID: 2915 RVA: 0x0001B51F File Offset: 0x0001971F
		public virtual object FromReflectionType(object value)
		{
			return this.SingularFromReflectionType(value);
		}

		// Token: 0x06000B64 RID: 2916 RVA: 0x0001B528 File Offset: 0x00019728
		public object SingularFromReflectionType(object value)
		{
			switch (this.Descriptor.MappedType)
			{
			case MappedType.Message:
				if (value is TExtensionType)
				{
					return value;
				}
				return this.MessageDefaultInstance.WeakCreateBuilderForType().WeakMergeFrom((IMessageLite)value).WeakBuild();
			case MappedType.Enum:
			{
				IEnumLite enumLite = (IEnumLite)value;
				return enumLite.Number;
			}
			default:
				return value;
			}
		}

		// Token: 0x040002A3 RID: 675
		private readonly TContainingType containingTypeDefaultInstance;

		// Token: 0x040002A4 RID: 676
		private readonly TExtensionType defaultValue;

		// Token: 0x040002A5 RID: 677
		private readonly IMessageLite messageDefaultInstance;

		// Token: 0x040002A6 RID: 678
		private readonly ExtensionDescriptorLite descriptor;

		// Token: 0x040002A7 RID: 679
		private static readonly IList<object> Empty = new object[0];
	}
}
