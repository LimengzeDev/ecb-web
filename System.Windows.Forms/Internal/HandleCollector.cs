using System;
using System.Threading;

namespace System.Internal
{
	// Token: 0x020000F9 RID: 249
	internal sealed class HandleCollector
	{
		// Token: 0x14000001 RID: 1
		// (add) Token: 0x060003E4 RID: 996 RVA: 0x0000C460 File Offset: 0x0000A660
		// (remove) Token: 0x060003E5 RID: 997 RVA: 0x0000C494 File Offset: 0x0000A694
		internal static event HandleChangeEventHandler HandleAdded;

		// Token: 0x14000002 RID: 2
		// (add) Token: 0x060003E6 RID: 998 RVA: 0x0000C4C8 File Offset: 0x0000A6C8
		// (remove) Token: 0x060003E7 RID: 999 RVA: 0x0000C4FC File Offset: 0x0000A6FC
		internal static event HandleChangeEventHandler HandleRemoved;

		// Token: 0x060003E8 RID: 1000 RVA: 0x0000C52F File Offset: 0x0000A72F
		internal static IntPtr Add(IntPtr handle, int type)
		{
			HandleCollector.handleTypes[type - 1].Add(handle);
			return handle;
		}

		// Token: 0x060003E9 RID: 1001 RVA: 0x0000C544 File Offset: 0x0000A744
		internal static void SuspendCollect()
		{
			object obj = HandleCollector.internalSyncObject;
			lock (obj)
			{
				HandleCollector.suspendCount++;
			}
		}

		// Token: 0x060003EA RID: 1002 RVA: 0x0000C58C File Offset: 0x0000A78C
		internal static void ResumeCollect()
		{
			bool flag = false;
			object obj = HandleCollector.internalSyncObject;
			lock (obj)
			{
				if (HandleCollector.suspendCount > 0)
				{
					HandleCollector.suspendCount--;
				}
				if (HandleCollector.suspendCount == 0)
				{
					for (int i = 0; i < HandleCollector.handleTypeCount; i++)
					{
						HandleCollector.HandleType obj2 = HandleCollector.handleTypes[i];
						lock (obj2)
						{
							if (HandleCollector.handleTypes[i].NeedCollection())
							{
								flag = true;
							}
						}
					}
				}
			}
			if (flag)
			{
				GC.Collect();
			}
		}

		// Token: 0x060003EB RID: 1003 RVA: 0x0000C63C File Offset: 0x0000A83C
		internal static int RegisterType(string typeName, int expense, int initialThreshold)
		{
			object obj = HandleCollector.internalSyncObject;
			int result;
			lock (obj)
			{
				if (HandleCollector.handleTypeCount == 0 || HandleCollector.handleTypeCount == HandleCollector.handleTypes.Length)
				{
					HandleCollector.HandleType[] destinationArray = new HandleCollector.HandleType[HandleCollector.handleTypeCount + 10];
					if (HandleCollector.handleTypes != null)
					{
						Array.Copy(HandleCollector.handleTypes, 0, destinationArray, 0, HandleCollector.handleTypeCount);
					}
					HandleCollector.handleTypes = destinationArray;
				}
				HandleCollector.handleTypes[HandleCollector.handleTypeCount++] = new HandleCollector.HandleType(typeName, expense, initialThreshold);
				result = HandleCollector.handleTypeCount;
			}
			return result;
		}

		// Token: 0x060003EC RID: 1004 RVA: 0x0000C6DC File Offset: 0x0000A8DC
		internal static IntPtr Remove(IntPtr handle, int type)
		{
			return HandleCollector.handleTypes[type - 1].Remove(handle);
		}

		// Token: 0x04000426 RID: 1062
		private static HandleCollector.HandleType[] handleTypes;

		// Token: 0x04000427 RID: 1063
		private static int handleTypeCount;

		// Token: 0x04000428 RID: 1064
		private static int suspendCount;

		// Token: 0x0400042B RID: 1067
		private static object internalSyncObject = new object();

		// Token: 0x0200053D RID: 1341
		private class HandleType
		{
			// Token: 0x060054C7 RID: 21703 RVA: 0x00163FD0 File Offset: 0x001621D0
			internal HandleType(string name, int expense, int initialThreshHold)
			{
				this.name = name;
				this.initialThreshHold = initialThreshHold;
				this.threshHold = initialThreshHold;
				this.deltaPercent = 100 - expense;
			}

			// Token: 0x060054C8 RID: 21704 RVA: 0x00163FF8 File Offset: 0x001621F8
			internal void Add(IntPtr handle)
			{
				if (handle == IntPtr.Zero)
				{
					return;
				}
				bool flag = false;
				int currentHandleCount = 0;
				lock (this)
				{
					this.handleCount++;
					flag = this.NeedCollection();
					currentHandleCount = this.handleCount;
				}
				object internalSyncObject = HandleCollector.internalSyncObject;
				lock (internalSyncObject)
				{
					if (HandleCollector.HandleAdded != null)
					{
						HandleCollector.HandleAdded(this.name, handle, currentHandleCount);
					}
				}
				if (!flag)
				{
					return;
				}
				if (flag)
				{
					GC.Collect();
					int millisecondsTimeout = (100 - this.deltaPercent) / 4;
					Thread.Sleep(millisecondsTimeout);
				}
			}

			// Token: 0x060054C9 RID: 21705 RVA: 0x001640C4 File Offset: 0x001622C4
			internal int GetHandleCount()
			{
				int result;
				lock (this)
				{
					result = this.handleCount;
				}
				return result;
			}

			// Token: 0x060054CA RID: 21706 RVA: 0x00164104 File Offset: 0x00162304
			internal bool NeedCollection()
			{
				if (HandleCollector.suspendCount > 0)
				{
					return false;
				}
				if (this.handleCount > this.threshHold)
				{
					this.threshHold = this.handleCount + this.handleCount * this.deltaPercent / 100;
					return true;
				}
				int num = 100 * this.threshHold / (100 + this.deltaPercent);
				if (num >= this.initialThreshHold && this.handleCount < (int)((float)num * 0.9f))
				{
					this.threshHold = num;
				}
				return false;
			}

			// Token: 0x060054CB RID: 21707 RVA: 0x00164180 File Offset: 0x00162380
			internal IntPtr Remove(IntPtr handle)
			{
				if (handle == IntPtr.Zero)
				{
					return handle;
				}
				int currentHandleCount = 0;
				lock (this)
				{
					this.handleCount--;
					if (this.handleCount < 0)
					{
						this.handleCount = 0;
					}
					currentHandleCount = this.handleCount;
				}
				object internalSyncObject = HandleCollector.internalSyncObject;
				lock (internalSyncObject)
				{
					if (HandleCollector.HandleRemoved != null)
					{
						HandleCollector.HandleRemoved(this.name, handle, currentHandleCount);
					}
				}
				return handle;
			}

			// Token: 0x0400375A RID: 14170
			internal readonly string name;

			// Token: 0x0400375B RID: 14171
			private int initialThreshHold;

			// Token: 0x0400375C RID: 14172
			private int threshHold;

			// Token: 0x0400375D RID: 14173
			private int handleCount;

			// Token: 0x0400375E RID: 14174
			private readonly int deltaPercent;
		}
	}
}
