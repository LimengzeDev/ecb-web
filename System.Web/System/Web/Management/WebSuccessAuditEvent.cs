using System;

namespace System.Web.Management
{
	// Token: 0x02000197 RID: 407
	public class WebSuccessAuditEvent : WebAuditEvent
	{
		// Token: 0x060015B2 RID: 5554 RVA: 0x00042BB4 File Offset: 0x00040DB4
		protected internal WebSuccessAuditEvent(string message, object eventSource, int eventCode) : base(message, eventSource, eventCode)
		{
		}

		// Token: 0x060015B3 RID: 5555 RVA: 0x00042BBF File Offset: 0x00040DBF
		protected internal WebSuccessAuditEvent(string message, object eventSource, int eventCode, int eventDetailCode) : base(message, eventSource, eventCode, eventDetailCode)
		{
		}

		// Token: 0x060015B4 RID: 5556 RVA: 0x00042BCC File Offset: 0x00040DCC
		internal WebSuccessAuditEvent()
		{
		}

		// Token: 0x060015B5 RID: 5557 RVA: 0x00042DE7 File Offset: 0x00040FE7
		protected internal override void IncrementPerfCounters()
		{
			base.IncrementPerfCounters();
			PerfCounters.IncrementCounter(AppPerfCounter.AUDIT_SUCCESS);
			PerfCounters.IncrementGlobalCounter(GlobalPerfCounter.GLOBAL_AUDIT_SUCCESS);
		}
	}
}
