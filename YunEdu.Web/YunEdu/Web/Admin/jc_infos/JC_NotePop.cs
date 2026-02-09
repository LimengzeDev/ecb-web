using System;
using System.Linq;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Model;

namespace YunEdu.Web.Admin.jc_infos
{
	// Token: 0x0200005C RID: 92
	public class JC_NotePop : AdminCommonJC
	{
		// Token: 0x06000239 RID: 569 RVA: 0x0002B75C File Offset: 0x0002995C
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.IsPostBack)
			{
				if (base.RoleLevel.Contains(4.ToString()) || base.RoleLevel.Contains(6.ToString()))
				{
					Guid empty = Guid.Empty;
					if (Guid.TryParse(base.Request.QueryString["id"], out empty))
					{
						this.modelNotePop = this.bllNotePop.GetModel(empty);
					}
					else
					{
						this.modelNotePop = this.bllNotePop.GetEnabled(base.modelAreaUser.ParentID.Value);
					}
					if (this.modelNotePop == null)
					{
						this.lblContent.Text = "暂无信息！";
						return;
					}
					string[] first = this.modelNotePop.RoleLevels.Split(new char[]
					{
						'|'
					});
					if (first.Intersect(base.RoleLevel).Count<string>() > 0)
					{
						if (this.modelNotePop.IsEnable && !this.bllNotePopRead.IsReaded(new Guid(base.UserId), this.modelNotePop.Id))
						{
							this.pnlButtons.Visible = true;
						}
						this.hidNotePopId.Value = this.modelNotePop.Id.ToString();
						this.lblContent.Text = this.modelNotePop.NoteContent;
						return;
					}
					this.lblContent.Text = "暂无信息！";
					return;
				}
				else
				{
					this.lblContent.Text = "暂无信息！";
				}
			}
		}

		// Token: 0x0600023A RID: 570 RVA: 0x0002B8EC File Offset: 0x00029AEC
		protected void btnNoRemind_Click(object sender, EventArgs e)
		{
			if (!string.IsNullOrEmpty(this.hidNotePopId.Value))
			{
				YunEdu.Model.JC_NotePop model = this.bllNotePop.GetModel(new Guid(this.hidNotePopId.Value));
				if (model != null && model.IsEnable)
				{
					Guid userId = new Guid(base.UserId);
					if (!this.bllNotePopRead.IsReaded(userId, model.Id))
					{
						YunEdu.Model.JC_NotePopRead jc_NotePopRead = new YunEdu.Model.JC_NotePopRead();
						jc_NotePopRead.NotePopId = model.Id;
						jc_NotePopRead.UserId = userId;
						jc_NotePopRead.ReadTime = DateTime.Now;
						this.bllNotePopRead.Add(jc_NotePopRead);
					}
				}
			}
			base.ClientScript.RegisterClientScriptBlock(base.GetType(), "close", "<script>CloseEdit();</script>");
		}

		// Token: 0x040004A0 RID: 1184
		private YunEdu.BLL.JC_NotePop bllNotePop = new YunEdu.BLL.JC_NotePop();

		// Token: 0x040004A1 RID: 1185
		private YunEdu.BLL.JC_NotePopRead bllNotePopRead = new YunEdu.BLL.JC_NotePopRead();

		// Token: 0x040004A2 RID: 1186
		private YunEdu.Model.JC_NotePop modelNotePop;

		// Token: 0x040004A3 RID: 1187
		protected HtmlForm form1;

		// Token: 0x040004A4 RID: 1188
		protected Label lblContent;

		// Token: 0x040004A5 RID: 1189
		protected Panel pnlButtons;

		// Token: 0x040004A6 RID: 1190
		protected Button btnNoRemind;

		// Token: 0x040004A7 RID: 1191
		protected HiddenField hidNotePopId;
	}
}
