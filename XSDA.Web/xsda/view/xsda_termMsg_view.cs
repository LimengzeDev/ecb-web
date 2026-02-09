using System;
using System.Data;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using XSDA.BLL;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Model;

namespace XSDA.Web.xsda.view
{
	// Token: 0x02000041 RID: 65
	public class xsda_termMsg_view : AdminCommonJC
	{
		// Token: 0x06000187 RID: 391 RVA: 0x00018604 File Offset: 0x00016804
		protected void Page_Load(object sender, EventArgs e)
		{
			DA_XS_Comment da_XS_Comment = new DA_XS_Comment();
			YunEdu.BLL.JC_TermInfos jc_TermInfos = new YunEdu.BLL.JC_TermInfos();
			YunEdu.Model.JC_TermInfos jc_TermInfos2 = new YunEdu.Model.JC_TermInfos();
			Guid guid;
			Guid guid2;
			if (!string.IsNullOrEmpty(base.Request.QueryString["termid"]) && Guid.TryParse(base.Request.QueryString["termid"], out guid) && !string.IsNullOrEmpty(base.Request.QueryString["studentid"]) && Guid.TryParse(base.Request.QueryString["studentid"], out guid2))
			{
				jc_TermInfos2 = jc_TermInfos.GetModel(guid);
				if (jc_TermInfos2 != null)
				{
					this.lblTerm.Text = jc_TermInfos2.SchoolYear.Replace("-", "至") + "学年" + jc_TermInfos2.TermName;
				}
				DataTable dataTable = da_XS_Comment.GetList(string.Format("TermId='{0}' and StudentId='{1}' and Type='{2}'", guid, guid2, 1.ToString())).Tables[0];
				if (dataTable.Rows.Count > 0)
				{
					DataRow[] array = dataTable.Select(string.Format("CreatorType='{0}' and CreatorUserId=StudentId", 1.ToString()));
					if (array.Length > 0)
					{
						this.lblSelf.Text = array[0]["Contents"].ToString();
						this.lblTarget.Text = array[0]["Target"].ToString();
					}
					DataRow[] array2 = dataTable.Select(string.Format("CreatorType='{0}' ", 2.ToString()));
					if (array2.Length > 0)
					{
						this.lblFamily.Text = array2[0]["Contents"].ToString();
					}
					DataRow[] array3 = dataTable.Select(string.Format("CreatorType='{0}'", 3.ToString()));
					if (array3.Length > 0)
					{
						this.lblTeacher.Text = array3[0]["Contents"].ToString();
					}
				}
			}
		}

		// Token: 0x0400036B RID: 875
		protected HtmlForm form1;

		// Token: 0x0400036C RID: 876
		protected Label lblTerm;

		// Token: 0x0400036D RID: 877
		protected Label lblTarget;

		// Token: 0x0400036E RID: 878
		protected Label lblSelf;

		// Token: 0x0400036F RID: 879
		protected Label lblFamily;

		// Token: 0x04000370 RID: 880
		protected Label lblTeacher;
	}
}
