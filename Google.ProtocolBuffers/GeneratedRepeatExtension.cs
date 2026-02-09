using System;
using System.Collections;
using System.Collections.Generic;
using Google.ProtocolBuffers.Descriptors;

namespace Google.ProtocolBuffers
{
	// Token: 0x020000A2 RID: 162
	public sealed class GeneratedRepeatExtension<TExtensionElement> : GeneratedExtensionBase<IList<TExtensionElement>>
	{
		// Token: 0x06000B71 RID: 2929 RVA: 0x0001B83D File Offset: 0x00019A3D
		private GeneratedRepeatExtension(FieldDescriptor field) : base(field, typeof(TExtensionElement))
		{
		}

		// Token: 0x06000B72 RID: 2930 RVA: 0x0001B850 File Offset: 0x00019A50
		public static GeneratedExtensionBase<IList<TExtensionElement>> CreateInstance(FieldDescriptor descriptor)
		{
			if (!descriptor.IsRepeated)
			{
				throw new ArgumentException("Must call GeneratedRepeatExtension.CreateInstance() for repeated types.");
			}
			return new GeneratedRepeatExtension<TExtensionElement>(descriptor);
		}

		// Token: 0x06000B73 RID: 2931 RVA: 0x0001B86C File Offset: 0x00019A6C
		public override object FromReflectionType(object value)
		{
			if (base.Descriptor.MappedType == MappedType.Message || base.Descriptor.MappedType == MappedType.Enum)
			{
				List<TExtensionElement> list = new List<TExtensionElement>();
				foreach (object value2 in ((IEnumerable)value))
				{
					list.Add((TExtensionElement)((object)base.SingularFromReflectionType(value2)));
				}
				return list;
			}
			return value;
		}
	}
}
