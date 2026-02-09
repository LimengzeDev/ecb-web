using System;
using System.Data;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace ECB.PC.Web.ECB.PC
{
	// Token: 0x02000090 RID: 144
	public class JC_Subjects_edit : AdminCommonJC
	{
		// Token: 0x060003A5 RID: 933 RVA: 0x00046B18 File Offset: 0x00044D18
		protected void Page_Load(object sender, EventArgs e)
		{
			string classId = string.Empty;
			bool flag = !string.IsNullOrEmpty(base.Request["ID"]);
			if (flag)
			{
				classId = base.Request["ID"];
			}
			bool flag2 = !base.IsPostBack;
			if (flag2)
			{
				this.BindDropDownData(classId);
			}
		}

		// Token: 0x060003A6 RID: 934 RVA: 0x00046B74 File Offset: 0x00044D74
		private void GetModels(string classId)
		{
			this.modelClass = this.bllClass.GetModel(new Guid(classId));
			bool flag = this.modelClass != null;
			if (flag)
			{
				this.hidClassId.Value = this.modelClass.ID.ToString();
				this.modelGrade = this.bllGrade.GetModel(this.modelClass.GradeId);
				bool flag2 = this.modelGrade != null;
				if (flag2)
				{
					this.hidGradeId.Value = this.modelGrade.ID.ToString();
					this.hidSchoolId.Value = this.modelGrade.SchoolColumnId.ToString();
					this.modelArea = this.bllArea.GetModel(Convert.ToInt32(this.hidSchoolId.Value));
				}
			}
		}

		// Token: 0x060003A7 RID: 935 RVA: 0x00046C68 File Offset: 0x00044E68
		private void BindDropDownData(string classId)
		{
			try
			{
				this.GetModels(classId);
				GetRecordByPageOrder.BindDropDownList(this.ddlSubjects, null, 28, "请选择", "");
				bool flag = string.IsNullOrEmpty(classId);
				if (!flag)
				{
					bool flag2 = this.modelClass != null && this.modelGrade != null;
					if (flag2)
					{
						DataTable dataTable = this.bllGradeSubjectConfig.GetSubjectByClassID(this.modelClass.ID.ToString(), "", true).Tables[0];
						GetRecordByPageOrder.BindDropDownList(this.ddlSubjects, dataTable, "", "DictText", "DictValue", "请选择", "");
						bool flag3 = dataTable == null || dataTable.Rows.Count == 0;
						if (flag3)
						{
							this.lblMeesage.Text = "当前班级所在年级未设置科目信息，请设置相关信息后再继续！";
						}
					}
					else
					{
						this.lblMeesage.Text = "当前班级不属于任何年级，不能添加任课老师！";
					}
				}
			}
			catch (Exception)
			{
			}
		}

		// Token: 0x0400081F RID: 2079
		private YunEdu.BLL.JC_GradeSubjectConfig bllGradeSubjectConfig = new YunEdu.BLL.JC_GradeSubjectConfig();

		// Token: 0x04000820 RID: 2080
		private YunEdu.BLL.Site_Dictionary bllDictionary = new YunEdu.BLL.Site_Dictionary();

		// Token: 0x04000821 RID: 2081
		private YunEdu.BLL.BM_Areas bllArea = new YunEdu.BLL.BM_Areas();

		// Token: 0x04000822 RID: 2082
		private YunEdu.BLL.JC_ClassInfos bllClass = new YunEdu.BLL.JC_ClassInfos();

		// Token: 0x04000823 RID: 2083
		private YunEdu.BLL.JC_GradeInfos bllGrade = new YunEdu.BLL.JC_GradeInfos();

		// Token: 0x04000824 RID: 2084
		private YunEdu.Model.JC_ClassInfos modelClass = new YunEdu.Model.JC_ClassInfos();

		// Token: 0x04000825 RID: 2085
		private YunEdu.Model.JC_GradeInfos modelGrade = new YunEdu.Model.JC_GradeInfos();

		// Token: 0x04000826 RID: 2086
		private YunEdu.Model.BM_Areas modelArea = new YunEdu.Model.BM_Areas();

		// Token: 0x04000827 RID: 2087
		protected HtmlForm form1;

		// Token: 0x04000828 RID: 2088
		protected Label lblMeesage;

		// Token: 0x04000829 RID: 2089
		protected DropDownList ddlSubjects;

		// Token: 0x0400082A RID: 2090
		protected TextBox txtTeacher;

		// Token: 0x0400082B RID: 2091
		protected HiddenField hidTeacherNo;

		// Token: 0x0400082C RID: 2092
		protected HiddenField hidTName;

		// Token: 0x0400082D RID: 2093
		protected HiddenField hidSchoolId;

		// Token: 0x0400082E RID: 2094
		protected HiddenField hidClassId;

		// Token: 0x0400082F RID: 2095
		protected HiddenField hidGradeId;
	}
}
