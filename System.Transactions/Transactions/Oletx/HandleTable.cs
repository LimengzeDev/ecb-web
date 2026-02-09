using System;
using System.Collections.Generic;

namespace System.Transactions.Oletx
{
	// Token: 0x020000C8 RID: 200
	internal static class HandleTable
	{
		// Token: 0x06000552 RID: 1362 RVA: 0x000195AC File Offset: 0x000189AC
		public static IntPtr AllocHandle(object target)
		{
			object obj = HandleTable.syncRoot;
			IntPtr result;
			lock (obj)
			{
				int num = HandleTable.FindAvailableHandle();
				HandleTable.handleTable.Add(num, target);
				result = new IntPtr(num);
			}
			return result;
		}

		// Token: 0x06000553 RID: 1363 RVA: 0x0001960C File Offset: 0x00018A0C
		public static bool FreeHandle(IntPtr handle)
		{
			object obj = HandleTable.syncRoot;
			bool result;
			lock (obj)
			{
				result = HandleTable.handleTable.Remove(handle.ToInt32());
			}
			return result;
		}

		// Token: 0x06000554 RID: 1364 RVA: 0x00019664 File Offset: 0x00018A64
		public static object FindHandle(IntPtr handle)
		{
			object obj = HandleTable.syncRoot;
			object result;
			lock (obj)
			{
				object obj2;
				if (!HandleTable.handleTable.TryGetValue(handle.ToInt32(), out obj2))
				{
					result = null;
				}
				else
				{
					result = obj2;
				}
			}
			return result;
		}

		// Token: 0x06000555 RID: 1365 RVA: 0x000196C8 File Offset: 0x00018AC8
		private static int FindAvailableHandle()
		{
			int num;
			do
			{
				num = ((++HandleTable.currentHandle != 0) ? HandleTable.currentHandle : (++HandleTable.currentHandle));
			}
			while (HandleTable.handleTable.ContainsKey(num));
			return num;
		}

		// Token: 0x040002B9 RID: 697
		private static Dictionary<int, object> handleTable = new Dictionary<int, object>(256);

		// Token: 0x040002BA RID: 698
		private static object syncRoot = new object();

		// Token: 0x040002BB RID: 699
		private static int currentHandle;
	}
}
