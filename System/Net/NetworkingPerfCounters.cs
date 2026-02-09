using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Net.Configuration;
using System.Runtime.Versioning;
using System.Security;
using System.Security.Permissions;
using System.Text;
using System.Threading;

namespace System.Net
{
	// Token: 0x020001CD RID: 461
	internal sealed class NetworkingPerfCounters
	{
		// Token: 0x06001225 RID: 4645 RVA: 0x00060CBC File Offset: 0x0005EEBC
		private NetworkingPerfCounters()
		{
			this.enabled = SettingsSectionInternal.Section.PerformanceCountersEnabled;
		}

		// Token: 0x170003DF RID: 991
		// (get) Token: 0x06001226 RID: 4646 RVA: 0x00060CD4 File Offset: 0x0005EED4
		public static NetworkingPerfCounters Instance
		{
			get
			{
				if (NetworkingPerfCounters.instance == null)
				{
					object obj = NetworkingPerfCounters.lockObject;
					lock (obj)
					{
						if (NetworkingPerfCounters.instance == null)
						{
							NetworkingPerfCounters.CreateInstance();
						}
					}
				}
				return NetworkingPerfCounters.instance;
			}
		}

		// Token: 0x06001227 RID: 4647 RVA: 0x00060D2C File Offset: 0x0005EF2C
		public static long GetTimestamp()
		{
			return Stopwatch.GetTimestamp();
		}

		// Token: 0x170003E0 RID: 992
		// (get) Token: 0x06001228 RID: 4648 RVA: 0x00060D33 File Offset: 0x0005EF33
		public bool Enabled
		{
			get
			{
				return this.enabled;
			}
		}

		// Token: 0x06001229 RID: 4649 RVA: 0x00060D3B File Offset: 0x0005EF3B
		public void Increment(NetworkingPerfCounterName perfCounter)
		{
			this.Increment(perfCounter, 1L);
		}

		// Token: 0x0600122A RID: 4650 RVA: 0x00060D48 File Offset: 0x0005EF48
		public void Increment(NetworkingPerfCounterName perfCounter, long amount)
		{
			if (this.CounterAvailable())
			{
				try
				{
					NetworkingPerfCounters.CounterPair counterPair = this.counters[(int)perfCounter];
					counterPair.InstanceCounter.IncrementBy(amount);
					counterPair.GlobalCounter.IncrementBy(amount);
				}
				catch (InvalidOperationException e)
				{
					if (Logging.On)
					{
						Logging.Exception(Logging.Web, "NetworkingPerfCounters", "Increment", e);
					}
				}
				catch (Win32Exception e2)
				{
					if (Logging.On)
					{
						Logging.Exception(Logging.Web, "NetworkingPerfCounters", "Increment", e2);
					}
				}
			}
		}

		// Token: 0x0600122B RID: 4651 RVA: 0x00060DDC File Offset: 0x0005EFDC
		public void Decrement(NetworkingPerfCounterName perfCounter)
		{
			this.Increment(perfCounter, -1L);
		}

		// Token: 0x0600122C RID: 4652 RVA: 0x00060DE7 File Offset: 0x0005EFE7
		public void Decrement(NetworkingPerfCounterName perfCounter, long amount)
		{
			this.Increment(perfCounter, -amount);
		}

		// Token: 0x0600122D RID: 4653 RVA: 0x00060DF4 File Offset: 0x0005EFF4
		public void IncrementAverage(NetworkingPerfCounterName perfCounter, long startTimestamp)
		{
			if (this.CounterAvailable())
			{
				long timestamp = NetworkingPerfCounters.GetTimestamp();
				long amount = (timestamp - startTimestamp) * 1000L / Stopwatch.Frequency;
				this.Increment(perfCounter, amount);
				this.Increment(perfCounter + 1, 1L);
			}
		}

