using System;
using System.Runtime.CompilerServices;

namespace System.Collections.Specialized
{
	// Token: 0x020003B8 RID: 952
	internal class BackCompatibleStringComparer : IEqualityComparer
	{
		// Token: 0x060023DA RID: 9178 RVA: 0x000A875D File Offset: 0x000A695D
		internal BackCompatibleStringComparer()
		{
		}

		// Token: 0x060023DB RID: 9179 RVA: 0x000A8768 File Offset: 0x000A6968
		public unsafe static int GetHashCode(string obj)
		{
			char* ptr = obj;
			if (ptr != null)
			{
				ptr += RuntimeHelpers.OffsetToStringData / 2;
			}
			int num = 5381;
			char* ptr2 = ptr;
			int num2;
			while ((num2 = (int)(*ptr2)) != 0)
			{
				num = ((num << 5) + num ^ num2);
				ptr2++;
			}
			return num;
		}

		// Token: 0x060023DC RID: 9180 RVA: 0x000A87A6 File Offset: 0x000A69A6
		bool IEqualityComparer.Equals(object a, object b)
		{
			return object.Equals(a, b);
		}

		// Token: 0x060023DD RID: 9181 RVA: 0x000A87B0 File Offset: 0x000A69B0
		public virtual int GetHashCode(object o)
		{
			string text = o as string;
			if (text == null)
			{
				return o.GetHashCode();
			}
			return BackCompatibleStringComparer.GetHashCode(text);
		}

		// Token: 0x04001FD7 RID: 8151
		internal static IEqualityComparer Default = new BackCompatibleStringComparer();
	}
}
