using System;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using OA.BLL;
using OA.Common;
using OA.Model;
using YunEdu.Authority;

namespace OA.Web.oa.Admin.Goods
{
	// Token: 0x02000062 RID: 98
	public class goods_StorageOrder_check : AdminCommonJC
	{
		// Token: 0x0600024D RID: 589 RVA: 0x0002EC84 File Offset: 0x0002CE84
		protected void Page_Load(object sender, EventArgs e)
		{
			string text = base.Request.QueryString["id"];
			if (!base.IsPostBack)
			{
				if (text != null && text != "")
				{
					int orderId = Convert.ToInt32(base.Request.QueryString["id"]);
					this.ShowInfo(orderId);
				}
				else
				{
					this.modelUserinfo = this.bllUserinfo.GetModel(new Guid(base.UserId));
					string autoNumber = GetRecordByPageOrder.GetAutoNumber("KC", "OA_Goods_StorageOrder", "StorOrderNo");
					this.txtOrderNo.Value = autoNumber;
					this.txtTime.Value = (this.txtJiHua.Value = DateTime.Now.ToShortDateString());
					this.txtUName.Value = this.modelUserinfo.ShowName;
					this.txtDeptName.Value = this.blldept.GetUserDeptStr(this.modelUserinfo.DeptID.ToString(), "");
					if (!string.IsNullOrEmpty(base.Request.QueryString["type"]))
					{
						this.orderType = base.Request.QueryString["type"];
					}
					else
					{
						this.orderType = "rk";
					}
				}
				MessageBox.ResponseScript(this, "var orderType='" + this.orderType + "';");
			}
		}

		// Token: 0x0600024E RID: 590 RVA: 0x0002EDF8 File Offset: 0x0002CFF8
		private void ShowInfo(int orderId)
		{
			this.modelOrder = this.bllOrder.GetModel(orderId);
			this.txtOrderNo.Value = this.modelOrder.StorOrderNo;
			this.txtName.Value = this.modelOrder.StorOrderName;
			this.txtTime.Value = this.modelOrder.CreateTime.Value.ToShortDateString();
			this.txtDeptName.Value = this.modelOrder.DeptName;
			this.txtUName.Value = this.modelOrder.UserName;
			this.txtJiHua.Value = this.modelOrder.PlanTime.Value.ToShortDateString();
			this.Text4.Value = this.modelOrder.StorOrderMarks.ToString();
			this.txtMarks.Value = this.modelOrder.Remark;
			string cname = new OA.BLL.aspnet_Users().GetCName(this.modelOrder.CheckUser);
			this.txtCheckName.Value = cname;
			this.txtCheckID.Value = this.modelOrder.CheckUser.ToString();
			if (this.modelOrder.StorageType == 1)
			{
				this.orderType = "rk";
			}
			else if (this.modelOrder.StorageType == 2)
			{
				this.orderType = "ck";
			}
			if (this.modelOrder.IsCheck)
			{
				this.panle1.Visible = false;
			}
		}

		// Token: 0x040004C2 RID: 1218
		private OA.BLL.OA_Goods_StorageOrder bllOrder = new OA.BLL.OA_Goods_StorageOrder();

		// Token: 0x040004C3 RID: 1219
		private OA.Model.OA_Goods_StorageOrder modelOrder = new OA.Model.OA_Goods_StorageOrder();

		// Token: 0x040004C4 RID: 1220
		private OA.BLL.OA_UserInfo bllUserinfo = new OA.BLL.OA_UserInfo();

		// Token: 0x040004C5 RID: 1221
		private OA.Model.OA_UserInfo modelUserinfo = new OA.Model.OA_UserInfo();

		// Token: 0x040004C6 RID: 1222
		private OA.BLL.OA_Department blldept = new OA.BLL.OA_Department();

		// Token: 0x040004C7 RID: 1223
		private string orderType = "";

		// Token: 0x040004C8 RID: 1224
		protected HtmlForm form1;

		// Token: 0x040004C9 RID: 1225
		protected HtmlInputText txtOrderNo;

		// Token: 0x040004CA RID: 1226
		protected HtmlInputText txtName;

		// Token: 0x040004CB RID: 1227
		protected HtmlInputText txtTime;

		// Token: 0x040004CC RID: 1228
		protected HtmlInputText txtUName;

		// Token: 0x040004CD RID: 1229
		protected HtmlInputText txtDeptName;

		// Token: 0x040004CE RID: 1230
		protected HtmlInputText txtJiHua;

		// Token: 0x040004CF RID: 1231
		protected HtmlInputText Text4;

		// Token: 0x040004D0 RID: 1232
		protected HtmlInputText txtCheckName;

		// Token: 0x040004D1 RID: 1233
		protected HiddenField txtCheckID;

		// Token: 0x040004D2 RID: 1234
		protected HtmlInputText txtMarks;

		// Token: 0x040004D3 RID: 1235
		protected HtmlGenericControl panle1;
	}
}
