using System;
using System.Runtime.Serialization;
using System.Threading;
using System.Transactions.Diagnostics;

namespace System.Transactions
{
	// Token: 0x02000017 RID: 23
	internal abstract class TransactionState
	{
		// Token: 0x1700001D RID: 29
		// (get) Token: 0x06000077 RID: 119 RVA: 0x00008168 File Offset: 0x00007568
		internal static TransactionStateActive _TransactionStateActive
		{
			get
			{
				if (TransactionState._transactionStateActive == null)
				{
					object obj = TransactionState.ClassSyncObject;
					lock (obj)
					{
						if (TransactionState._transactionStateActive == null)
						{
							TransactionStateActive transactionStateActive = new TransactionStateActive();
							TransactionState._transactionStateActive = transactionStateActive;
						}
					}
				}
				return TransactionState._transactionStateActive;
			}
		}

		// Token: 0x1700001E RID: 30
		// (get) Token: 0x06000078 RID: 120 RVA: 0x000081D4 File Offset: 0x000075D4
		internal static TransactionStateSubordinateActive _TransactionStateSubordinateActive
		{
			get
			{
				if (TransactionState._transactionStateSubordinateActive == null)
				{
					object obj = TransactionState.ClassSyncObject;
					lock (obj)
					{
						if (TransactionState._transactionStateSubordinateActive == null)
						{
							TransactionStateSubordinateActive transactionStateSubordinateActive = new TransactionStateSubordinateActive();
							TransactionState._transactionStateSubordinateActive = transactionStateSubordinateActive;
						}
					}
				}
				return TransactionState._transactionStateSubordinateActive;
			}
		}

		// Token: 0x1700001F RID: 31
		// (get) Token: 0x06000079 RID: 121 RVA: 0x00008240 File Offset: 0x00007640
		internal static TransactionStatePSPEOperation _TransactionStatePSPEOperation
		{
			get
			{
				if (TransactionState._transactionStatePSPEOperation == null)
				{
					object obj = TransactionState.ClassSyncObject;
					lock (obj)
					{
						if (TransactionState._transactionStatePSPEOperation == null)
						{
							TransactionStatePSPEOperation transactionStatePSPEOperation = new TransactionStatePSPEOperation();
							TransactionState._transactionStatePSPEOperation = transactionStatePSPEOperation;
						}
					}
				}
				return TransactionState._transactionStatePSPEOperation;
			}
		}

		// Token: 0x17000020 RID: 32
		// (get) Token: 0x0600007A RID: 122 RVA: 0x000082AC File Offset: 0x000076AC
		protected static TransactionStatePhase0 _TransactionStatePhase0
		{
			get
			{
				if (TransactionState._transactionStatePhase0 == null)
				{
					object obj = TransactionState.ClassSyncObject;
					lock (obj)
					{
						if (TransactionState._transactionStatePhase0 == null)
						{
							TransactionStatePhase0 transactionStatePhase = new TransactionStatePhase0();
							TransactionState._transactionStatePhase0 = transactionStatePhase;
						}
					}
				}
				return TransactionState._transactionStatePhase0;
			}
		}

		// Token: 0x17000021 RID: 33
		// (get) Token: 0x0600007B RID: 123 RVA: 0x00008318 File Offset: 0x00007718
		protected static TransactionStateVolatilePhase1 _TransactionStateVolatilePhase1
		{
			get
			{
				if (TransactionState._transactionStateVolatilePhase1 == null)
				{
					object obj = TransactionState.ClassSyncObject;
					lock (obj)
					{
						if (TransactionState._transactionStateVolatilePhase1 == null)
						{
							TransactionStateVolatilePhase1 transactionStateVolatilePhase = new TransactionStateVolatilePhase1();
							TransactionState._transactionStateVolatilePhase1 = transactionStateVolatilePhase;
						}
					}
				}
				return TransactionState._transactionStateVolatilePhase1;
			}
		}

		// Token: 0x17000022 RID: 34
		// (get) Token: 0x0600007C RID: 124 RVA: 0x00008384 File Offset: 0x00007784
		protected static TransactionStateVolatileSPC _TransactionStateVolatileSPC
		{
			get
			{
				if (TransactionState._transactionStateVolatileSPC == null)
				{
					object obj = TransactionState.ClassSyncObject;
					lock (obj)
					{
						if (TransactionState._transactionStateVolatileSPC == null)
						{
							TransactionStateVolatileSPC transactionStateVolatileSPC = new TransactionStateVolatileSPC();
							TransactionState._transactionStateVolatileSPC = transactionStateVolatileSPC;
						}
					}
				}
				return TransactionState._transactionStateVolatileSPC;
			}
		}

		// Token: 0x17000023 RID: 35
		// (get) Token: 0x0600007D RID: 125 RVA: 0x000083F0 File Offset: 0x000077F0
		protected static TransactionStateSPC _TransactionStateSPC
		{
			get
			{
				if (TransactionState._transactionStateSPC == null)
				{
					object obj = TransactionState.ClassSyncObject;
					lock (obj)
					{
						if (TransactionState._transactionStateSPC == null)
						{
							TransactionStateSPC transactionStateSPC = new TransactionStateSPC();
							TransactionState._transactionStateSPC = transactionStateSPC;
						}
					}
				}
				return TransactionState._transactionStateSPC;
			}
		}

		// Token: 0x17000024 RID: 36
		// (get) Token: 0x0600007E RID: 126 RVA: 0x0000845C File Offset: 0x0000785C
		protected static TransactionStateAborted _TransactionStateAborted
		{
			get
			{
				if (TransactionState._transactionStateAborted == null)
				{
					object obj = TransactionState.ClassSyncObject;
					lock (obj)
					{
						if (TransactionState._transactionStateAborted == null)
						{
							TransactionStateAborted transactionStateAborted = new TransactionStateAborted();
							TransactionState._transactionStateAborted = transactionStateAborted;
						}
					}
				}
				return TransactionState._transactionStateAborted;
			}
		}

