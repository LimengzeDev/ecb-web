using System;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.BLL;
using YunEdu.Model;

namespace YunEdu.Web.Admin.jc_infos
{
	// Token: 0x02000130 RID: 304
	public class JC_EC_User : Page
	{
		// Token: 0x06000836 RID: 2102 RVA: 0x000B5A1C File Offset: 0x000B3C1C
		protected void Page_Load(object sender, EventArgs e)
		{
			if (base.Request.QueryString["id"] != null)
			{
				this.id = base.Request.QueryString["id"];
			}
			if (!base.IsPostBack && !string.IsNullOrEmpty(this.id))
			{
				this.Show();
			}
		}

		// Token: 0x06000837 RID: 2103 RVA: 0x000B5A78 File Offset: 0x000B3C78
		private void Show()
		{
			this.model = new YunEdu.BLL.JC_EC_User().GetModel(new Guid(this.id));
			this.tdSchool.InnerText = new YunEdu.BLL.BM_Areas().GetModel(this.model.SchoolColumnID.Value).AreaName;
			if (new YunEdu.BLL.JC_TermInfos().Exists(this.model.TermId))
			{
				this.lblTerm.Text = new YunEdu.BLL.JC_TermInfos().GetModel(this.model.TermId).TermName;
			}
			if (new YunEdu.BLL.JC_GradeInfos().Exists(this.model.GradeId))
			{
				this.lblGrade.Text = new YunEdu.BLL.JC_GradeInfos().GetModel(this.model.GradeId).GradeName;
			}
			this.tdEC.InnerText = new YunEdu.BLL.JC_ElectiveCourses().GetModel(this.model.ElectiveCoursesId).CourseName;
			this.tdStudent.InnerText = new YunEdu.BLL.JC_StudentInfos().GetModel(this.model.UserId).StudentName;
			string a;
			if ((a = this.model.Rank.ToString()) != null)
			{
				if (!(a == "1"))
				{
					if (!(a == "2"))
					{
						if (!(a == "3"))
						{
							if (a == "4")
							{
								this.tdRank.InnerText = "D";
							}
						}
						else
						{
							this.tdRank.InnerText = "C";
						}
					}
					else
					{
						this.tdRank.InnerText = "B";
					}
				}
				else
				{
					this.tdRank.InnerText = "A";
				}
			}
			this.tdRemarks.InnerText = this.model.Remarks;
			this.tdContent.InnerText = this.model.Evaluate;
		}

		// Token: 0x04000F8A RID: 3978
		private string id = string.Empty;

		// Token: 0x04000F8B RID: 3979
		private YunEdu.Model.JC_EC_User model = new YunEdu.Model.JC_EC_User();

		// Token: 0x04000F8C RID: 3980
		protected HtmlForm form1;

		// Token: 0x04000F8D RID: 3981
		protected HtmlTableCell tdSchool;

		// Token: 0x04000F8E RID: 3982
		protected Label lblTerm;

		// Token: 0x04000F8F RID: 3983
		protected Label lblGrade;

		// Token: 0x04000F90 RID: 3984
		protected HtmlTableCell tdEC;

		// Token: 0x04000F91 RID: 3985
		protected HtmlTableCell tdStudent;

		// Token: 0x04000F92 RID: 3986
		protected HtmlTableCell tdRank;

		// Token: 0x04000F93 RID: 3987
		protected HtmlTableCell tdRemarks;

		// Token: 0x04000F94 RID: 3988
		protected HtmlTableCell tdContent;
	}
}
