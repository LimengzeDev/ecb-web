using System;
using System.Data;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using WXZB.BLL;
using WXZB.Model;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;

namespace WXZB.Web.wxzb.QRcode
{
	// Token: 0x02000021 RID: 33
	public class ZB_Qrcode_Order_Edit : AdminCommonJC
	{
		// Token: 0x060000B9 RID: 185 RVA: 0x0000F3FC File Offset: 0x0000D5FC
		protected void Page_Load(object sender, EventArgs e)
		{
			base.CheckIsHistory(false);
			if (!base.IsPostBack)
			{
				this.Show();
				this.BindExpress();
			}
		}

		// Token: 0x060000BA RID: 186 RVA: 0x0000F42C File Offset: 0x0000D62C
		public void Show()
		{
			if (!string.IsNullOrEmpty(base.Request.QueryString["Id"]))
			{
				this.model_Qrcode_Order = this.bll_Qrcode_Order.GetModel(new Guid(base.Request.QueryString["Id"]));
				this.lblOrderNo.Text = this.model_Qrcode_Order.OrderNo;
				this.lblOut_trade_no.Text = this.model_Qrcode_Order.Out_trade_no;
			}
		}

		// Token: 0x060000BB RID: 187 RVA: 0x0000F4B4 File Offset: 0x0000D6B4
		public void BindExpress()
		{
			DataTable dataTable = new Site_DictType().GetList("DictTypeNo='Express'").Tables[0];
			if (dataTable.Rows.Count > 0)
			{
				string strWhere = "DictTypeId='" + dataTable.Rows[0]["DictTypeId"] + "'";
				DataSet model = GetRecordByPageOrder.GetModel("Site_Dictionary", "*", strWhere, null);
				this.ddlExpress.DataSource = model;
				this.ddlExpress.DataTextField = "DictText";
				this.ddlExpress.DataValueField = "DictValue";
				this.ddlExpress.DataBind();
			}
		}

		// Token: 0x060000BC RID: 188 RVA: 0x0000F568 File Offset: 0x0000D768
		protected void btnsubmit_Click(object sender, EventArgs e)
		{
			if (this.txtExpressNo.Text.Trim() != "")
			{
				this.model_Qrcode_Order = this.bll_Qrcode_Order.GetModel(new Guid(base.Request.QueryString["Id"]));
				this.model_Qrcode_Order.ExpressType = this.ddlExpress.SelectedValue;
				this.model_Qrcode_Order.ExpressNo = this.txtExpressNo.Text.Trim();
				this.model_Qrcode_Order.OrderStatus = Convert.ToString(3);
				if (this.bll_Qrcode_Order.Update(this.model_Qrcode_Order))
				{
					base.ClientScript.RegisterClientScriptBlock(base.GetType(), "msg", "<script>alert('编辑成功！');ParentLoad();</script>");
				}
				else
				{
					base.ClientScript.RegisterClientScriptBlock(base.GetType(), "msg", "<script>alert('编辑失败！');ParentLoad();</script>");
				}
			}
		}

		// Token: 0x040001B5 RID: 437
		private WXZB.BLL.ZB_Qrcode_Order bll_Qrcode_Order = new WXZB.BLL.ZB_Qrcode_Order();

		// Token: 0x040001B6 RID: 438
		private WXZB.Model.ZB_Qrcode_Order model_Qrcode_Order = new WXZB.Model.ZB_Qrcode_Order();

		// Token: 0x040001B7 RID: 439
		protected HtmlForm form1;

		// Token: 0x040001B8 RID: 440
		protected Label lblOrderNo;

		// Token: 0x040001B9 RID: 441
		protected Label lblOut_trade_no;

		// Token: 0x040001BA RID: 442
		protected DropDownList ddlExpress;

		// Token: 0x040001BB RID: 443
		protected TextBox txtExpressNo;

		// Token: 0x040001BC RID: 444
		protected RequiredFieldValidator RequiredFieldValidator1;

		// Token: 0x040001BD RID: 445
		protected Button btnsubmit;

		// Token: 0x040001BE RID: 446
		protected Button btncancel;
	}
}
