using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace YunEdu.Web.Admin.jc_infos
{
	// Token: 0x0200005D RID: 93
	public class JC_NotePop_edit : AdminCommonJC
	{
		// Token: 0x0600023C RID: 572 RVA: 0x0002B9C0 File Offset: 0x00029BC0
		protected void Page_Load(object sender, EventArgs e)
		{
			base.CheckIsHistory(false);
			if (!string.IsNullOrEmpty(base.Request.QueryString["id"]))
			{
				Guid.TryParse(base.Request.QueryString["id"], out this._id);
			}
			if (!base.IsPostBack)
			{
				this.BindRoleList();
				if (this._id != Guid.Empty)
				{
					this.ShowInfo(this._id);
				}
			}
			this.Session["path"] = CodeTable.GetDirectory(base.modelAreaUser.ColumnPath, base.UserName, CodeTable.FileType.files);
		}

		// Token: 0x0600023D RID: 573 RVA: 0x0002BA64 File Offset: 0x00029C64
		private void BindRoleList()
		{
			ListItem listItem = new ListItem();
			listItem.Text = "校级管理员";
			listItem.Value = 4.ToString();
			this.chkRoles.Items.Add(listItem);
			ListItem listItem2 = new ListItem();
			listItem2.Text = "教师";
			listItem2.Value = 6.ToString();
			this.chkRoles.Items.Add(listItem2);
		}

		// Token: 0x0600023E RID: 574 RVA: 0x0002BAD4 File Offset: 0x00029CD4
		private void ShowInfo(Guid id)
		{
			this.modelNotePop = this.bllNotePop.GetModel(id);
			if (this.modelNotePop != null)
			{
				this.txtContents.Text = this.modelNotePop.NoteContent;
				List<string> list = this.modelNotePop.RoleLevels.Split(new char[]
				{
					','
				}).ToList<string>();
				if (list.Contains(4.ToString()))
				{
					this.chkRoles.Items.FindByValue(4.ToString()).Selected = true;
				}
				if (list.Contains(6.ToString()))
				{
					this.chkRoles.Items.FindByValue(6.ToString()).Selected = true;
				}
			}
		}

		// Token: 0x0600023F RID: 575 RVA: 0x0002BB9C File Offset: 0x00029D9C
		protected void btnSave_Click(object sender, EventArgs e)
		{
			if (string.IsNullOrEmpty(this.txtTitle.Text.Trim()))
			{
				MessageBox.Show(this, "请填写标题！");
				return;
			}
			if (string.IsNullOrEmpty(this.txtContents.Text.Trim()))
			{
				MessageBox.Show(this, "请填内容！");
				return;
			}
			List<string> list = new List<string>();
			foreach (object obj in this.chkRoles.Items)
			{
				ListItem listItem = (ListItem)obj;
				if (listItem.Selected)
				{
					list.Add(listItem.Value);
				}
			}
			if (this._id != Guid.Empty)
			{
				this.modelNotePop = this.bllNotePop.GetModel(this._id);
				this.modelNotePop.Title = this.txtTitle.Text.Trim();
				this.modelNotePop.NoteContent = this.txtContents.Text;
				this.modelNotePop.RoleLevels = string.Join("|", list);
				this.bllNotePop.Update(this.modelNotePop);
				this.Page.ClientScript.RegisterClientScriptBlock(base.GetType(), "msg", "<script>alert('修改成功!');closeEdit('refresh');</script>");
				return;
			}
			this.modelNotePop = new YunEdu.Model.JC_NotePop();
			this.modelNotePop.ColumnId = base.modelAreaUser.ColumnID;
			this.modelNotePop.ColumnPath = base.modelAreaUser.ColumnPath;
			this.modelNotePop.IsEnable = false;
			this.modelNotePop.Title = this.txtTitle.Text.Trim();
			this.modelNotePop.NoteContent = this.txtContents.Text;
			this.modelNotePop.RoleLevels = string.Join("|", list);
			this.modelNotePop.Creator = new Guid(base.UserId);
			this.modelNotePop.CreateTime = DateTime.Now;
			this.bllNotePop.Add(this.modelNotePop);
			this.Page.ClientScript.RegisterClientScriptBlock(base.GetType(), "msg", "<script>alert('添加成功!');closeEdit('refresh');</script>");
		}

		// Token: 0x040004A8 RID: 1192
		private Guid _id = Guid.Empty;

		// Token: 0x040004A9 RID: 1193
		private YunEdu.BLL.JC_NotePop bllNotePop = new YunEdu.BLL.JC_NotePop();

		// Token: 0x040004AA RID: 1194
		private YunEdu.Model.JC_NotePop modelNotePop = new YunEdu.Model.JC_NotePop();

		// Token: 0x040004AB RID: 1195
		protected HtmlForm form1;

		// Token: 0x040004AC RID: 1196
		protected TextBox txtTitle;

		// Token: 0x040004AD RID: 1197
		protected TextBox txtContents;

		// Token: 0x040004AE RID: 1198
		protected CheckBoxList chkRoles;

		// Token: 0x040004AF RID: 1199
		protected Button btnSave;
	}
}
