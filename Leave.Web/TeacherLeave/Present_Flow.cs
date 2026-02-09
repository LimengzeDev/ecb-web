using System;
using System.Data;
using System.Drawing;
using System.Text;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Leave.BLL;
using Leave.Common;
using Leave.Model;
using Wuqi.Webdiyer;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace Leave.Web.TeacherLeave
{
	// Token: 0x0200000F RID: 15
	public class Present_Flow : Page
	{
		// Token: 0x0600004F RID: 79 RVA: 0x0000AAA4 File Offset: 0x00008CA4
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!string.IsNullOrEmpty(base.Request.QueryString["id"]))
			{
				Guid.TryParse(base.Request.QueryString["id"], out this.Id);
			}
			if (!base.IsPostBack)
			{
				this.BindData();
				this.show();
			}
		}

		// Token: 0x06000050 RID: 80 RVA: 0x0000AB0C File Offset: 0x00008D0C
		private void BindData()
		{
			StringBuilder stringBuilder = new StringBuilder("b.Id = '" + this.Id + "'");
			string strWhere = stringBuilder.ToString();
			string text = " Leave_check_record a left join Leave_list b on a.LeaveId = b.Id left join  aspnet_Membership d on a.lastEditor = d.UserId ";
			string showField = " b.Id,d.CName, b.FlowGroupId,a.FlowCode,a.CheckResult,a.Reason,b.CheckFlowCode,CONVERT(varchar(100), a.LastEditTime, 23) as LastEditTime,b.LeaveBegin,b.leaveEnd ";
			string orderField = "  a.LastEditTime";
			this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount(text, strWhere, null);
			DataSet list = GetRecordByPageOrder.GetList(text, this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, showField, strWhere, orderField, null);
			this.Repeater1.DataSource = list;
			this.Repeater1.DataBind();
		}

		// Token: 0x06000051 RID: 81 RVA: 0x0000ABA8 File Offset: 0x00008DA8
		private void show()
		{
			this.model_Llist = this.bll_Llist.GetModel(this.Id);
			if (this.model_Llist != null)
			{
				int num = Convert.ToDateTime(this.model_Llist.LeaveEnd).Subtract(Convert.ToDateTime(this.model_Llist.LeaveBegin)).Days + 1;
				foreach (object obj in this.Repeater1.Items)
				{
					RepeaterItem repeaterItem = (RepeaterItem)obj;
					Label label = (Label)repeaterItem.FindControl("lblstatus");
					Label label2 = (Label)repeaterItem.FindControl("lblreason");
					Label label3 = (Label)repeaterItem.FindControl("lbladutTime");
					Label label4 = (Label)repeaterItem.FindControl("lblflowname");
					Label label5 = (Label)repeaterItem.FindControl("lbldays");
					this.model_flowlist = this.bll_flowlist.GetModel(this.model_Llist.FlowGroupId, label4.Text);
					label5.Text = "天数：" + num.ToString();
					if (200 < Convert.ToInt32(label4.Text) && Convert.ToInt32(label4.Text) < 300)
					{
						if (label.Text == "True")
						{
							label.Text = "状态：请假已审核/通过";
						}
						else
						{
							label.Text = "状态：请假已审核/不通过";
							((Label)repeaterItem.FindControl("lbadut")).ForeColor = Color.Red;
							((Label)repeaterItem.FindControl("lblstatus")).ForeColor = Color.Red;
							((Label)repeaterItem.FindControl("lblreason")).ForeColor = Color.Red;
							((Label)repeaterItem.FindControl("lbladutTime")).ForeColor = Color.Red;
							((Label)repeaterItem.FindControl("lblflowname")).ForeColor = Color.Red;
							((Label)repeaterItem.FindControl("lbldays")).ForeColor = Color.Red;
						}
					}
					else if (label.Text == "True")
					{
						label.Text = "状态：销假已审核/通过";
					}
					else
					{
						label.Text = "状态：销假已审核/不通过";
						((Label)repeaterItem.FindControl("lbadut")).ForeColor = Color.Red;
						((Label)repeaterItem.FindControl("lblstatus")).ForeColor = Color.Red;
						((Label)repeaterItem.FindControl("lblreason")).ForeColor = Color.Red;
						((Label)repeaterItem.FindControl("lbladutTime")).ForeColor = Color.Red;
						((Label)repeaterItem.FindControl("lblflowname")).ForeColor = Color.Red;
						((Label)repeaterItem.FindControl("lbldays")).ForeColor = Color.Red;
					}
					if (this.model_flowlist != null)
					{
						label4.Text = this.model_flowlist.FlowName;
					}
				}
				if (!(this.model_Llist.StatusCode == Convert.ToString(3)) && !(this.model_Llist.StatusCode == Convert.ToString(6)))
				{
					string statusCode = CommonEnum.GetStatusCode(this.model_Llist.StatusCode.ToString());
					DataSet list = this.bll_checkUser.GetList(this.model_Llist.FlowGroupId, this.model_Llist.CheckFlowCode);
					if (list != null && list.Tables[0].Rows.Count > 0)
					{
						foreach (object obj2 in list.Tables[0].Rows)
						{
							DataRow dataRow = (DataRow)obj2;
							string cname = this.model_membership.CName;
							this.model_flowlist = this.bll_flowlist.GetModel(this.model_Llist.FlowGroupId, this.model_Llist.CheckFlowCode);
							if (this.model_flowlist != null)
							{
								if (this.bll_check_record.GetRecordCount("LeaveId = '" + this.Id + "'") != 0)
								{
									StringBuilder stringBuilder = new StringBuilder("<table class='infoTable' cellspacing='0' cellpadding='3' border='0'  width='100%'><tr><td class='pic nowlast'> </td><td>");
									stringBuilder.Append(string.Concat(new object[]
									{
										" ",
										this.model_flowlist.FlowName,
										"  状态：",
										statusCode,
										" 审核人：",
										dataRow["CName"],
										"  天数：",
										num
									}));
									stringBuilder.Append("</td></tr></table>");
									this.flowlist.InnerHtml = stringBuilder.ToString();
								}
								else
								{
									StringBuilder stringBuilder = new StringBuilder("<table class='infoTable' cellspacing='0' cellpadding='3' border='0'  width='100%'><tr><td class='pic now'> </td><td>");
									stringBuilder.Append(string.Concat(new object[]
									{
										this.model_flowlist.FlowName,
										"  状态：",
										statusCode,
										"   审核人：",
										dataRow["CName"],
										"  天数：",
										num
									}));
									stringBuilder.Append("</td></tr></table>");
									this.flowlist.InnerHtml = stringBuilder.ToString();
								}
							}
						}
					}
				}
			}
		}

		// Token: 0x06000052 RID: 82 RVA: 0x0000B20C File Offset: 0x0000940C
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.BindData();
		}

		// Token: 0x040000AF RID: 175
		private Leave.BLL.Leave_list bll_Llist = new Leave.BLL.Leave_list();

		// Token: 0x040000B0 RID: 176
		private Leave.Model.Leave_list model_Llist = new Leave.Model.Leave_list();

		// Token: 0x040000B1 RID: 177
		private YunEdu.BLL.aspnet_Membership bll_membership = new YunEdu.BLL.aspnet_Membership();

		// Token: 0x040000B2 RID: 178
		private YunEdu.Model.aspnet_Membership model_membership = new YunEdu.Model.aspnet_Membership();

		// Token: 0x040000B3 RID: 179
		private Leave.Model.Leave_check_record model_check_record = new Leave.Model.Leave_check_record();

		// Token: 0x040000B4 RID: 180
		private Leave.BLL.Leave_check_record bll_check_record = new Leave.BLL.Leave_check_record();

		// Token: 0x040000B5 RID: 181
		private Leave.Model.Leave_check_range model_range = new Leave.Model.Leave_check_range();

		// Token: 0x040000B6 RID: 182
		private Leave.BLL.Leave_check_range bll_range = new Leave.BLL.Leave_check_range();

		// Token: 0x040000B7 RID: 183
		private Leave.Model.Leave_check_user model_checkUser = new Leave.Model.Leave_check_user();

		// Token: 0x040000B8 RID: 184
		private Leave.BLL.Leave_check_user bll_checkUser = new Leave.BLL.Leave_check_user();

		// Token: 0x040000B9 RID: 185
		private Leave.Model.Leave_Flow_list model_flowlist = new Leave.Model.Leave_Flow_list();

		// Token: 0x040000BA RID: 186
		private Leave.BLL.Leave_Flow_list bll_flowlist = new Leave.BLL.Leave_Flow_list();

		// Token: 0x040000BB RID: 187
		private Guid Id;

		// Token: 0x040000BC RID: 188
		protected HtmlForm form1;

		// Token: 0x040000BD RID: 189
		protected Repeater Repeater1;

		// Token: 0x040000BE RID: 190
		protected HtmlGenericControl flowlist;

		// Token: 0x040000BF RID: 191
		protected Panel pnlPage;

		// Token: 0x040000C0 RID: 192
		protected AspNetPager AspNetPager1;
	}
}
