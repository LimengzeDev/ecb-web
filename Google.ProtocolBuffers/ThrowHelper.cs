using System;
using System.Collections.Generic;

namespace Google.ProtocolBuffers
{
	// Token: 0x020000B3 RID: 179
	public static class ThrowHelper
	{
		// Token: 0x06000BE5 RID: 3045 RVA: 0x0001DE62 File Offset: 0x0001C062
		public static void ThrowIfNull(object value, string name)
		{
			if (value == null)
			{
				throw new ArgumentNullException(name);
			}
		}

		// Token: 0x06000BE6 RID: 3046 RVA: 0x0001DE6E File Offset: 0x0001C06E
		public static void ThrowIfNull(object value)
		{
			if (value == null)
			{
				throw new ArgumentNullException();
			}
		}

		// Token: 0x06000BE7 RID: 3047 RVA: 0x0001DE7C File Offset: 0x0001C07C
		public static void ThrowIfAnyNull<T>(IEnumerable<T> sequence)
		{
			foreach (T t in sequence)
			{
				if (t == null)
				{
					throw new ArgumentNullException();
				}
			}
		}

		// Token: 0x06000BE8 RID: 3048 RVA: 0x0001DECC File Offset: 0x0001C0CC
		public static Exception CreateMissingMethod(Type type, string methodName)
		{
			return new MissingMethodException(string.Format("{0}", type), methodName);
		}
	}
}