		// Token: 0x17000025 RID: 37
		// (get) Token: 0x0600007F RID: 127 RVA: 0x000084C8 File Offset: 0x000078C8
		protected static TransactionStateCommitted _TransactionStateCommitted
		{
			get
			{
				if (TransactionState._transactionStateCommitted == null)
				{
					object obj = TransactionState.ClassSyncObject;
					lock (obj)
					{
						if (TransactionState._transactionStateCommitted == null)
						{
							TransactionStateCommitted transactionStateCommitted = new TransactionStateCommitted();
							TransactionState._transactionStateCommitted = transactionStateCommitted;
						}
					}
				}
				return TransactionState._transactionStateCommitted;
			}
		}

		// Token: 0x17000026 RID: 38
		// (get) Token: 0x06000080 RID: 128 RVA: 0x00008534 File Offset: 0x00007934
		protected static TransactionStateInDoubt _TransactionStateInDoubt
		{
			get
			{
				if (TransactionState._transactionStateInDoubt == null)
				{
					object obj = TransactionState.ClassSyncObject;
					lock (obj)
					{
						if (TransactionState._transactionStateInDoubt == null)
						{
							TransactionStateInDoubt transactionStateInDoubt = new TransactionStateInDoubt();
							TransactionState._transactionStateInDoubt = transactionStateInDoubt;
						}
					}
				}
				return TransactionState._transactionStateInDoubt;
			}
		}

		// Token: 0x17000027 RID: 39
		// (get) Token: 0x06000081 RID: 129 RVA: 0x000085A0 File Offset: 0x000079A0
		internal static TransactionStatePromoted _TransactionStatePromoted
		{
			get
			{
				if (TransactionState._transactionStatePromoted == null)
				{
					object obj = TransactionState.ClassSyncObject;
					lock (obj)
					{
						if (TransactionState._transactionStatePromoted == null)
						{
							TransactionStatePromoted transactionStatePromoted = new TransactionStatePromoted();
							TransactionState._transactionStatePromoted = transactionStatePromoted;
						}
					}
				}
				return TransactionState._transactionStatePromoted;
			}
		}

		// Token: 0x17000028 RID: 40
		// (get) Token: 0x06000082 RID: 130 RVA: 0x0000860C File Offset: 0x00007A0C
		internal static TransactionStateNonCommittablePromoted _TransactionStateNonCommittablePromoted
		{
			get
			{
				if (TransactionState._transactionStateNonCommittablePromoted == null)
				{
					object obj = TransactionState.ClassSyncObject;
					lock (obj)
					{
						if (TransactionState._transactionStateNonCommittablePromoted == null)
						{
							TransactionStateNonCommittablePromoted transactionStateNonCommittablePromoted = new TransactionStateNonCommittablePromoted();
							TransactionState._transactionStateNonCommittablePromoted = transactionStateNonCommittablePromoted;
						}
					}
				}
				return TransactionState._transactionStateNonCommittablePromoted;
			}
		}

		// Token: 0x17000029 RID: 41
		// (get) Token: 0x06000083 RID: 131 RVA: 0x00008678 File Offset: 0x00007A78
		protected static TransactionStatePromotedP0Wave _TransactionStatePromotedP0Wave
		{
			get
			{
				if (TransactionState._transactionStatePromotedP0Wave == null)
				{
					object obj = TransactionState.ClassSyncObject;
					lock (obj)
					{
						if (TransactionState._transactionStatePromotedP0Wave == null)
						{
							TransactionStatePromotedP0Wave transactionStatePromotedP0Wave = new TransactionStatePromotedP0Wave();
							TransactionState._transactionStatePromotedP0Wave = transactionStatePromotedP0Wave;
						}
					}
				}
				return TransactionState._transactionStatePromotedP0Wave;
			}
		}

		// Token: 0x1700002A RID: 42
		// (get) Token: 0x06000084 RID: 132 RVA: 0x000086E4 File Offset: 0x00007AE4
		protected static TransactionStatePromotedCommitting _TransactionStatePromotedCommitting
		{
			get
			{
				if (TransactionState._transactionStatePromotedCommitting == null)
				{
					object obj = TransactionState.ClassSyncObject;
					lock (obj)
					{
						if (TransactionState._transactionStatePromotedCommitting == null)
						{
							TransactionStatePromotedCommitting transactionStatePromotedCommitting = new TransactionStatePromotedCommitting();
							TransactionState._transactionStatePromotedCommitting = transactionStatePromotedCommitting;
						}
					}
				}
				return TransactionState._transactionStatePromotedCommitting;
			}
		}

		// Token: 0x1700002B RID: 43
		// (get) Token: 0x06000085 RID: 133 RVA: 0x00008750 File Offset: 0x00007B50
		protected static TransactionStatePromotedPhase0 _TransactionStatePromotedPhase0
		{
			get
			{
				if (TransactionState._transactionStatePromotedPhase0 == null)
				{
					object obj = TransactionState.ClassSyncObject;
					lock (obj)
					{
						if (TransactionState._transactionStatePromotedPhase0 == null)
						{
							TransactionStatePromotedPhase0 transactionStatePromotedPhase = new TransactionStatePromotedPhase0();
							TransactionState._transactionStatePromotedPhase0 = transactionStatePromotedPhase;
						}
					}
				}
				return TransactionState._transactionStatePromotedPhase0;
			}
		}

