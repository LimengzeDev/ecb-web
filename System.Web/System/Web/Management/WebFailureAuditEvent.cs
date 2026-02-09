using System;

namespace System.Web.Management
{
	// Token: 0x02000194 RID: 404
	public class WebFailureAuditEvent : WebAuditEvent
	{
		// Token: 0x060015A1 RID: 5537 RVA: 0x00042BB4 File Offset: 0x00040DB4
		protected internal WebFailureAuditEvent(string message, object eventSource, int eventCode) : base(message, eventSource, eventCode)
		{
		}

		// Token: 0x060015A2 RID: 5538 RVA: 0x00042BBF File Offset: 0x00040DBF
		protected internal WebFailureAuditEvent(string message, object eventSource, int eventCode, int eventDetailCode) : base(message, eventSource, eventCode, eventDetailCode)
		{
		}

		// Token: 0x060015A3 RID: 5539 RVA: 0x00042BCC File Offset: 0x00040DCC
		internal WebFailureAuditEvent()
		{
		}

		// Token: 0x060015A4 RID: 5540 RVA: 0x00042BD4 File Offset: 0x00040DD4
		protected internal override void IncrementPerfCounters()
		{
			base.IncrementPerfCounters();
			PerfCounters.IncrementCounter(AppPerfCounter.AUDIT_FAIL);
			PerfCounters.IncrementGlobalCounter(GlobalPerfCounter.GLOBAL_AUDIT_FAIL);
		}
	}
}
