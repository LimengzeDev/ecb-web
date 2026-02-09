using System;

namespace System.Web.UI
{
	// Token: 0x0200029A RID: 666
	public interface ICallbackEventHandler
	{
		// Token: 0x06001F76 RID: 8054
		void RaiseCallbackEvent(string eventArgument);

		// Token: 0x06001F77 RID: 8055
		string GetCallbackResult();
	}
}