		// Token: 0x1700002C RID: 44
		// (get) Token: 0x06000086 RID: 134 RVA: 0x000087BC File Offset: 0x00007BBC
		protected static TransactionStatePromotedPhase1 _TransactionStatePromotedPhase1
		{
			get
			{
				if (TransactionState._transactionStatePromotedPhase1 == null)
				{
					object obj = TransactionState.ClassSyncObject;
					lock (obj)
					{
						if (TransactionState._transactionStatePromotedPhase1 == null)
						{
							TransactionStatePromotedPhase1 transactionStatePromotedPhase = new TransactionStatePromotedPhase1();
							TransactionState._transactionStatePromotedPhase1 = transactionStatePromotedPhase;
						}
					}
				}
				return TransactionState._transactionStatePromotedPhase1;
			}
		}

		// Token: 0x1700002D RID: 45
		// (get) Token: 0x06000087 RID: 135 RVA: 0x00008828 File Offset: 0x00007C28
		protected static TransactionStatePromotedP0Aborting _TransactionStatePromotedP0Aborting
		{
			get
			{
				if (TransactionState._transactionStatePromotedP0Aborting == null)
				{
					object obj = TransactionState.ClassSyncObject;
					lock (obj)
					{
						if (TransactionState._transactionStatePromotedP0Aborting == null)
						{
							TransactionStatePromotedP0Aborting transactionStatePromotedP0Aborting = new TransactionStatePromotedP0Aborting();
							TransactionState._transactionStatePromotedP0Aborting = transactionStatePromotedP0Aborting;
						}
					}
				}
				return TransactionState._transactionStatePromotedP0Aborting;
			}
		}

		// Token: 0x1700002E RID: 46
		// (get) Token: 0x06000088 RID: 136 RVA: 0x00008894 File Offset: 0x00007C94
		protected static TransactionStatePromotedP1Aborting _TransactionStatePromotedP1Aborting
		{
			get
			{
				if (TransactionState._transactionStatePromotedP1Aborting == null)
				{
					object obj = TransactionState.ClassSyncObject;
					lock (obj)
					{
						if (TransactionState._transactionStatePromotedP1Aborting == null)
						{
							TransactionStatePromotedP1Aborting transactionStatePromotedP1Aborting = new TransactionStatePromotedP1Aborting();
							TransactionState._transactionStatePromotedP1Aborting = transactionStatePromotedP1Aborting;
						}
					}
				}
				return TransactionState._transactionStatePromotedP1Aborting;
			}
		}

		// Token: 0x1700002F RID: 47
		// (get) Token: 0x06000089 RID: 137 RVA: 0x00008900 File Offset: 0x00007D00
		protected static TransactionStatePromotedAborted _TransactionStatePromotedAborted
		{
			get
			{
				if (TransactionState._transactionStatePromotedAborted == null)
				{
					object obj = TransactionState.ClassSyncObject;
					lock (obj)
					{
						if (TransactionState._transactionStatePromotedAborted == null)
						{
							TransactionStatePromotedAborted transactionStatePromotedAborted = new TransactionStatePromotedAborted();
							TransactionState._transactionStatePromotedAborted = transactionStatePromotedAborted;
						}
					}
				}
				return TransactionState._transactionStatePromotedAborted;
			}
		}

		// Token: 0x17000030 RID: 48
		// (get) Token: 0x0600008A RID: 138 RVA: 0x0000896C File Offset: 0x00007D6C
		protected static TransactionStatePromotedCommitted _TransactionStatePromotedCommitted
		{
			get
			{
				if (TransactionState._transactionStatePromotedCommitted == null)
				{
					object obj = TransactionState.ClassSyncObject;
					lock (obj)
					{
						if (TransactionState._transactionStatePromotedCommitted == null)
						{
							TransactionStatePromotedCommitted transactionStatePromotedCommitted = new TransactionStatePromotedCommitted();
							TransactionState._transactionStatePromotedCommitted = transactionStatePromotedCommitted;
						}
					}
				}
				return TransactionState._transactionStatePromotedCommitted;
			}
		}

		// Token: 0x17000031 RID: 49
		// (get) Token: 0x0600008B RID: 139 RVA: 0x000089D8 File Offset: 0x00007DD8
		protected static TransactionStatePromotedIndoubt _TransactionStatePromotedIndoubt
		{
			get
			{
				if (TransactionState._transactionStatePromotedIndoubt == null)
				{
					object obj = TransactionState.ClassSyncObject;
					lock (obj)
					{
						if (TransactionState._transactionStatePromotedIndoubt == null)
						{
							TransactionStatePromotedIndoubt transactionStatePromotedIndoubt = new TransactionStatePromotedIndoubt();
							TransactionState._transactionStatePromotedIndoubt = transactionStatePromotedIndoubt;
						}
					}
				}
				return TransactionState._transactionStatePromotedIndoubt;
			}
		}

		// Token: 0x17000032 RID: 50
		// (get) Token: 0x0600008C RID: 140 RVA: 0x00008A44 File Offset: 0x00007E44
		protected static TransactionStateDelegated _TransactionStateDelegated
		{
			get
			{
				if (TransactionState._transactionStateDelegated == null)
				{
					object obj = TransactionState.ClassSyncObject;
					lock (obj)
					{
						if (TransactionState._transactionStateDelegated == null)
						{
							TransactionStateDelegated transactionStateDelegated = new TransactionStateDelegated();
							TransactionState._transactionStateDelegated = transactionStateDelegated;
						}
					}
				}
				return TransactionState._transactionStateDelegated;
			}
		}

		// Token: 0x17000033 RID: 51
		// (get) Token: 0x0600008D RID: 141 RVA: 0x00008AB0 File Offset: 0x00007EB0
		internal static TransactionStateDelegatedSubordinate _TransactionStateDelegatedSubordinate
		{
			get
			{
				if (TransactionState._transactionStateDelegatedSubordinate == null)
				{
					object obj = TransactionState.ClassSyncObject;
					lock (obj)
					{
						if (TransactionState._transactionStateDelegatedSubordinate == null)
						{
							TransactionStateDelegatedSubordinate transactionStateDelegatedSubordinate = new TransactionStateDelegatedSubordinate();
							TransactionState._transactionStateDelegatedSubordinate = transactionStateDelegatedSubordinate;
						}
					}
				}
				return TransactionState._transactionStateDelegatedSubordinate;
			}
		}

