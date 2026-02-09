using System;
using System.Collections;
using System.Collections.Generic;
using Google.ProtocolBuffers.Descriptors;

namespace Google.ProtocolBuffers
{
	// Token: 0x020000A0 RID: 160
	public class GeneratedRepeatExtensionLite<TContainingType, TExtensionType> : GeneratedExtensionLite<TContainingType, IList<TExtensionType>> where TContainingType : IMessageLite
	{
		// Token: 0x06000B66 RID: 2918 RVA: 0x0001B59C File Offset: 0x0001979C
		public GeneratedRepeatExtensionLite(string fullName, TContainingType containingTypeDefaultInstance, IMessageLite messageDefaultInstance, IEnumLiteMap enumTypeMap, int number, FieldType type, bool isPacked) : base(fullName, containingTypeDefaultInstance, new List<TExtensionType>(), messageDefaultInstance, enumTypeMap, number, type, isPacked)
		{
		}

		// Token: 0x06000B67 RID: 2919 RVA: 0x0001B5C0 File Offset: 0x000197C0
		public override object ToReflectionType(object value)
		{
			IList<object> list = new List<object>();
			foreach (object value2 in ((IEnumerable)value))
			{
				list.Add(base.SingularToReflectionType(value2));
			}
			return list;
		}

		// Token: 0x06000B68 RID: 2920 RVA: 0x0001B624 File Offset: 0x00019824
		public override object FromReflectionType(object value)
		{
			List<TExtensionType> list = new List<TExtensionType>();
			foreach (object value2 in ((IEnumerable)value))
			{
				list.Add((TExtensionType)((object)base.SingularFromReflectionType(value2)));
			}
			return list;
		}
	}
}
