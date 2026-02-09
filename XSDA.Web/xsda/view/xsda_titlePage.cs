using System;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Model;

namespace XSDA.Web.xsda.view
{
	// Token: 0x02000044 RID: 68
	public class xsda_titlePage : AdminCommonJC
	{
		// Token: 0x0600018D RID: 397 RVA: 0x00018930 File Offset: 0x00016B30
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.IsPostBack && !string.IsNullOrEmpty(base.Request.QueryString["studentId"]))
			{
				this.model_student = this.bll_student.GetModel(new Guid(base.Request.QueryString["studentId"]));
				if (this.model_student != null)
				{
					this.lblTitle.Text = this.model_student.StudentName + "成长档案";
					this.lblSchoolName.Text = this.bll_area.GetModel(this.model_student.ColumnId.Value).AreaName;
					this.lblName.Text = this.model_student.StudentName;
					this.lblClass.Text = this.bll_class.GetModel(this.model_student.ClassID).ClassName;
					this.lblYear.Text = DateTime.Now.Year.ToString();
					this.lblMonth.Text = DateTime.Now.Month.ToString();
					this.lblDay.Text = DateTime.Now.Day.ToString();
				}
			}
		}

		// Token: 0x04000377 RID: 887
		private YunEdu.BLL.JC_StudentInfos bll_student = new YunEdu.BLL.JC_StudentInfos();

		// Token: 0x04000378 RID: 888
		private YunEdu.Model.JC_StudentInfos model_student = new YunEdu.Model.JC_StudentInfos();

		// Token: 0x04000379 RID: 889
		private YunEdu.BLL.JC_ClassInfos bll_class = new YunEdu.BLL.JC_ClassInfos();

		// Token: 0x0400037A RID: 890
		private YunEdu.BLL.BM_Areas bll_area = new YunEdu.BLL.BM_Areas();

		// Token: 0x0400037B RID: 891
		protected HtmlForm form1;

		// Token: 0x0400037C RID: 892
		protected Label lblTitle;

		// Token: 0x0400037D RID: 893
		protected Label lblSchoolName;

		// Token: 0x0400037E RID: 894
		protected Label lblName;

		// Token: 0x0400037F RID: 895
		protected Label lblClass;

		// Token: 0x04000380 RID: 896
		protected Label lblYear;

		// Token: 0x04000381 RID: 897
		protected Label lblMonth;

		// Token: 0x04000382 RID: 898
		protected Label lblDay;
	}
}
