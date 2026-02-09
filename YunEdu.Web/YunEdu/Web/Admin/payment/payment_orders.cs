using System;
using System.Data;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.API.Payment.weixinpay;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace YunEdu.Web.Admin.payment
{
	// Token: 0x02000078 RID: 120
	public class payment_orders : Page
	{
		// Token: 0x060002E7 RID: 743 RVA: 0x00035638 File Offset: 0x00033838
		protected void Page_Load(object sender, EventArgs e)
		{
			this._backurl = base.Request.QueryString["backurl"];
			if (base.User.Identity.IsAuthenticated)
			{
				if (!string.IsNullOrEmpty(base.Request.QueryString["id"]))
				{
					Guid.TryParse(base.Request.QueryString["id"], out this.moduleId);
				}
				this.model_groupModule = new YunEdu.BLL.Payment_GroupModule().GetModel(this.moduleId);
				if (this.model_groupModule == null)
				{
					this.model_module = new YunEdu.BLL.Payment_Module().GetModel(this.moduleId);
				}
				if (!base.IsPostBack)
				{
					this.Bind();
					return;
				}
			}
			else
			{
				FormsAuthentication.SignOut();
				HttpContext.Current.Session["AuthorityStr"] = null;
				base.Response.Redirect("/login.aspx?ReturnUrl=" + base.Request.Url.PathAndQuery);
			}
		}

		// Token: 0x060002E8 RID: 744 RVA: 0x00035734 File Offset: 0x00033934
		private void Bind()
		{
			this.lblUserCName.Text = new YunEdu.BLL.aspnet_Users().GetCName(new Guid(this._ac.UserId));
			if (this.model_groupModule != null || this.model_module != null)
			{
				this.aModuleName.InnerText = ((this.model_groupModule != null) ? this.model_groupModule.GroupName : this.model_module.ModuleName);
				this.rbtnListService.CssClass = "p-method-list_";
				this.rbtnListService.Items.Clear();
				foreach (object obj in new YunEdu.BLL.Payment_Price().GetList("ModuleId='" + this.moduleId + "' order by sortid,CreateTime desc").Tables[0].Rows)
				{
					DataRow dataRow = (DataRow)obj;
					ListItem listItem = new ListItem();
					listItem.Attributes.Add("money", dataRow["price"].ToString());
					if (int.Parse(dataRow["MonthCount"].ToString()) <= 1)
					{
						listItem.Text = string.Concat(new object[]
						{
							dataRow["name"],
							"&nbsp; &nbsp; ",
							double.Parse(dataRow["price"].ToString()),
							"元/月"
						});
					}
					else
					{
						double num = double.Parse((decimal.Parse(dataRow["price"].ToString()) / int.Parse(dataRow["MonthCount"].ToString())).ToString("0.00"));
						listItem.Text = string.Concat(new object[]
						{
							dataRow["name"],
							"&nbsp; &nbsp; ",
							double.Parse(dataRow["price"].ToString()),
							"元（",
							num,
							"元/月）"
						});
					}
					listItem.Value = dataRow["id"].ToString();
					this.rbtnListService.Items.Add(listItem);
				}
				this.rbtnListService.DataBind();
			}
		}

		// Token: 0x060002E9 RID: 745 RVA: 0x000359C4 File Offset: 0x00033BC4
		protected void btnPay_Click(object sender, EventArgs e)
		{
			string selectedValue = this.rbtnListService.SelectedValue;
			bool flag = false;
			if (this.model_groupModule == null && this.model_module == null)
			{
				MessageBox.ResponseScript(this, "layer.alert(\"未找到您所购买的商品\", {icon:5,title:\"错误提示\",skin:'layer-ext-moon',shade:['0.1','#000']});");
				return;
			}
			YunEdu.Model.Payment_Price model = new YunEdu.BLL.Payment_Price().GetModel(int.Parse(this.rbtnListService.SelectedValue));
			if (model == null || model.ModuleId != this.moduleId)
			{
				MessageBox.ResponseScript(this, "layer.alert(\"您选择的服务期限不存在！\", {icon:5,title:\"错误提示\",skin:'layer-ext-moon',shade:['0.1','#000']});");
				flag = true;
			}
			else
			{
				YunEdu.Model.Payment_Orders payment_Orders = new YunEdu.Model.Payment_Orders();
				payment_Orders.ColumnId = new int?(this._ac.modelAreaUser.ColumnID);
				payment_Orders.ColumnPath = this._ac.modelAreaUser.ColumnPath;
				payment_Orders.ModuleId = this.moduleId;
				payment_Orders.OrderTime = DateTime.Now;
				payment_Orders.UserId = new Guid(this._ac.UserId);
				payment_Orders.Count = new int?(model.MonthCount.Value);
				payment_Orders.Price = model.Price.Value / model.MonthCount.Value;
				payment_Orders.Total = model.Price.Value;
				payment_Orders.PayPriceId = model.Id;
				payment_Orders.Status = 0.ToString();
				payment_Orders.OrderNo = WxPayApi.GenerateOutTradeNo();
				new YunEdu.BLL.Payment_Orders().Add(payment_Orders);
				base.Response.Redirect("payment_page.aspx?orderno=" + payment_Orders.OrderNo + "&backUrl=" + this._backurl);
			}
			if (flag)
			{
				this.Bind();
			}
		}

		// Token: 0x040005AB RID: 1451
		private string _backurl = string.Empty;

		// Token: 0x040005AC RID: 1452
		private string _order_no = string.Empty;

		// Token: 0x040005AD RID: 1453
		private AdminCommonJC _ac = new AdminCommonJC();

		// Token: 0x040005AE RID: 1454
		private YunEdu.BLL.Payment_Orders bll_pay_order = new YunEdu.BLL.Payment_Orders();

		// Token: 0x040005AF RID: 1455
		private YunEdu.Model.Payment_GroupModule model_groupModule = new YunEdu.Model.Payment_GroupModule();

		// Token: 0x040005B0 RID: 1456
		private YunEdu.Model.Payment_Module model_module = new YunEdu.Model.Payment_Module();

		// Token: 0x040005B1 RID: 1457
		private Guid moduleId = Guid.Empty;

		// Token: 0x040005B2 RID: 1458
		protected HtmlForm form1;

		// Token: 0x040005B3 RID: 1459
		protected HtmlAnchor aModuleName;

		// Token: 0x040005B4 RID: 1460
		protected RadioButtonList rbtnListService;

		// Token: 0x040005B5 RID: 1461
		protected Label lblUserCName;

		// Token: 0x040005B6 RID: 1462
		protected Label lblPrice;

		// Token: 0x040005B7 RID: 1463
		protected Button btnPay;

		// Token: 0x040005B8 RID: 1464
		protected HiddenField hidMethod;
	}
}
