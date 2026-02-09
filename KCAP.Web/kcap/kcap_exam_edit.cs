using System;
using System.Data;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using KCAP.BLL;
using KCAP.Model;
using XYArea.Basic;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Model;

namespace KCAP.Web.kcap
{
	// Token: 0x02000009 RID: 9
	public class kcap_exam_edit : AdminCommonJC
	{
		// Token: 0x0600001F RID: 31 RVA: 0x00004BE0 File Offset: 0x00002DE0
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!string.IsNullOrEmpty(base.Request.QueryString["ID"]))
			{
				Guid.TryParse(base.Request.QueryString["ID"], out this.ID);
			}
			if (!base.IsPostBack)
			{
				this.Area_Basic.DefaultColumnPath = base.modelAreaUser.ColumnPath;
				this.Area_Basic.CurrentColumnPath = base.modelAreaUser.ColumnPath;
				this.BindGrade();
				if (this.ID != Guid.Empty)
				{
					this.Show();
				}
			}
		}

		// Token: 0x06000020 RID: 32 RVA: 0x00004C90 File Offset: 0x00002E90
		public void BindGrade()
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
		}

		// Token: 0x06000021 RID: 33 RVA: 0x00004DB4 File Offset: 0x00002FB4
		public void Show()
		{
			this.model_exam = this.bll_exam.GetModel(this.ID);
			if (this.model_exam != null)
			{
				this.Area_Basic.DefaultColumnPath = this.model_exam.Columnpath;
				this.Area_Basic.CurrentColumnPath = this.model_exam.Columnpath;
				this.txtExamName.Text = this.model_exam.ExamName;
				this.txtSta.Text = string.Format("{0:yyyy-MM-dd}", this.model_exam.TimeBegin);
				this.txtEnd.Text = string.Format("{0:yyyy-MM-dd}", this.model_exam.TimeEnd);
				this.ddlGrade.SelectedValue = this.model_exam.GradeId.ToString();
			}
		}

		// Token: 0x06000022 RID: 34 RVA: 0x00004EA4 File Offset: 0x000030A4
		protected void btnSubmit_Click(object sender, EventArgs e)
		{
			if (this.bll_exam.ExistsByDate(this.ID, new Guid(this.ddlGrade.SelectedValue), Convert.ToDateTime(this.txtSta.Text.Trim()), Convert.ToDateTime(this.txtEnd.Text.Trim())))
			{
				base.ClientScript.RegisterClientScriptBlock(base.GetType(), "key", "<script>alert('该年级在该时间段内已经存在其他考试！');</script>");
			}
			else if (this.bll_exam.Exists(this.ID, new Guid(this.ddlGrade.SelectedValue), this.txtExamName.Text.Trim()))
			{
				base.ClientScript.RegisterClientScriptBlock(base.GetType(), "key", string.Concat(new string[]
				{
					"<script>alert('",
					this.txtExamName.Text.Trim(),
					"在",
					this.ddlGrade.SelectedItem.Text,
					"已经存在！');</script>"
				}));
			}
			else if (this.ID != Guid.Empty)
			{
				this.model_exam = this.bll_exam.GetModel(this.ID);
				this.model_exam.ColumnId = this.Area_Basic.CurrentColumnId;
				this.model_exam.Columnpath = this.Area_Basic.CurrentColumnPath;
				this.model_exam.ExamName = this.txtExamName.Text.Trim();
				this.model_exam.TimeBegin = new DateTime?(Convert.ToDateTime(this.txtSta.Text.Trim()));
				this.model_exam.TimeEnd = new DateTime?(Convert.ToDateTime(this.txtEnd.Text.Trim()));
				this.model_exam.GradeId = new Guid(this.ddlGrade.SelectedValue);
				this.model_exam.Creater = new Guid(base.UserId);
				this.model_exam.CreatTime = new DateTime?(DateTime.Now);
				this.model_exam.TermId = base.ModelTermInfos(base.modelAreaUser.ColumnID.ToString()).ID;
				if (this.bll_exam.Update(this.model_exam))
				{
					base.ClientScript.RegisterClientScriptBlock(base.GetType(), "close", "<script>alert('修改成功！');ColseWindow();</script>");
				}
				else
				{
					base.ClientScript.RegisterClientScriptBlock(base.GetType(), "close", "<script>alert('修改失败！');</script>");
				}
			}
			else
			{
				this.model_exam = new KCAP.Model.kcap_exam();
				this.model_exam.ColumnId = this.Area_Basic.CurrentColumnId;
				this.model_exam.Columnpath = this.Area_Basic.CurrentColumnPath;
				this.model_exam.ExamName = this.txtExamName.Text.Trim();
				this.model_exam.TimeBegin = new DateTime?(Convert.ToDateTime(this.txtSta.Text.Trim()));
				this.model_exam.TimeEnd = new DateTime?(Convert.ToDateTime(this.txtEnd.Text.Trim()));
				this.model_exam.GradeId = new Guid(this.ddlGrade.SelectedValue);
				this.model_exam.Creater = new Guid(base.UserId);
				this.model_exam.CreatTime = new DateTime?(DateTime.Now);
				this.model_exam.TermId = base.ModelTermInfos(base.modelAreaUser.ColumnID.ToString()).ID;
				if (this.bll_exam.Add(this.model_exam))
				{
					base.ClientScript.RegisterClientScriptBlock(base.GetType(), "close", "<script>alert('添加成功！');ColseWindow();</script>");
				}
				else
				{
					base.ClientScript.RegisterClientScriptBlock(base.GetType(), "close", "<script>alert('添加失败！');</script>");
				}
			}
		}

		// Token: 0x04000044 RID: 68
		private KCAP.BLL.kcap_exam bll_exam = new KCAP.BLL.kcap_exam();

		// Token: 0x04000045 RID: 69
		private KCAP.Model.kcap_exam model_exam = new KCAP.Model.kcap_exam();

		// Token: 0x04000046 RID: 70
		public new Guid ID = Guid.Empty;

		// Token: 0x04000047 RID: 71
		protected HtmlForm form1;

		// Token: 0x04000048 RID: 72
		protected Area_Basic Area_Basic;

		// Token: 0x04000049 RID: 73
		protected TextBox txtExamName;

		// Token: 0x0400004A RID: 74
		protected DropDownList ddlGrade;

		// Token: 0x0400004B RID: 75
		protected TextBox txtSta;

		// Token: 0x0400004C RID: 76
		protected TextBox txtEnd;

		// Token: 0x0400004D RID: 77
		protected Button btnSubmit;

		// Token: 0x0400004E RID: 78
		protected Button btnExit;
	}
}
