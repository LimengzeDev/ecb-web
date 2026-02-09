using System;
using System.Collections.Generic;

namespace System.Web.Management
{
	// Token: 0x02000195 RID: 405
	public class WebAuthenticationFailureAuditEvent : WebFailureAuditEvent
	{
		// Token: 0x060015A5 RID: 5541 RVA: 0x00042BEA File Offset: 0x00040DEA
		private void Init(string name)
		{
			this._nameToAuthenticate = name;
		}

		// Token: 0x060015A6 RID: 5542 RVA: 0x00042BF3 File Offset: 0x00040DF3
		protected internal WebAuthenticationFailureAuditEvent(string message, object eventSource, int eventCode, string nameToAuthenticate) : base(message, eventSource, eventCode)
		{
			this.Init(nameToAuthenticate);
		}

		// Token: 0x060015A7 RID: 5543 RVA: 0x00042C06 File Offset: 0x00040E06
		protected internal WebAuthenticationFailureAuditEvent(string message, object eventSource, int eventCode, int eventDetailCode, string nameToAuthenticate) : base(message, eventSource, eventCode, eventDetailCode)
		{
			this.Init(nameToAuthenticate);
		}

		// Token: 0x060015A8 RID: 5544 RVA: 0x00042C1B File Offset: 0x00040E1B
		internal WebAuthenticationFailureAuditEvent()
		{
		}

		// Token: 0x1700065D RID: 1629
		// (get) Token: 0x060015A9 RID: 5545 RVA: 0x00042C23 File Offset: 0x00040E23
		public string NameToAuthenticate
		{
			get
			{
				return this._nameToAuthenticate;
			}
		}

		// Token: 0x060015AA RID: 5546 RVA: 0x00042C2B File Offset: 0x00040E2B
		internal override void GenerateFieldsForMarshal(List<WebEventFieldData> fields)
		{
			base.GenerateFieldsForMarshal(fields);
			fields.Add(new WebEventFieldData("NameToAuthenticate", this.NameToAuthenticate, WebEventFieldType.String));
		}

		// Token: 0x060015AB RID: 5547 RVA: 0x00042C4B File Offset: 0x00040E4B
		internal override void FormatToString(WebEventFormatter formatter, bool includeAppInfo)
		{
			base.FormatToString(formatter, includeAppInfo);
			formatter.AppendLine(string.Empty);
			formatter.AppendLine(WebBaseEvent.FormatResourceStringWithCache("Webevent_event_name_to_authenticate", this._nameToAuthenticate));
		}

		// Token: 0x04001646 RID: 5702
		private string _nameToAuthenticate;
	}
}
