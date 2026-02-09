using System;
using System.Web.UI.WebControls;
using YunEdu.Common;

namespace DBSX.Common
{
	// Token: 0x02000002 RID: 2
	public class CommonEnum
	{
		// Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00000250
		public static void DropDownList(DropDownList DropDownList, Type obj)
		{
			DropDownList.DataSource = EnumDescription.GetFieldTexts(obj);
			DropDownList.DataValueField = "EnumValue";
			DropDownList.DataTextField = "EnumDisplayText";
			DropDownList.DataBind();
			DropDownList.Items.Insert(0, new ListItem("==请选择==", "-1"));
		}

		// Token: 0x02000003 RID: 3
		public enum Category
		{
			// Token: 0x04000002 RID: 2
			[EnumDescription("工作")]
			Work = 1,
			// Token: 0x04000003 RID: 3
			[EnumDescription("会议")]
			Conference,
			// Token: 0x04000004 RID: 4
			[EnumDescription("外出事项")]
			GoOut
		}

		// Token: 0x02000004 RID: 4
		public enum Level
		{
			// Token: 0x04000006 RID: 6
			[EnumDescription("下发")]
			Lower = 1,
			// Token: 0x04000007 RID: 7
			[EnumDescription("个人")]
			Single,
			// Token: 0x04000008 RID: 8
			[EnumDescription("系统提示")]
			Hint
		}
	}
}
