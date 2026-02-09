using System;
using System.Collections.Generic;

namespace Google.ProtocolBuffers.Collections
{
	// Token: 0x02000034 RID: 52
	public static class Lists
	{
		// Token: 0x06000337 RID: 823 RVA: 0x00008D28 File Offset: 0x00006F28
		public static IList<T> AsReadOnly<T>(IList<T> list)
		{
			return Lists<T>.AsReadOnly(list);
		}

		// Token: 0x06000338 RID: 824 RVA: 0x00008D30 File Offset: 0x00006F30
		public static bool Equals<T>(IList<T> left, IList<T> right)
		{
			if (left == right)
			{
				return true;
			}
			if (left == null || right == null)
			{
				return false;
			}
			if (left.Count != right.Count)
			{
				return false;
			}
			IEqualityComparer<T> @default = EqualityComparer<T>.Default;
			for (int i = 0; i < left.Count; i++)
			{
				if (!@default.Equals(left[i], right[i]))
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x06000339 RID: 825 RVA: 0x00008D8C File Offset: 0x00006F8C
		public static int GetHashCode<T>(IList<T> list)
		{
			int num = 31;
			foreach (T t in list)
			{
				num = num * 29 + t.GetHashCode();
			}
			return num;
		}
	}
}
