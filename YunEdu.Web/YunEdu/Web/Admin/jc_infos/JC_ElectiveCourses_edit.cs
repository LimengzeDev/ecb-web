using System;
using System.Linq;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace YunEdu.Web.Admin.jc_infos
{
	// Token: 0x02000148 RID: 328
	public class JC_ElectiveCourses_edit : AdminCommonJC
	{
		// Token: 0x06000919 RID: 2329 RVA: 0x000C5730 File Offset: 0x000C3930
		protected void Page_Load(object sender, EventArgs e)
		{
			if (base.Request.QueryString["ID"] != null)
			{
				this.id = base.Request.QueryString["ID"].ToString();
			}
			if (!string.IsNullOrEmpty(base.Request.QueryString["MenuId"]))
			{
				this._MenuId = base.Request.QueryString["MenuId"];
				if (!base.IsPostBack)
				{
					this.ShowData();
					if (!string.IsNullOrEmpty(this.id))
					{
						this.Show();
					}
				}
			}
			if (base.RoleLevel.Contains(1.ToString()) || base.RoleLevel.Contains(0.ToString()))
			{
				this.checkTR.Visible = true;
				return;
			}
			this.checkTR.Visible = false;
		}

		// Token: 0x0600091A RID: 2330 RVA: 0x000C5814 File Offset: 0x000C3A14
		private void ShowData()
		{
			this.ddlCourseType.DataValueField = "DictValue";
			this.ddlCourseType.DataTextField = "DictText";
			try
			{
				this.ddlCourseType.DataSource = this.bllDictionary.GetList("DictTypeId=74").Tables[0];
				this.ddlCourseType.DataBind();
				GetRecordByPageOrder.BindDropDownList(this.dropGrade, new YunEdu.BLL.JC_GradeInfos().GetGradeBySchoolId(base.modelAreaUser.ColumnID.ToString()).Tables[0], "", "gradename", "id", "请选择年级", "");
			}
			catch (Exception ex)
			{
				MessageBox.Show(this, ex.ToString());
			}
		}

		// Token: 0x0600091B RID: 2331 RVA: 0x000C58E0 File Offset: 0x000C3AE0
		protected void btnAdd_Click(object sender, EventArgs e)
		{
			if (this.id == string.Empty)
			{
				this.Add();
				return;
			}
			this.Edit();
		}

		// Token: 0x0600091C RID: 2332 RVA: 0x000C5904 File Offset: 0x000C3B04
		private void Show()
		{
			this.modelElectiveCourses = this.bllElectiveCourses.GetModel(new Guid(this.id));
			if (this.modelElectiveCourses != null)
			{
				this.hdChioseGrade.Value = this.modelElectiveCourses.GradeId;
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
				this.dropGrade.DataSource = new YunEdu.BLL.JC_GradeInfos().GetList("id='" + this.modelElectiveCourses.GradeId.Replace(",", "") + "'");
				this.dropGrade.DataTextField = "gradename";
				this.dropGrade.DataValueField = "id";
				this.dropGrade.DataBind();
				this.dropGrade.Enabled = false;
				this.txtCourseName.Text = this.modelElectiveCourses.CourseName;
				this.ddlCourseType.SelectedValue = this.modelElectiveCourses.CourseType;
				this.hidTeacherNo.Value = this.modelElectiveCourses.TeacherId;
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
						textBox.Text = textBox.Text + this.blluser.GetModelByUserNo(text2).TName + ",";
					}
				}
				this.txtMaxQuantity.Text = this.modelElectiveCourses.MaxQuantity.Value.ToString();
				this.txtMinQuantity.Text = this.modelElectiveCourses.MinQuantity.Value.ToString();
				this.hdCourseTime.Value = this.modelElectiveCourses.CourseTime;
				this.txtCourseAddress.Text = this.modelElectiveCourses.CourseAddress;
				this.chkBaoMing.Checked = this.modelElectiveCourses.IsEnroll;
				this.txtRemarks.Text = this.modelElectiveCourses.Remarks;
				this.chkRequired.Checked = this.modelElectiveCourses.IsRequired;
			}
		}

		// Token: 0x0600091D RID: 2333 RVA: 0x000C5BEC File Offset: 0x000C3DEC
		private void Edit()
		{
			this.modelElectiveCourses = this.bllElectiveCourses.GetModel(new Guid(this.id));
			this.modelElectiveCourses.CourseName = this.txtCourseName.Text;
			this.modelElectiveCourses.CourseType = this.ddlCourseType.SelectedValue;
			this.modelElectiveCourses.TeacherId = this.hidTeacherNo.Value;
			this.modelElectiveCourses.MaxQuantity = new int?(int.Parse(this.txtMaxQuantity.Text));
			this.modelElectiveCourses.MinQuantity = new int?(int.Parse(this.txtMinQuantity.Text));
			this.modelElectiveCourses.CourseTime = this.hdCourseTime.Value;
			this.modelElectiveCourses.IsEnroll = this.chkBaoMing.Checked;
			this.modelElectiveCourses.CourseAddress = this.txtCourseAddress.Text;
			this.modelElectiveCourses.Remarks = this.txtRemarks.Text;
			this.modelElectiveCourses.IsRequired = this.chkRequired.Checked;
			bool flag = this.bllElectiveCourses.Update(this.modelElectiveCourses);
			if (flag)
			{
				MessageBox.ShowAndRedirect(this, "修改成功！", "JC_ElectiveCourses_list.aspx?MenuId=" + base.Request.QueryString["MenuId"]);
				return;
			}
			MessageBox.Show(this, "修改失败");
		}

		// Token: 0x0600091E RID: 2334 RVA: 0x000C5D50 File Offset: 0x000C3F50
		private void Add()
		{
			if (string.IsNullOrEmpty(this.hdChioseGrade.Value))
			{
				MessageBox.Show(this, "请添加年级！");
				return;
			}
			YunEdu.Model.JC_TermInfos jc_TermInfos = base.ModelTermInfos(base.modelAreaUser.ColumnID.ToString());
			if (jc_TermInfos == null)
			{
				MessageBox.Show(this, "添加失败：学校没有设置当前学期");
				return;
			}
			this.modelElectiveCourses = new YunEdu.Model.JC_ElectiveCourses();
			this.modelElectiveCourses.ID = Guid.NewGuid();
			this.modelElectiveCourses.SchoolColumnID = new int?(jc_TermInfos.SchoolColumnId);
			this.modelElectiveCourses.SchoolColumnPath = jc_TermInfos.SchoolColumnPath;
			this.modelElectiveCourses.TermId = jc_TermInfos.ID;
			this.modelElectiveCourses.SchoolYear = jc_TermInfos.SchoolYear;
			this.modelElectiveCourses.CourseName = this.txtCourseName.Text;
			this.modelElectiveCourses.CourseType = this.ddlCourseType.SelectedValue;
			this.modelElectiveCourses.TeacherId = this.hidTeacherNo.Value;
			this.modelElectiveCourses.GradeId = this.hdChioseGrade.Value;
			this.modelElectiveCourses.MaxQuantity = new int?(int.Parse(this.txtMaxQuantity.Text));
			this.modelElectiveCourses.MinQuantity = new int?(int.Parse(this.txtMinQuantity.Text));
			this.modelElectiveCourses.CourseTime = this.hdCourseTime.Value;
			this.modelElectiveCourses.IsEnroll = this.chkBaoMing.Checked;
			this.modelElectiveCourses.createTime = new DateTime?(DateTime.Now);
			this.modelElectiveCourses.CourseAddress = this.txtCourseAddress.Text;
			this.modelElectiveCourses.Remarks = this.txtRemarks.Text;
			this.modelElectiveCourses.IsRequired = this.chkRequired.Checked;
			bool flag = this.bllElectiveCourses.Add(this.modelElectiveCourses);
			if (flag)
			{
				MessageBox.ShowAndRedirect(this, "添加成功！", "JC_ElectiveCourses_list.aspx?MenuId=" + base.Request.QueryString["MenuId"]);
				return;
			}
			MessageBox.Show(this, "添加失败");
		}

		// Token: 0x04001133 RID: 4403
		private YunEdu.BLL.Site_Dictionary bllDictionary = new YunEdu.BLL.Site_Dictionary();

		// Token: 0x04001134 RID: 4404
		private YunEdu.BLL.BM_Areas bllArea = new YunEdu.BLL.BM_Areas();

		// Token: 0x04001135 RID: 4405
		private YunEdu.Model.BM_Areas modelArea = new YunEdu.Model.BM_Areas();

		// Token: 0x04001136 RID: 4406
		private YunEdu.BLL.JC_ElectiveCourses bllElectiveCourses = new YunEdu.BLL.JC_ElectiveCourses();

		// Token: 0x04001137 RID: 4407
		private YunEdu.Model.JC_ElectiveCourses modelElectiveCourses = new YunEdu.Model.JC_ElectiveCourses();

		// Token: 0x04001138 RID: 4408
		private YunEdu.BLL.UserInfos blluser = new YunEdu.BLL.UserInfos();

		// Token: 0x04001139 RID: 4409
		private YunEdu.Model.UserInfos modeluser = new YunEdu.Model.UserInfos();

		// Token: 0x0400113A RID: 4410
		public string _MenuId;

		// Token: 0x0400113B RID: 4411
		private string id = string.Empty;

		// Token: 0x0400113C RID: 4412
		protected HtmlForm form1;

		// Token: 0x0400113D RID: 4413
		protected DropDownList dropGrade;

		// Token: 0x0400113E RID: 4414
		protected HtmlGenericControl chioseGrade;

		// Token: 0x0400113F RID: 4415
		protected HiddenField hdChioseGrade;

		// Token: 0x04001140 RID: 4416
		protected CustomValidator CustomValidator2;

		// Token: 0x04001141 RID: 4417
		protected TextBox txtCourseName;

		// Token: 0x04001142 RID: 4418
		protected RequiredFieldValidator RequiredFieldValidator1;

		// Token: 0x04001143 RID: 4419
		protected DropDownList ddlCourseType;

		// Token: 0x04001144 RID: 4420
		protected RequiredFieldValidator RequiredFieldValidator3;

		// Token: 0x04001145 RID: 4421
		protected TextBox txtTName;

		// Token: 0x04001146 RID: 4422
		protected HtmlInputButton btnSelect;

		// Token: 0x04001147 RID: 4423
		protected CustomValidator CustomValidator1;

		// Token: 0x04001148 RID: 4424
		protected HiddenField hidTeacherNo;

		// Token: 0x04001149 RID: 4425
		protected TextBox txtMinQuantity;

		// Token: 0x0400114A RID: 4426
		protected RequiredFieldValidator RequiredFieldValidator2;

		// Token: 0x0400114B RID: 4427
		protected TextBox txtMaxQuantity;

		// Token: 0x0400114C RID: 4428
		protected RequiredFieldValidator RequiredFieldValidator4;

		// Token: 0x0400114D RID: 4429
		protected HiddenField hdCourseTime;

		// Token: 0x0400114E RID: 4430
		protected CustomValidator CustomValidator3;

		// Token: 0x0400114F RID: 4431
		protected TextBox txtCourseAddress;

		// Token: 0x04001150 RID: 4432
		protected CheckBox chkBaoMing;

		// Token: 0x04001151 RID: 4433
		protected HtmlTableRow checkTR;

		// Token: 0x04001152 RID: 4434
		protected CheckBox chkRequired;

		// Token: 0x04001153 RID: 4435
		protected TextBox txtRemarks;

		// Token: 0x04001154 RID: 4436
		protected Button btnAdd;
	}
}
