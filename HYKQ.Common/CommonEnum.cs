using System;
using System.Web.UI.WebControls;
using YunEdu.Common;

namespace HYKQ.Common
{
	// Token: 0x02000002 RID: 2
	public class CommonEnum
	{
		// Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00000250
		public static string GetRemind_Description(string Remind_Value)
		{
			string result;
			try
			{
				CommonEnum.RemindType remindType = (CommonEnum.RemindType)Enum.Parse(typeof(CommonEnum.RemindType), Remind_Value);
				result = EnumDescription.GetDescription(remindType);
			}
			catch (Exception)
			{
				result = "";
			}
			return result;
		}

		// Token: 0x06000002 RID: 2 RVA: 0x000020A0 File Offset: 0x000002A0
		public static string GetSignInStatus_Description(string SignInStatus)
		{
			string result;
			try
			{
				CommonEnum.SignInStatus signInStatus = (CommonEnum.SignInStatus)Enum.Parse(typeof(CommonEnum.SignInStatus), SignInStatus);
				result = EnumDescription.GetDescription(signInStatus);
			}
			catch (Exception)
			{
				result = "";
			}
			return result;
		}

		// Token: 0x06000003 RID: 3 RVA: 0x000020F0 File Offset: 0x000002F0
		public static string GetSignOutStatus_Description(string SignOutStatus)
		{
			string result;
			try
			{
				CommonEnum.SignOutStatus signOutStatus = (CommonEnum.SignOutStatus)Enum.Parse(typeof(CommonEnum.RemindType), SignOutStatus);
				result = EnumDescription.GetDescription(signOutStatus);
			}
			catch (Exception)
			{
				result = "";
			}
			return result;
		}

		// Token: 0x06000004 RID: 4 RVA: 0x00002140 File Offset: 0x00000340
		public static void CheckBoxList(CheckBoxList cbxlist, Type obj)
		{
			cbxlist.DataSource = EnumDescription.GetFieldTexts(obj);
			cbxlist.DataValueField = "EnumValue";
			cbxlist.DataTextField = "EnumDisplayText";
			cbxlist.DataBind();
		}

		// Token: 0x06000005 RID: 5 RVA: 0x00002170 File Offset: 0x00000370
		public static void DropDownList(DropDownList ddlList, Type obj)
		{
			ddlList.DataSource = EnumDescription.GetFieldTexts(obj);
			ddlList.DataValueField = "EnumValue";
			ddlList.DataTextField = "EnumDisplayText";
			ddlList.DataBind();
			ddlList.Items.Insert(0, new ListItem("==请选择==", "-1"));
		}

		// Token: 0x02000003 RID: 3
		public enum RemindType
		{
			// Token: 0x04000002 RID: 2
			[EnumDescription("短信")]
			duanxin = 1,
			// Token: 0x04000003 RID: 3
			[EnumDescription("微信")]
			weixin
		}

		// Token: 0x02000004 RID: 4
		public enum SignInStatus
		{
			// Token: 0x04000005 RID: 5
			[EnumDescription("正常")]
			Normal = 1,
			// Token: 0x04000006 RID: 6
			[EnumDescription("迟到")]
			Late,
			// Token: 0x04000007 RID: 7
			[EnumDescription("缺卡")]
			Lack
		}

		// Token: 0x02000005 RID: 5
		public enum SignOutStatus
		{
			// Token: 0x04000009 RID: 9
			[EnumDescription("正常")]
			Normal = 1,
			// Token: 0x0400000A RID: 10
			[EnumDescription("早退")]
			Leave,
			// Token: 0x0400000B RID: 11
			[EnumDescription("缺卡")]
			Lack
		}
	}
}
