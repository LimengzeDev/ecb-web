using System;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using HYKQ.BLL;
using HYKQ.Model;
using YunEdu.Authority;
using YunEdu.Common;

namespace HYKQ.Web.hykq
{
	// Token: 0x02000007 RID: 7
	public class HY_Room_edit : AdminCommonJC
	{
		// Token: 0x06000028 RID: 40 RVA: 0x000064BC File Offset: 0x000046BC
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!string.IsNullOrEmpty(base.Request.QueryString["ID"]))
			{
				Guid.TryParse(base.Request.QueryString["ID"], out this.ID);
			}
			if (!base.IsPostBack)
			{
				this.Show();
			}
		}

		// Token: 0x06000029 RID: 41 RVA: 0x0000651C File Offset: 0x0000471C
		public void Show()
		{
			this.model_Room = this.bll_Room.GetModel(this.ID);
			if (this.model_Room != null)
			{
				this.txtName.Text = StringHelper.ToHtml(this.model_Room.RoomName.ToString());
				this.txtAddr.Text = StringHelper.ToHtml(this.model_Room.RoomAddr.ToString());
				this.txtOrder.Text = StringHelper.ToHtml(this.model_Room.OrderId.ToString());
				this.txtDescription.Text = StringHelper.ToHtml(this.model_Room.Desc.ToString());
			}
		}

		// Token: 0x0600002A RID: 42 RVA: 0x000065DC File Offset: 0x000047DC
		protected void btnSubmit_Click(object sender, EventArgs e)
		{
			if (!this.bll_Room.Exists(this.ID, this.txtName.Text, base.modelAreaUser.ColumnID))
			{
				if (this.ID != Guid.Empty)
				{
					this.model_Room = this.bll_Room.GetModel(this.ID);
					this.model_Room.RoomName = StringHelper.ToText(this.txtName.Text.Trim());
					this.model_Room.RoomAddr = StringHelper.ToText(this.txtAddr.Text.Trim());
					this.model_Room.ColumnId = base.modelAreaUser.ColumnID;
					this.model_Room.ColumnPath = base.modelAreaUser.ColumnPath;
					this.model_Room.Creator = new Guid(base.UserId);
					this.model_Room.CreateTime = DateTime.Now;
					this.model_Room.OrderId = Convert.ToInt32(this.txtOrder.Text.Trim());
					this.model_Room.Desc = StringHelper.ToText(this.txtDescription.Text.Trim());
					if (this.bll_Room.Update(this.model_Room))
					{
						base.ClientScript.RegisterClientScriptBlock(base.GetType(), "close", "<script>alert('修改成功！');ColseWindow();</script>");
					}
				}
				else
				{
					this.model_Room = new HYKQ.Model.HY_Room();
					this.model_Room.RoomName = StringHelper.ToText(this.txtName.Text.Trim());
					this.model_Room.RoomAddr = StringHelper.ToText(this.txtAddr.Text.Trim());
					this.model_Room.ColumnId = base.modelAreaUser.ColumnID;
					this.model_Room.ColumnPath = base.modelAreaUser.ColumnPath;
					this.model_Room.Creator = new Guid(base.UserId);
					this.model_Room.CreateTime = DateTime.Now;
					this.model_Room.OrderId = Convert.ToInt32(this.txtOrder.Text.Trim());
					this.model_Room.Desc = StringHelper.ToText(this.txtDescription.Text.Trim());
					if (this.bll_Room.Add(this.model_Room))
					{
						base.ClientScript.RegisterClientScriptBlock(base.GetType(), "close", "<script>alert('添加成功！');ColseWindow();</script>");
					}
				}
			}
			else
			{
				base.ClientScript.RegisterClientScriptBlock(base.GetType(), "close", "<script>alert('名称存在重名！请更改');</script>");
			}
		}

		// Token: 0x04000046 RID: 70
		private HYKQ.Model.HY_Room model_Room = new HYKQ.Model.HY_Room();

		// Token: 0x04000047 RID: 71
		private HYKQ.BLL.HY_Room bll_Room = new HYKQ.BLL.HY_Room();

		// Token: 0x04000048 RID: 72
		public new Guid ID = Guid.Empty;

		// Token: 0x04000049 RID: 73
		protected HtmlForm form1;

		// Token: 0x0400004A RID: 74
		protected TextBox txtName;

		// Token: 0x0400004B RID: 75
		protected TextBox txtAddr;

		// Token: 0x0400004C RID: 76
		protected TextBox txtOrder;

		// Token: 0x0400004D RID: 77
		protected TextBox txtDescription;

		// Token: 0x0400004E RID: 78
		protected Button btnSubmit;

		// Token: 0x0400004F RID: 79
		protected Button btnExit;
	}
}
