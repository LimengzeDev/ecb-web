using System;
using System.Data;
using System.Linq;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace YunEdu.Web.Admin.jc_infos
{
	// Token: 0x0200005B RID: 91
	public class JC_Holiday : AdminCommonJC
	{
		// Token: 0x06000236 RID: 566 RVA: 0x0002B240 File Offset: 0x00029440
		protected void Page_Load(object sender, EventArgs e)
		{
			this.GetArea();
		}

		// Token: 0x06000237 RID: 567 RVA: 0x0002B248 File Offset: 0x00029448
		private void GetArea()
		{
			string columnPath;
			if (!base.IsPostBack)
			{
				columnPath = base.modelAreaUser.ColumnPath;
				this.hidSchoolId.Value = base.modelAreaUser.ColumnID.ToString();
			}
			else
			{
				if (string.IsNullOrEmpty(this.hidSchoolId.Value))
				{
					return;
				}
				this.modeArea = this.bllArea.GetModel(int.Parse(this.hidSchoolId.Value));
				if (this.modeArea == null)
				{
					return;
				}
				columnPath = this.modeArea.ColumnPath;
			}
			if (string.IsNullOrEmpty(columnPath))
			{
				return;
			}
			string[] array = columnPath.Split(new char[]
			{
				'|'
			});
			switch (array.Length)
			{
			case 1:
				this.bllArea.BindAreaDropDown(this.S1, array[0], base.IsPostBack, "", "请选择市", "", false);
				break;
			case 2:
				this.bllArea.BindAreaDropDown(this.S1, array[0], base.IsPostBack, array[1], "请选择市", "", false);
				this.bllArea.BindAreaDropDown(this.S2, array[1], base.IsPostBack, "", "请选择县区", "", false);
				break;
			case 3:
				this.bllArea.BindAreaDropDown(this.S1, array[0], base.IsPostBack, array[1], "请选择市", "", false);
				this.bllArea.BindAreaDropDown(this.S2, array[1], base.IsPostBack, array[2], "请选择县区", "", false);
				this.bllArea.BindAreaDropDown(this.S3, array[2], base.IsPostBack, "", "请选择学校", "", false);
				break;
			case 4:
				this.bllArea.BindAreaDropDown(this.S1, array[0], base.IsPostBack, array[1], "请选择市", "", false);
				this.bllArea.BindAreaDropDown(this.S2, array[1], base.IsPostBack, array[2], "请选择县区", "", false);
				this.bllArea.BindAreaDropDown(this.S3, array[2], base.IsPostBack, array[3], "请选择学校", "", false);
				this.bllArea.BindAreaDropDown(this.ddlChildSchool, array[3], base.IsPostBack, "", "请选择学校", "", false);
				if (this.ddlChildSchool.Items.Count > 1)
				{
					this.ddlChildSchool.Items.Insert(1, new ListItem(this.S3.SelectedItem.Text, array[3]));
					if (!string.IsNullOrEmpty(this.hidSchoolId.Value))
					{
						this.ddlChildSchool.SelectedValue = this.hidSchoolId.Value;
					}
				}
				else
				{
					this.PnlSchool.Visible = false;
				}
				break;
			case 5:
				this.bllArea.BindAreaDropDown(this.S1, array[0], base.IsPostBack, array[1], "请选择市", "", false);
				this.bllArea.BindAreaDropDown(this.S2, array[1], base.IsPostBack, array[2], "请选择县区", "", false);
				this.bllArea.BindAreaDropDown(this.S3, array[2], base.IsPostBack, array[3], "请选择学校", "", false);
				this.bllArea.BindAreaDropDown(this.ddlChildSchool, array[3], base.IsPostBack, array[4], "请选择附属学校", "", false);
				this.ddlChildSchool.Items.Insert(1, new ListItem(this.S3.SelectedItem.Text, array[3]));
				this.PnlSchool.Visible = false;
				break;
			}
			DataTable dt = this.bllTermInfos.GetList("SchoolColumnId=" + this.hidSchoolId.Value).Tables[0];
			dt = this.bllGrade.GetGradeBySchoolYear(this.hidSchoolId.Value.ToString(), base.ModelTermInfos(this.hidSchoolId.Value).SchoolYear).Tables[0];
			if (base.RoleLevel.Contains(6.ToString()) && !base.RoleLevel.Contains(4.ToString()))
			{
				dt = new YunEdu.BLL.JC_Subjects().GetTeachGrade(int.Parse(this.hidSchoolId.Value), base.UserName).Tables[0];
			}
			GetRecordByPageOrder.BindDropDownList(this.ddlGrade, dt, "", "GradeName", "ID", "请选择年级", "");
			if (!string.IsNullOrEmpty(this.hidGradeId.Value))
			{
				this.ddlGrade.SelectedValue = this.hidGradeId.Value;
			}
		}

		// Token: 0x04000493 RID: 1171
		private YunEdu.BLL.BM_Areas bllArea = new YunEdu.BLL.BM_Areas();

		// Token: 0x04000494 RID: 1172
		private YunEdu.Model.BM_Areas modeArea = new YunEdu.Model.BM_Areas();

		// Token: 0x04000495 RID: 1173
		private YunEdu.BLL.JC_GradeInfos bllGrade = new YunEdu.BLL.JC_GradeInfos();

		// Token: 0x04000496 RID: 1174
		private YunEdu.BLL.JC_TermInfos bllTermInfos = new YunEdu.BLL.JC_TermInfos();

		// Token: 0x04000497 RID: 1175
		protected HtmlForm form1;

		// Token: 0x04000498 RID: 1176
		protected HiddenField hidSchoolId;

		// Token: 0x04000499 RID: 1177
		protected HiddenField hidGradeId;

		// Token: 0x0400049A RID: 1178
		protected Panel PnlSchool;

		// Token: 0x0400049B RID: 1179
		protected DropDownList S1;

		// Token: 0x0400049C RID: 1180
		protected DropDownList S2;

		// Token: 0x0400049D RID: 1181
		protected DropDownList S3;

		// Token: 0x0400049E RID: 1182
		protected DropDownList ddlChildSchool;

		// Token: 0x0400049F RID: 1183
		protected DropDownList ddlGrade;
	}
}
