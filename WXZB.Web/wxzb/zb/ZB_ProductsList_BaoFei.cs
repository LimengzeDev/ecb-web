using System;
using System.Linq;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using WXZB.BLL;
using WXZB.Model;
using YunEdu.Authority;
using YunEdu.Common;

namespace WXZB.Web.wxzb.zb
{
	// Token: 0x0200006D RID: 109
	public class ZB_ProductsList_BaoFei : AdminCommonJC
	{
		// Token: 0x06000282 RID: 642 RVA: 0x0002F970 File Offset: 0x0002DB70
		protected void Page_Load(object sender, EventArgs e)
		{
			base.CheckIsHistory(false);
			if (!base.IsPostBack)
			{
				if (!string.IsNullOrEmpty(base.Request.QueryString["Id"].ToString()))
				{
					this.str_id = base.Request.QueryString["Id"].ToString();
					this.hidId.Value = this.str_id;
					this.DivBackReson.Visible = false;
					this.Bind();
				}
			}
		}

		// Token: 0x06000283 RID: 643 RVA: 0x0002FA00 File Offset: 0x0002DC00
		private void Bind()
		{
			this.model_DeviceInfo = this.bll_DeviceInfo.GetModel(new Guid(this.str_id));
			this.txtBaoFeiReason.Text = this.model_DeviceInfo.BaoFeiReason;
			if (this.model_DeviceInfo.IsBfPass != null)
			{
				if (!string.IsNullOrEmpty(this.model_DeviceInfo.IsBfPassReason))
				{
					this.DivBackReson.Visible = true;
					this.btnDelete.Visible = true;
					this.txtIsPassReason.Text = this.model_DeviceInfo.IsBfPassReason;
				}
				if (!string.IsNullOrEmpty(this.model_DeviceInfo.BaoFeiReason))
				{
					this.btnDelete.Visible = true;
					this.txtIsPassReason.Text = this.model_DeviceInfo.IsBfPassReason;
				}
			}
			if (!string.IsNullOrEmpty(this.model_DeviceInfo.BaoFeiReason))
			{
				this.btnDelete.Visible = true;
			}
			if (this.model_DeviceInfo.DeviceState == 4)
			{
				this.btnDelete.Visible = false;
				this.benNormal.Visible = true;
			}
		}

		// Token: 0x06000284 RID: 644 RVA: 0x0002FB48 File Offset: 0x0002DD48
		protected void btnSubmit_Click(object sender, EventArgs e)
		{
			if (!string.IsNullOrEmpty(this.hidId.Value) && !string.IsNullOrEmpty(this.txtBaoFeiReason.Text))
			{
				this.model_DeviceInfo = this.bll_DeviceInfo.GetModel(new Guid(this.hidId.Value));
				if (this.model_DeviceInfo.DeviceState == 0 || this.model_DeviceInfo.DeviceState == 5)
				{
					this.model_DeviceInfo.BaoFeiReason = this.txtBaoFeiReason.Text;
					this.model_DeviceInfo.DeviceState = new int?(5);
					this.model_DeviceInfo.IsBfPass = null;
					this.model_DeviceInfo.IsBfPassReason = null;
					this.model_MaintainRecord.Id = Guid.NewGuid();
					this.model_MaintainRecord.MaintainId = this.model_DeviceInfo.Id;
					this.model_MaintainRecord.DeviceState = this.model_DeviceInfo.DeviceState;
					this.model_MaintainRecord.ColumnId = this.model_DeviceInfo.ColumnId;
					this.model_MaintainRecord.ColumnPath = this.model_DeviceInfo.ColumnPath;
					this.model_MaintainRecord.UserId = new Guid(base.UserId);
					this.model_MaintainRecord.Time = new DateTime?(DateTime.Now);
					this.model_MaintainRecord.Summary = "装备 :" + this.model_DeviceInfo.DeviceName + " 申请报废";
					if (this.bll_DeviceInfo.Update(this.model_DeviceInfo) && this.bll_MaintainRecord.Add(this.model_MaintainRecord))
					{
						base.ClientScript.RegisterClientScriptBlock(base.GetType(), "close", "<script> alert('提交成功!'); ColseWindow(); </script>");
					}
				}
				else
				{
					base.ClientScript.RegisterClientScriptBlock(base.GetType(), "close", "<script> alert('只有\"正常使用\"和\"申请报废\"状态下的装备可提交！');</script>");
				}
			}
		}

