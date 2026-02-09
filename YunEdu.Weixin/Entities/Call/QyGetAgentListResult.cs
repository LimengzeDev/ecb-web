using System;
using System.Collections.Generic;

namespace YunEdu.Weixin.Entities.Call
{
	// Token: 0x02000025 RID: 37
	[Serializable]
	public class QyGetAgentListResult : QyJsonResult
	{
		// Token: 0x0400014F RID: 335
		public List<QyGetAgentResult> agentlist = new List<QyGetAgentResult>();
	}
}
