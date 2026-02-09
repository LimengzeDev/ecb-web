using System;
using System.Linq;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using SC.BLL;
using SC.Model;
using YunEdu.Authority;
using YunEdu.Common;
using YunEdu.Model;

namespace SC.Web.SC
{
	// Token: 0x02000005 RID: 5
	public class SC_Record_edit : AdminCommonJC
	{
		// Token: 0x0600000D RID: 13 RVA: 0x000033B0 File Offset: 0x000015B0
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!string.IsNullOrEmpty(base.Request.QueryString["id"]))
			{
				this._id = new Guid(base.Request.QueryString["id"]);
			}
			if (!base.IsPostBack)
			{
				if (base.RoleLevel.Contains(4.ToString()))
				{
					this.trBeginDate.Visible = false;
					this.trEndDate.Visible = false;
				}
				bool flag = 1 == 0;
				this.ShowEditInfo();
			}
		}

		// Token: 0x0600000E RID: 14 RVA: 0x00003450 File Offset: 0x00001650
		private void ShowEditInfo()
		{
			SC.Model.SC_Record model = this.bll_SC_Record.GetModel(this._id);
			if (model != null)
			{
				this.txtTitle.Text = model.Title;
				this.txtSubTitle.Text = model.SubTitle;
				this.txtRemark.Text = model.Remark;
				this.txtStartTime.Text = model.BeginDate.Value.ToString("yyyy-MM-dd");
				this.txtEndTime.Text = model.EndDate.Value.ToString("yyyy-MM-dd");
			}
		}

		// Token: 0x0600000F RID: 15 RVA: 0x00003504 File Offset: 0x00001704
		protected void btnSubmit_Click(object sender, EventArgs e)
		{
			if (string.IsNullOrEmpty(this.txtTitle.Text.Trim()))
			{
				MessageBox.Show(this, "请填写标题！");
			}
			else if (this._id == Guid.Empty)
			{
				if (base.RoleLevel.Contains(2.ToString()))
				{
					if (string.IsNullOrEmpty(this.txtStartTime.Text.Trim()))
					{
						MessageBox.Show(this, "请填写开始时间！");
						return;
					}
					if (string.IsNullOrEmpty(this.txtEndTime.Text.Trim()))
					{
						MessageBox.Show(this, "请填写结束时间！");
						return;
					}
					SC.Model.SC_Record sc_Record = new SC.Model.SC_Record();
					sc_Record.ColumnID = base.modelAreaUser.ColumnID;
					sc_Record.ColumnPath = base.modelAreaUser.ColumnPath;
					sc_Record.Title = this.txtTitle.Text.Trim();
					sc_Record.SubTitle = this.txtSubTitle.Text.Trim();
					sc_Record.Remark = this.txtRemark.Text.Trim();
					sc_Record.BeginDate = new DateTime?(DateTime.Parse(this.txtStartTime.Text.Trim()));
					sc_Record.EndDate = new DateTime?(DateTime.Parse(this.txtEndTime.Text.Trim()));
					sc_Record.Creator = new Guid(base.UserId);
					sc_Record.CreateTime = new DateTime?(DateTime.Now);
					this.bll_SC_Record.Add(sc_Record);
				}
				else if (base.RoleLevel.Contains(4.ToString()))
				{
					JC_TermInfos jc_TermInfos = base.ModelTermInfos(base.modelAreaUser.ColumnID.ToString());
					if (jc_TermInfos == null)
					{
						MessageBox.Show(this, "当前学期未创建！");
						return;
					}
					SC.Model.SC_Record sc_Record = new SC.Model.SC_Record();
					sc_Record.ColumnID = base.modelAreaUser.ColumnID;
					sc_Record.ColumnPath = base.modelAreaUser.ColumnPath;
					sc_Record.Title = this.txtTitle.Text.Trim();
					sc_Record.SubTitle = this.txtSubTitle.Text.Trim();
					sc_Record.Remark = this.txtRemark.Text.Trim();
					sc_Record.TermId = jc_TermInfos.ID;
					sc_Record.SchoolYear = jc_TermInfos.SchoolYear;
					sc_Record.BeginDate = new DateTime?(jc_TermInfos.BeginDate);
					sc_Record.EndDate = new DateTime?(jc_TermInfos.EndDate);
					sc_Record.Creator = new Guid(base.UserId);
					sc_Record.CreateTime = new DateTime?(DateTime.Now);
					this.bll_SC_Record.Add(sc_Record);
				}
				this.Page.ClientScript.RegisterClientScriptBlock(base.GetType(), "msg", "<script>alert('添加成功!');closeEdit('refresh');</script>");
			}
			else
			{
				SC.Model.SC_Record sc_Record = this.bll_SC_Record.GetModel(this._id);
				sc_Record.Title = this.txtTitle.Text.Trim();
				sc_Record.SubTitle = this.txtSubTitle.Text.Trim();
				sc_Record.Remark = this.txtRemark.Text.Trim();
				this.bll_SC_Record.Update(sc_Record);
				this.Page.ClientScript.RegisterClientScriptBlock(base.GetType(), "msg", "<script>alert('修改成功!');closeEdit('refresh');</script>");
			}
		}

		// Token: 0x0400001D RID: 29
		private SC.BLL.SC_Record bll_SC_Record = new SC.BLL.SC_Record();

		// Token: 0x0400001E RID: 30
		private Guid _id = Guid.Empty;

		// Token: 0x0400001F RID: 31
		protected HtmlForm form1;

		// Token: 0x04000020 RID: 32
		protected TextBox txtTitle;

		// Token: 0x04000021 RID: 33
		protected RequiredFieldValidator RequiredFieldValidator1;

		// Token: 0x04000022 RID: 34
		protected TextBox txtSubTitle;

		// Token: 0x04000023 RID: 35
		protected HtmlTableRow trBeginDate;

		// Token: 0x04000024 RID: 36
		protected TextBox txtStartTime;

		// Token: 0x04000025 RID: 37
		protected RequiredFieldValidator RequiredFieldValidator2;

		// Token: 0x04000026 RID: 38
		protected HtmlTableRow trEndDate;

		// Token: 0x04000027 RID: 39
		protected TextBox txtEndTime;

		// Token: 0x04000028 RID: 40
		protected RequiredFieldValidator RequiredFieldValidator3;

		// Token: 0x04000029 RID: 41
		protected TextBox txtRemark;

		// Token: 0x0400002A RID: 42
		protected RequiredFieldValidator RequiredFieldValidator4;

		// Token: 0x0400002B RID: 43
		protected Button btnSubmit;
	}
}
