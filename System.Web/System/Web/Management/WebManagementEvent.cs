using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;

namespace System.Web.Management
{
	// Token: 0x0200018C RID: 396
	[PermissionSet(SecurityAction.InheritanceDemand, Unrestricted = true)]
	public class WebManagementEvent : WebBaseEvent
	{
		// Token: 0x0600155F RID: 5471 RVA: 0x00041F39 File Offset: 0x00040139
		protected internal WebManagementEvent(string message, object eventSource, int eventCode) : base(message, eventSource, eventCode)
		{
		}

		// Token: 0x06001560 RID: 5472 RVA: 0x00041F44 File Offset: 0x00040144
		protected internal WebManagementEvent(string message, object eventSource, int eventCode, int eventDetailCode) : base(message, eventSource, eventCode, eventDetailCode)
		{
		}

		// Token: 0x06001561 RID: 5473 RVA: 0x00041F51 File Offset: 0x00040151
		internal WebManagementEvent()
		{
		}

		// Token: 0x17000654 RID: 1620
		// (get) Token: 0x06001562 RID: 5474 RVA: 0x00041F59 File Offset: 0x00040159
		public WebProcessInformation ProcessInformation
		{
			get
			{
				return WebManagementEvent.s_processInfo;
			}
		}

		// Token: 0x06001563 RID: 5475 RVA: 0x00041F60 File Offset: 0x00040160
		internal override void GenerateFieldsForMarshal(List<WebEventFieldData> fields)
		{
			base.GenerateFieldsForMarshal(fields);
			fields.Add(new WebEventFieldData("AccountName", this.ProcessInformation.AccountName, WebEventFieldType.String));
			fields.Add(new WebEventFieldData("ProcessName", this.ProcessInformation.ProcessName, WebEventFieldType.String));
			fields.Add(new WebEventFieldData("ProcessID", this.ProcessInformation.ProcessID.ToString(CultureInfo.InstalledUICulture), WebEventFieldType.Int));
		}

		// Token: 0x06001564 RID: 5476 RVA: 0x00041FD8 File Offset: 0x000401D8
		internal override void FormatToString(WebEventFormatter formatter, bool includeAppInfo)
		{
			base.FormatToString(formatter, includeAppInfo);
			formatter.AppendLine(string.Empty);
			formatter.AppendLine(WebBaseEvent.FormatResourceStringWithCache("Webevent_event_process_information"));
			formatter.IndentationLevel++;
			this.ProcessInformation.FormatToString(formatter);
			formatter.IndentationLevel--;
		}

		// Token: 0x0400163D RID: 5693
		private static WebProcessInformation s_processInfo = new WebProcessInformation();
	}
}
