using System;
using System.Data;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using KCAP.BLL;
using KCAP.Model;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Model;

namespace KCAP.Web.kcap
{
	// Token: 0x02000007 RID: 7
	public class kcap_examsubject_edit : AdminCommonJC
	{
		// Token: 0x06000012 RID: 18 RVA: 0x00004120 File Offset: 0x00002320
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!string.IsNullOrEmpty(base.Request.QueryString["ID"]))
			{
				Guid.TryParse(base.Request.QueryString["ID"], out this.ID);
			}
			if (!string.IsNullOrEmpty(base.Request.QueryString["ExamId"]))
			{
				Guid.TryParse(base.Request.QueryString["ExamId"], out this.ExamId);
			}
			if (!base.IsPostBack)
			{
				this.BindGrade();
				this.model_exam = this.bll_exam.GetModel(this.ExamId);
				this.ddlGrade.SelectedValue = this.model_exam.GradeId.ToString();
				this.txtExamName.Text = this.model_exam.ExamName;
				if (this.ExamId != Guid.Empty)
				{
					this.Show();
				}
			}
		}

		// Token: 0x06000013 RID: 19 RVA: 0x00004234 File Offset: 0x00002434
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

		// Token: 0x06000014 RID: 20 RVA: 0x00004358 File Offset: 0x00002558
		public void Show()
		{
			this.model_subject = this.bll_subject.GetModel(this.ID);
			if (this.model_subject != null)
			{
				this.txtSubjectName.Text = this.model_subject.ExamSubject;
				this.txtSta.Text = string.Format("{0:yyyy-MM-dd HH:mm}", this.model_subject.BeginTime);
				this.txtEnd.Text = string.Format("{0:yyyy-MM-dd HH:mm}", this.model_subject.EndTime);
			}
		}

		// Token: 0x06000015 RID: 21 RVA: 0x000043F0 File Offset: 0x000025F0
		protected void btnSubmit_Click(object sender, EventArgs e)
		{
			if (this.bll_subject.Exists(this.ID, this.ExamId, this.txtSubjectName.Text.Trim()))
			{
				base.ClientScript.RegisterClientScriptBlock(base.GetType(), "key", string.Concat(new string[]
				{
					"<script>alert('",
					this.txtSubjectName.Text.Trim(),
					"这科目在",
					this.txtExamName.Text.Trim(),
					"开始项目中已经存在！');</script>"
				}));
			}
			else if (!this.bll_subject.ExistsByDate(this.ExamId, Convert.ToDateTime(this.txtSta.Text.Trim()), Convert.ToDateTime(this.txtEnd.Text.Trim())))
			{
				base.ClientScript.RegisterClientScriptBlock(base.GetType(), "key", "<script>alert('考试时间不在考试时间范围内！');</script>");
			}
			else if (this.bll_subject.ExistsByTime(this.ID, this.ExamId, Convert.ToDateTime(this.txtSta.Text.Trim()), Convert.ToDateTime(this.txtEnd.Text.Trim())))
			{
				base.ClientScript.RegisterClientScriptBlock(base.GetType(), "key", "<script>alert('考试时间存在重复！');</script>");
			}
			else if (this.ID != Guid.Empty)
			{
				this.model_subject = this.bll_subject.GetModel(this.ID);
				this.model_subject.ExamSubject = this.txtSubjectName.Text.Trim();
				this.model_subject.BeginTime = new DateTime?(Convert.ToDateTime(this.txtSta.Text.Trim()));
				this.model_subject.EndTime = new DateTime?(Convert.ToDateTime(this.txtEnd.Text.Trim()));
				if (this.bll_subject.Update(this.model_subject))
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
				this.model_subject = new KCAP.Model.kcap_exam_subject();
				this.model_subject.ExamId = this.ExamId;
				this.model_subject.ColumnId = new int?(base.modelAreaUser.ColumnID);
				this.model_subject.Columnpath = base.modelAreaUser.ColumnPath;
				this.model_subject.ExamSubject = this.txtSubjectName.Text.Trim();
				this.model_subject.BeginTime = new DateTime?(Convert.ToDateTime(this.txtSta.Text.Trim()));
				this.model_subject.EndTime = new DateTime?(Convert.ToDateTime(this.txtEnd.Text.Trim()));
				if (this.bll_subject.Add(this.model_subject))
				{
					base.ClientScript.RegisterClientScriptBlock(base.GetType(), "close", "<script>alert('添加成功！');ColseWindow();</script>");
				}
				else
				{
					base.ClientScript.RegisterClientScriptBlock(base.GetType(), "close", "<script>alert('添加失败！');</script>");
				}
			}
		}

		// Token: 0x04000026 RID: 38
		private KCAP.BLL.kcap_exam bll_exam = new KCAP.BLL.kcap_exam();

		// Token: 0x04000027 RID: 39
		private KCAP.Model.kcap_exam model_exam = new KCAP.Model.kcap_exam();

		// Token: 0x04000028 RID: 40
		public new Guid ID = Guid.Empty;

		// Token: 0x04000029 RID: 41
		public Guid ExamId = Guid.Empty;

		// Token: 0x0400002A RID: 42
		private KCAP.BLL.kcap_exam_subject bll_subject = new KCAP.BLL.kcap_exam_subject();

		// Token: 0x0400002B RID: 43
		private KCAP.Model.kcap_exam_subject model_subject = new KCAP.Model.kcap_exam_subject();

		// Token: 0x0400002C RID: 44
		protected HtmlForm form1;

		// Token: 0x0400002D RID: 45
		protected TextBox txtExamName;

		// Token: 0x0400002E RID: 46
		protected DropDownList ddlGrade;

		// Token: 0x0400002F RID: 47
		protected TextBox txtSubjectName;

		// Token: 0x04000030 RID: 48
		protected TextBox txtSta;

		// Token: 0x04000031 RID: 49
		protected TextBox txtEnd;

		// Token: 0x04000032 RID: 50
		protected Button btnSubmit;

		// Token: 0x04000033 RID: 51
		protected Button btnExit;
	}
}
