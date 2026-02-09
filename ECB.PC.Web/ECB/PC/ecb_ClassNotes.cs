using System;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Model;

namespace ECB.PC.Web.ECB.PC
{
	// Token: 0x0200000D RID: 13
	public class ecb_ClassNotes : AdminCommonJC
	{
		// Token: 0x0600003C RID: 60 RVA: 0x00005D24 File Offset: 0x00003F24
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
				this.lblDate.Text = Convert.ToDateTime(jc_SchoolNotes2.NoteDate).ToString("yyyy-MM-dd HH:mm:ss") + "    " + jc_SchoolNotes2.Creator;
				this.lblContent.Text = ((jc_SchoolNotes2.NoteContent == null) ? "" : jc_SchoolNotes2.NoteContent);
				return;
			}
			throw new Exception("参数错误,初始化失败!");
		}

		// Token: 0x04000093 RID: 147
		protected HtmlForm form1;

		// Token: 0x04000094 RID: 148
		protected Label lblTitle;

		// Token: 0x04000095 RID: 149
		protected Label lblDate;

		// Token: 0x04000096 RID: 150
		protected Label lblContent;
	}
}
