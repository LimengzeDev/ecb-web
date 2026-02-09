using System;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Model;

namespace ECB.PC.Web.ECB.PC
{
	// Token: 0x0200008A RID: 138
	public class JC_SchoolNotes : AdminCommonJC
	{
		// Token: 0x06000382 RID: 898 RVA: 0x000443E0 File Offset: 0x000425E0
		protected void Page_Load(object sender, EventArgs e)
		{
			YunEdu.BLL.JC_MessageRead jc_MessageRead = new YunEdu.BLL.JC_MessageRead();
			bool flag = !string.IsNullOrEmpty(base.Request.QueryString["ID"]);
			if (flag)
			{
				string g = base.Request.QueryString["ID"];
				YunEdu.BLL.JC_SchoolNotes jc_SchoolNotes = new YunEdu.BLL.JC_SchoolNotes();
				YunEdu.Model.JC_SchoolNotes jc_SchoolNotes2 = new YunEdu.Model.JC_SchoolNotes();
				jc_SchoolNotes2 = jc_SchoolNotes.GetModel(new Guid(g));
				this.lblTitle.Text = ((jc_SchoolNotes2.NoteTitle == null) ? "" : jc_SchoolNotes2.NoteTitle);
				this.lblDate.Text = jc_SchoolNotes2.NoteDate.ToString() + "    " + jc_SchoolNotes2.Creator;
				this.lblContent.Text = ((jc_SchoolNotes2.NoteContent == null) ? "" : jc_SchoolNotes2.NoteContent);
				return;
			}
			throw new Exception("参数错误,初始化失败!");
		}

		// Token: 0x040007BB RID: 1979
		protected HtmlForm form1;

		// Token: 0x040007BC RID: 1980
		protected Label lblTitle;

		// Token: 0x040007BD RID: 1981
		protected Label lblDate;

		// Token: 0x040007BE RID: 1982
		protected Label lblContent;
	}
}