		// Token: 0x0600122E RID: 4654 RVA: 0x00060E38 File Offset: 0x0005F038
		private void Initialize(object state)
		{
			if (Logging.On)
			{
				Logging.PrintInfo(Logging.Web, SR.GetString("net_perfcounter_initialization_started"));
			}
			PerformanceCounterPermission performanceCounterPermission = new PerformanceCounterPermission(PermissionState.Unrestricted);
			performanceCounterPermission.Assert();
			try
			{
				if (!PerformanceCounterCategory.Exists(".NET CLR Networking 4.0.0.0"))
				{
					if (Logging.On)
					{
						Logging.PrintError(Logging.Web, SR.GetString("net_perfcounter_nocategory", new object[]
						{
							".NET CLR Networking 4.0.0.0"
						}));
					}
				}
				else
				{
					string instanceName = NetworkingPerfCounters.GetInstanceName();
					this.counters = new NetworkingPerfCounters.CounterPair[NetworkingPerfCounters.counterNames.Length];
					for (int i = 0; i < NetworkingPerfCounters.counterNames.Length; i++)
					{
						this.counters[i] = NetworkingPerfCounters.CreateCounterPair(NetworkingPerfCounters.counterNames[i], instanceName);
					}
					AppDomain.CurrentDomain.DomainUnload += this.UnloadEventHandler;
					AppDomain.CurrentDomain.ProcessExit += this.ExitEventHandler;
					AppDomain.CurrentDomain.UnhandledException += this.ExceptionEventHandler;
					this.initSuccessful = true;
				}
			}
			catch (Win32Exception e)
			{
				if (Logging.On)
				{
					Logging.Exception(Logging.Web, "NetworkingPerfCounters", "Initialize", e);
				}
				this.Cleanup();
			}
			catch (InvalidOperationException e2)
			{
				if (Logging.On)
				{
					Logging.Exception(Logging.Web, "NetworkingPerfCounters", "Initialize", e2);
				}
				this.Cleanup();
			}
			finally
			{
				CodeAccessPermission.RevertAssert();
				this.initDone = true;
				if (Logging.On)
				{
					if (this.initSuccessful)
					{
						Logging.PrintInfo(Logging.Web, SR.GetString("net_perfcounter_initialized_success"));
					}
					else
					{
						Logging.PrintInfo(Logging.Web, SR.GetString("net_perfcounter_initialized_error"));
					}
				}
			}
		}

		// Token: 0x0600122F RID: 4655 RVA: 0x00061014 File Offset: 0x0005F214
		private static void CreateInstance()
		{
			NetworkingPerfCounters.instance = new NetworkingPerfCounters();
			if (NetworkingPerfCounters.instance.Enabled && !ThreadPool.QueueUserWorkItem(new WaitCallback(NetworkingPerfCounters.instance.Initialize)) && Logging.On)
			{
				Logging.PrintError(Logging.Web, SR.GetString("net_perfcounter_cant_queue_workitem"));
			}
		}

		// Token: 0x06001230 RID: 4656 RVA: 0x00061070 File Offset: 0x0005F270
		private static NetworkingPerfCounters.CounterPair CreateCounterPair(string counterName, string instanceName)
		{
			PerformanceCounter globalCounter = new PerformanceCounter(".NET CLR Networking 4.0.0.0", counterName, "_Global_", false);
			return new NetworkingPerfCounters.CounterPair(new PerformanceCounter
			{
				CategoryName = ".NET CLR Networking 4.0.0.0",
				CounterName = counterName,
				InstanceName = instanceName,
				InstanceLifetime = PerformanceCounterInstanceLifetime.Process,
				ReadOnly = false,
				RawValue = 0L
			}, globalCounter);
		}

		// Token: 0x06001231 RID: 4657 RVA: 0x000610CB File Offset: 0x0005F2CB
		private void ExceptionEventHandler(object sender, UnhandledExceptionEventArgs e)
		{
			if (e.IsTerminating)
			{
				this.Cleanup();
			}
		}

		// Token: 0x06001232 RID: 4658 RVA: 0x000610DB File Offset: 0x0005F2DB
		private void UnloadEventHandler(object sender, EventArgs e)
		{
			this.Cleanup();
		}

		// Token: 0x06001233 RID: 4659 RVA: 0x000610E3 File Offset: 0x0005F2E3
		private void ExitEventHandler(object sender, EventArgs e)
		{
			this.Cleanup();
		}

		// Token: 0x06001234 RID: 4660 RVA: 0x000610EC File Offset: 0x0005F2EC
		private void Cleanup()
		{
			object obj = NetworkingPerfCounters.lockObject;
			lock (obj)
			{
				if (!this.cleanupCalled)
				{
					this.cleanupCalled = true;
					if (this.counters != null)
					{
						foreach (NetworkingPerfCounters.CounterPair counterPair in this.counters)
						{
							if (!Environment.HasShutdownStarted && counterPair != null)
							{
								try
								{
									counterPair.InstanceCounter.RemoveInstance();
								}
								catch (InvalidOperationException e)
								{
									if (Logging.On)
									{
										Logging.Exception(Logging.Web, "NetworkingPerfCounters", "Cleanup", e);
									}
								}
								catch (Win32Exception e2)
								{
									if (Logging.On)
									{
										Logging.Exception(Logging.Web, "NetworkingPerfCounters", "Cleanup", e2);
									}
								}
							}
						}
					}
				}
			}
		}

