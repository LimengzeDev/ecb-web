using System;
using System.Runtime.CompilerServices;
using System.Threading;

namespace System.Net
{
	// Token: 0x0200010A RID: 266
	[FriendAccessAllowed]
	internal class RtcState
	{
		// Token: 0x1700026B RID: 619
		// (get) Token: 0x06000ABC RID: 2748 RVA: 0x0003BC0A File Offset: 0x00039E0A
		internal bool IsAborted
		{
			get
			{
				return this.isAborted != 0;
			}
		}

		// Token: 0x06000ABD RID: 2749 RVA: 0x0003BC15 File Offset: 0x00039E15
		internal RtcState()
		{
			this.connectComplete = new ManualResetEvent(false);
			this.flushComplete = new ManualResetEvent(false);
		}

		// Token: 0x06000ABE RID: 2750 RVA: 0x0003BC35 File Offset: 0x00039E35
		internal void Abort()
		{
			Interlocked.Exchange(ref this.isAborted, 1);
			this.connectComplete.Set();
			this.flushComplete.Set();
		}

		// Token: 0x06000ABF RID: 2751 RVA: 0x0003BC5C File Offset: 0x00039E5C
		internal bool IsEnabled()
		{
			RtcState.ControlChannelTriggerStatus controlChannelTriggerStatus = (RtcState.ControlChannelTriggerStatus)BitConverter.ToInt32(this.outputData, 0);
			return this.result == 0 && (controlChannelTriggerStatus == RtcState.ControlChannelTriggerStatus.SoftwareSlotAllocated || controlChannelTriggerStatus == RtcState.ControlChannelTriggerStatus.HardwareSlotAllocated);
		}

		// Token: 0x04000F2F RID: 3887
		internal byte[] inputData;

		// Token: 0x04000F30 RID: 3888
		internal byte[] outputData;

		// Token: 0x04000F31 RID: 3889
		internal ManualResetEvent connectComplete;

		// Token: 0x04000F32 RID: 3890
		internal ManualResetEvent flushComplete;

		// Token: 0x04000F33 RID: 3891
		internal int result;

		// Token: 0x04000F34 RID: 3892
		private int isAborted;

		// Token: 0x02000707 RID: 1799
		[FriendAccessAllowed]
		internal enum ControlChannelTriggerStatus
		{
			// Token: 0x040030CA RID: 12490
			Invalid,
			// Token: 0x040030CB RID: 12491
			SoftwareSlotAllocated,
			// Token: 0x040030CC RID: 12492
			HardwareSlotAllocated,
			// Token: 0x040030CD RID: 12493
			PolicyError,
			// Token: 0x040030CE RID: 12494
			SystemError,
			// Token: 0x040030CF RID: 12495
			TransportDisconnected,
			// Token: 0x040030D0 RID: 12496
			ServiceUnavailable
		}
	}
}
