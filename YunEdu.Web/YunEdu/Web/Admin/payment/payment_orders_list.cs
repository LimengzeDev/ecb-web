using System;
using System.Data;
using System.Text;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Wuqi.Webdiyer;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace YunEdu.Web.Admin.payment
{
	// Token: 0x02000079 RID: 121
	public class payment_orders_list : AdminCommonJC
	{
		// Token: 0x060002EB RID: 747 RVA: 0x00035BC4 File Offset: 0x00033DC4
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.IsPostBack)
			{
				CodeTable.BindDropDownList(this.ddlStatus, typeof(CodeTable.OrdersStatus));
				this.ddlStatus.Items.Insert(0, new ListItem
				{
					Text = "==状态==",
					Value = ""
				});
				CodeTable.BindDropDownList(this.ddlStatus1, typeof(CodeTable.OrdersStatus));
				this.ddlStatus1.Items.Insert(0, new ListItem
				{
					Text = "==请选择状态==",
					Value = ""
				});
				this.Bind();
			}
		}

		// Token: 0x060002EC RID: 748 RVA: 0x00035C68 File Offset: 0x00033E68
		protected override void OnLoadComplete(EventArgs e)
		{
			base.InitControlAuthority(this);
			this.chkAll1.Checked = false;
		}

		// Token: 0x060002ED RID: 749 RVA: 0x00035C80 File Offset: 0x00033E80
		private void Bind()
		{
			this.AspNetPager1.RecordCount = new YunEdu.BLL.Payment_Orders().GetRecordCount(this.getwhere());
			this.gvInfo.DataSource = new YunEdu.BLL.Payment_Orders().GetListByPage(this.getwhere(), "OrderTime desc", this.AspNetPager1.StartRecordIndex, this.AspNetPager1.EndRecordIndex);
			this.gvInfo.DataBind();
		}

		// Token: 0x060002EE RID: 750 RVA: 0x00035CEC File Offset: 0x00033EEC
		private string getwhere()
		{
			StringBuilder stringBuilder = new StringBuilder(" 1=1 ");
			if (!string.IsNullOrEmpty(this.txtKeywords.Text.Trim()))
			{
				stringBuilder.AppendFormat("AND CHARINDEX('{0}',OrderNo)>0 ", DataSecurity.FilteSQLStrAll(this.txtKeywords.Text.Trim()));
			}
			if (!string.IsNullOrEmpty(this.ddlStatus.SelectedValue.Trim()))
			{
				stringBuilder.AppendFormat("AND Status='{0}' ", DataSecurity.FilteSQLStrAll(this.ddlStatus.SelectedValue.Trim()));
			}
			return stringBuilder.ToString();
		}

		// Token: 0x060002EF RID: 751 RVA: 0x00035D7A File Offset: 0x00033F7A
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x060002F0 RID: 752 RVA: 0x00035D82 File Offset: 0x00033F82
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x060002F1 RID: 753 RVA: 0x00035D8C File Offset: 0x00033F8C
		protected void btnState_Click(object sender, EventArgs e)
		{
			this.lblMsg.Text = "";
			foreach (object obj in this.gvInfo.Rows)
			{
				GridViewRow gridViewRow = (GridViewRow)obj;
				CheckBox checkBox = gridViewRow.FindControl("chkItem1") as CheckBox;
				if (checkBox != null && checkBox.Checked)
				{
					if (this.gvInfo.DataKeys[gridViewRow.RowIndex][2].ToString() == 1.ToString() && this.ddlStatus1.SelectedValue == 0.ToString())
					{
						Label label = this.lblMsg;
						object text = label.Text;
						label.Text = string.Concat(new object[]
						{
							text,
							"<li>订单号：",
							this.gvInfo.DataKeys[gridViewRow.RowIndex][1],
							" 设置状态[",
							this.ddlStatus1.SelectedItem.Text,
							"]失败!\"结束订单\"不能修改\"下单状态\"</li>"
						});
					}
					else
					{
						GetRecordByPageOrder.Update("Payment_Orders", "Status='" + this.ddlStatus1.SelectedValue + "'", "Id='" + this.gvInfo.DataKeys[gridViewRow.RowIndex][0] + "'", null);
						Label label2 = this.lblMsg;
						object text2 = label2.Text;
						label2.Text = string.Concat(new object[]
						{
							text2,
							"<li>订单号：",
							this.gvInfo.DataKeys[gridViewRow.RowIndex][1],
							" 设置状态[",
							this.ddlStatus1.SelectedItem.Text,
							"]成功.</li>"
						});
					}
				}
			}
			this.Bind();
		}

		// Token: 0x060002F2 RID: 754 RVA: 0x00035FC4 File Offset: 0x000341C4
		protected void gvInfo_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			if (e.Row.RowType == DataControlRowType.DataRow)
			{
				DataRowView dataRowView = (DataRowView)e.Row.DataItem;
				e.Row.Cells[2].Text = new YunEdu.BLL.aspnet_Users().GetCName(new Guid(dataRowView["UserId"].ToString()));
				YunEdu.Model.Payment_GroupModule model = new YunEdu.BLL.Payment_GroupModule().GetModel(new Guid(dataRowView["ModuleId"].ToString()));
				if (model != null)
				{
					e.Row.Cells[4].Text = model.GroupName;
				}
				else
				{
					YunEdu.Model.Payment_Module model2 = new YunEdu.BLL.Payment_Module().GetModel(new Guid(dataRowView["ModuleId"].ToString()));
					if (model2 != null)
					{
						e.Row.Cells[4].Text = model2.ModuleName;
					}
				}
				YunEdu.Model.Payment_Price model3 = new YunEdu.BLL.Payment_Price().GetModel(int.Parse(dataRowView["PayPriceId"].ToString()));
				if (model3 != null)
				{
					e.Row.Cells[5].Text = model3.Name;
				}
				e.Row.Cells[9].Text = EnumDescription.GetDescription((CodeTable.OrdersStatus)Enum.Parse(typeof(CodeTable.OrdersStatus), dataRowView["Status"].ToString()));
				if (e.Row.Cells[9].Text == "下单")
				{
					e.Row.Cells[9].Text = "<span style=\"color:blue;\">" + e.Row.Cells[9].Text + "</span>";
					return;
				}
				if (e.Row.Cells[9].Text == "取消订单")
				{
					e.Row.Cells[9].Text = "<span style=\"color:red;\">" + e.Row.Cells[9].Text + "</span>";
				}
			}
		}

		// Token: 0x040005B9 RID: 1465
		protected HtmlForm form1;

		// Token: 0x040005BA RID: 1466
		protected Panel pnlAdmin;

		// Token: 0x040005BB RID: 1467
		protected DropDownList ddlStatus;

		// Token: 0x040005BC RID: 1468
		protected TextBox txtKeywords;

		// Token: 0x040005BD RID: 1469
		protected Button btnSearch;

		// Token: 0x040005BE RID: 1470
		protected GridView gvInfo;

		// Token: 0x040005BF RID: 1471
		protected AspNetPager AspNetPager1;

		// Token: 0x040005C0 RID: 1472
		protected Panel pnlBottom;

		// Token: 0x040005C1 RID: 1473
		protected CheckBox chkAll1;

		// Token: 0x040005C2 RID: 1474
		protected DropDownList ddlStatus1;

		// Token: 0x040005C3 RID: 1475
		protected Button btnState;

		// Token: 0x040005C4 RID: 1476
		protected Label lblMsg;
	}
}
