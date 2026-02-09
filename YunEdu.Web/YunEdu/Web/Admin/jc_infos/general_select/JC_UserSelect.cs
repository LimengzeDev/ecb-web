using System;
using System.Data;
using System.Linq;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using XYArea.Basic;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace YunEdu.Web.Admin.jc_infos.general_select
{
	// Token: 0x02000059 RID: 89
	public class JC_UserSelect : Page
	{
		// Token: 0x06000227 RID: 551 RVA: 0x0002A1FC File Offset: 0x000283FC
		protected void Page_Load(object sender, EventArgs e)
		{
			if (base.Request.QueryString["columnId"] != null)
			{
				this._columnId = base.Request.QueryString["columnId"];
			}
			else
			{
				this._columnId = this.ac.modelAreaUser.ColumnID.ToString();
			}
			GetRecordByPageOrder.BindDropDownList(this.ddlGrade, null, "", "GradeName", "ID", "请选择年级", "");
			GetRecordByPageOrder.BindDropDownList(this.ddlGradeParent, null, "", "GradeName", "ID", "请选择年级", "");
			GetRecordByPageOrder.BindDropDownList(this.ddlClass, null, "", "ClassName", "ID", "请选择班级", "");
			GetRecordByPageOrder.BindDropDownList(this.ddlClassParent, null, "", "ClassName", "ID", "请选择班级", "");
			if (!base.IsPostBack)
			{
				YunEdu.Model.BM_Areas model = this.bllArea.GetModel(int.Parse(this._columnId));
				string[] source = new YunEdu.BLL.aspnet_Roles().GetRoleLevel(new Guid(this.ac.UserId)).Split(new char[]
				{
					','
				});
				this._roleLevel = source.Max<string>();
				this.Area_Basic1.DefaultColumnPath = model.ColumnPath;
				this.Area_Basic1.CurrentColumnPath = model.ColumnPath;
				if (!source.Contains(1.ToString()) && !source.Contains(2.ToString()) && !source.Contains(3.ToString()))
				{
					this.BindGradeInfos(this._columnId);
					this.tabDept.Visible = false;
					this.dept.Visible = false;
					this.tabRoles.Visible = false;
					this.role.Visible = false;
					return;
				}
				this.tabDept.Visible = true;
				this.dept.Visible = true;
				this.tabRoles.Visible = true;
				this.role.Visible = true;
			}
		}

		// Token: 0x06000228 RID: 552 RVA: 0x0002A410 File Offset: 0x00028610
		private void BindGradeInfos(string schoolId)
		{
			YunEdu.BLL.JC_GradeInfos jc_GradeInfos = new YunEdu.BLL.JC_GradeInfos();
			string text = string.Empty;
			DataSet dataSet = new DataSet();
			if (this.ac.RoleLevel.Contains(4.ToString()) || this.ac.RoleLevel.Contains(3.ToString()) || this.ac.RoleLevel.Contains(2.ToString()) || this.ac.RoleLevel.Contains(1.ToString()))
			{
				dataSet = jc_GradeInfos.GetGradeBySchoolYear(this._columnId, this.ac.ModelTermInfos(this._columnId).SchoolYear);
			}
			else if (this.ac.RoleLevel.Contains(6.ToString()))
			{
				dataSet = new YunEdu.BLL.JC_Subjects().GetTeachGrade(int.Parse(schoolId), this.ac.UserName);
			}
			else if (this.ac.RoleLevel.Contains(8.ToString()))
			{
				string text2 = this.ac.UserName;
				text2 = text2.Substring(0, text2.Length - 1);
				YunEdu.Model.JC_StudentInfos modelByUserName = new YunEdu.BLL.JC_StudentInfos().GetModelByUserName(text2);
				if (modelByUserName != null)
				{
					text = modelByUserName.GradeID.ToString();
					dataSet = jc_GradeInfos.GetList("ID='" + modelByUserName.GradeID.ToString() + "'");
				}
			}
			else if (this.ac.RoleLevel.Contains(7.ToString()))
			{
				YunEdu.Model.JC_StudentInfos model = new YunEdu.BLL.JC_StudentInfos().GetModel(new Guid(this.ac.UserId));
				if (model != null)
				{
					text = model.GradeID.ToString();
					dataSet = jc_GradeInfos.GetList("ID='" + model.GradeID.ToString() + "'");
				}
			}
			else
			{
				dataSet = jc_GradeInfos.GetGradeBySchoolYear(this._columnId, this.ac.ModelTermInfos(this._columnId).SchoolYear);
			}
			if (dataSet != null && dataSet.Tables.Count > 0)
			{
				GetRecordByPageOrder.BindDropDownList(this.ddlGrade, dataSet.Tables[0], "", "GradeName", "ID", "请选择年级", "");
				GetRecordByPageOrder.BindDropDownList(this.ddlGradeParent, dataSet.Tables[0], "", "GradeName", "ID", "请选择年级", "");
				if (!string.IsNullOrEmpty(text))
				{
					this.ddlGrade.SelectedValue = text;
					this.ddlGradeParent.SelectedValue = text;
				}
				GetRecordByPageOrder.BindDropDownList(this.ddlClass, null, "", "ClassName", "ID", "请选择班级", "");
				GetRecordByPageOrder.BindDropDownList(this.ddlClassParent, null, "", "ClassName", "ID", "请选择班级", "");
			}
		}

		// Token: 0x06000229 RID: 553 RVA: 0x0002A720 File Offset: 0x00028920
		private string GetColumnPath()
		{
			string result = "";
			if (!base.IsPostBack)
			{
				if (string.IsNullOrEmpty(this._columnId))
				{
					result = this.ac.modelAreaUser.ColumnPath;
					this.hidSchoolId.Value = this.ac.modelAreaUser.ColumnID.ToString();
				}
				else
				{
					this.modelArea = this.bllArea.GetModel(int.Parse(this._columnId));
					if (this.modelArea != null)
					{
						result = this.modelArea.ColumnPath;
						this.hidSchoolId.Value = this.modelArea.ColumnID.ToString();
					}
				}
			}
			else if (string.IsNullOrEmpty(this.hidSchoolId.Value))
			{
				if (string.IsNullOrEmpty(this._columnId))
				{
					result = this.ac.modelAreaUser.ColumnPath;
					this.hidSchoolId.Value = this.ac.modelAreaUser.ColumnID.ToString();
				}
				else
				{
					this.modelArea = this.bllArea.GetModel(int.Parse(this._columnId));
					if (this.modelArea != null)
					{
						result = this.modelArea.ColumnPath;
						this.hidSchoolId.Value = this.modelArea.ColumnID.ToString();
					}
				}
			}
			else
			{
				this.modelArea = this.bllArea.GetModel(int.Parse(this.hidSchoolId.Value));
				if (this.modelArea != null)
				{
					result = this.modelArea.ColumnPath;
				}
			}
			return result;
		}

		// Token: 0x04000468 RID: 1128
		private YunEdu.Model.BM_Areas modelArea = new YunEdu.Model.BM_Areas();

		// Token: 0x04000469 RID: 1129
		private YunEdu.BLL.BM_Areas bllArea = new YunEdu.BLL.BM_Areas();

		// Token: 0x0400046A RID: 1130
		private AdminCommonJC ac = new AdminCommonJC();

		// Token: 0x0400046B RID: 1131
		public string _columnId = string.Empty;

		// Token: 0x0400046C RID: 1132
		public string _roleLevel = string.Empty;

		// Token: 0x0400046D RID: 1133
		protected HtmlForm form1;

		// Token: 0x0400046E RID: 1134
		protected HtmlGenericControl container;

		// Token: 0x0400046F RID: 1135
		protected Panel pnlArea;

		// Token: 0x04000470 RID: 1136
		protected Area_Basic Area_Basic1;

		// Token: 0x04000471 RID: 1137
		protected HtmlGenericControl tabDept;

		// Token: 0x04000472 RID: 1138
		protected HtmlGenericControl tabRoles;

		// Token: 0x04000473 RID: 1139
		protected DropDownList ddlGrade;

		// Token: 0x04000474 RID: 1140
		protected DropDownList ddlClass;

		// Token: 0x04000475 RID: 1141
		protected DropDownList ddlGradeParent;

		// Token: 0x04000476 RID: 1142
		protected DropDownList ddlClassParent;

		// Token: 0x04000477 RID: 1143
		protected HtmlGenericControl dept;

		// Token: 0x04000478 RID: 1144
		protected HtmlGenericControl role;

		// Token: 0x04000479 RID: 1145
		protected Panel pnlErrorInfos;

		// Token: 0x0400047A RID: 1146
		protected Label lblInfos;

		// Token: 0x0400047B RID: 1147
		protected HiddenField hidSchoolId;

		// Token: 0x0400047C RID: 1148
		protected HiddenField hidChildSchool;
	}
}
