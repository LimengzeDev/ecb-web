using System;
using System.Collections;
using System.Globalization;
using System.Security.Permissions;
using System.Threading;

namespace System.Diagnostics
{
	// Token: 0x020004AC RID: 1196
	public class TraceEventCache
	{
		// Token: 0x17000ABF RID: 2751
		// (get) Token: 0x06002C71 RID: 11377 RVA: 0x000C7789 File Offset: 0x000C5989
		internal Guid ActivityId
		{
			get
			{
				return Trace.CorrelationManager.ActivityId;
			}
		}

		// Token: 0x17000AC0 RID: 2752
		// (get) Token: 0x06002C72 RID: 11378 RVA: 0x000C7795 File Offset: 0x000C5995
		public string Callstack
		{
			get
			{
				if (this.stackTrace == null)
				{
					this.stackTrace = Environment.StackTrace;
				}
				else
				{
					new EnvironmentPermission(PermissionState.Unrestricted).Demand();
				}
				return this.stackTrace;
			}
		}

		// Token: 0x17000AC1 RID: 2753
		// (get) Token: 0x06002C73 RID: 11379 RVA: 0x000C77BD File Offset: 0x000C59BD
		public Stack LogicalOperationStack
		{
			get
			{
				return Trace.CorrelationManager.LogicalOperationStack;
			}
		}

		// Token: 0x17000AC2 RID: 2754
		// (get) Token: 0x06002C74 RID: 11380 RVA: 0x000C77C9 File Offset: 0x000C59C9
		public DateTime DateTime
		{
			get
			{
				if (this.dateTime == DateTime.MinValue)
				{
					this.dateTime = DateTime.UtcNow;
				}
				return this.dateTime;
			}
		}

		// Token: 0x17000AC3 RID: 2755
		// (get) Token: 0x06002C75 RID: 11381 RVA: 0x000C77EE File Offset: 0x000C59EE
		public int ProcessId
		{
			get
			{
				return TraceEventCache.GetProcessId();
			}
		}

		// Token: 0x17000AC4 RID: 2756
		// (get) Token: 0x06002C76 RID: 11382 RVA: 0x000C77F8 File Offset: 0x000C59F8
		public string ThreadId
		{
			get
			{
				return TraceEventCache.GetThreadId().ToString(CultureInfo.InvariantCulture);
			}
		}

		// Token: 0x17000AC5 RID: 2757
		// (get) Token: 0x06002C77 RID: 11383 RVA: 0x000C7817 File Offset: 0x000C5A17
		public long Timestamp
		{
			get
			{
				if (this.timeStamp == -1L)
				{
					this.timeStamp = Stopwatch.GetTimestamp();
				}
				return this.timeStamp;
			}
		}

		// Token: 0x06002C78 RID: 11384 RVA: 0x000C7834 File Offset: 0x000C5A34
		private static void InitProcessInfo()
		{
			new SecurityPermission(SecurityPermissionFlag.UnmanagedCode).Demand();
			if (TraceEventCache.processName == null)
			{
				Process currentProcess = Process.GetCurrentProcess();
				try
				{
					TraceEventCache.processId = currentProcess.Id;
					TraceEventCache.processName = currentProcess.ProcessName;
				}
				finally
				{
					currentProcess.Dispose();
				}
			}
		}

		// Token: 0x06002C79 RID: 11385 RVA: 0x000C7890 File Offset: 0x000C5A90
		internal static int GetProcessId()
		{
			TraceEventCache.InitProcessInfo();
			return TraceEventCache.processId;
		}

		// Token: 0x06002C7A RID: 11386 RVA: 0x000C789E File Offset: 0x000C5A9E
		internal static string GetProcessName()
		{
			TraceEventCache.InitProcessInfo();
			return TraceEventCache.processName;
		}

		// Token: 0x06002C7B RID: 11387 RVA: 0x000C78AC File Offset: 0x000C5AAC
		internal static int GetThreadId()
		{
			return Thread.CurrentThread.ManagedThreadId;
		}

		// Token: 0x040026AD RID: 9901
		private static volatile int processId;

		// Token: 0x040026AE RID: 9902
		private static volatile string processName;

		// Token: 0x040026AF RID: 9903
		private long timeStamp = -1L;

		// Token: 0x040026B0 RID: 9904
		private DateTime dateTime = DateTime.MinValue;

		// Token: 0x040026B1 RID: 9905
		private string stackTrace;
	}
}
