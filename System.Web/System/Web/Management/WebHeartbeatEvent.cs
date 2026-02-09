using System;

namespace System.Web.Management
{
	// Token: 0x0200018D RID: 397
	public class WebHeartbeatEvent : WebManagementEvent
	{
		// Token: 0x06001566 RID: 5478 RVA: 0x0004203C File Offset: 0x0004023C
		protected internal WebHeartbeatEvent(string message, int eventCode) : base(message, null, eventCode)
		{
		}

		// Token: 0x06001567 RID: 5479 RVA: 0x00042047 File Offset: 0x00040247
		internal WebHeartbeatEvent()
		{
		}

		// Token: 0x17000655 RID: 1621
		// (get) Token: 0x06001568 RID: 5480 RVA: 0x0004204F File Offset: 0x0004024F
		public WebProcessStatistics ProcessStatistics
		{
			get
			{
				return WebHeartbeatEvent.s_procStats;
			}
		}

		// Token: 0x06001569 RID: 5481 RVA: 0x00042058 File Offset: 0x00040258
		internal override void FormatToString(WebEventFormatter formatter, bool includeAppInfo)
		{
			base.FormatToString(formatter, includeAppInfo);
			formatter.AppendLine(string.Empty);
			formatter.AppendLine(WebBaseEvent.FormatResourceStringWithCache("Webevent_event_process_statistics"));
			formatter.IndentationLevel++;
			WebHeartbeatEvent.s_procStats.FormatToString(formatter);
			formatter.IndentationLevel--;
		}

		// Token: 0x0400163E RID: 5694
		private static WebProcessStatistics s_procStats = new WebProcessStatistics();
	}
}
