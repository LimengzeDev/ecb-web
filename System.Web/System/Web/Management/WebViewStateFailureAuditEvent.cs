using System;
using System.Collections.Generic;
using System.Web.UI;

namespace System.Web.Management
{
	// Token: 0x02000196 RID: 406
	public class WebViewStateFailureAuditEvent : WebFailureAuditEvent
	{
		// Token: 0x060015AC RID: 5548 RVA: 0x00042C76 File Offset: 0x00040E76
		protected internal WebViewStateFailureAuditEvent(string message, object eventSource, int eventCode, ViewStateException viewStateException) : base(message, eventSource, eventCode)
		{
			this._viewStateException = viewStateException;
		}

		// Token: 0x060015AD RID: 5549 RVA: 0x00042C89 File Offset: 0x00040E89
		protected internal WebViewStateFailureAuditEvent(string message, object eventSource, int eventCode, int eventDetailCode, ViewStateException viewStateException) : base(message, eventSource, eventCode, eventDetailCode)
		{
			this._viewStateException = viewStateException;
		}

		// Token: 0x060015AE RID: 5550 RVA: 0x00042C1B File Offset: 0x00040E1B
		internal WebViewStateFailureAuditEvent()
		{
		}

		// Token: 0x1700065E RID: 1630
		// (get) Token: 0x060015AF RID: 5551 RVA: 0x00042C9E File Offset: 0x00040E9E
		public ViewStateException ViewStateException
		{
			get
			{
				return this._viewStateException;
			}
		}

		// Token: 0x060015B0 RID: 5552 RVA: 0x00042CA8 File Offset: 0x00040EA8
		internal override void GenerateFieldsForMarshal(List<WebEventFieldData> fields)
		{
			base.GenerateFieldsForMarshal(fields);
			fields.Add(new WebEventFieldData("ViewStateExceptionMessage", this.ViewStateException.Message, WebEventFieldType.String));
			fields.Add(new WebEventFieldData("RemoteAddress", this.ViewStateException.RemoteAddress, WebEventFieldType.String));
			fields.Add(new WebEventFieldData("RemotePort", this.ViewStateException.RemotePort, WebEventFieldType.String));
			fields.Add(new WebEventFieldData("UserAgent", this.ViewStateException.UserAgent, WebEventFieldType.String));
			fields.Add(new WebEventFieldData("PersistedState", this.ViewStateException.PersistedState, WebEventFieldType.String));
			fields.Add(new WebEventFieldData("Path", this.ViewStateException.Path, WebEventFieldType.String));
			fields.Add(new WebEventFieldData("Referer", this.ViewStateException.Referer, WebEventFieldType.String));
		}

		// Token: 0x060015B1 RID: 5553 RVA: 0x00042D80 File Offset: 0x00040F80
		internal override void FormatToString(WebEventFormatter formatter, bool includeAppInfo)
		{
			base.FormatToString(formatter, includeAppInfo);
			formatter.AppendLine(string.Empty);
			formatter.AppendLine(WebBaseEvent.FormatResourceStringWithCache("Webevent_event_ViewStateException_information"));
			formatter.IndentationLevel++;
			formatter.AppendLine(WebBaseEvent.FormatResourceStringWithCache("Webevent_event_exception_message", this._viewStateException.Message));
			formatter.IndentationLevel--;
		}

		// Token: 0x04001647 RID: 5703
		private ViewStateException _viewStateException;
	}
}
