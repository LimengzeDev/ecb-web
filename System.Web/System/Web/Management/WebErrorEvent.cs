using System;
using System.Collections.Generic;
using System.Globalization;

namespace System.Web.Management
{
	// Token: 0x02000191 RID: 401
	public class WebErrorEvent : WebBaseErrorEvent
	{
		// Token: 0x06001581 RID: 5505 RVA: 0x00003A85 File Offset: 0x00001C85
		private void Init(Exception e)
		{
		}

		// Token: 0x06001582 RID: 5506 RVA: 0x0004249B File Offset: 0x0004069B
		internal override void PreProcessEventInit()
		{
			base.PreProcessEventInit();
			this.InitRequestInformation();
			this.InitThreadInformation();
		}

		// Token: 0x06001583 RID: 5507 RVA: 0x000424AF File Offset: 0x000406AF
		protected internal WebErrorEvent(string message, object eventSource, int eventCode, Exception exception) : base(message, eventSource, eventCode, exception)
		{
			this.Init(exception);
		}

		// Token: 0x06001584 RID: 5508 RVA: 0x000424C4 File Offset: 0x000406C4
		protected internal WebErrorEvent(string message, object eventSource, int eventCode, int eventDetailCode, Exception exception) : base(message, eventSource, eventCode, eventDetailCode, exception)
		{
			this.Init(exception);
		}

		// Token: 0x06001585 RID: 5509 RVA: 0x000424DB File Offset: 0x000406DB
		internal WebErrorEvent()
		{
		}

		// Token: 0x06001586 RID: 5510 RVA: 0x000424E3 File Offset: 0x000406E3
		private void InitRequestInformation()
		{
			if (this._requestInfo == null)
			{
				this._requestInfo = new WebRequestInformation();
			}
		}

		// Token: 0x17000658 RID: 1624
		// (get) Token: 0x06001587 RID: 5511 RVA: 0x000424F8 File Offset: 0x000406F8
		public WebRequestInformation RequestInformation
		{
			get
			{
				this.InitRequestInformation();
				return this._requestInfo;
			}
		}

		// Token: 0x06001588 RID: 5512 RVA: 0x00042506 File Offset: 0x00040706
		private void InitThreadInformation()
		{
			if (this._threadInfo == null)
			{
				this._threadInfo = new WebThreadInformation(base.ErrorException);
			}
		}

		// Token: 0x17000659 RID: 1625
		// (get) Token: 0x06001589 RID: 5513 RVA: 0x00042521 File Offset: 0x00040721
		public WebThreadInformation ThreadInformation
		{
			get
			{
				this.InitThreadInformation();
				return this._threadInfo;
			}
		}

		// Token: 0x0600158A RID: 5514 RVA: 0x00042530 File Offset: 0x00040730
		internal override void FormatToString(WebEventFormatter formatter, bool includeAppInfo)
		{
			base.FormatToString(formatter, includeAppInfo);
			formatter.AppendLine(string.Empty);
			formatter.AppendLine(WebBaseEvent.FormatResourceStringWithCache("Webevent_event_request_information"));
			formatter.IndentationLevel++;
			this.RequestInformation.FormatToString(formatter);
			formatter.IndentationLevel--;
			formatter.AppendLine(string.Empty);
			formatter.AppendLine(WebBaseEvent.FormatResourceStringWithCache("Webevent_event_thread_information"));
			formatter.IndentationLevel++;
			this.ThreadInformation.FormatToString(formatter);
			formatter.IndentationLevel--;
		}

		// Token: 0x0600158B RID: 5515 RVA: 0x000425CC File Offset: 0x000407CC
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
			fields.Add(new WebEventFieldData("ThreadID", this.ThreadInformation.ThreadID.ToString(CultureInfo.InstalledUICulture), WebEventFieldType.Int));
			fields.Add(new WebEventFieldData("ThreadAccountName", this.ThreadInformation.ThreadAccountName, WebEventFieldType.String));
			fields.Add(new WebEventFieldData("StackTrace", this.ThreadInformation.StackTrace, WebEventFieldType.String));
			fields.Add(new WebEventFieldData("IsImpersonating", this.ThreadInformation.IsImpersonating.ToString(), WebEventFieldType.Bool));
		}

		// Token: 0x0600158C RID: 5516 RVA: 0x0004274F File Offset: 0x0004094F
		protected internal override void IncrementPerfCounters()
		{
			base.IncrementPerfCounters();
			PerfCounters.IncrementCounter(AppPerfCounter.EVENTS_HTTP_INFRA_ERROR);
			PerfCounters.IncrementGlobalCounter(GlobalPerfCounter.GLOBAL_EVENTS_HTTP_INFRA_ERROR);
		}

		// Token: 0x04001641 RID: 5697
		private WebRequestInformation _requestInfo;

		// Token: 0x04001642 RID: 5698
		private WebThreadInformation _threadInfo;
	}
}
