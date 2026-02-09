using System;
using System.Data;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace YunEdu.Web.Admin.jc_infos
{
	// Token: 0x0200017F RID: 383
	public class JC_StudentComment : AdminCommonJC
	{
		// Token: 0x06000AD9 RID: 2777 RVA: 0x000E9EB8 File Offset: 0x000E80B8
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!string.IsNullOrEmpty(base.Request.QueryString["ID"]))
			{
				this.ID = base.Request.QueryString["ID"].ToString();
				if (!base.IsPostBack)
				{
					DataSet model = GetRecordByPageOrder.GetModel("JC_StudentComment a left join  JC_StudentInfos b on a.StudentId=b.ID left join JC_ClassInfos c on a.ClassID=c.ID left join JC_TermInfos d on a.TermID=d.ID", "a.*,b.StudentName,c.ClassName,d.TermName,d.SchoolYear", string.Format("a.ID='{0}'", this.ID), null);
					if (model != null && model.Tables.Count > 0 && model.Tables[0].Rows.Count > 0)
					{
						DataRow dataRow = model.Tables[0].Rows[0];
						this.lblInfo.Text = string.Concat(new string[]
						{
							"[",
							dataRow["SchoolYear"].ToString(),
							"]",
							dataRow["TermName"].ToString(),
							"<br>",
							dataRow["ClassName"].ToString(),
							": ",
							dataRow["StudentName"].ToString()
						});
						this.txtComment.Value = dataRow["Contents"].ToString();
						return;
					}
				}
			}
			else
			{
				this.btnSubmit.Visible = false;
			}
		}

		// Token: 0x06000ADA RID: 2778 RVA: 0x000EA028 File Offset: 0x000E8228
		protected void btnSubmit_Click(object sender, EventArgs e)
		{
			this.modeComment = this.bllCommnet.GetModel(new Guid(this.ID));
			if (this.modeComment != null)
			{
				this.modeComment.Contents = this.txtComment.Value;
				if (this.bllCommnet.Update(this.modeComment))
				{
					MessageBox.Show(this, "修改成功");
					this.Page.ClientScript.RegisterClientScriptBlock(base.GetType(), "msg1", "<script>CloseBox();</script>");
				}
			}
		}

		// Token: 0x04001634 RID: 5684
		private YunEdu.BLL.JC_StudentComment bllCommnet = new YunEdu.BLL.JC_StudentComment();

		// Token: 0x04001635 RID: 5685
		private YunEdu.Model.JC_StudentComment modeComment = new YunEdu.Model.JC_StudentComment();

		// Token: 0x04001636 RID: 5686
		private new string ID = string.Empty;

		// Token: 0x04001637 RID: 5687
		protected HtmlForm form1;

		// Token: 0x04001638 RID: 5688
		protected Label lblInfo;

		// Token: 0x04001639 RID: 5689
		protected HtmlTextArea txtComment;

		// Token: 0x0400163A RID: 5690
		protected Button btnSubmit;
	}
}
