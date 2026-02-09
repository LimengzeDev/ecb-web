using System;
using System.Collections.Generic;
using YunEdu.Weixin.Entities.Json;

namespace YunEdu.Weixin.Entities.Call
{
	// Token: 0x0200003A RID: 58
	[Serializable]
	public class QyGetUserListResult : QyJsonResult
	{
		// Token: 0x0400018A RID: 394
		public List<QyUser> userlist = new List<QyUser>();
	}
}