		// Token: 0x17000034 RID: 52
		// (get) Token: 0x0600008E RID: 142 RVA: 0x00008B1C File Offset: 0x00007F1C
		protected static TransactionStateDelegatedP0Wave _TransactionStateDelegatedP0Wave
		{
			get
			{
				if (TransactionState._transactionStateDelegatedP0Wave == null)
				{
					object obj = TransactionState.ClassSyncObject;
					lock (obj)
					{
						if (TransactionState._transactionStateDelegatedP0Wave == null)
						{
							TransactionStateDelegatedP0Wave transactionStateDelegatedP0Wave = new TransactionStateDelegatedP0Wave();
							TransactionState._transactionStateDelegatedP0Wave = transactionStateDelegatedP0Wave;
						}
					}
				}
				return TransactionState._transactionStateDelegatedP0Wave;
			}
		}

		// Token: 0x17000035 RID: 53
		// (get) Token: 0x0600008F RID: 143 RVA: 0x00008B88 File Offset: 0x00007F88
		protected static TransactionStateDelegatedCommitting _TransactionStateDelegatedCommitting
		{
			get
			{
				if (TransactionState._transactionStateDelegatedCommitting == null)
				{
					object obj = TransactionState.ClassSyncObject;
					lock (obj)
					{
						if (TransactionState._transactionStateDelegatedCommitting == null)
						{
							TransactionStateDelegatedCommitting transactionStateDelegatedCommitting = new TransactionStateDelegatedCommitting();
							TransactionState._transactionStateDelegatedCommitting = transactionStateDelegatedCommitting;
						}
					}
				}
				return TransactionState._transactionStateDelegatedCommitting;
			}
		}

		// Token: 0x17000036 RID: 54
		// (get) Token: 0x06000090 RID: 144 RVA: 0x00008BF4 File Offset: 0x00007FF4
		protected static TransactionStateDelegatedAborting _TransactionStateDelegatedAborting
		{
			get
			{
				if (TransactionState._transactionStateDelegatedAborting == null)
				{
					object obj = TransactionState.ClassSyncObject;
					lock (obj)
					{
						if (TransactionState._transactionStateDelegatedAborting == null)
						{
							TransactionStateDelegatedAborting transactionStateDelegatedAborting = new TransactionStateDelegatedAborting();
							TransactionState._transactionStateDelegatedAborting = transactionStateDelegatedAborting;
						}
					}
				}
				return TransactionState._transactionStateDelegatedAborting;
			}
		}

		// Token: 0x17000037 RID: 55
		// (get) Token: 0x06000091 RID: 145 RVA: 0x00008C60 File Offset: 0x00008060
		protected static TransactionStateDelegatedNonMSDTC _TransactionStateDelegatedNonMSDTC
		{
			get
			{
				if (TransactionState._transactionStateDelegatedNonMSDTC == null)
				{
					object obj = TransactionState.ClassSyncObject;
					lock (obj)
					{
						if (TransactionState._transactionStateDelegatedNonMSDTC == null)
						{
							TransactionStateDelegatedNonMSDTC transactionStateDelegatedNonMSDTC = new TransactionStateDelegatedNonMSDTC();
							TransactionState._transactionStateDelegatedNonMSDTC = transactionStateDelegatedNonMSDTC;
						}
					}
				}
				return TransactionState._transactionStateDelegatedNonMSDTC;
			}
		}

		// Token: 0x17000038 RID: 56
		// (get) Token: 0x06000092 RID: 146 RVA: 0x00008CCC File Offset: 0x000080CC
		protected static TransactionStatePromotedNonMSDTCPhase0 _TransactionStatePromotedNonMSDTCPhase0
		{
			get
			{
				if (TransactionState._transactionStatePromotedNonMSDTCPhase0 == null)
				{
					object obj = TransactionState.ClassSyncObject;
					lock (obj)
					{
						if (TransactionState._transactionStatePromotedNonMSDTCPhase0 == null)
						{
							TransactionStatePromotedNonMSDTCPhase0 transactionStatePromotedNonMSDTCPhase = new TransactionStatePromotedNonMSDTCPhase0();
							TransactionState._transactionStatePromotedNonMSDTCPhase0 = transactionStatePromotedNonMSDTCPhase;
						}
					}
				}
				return TransactionState._transactionStatePromotedNonMSDTCPhase0;
			}
		}

		// Token: 0x17000039 RID: 57
		// (get) Token: 0x06000093 RID: 147 RVA: 0x00008D38 File Offset: 0x00008138
		protected static TransactionStatePromotedNonMSDTCVolatilePhase1 _TransactionStatePromotedNonMSDTCVolatilePhase1
		{
			get
			{
				if (TransactionState._transactionStatePromotedNonMSDTCVolatilePhase1 == null)
				{
					object obj = TransactionState.ClassSyncObject;
					lock (obj)
					{
						if (TransactionState._transactionStatePromotedNonMSDTCVolatilePhase1 == null)
						{
							TransactionStatePromotedNonMSDTCVolatilePhase1 transactionStatePromotedNonMSDTCVolatilePhase = new TransactionStatePromotedNonMSDTCVolatilePhase1();
							TransactionState._transactionStatePromotedNonMSDTCVolatilePhase1 = transactionStatePromotedNonMSDTCVolatilePhase;
						}
					}
				}
				return TransactionState._transactionStatePromotedNonMSDTCVolatilePhase1;
			}
		}

