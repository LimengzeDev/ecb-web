using System;
using System.Web.UI.WebControls;
using YunEdu.Common;

namespace Leave.Common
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

		// Token: 0x06000002 RID: 2 RVA: 0x000020A8 File Offset: 0x000002A8
		public static string GetStatusCode(string Value)
		{
			CommonEnum.StatusCode statusCode = (CommonEnum.StatusCode)Enum.Parse(typeof(CommonEnum.StatusCode), Value);
			return EnumDescription.GetDescription(statusCode);
		}

		// Token: 0x02000003 RID: 3
		public enum StatusCode
		{
			// Token: 0x04000002 RID: 2
			[EnumDescription("待提交")]
			ToSubmit = 1,
			// Token: 0x04000003 RID: 3
			[EnumDescription("待审核")]
			ToAudit,
			// Token: 0x04000004 RID: 4
			[EnumDescription("审核通过")]
			Approved,
			// Token: 0x04000005 RID: 5
			[EnumDescription("审核不通过")]
			NotAudit,
			// Token: 0x04000006 RID: 6
			[EnumDescription("申请销假")]
			Appliction_ResumptionFromLeave,
			// Token: 0x04000007 RID: 7
			[EnumDescription("销假完成")]
			ResumptionFromLeave
		}
	}
}
