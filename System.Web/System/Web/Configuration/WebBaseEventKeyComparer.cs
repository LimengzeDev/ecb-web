using System;
using System.Collections;

namespace System.Web.Configuration
{
	// Token: 0x02000771 RID: 1905
	internal class WebBaseEventKeyComparer : IEqualityComparer
	{
		// Token: 0x06005BC0 RID: 23488 RVA: 0x0013D9E4 File Offset: 0x0013BBE4
		public bool Equals(object x, object y)
		{
			CustomWebEventKey customWebEventKey = (CustomWebEventKey)x;
			CustomWebEventKey customWebEventKey2 = (CustomWebEventKey)y;
			return customWebEventKey._eventCode == customWebEventKey2._eventCode && customWebEventKey._type.Equals(customWebEventKey2._type);
		}

		// Token: 0x06005BC1 RID: 23489 RVA: 0x0013DA23 File Offset: 0x0013BC23
		public int GetHashCode(object obj)
		{
			return ((CustomWebEventKey)obj)._eventCode ^ ((CustomWebEventKey)obj)._type.GetHashCode();
		}

		// Token: 0x06005BC2 RID: 23490 RVA: 0x0013DA44 File Offset: 0x0013BC44
		public int Compare(object x, object y)
		{
			CustomWebEventKey customWebEventKey = (CustomWebEventKey)x;
			CustomWebEventKey customWebEventKey2 = (CustomWebEventKey)y;
			int eventCode = customWebEventKey._eventCode;
			int eventCode2 = customWebEventKey2._eventCode;
			if (eventCode == eventCode2)
			{
				Type type = customWebEventKey._type;
				Type type2 = customWebEventKey2._type;
				if (type.Equals(type2))
				{
					return 0;
				}
				return Comparer.Default.Compare(type.ToString(), type2.ToString());
			}
			else
			{
				if (eventCode > eventCode2)
				{
					return 1;
				}
				return -1;
			}
		}
	}
}
