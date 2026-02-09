using System;
using System.Threading;

namespace System.Transactions
{
	// Token: 0x02000054 RID: 84
	internal abstract class VolatileEnlistmentState : EnlistmentState
	{
		// Token: 0x1700005E RID: 94
		// (get) Token: 0x060002B1 RID: 689 RVA: 0x0000F7E8 File Offset: 0x0000EBE8
		internal static VolatileEnlistmentActive _VolatileEnlistmentActive
		{
			get
			{
				if (VolatileEnlistmentState._volatileEnlistmentActive == null)
				{
					object obj = VolatileEnlistmentState.ClassSyncObject;
					lock (obj)
					{
						if (VolatileEnlistmentState._volatileEnlistmentActive == null)
						{
							VolatileEnlistmentActive volatileEnlistmentActive = new VolatileEnlistmentActive();
							VolatileEnlistmentState._volatileEnlistmentActive = volatileEnlistmentActive;
						}
					}
				}
				return VolatileEnlistmentState._volatileEnlistmentActive;
			}
		}

		// Token: 0x1700005F RID: 95
		// (get) Token: 0x060002B2 RID: 690 RVA: 0x0000F854 File Offset: 0x0000EC54
		protected static VolatileEnlistmentPreparing _VolatileEnlistmentPreparing
		{
			get
			{
				if (VolatileEnlistmentState._volatileEnlistmentPreparing == null)
				{
					object obj = VolatileEnlistmentState.ClassSyncObject;
					lock (obj)
					{
						if (VolatileEnlistmentState._volatileEnlistmentPreparing == null)
						{
							VolatileEnlistmentPreparing volatileEnlistmentPreparing = new VolatileEnlistmentPreparing();
							VolatileEnlistmentState._volatileEnlistmentPreparing = volatileEnlistmentPreparing;
						}
					}
				}
				return VolatileEnlistmentState._volatileEnlistmentPreparing;
			}
		}

		// Token: 0x17000060 RID: 96
		// (get) Token: 0x060002B3 RID: 691 RVA: 0x0000F8C0 File Offset: 0x0000ECC0
		protected static VolatileEnlistmentPrepared _VolatileEnlistmentPrepared
		{
			get
			{
				if (VolatileEnlistmentState._volatileEnlistmentPrepared == null)
				{
					object obj = VolatileEnlistmentState.ClassSyncObject;
					lock (obj)
					{
						if (VolatileEnlistmentState._volatileEnlistmentPrepared == null)
						{
							VolatileEnlistmentPrepared volatileEnlistmentPrepared = new VolatileEnlistmentPrepared();
							VolatileEnlistmentState._volatileEnlistmentPrepared = volatileEnlistmentPrepared;
						}
					}
				}
				return VolatileEnlistmentState._volatileEnlistmentPrepared;
			}
		}

		// Token: 0x17000061 RID: 97
		// (get) Token: 0x060002B4 RID: 692 RVA: 0x0000F92C File Offset: 0x0000ED2C
		protected static VolatileEnlistmentSPC _VolatileEnlistmentSPC
		{
			get
			{
				if (VolatileEnlistmentState._volatileEnlistmentSPC == null)
				{
					object obj = VolatileEnlistmentState.ClassSyncObject;
					lock (obj)
					{
						if (VolatileEnlistmentState._volatileEnlistmentSPC == null)
						{
							VolatileEnlistmentSPC volatileEnlistmentSPC = new VolatileEnlistmentSPC();
							VolatileEnlistmentState._volatileEnlistmentSPC = volatileEnlistmentSPC;
						}
					}
				}
				return VolatileEnlistmentState._volatileEnlistmentSPC;
			}
		}

		// Token: 0x17000062 RID: 98
		// (get) Token: 0x060002B5 RID: 693 RVA: 0x0000F998 File Offset: 0x0000ED98
		protected static VolatileEnlistmentPreparingAborting _VolatileEnlistmentPreparingAborting
		{
			get
			{
				if (VolatileEnlistmentState._volatileEnlistmentPreparingAborting == null)
				{
					object obj = VolatileEnlistmentState.ClassSyncObject;
					lock (obj)
					{
						if (VolatileEnlistmentState._volatileEnlistmentPreparingAborting == null)
						{
							VolatileEnlistmentPreparingAborting volatileEnlistmentPreparingAborting = new VolatileEnlistmentPreparingAborting();
							VolatileEnlistmentState._volatileEnlistmentPreparingAborting = volatileEnlistmentPreparingAborting;
						}
					}
				}
				return VolatileEnlistmentState._volatileEnlistmentPreparingAborting;
			}
		}

		// Token: 0x17000063 RID: 99
		// (get) Token: 0x060002B6 RID: 694 RVA: 0x0000FA04 File Offset: 0x0000EE04
		protected static VolatileEnlistmentAborting _VolatileEnlistmentAborting
		{
			get
			{
				if (VolatileEnlistmentState._volatileEnlistmentAborting == null)
				{
					object obj = VolatileEnlistmentState.ClassSyncObject;
					lock (obj)
					{
						if (VolatileEnlistmentState._volatileEnlistmentAborting == null)
						{
							VolatileEnlistmentAborting volatileEnlistmentAborting = new VolatileEnlistmentAborting();
							VolatileEnlistmentState._volatileEnlistmentAborting = volatileEnlistmentAborting;
						}
					}
				}
				return VolatileEnlistmentState._volatileEnlistmentAborting;
			}
		}

