using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using Google.ProtocolBuffers.Descriptors;

namespace Google.ProtocolBuffers
{
	// Token: 0x020000A1 RID: 161
	public abstract class GeneratedExtensionBase<TExtension>
	{
		// Token: 0x06000B69 RID: 2921 RVA: 0x0001B68C File Offset: 0x0001988C
		protected GeneratedExtensionBase(FieldDescriptor descriptor, Type singularExtensionType)
		{
			if (!descriptor.IsExtension)
			{
				throw new ArgumentException("GeneratedExtension given a regular (non-extension) field.");
			}
			this.descriptor = descriptor;
			if (descriptor.MappedType == MappedType.Message)
			{
				PropertyInfo property = singularExtensionType.GetProperty("DefaultInstance", BindingFlags.Static | BindingFlags.Public);
				if (property == null)
				{
					throw new ArgumentException("No public static DefaultInstance property for type " + typeof(TExtension).Name);
				}
				this.messageDefaultInstance = (IMessageLite)property.GetValue(null, null);
			}
		}

		// Token: 0x17000385 RID: 901
		// (get) Token: 0x06000B6A RID: 2922 RVA: 0x0001B706 File Offset: 0x00019906
		public FieldDescriptor Descriptor
		{
			get
			{
				return this.descriptor;
			}
		}

		// Token: 0x17000386 RID: 902
		// (get) Token: 0x06000B6B RID: 2923 RVA: 0x0001B70E File Offset: 0x0001990E
		public int Number
		{
			get
			{
				return this.Descriptor.FieldNumber;
			}
		}

		// Token: 0x17000387 RID: 903
		// (get) Token: 0x06000B6C RID: 2924 RVA: 0x0001B71B File Offset: 0x0001991B
		public IMessageLite MessageDefaultInstance
		{
			get
			{
				return this.messageDefaultInstance;
			}
		}

		// Token: 0x06000B6D RID: 2925 RVA: 0x0001B724 File Offset: 0x00019924
		public object SingularFromReflectionType(object value)
		{
			switch (this.Descriptor.MappedType)
			{
			case MappedType.Message:
				if (value is TExtension)
				{
					return value;
				}
				return this.MessageDefaultInstance.WeakCreateBuilderForType().WeakMergeFrom((IMessageLite)value).WeakBuild();
			case MappedType.Enum:
			{
				EnumValueDescriptor enumValueDescriptor = (EnumValueDescriptor)value;
				return enumValueDescriptor.Number;
			}
			default:
				return value;
			}
		}

		// Token: 0x06000B6E RID: 2926 RVA: 0x0001B78C File Offset: 0x0001998C
		public object ToReflectionType(object value)
		{
			if (!this.descriptor.IsRepeated)
			{
				return this.SingularToReflectionType(value);
			}
			if (this.descriptor.MappedType == MappedType.Enum)
			{
				IList<object> list = new List<object>();
				foreach (object value2 in ((IEnumerable)value))
				{
					list.Add(this.SingularToReflectionType(value2));
				}
				return list;
			}
			return value;
		}

		// Token: 0x06000B6F RID: 2927 RVA: 0x0001B814 File Offset: 0x00019A14
		internal object SingularToReflectionType(object value)
		{
			if (this.descriptor.MappedType != MappedType.Enum)
			{
				return value;
			}
			return this.descriptor.EnumType.FindValueByNumber((int)value);
		}

		// Token: 0x06000B70 RID: 2928
		public abstract object FromReflectionType(object value);

		// Token: 0x040002A8 RID: 680
		private readonly FieldDescriptor descriptor;

		// Token: 0x040002A9 RID: 681
		private readonly IMessageLite messageDefaultInstance;
	}
}
