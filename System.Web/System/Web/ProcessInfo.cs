using System;

namespace System.Web
{
	// Token: 0x020000EA RID: 234
	public class ProcessInfo
	{
		// Token: 0x170004F9 RID: 1273
		// (get) Token: 0x06000E5F RID: 3679 RVA: 0x00028DF4 File Offset: 0x00026FF4
		public DateTime StartTime
		{
			get
			{
				return this._StartTime;
			}
		}

		// Token: 0x170004FA RID: 1274
		// (get) Token: 0x06000E60 RID: 3680 RVA: 0x00028DFC File Offset: 0x00026FFC
		public TimeSpan Age
		{
			get
			{
				return this._Age;
			}
		}

		// Token: 0x170004FB RID: 1275
		// (get) Token: 0x06000E61 RID: 3681 RVA: 0x00028E04 File Offset: 0x00027004
		public int ProcessID
		{
			get
			{
				return this._ProcessID;
			}
		}

		// Token: 0x170004FC RID: 1276
		// (get) Token: 0x06000E62 RID: 3682 RVA: 0x00028E0C File Offset: 0x0002700C
		public int RequestCount
		{
			get
			{
				return this._RequestCount;
			}
		}

		// Token: 0x170004FD RID: 1277
		// (get) Token: 0x06000E63 RID: 3683 RVA: 0x00028E14 File Offset: 0x00027014
		public ProcessStatus Status
		{
			get
			{
				return this._Status;
			}
		}

		// Token: 0x170004FE RID: 1278
		// (get) Token: 0x06000E64 RID: 3684 RVA: 0x00028E1C File Offset: 0x0002701C
		public ProcessShutdownReason ShutdownReason
		{
			get
			{
				return this._ShutdownReason;
			}
		}

		// Token: 0x170004FF RID: 1279
		// (get) Token: 0x06000E65 RID: 3685 RVA: 0x00028E24 File Offset: 0x00027024
		public int PeakMemoryUsed
		{
			get
			{
				return this._PeakMemoryUsed;
			}
		}

		// Token: 0x06000E66 RID: 3686 RVA: 0x00028E2C File Offset: 0x0002702C
		public void SetAll(DateTime startTime, TimeSpan age, int processID, int requestCount, ProcessStatus status, ProcessShutdownReason shutdownReason, int peakMemoryUsed)
		{
			this._StartTime = startTime;
			this._Age = age;
			this._ProcessID = processID;
			this._RequestCount = requestCount;
			this._Status = status;
			this._ShutdownReason = shutdownReason;
			this._PeakMemoryUsed = peakMemoryUsed;
		}

		// Token: 0x06000E67 RID: 3687 RVA: 0x00028E63 File Offset: 0x00027063
		public ProcessInfo(DateTime startTime, TimeSpan age, int processID, int requestCount, ProcessStatus status, ProcessShutdownReason shutdownReason, int peakMemoryUsed)
		{
			this._StartTime = startTime;
			this._Age = age;
			this._ProcessID = processID;
			this._RequestCount = requestCount;
			this._Status = status;
			this._ShutdownReason = shutdownReason;
			this._PeakMemoryUsed = peakMemoryUsed;
		}

		// Token: 0x06000E68 RID: 3688 RVA: 0x000031C1 File Offset: 0x000013C1
		public ProcessInfo()
		{
		}

		// Token: 0x0400056F RID: 1391
		private DateTime _StartTime;

		// Token: 0x04000570 RID: 1392
		private TimeSpan _Age;

		// Token: 0x04000571 RID: 1393
		private int _ProcessID;

		// Token: 0x04000572 RID: 1394
		private int _RequestCount;

		// Token: 0x04000573 RID: 1395
		private ProcessStatus _Status;

		// Token: 0x04000574 RID: 1396
		private ProcessShutdownReason _ShutdownReason;

		// Token: 0x04000575 RID: 1397
		private int _PeakMemoryUsed;
	}
}
