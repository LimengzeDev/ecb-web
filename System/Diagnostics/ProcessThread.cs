using System;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.Win32;
using Microsoft.Win32.SafeHandles;

namespace System.Diagnostics
{
	// Token: 0x020004FE RID: 1278
	[Designer("System.Diagnostics.Design.ProcessThreadDesigner, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
	[HostProtection(SecurityAction.LinkDemand, SelfAffectingProcessMgmt = true, SelfAffectingThreading = true)]
	public class ProcessThread : Component
	{
		// Token: 0x06003087 RID: 12423 RVA: 0x000DB33F File Offset: 0x000D953F
		internal ProcessThread(bool isRemoteMachine, ThreadInfo threadInfo)
		{
			this.isRemoteMachine = isRemoteMachine;
			this.threadInfo = threadInfo;
			GC.SuppressFinalize(this);
		}

		// Token: 0x17000BE0 RID: 3040
		// (get) Token: 0x06003088 RID: 12424 RVA: 0x000DB35B File Offset: 0x000D955B
		[MonitoringDescription("ThreadBasePriority")]
		public int BasePriority
		{
			get
			{
				return this.threadInfo.basePriority;
			}
		}

		// Token: 0x17000BE1 RID: 3041
		// (get) Token: 0x06003089 RID: 12425 RVA: 0x000DB368 File Offset: 0x000D9568
		[MonitoringDescription("ThreadCurrentPriority")]
		public int CurrentPriority
		{
			get
			{
				return this.threadInfo.currentPriority;
			}
		}

		// Token: 0x17000BE2 RID: 3042
		// (get) Token: 0x0600308A RID: 12426 RVA: 0x000DB375 File Offset: 0x000D9575
		[MonitoringDescription("ThreadId")]
		public int Id
		{
			get
			{
				return this.threadInfo.threadId;
			}
		}

		// Token: 0x17000BE3 RID: 3043
		// (set) Token: 0x0600308B RID: 12427 RVA: 0x000DB384 File Offset: 0x000D9584
		[Browsable(false)]
		public int IdealProcessor
		{
			set
			{
				SafeThreadHandle handle = null;
				try
				{
					handle = this.OpenThreadHandle(32);
					if (NativeMethods.SetThreadIdealProcessor(handle, value) < 0)
					{
						throw new Win32Exception();
					}
				}
				finally
				{
					ProcessThread.CloseThreadHandle(handle);
				}
			}
		}

		// Token: 0x17000BE4 RID: 3044
		// (get) Token: 0x0600308C RID: 12428 RVA: 0x000DB3C8 File Offset: 0x000D95C8
		// (set) Token: 0x0600308D RID: 12429 RVA: 0x000DB42C File Offset: 0x000D962C
		[MonitoringDescription("ThreadPriorityBoostEnabled")]
		public bool PriorityBoostEnabled
		{
			get
			{
				if (!this.havePriorityBoostEnabled)
				{
					SafeThreadHandle handle = null;
					try
					{
						handle = this.OpenThreadHandle(64);
						bool flag = false;
						if (!NativeMethods.GetThreadPriorityBoost(handle, out flag))
						{
							throw new Win32Exception();
						}
						this.priorityBoostEnabled = !flag;
						this.havePriorityBoostEnabled = true;
					}
					finally
					{
						ProcessThread.CloseThreadHandle(handle);
					}
				}
				return this.priorityBoostEnabled;
			}
			set
			{
				SafeThreadHandle handle = null;
				try
				{
					handle = this.OpenThreadHandle(32);
					if (!NativeMethods.SetThreadPriorityBoost(handle, !value))
					{
						throw new Win32Exception();
					}
					this.priorityBoostEnabled = value;
					this.havePriorityBoostEnabled = true;
				}
				finally
				{
					ProcessThread.CloseThreadHandle(handle);
				}
			}
		}

		// Token: 0x17000BE5 RID: 3045
		// (get) Token: 0x0600308E RID: 12430 RVA: 0x000DB480 File Offset: 0x000D9680
		// (set) Token: 0x0600308F RID: 12431 RVA: 0x000DB4E4 File Offset: 0x000D96E4
		[MonitoringDescription("ThreadPriorityLevel")]
		public ThreadPriorityLevel PriorityLevel
		{
			get
			{
				if (!this.havePriorityLevel)
				{
					SafeThreadHandle handle = null;
					try
					{
						handle = this.OpenThreadHandle(64);
						int threadPriority = NativeMethods.GetThreadPriority(handle);
						if (threadPriority == 2147483647)
						{
							throw new Win32Exception();
						}
						this.priorityLevel = (ThreadPriorityLevel)threadPriority;
						this.havePriorityLevel = true;
					}
					finally
					{
						ProcessThread.CloseThreadHandle(handle);
					}
				}
				return this.priorityLevel;
			}
			set
			{
				SafeThreadHandle handle = null;
				try
				{
					handle = this.OpenThreadHandle(32);
					if (!NativeMethods.SetThreadPriority(handle, (int)value))
					{
						throw new Win32Exception();
					}
					this.priorityLevel = value;
				}
				finally
				{
					ProcessThread.CloseThreadHandle(handle);
				}
			}
		}

		// Token: 0x17000BE6 RID: 3046
		// (get) Token: 0x06003090 RID: 12432 RVA: 0x000DB52C File Offset: 0x000D972C
		[MonitoringDescription("ThreadPrivilegedProcessorTime")]
		public TimeSpan PrivilegedProcessorTime
		{
			get
			{
				this.EnsureState(ProcessThread.State.IsNt);
				return this.GetThreadTimes().PrivilegedProcessorTime;
			}
		}

		// Token: 0x17000BE7 RID: 3047
		// (get) Token: 0x06003091 RID: 12433 RVA: 0x000DB540 File Offset: 0x000D9740
		[MonitoringDescription("ThreadStartAddress")]
		public IntPtr StartAddress
		{
			get
			{
				this.EnsureState(ProcessThread.State.IsNt);
				return this.threadInfo.startAddress;
			}
		}

		// Token: 0x17000BE8 RID: 3048
		// (get) Token: 0x06003092 RID: 12434 RVA: 0x000DB554 File Offset: 0x000D9754
		[MonitoringDescription("ThreadStartTime")]
		public DateTime StartTime
		{
			get
			{
				this.EnsureState(ProcessThread.State.IsNt);
				return this.GetThreadTimes().StartTime;
			}
		}

		// Token: 0x17000BE9 RID: 3049
		// (get) Token: 0x06003093 RID: 12435 RVA: 0x000DB568 File Offset: 0x000D9768
		[MonitoringDescription("ThreadThreadState")]
		public ThreadState ThreadState
		{
			get
			{
				this.EnsureState(ProcessThread.State.IsNt);
				return this.threadInfo.threadState;
			}
		}

		// Token: 0x17000BEA RID: 3050
		// (get) Token: 0x06003094 RID: 12436 RVA: 0x000DB57C File Offset: 0x000D977C
		[MonitoringDescription("ThreadTotalProcessorTime")]
		public TimeSpan TotalProcessorTime
		{
			get
			{
				this.EnsureState(ProcessThread.State.IsNt);
				return this.GetThreadTimes().TotalProcessorTime;
			}
		}

		// Token: 0x17000BEB RID: 3051
		// (get) Token: 0x06003095 RID: 12437 RVA: 0x000DB590 File Offset: 0x000D9790
		[MonitoringDescription("ThreadUserProcessorTime")]
		public TimeSpan UserProcessorTime
		{
			get
			{
				this.EnsureState(ProcessThread.State.IsNt);
				return this.GetThreadTimes().UserProcessorTime;
			}
		}

		// Token: 0x17000BEC RID: 3052
		// (get) Token: 0x06003096 RID: 12438 RVA: 0x000DB5A4 File Offset: 0x000D97A4
		[MonitoringDescription("ThreadWaitReason")]
		public ThreadWaitReason WaitReason
		{
			get
			{
				this.EnsureState(ProcessThread.State.IsNt);
				if (this.threadInfo.threadState != ThreadState.Wait)
				{
					throw new InvalidOperationException(SR.GetString("WaitReasonUnavailable"));
				}
				return this.threadInfo.threadWaitReason;
			}
		}

		// Token: 0x06003097 RID: 12439 RVA: 0x000DB5D6 File Offset: 0x000D97D6
		private static void CloseThreadHandle(SafeThreadHandle handle)
		{
			if (handle != null)
			{
				handle.Close();
			}
		}

		// Token: 0x06003098 RID: 12440 RVA: 0x000DB5E4 File Offset: 0x000D97E4
		private void EnsureState(ProcessThread.State state)
		{
			if ((state & ProcessThread.State.IsLocal) != (ProcessThread.State)0 && this.isRemoteMachine)
			{
				throw new NotSupportedException(SR.GetString("NotSupportedRemoteThread"));
			}
			if ((state & ProcessThread.State.IsNt) != (ProcessThread.State)0 && Environment.OSVersion.Platform != PlatformID.Win32NT)
			{
				throw new PlatformNotSupportedException(SR.GetString("WinNTRequired"));
			}
		}

		// Token: 0x06003099 RID: 12441 RVA: 0x000DB630 File Offset: 0x000D9830
		private SafeThreadHandle OpenThreadHandle(int access)
		{
			this.EnsureState(ProcessThread.State.IsLocal);
			return ProcessManager.OpenThread(this.threadInfo.threadId, access);
		}

		// Token: 0x0600309A RID: 12442 RVA: 0x000DB64A File Offset: 0x000D984A
		public void ResetIdealProcessor()
		{
			this.IdealProcessor = 32;
		}

		// Token: 0x17000BED RID: 3053
		// (set) Token: 0x0600309B RID: 12443 RVA: 0x000DB654 File Offset: 0x000D9854
		[Browsable(false)]
		public IntPtr ProcessorAffinity
		{
			set
			{
				SafeThreadHandle handle = null;
				try
				{
					handle = this.OpenThreadHandle(96);
					if (NativeMethods.SetThreadAffinityMask(handle, new HandleRef(this, value)) == IntPtr.Zero)
					{
						throw new Win32Exception();
					}
				}
				finally
				{
					ProcessThread.CloseThreadHandle(handle);
				}
			}
		}

		// Token: 0x0600309C RID: 12444 RVA: 0x000DB6A4 File Offset: 0x000D98A4
		private ProcessThreadTimes GetThreadTimes()
		{
			ProcessThreadTimes processThreadTimes = new ProcessThreadTimes();
			SafeThreadHandle handle = null;
			try
			{
				handle = this.OpenThreadHandle(64);
				if (!NativeMethods.GetThreadTimes(handle, out processThreadTimes.create, out processThreadTimes.exit, out processThreadTimes.kernel, out processThreadTimes.user))
				{
					throw new Win32Exception();
				}
			}
			finally
			{
				ProcessThread.CloseThreadHandle(handle);
			}
			return processThreadTimes;
		}

		// Token: 0x04002891 RID: 10385
		private ThreadInfo threadInfo;

		// Token: 0x04002892 RID: 10386
		private bool isRemoteMachine;

		// Token: 0x04002893 RID: 10387
		private bool priorityBoostEnabled;

		// Token: 0x04002894 RID: 10388
		private bool havePriorityBoostEnabled;

		// Token: 0x04002895 RID: 10389
		private ThreadPriorityLevel priorityLevel;

		// Token: 0x04002896 RID: 10390
		private bool havePriorityLevel;

		// Token: 0x02000882 RID: 2178
		private enum State
		{
			// Token: 0x04003777 RID: 14199
			IsLocal = 2,
			// Token: 0x04003778 RID: 14200
			IsNt = 4
		}
	}
}
