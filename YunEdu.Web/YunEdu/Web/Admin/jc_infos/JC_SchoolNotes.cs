using System;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Model;

namespace YunEdu.Web.Admin.jc_infos
{
	// Token: 0x02000173 RID: 371
	public class JC_SchoolNotes : AdminCommonJC
	{
		// Token: 0x06000A8F RID: 2703 RVA: 0x000E6358 File Offset: 0x000E4558
		protected void Page_Load(object sender, EventArgs e)
		{
			new YunEdu.BLL.JC_MessageRead();
			if (!string.IsNullOrEmpty(base.Request.QueryString["ID"]))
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

		// Token: 0x04001598 RID: 5528
		protected HtmlForm form1;

		// Token: 0x04001599 RID: 5529
		protected Label lblTitle;

		// Token: 0x0400159A RID: 5530
		protected Label lblDate;

		// Token: 0x0400159B RID: 5531
		protected Label lblContent;
	}
}
