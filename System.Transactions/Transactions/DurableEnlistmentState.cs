using System;
using System.Threading;

namespace System.Transactions
{
	// Token: 0x0200004E RID: 78
	internal abstract class DurableEnlistmentState : EnlistmentState
	{
		// Token: 0x17000058 RID: 88
		// (get) Token: 0x06000290 RID: 656 RVA: 0x0000F130 File Offset: 0x0000E530
		internal static DurableEnlistmentActive _DurableEnlistmentActive
		{
			get
			{
				if (DurableEnlistmentState._durableEnlistmentActive == null)
				{
					object obj = DurableEnlistmentState.ClassSyncObject;
					lock (obj)
					{
						if (DurableEnlistmentState._durableEnlistmentActive == null)
						{
							DurableEnlistmentActive durableEnlistmentActive = new DurableEnlistmentActive();
							DurableEnlistmentState._durableEnlistmentActive = durableEnlistmentActive;
						}
					}
				}
				return DurableEnlistmentState._durableEnlistmentActive;
			}
		}

		// Token: 0x17000059 RID: 89
		// (get) Token: 0x06000291 RID: 657 RVA: 0x0000F19C File Offset: 0x0000E59C
		protected static DurableEnlistmentAborting _DurableEnlistmentAborting
		{
			get
			{
				if (DurableEnlistmentState._durableEnlistmentAborting == null)
				{
					object obj = DurableEnlistmentState.ClassSyncObject;
					lock (obj)
					{
						if (DurableEnlistmentState._durableEnlistmentAborting == null)
						{
							DurableEnlistmentAborting durableEnlistmentAborting = new DurableEnlistmentAborting();
							DurableEnlistmentState._durableEnlistmentAborting = durableEnlistmentAborting;
						}
					}
				}
				return DurableEnlistmentState._durableEnlistmentAborting;
			}
		}

		// Token: 0x1700005A RID: 90
		// (get) Token: 0x06000292 RID: 658 RVA: 0x0000F208 File Offset: 0x0000E608
		protected static DurableEnlistmentCommitting _DurableEnlistmentCommitting
		{
			get
			{
				if (DurableEnlistmentState._durableEnlistmentCommitting == null)
				{
					object obj = DurableEnlistmentState.ClassSyncObject;
					lock (obj)
					{
						if (DurableEnlistmentState._durableEnlistmentCommitting == null)
						{
							DurableEnlistmentCommitting durableEnlistmentCommitting = new DurableEnlistmentCommitting();
							DurableEnlistmentState._durableEnlistmentCommitting = durableEnlistmentCommitting;
						}
					}
				}
				return DurableEnlistmentState._durableEnlistmentCommitting;
			}
		}

		// Token: 0x1700005B RID: 91
		// (get) Token: 0x06000293 RID: 659 RVA: 0x0000F274 File Offset: 0x0000E674
		protected static DurableEnlistmentDelegated _DurableEnlistmentDelegated
		{
			get
			{
				if (DurableEnlistmentState._durableEnlistmentDelegated == null)
				{
					object obj = DurableEnlistmentState.ClassSyncObject;
					lock (obj)
					{
						if (DurableEnlistmentState._durableEnlistmentDelegated == null)
						{
							DurableEnlistmentDelegated durableEnlistmentDelegated = new DurableEnlistmentDelegated();
							DurableEnlistmentState._durableEnlistmentDelegated = durableEnlistmentDelegated;
						}
					}
				}
				return DurableEnlistmentState._durableEnlistmentDelegated;
			}
		}

		// Token: 0x1700005C RID: 92
		// (get) Token: 0x06000294 RID: 660 RVA: 0x0000F2E0 File Offset: 0x0000E6E0
		protected static DurableEnlistmentEnded _DurableEnlistmentEnded
		{
			get
			{
				if (DurableEnlistmentState._durableEnlistmentEnded == null)
				{
					object obj = DurableEnlistmentState.ClassSyncObject;
					lock (obj)
					{
						if (DurableEnlistmentState._durableEnlistmentEnded == null)
						{
							DurableEnlistmentEnded durableEnlistmentEnded = new DurableEnlistmentEnded();
							DurableEnlistmentState._durableEnlistmentEnded = durableEnlistmentEnded;
						}
					}
				}
				return DurableEnlistmentState._durableEnlistmentEnded;
			}
		}

		// Token: 0x1700005D RID: 93
		// (get) Token: 0x06000295 RID: 661 RVA: 0x0000F34C File Offset: 0x0000E74C
		private static object ClassSyncObject
		{
			get
			{
				if (DurableEnlistmentState.classSyncObject == null)
				{
					object value = new object();
					Interlocked.CompareExchange(ref DurableEnlistmentState.classSyncObject, value, null);
				}
				return DurableEnlistmentState.classSyncObject;
			}
		}

		// Token: 0x040000A9 RID: 169
		private static volatile DurableEnlistmentActive _durableEnlistmentActive;

		// Token: 0x040000AA RID: 170
		private static volatile DurableEnlistmentAborting _durableEnlistmentAborting;

		// Token: 0x040000AB RID: 171
		private static volatile DurableEnlistmentCommitting _durableEnlistmentCommitting;

		// Token: 0x040000AC RID: 172
		private static volatile DurableEnlistmentDelegated _durableEnlistmentDelegated;

		// Token: 0x040000AD RID: 173
		private static volatile DurableEnlistmentEnded _durableEnlistmentEnded;

		// Token: 0x040000AE RID: 174
		private static object classSyncObject;
	}
}
