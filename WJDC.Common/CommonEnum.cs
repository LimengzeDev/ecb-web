using System;
using System.Web.UI.WebControls;
using YunEdu.Common;

namespace WJDC.Common
{
	// Token: 0x02000002 RID: 2
	public class CommonEnum
	{
		// Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00000250
		public static void RadioButtonList(RadioButtonList rbtnListObject, Type obj)
		{
			rbtnListObject.DataSource = EnumDescription.GetFieldTexts(obj);
			rbtnListObject.DataValueField = "EnumValue";
			rbtnListObject.DataTextField = "EnumDisplayText";
			rbtnListObject.DataBind();
		}

		// Token: 0x06000002 RID: 2 RVA: 0x0000207F File Offset: 0x0000027F
		public static void CheckBoxList(CheckBoxList chklObject, Type obj)
		{
			chklObject.DataSource = EnumDescription.GetFieldTexts(obj);
			chklObject.DataValueField = "EnumValue";
			chklObject.DataTextField = "EnumDisplayText";
			chklObject.DataBind();
		}

		// Token: 0x02000003 RID: 3
		public enum ViewType
		{
			// Token: 0x04000002 RID: 2
			[EnumDescription("答卷前允许查看")]
			AnswerBefore_AllowSee = 1,
			// Token: 0x04000003 RID: 3
			[EnumDescription("答卷后允许查看")]
			AnswerAfter_AllowSee,
			// Token: 0x04000004 RID: 4
			[EnumDescription("不允许查看")]
			Not_AllowSee
		}

		// Token: 0x02000004 RID: 4
		public enum ItemType
		{
			// Token: 0x04000006 RID: 6
			[EnumDescription("问答题")]
			Question = 1,
			// Token: 0x04000007 RID: 7
			[EnumDescription("单选题")]
			Radio,
			// Token: 0x04000008 RID: 8
			[EnumDescription("不定项")]
			Check,
			// Token: 0x04000009 RID: 9
			[EnumDescription("投票单选题")]
			RadioVote,
			// Token: 0x0400000A RID: 10
			[EnumDescription("投票多选题")]
			CheckVote
		}

		// Token: 0x02000005 RID: 5
		public enum Status
		{
			// Token: 0x0400000C RID: 12
			[EnumDescription("未开始")]
			Not_At_The = 1,
			// Token: 0x0400000D RID: 13
			[EnumDescription("暂停")]
			Suspended,
			// Token: 0x0400000E RID: 14
			[EnumDescription("正常")]
			Normal,
			// Token: 0x0400000F RID: 15
			[EnumDescription("结束")]
			Over
		}

		// Token: 0x02000006 RID: 6
		public enum RoelObjects
		{
			// Token: 0x04000011 RID: 17
			[EnumDescription("学生")]
			Student = 7,
			// Token: 0x04000012 RID: 18
			[EnumDescription("教师")]
			AnswerAfter_AllowSee = 6
		}
	}
}
