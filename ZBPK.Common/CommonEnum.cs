using System;
using System.Web.UI.WebControls;
using YunEdu.Common;

namespace ZBPK.Common
{
	// Token: 0x02000002 RID: 2
	public class CommonEnum
	{
		// Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00000250
		public static void DropDownList(DropDownList ddlSubjectCategory, Type obj)
		{
			ddlSubjectCategory.DataSource = EnumDescription.GetFieldTexts(obj);
			ddlSubjectCategory.DataValueField = "EnumValue";
			ddlSubjectCategory.DataTextField = "EnumDisplayText";
			ddlSubjectCategory.DataBind();
			ddlSubjectCategory.Items.Insert(0, new ListItem("==请选择==", "-1"));
		}

		// Token: 0x06000002 RID: 2 RVA: 0x000020A6 File Offset: 0x000002A6
		public static void CheckBoxList(CheckBoxList Cboxlist, Type obj)
		{
			Cboxlist.DataSource = EnumDescription.GetFieldTexts(obj);
			Cboxlist.DataValueField = "EnumValue";
			Cboxlist.DataTextField = "EnumDisplayText";
			Cboxlist.DataBind();
		}

		// Token: 0x06000003 RID: 3 RVA: 0x000020D8 File Offset: 0x000002D8
		public static string GetSubjectCategory(string Value)
		{
			CommonEnum.SubjectCategory subjectCategory = (CommonEnum.SubjectCategory)Enum.Parse(typeof(CommonEnum.SubjectCategory), Value);
			return EnumDescription.GetDescription(subjectCategory);
		}

		// Token: 0x02000003 RID: 3
		public enum Category
		{
			// Token: 0x04000002 RID: 2
			[EnumDescription("早读")]
			MonrningReading = 1,
			// Token: 0x04000003 RID: 3
			[EnumDescription("晚读")]
			EveningReading,
			// Token: 0x04000004 RID: 4
			[EnumDescription("课间操")]
			MorningExercise,
			// Token: 0x04000005 RID: 5
			[EnumDescription("眼保健操")]
			EyeExercises,
			// Token: 0x04000006 RID: 6
			[EnumDescription("科目")]
			Subject
		}

		// Token: 0x02000004 RID: 4
		public enum SubjectCategory
		{
			// Token: 0x04000008 RID: 8
			[EnumDescription("必修")]
			Required = 1,
			// Token: 0x04000009 RID: 9
			[EnumDescription("选修")]
			Elective
		}

		// Token: 0x02000005 RID: 5
		public enum FBRule
		{
			// Token: 0x0400000B RID: 11
			[EnumDescription("选课")]
			Course = 1,
			// Token: 0x0400000C RID: 12
			[EnumDescription("成绩")]
			Success,
			// Token: 0x0400000D RID: 13
			[EnumDescription("随机")]
			Random,
			// Token: 0x0400000E RID: 14
			[EnumDescription("方差")]
			Variance,
			// Token: 0x0400000F RID: 15
			[EnumDescription("平均分")]
			Average
		}
	}
}
