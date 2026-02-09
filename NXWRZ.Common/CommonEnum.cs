using System;
using System.Web.UI.WebControls;
using YunEdu.Common;

namespace NXWRZ.Common
{
	// Token: 0x02000002 RID: 2
	public class CommonEnum
	{
		// Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00000250
		public static void DropDownList(DropDownList ddlListObject, Type obj, bool _judge)
		{
			ddlListObject.DataSource = EnumDescription.GetFieldTexts(obj);
			ddlListObject.DataValueField = "EnumValue";
			ddlListObject.DataTextField = "EnumDisplayText";
			ddlListObject.DataBind();
			if (_judge)
			{
				ddlListObject.Items.Insert(0, new ListItem("==请选择==", ""));
			}
		}

		// Token: 0x06000002 RID: 2 RVA: 0x000020A3 File Offset: 0x000002A3
		public static void RadioButtonList(RadioButtonList rbtnListObject, Type obj)
		{
			rbtnListObject.DataSource = EnumDescription.GetFieldTexts(obj);
			rbtnListObject.DataValueField = "EnumValue";
			rbtnListObject.DataTextField = "EnumDisplayText";
			rbtnListObject.DataBind();
		}

		// Token: 0x06000003 RID: 3 RVA: 0x000020D0 File Offset: 0x000002D0
		public string GetItemType_Description(string ItemType_Value)
		{
			CommonEnum.ItemType itemType = (CommonEnum.ItemType)Enum.Parse(typeof(CommonEnum.ItemType), ItemType_Value);
			return EnumDescription.GetDescription(itemType);
		}

		// Token: 0x06000004 RID: 4 RVA: 0x00002100 File Offset: 0x00000300
		public string GetSortType_Value_Description(string SortType_Value)
		{
			CommonEnum.SortType sortType = (CommonEnum.SortType)Enum.Parse(typeof(CommonEnum.SortType), SortType_Value);
			return EnumDescription.GetDescription(sortType);
		}

		// Token: 0x06000005 RID: 5 RVA: 0x00002130 File Offset: 0x00000330
		public string GetCategory_Value_Description(string Category_Value)
		{
			CommonEnum.Category category = (CommonEnum.Category)Enum.Parse(typeof(CommonEnum.Category), Category_Value);
			return EnumDescription.GetDescription(category);
		}

		// Token: 0x02000003 RID: 3
		public enum ItemType
		{
			// Token: 0x04000002 RID: 2
			[EnumDescription("分数")]
			Grades = 1
		}

		// Token: 0x02000004 RID: 4
		public enum SortType
		{
			// Token: 0x04000004 RID: 4
			[EnumDescription("升序")]
			sx,
			// Token: 0x04000005 RID: 5
			[EnumDescription("降序")]
			jx
		}

		// Token: 0x02000005 RID: 5
		public enum Category
		{
			// Token: 0x04000007 RID: 7
			[EnumDescription("校务日志")]
			xwrz
		}

		// Token: 0x02000006 RID: 6
		public enum PushType
		{
			// Token: 0x04000009 RID: 9
			[EnumDescription("日报")]
			Day = 1,
			// Token: 0x0400000A RID: 10
			[EnumDescription("周报")]
			Week,
			// Token: 0x0400000B RID: 11
			[EnumDescription("月报")]
			Month,
			// Token: 0x0400000C RID: 12
			[EnumDescription("班主任考核")]
			ClassTeacher
		}
	}
}
