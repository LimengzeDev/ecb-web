using System;
using System.Collections;

namespace log4net.Repository.Hierarchy
{
	// Token: 0x020000D5 RID: 213
	internal sealed class ProvisionNode : ArrayList
	{
		// Token: 0x0600065B RID: 1627 RVA: 0x000183BC File Offset: 0x000173BC
		internal ProvisionNode(Logger log)
		{
			this.Add(log);
		}
	}
}
