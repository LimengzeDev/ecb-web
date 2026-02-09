using System;
using System.Diagnostics;
using System.Globalization;
using System.Threading;

namespace System.Web.Management
{
	// Token: 0x0200019D RID: 413
	public sealed class WebThreadInformation
	{
		// Token: 0x060015DF RID: 5599 RVA: 0x000435F4 File Offset: 0x000417F4
		internal WebThreadInformation(Exception exception)
		{
			this._threadId = Thread.CurrentThread.ManagedThreadId;
			this._accountName = HttpApplication.GetCurrentWindowsIdentityWithAssert().Name;
			if (exception != null)
			{
				this._stackTrace = new StackTrace(exception, true).ToString();
				this._isImpersonating = exception.Data.Contains("ASPIMPERSONATING");
				return;
			}
			this._stackTrace = string.Empty;
			this._isImpersonating = false;
		}

		// Token: 0x17000676 RID: 1654
		// (get) Token: 0x060015E0 RID: 5600 RVA: 0x00043665 File Offset: 0x00041865
		public int ThreadID
		{
			get
			{
				return this._threadId;
			}
		}

		// Token: 0x17000677 RID: 1655
		// (get) Token: 0x060015E1 RID: 5601 RVA: 0x0004366D File Offset: 0x0004186D
		public string ThreadAccountName
		{
			get
			{
				return this._accountName;
			}
		}

		// Token: 0x17000678 RID: 1656
		// (get) Token: 0x060015E2 RID: 5602 RVA: 0x00043675 File Offset: 0x00041875
		public string StackTrace
		{
			get
			{
				return this._stackTrace;
			}
		}

		// Token: 0x17000679 RID: 1657
		// (get) Token: 0x060015E3 RID: 5603 RVA: 0x0004367D File Offset: 0x0004187D
		public bool IsImpersonating
		{
			get
			{
				return this._isImpersonating;
			}
		}

		// Token: 0x060015E4 RID: 5604 RVA: 0x00043688 File Offset: 0x00041888
		public void FormatToString(WebEventFormatter formatter)
		{
			formatter.AppendLine(WebBaseEvent.FormatResourceStringWithCache("Webevent_event_thread_id", this.ThreadID.ToString(CultureInfo.InstalledUICulture)));
			formatter.AppendLine(WebBaseEvent.FormatResourceStringWithCache("Webevent_event_thread_account_name", this.ThreadAccountName));
			if (this.IsImpersonating)
			{
				formatter.AppendLine(WebBaseEvent.FormatResourceStringWithCache("Webevent_event_is_impersonating"));
			}
			else
			{
				formatter.AppendLine(WebBaseEvent.FormatResourceStringWithCache("Webevent_event_is_not_impersonating"));
			}
			formatter.AppendLine(WebBaseEvent.FormatResourceStringWithCache("Webevent_event_stack_trace", this.StackTrace));
		}

		// Token: 0x04001663 RID: 5731
		private int _threadId;

		// Token: 0x04001664 RID: 5732
		private string _accountName;

		// Token: 0x04001665 RID: 5733
		private string _stackTrace;

		// Token: 0x04001666 RID: 5734
		private bool _isImpersonating;

		// Token: 0x04001667 RID: 5735
		internal const string IsImpersonatingKey = "ASPIMPERSONATING";
	}
}
