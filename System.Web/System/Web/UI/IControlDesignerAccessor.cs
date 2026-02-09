using System;
using System.Collections;

namespace System.Web.UI
{
	// Token: 0x0200029C RID: 668
	public interface IControlDesignerAccessor
	{
		// Token: 0x170008B4 RID: 2228
		// (get) Token: 0x06001F79 RID: 8057
		IDictionary UserData { get; }

		// Token: 0x06001F7A RID: 8058
		IDictionary GetDesignModeState();

		// Token: 0x06001F7B RID: 8059
		void SetDesignModeState(IDictionary data);

		// Token: 0x06001F7C RID: 8060
		void SetOwnerControl(Control owner);
	}
}
