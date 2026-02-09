using System;
using Google.ProtocolBuffers.Descriptors;

namespace Google.ProtocolBuffers
{
	// Token: 0x020000A3 RID: 163
	public sealed class GeneratedSingleExtension<TExtension> : GeneratedExtensionBase<TExtension>
	{
		// Token: 0x06000B74 RID: 2932 RVA: 0x0001B8F4 File Offset: 0x00019AF4
		internal GeneratedSingleExtension(FieldDescriptor descriptor) : base(descriptor, typeof(TExtension))
		{
		}

		// Token: 0x06000B75 RID: 2933 RVA: 0x0001B907 File Offset: 0x00019B07
		public static GeneratedSingleExtension<TExtension> CreateInstance(FieldDescriptor descriptor)
		{
			if (descriptor.IsRepeated)
			{
				throw new ArgumentException("Must call GeneratedRepeateExtension.CreateInstance() for repeated types.");
			}
			return new GeneratedSingleExtension<TExtension>(descriptor);
		}

		// Token: 0x06000B76 RID: 2934 RVA: 0x0001B922 File Offset: 0x00019B22
		public override object FromReflectionType(object value)
		{
			return base.SingularFromReflectionType(value);
		}
	}
}
