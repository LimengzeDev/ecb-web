using System;
using System.Collections.Generic;

namespace System.Web.Management
{
	// Token: 0x0200018F RID: 399
	public class WebRequestEvent : WebManagementEvent
	{
		// Token: 0x06001570 RID: 5488 RVA: 0x00042195 File Offset: 0x00040395
		internal override void PreProcessEventInit()
		{
			base.PreProcessEventInit();
			this.InitRequestInformation();
		}

		// Token: 0x06001571 RID: 5489 RVA: 0x000420BB File Offset: 0x000402BB
		protected internal WebRequestEvent(string message, object eventSource, int eventCode) : base(message, eventSource, eventCode)
		{
		}

		// Token: 0x06001572 RID: 5490 RVA: 0x000420C6 File Offset: 0x000402C6
		protected internal WebRequestEvent(string message, object eventSource, int eventCode, int eventDetailCode) : base(message, eventSource, eventCode, eventDetailCode)
		{
		}

		// Token: 0x06001573 RID: 5491 RVA: 0x00042047 File Offset: 0x00040247
		internal WebRequestEvent()
		{
		}

		// Token: 0x06001574 RID: 5492 RVA: 0x000421A3 File Offset: 0x000403A3
		private void InitRequestInformation()
		{
			if (this._requestInfo == null)
			{
				this._requestInfo = new WebRequestInformation();
			}
		}

		// Token: 0x17000656 RID: 1622
		// (get) Token: 0x06001575 RID: 5493 RVA: 0x000421B8 File Offset: 0x000403B8
		public WebRequestInformation RequestInformation
		{
			get
			{
				this.InitRequestInformation();
				return this._requestInfo;
			}
		}

		// Token: 0x06001576 RID: 5494 RVA: 0x000421C8 File Offset: 0x000403C8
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

		// Token: 0x06001577 RID: 5495 RVA: 0x000422C8 File Offset: 0x000404C8
		internal override void FormatToString(WebEventFormatter formatter, bool includeAppInfo)
		{
			base.FormatToString(formatter, includeAppInfo);
			formatter.AppendLine(string.Empty);
			formatter.AppendLine(WebBaseEvent.FormatResourceStringWithCache("Webevent_event_request_information"));
			formatter.IndentationLevel++;
			this.RequestInformation.FormatToString(formatter);
			formatter.IndentationLevel--;
		}

		// Token: 0x06001578 RID: 5496 RVA: 0x00042320 File Offset: 0x00040520
		protected internal override void IncrementPerfCounters()
		{
			base.IncrementPerfCounters();
			PerfCounters.IncrementCounter(AppPerfCounter.EVENTS_WEB_REQ);
		}

		// Token: 0x0400163F RID: 5695
		private WebRequestInformation _requestInfo;
	}
}
