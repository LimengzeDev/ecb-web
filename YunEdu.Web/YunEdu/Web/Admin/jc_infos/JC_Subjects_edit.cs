using System;
using System.Data;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace YunEdu.Web.Admin.jc_infos
{
	// Token: 0x02000194 RID: 404
	public class JC_Subjects_edit : AdminCommonJC
	{
		// Token: 0x06000B98 RID: 2968 RVA: 0x000FDE64 File Offset: 0x000FC064
		protected void Page_Load(object sender, EventArgs e)
		{
			string classId = string.Empty;
			if (!string.IsNullOrEmpty(base.Request["ID"]))
			{
				classId = base.Request["ID"];
			}
			if (!base.IsPostBack)
			{
				this.BindDropDownData(classId);
			}
		}

		// Token: 0x06000B99 RID: 2969 RVA: 0x000FDEB0 File Offset: 0x000FC0B0
		private void GetModels(string classId)
		{
			this.modelClass = this.bllClass.GetModel(new Guid(classId));
			if (this.modelClass != null)
			{
				this.hidClassId.Value = this.modelClass.ID.ToString();
				this.modelGrade = this.bllGrade.GetModel(this.modelClass.GradeId);
				if (this.modelGrade != null)
				{
					this.hidGradeId.Value = this.modelGrade.ID.ToString();
					this.hidSchoolId.Value = this.modelGrade.SchoolColumnId.ToString();
					this.modelArea = this.bllArea.GetModel(Convert.ToInt32(this.hidSchoolId.Value));
				}
			}
		}

		// Token: 0x06000B9A RID: 2970 RVA: 0x000FDF90 File Offset: 0x000FC190
		private void BindDropDownData(string classId)
		{
			try
			{
				this.GetModels(classId);
				GetRecordByPageOrder.BindDropDownList(this.ddlSubjects, null, 28, "请选择", "");
				if (!string.IsNullOrEmpty(classId))
				{
					if (this.modelClass != null && this.modelGrade != null)
					{
						DataTable dataTable = this.bllGradeSubjectConfig.GetSubjectByClassID(this.modelClass.ID.ToString(), "", true).Tables[0];
						GetRecordByPageOrder.BindDropDownList(this.ddlSubjects, dataTable, "", "DictText", "DictValue", "请选择", "");
						if (dataTable == null || dataTable.Rows.Count == 0)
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

		// Token: 0x04001877 RID: 6263
		private YunEdu.BLL.JC_GradeSubjectConfig bllGradeSubjectConfig = new YunEdu.BLL.JC_GradeSubjectConfig();

		// Token: 0x04001878 RID: 6264
		private YunEdu.BLL.Site_Dictionary bllDictionary = new YunEdu.BLL.Site_Dictionary();

		// Token: 0x04001879 RID: 6265
		private YunEdu.BLL.BM_Areas bllArea = new YunEdu.BLL.BM_Areas();

		// Token: 0x0400187A RID: 6266
		private YunEdu.BLL.JC_ClassInfos bllClass = new YunEdu.BLL.JC_ClassInfos();

		// Token: 0x0400187B RID: 6267
		private YunEdu.BLL.JC_GradeInfos bllGrade = new YunEdu.BLL.JC_GradeInfos();

		// Token: 0x0400187C RID: 6268
		private YunEdu.Model.JC_ClassInfos modelClass = new YunEdu.Model.JC_ClassInfos();

		// Token: 0x0400187D RID: 6269
		private YunEdu.Model.JC_GradeInfos modelGrade = new YunEdu.Model.JC_GradeInfos();

		// Token: 0x0400187E RID: 6270
		private YunEdu.Model.BM_Areas modelArea = new YunEdu.Model.BM_Areas();

		// Token: 0x0400187F RID: 6271
		protected HtmlForm form1;

		// Token: 0x04001880 RID: 6272
		protected Label lblMeesage;

		// Token: 0x04001881 RID: 6273
		protected DropDownList ddlSubjects;

		// Token: 0x04001882 RID: 6274
		protected TextBox txtTeacher;

		// Token: 0x04001883 RID: 6275
		protected HiddenField hidTeacherNo;

		// Token: 0x04001884 RID: 6276
		protected HiddenField hidTName;

		// Token: 0x04001885 RID: 6277
		protected HiddenField hidSchoolId;

		// Token: 0x04001886 RID: 6278
		protected HiddenField hidClassId;

		// Token: 0x04001887 RID: 6279
		protected HiddenField hidGradeId;
	}
}