		// Token: 0x1700003A RID: 58
		// (get) Token: 0x06000094 RID: 148 RVA: 0x00008DA4 File Offset: 0x000081A4
		protected static TransactionStatePromotedNonMSDTCSinglePhaseCommit _TransactionStatePromotedNonMSDTCSinglePhaseCommit
		{
			get
			{
				if (TransactionState._transactionStatePromotedNonMSDTCSinglePhaseCommit == null)
				{
					object obj = TransactionState.ClassSyncObject;
					lock (obj)
					{
						if (TransactionState._transactionStatePromotedNonMSDTCSinglePhaseCommit == null)
						{
							TransactionStatePromotedNonMSDTCSinglePhaseCommit transactionStatePromotedNonMSDTCSinglePhaseCommit = new TransactionStatePromotedNonMSDTCSinglePhaseCommit();
							TransactionState._transactionStatePromotedNonMSDTCSinglePhaseCommit = transactionStatePromotedNonMSDTCSinglePhaseCommit;
						}
					}
				}
				return TransactionState._transactionStatePromotedNonMSDTCSinglePhaseCommit;
			}
		}

		// Token: 0x1700003B RID: 59
		// (get) Token: 0x06000095 RID: 149 RVA: 0x00008E10 File Offset: 0x00008210
		protected static TransactionStatePromotedNonMSDTCAborted _TransactionStatePromotedNonMSDTCAborted
		{
			get
			{
				if (TransactionState._transactionStatePromotedNonMSDTCAborted == null)
				{
					object obj = TransactionState.ClassSyncObject;
					lock (obj)
					{
						if (TransactionState._transactionStatePromotedNonMSDTCAborted == null)
						{
							TransactionStatePromotedNonMSDTCAborted transactionStatePromotedNonMSDTCAborted = new TransactionStatePromotedNonMSDTCAborted();
							TransactionState._transactionStatePromotedNonMSDTCAborted = transactionStatePromotedNonMSDTCAborted;
						}
					}
				}
				return TransactionState._transactionStatePromotedNonMSDTCAborted;
			}
		}

		// Token: 0x1700003C RID: 60
		// (get) Token: 0x06000096 RID: 150 RVA: 0x00008E7C File Offset: 0x0000827C
		protected static TransactionStatePromotedNonMSDTCCommitted _TransactionStatePromotedNonMSDTCCommitted
		{
			get
			{
				if (TransactionState._transactionStatePromotedNonMSDTCCommitted == null)
				{
					object obj = TransactionState.ClassSyncObject;
					lock (obj)
					{
						if (TransactionState._transactionStatePromotedNonMSDTCCommitted == null)
						{
							TransactionStatePromotedNonMSDTCCommitted transactionStatePromotedNonMSDTCCommitted = new TransactionStatePromotedNonMSDTCCommitted();
							TransactionState._transactionStatePromotedNonMSDTCCommitted = transactionStatePromotedNonMSDTCCommitted;
						}
					}
				}
				return TransactionState._transactionStatePromotedNonMSDTCCommitted;
			}
		}

		// Token: 0x1700003D RID: 61
		// (get) Token: 0x06000097 RID: 151 RVA: 0x00008EE8 File Offset: 0x000082E8
		protected static TransactionStatePromotedNonMSDTCIndoubt _TransactionStatePromotedNonMSDTCIndoubt
		{
			get
			{
				if (TransactionState._transactionStatePromotedNonMSDTCIndoubt == null)
				{
					object obj = TransactionState.ClassSyncObject;
					lock (obj)
					{
						if (TransactionState._transactionStatePromotedNonMSDTCIndoubt == null)
						{
							TransactionStatePromotedNonMSDTCIndoubt transactionStatePromotedNonMSDTCIndoubt = new TransactionStatePromotedNonMSDTCIndoubt();
							TransactionState._transactionStatePromotedNonMSDTCIndoubt = transactionStatePromotedNonMSDTCIndoubt;
						}
					}
				}
				return TransactionState._transactionStatePromotedNonMSDTCIndoubt;
			}
		}

		// Token: 0x1700003E RID: 62
		// (get) Token: 0x06000098 RID: 152 RVA: 0x00008F54 File Offset: 0x00008354
		internal static object ClassSyncObject
		{
			get
			{
				if (TransactionState.classSyncObject == null)
				{
					object value = new object();
					Interlocked.CompareExchange(ref TransactionState.classSyncObject, value, null);
				}
				return TransactionState.classSyncObject;
			}
		}

		// Token: 0x06000099 RID: 153 RVA: 0x00008F80 File Offset: 0x00008380
		internal void CommonEnterState(InternalTransaction tx)
		{
			tx.State = this;
		}

		// Token: 0x0600009A RID: 154
		internal abstract void EnterState(InternalTransaction tx);

		// Token: 0x0600009B RID: 155 RVA: 0x00008F94 File Offset: 0x00008394
		internal virtual void BeginCommit(InternalTransaction tx, bool asyncCommit, AsyncCallback asyncCallback, object asyncState)
		{
			throw TransactionException.CreateTransactionStateException(SR.GetString("TraceSourceLtm"), tx.innerException, tx.DistributedTxId);
		}

		// Token: 0x0600009C RID: 156 RVA: 0x00008FBC File Offset: 0x000083BC
		internal virtual void EndCommit(InternalTransaction tx)
		{
			throw TransactionException.CreateTransactionStateException(SR.GetString("TraceSourceLtm"), tx.innerException, tx.DistributedTxId);
		}

		// Token: 0x0600009D RID: 157 RVA: 0x00008FE4 File Offset: 0x000083E4
		internal virtual void Rollback(InternalTransaction tx, Exception e)
		{
			throw TransactionException.CreateTransactionStateException(SR.GetString("TraceSourceLtm"), tx.innerException, tx.DistributedTxId);
		}

		// Token: 0x0600009E RID: 158 RVA: 0x0000900C File Offset: 0x0000840C
		internal virtual Enlistment EnlistDurable(InternalTransaction tx, Guid resourceManagerIdentifier, IEnlistmentNotification enlistmentNotification, EnlistmentOptions enlistmentOptions, Transaction atomicTransaction)
		{
			throw TransactionException.CreateTransactionStateException(SR.GetString("TraceSourceLtm"), tx.innerException, tx.DistributedTxId);
		}

