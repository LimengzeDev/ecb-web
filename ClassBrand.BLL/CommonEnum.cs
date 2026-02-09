using System;
using System.Web.UI.WebControls;
using YunEdu.Common;

namespace ClassBrand.BLL
{
	// Token: 0x02000002 RID: 2
	public class CommonEnum
	{
		// Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00000250
		public static void DropDownList(DropDownList ddlListObject, Type obj)
		{
			ddlListObject.DataSource = EnumDescription.GetFieldTexts(obj);
			ddlListObject.DataValueField = "EnumValue";
			ddlListObject.DataTextField = "EnumDisplayText";
			ddlListObject.DataBind();
			ddlListObject.Items.Insert(0, new ListItem("==请选择==", ""));
		}

		// Token: 0x02000003 RID: 3
		public enum KQStatus
		{
			// Token: 0x04000002 RID: 2
			[EnumDescription("正常")]
			normal = 1,
			// Token: 0x04000003 RID: 3
			[EnumDescription("迟到")]
			late,
			// Token: 0x04000004 RID: 4
			[EnumDescription("缺席")]
			absence,
			// Token: 0x04000005 RID: 5
			[EnumDescription("请假")]
			leave
		}

		// Token: 0x02000004 RID: 4
		public enum WeekDay
		{
			// Token: 0x04000007 RID: 7
			[EnumDescription("星期一")]
			Monday = 1,
			// Token: 0x04000008 RID: 8
			[EnumDescription("星期二")]
			Tuesday,
			// Token: 0x04000009 RID: 9
			[EnumDescription("星期三")]
			Wednesday,
			// Token: 0x0400000A RID: 10
			[EnumDescription("星期四")]
			Thursday,
			// Token: 0x0400000B RID: 11
			[EnumDescription("星期五")]
			Friday,
			// Token: 0x0400000C RID: 12
			[EnumDescription("星期六")]
			Saturday,
			// Token: 0x0400000D RID: 13
			[EnumDescription("星期天")]
			Sunday
		}
	}
}
