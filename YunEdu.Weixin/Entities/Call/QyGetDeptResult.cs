using System;
using System.Collections.Generic;
using YunEdu.Weixin.Entities.Json;

namespace YunEdu.Weixin.Entities.Call
{
	// Token: 0x02000037 RID: 55
	[Serializable]
	public class QyGetDeptResult : QyJsonResult
	{
		// Token: 0x04000184 RID: 388
		public List<QyDepartment> department = new List<QyDepartment>();
	}
}
