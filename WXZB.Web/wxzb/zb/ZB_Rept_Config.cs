using System;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using WXZB.BLL;
using WXZB.Model;
using YunEdu.Authority;

namespace WXZB.Web.wxzb.zb
{
	// Token: 0x02000071 RID: 113
	public class ZB_Rept_Config : AdminCommonJC
	{
		// Token: 0x06000298 RID: 664 RVA: 0x00030888 File Offset: 0x0002EA88
		protected void Page_Load(object sender, EventArgs e)
		{
			base.CheckIsHistory(false);
			if (!base.IsPostBack)
			{
				this.Show();
			}
		}

		// Token: 0x06000299 RID: 665 RVA: 0x000308B4 File Offset: 0x0002EAB4
		public void Show()
		{
			if (this.bll_rept.Exists(base.modelAreaUser.ColumnID))
			{
				this.model_rept = this.bll_rept.GetModel(base.modelAreaUser.ColumnID);
				if (this.model_rept != null)
				{
					if (!string.IsNullOrEmpty(this.model_rept.StudentAmount.ToString()))
					{
						this.txtStudentAmount.Text = this.model_rept.StudentAmount.ToString();
					}
					if (!string.IsNullOrEmpty(this.model_rept.MajorTeacherAmount.ToString()))
					{
						this.txtMajorTeacherAmount.Text = this.model_rept.MajorTeacherAmount.ToString();
					}
					if (!string.IsNullOrEmpty(this.model_rept.NetworkFacility.ToString()))
					{
						this.txtNetworkFacility.Text = this.model_rept.NetworkFacility.ToString();
					}
					if (!string.IsNullOrEmpty(this.model_rept.ClassroomAmount.ToString()))
					{
						this.txtClassroomAmount.Text = this.model_rept.ClassroomAmount.ToString();
					}
					if (!string.IsNullOrEmpty(this.model_rept.MultimediaFacility.ToString()))
					{
						this.txtMultimediaFacility.Text = this.model_rept.MultimediaFacility.ToString();
					}
					if (!string.IsNullOrEmpty(this.model_rept.CEMTeacherAmount.ToString()))
					{
						this.txtCEMTeacherAmount.Text = this.model_rept.CEMTeacherAmount.ToString();
					}
					if (!string.IsNullOrEmpty(this.model_rept.SubjectAmount.ToString()))
					{
						this.txtSubjectAmount.Text = this.model_rept.SubjectAmount.ToString();
					}
					if (!string.IsNullOrEmpty(this.model_rept.GradeClassAmount.ToString()))
					{
						this.txtGradeClassAmount.Text = this.model_rept.GradeClassAmount.ToString();
					}
					if (!string.IsNullOrEmpty(this.model_rept.ClassAmount.ToString()))
					{
						this.txtClassAmount.Text = this.model_rept.ClassAmount.ToString();
					}
					if (!string.IsNullOrEmpty(this.model_rept.TotalTeacherAmount.ToString()))
					{
						this.txtTotalTeacherAmount.Text = this.model_rept.TotalTeacherAmount.ToString();
					}
					if (!string.IsNullOrEmpty(this.model_rept.EduStageCode.ToString()))
					{
						this.ddlEduStageCode.SelectedValue = this.model_rept.EduStageCode;
					}
				}
			}
			else
			{
				int studentInfosCount = this.bll_rept.GetStudentInfosCount(base.modelAreaUser.ColumnID);
				int classInfosCount = this.bll_rept.GetClassInfosCount(base.modelAreaUser.ColumnID);
				int userInfosCount = this.bll_rept.GetUserInfosCount(base.modelAreaUser.ColumnID);
				int subjectsCount = this.bll_rept.GetSubjectsCount(base.modelAreaUser.ColumnID);
				if (studentInfosCount > 0)
				{
					this.txtStudentAmount.Text = studentInfosCount.ToString();
				}
				if (classInfosCount > 0)
				{
					this.txtClassAmount.Text = classInfosCount.ToString();
				}
				if (userInfosCount > 0)
				{
					this.txtTotalTeacherAmount.Text = userInfosCount.ToString();
				}
				if (subjectsCount > 0)
				{
					this.txtSubjectAmount.Text = subjectsCount.ToString();
				}
			}
		}

