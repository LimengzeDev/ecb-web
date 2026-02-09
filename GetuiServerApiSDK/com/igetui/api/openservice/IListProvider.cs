using System;
using System.Collections.Generic;
using com.igetui.api.openservice.igetui;

namespace com.igetui.api.openservice
{
	// Token: 0x0200002E RID: 46
	public interface IListProvider
	{
		// Token: 0x060004BD RID: 1213
		List<Target> getClientList(int page);
	}
}