		// Token: 0x0600009F RID: 159 RVA: 0x00009034 File Offset: 0x00008434
		internal virtual Enlistment EnlistDurable(InternalTransaction tx, Guid resourceManagerIdentifier, ISinglePhaseNotification enlistmentNotification, EnlistmentOptions enlistmentOptions, Transaction atomicTransaction)
		{
			throw TransactionException.CreateTransactionStateException(SR.GetString("TraceSourceLtm"), tx.innerException, tx.DistributedTxId);
		}

		// Token: 0x060000A0 RID: 160 RVA: 0x0000905C File Offset: 0x0000845C
		internal virtual Enlistment EnlistVolatile(InternalTransaction tx, IEnlistmentNotification enlistmentNotification, EnlistmentOptions enlistmentOptions, Transaction atomicTransaction)
		{
			throw TransactionException.CreateTransactionStateException(SR.GetString("TraceSourceLtm"), tx.innerException, tx.DistributedTxId);
		}

		// Token: 0x060000A1 RID: 161 RVA: 0x00009084 File Offset: 0x00008484
		internal virtual Enlistment EnlistVolatile(InternalTransaction tx, ISinglePhaseNotification enlistmentNotification, EnlistmentOptions enlistmentOptions, Transaction atomicTransaction)
		{
			throw TransactionException.CreateTransactionStateException(SR.GetString("TraceSourceLtm"), tx.innerException, tx.DistributedTxId);
		}

		// Token: 0x060000A2 RID: 162 RVA: 0x000090AC File Offset: 0x000084AC
		internal virtual void CheckForFinishedTransaction(InternalTransaction tx)
		{
		}

		// Token: 0x060000A3 RID: 163 RVA: 0x000090BC File Offset: 0x000084BC
		internal virtual Guid get_Identifier(InternalTransaction tx)
		{
			return Guid.Empty;
		}

		// Token: 0x060000A4 RID: 164
		internal abstract TransactionStatus get_Status(InternalTransaction tx);

		// Token: 0x060000A5 RID: 165 RVA: 0x000090D0 File Offset: 0x000084D0
		internal virtual void AddOutcomeRegistrant(InternalTransaction tx, TransactionCompletedEventHandler transactionCompletedDelegate)
		{
			throw TransactionException.CreateTransactionStateException(SR.GetString("TraceSourceLtm"), tx.innerException, tx.DistributedTxId);
		}

		// Token: 0x060000A6 RID: 166 RVA: 0x000090F8 File Offset: 0x000084F8
		internal virtual void GetObjectData(InternalTransaction tx, SerializationInfo serializationInfo, StreamingContext context)
		{
			throw TransactionException.CreateTransactionStateException(SR.GetString("TraceSourceLtm"), tx.innerException, tx.DistributedTxId);
		}

		// Token: 0x060000A7 RID: 167 RVA: 0x00009120 File Offset: 0x00008520
		internal virtual bool EnlistPromotableSinglePhase(InternalTransaction tx, IPromotableSinglePhaseNotification promotableSinglePhaseNotification, Transaction atomicTransaction, Guid promoterType)
		{
			throw TransactionException.CreateTransactionStateException(SR.GetString("TraceSourceLtm"), tx.innerException, tx.DistributedTxId);
		}

		// Token: 0x060000A8 RID: 168 RVA: 0x00009148 File Offset: 0x00008548
		internal virtual void CompleteBlockingClone(InternalTransaction tx)
		{
		}

		// Token: 0x060000A9 RID: 169 RVA: 0x00009158 File Offset: 0x00008558
		internal virtual void CompleteAbortingClone(InternalTransaction tx)
		{
		}

		// Token: 0x060000AA RID: 170 RVA: 0x00009168 File Offset: 0x00008568
		internal virtual void CreateBlockingClone(InternalTransaction tx)
		{
			throw TransactionException.CreateTransactionStateException(SR.GetString("TraceSourceLtm"), tx.innerException, tx.DistributedTxId);
		}

		// Token: 0x060000AB RID: 171 RVA: 0x00009190 File Offset: 0x00008590
		internal virtual void CreateAbortingClone(InternalTransaction tx)
		{
			throw TransactionException.CreateTransactionStateException(SR.GetString("TraceSourceLtm"), tx.innerException, tx.DistributedTxId);
		}

		// Token: 0x060000AC RID: 172 RVA: 0x000091B8 File Offset: 0x000085B8
		internal virtual void ChangeStateTransactionAborted(InternalTransaction tx, Exception e)
		{
			if (DiagnosticTrace.Error)
			{
				InvalidOperationExceptionTraceRecord.Trace(SR.GetString("TraceSourceLtm"), "");
			}
			throw new InvalidOperationException();
		}

		// Token: 0x060000AD RID: 173 RVA: 0x000091E8 File Offset: 0x000085E8
		internal virtual void ChangeStateTransactionCommitted(InternalTransaction tx)
		{
			if (DiagnosticTrace.Error)
			{
				InvalidOperationExceptionTraceRecord.Trace(SR.GetString("TraceSourceLtm"), "");
			}
			throw new InvalidOperationException();
		}

		// Token: 0x060000AE RID: 174 RVA: 0x00009218 File Offset: 0x00008618
		internal virtual void InDoubtFromEnlistment(InternalTransaction tx)
		{
			if (DiagnosticTrace.Error)
			{
				InvalidOperationExceptionTraceRecord.Trace(SR.GetString("TraceSourceLtm"), "");
			}
			throw new InvalidOperationException();
		}

		// Token: 0x060000AF RID: 175 RVA: 0x00009248 File Offset: 0x00008648
		internal virtual void ChangeStatePromotedAborted(InternalTransaction tx)
		{
			if (DiagnosticTrace.Error)
			{
				InvalidOperationExceptionTraceRecord.Trace(SR.GetString("TraceSourceLtm"), "");
			}
			throw new InvalidOperationException();
		}