		// Token: 0x17000064 RID: 100
		// (get) Token: 0x060002B7 RID: 695 RVA: 0x0000FA70 File Offset: 0x0000EE70
		protected static VolatileEnlistmentCommitting _VolatileEnlistmentCommitting
		{
			get
			{
				if (VolatileEnlistmentState._volatileEnlistmentCommitting == null)
				{
					object obj = VolatileEnlistmentState.ClassSyncObject;
					lock (obj)
					{
						if (VolatileEnlistmentState._volatileEnlistmentCommitting == null)
						{
							VolatileEnlistmentCommitting volatileEnlistmentCommitting = new VolatileEnlistmentCommitting();
							VolatileEnlistmentState._volatileEnlistmentCommitting = volatileEnlistmentCommitting;
						}
					}
				}
				return VolatileEnlistmentState._volatileEnlistmentCommitting;
			}
		}

		// Token: 0x17000065 RID: 101
		// (get) Token: 0x060002B8 RID: 696 RVA: 0x0000FADC File Offset: 0x0000EEDC
		protected static VolatileEnlistmentInDoubt _VolatileEnlistmentInDoubt
		{
			get
			{
				if (VolatileEnlistmentState._volatileEnlistmentInDoubt == null)
				{
					object obj = VolatileEnlistmentState.ClassSyncObject;
					lock (obj)
					{
						if (VolatileEnlistmentState._volatileEnlistmentInDoubt == null)
						{
							VolatileEnlistmentInDoubt volatileEnlistmentInDoubt = new VolatileEnlistmentInDoubt();
							VolatileEnlistmentState._volatileEnlistmentInDoubt = volatileEnlistmentInDoubt;
						}
					}
				}
				return VolatileEnlistmentState._volatileEnlistmentInDoubt;
			}
		}

		// Token: 0x17000066 RID: 102
		// (get) Token: 0x060002B9 RID: 697 RVA: 0x0000FB48 File Offset: 0x0000EF48
		protected static VolatileEnlistmentEnded _VolatileEnlistmentEnded
		{
			get
			{
				if (VolatileEnlistmentState._volatileEnlistmentEnded == null)
				{
					object obj = VolatileEnlistmentState.ClassSyncObject;
					lock (obj)
					{
						if (VolatileEnlistmentState._volatileEnlistmentEnded == null)
						{
							VolatileEnlistmentEnded volatileEnlistmentEnded = new VolatileEnlistmentEnded();
							VolatileEnlistmentState._volatileEnlistmentEnded = volatileEnlistmentEnded;
						}
					}
				}
				return VolatileEnlistmentState._volatileEnlistmentEnded;
			}
		}

		// Token: 0x17000067 RID: 103
		// (get) Token: 0x060002BA RID: 698 RVA: 0x0000FBB4 File Offset: 0x0000EFB4
		protected static VolatileEnlistmentDone _VolatileEnlistmentDone
		{
			get
			{
				if (VolatileEnlistmentState._volatileEnlistmentDone == null)
				{
					object obj = VolatileEnlistmentState.ClassSyncObject;
					lock (obj)
					{
						if (VolatileEnlistmentState._volatileEnlistmentDone == null)
						{
							VolatileEnlistmentDone volatileEnlistmentDone = new VolatileEnlistmentDone();
							VolatileEnlistmentState._volatileEnlistmentDone = volatileEnlistmentDone;
						}
					}
				}
				return VolatileEnlistmentState._volatileEnlistmentDone;
			}
		}

		// Token: 0x17000068 RID: 104
		// (get) Token: 0x060002BB RID: 699 RVA: 0x0000FC20 File Offset: 0x0000F020
		private static object ClassSyncObject
		{
			get
			{
				if (VolatileEnlistmentState.classSyncObject == null)
				{
					object value = new object();
					Interlocked.CompareExchange(ref VolatileEnlistmentState.classSyncObject, value, null);
				}
				return VolatileEnlistmentState.classSyncObject;
			}
		}

		// Token: 0x060002BC RID: 700 RVA: 0x0000FC4C File Offset: 0x0000F04C
		internal override byte[] RecoveryInformation(InternalEnlistment enlistment)
		{
			throw TransactionException.CreateInvalidOperationException(SR.GetString("TraceSourceLtm"), SR.GetString("VolEnlistNoRecoveryInfo"), null, (enlistment == null) ? Guid.Empty : enlistment.DistributedTxId);
		}

		// Token: 0x040000AF RID: 175
		private static volatile VolatileEnlistmentActive _volatileEnlistmentActive;

		// Token: 0x040000B0 RID: 176
		private static volatile VolatileEnlistmentPreparing _volatileEnlistmentPreparing;

		// Token: 0x040000B1 RID: 177
		private static volatile VolatileEnlistmentPrepared _volatileEnlistmentPrepared;

		// Token: 0x040000B2 RID: 178
		private static volatile VolatileEnlistmentSPC _volatileEnlistmentSPC;

		// Token: 0x040000B3 RID: 179
		private static volatile VolatileEnlistmentPreparingAborting _volatileEnlistmentPreparingAborting;

		// Token: 0x040000B4 RID: 180
		private static volatile VolatileEnlistmentAborting _volatileEnlistmentAborting;

		// Token: 0x040000B5 RID: 181
		private static volatile VolatileEnlistmentCommitting _volatileEnlistmentCommitting;

		// Token: 0x040000B6 RID: 182
		private static volatile VolatileEnlistmentInDoubt _volatileEnlistmentInDoubt;

		// Token: 0x040000B7 RID: 183
		private static volatile VolatileEnlistmentEnded _volatileEnlistmentEnded;

		// Token: 0x040000B8 RID: 184
		private static volatile VolatileEnlistmentDone _volatileEnlistmentDone;

		// Token: 0x040000B9 RID: 185
		private static object classSyncObject;
	}
}
