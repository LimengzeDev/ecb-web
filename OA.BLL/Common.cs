using System;
using System.Web.UI.WebControls;
using YunEdu.Common;

namespace OA.BLL
{
	// Token: 0x0200000B RID: 11
	public class Common
	{
		// Token: 0x06000099 RID: 153 RVA: 0x0000B78C File Offset: 0x0000998C
		public static void DropDownList(DropDownList ddlSubjectCategory, Type obj)
		{
			ddlSubjectCategory.DataSource = EnumDescription.GetFieldTexts(obj);
			ddlSubjectCategory.DataValueField = "EnumValue";
			ddlSubjectCategory.DataTextField = "EnumDisplayText";
			ddlSubjectCategory.DataBind();
			ddlSubjectCategory.Items.Insert(0, new ListItem("==请选择==", "-1"));
		}

		// Token: 0x0600009A RID: 154 RVA: 0x0000B7DC File Offset: 0x000099DC
		public static string GetUserType(string Value)
		{
			Common.UserType userType = (Common.UserType)Enum.Parse(typeof(Common.UserType), Value);
			return EnumDescription.GetDescription(userType);
		}

		// Token: 0x0200000C RID: 12
		public enum MoneyState
		{
			// Token: 0x04000003 RID: 3
			[EnumDescription("未到账")]
			None,
			// Token: 0x04000004 RID: 4
			[EnumDescription("预付款")]
			Half,
			// Token: 0x04000005 RID: 5
			[EnumDescription("结款")]
			All
		}

		// Token: 0x0200000D RID: 13
		public enum ProjectState
		{
			// Token: 0x04000007 RID: 7
			[EnumDescription("未开始")]
			Before,
			// Token: 0x04000008 RID: 8
			[EnumDescription("进行中")]
			InProject,
			// Token: 0x04000009 RID: 9
			[EnumDescription("延期")]
			YanQi,
			// Token: 0x0400000A RID: 10
			[EnumDescription("超期")]
			ChaoQi,
			// Token: 0x0400000B RID: 11
			[EnumDescription("结项")]
			Finish
		}

		// Token: 0x0200000E RID: 14
		public enum UserType
		{
			// Token: 0x0400000D RID: 13
			[EnumDescription("总务维修员")]
			ZWrepair = 11,
			// Token: 0x0400000E RID: 14
			[EnumDescription("总务审核员")]
			ZWaudit,
			// Token: 0x0400000F RID: 15
			[EnumDescription("电教维修员")]
			DJrepair = 21,
			// Token: 0x04000010 RID: 16
			[EnumDescription("电教审核员")]
			DJaudit
		}
	}
}
