using System;
using System.Data;
using System.Text;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using XSBD.BLL;
using YunEdu.Authority;

namespace XSBD.Web.xsbd
{
	// Token: 0x02000007 RID: 7
	public class BD_Enroll_School : AdminCommonJC
	{
		// Token: 0x06000030 RID: 48 RVA: 0x0000411C File Offset: 0x0000231C
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.IsPostBack)
			{
				this.Bind();
			}
		}

		// Token: 0x06000031 RID: 49 RVA: 0x00004140 File Offset: 0x00002340
		private void Bind()
		{
			base.CheckIsHistory(false);
			string where = this.GetWhere();
			DataSet dataSource = this.bllStudentInfo.Enroll_School(where);
			this.gvInfo.DataSource = dataSource;
			this.gvInfo.DataBind();
		}

		// Token: 0x06000032 RID: 50 RVA: 0x00004184 File Offset: 0x00002384
		private string GetWhere()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("1=1");
			if (base.Request.QueryString["RegistrationId"] != null && base.Request.QueryString["ColumnId"] != null)
			{
				int num = Convert.ToInt32(base.Request.QueryString["ColumnId"]);
				Guid guid = new Guid(base.Request.QueryString["RegistrationId"]);
				stringBuilder.Append(string.Concat(new object[]
				{
					" and ColumnId=",
					num,
					" and  RegistrationId='",
					guid,
					"'"
				}));
			}
			if (this.txtSchool.Text.Trim() != "")
			{
				stringBuilder.Append("  and GraduateSchool like '%" + this.txtSchool.Text + "%' ");
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06000033 RID: 51 RVA: 0x000042AC File Offset: 0x000024AC
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x06000034 RID: 52 RVA: 0x000042B6 File Offset: 0x000024B6
		protected void btnselect_Click(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x04000016 RID: 22
		private BD_StudentInfo bllStudentInfo = new BD_StudentInfo();

		// Token: 0x04000017 RID: 23
		protected HtmlForm form1;

		// Token: 0x04000018 RID: 24
		protected Panel PnlJSearch;

		// Token: 0x04000019 RID: 25
		protected TextBox txtSchool;

		// Token: 0x0400001A RID: 26
		protected Button btnselect;

		// Token: 0x0400001B RID: 27
		protected GridView gvInfo;
	}
}
