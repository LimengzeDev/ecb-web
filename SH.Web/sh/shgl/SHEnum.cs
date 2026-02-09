using System;
using YunEdu.Common;

namespace SH.Web.sh.shgl
{
	// Token: 0x02000009 RID: 9
	public class SHEnum
	{
		// Token: 0x0200000A RID: 10
		public enum BuildingCharacter
		{
			// Token: 0x04000029 RID: 41
			[EnumDescription("男生宿舍")]
			Man = 1,
			// Token: 0x0400002A RID: 42
			[EnumDescription("女生宿舍")]
			Woman,
			// Token: 0x0400002B RID: 43
			[EnumDescription("教工宿舍")]
			Teacher
		}

		// Token: 0x0200000B RID: 11
		public enum RoomCharacter
		{
			// Token: 0x0400002D RID: 45
			[EnumDescription("学生")]
			Student = 1,
			// Token: 0x0400002E RID: 46
			[EnumDescription("教师")]
			Teacher
		}
	}
}
