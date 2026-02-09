using System;
using System.Collections.Generic;

namespace System.Web.Management
{
	// Token: 0x02000193 RID: 403
	public class WebAuditEvent : WebManagementEvent
	{
		// Token: 0x06001599 RID: 5529 RVA: 0x00042A29 File Offset: 0x00040C29
		internal override void PreProcessEventInit()
		{
			base.PreProcessEventInit();
			this.InitRequestInformation();
		}

		// Token: 0x0600159A RID: 5530 RVA: 0x000420BB File Offset: 0x000402BB
		protected internal WebAuditEvent(string message, object eventSource, int eventCode) : base(message, eventSource, eventCode)
		{
		}

		// Token: 0x0600159B RID: 5531 RVA: 0x000420C6 File Offset: 0x000402C6
		protected internal WebAuditEvent(string message, object eventSource, int eventCode, int eventDetailCode) : base(message, eventSource, eventCode, eventDetailCode)
		{
		}

		// Token: 0x0600159C RID: 5532 RVA: 0x00042047 File Offset: 0x00040247
		internal WebAuditEvent()
		{
		}

		// Token: 0x0600159D RID: 5533 RVA: 0x00042A37 File Offset: 0x00040C37
		private void InitRequestInformation()
		{
			if (this._requestInfo == null)
			{
				this._requestInfo = new WebRequestInformation();
			}
		}

		// Token: 0x1700065C RID: 1628
		// (get) Token: 0x0600159E RID: 5534 RVA: 0x00042A4C File Offset: 0x00040C4C
		public WebRequestInformation RequestInformation
		{
			get
			{
				this.InitRequestInformation();
				return this._requestInfo;
			}
		}

		// Token: 0x0600159F RID: 5535 RVA: 0x00042A5C File Offset: 0x00040C5C
		internal override void GenerateFieldsForMarshal(List<WebEventFieldData> fields)
		{
			base.GenerateFieldsForMarshal(fields);
			fields.Add(new WebEventFieldData("RequestUrl", this.RequestInformation.RequestUrl, WebEventFieldType.String));
			fields.Add(new WebEventFieldData("RequestPath", this.RequestInformation.RequestPath, WebEventFieldType.String));
			fields.Add(new WebEventFieldData("UserHostAddress", this.RequestInformation.UserHostAddress, WebEventFieldType.String));
			fields.Add(new WebEventFieldData("UserName", this.RequestInformation.Principal.Identity.Name, WebEventFieldType.String));
			fields.Add(new WebEventFieldData("UserAuthenticated", this.RequestInformation.Principal.Identity.IsAuthenticated.ToString(), WebEventFieldType.Bool));
			fields.Add(new WebEventFieldData("UserAuthenticationType", this.RequestInformation.Principal.Identity.AuthenticationType, WebEventFieldType.String));
			fields.Add(new WebEventFieldData("RequestThreadAccountName", this.RequestInformation.ThreadAccountName, WebEventFieldType.String));
		}

		// Token: 0x060015A0 RID: 5536 RVA: 0x00042B5C File Offset: 0x00040D5C
		internal override void FormatToString(WebEventFormatter formatter, bool includeAppInfo)
		{
			base.FormatToString(formatter, includeAppInfo);
			formatter.AppendLine(string.Empty);
			formatter.AppendLine(WebBaseEvent.FormatResourceStringWithCache("Webevent_event_request_information"));
			formatter.IndentationLevel++;
			this.RequestInformation.FormatToString(formatter);
			formatter.IndentationLevel--;
		}

		// Token: 0x04001645 RID: 5701
		private WebRequestInformation _requestInfo;
	}
}
