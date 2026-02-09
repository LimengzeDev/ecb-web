using System;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace YunEdu.Web.Admin.jc_infos
{
	// Token: 0x0200014A RID: 330
	public class JC_ElectiveCourses_Show : AdminCommonJC
	{
		// Token: 0x0600092F RID: 2351 RVA: 0x000C6560 File Offset: 0x000C4760
		protected void Page_Load(object sender, EventArgs e)
		{
			this.ShowData();
			if (base.Request.QueryString["ID"] != null)
			{
				this.id = base.Request.QueryString["ID"].ToString();
			}
			if (!base.IsPostBack)
			{
				this.Show();
			}
		}

		// Token: 0x06000930 RID: 2352 RVA: 0x000C65B8 File Offset: 0x000C47B8
		private void ShowData()
		{
			this.ddlCourseType.DataValueField = "DictValue";
			this.ddlCourseType.DataTextField = "DictText";
			try
			{
				this.ddlCourseType.DataSource = this.bllDictionary.GetList("DictTypeId=74").Tables[0];
				this.ddlCourseType.DataBind();
			}
			catch (Exception ex)
			{
				MessageBox.Show(this, ex.ToString());
			}
		}

		// Token: 0x06000931 RID: 2353 RVA: 0x000C6638 File Offset: 0x000C4838
		private void Show()
		{
			this.modelElectiveCourses = this.bllElectiveCourses.GetModel(new Guid(this.id));
			for (int i = 0; i < this.modelElectiveCourses.GradeId.ToString().Split(new char[]
			{
				','
			}).Length; i++)
			{
				string text = this.modelElectiveCourses.GradeId.ToString().Split(new char[]
				{
					','
				})[i];
				if (!string.IsNullOrWhiteSpace(text))
				{
					YunEdu.Model.JC_GradeInfos model = new YunEdu.BLL.JC_GradeInfos().GetModel(new Guid(text));
					if (model != null)
					{
						HtmlGenericControl htmlGenericControl = this.chioseGrade;
						htmlGenericControl.InnerHtml = htmlGenericControl.InnerHtml + model.GradeName + " ";
					}
				}
			}
			this.txtCourseName.Text = this.modelElectiveCourses.CourseName;
			this.ddlCourseType.SelectedValue = this.modelElectiveCourses.CourseType;
			for (int j = 0; j < this.modelElectiveCourses.TeacherId.Split(new char[]
			{
				','
			}).Length; j++)
			{
				string text2 = this.modelElectiveCourses.TeacherId.Split(new char[]
				{
					','
				})[j];
				if (text2 != "")
				{
					TextBox textBox = this.txtTName;
					textBox.Text = textBox.Text + this.blluser.GetModelByUserNo(text2).TName + " ";
				}
			}
			this.txtMaxQuantity.Text = this.modelElectiveCourses.MaxQuantity.Value.ToString();
			this.txtMinQuantity.Text = this.modelElectiveCourses.MinQuantity.Value.ToString();
			this.hdCourseTime.Value = this.modelElectiveCourses.CourseTime;
			this.txtCourseAddress.Text = this.modelElectiveCourses.CourseAddress;
			this.chkBaoMing.Checked = this.modelElectiveCourses.IsEnroll;
			this.txtRemarks.Text = this.modelElectiveCourses.Remarks;
		}

		// Token: 0x0400115D RID: 4445
		private YunEdu.BLL.Site_Dictionary bllDictionary = new YunEdu.BLL.Site_Dictionary();

		// Token: 0x0400115E RID: 4446
		private YunEdu.BLL.BM_Areas bllArea = new YunEdu.BLL.BM_Areas();

		// Token: 0x0400115F RID: 4447
		private YunEdu.Model.BM_Areas modelArea = new YunEdu.Model.BM_Areas();

		// Token: 0x04001160 RID: 4448
		private YunEdu.BLL.JC_ElectiveCourses bllElectiveCourses = new YunEdu.BLL.JC_ElectiveCourses();

		// Token: 0x04001161 RID: 4449
		private YunEdu.Model.JC_ElectiveCourses modelElectiveCourses = new YunEdu.Model.JC_ElectiveCourses();

		// Token: 0x04001162 RID: 4450
		private YunEdu.BLL.UserInfos blluser = new YunEdu.BLL.UserInfos();

		// Token: 0x04001163 RID: 4451
		private YunEdu.Model.UserInfos modeluser = new YunEdu.Model.UserInfos();

		// Token: 0x04001164 RID: 4452
		public string _MenuId;

		// Token: 0x04001165 RID: 4453
		private string id = string.Empty;

		// Token: 0x04001166 RID: 4454
		protected HtmlForm form1;

		// Token: 0x04001167 RID: 4455
		protected HtmlGenericControl chioseGrade;

		// Token: 0x04001168 RID: 4456
		protected TextBox txtCourseName;

		// Token: 0x04001169 RID: 4457
		protected DropDownList ddlCourseType;

		// Token: 0x0400116A RID: 4458
		protected TextBox txtTName;

		// Token: 0x0400116B RID: 4459
		protected TextBox txtMinQuantity;

		// Token: 0x0400116C RID: 4460
		protected TextBox txtMaxQuantity;

		// Token: 0x0400116D RID: 4461
		protected HiddenField hdCourseTime;

		// Token: 0x0400116E RID: 4462
		protected TextBox txtCourseAddress;

		// Token: 0x0400116F RID: 4463
		protected CheckBox chkBaoMing;

		// Token: 0x04001170 RID: 4464
		protected TextBox txtRemarks;
	}
}
