using System;

namespace System.Web.SessionState
{
	// Token: 0x02000132 RID: 306
	internal class SessionOnEndTargetWorkItem
	{
		// Token: 0x06001256 RID: 4694 RVA: 0x0003302E File Offset: 0x0003122E
		internal SessionOnEndTargetWorkItem(SessionOnEndTarget target, HttpSessionState sessionState)
		{
			this._target = target;
			this._sessionState = sessionState;
		}

		// Token: 0x06001257 RID: 4695 RVA: 0x00033044 File Offset: 0x00031244
		internal void RaiseOnEndCallback()
		{
			this._target.RaiseOnEnd(this._sessionState);
		}

		// Token: 0x04001434 RID: 5172
		private SessionOnEndTarget _target;

		// Token: 0x04001435 RID: 5173
		private HttpSessionState _sessionState;
	}
}
