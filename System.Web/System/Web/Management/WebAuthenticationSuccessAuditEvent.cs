using System;
using System.Collections.Generic;

namespace System.Web.Management
{
	// Token: 0x02000198 RID: 408
	public class WebAuthenticationSuccessAuditEvent : WebSuccessAuditEvent
	{
		// Token: 0x060015B6 RID: 5558 RVA: 0x00042DFD File Offset: 0x00040FFD
		private void Init(string name)
		{
			this._nameToAuthenticate = name;
		}

		// Token: 0x060015B7 RID: 5559 RVA: 0x00042E06 File Offset: 0x00041006
		protected internal WebAuthenticationSuccessAuditEvent(string message, object eventSource, int eventCode, string nameToAuthenticate) : base(message, eventSource, eventCode)
		{
			this.Init(nameToAuthenticate);
		}

		// Token: 0x060015B8 RID: 5560 RVA: 0x00042E19 File Offset: 0x00041019
		protected internal WebAuthenticationSuccessAuditEvent(string message, object eventSource, int eventCode, int eventDetailCode, string nameToAuthenticate) : base(message, eventSource, eventCode, eventDetailCode)
		{
			this.Init(nameToAuthenticate);
		}

		// Token: 0x060015B9 RID: 5561 RVA: 0x00042E2E File Offset: 0x0004102E
		internal WebAuthenticationSuccessAuditEvent()
		{
		}

		// Token: 0x1700065F RID: 1631
		// (get) Token: 0x060015BA RID: 5562 RVA: 0x00042E36 File Offset: 0x00041036
		public string NameToAuthenticate
		{
			get
			{
				return this._nameToAuthenticate;
			}
		}

		// Token: 0x060015BB RID: 5563 RVA: 0x00042E3E File Offset: 0x0004103E
		internal override void GenerateFieldsForMarshal(List<WebEventFieldData> fields)
		{
			base.GenerateFieldsForMarshal(fields);
			fields.Add(new WebEventFieldData("NameToAuthenticate", this.NameToAuthenticate, WebEventFieldType.String));
		}

		// Token: 0x060015BC RID: 5564 RVA: 0x00042E5E File Offset: 0x0004105E
		internal override void FormatToString(WebEventFormatter formatter, bool includeAppInfo)
		{
			base.FormatToString(formatter, includeAppInfo);
			formatter.AppendLine(string.Empty);
			formatter.AppendLine(WebBaseEvent.FormatResourceStringWithCache("Webevent_event_name_to_authenticate", this._nameToAuthenticate));
		}

		// Token: 0x04001648 RID: 5704
		private string _nameToAuthenticate;
	}
}
