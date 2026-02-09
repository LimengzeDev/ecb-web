using System;
using System.Data;
using System.Linq;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace NXWRZ.Web.NXWRZ
{
	// Token: 0x0200000D RID: 13
	public class JC_UserSelect : Page
	{
		// Token: 0x06000045 RID: 69 RVA: 0x0000A6AC File Offset: 0x000088AC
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
			this.GetArea();
			GetRecordByPageOrder.BindDropDownList(this.ddlGrade, null, "", "GradeName", "ID", "请选择年级", "");
			GetRecordByPageOrder.BindDropDownList(this.ddlClass, null, "", "ClassName", "ID", "请选择班级", "");
			if (!this.ac.RoleLevel.Contains(1.ToString()) && !this.ac.RoleLevel.Contains(2.ToString()) && !this.ac.RoleLevel.Contains(3.ToString()))
			{
				if (!base.IsPostBack)
				{
					this.BindGradeInfos(this._columnId);
					return;
				}
			}
			else if (!base.IsPostBack)
			{
				if (!string.IsNullOrEmpty(this._columnId))
				{
					this.BindGradeInfos(this._columnId);
				}
				this.tabDept.Visible = true;
				this.dept.Visible = true;
			}
		}

		// Token: 0x06000046 RID: 70 RVA: 0x0000A7FC File Offset: 0x000089FC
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
				if (!string.IsNullOrEmpty(text))
				{
					this.ddlGrade.SelectedValue = text;
				}
				GetRecordByPageOrder.BindDropDownList(this.ddlClass, null, "", "ClassName", "ID", "请选择班级", "");
			}
		}

		// Token: 0x06000047 RID: 71 RVA: 0x0000AAA4 File Offset: 0x00008CA4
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

		// Token: 0x06000048 RID: 72 RVA: 0x0000AC40 File Offset: 0x00008E40
		private void GetArea()
		{
			string columnPath = this.GetColumnPath();
			if (string.IsNullOrEmpty(columnPath))
			{
				return;
			}
			string[] array = columnPath.Split(new char[]
			{
				'|'
			});
			this.bllArea.BindAreaDropDown(this.S1, "", base.IsPostBack, "", "请选择市", "", false);
			this.bllArea.BindAreaDropDown(this.S2, "", base.IsPostBack, "", "请选择市", "", false);
			this.bllArea.BindAreaDropDown(this.S3, "", base.IsPostBack, "", "请选择市", "", false);
			this.bllArea.BindAreaDropDown(this.ddlChildSchool, "", base.IsPostBack, "", "请选择市", "", false);
			switch (array.Length)
			{
			case 1:
				this.bllArea.BindAreaDropDown(this.S1, array[0], base.IsPostBack, "", "请选择市", "", false);
				return;
			case 2:
				this.bllArea.BindAreaDropDown(this.S1, array[0], base.IsPostBack, array[1], "请选择市", "", false);
				this.bllArea.BindAreaDropDown(this.S2, array[1], base.IsPostBack, "", "请选择县区", "", false);
				return;
			case 3:
				this.bllArea.BindAreaDropDown(this.S1, array[0], base.IsPostBack, array[1], "请选择市", "", false);
				this.bllArea.BindAreaDropDown(this.S2, array[1], base.IsPostBack, array[2], "请选择县区", "", false);
				this.bllArea.BindAreaDropDown(this.S3, array[2], base.IsPostBack, "", "请选择学校", "", false);
				return;
			case 4:
				this.bllArea.BindAreaDropDown(this.S1, array[0], base.IsPostBack, array[1], "请选择市", "", false);
				this.bllArea.BindAreaDropDown(this.S2, array[1], base.IsPostBack, array[2], "请选择县区", "", false);
				this.bllArea.BindAreaDropDown(this.S3, array[2], base.IsPostBack, array[3], "请选择学校", "", false);
				if (!base.IsPostBack)
				{
					this.pnlSchool.Visible = false;
				}
				this.bllArea.BindAreaDropDown(this.ddlChildSchool, array[3], base.IsPostBack, "", "请选择学校", "", false);
				if (this.ddlChildSchool.Items.Count > 1)
				{
					this.ddlChildSchool.Items.Insert(1, new ListItem(this.S3.SelectedItem.Text, array[3]));
					if (!string.IsNullOrEmpty(this.hidChildSchool.Value))
					{
						this.ddlChildSchool.SelectedValue = this.hidChildSchool.Value;
						return;
					}
				}
				else if (!base.IsPostBack)
				{
					this.pnlSchool.Visible = false;
					return;
				}
				break;
			case 5:
				this.bllArea.BindAreaDropDown(this.S1, array[0], base.IsPostBack, array[1], "请选择市", "", false);
				this.bllArea.BindAreaDropDown(this.S2, array[1], base.IsPostBack, array[2], "请选择县区", "", false);
				this.bllArea.BindAreaDropDown(this.S3, array[2], base.IsPostBack, array[3], "请选择学校", "", false);
				this.pnlSchool.Visible = false;
				this.bllArea.BindAreaDropDown(this.ddlChildSchool, array[3], base.IsPostBack, array[4], "请选择附属学校", "", false);
				this.ddlChildSchool.Items.Insert(1, new ListItem(this.S3.SelectedItem.Text, array[3]));
				if (!base.IsPostBack)
				{
					this.pnlSchool.Visible = false;
				}
				break;
			default:
				return;
			}
		}

		// Token: 0x0400005A RID: 90
		private YunEdu.Model.BM_Areas modelArea = new YunEdu.Model.BM_Areas();

		// Token: 0x0400005B RID: 91
		private YunEdu.BLL.BM_Areas bllArea = new YunEdu.BLL.BM_Areas();

		// Token: 0x0400005C RID: 92
		private AdminCommonJC ac = new AdminCommonJC();

		// Token: 0x0400005D RID: 93
		public string _columnId = string.Empty;

		// Token: 0x0400005E RID: 94
		protected HtmlForm form1;

		// Token: 0x0400005F RID: 95
		protected HtmlGenericControl container;

		// Token: 0x04000060 RID: 96
		protected Panel pnlArea;

		// Token: 0x04000061 RID: 97
		protected Panel pnlSchool;

		// Token: 0x04000062 RID: 98
		protected DropDownList S1;

		// Token: 0x04000063 RID: 99
		protected DropDownList S2;

		// Token: 0x04000064 RID: 100
		protected DropDownList S3;

		// Token: 0x04000065 RID: 101
		protected DropDownList ddlChildSchool;

		// Token: 0x04000066 RID: 102
		protected HtmlGenericControl tabDept;

		// Token: 0x04000067 RID: 103
		protected DropDownList ddlGrade;

		// Token: 0x04000068 RID: 104
		protected DropDownList ddlClass;

		// Token: 0x04000069 RID: 105
		protected HtmlGenericControl dept;

		// Token: 0x0400006A RID: 106
		protected Panel pnlErrorInfos;

		// Token: 0x0400006B RID: 107
		protected Label lblInfos;

		// Token: 0x0400006C RID: 108
		protected HiddenField hidSchoolId;

		// Token: 0x0400006D RID: 109
		protected HiddenField hidChildSchool;
	}
}