		// Token: 0x0600029A RID: 666 RVA: 0x00030D38 File Offset: 0x0002EF38
		protected void btnsubmit_Click(object sender, EventArgs e)
		{
			if (this.bll_rept.Exists(base.modelAreaUser.ColumnID))
			{
				this.model_rept = this.bll_rept.GetModel(base.modelAreaUser.ColumnID);
				if (this.model_rept != null)
				{
					this.GetInfo(this.model_rept);
					if (this.bll_rept.Update(this.model_rept))
					{
						base.ClientScript.RegisterClientScriptBlock(base.GetType(), "msg", "<script>alert('保存成功!'); </script>");
						this.Show();
					}
				}
			}
			else
			{
				this.model_rept = new WXZB.Model.ZB_rept_config();
				this.GetInfo(this.model_rept);
				if (this.bll_rept.Add(this.model_rept))
				{
					base.ClientScript.RegisterClientScriptBlock(base.GetType(), "msg", "<script>alert('保存成功!'); </script>");
					this.Show();
				}
			}
		}

		// Token: 0x0600029B RID: 667 RVA: 0x00030E34 File Offset: 0x0002F034
		public WXZB.Model.ZB_rept_config GetInfo(WXZB.Model.ZB_rept_config model)
		{
			if (this.txtStudentAmount.Text != "")
			{
				model.StudentAmount = new int?(Convert.ToInt32(this.txtStudentAmount.Text.Trim()));
			}
			if (this.txtMajorTeacherAmount.Text != "")
			{
				model.MajorTeacherAmount = new int?(Convert.ToInt32(this.txtMajorTeacherAmount.Text.Trim()));
			}
			if (this.txtNetworkFacility.Text != "")
			{
				model.NetworkFacility = new int?(Convert.ToInt32(this.txtNetworkFacility.Text.Trim()));
			}
			if (this.txtClassroomAmount.Text != "")
			{
				model.ClassroomAmount = new int?(Convert.ToInt32(this.txtClassroomAmount.Text.Trim()));
			}
			if (this.txtMultimediaFacility.Text != "")
			{
				model.MultimediaFacility = new int?(Convert.ToInt32(this.txtMultimediaFacility.Text.Trim()));
			}
			if (this.txtCEMTeacherAmount.Text != "")
			{
				model.CEMTeacherAmount = new int?(Convert.ToInt32(this.txtCEMTeacherAmount.Text.Trim()));
			}
			if (this.txtSubjectAmount.Text != "")
			{
				model.SubjectAmount = new int?(Convert.ToInt32(this.txtSubjectAmount.Text.Trim()));
			}
			if (this.txtGradeClassAmount.Text != "")
			{
				model.GradeClassAmount = new int?(Convert.ToInt32(this.txtGradeClassAmount.Text.Trim()));
			}
			if (this.txtClassAmount.Text != "")
			{
				model.ClassAmount = new int?(Convert.ToInt32(this.txtClassAmount.Text.Trim()));
			}
			if (this.txtTotalTeacherAmount.Text != "")
			{
				model.TotalTeacherAmount = new int?(Convert.ToInt32(this.txtTotalTeacherAmount.Text.Trim()));
			}
			if (this.ddlEduStageCode.SelectedValue != "")
			{
				model.EduStageCode = this.ddlEduStageCode.SelectedValue;
			}
			model.ColumnId = new int?(base.modelAreaUser.ColumnID);
			model.ColumnPath = base.modelAreaUser.ColumnPath;
			return model;
		}

		// Token: 0x040005FB RID: 1531
		private WXZB.BLL.ZB_rept_config bll_rept = new WXZB.BLL.ZB_rept_config();

		// Token: 0x040005FC RID: 1532
		private WXZB.Model.ZB_rept_config model_rept = new WXZB.Model.ZB_rept_config();

		// Token: 0x040005FD RID: 1533
		protected HtmlForm form1;

		// Token: 0x040005FE RID: 1534
		protected HtmlGenericControl container;

		// Token: 0x040005FF RID: 1535
		protected TextBox txtStudentAmount;

		// Token: 0x04000600 RID: 1536
		protected TextBox txtMajorTeacherAmount;

		// Token: 0x04000601 RID: 1537
		protected TextBox txtNetworkFacility;

		// Token: 0x04000602 RID: 1538
		protected TextBox txtClassroomAmount;

		// Token: 0x04000603 RID: 1539
		protected TextBox txtMultimediaFacility;

		// Token: 0x04000604 RID: 1540
		protected TextBox txtCEMTeacherAmount;

		// Token: 0x04000605 RID: 1541
		protected TextBox txtSubjectAmount;

		// Token: 0x04000606 RID: 1542
		protected TextBox txtGradeClassAmount;

		// Token: 0x04000607 RID: 1543
		protected TextBox txtClassAmount;

		// Token: 0x04000608 RID: 1544
		protected TextBox txtTotalTeacherAmount;

		// Token: 0x04000609 RID: 1545
		protected DropDownList ddlEduStageCode;

		// Token: 0x0400060A RID: 1546
		protected Button btnsubmit;

		// Token: 0x0400060B RID: 1547
		protected Label lblHint;
	}
}
