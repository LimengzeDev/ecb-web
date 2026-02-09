using System;

namespace System.Web.Management
{
	// Token: 0x0200018E RID: 398
	public class WebApplicationLifetimeEvent : WebManagementEvent
	{
		// Token: 0x0600156B RID: 5483 RVA: 0x000420BB File Offset: 0x000402BB
		protected internal WebApplicationLifetimeEvent(string message, object eventSource, int eventCode) : base(message, eventSource, eventCode)
		{
		}

		// Token: 0x0600156C RID: 5484 RVA: 0x000420C6 File Offset: 0x000402C6
		protected internal WebApplicationLifetimeEvent(string message, object eventSource, int eventCode, int eventDetailCode) : base(message, eventSource, eventCode, eventDetailCode)
		{
		}

		// Token: 0x0600156D RID: 5485 RVA: 0x00042047 File Offset: 0x00040247
		internal WebApplicationLifetimeEvent()
		{
		}

		// Token: 0x0600156E RID: 5486 RVA: 0x000420D4 File Offset: 0x000402D4
		internal static int DetailCodeFromShutdownReason(ApplicationShutdownReason reason)
		{
			switch (reason)
			{
			case ApplicationShutdownReason.HostingEnvironment:
				return 50002;
			case ApplicationShutdownReason.ChangeInGlobalAsax:
				return 50003;
			case ApplicationShutdownReason.ConfigurationChange:
				return 50004;
			case ApplicationShutdownReason.UnloadAppDomainCalled:
				return 50005;
			case ApplicationShutdownReason.ChangeInSecurityPolicyFile:
				return 50006;
			case ApplicationShutdownReason.BinDirChangeOrDirectoryRename:
				return 50007;
			case ApplicationShutdownReason.BrowsersDirChangeOrDirectoryRename:
				return 50008;
			case ApplicationShutdownReason.CodeDirChangeOrDirectoryRename:
				return 50009;
			case ApplicationShutdownReason.ResourcesDirChangeOrDirectoryRename:
				return 50010;
			case ApplicationShutdownReason.IdleTimeout:
				return 50011;
			case ApplicationShutdownReason.PhysicalApplicationPathChanged:
				return 50012;
			case ApplicationShutdownReason.HttpRuntimeClose:
				return 50013;
			case ApplicationShutdownReason.InitializationError:
				return 50014;
			case ApplicationShutdownReason.MaxRecompilationsReached:
				return 50015;
			case ApplicationShutdownReason.BuildManagerChange:
				return 50017;
			default:
				return 50001;
			}
		}

		// Token: 0x0600156F RID: 5487 RVA: 0x00042186 File Offset: 0x00040386
		protected internal override void IncrementPerfCounters()
		{
			base.IncrementPerfCounters();
			PerfCounters.IncrementCounter(AppPerfCounter.EVENTS_APP);
		}
	}
}