		// Token: 0x06000285 RID: 645 RVA: 0x0002FD71 File Offset: 0x0002DF71
		protected void btnDelete_Click(object sender, EventArgs e)
		{
			this.ClearData();
		}

		// Token: 0x06000286 RID: 646 RVA: 0x0002FD7C File Offset: 0x0002DF7C
		protected void benNormal_Click(object sender, EventArgs e)
		{
			if (base.RoleLevel.Contains(3.ToString()))
			{
				this.ClearData();
			}
			else
			{
				MessageBox.Show(this, "只有县区级及以上角色拥有恢复权限！");
			}
		}

		// Token: 0x06000287 RID: 647 RVA: 0x0002FDC0 File Offset: 0x0002DFC0
		protected void ClearData()
		{
			this.model_DeviceInfo = this.bll_DeviceInfo.GetModel(new Guid(this.hidId.Value));
			this.model_DeviceInfo.IsBfPassReason = null;
			this.model_DeviceInfo.IsBfPass = null;
			this.model_DeviceInfo.DeviceState = new int?(0);
			this.model_DeviceInfo.MarkBaoFeiUser = default(Guid);
			this.model_DeviceInfo.BaoFeiTime = null;
			this.model_DeviceInfo.BaoFeiReason = null;
			this.model_MaintainRecord.Id = Guid.NewGuid();
			this.model_MaintainRecord.MaintainId = this.model_DeviceInfo.Id;
			this.model_MaintainRecord.DeviceState = this.model_DeviceInfo.DeviceState;
			this.model_MaintainRecord.ColumnId = this.model_DeviceInfo.ColumnId;
			this.model_MaintainRecord.ColumnPath = this.model_DeviceInfo.ColumnPath;
			this.model_MaintainRecord.UserId = new Guid(base.UserId);
			this.model_MaintainRecord.Time = new DateTime?(DateTime.Now);
			this.model_MaintainRecord.Summary = "将装备" + this.model_DeviceInfo.DeviceName + "恢复正常使用";
			string text = base.modelAreaUser.UserId.ToString();
			if (this.bll_DeviceInfo.Update(this.model_DeviceInfo) && this.bll_MaintainRecord.Add(this.model_MaintainRecord))
			{
				base.ClientScript.RegisterClientScriptBlock(base.GetType(), "close", "<script> alert('恢复成功!'); ColseWindow(); </script>");
			}
		}

		// Token: 0x040005C6 RID: 1478
		private WXZB.BLL.ZB_DeviceInfo bll_DeviceInfo = new WXZB.BLL.ZB_DeviceInfo();

		// Token: 0x040005C7 RID: 1479
		private WXZB.Model.ZB_DeviceInfo model_DeviceInfo = new WXZB.Model.ZB_DeviceInfo();

		// Token: 0x040005C8 RID: 1480
		private WXZB.BLL.ZB_MaintainRecord bll_MaintainRecord = new WXZB.BLL.ZB_MaintainRecord();

		// Token: 0x040005C9 RID: 1481
		private WXZB.Model.ZB_MaintainRecord model_MaintainRecord = new WXZB.Model.ZB_MaintainRecord();

		// Token: 0x040005CA RID: 1482
		public string str_id = string.Empty;

		// Token: 0x040005CB RID: 1483
		protected HtmlForm form1;

		// Token: 0x040005CC RID: 1484
		protected TextBox txtBaoFeiReason;

		// Token: 0x040005CD RID: 1485
		protected HtmlTableRow DivBackReson;

		// Token: 0x040005CE RID: 1486
		protected TextBox txtIsPassReason;

		// Token: 0x040005CF RID: 1487
		protected Button btnSubmit;

		// Token: 0x040005D0 RID: 1488
		protected Button btnDelete;

		// Token: 0x040005D1 RID: 1489
		protected Button benNormal;

		// Token: 0x040005D2 RID: 1490
		protected Button btnExit;

		// Token: 0x040005D3 RID: 1491
		protected HiddenField hidId;
	}
}