		// Token: 0x06001235 RID: 4661 RVA: 0x000611D0 File Offset: 0x0005F3D0
		private static string GetInstanceName()
		{
			string text = NetworkingPerfCounters.ReplaceInvalidChars(AppDomain.CurrentDomain.FriendlyName);
			string text2 = VersioningHelper.MakeVersionSafeName(string.Empty, ResourceScope.Machine, ResourceScope.AppDomain);
			string text3 = text + text2;
			if (text3.Length > 127)
			{
				text3 = text.Substring(0, 127 - text2.Length) + text2;
			}
			return text3;
		}

		// Token: 0x06001236 RID: 4662 RVA: 0x00061224 File Offset: 0x0005F424
		private static string ReplaceInvalidChars(string instanceName)
		{
			StringBuilder stringBuilder = new StringBuilder(instanceName);
			int i = 0;
			while (i < stringBuilder.Length)
			{
				char c = stringBuilder[i];
				if (c <= '(')
				{
					if (c == '#')
					{
						goto IL_4B;
					}
					if (c == '(')
					{
						stringBuilder[i] = '[';
					}
				}
				else if (c != ')')
				{
					if (c == '/' || c == '\\')
					{
						goto IL_4B;
					}
				}
				else
				{
					stringBuilder[i] = ']';
				}
				IL_54:
				i++;
				continue;
				IL_4B:
				stringBuilder[i] = '_';
				goto IL_54;
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06001237 RID: 4663 RVA: 0x00061298 File Offset: 0x0005F498
		private bool CounterAvailable()
		{
			return this.enabled && !this.cleanupCalled && this.initDone && this.initSuccessful;
		}

		// Token: 0x0400147E RID: 5246
		private const int instanceNameMaxLength = 127;

		// Token: 0x0400147F RID: 5247
		private const string categoryName = ".NET CLR Networking 4.0.0.0";

		// Token: 0x04001480 RID: 5248
		private const string globalInstanceName = "_Global_";

		// Token: 0x04001481 RID: 5249
		private static readonly string[] counterNames = new string[]
		{
			"Connections Established",
			"Bytes Received",
			"Bytes Sent",
			"Datagrams Received",
			"Datagrams Sent",
			"HttpWebRequests Created/Sec",
			"HttpWebRequests Average Lifetime",
			"HttpWebRequests Average Lifetime Base",
			"HttpWebRequests Queued/Sec",
			"HttpWebRequests Average Queue Time",
			"HttpWebRequests Average Queue Time Base",
			"HttpWebRequests Aborted/Sec",
			"HttpWebRequests Failed/Sec"
		};

		// Token: 0x04001482 RID: 5250
		private static volatile NetworkingPerfCounters instance;

		// Token: 0x04001483 RID: 5251
		private static object lockObject = new object();

		// Token: 0x04001484 RID: 5252
		private volatile bool initDone;

		// Token: 0x04001485 RID: 5253
		private bool initSuccessful;

		// Token: 0x04001486 RID: 5254
		private NetworkingPerfCounters.CounterPair[] counters;

		// Token: 0x04001487 RID: 5255
		private bool enabled;

		// Token: 0x04001488 RID: 5256
		private volatile bool cleanupCalled;

		// Token: 0x02000750 RID: 1872
		private class CounterPair
		{
			// Token: 0x17000F0A RID: 3850
			// (get) Token: 0x060041DA RID: 16858 RVA: 0x001113D8 File Offset: 0x0010F5D8
			public PerformanceCounter InstanceCounter
			{
				get
				{
					return this.instanceCounter;
				}
			}

			// Token: 0x17000F0B RID: 3851
			// (get) Token: 0x060041DB RID: 16859 RVA: 0x001113E0 File Offset: 0x0010F5E0
			public PerformanceCounter GlobalCounter
			{
				get
				{
					return this.globalCounter;
				}
			}

			// Token: 0x060041DC RID: 16860 RVA: 0x001113E8 File Offset: 0x0010F5E8
			public CounterPair(PerformanceCounter instanceCounter, PerformanceCounter globalCounter)
			{
				this.instanceCounter = instanceCounter;
				this.globalCounter = globalCounter;
			}

			// Token: 0x040031E1 RID: 12769
			private PerformanceCounter instanceCounter;

			// Token: 0x040031E2 RID: 12770
			private PerformanceCounter globalCounter;
		}
	}
}