		// Token: 0x060000B0 RID: 176 RVA: 0x00009278 File Offset: 0x00008678
		internal virtual void ChangeStatePromotedCommitted(InternalTransaction tx)
		{
			if (DiagnosticTrace.Error)
			{
				InvalidOperationExceptionTraceRecord.Trace(SR.GetString("TraceSourceLtm"), "");
			}
			throw new InvalidOperationException();
		}

		// Token: 0x060000B1 RID: 177 RVA: 0x000092A8 File Offset: 0x000086A8
		internal virtual void InDoubtFromDtc(InternalTransaction tx)
		{
			if (DiagnosticTrace.Error)
			{
				InvalidOperationExceptionTraceRecord.Trace(SR.GetString("TraceSourceLtm"), "");
			}
			throw new InvalidOperationException();
		}

		// Token: 0x060000B2 RID: 178 RVA: 0x000092D8 File Offset: 0x000086D8
		internal virtual void ChangeStatePromotedPhase0(InternalTransaction tx)
		{
			if (DiagnosticTrace.Error)
			{
				InvalidOperationExceptionTraceRecord.Trace(SR.GetString("TraceSourceLtm"), "");
			}
			throw new InvalidOperationException();
		}

		// Token: 0x060000B3 RID: 179 RVA: 0x00009308 File Offset: 0x00008708
		internal virtual void ChangeStatePromotedPhase1(InternalTransaction tx)
		{
			if (DiagnosticTrace.Error)
			{
				InvalidOperationExceptionTraceRecord.Trace(SR.GetString("TraceSourceLtm"), "");
			}
			throw new InvalidOperationException();
		}

		// Token: 0x060000B4 RID: 180 RVA: 0x00009338 File Offset: 0x00008738
		internal virtual void ChangeStateAbortedDuringPromotion(InternalTransaction tx)
		{
			if (DiagnosticTrace.Error)
			{
				InvalidOperationExceptionTraceRecord.Trace(SR.GetString("TraceSourceLtm"), "");
			}
			throw new InvalidOperationException();
		}

		// Token: 0x060000B5 RID: 181 RVA: 0x00009368 File Offset: 0x00008768
		internal virtual void Timeout(InternalTransaction tx)
		{
		}

		// Token: 0x060000B6 RID: 182 RVA: 0x00009378 File Offset: 0x00008778
		internal virtual void Phase0VolatilePrepareDone(InternalTransaction tx)
		{
			throw TransactionException.CreateTransactionStateException(SR.GetString("TraceSourceLtm"), tx.innerException, tx.DistributedTxId);
		}

		// Token: 0x060000B7 RID: 183 RVA: 0x000093A0 File Offset: 0x000087A0
		internal virtual void Phase1VolatilePrepareDone(InternalTransaction tx)
		{
			throw TransactionException.CreateTransactionStateException(SR.GetString("TraceSourceLtm"), tx.innerException, tx.DistributedTxId);
		}

		// Token: 0x060000B8 RID: 184 RVA: 0x000093C8 File Offset: 0x000087C8
		internal virtual void RestartCommitIfNeeded(InternalTransaction tx)
		{
			if (DiagnosticTrace.Error)
			{
				InvalidOperationExceptionTraceRecord.Trace(SR.GetString("TraceSourceLtm"), "");
			}
			throw new InvalidOperationException();
		}

		// Token: 0x060000B9 RID: 185 RVA: 0x000093F8 File Offset: 0x000087F8
		internal virtual bool ContinuePhase0Prepares()
		{
			return false;
		}

		// Token: 0x060000BA RID: 186 RVA: 0x00009408 File Offset: 0x00008808
		internal virtual bool ContinuePhase1Prepares()
		{
			return false;
		}

		// Token: 0x060000BB RID: 187 RVA: 0x00009418 File Offset: 0x00008818
		internal virtual void Promote(InternalTransaction tx)
		{
			throw TransactionException.CreateTransactionStateException(SR.GetString("TraceSourceLtm"), tx.innerException, tx.DistributedTxId);
		}

		// Token: 0x060000BC RID: 188 RVA: 0x00009440 File Offset: 0x00008840
		internal virtual byte[] PromotedToken(InternalTransaction tx)
		{
			throw TransactionException.CreateTransactionStateException(SR.GetString("TraceSourceLtm"), tx.innerException, tx.DistributedTxId);
		}

		// Token: 0x060000BD RID: 189 RVA: 0x00009468 File Offset: 0x00008868
		internal virtual Enlistment PromoteAndEnlistDurable(InternalTransaction tx, Guid resourceManagerIdentifier, IPromotableSinglePhaseNotification promotableNotification, ISinglePhaseNotification enlistmentNotification, EnlistmentOptions enlistmentOptions, Transaction atomicTransaction)
		{
			throw TransactionException.CreateTransactionStateException(SR.GetString("TraceSourceLtm"), tx.innerException, tx.DistributedTxId);
		}

		// Token: 0x060000BE RID: 190 RVA: 0x00009490 File Offset: 0x00008890
		internal virtual void SetDistributedTransactionId(InternalTransaction tx, IPromotableSinglePhaseNotification promotableNotification, Guid distributedTransactionIdentifier)
		{
			throw TransactionException.CreateTransactionStateException(SR.GetString("TraceSourceLtm"), tx.innerException, tx.DistributedTxId);
		}

		// Token: 0x060000BF RID: 191 RVA: 0x000094B8 File Offset: 0x000088B8
		internal virtual void DisposeRoot(InternalTransaction tx)
		{
		}

		// Token: 0x060000C0 RID: 192 RVA: 0x000094C8 File Offset: 0x000088C8
		internal virtual bool IsCompleted(InternalTransaction tx)
		{
			tx.needPulse = true;
			return false;
		}

