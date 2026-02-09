using System;
using System.Data;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Model;
using ZBPK.BLL;
using ZBPK.Common;
using ZBPK.Model;

namespace ZBPK.Web.ZB
{
	// Token: 0x0200001B RID: 27
	public class pk_teaching_plan_edit : AdminCommonJC
	{
		// Token: 0x060000BB RID: 187 RVA: 0x000169D4 File Offset: 0x00014BD4
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!string.IsNullOrEmpty(base.Request.QueryString["Id"]))
			{
				Guid.TryParse(base.Request.QueryString["Id"], out this.ID);
			}
			if (!base.IsPostBack)
			{
				this.Bind();
				if (this.ID != Guid.Empty)
				{
					this.Show();
				}
				else
				{
					this.Model_BM_Areas = this.Bll_BM_Areas.GetModel(base.modelAreaUser.ColumnID);
					if (this.Model_BM_Areas != null)
					{
						this.txtSchool.Text = this.Model_BM_Areas.AreaName;
					}
				}
			}
		}

		// Token: 0x060000BC RID: 188 RVA: 0x00016A9C File Offset: 0x00014C9C
		public void Bind()
		{
			YunEdu.Model.JC_TermInfos jc_TermInfos = base.ModelTermInfos(base.modelAreaUser.ColumnID.ToString());
			if (jc_TermInfos != null)
			{
				string schoolYear = base.ModelTermInfos(base.modelAreaUser.ColumnID.ToString()).SchoolYear;
				if (!string.IsNullOrEmpty(schoolYear))
				{
					DataTable dataSource = new YunEdu.BLL.JC_GradeInfos().GetList(0, string.Concat(new object[]
					{
						" SchoolColumnId='",
						base.modelAreaUser.ColumnID,
						"' AND SchoolYear='",
						schoolYear,
						"'"
					}), "OrderId").Tables[0];
					this.ddlGrade.DataSource = dataSource;
					this.ddlGrade.DataValueField = "Id";
					this.ddlGrade.DataTextField = "GradeName";
					this.ddlGrade.DataBind();
					this.ddlGrade.Items.Insert(0, new ListItem("==请选择==", "-1"));
				}
			}
			DataTable dataSource2 = new ZBPK.BLL.pk_subjects().GetList("ColumnId='" + base.modelAreaUser.ColumnID + "'").Tables[0];
			this.ddlSubject.DataSource = dataSource2;
			this.ddlSubject.DataValueField = "SubjectCode";
			this.ddlSubject.DataTextField = "SubjectName";
			this.ddlSubject.DataBind();
			this.ddlSubject.Items.Insert(0, new ListItem("==请选择==", "-1"));
			CommonEnum.DropDownList(this.ddlSubjectCategory, typeof(CommonEnum.SubjectCategory));
			this.ddlClass.Items.Insert(0, new ListItem("==请选择==", "-1"));
		}

		// Token: 0x060000BD RID: 189 RVA: 0x00016C88 File Offset: 0x00014E88
		public void BindClass()
		{
			this.ddlClass.Items.Clear();
			if (this.ddlGrade.SelectedValue != "-1")
			{
				DataTable dataSource = new YunEdu.BLL.JC_ClassInfos().GetList(0, "GradeId='" + this.ddlGrade.SelectedValue + "'", "OrderId").Tables[0];
				this.ddlClass.DataSource = dataSource;
				this.ddlClass.DataValueField = "Id";
				this.ddlClass.DataTextField = "ClassName";
				this.ddlClass.DataBind();
			}
			this.ddlClass.Items.Insert(0, new ListItem("==请选择==", "-1"));
		}

		// Token: 0x060000BE RID: 190 RVA: 0x00016D58 File Offset: 0x00014F58
		public void Show()
		{
			this.model_Teacher = this.bll_Teacher.GetModel(this.ID);
			if (this.model_Teacher != null)
			{
				this.ddlGrade.SelectedValue = this.model_Teacher.GradeId.ToString();
				if (this.model_Teacher.ClassId != Guid.Empty)
				{
					this.BindClass();
					this.ddlClass.SelectedValue = this.model_Teacher.ClassId.ToString();
				}
				else
				{
					this.cboxzb.Checked = true;
					this.trClass.Style.Add("display", "none");
				}
				this.ddlSubject.SelectedValue = this.model_Teacher.SubjectCode;
				this.ddlSubjectCategory.SelectedValue = this.model_Teacher.SubjectCategory;
				this.model_UserInfo = this.bll_UserInfo.GetModelByUserId(this.model_Teacher.TeacherId);
				if (this.model_UserInfo != null)
				{
					this.txtSubstituteTeacher.Text = this.model_UserInfo.TName;
				}
				this.txtSubjectLPNum.Text = this.model_Teacher.SubjectLPNum.ToString();
				this.txtNumOfWeek.Text = this.model_Teacher.NumOfWeek.ToString();
				this.Model_BM_Areas = this.Bll_BM_Areas.GetModel(this.model_Teacher.ColumnId);
				if (this.Model_BM_Areas != null)
				{
					this.txtSchool.Text = this.Model_BM_Areas.AreaName;
				}
			}
		}

		// Token: 0x060000BF RID: 191 RVA: 0x00016F1A File Offset: 0x0001511A
		protected void ddlGrade_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.BindClass();
		}

		// Token: 0x060000C0 RID: 192 RVA: 0x00016F24 File Offset: 0x00015124
		protected void btnSubmit_Click(object sender, EventArgs e)
		{
			if (this.ID != Guid.Empty)
			{
				this.model_Teacher = this.bll_Teacher.GetModel(this.ID);
				this.model_Teacher.GradeId = new Guid(this.ddlGrade.SelectedValue);
				if (this.ddlClass.SelectedValue != "-1" && this.ddlClass.SelectedValue != "")
				{
					this.model_Teacher.ClassId = new Guid(this.ddlClass.SelectedValue);
				}
				else
				{
					this.model_Teacher.ClassId = Guid.Empty;
				}
				this.model_Teacher.SubjectCode = this.ddlSubject.SelectedValue;
				this.model_Teacher.SubjectCategory = this.ddlSubjectCategory.SelectedValue;
				if (!string.IsNullOrEmpty(this.hidTeacherNo.Value))
				{
					this.model_UserInfo = this.bll_UserInfo.GetModelByUserNo(this.hidTeacherNo.Value);
					if (this.model_UserInfo != null)
					{
						this.model_Teacher.TeacherId = this.model_UserInfo.UserID;
					}
				}
				this.model_Teacher.SubjectLPNum = Convert.ToInt32(this.txtSubjectLPNum.Text.Trim());
				this.model_Teacher.NumOfWeek = Convert.ToInt32(this.txtNumOfWeek.Text.Trim());
				this.model_Teacher.ColumnId = base.modelAreaUser.ColumnID;
				this.model_Teacher.ColumnPath = base.modelAreaUser.ColumnPath;
				if (this.bll_Teacher.Update(this.model_Teacher))
				{
					base.ClientScript.RegisterClientScriptBlock(base.GetType(), "close", "<script>layer.msg('编辑成功！',{time: 1500}, function(){ColseWindow();}); </script>");
				}
				else
				{
					base.ClientScript.RegisterClientScriptBlock(base.GetType(), "close", "<script>layer.msg('编辑失败！');</script>");
				}
			}
			else
			{
				this.model_Teacher = new ZBPK.Model.pk_teaching_plan();
				this.model_Teacher.GradeId = new Guid(this.ddlGrade.SelectedValue);
				if (this.ddlClass.SelectedValue != "-1" && this.ddlClass.SelectedValue != "")
				{
					this.model_Teacher.ClassId = new Guid(this.ddlClass.SelectedValue);
				}
				else
				{
					this.model_Teacher.ClassId = Guid.Empty;
				}
				this.model_Teacher.SubjectCode = this.ddlSubject.SelectedValue;
				this.model_Teacher.SubjectCategory = this.ddlSubjectCategory.SelectedValue;
				if (!string.IsNullOrEmpty(this.hidTeacherNo.Value))
				{
					YunEdu.BLL.UserInfos userInfos = new YunEdu.BLL.UserInfos();
					YunEdu.Model.UserInfos userInfos2 = new YunEdu.Model.UserInfos();
					userInfos2 = userInfos.GetModelByUserNo(this.hidTeacherNo.Value);
					if (userInfos2 != null)
					{
						this.model_Teacher.TeacherId = userInfos2.UserID;
					}
				}
				this.model_Teacher.SubjectLPNum = Convert.ToInt32(this.txtSubjectLPNum.Text.Trim());
				this.model_Teacher.NumOfWeek = Convert.ToInt32(this.txtNumOfWeek.Text.Trim());
				this.model_Teacher.ColumnId = base.modelAreaUser.ColumnID;
				this.model_Teacher.ColumnPath = base.modelAreaUser.ColumnPath;
				if (this.bll_Teacher.Add(this.model_Teacher))
				{
					base.ClientScript.RegisterClientScriptBlock(base.GetType(), "close", "<script>layer.msg('添加成功！',{time: 1500}, function(){ColseWindow();}); </script>");
				}
				else
				{
					base.ClientScript.RegisterClientScriptBlock(base.GetType(), "close", "<script>layer.msg('添加失败！');</script>");
				}
			}
		}

		// Token: 0x04000187 RID: 391
		private ZBPK.Model.pk_teaching_plan model_Teacher = new ZBPK.Model.pk_teaching_plan();

		// Token: 0x04000188 RID: 392
		private ZBPK.BLL.pk_teaching_plan bll_Teacher = new ZBPK.BLL.pk_teaching_plan();

		// Token: 0x04000189 RID: 393
		private YunEdu.Model.BM_Areas Model_BM_Areas = new YunEdu.Model.BM_Areas();

		// Token: 0x0400018A RID: 394
		private YunEdu.BLL.BM_Areas Bll_BM_Areas = new YunEdu.BLL.BM_Areas();

		// Token: 0x0400018B RID: 395
		private YunEdu.BLL.UserInfos bll_UserInfo = new YunEdu.BLL.UserInfos();

		// Token: 0x0400018C RID: 396
		private YunEdu.Model.UserInfos model_UserInfo = new YunEdu.Model.UserInfos();

		// Token: 0x0400018D RID: 397
		public new Guid ID = Guid.Empty;

		// Token: 0x0400018E RID: 398
		protected HtmlForm form1;

		// Token: 0x0400018F RID: 399
		protected TextBox txtSchool;

		// Token: 0x04000190 RID: 400
		protected DropDownList ddlGrade;

		// Token: 0x04000191 RID: 401
		protected CheckBox cboxzb;

		// Token: 0x04000192 RID: 402
		protected HtmlTableRow trClass;

		// Token: 0x04000193 RID: 403
		protected DropDownList ddlClass;

		// Token: 0x04000194 RID: 404
		protected DropDownList ddlSubject;

		// Token: 0x04000195 RID: 405
		protected DropDownList ddlSubjectCategory;

		// Token: 0x04000196 RID: 406
		protected TextBox txtSubstituteTeacher;

		// Token: 0x04000197 RID: 407
		protected HtmlAnchor selectTeacher;

		// Token: 0x04000198 RID: 408
		protected HiddenField hidTeacherNo;

		// Token: 0x04000199 RID: 409
		protected TextBox txtSubjectLPNum;

		// Token: 0x0400019A RID: 410
		protected TextBox txtNumOfWeek;

		// Token: 0x0400019B RID: 411
		protected Button btnSubmit;

		// Token: 0x0400019C RID: 412
		protected Button btnExit;
	}
}
