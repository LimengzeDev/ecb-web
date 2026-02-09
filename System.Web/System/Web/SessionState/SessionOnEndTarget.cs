using System;
using System.Web.Util;

namespace System.Web.SessionState
{
	// Token: 0x02000133 RID: 307
	internal class SessionOnEndTarget
	{
		// Token: 0x06001258 RID: 4696 RVA: 0x000031C1 File Offset: 0x000013C1
		internal SessionOnEndTarget()
		{
		}

		// Token: 0x170005C0 RID: 1472
		// (get) Token: 0x06001259 RID: 4697 RVA: 0x00033057 File Offset: 0x00031257
		// (set) Token: 0x0600125A RID: 4698 RVA: 0x0003305F File Offset: 0x0003125F
		internal int SessionEndEventHandlerCount
		{
			get
			{
				return this._sessionEndEventHandlerCount;
			}
			set
			{
				this._sessionEndEventHandlerCount = value;
			}
		}

		// Token: 0x0600125B RID: 4699 RVA: 0x00033068 File Offset: 0x00031268
		internal void RaiseOnEnd(HttpSessionState sessionState)
		{
			if (this._sessionEndEventHandlerCount > 0)
			{
				HttpApplicationFactory.EndSession(sessionState, this, EventArgs.Empty);
			}
		}

		// Token: 0x0600125C RID: 4700 RVA: 0x00033080 File Offset: 0x00031280
		internal void RaiseSessionOnEnd(string id, SessionStateStoreData item)
		{
			HttpSessionStateContainer container = new HttpSessionStateContainer(id, item.Items, item.StaticObjects, item.Timeout, false, SessionStateModule.s_configCookieless, SessionStateModule.s_configMode, true);
			HttpSessionState sessionState = new HttpSessionState(container);
			if (HttpRuntime.ShutdownInProgress)
			{
				this.RaiseOnEnd(sessionState);
				return;
			}
			SessionOnEndTargetWorkItem @object = new SessionOnEndTargetWorkItem(this, sessionState);
			WorkItem.PostInternal(new WorkItemCallback(@object.RaiseOnEndCallback));
		}

		// Token: 0x04001436 RID: 5174
		internal int _sessionEndEventHandlerCount;
	}
}