		// Token: 0x060000C1 RID: 193 RVA: 0x000094E0 File Offset: 0x000088E0
		protected void AddVolatileEnlistment(ref VolatileEnlistmentSet enlistments, Enlistment enlistment)
		{
			if (enlistments.volatileEnlistmentCount == enlistments.volatileEnlistmentSize)
			{
				InternalEnlistment[] array = new InternalEnlistment[enlistments.volatileEnlistmentSize + 8];
				if (enlistments.volatileEnlistmentSize > 0)
				{
					Array.Copy(enlistments.volatileEnlistments, array, enlistments.volatileEnlistmentSize);
				}
				enlistments.volatileEnlistmentSize += 8;
				enlistments.volatileEnlistments = array;
			}
			enlistments.volatileEnlistments[enlistments.volatileEnlistmentCount] = enlistment.InternalEnlistment;
			enlistments.volatileEnlistmentCount++;
			VolatileEnlistmentState._VolatileEnlistmentActive.EnterState(enlistments.volatileEnlistments[enlistments.volatileEnlistmentCount - 1]);
		}

		// Token: 0x04000070 RID: 112
		private static volatile TransactionStateActive _transactionStateActive;

		// Token: 0x04000071 RID: 113
		private static volatile TransactionStateSubordinateActive _transactionStateSubordinateActive;

		// Token: 0x04000072 RID: 114
		private static volatile TransactionStatePhase0 _transactionStatePhase0;

		// Token: 0x04000073 RID: 115
		private static volatile TransactionStateVolatilePhase1 _transactionStateVolatilePhase1;

		// Token: 0x04000074 RID: 116
		private static volatile TransactionStateVolatileSPC _transactionStateVolatileSPC;

		// Token: 0x04000075 RID: 117
		private static volatile TransactionStateSPC _transactionStateSPC;

		// Token: 0x04000076 RID: 118
		private static volatile TransactionStateAborted _transactionStateAborted;

		// Token: 0x04000077 RID: 119
		private static volatile TransactionStateCommitted _transactionStateCommitted;

		// Token: 0x04000078 RID: 120
		private static volatile TransactionStateInDoubt _transactionStateInDoubt;

		// Token: 0x04000079 RID: 121
		private static volatile TransactionStatePromoted _transactionStatePromoted;

		// Token: 0x0400007A RID: 122
		private static volatile TransactionStateNonCommittablePromoted _transactionStateNonCommittablePromoted;

		// Token: 0x0400007B RID: 123
		private static volatile TransactionStatePromotedP0Wave _transactionStatePromotedP0Wave;

		// Token: 0x0400007C RID: 124
		private static volatile TransactionStatePromotedCommitting _transactionStatePromotedCommitting;

		// Token: 0x0400007D RID: 125
		private static volatile TransactionStatePromotedPhase0 _transactionStatePromotedPhase0;

		// Token: 0x0400007E RID: 126
		private static volatile TransactionStatePromotedPhase1 _transactionStatePromotedPhase1;

		// Token: 0x0400007F RID: 127
		private static volatile TransactionStatePromotedP0Aborting _transactionStatePromotedP0Aborting;

		// Token: 0x04000080 RID: 128
		private static volatile TransactionStatePromotedP1Aborting _transactionStatePromotedP1Aborting;

		// Token: 0x04000081 RID: 129
		private static volatile TransactionStatePromotedAborted _transactionStatePromotedAborted;

		// Token: 0x04000082 RID: 130
		private static volatile TransactionStatePromotedCommitted _transactionStatePromotedCommitted;

		// Token: 0x04000083 RID: 131
		private static volatile TransactionStatePromotedIndoubt _transactionStatePromotedIndoubt;

		// Token: 0x04000084 RID: 132
		private static volatile TransactionStateDelegated _transactionStateDelegated;

		// Token: 0x04000085 RID: 133
		private static volatile TransactionStateDelegatedSubordinate _transactionStateDelegatedSubordinate;

		// Token: 0x04000086 RID: 134
		private static volatile TransactionStateDelegatedP0Wave _transactionStateDelegatedP0Wave;

		// Token: 0x04000087 RID: 135
		private static volatile TransactionStateDelegatedCommitting _transactionStateDelegatedCommitting;

		// Token: 0x04000088 RID: 136
		private static volatile TransactionStateDelegatedAborting _transactionStateDelegatedAborting;

		// Token: 0x04000089 RID: 137
		private static volatile TransactionStatePSPEOperation _transactionStatePSPEOperation;

		// Token: 0x0400008A RID: 138
		private static volatile TransactionStateDelegatedNonMSDTC _transactionStateDelegatedNonMSDTC;

		// Token: 0x0400008B RID: 139
		private static volatile TransactionStatePromotedNonMSDTCPhase0 _transactionStatePromotedNonMSDTCPhase0;

		// Token: 0x0400008C RID: 140
		private static volatile TransactionStatePromotedNonMSDTCVolatilePhase1 _transactionStatePromotedNonMSDTCVolatilePhase1;

		// Token: 0x0400008D RID: 141
		private static volatile TransactionStatePromotedNonMSDTCSinglePhaseCommit _transactionStatePromotedNonMSDTCSinglePhaseCommit;

		// Token: 0x0400008E RID: 142
		private static volatile TransactionStatePromotedNonMSDTCAborted _transactionStatePromotedNonMSDTCAborted;

		// Token: 0x0400008F RID: 143
		private static volatile TransactionStatePromotedNonMSDTCCommitted _transactionStatePromotedNonMSDTCCommitted;

		// Token: 0x04000090 RID: 144
		private static volatile TransactionStatePromotedNonMSDTCIndoubt _transactionStatePromotedNonMSDTCIndoubt;

		// Token: 0x04000091 RID: 145
		private static object classSyncObject;
	}
}
