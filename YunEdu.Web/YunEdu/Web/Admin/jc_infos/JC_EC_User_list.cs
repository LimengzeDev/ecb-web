using System;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Wuqi.Webdiyer;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace YunEdu.Web.Admin.jc_infos
{
	// Token: 0x02000147 RID: 327
	public class JC_EC_User_list : Page
	{
		// Token: 0x06000913 RID: 2323 RVA: 0x000C5500 File Offset: 0x000C3700
		protected void Page_Load(object sender, EventArgs e)
		{
			if (base.Request.QueryString["id"] != null)
			{
				this.id = base.Request.QueryString["id"];
			}
			if (!base.IsPostBack && !string.IsNullOrEmpty(this.id))
			{
				this.Bind();
			}
		}

		// Token: 0x06000914 RID: 2324 RVA: 0x000C555C File Offset: 0x000C375C
		private void Bind()
		{
			this.AspNetPager1.PageSize = 6;
			this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount("JC_EC_User", "ElectiveCoursesId='" + this.id + "'", null);
			this.gvData.DataSource = GetRecordByPageOrder.GetList("JC_EC_User left join JC_ElectiveCourses on JC_ElectiveCourses.ID = JC_EC_User.ElectiveCoursesId left join BM_Areas on BM_Areas.ColumnID = JC_EC_User.SchoolColumnID left join JC_TermInfos on JC_TermInfos.ID = JC_EC_User.TermId left join JC_GradeInfos on JC_GradeInfos.ID = JC_EC_User.GradeId", this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, "JC_EC_User.*,JC_ElectiveCourses.CourseName,AreaName,TermName,GradeName", "ElectiveCoursesId='" + this.id + "'", "EnrollTime", null);
			this.gvData.DataBind();
		}

		// Token: 0x06000915 RID: 2325 RVA: 0x000C55F8 File Offset: 0x000C37F8
		public string GetStudentName(object obj)
		{
			string result = string.Empty;
			if (obj != null)
			{
				YunEdu.Model.JC_StudentInfos model = new YunEdu.BLL.JC_StudentInfos().GetModel(new Guid(obj.ToString()));
				if (model != null)
				{
					result = model.StudentName;
				}
			}
			return result;
		}

		// Token: 0x06000916 RID: 2326 RVA: 0x000C562F File Offset: 0x000C382F
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x06000917 RID: 2327 RVA: 0x000C5638 File Offset: 0x000C3838
		protected void gvData_RowCommand(object sender, GridViewCommandEventArgs e)
		{
			if (e.CommandName == "Edit")
			{
				base.Response.Redirect(string.Concat(new object[]
				{
					"JC_EC_User_edit.aspx?ecid=",
					this.id,
					"&id=",
					e.CommandArgument,
					"&MenuId=",
					base.Request.QueryString["MenuId"]
				}));
			}
			if (e.CommandName == "Detail")
			{
				base.Response.Redirect(string.Concat(new object[]
				{
					"JC_EC_User.aspx?ecid=",
					this.id,
					"&id=",
					e.CommandArgument,
					"&MenuId=",
					base.Request.QueryString["MenuId"]
				}));
			}
		}

		// Token: 0x0400112E RID: 4398
		private string id = string.Empty;

		// Token: 0x0400112F RID: 4399
		protected HtmlForm form1;

		// Token: 0x04001130 RID: 4400
		protected GridView gvData;

		// Token: 0x04001131 RID: 4401
		protected Panel pnlAdmin;

		// Token: 0x04001132 RID: 4402
		protected AspNetPager AspNetPager1;
	}
}
