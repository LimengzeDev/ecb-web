using System;
using System.Data;
using System.Drawing;
using System.Text;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Trip.BLL;
using Trip.Common;
using Trip.Model;
using Wuqi.Webdiyer;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace Trip.Web.TeacherTrip
{
	// Token: 0x02000008 RID: 8
	public class Present_Flow : Page
	{
		// Token: 0x0600001D RID: 29 RVA: 0x00004CCC File Offset: 0x00002ECC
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

		// Token: 0x0600001E RID: 30 RVA: 0x00004D34 File Offset: 0x00002F34
		private void BindData()
		{
			StringBuilder stringBuilder = new StringBuilder("b.Id = '" + this.Id + "'");
			string strWhere = stringBuilder.ToString();
			string text = " Trip_check_record a left join Trip_list b on a.TripId = b.Id left join aspnet_Membership d on a.lastEditor = d.UserId ";
			string showField = " b.Id,d.CName, b.FlowGroupId,a.FlowCode,a.CheckResult,a.Reason,b.CheckFlowCode,CONVERT(varchar(100), a.LastEditTime, 23) as LastEditTime,b.TripBegin,b.TripEnd ";
			string orderField = "  a.LastEditTime";
			this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount(text, strWhere, null);
			DataSet list = GetRecordByPageOrder.GetList(text, this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, showField, strWhere, orderField, null);
			this.Repeater1.DataSource = list;
			this.Repeater1.DataBind();
		}

		// Token: 0x0600001F RID: 31 RVA: 0x00004DD0 File Offset: 0x00002FD0
		private void show()
		{
			this.model_Llist = this.bll_Llist.GetModel(this.Id);
			if (this.model_Llist != null)
			{
				int num = Convert.ToDateTime(this.model_Llist.TripEnd).Subtract(Convert.ToDateTime(this.model_Llist.TripBegin)).Days + 1;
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
							label.Text = "状态：出差已审核/通过";
						}
						else
						{
							label.Text = "状态：出差已审核/不通过";
							((Label)repeaterItem.FindControl("lbadut")).ForeColor = Color.Red;
							((Label)repeaterItem.FindControl("lblstatus")).ForeColor = Color.Red;
							((Label)repeaterItem.FindControl("lblreason")).ForeColor = Color.Red;
							((Label)repeaterItem.FindControl("lbladutTime")).ForeColor = Color.Red;
							((Label)repeaterItem.FindControl("lblflowname")).ForeColor = Color.Red;
							((Label)repeaterItem.FindControl("lbldays")).ForeColor = Color.Red;
						}
					}
					if (this.model_flowlist != null)
					{
						label4.Text = this.model_flowlist.FlowName;
					}
				}
				if (!(this.model_Llist.StatusCode == Convert.ToString(3)))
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
								if (this.bll_check_record.GetRecordCount("TripId = '" + this.Id + "'") != 0)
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
										"   天数：",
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

		// Token: 0x06000020 RID: 32 RVA: 0x0000533C File Offset: 0x0000353C
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.BindData();
		}

		// Token: 0x04000016 RID: 22
		private Trip.BLL.Trip_list bll_Llist = new Trip.BLL.Trip_list();

		// Token: 0x04000017 RID: 23
		private Trip.Model.Trip_list model_Llist = new Trip.Model.Trip_list();

		// Token: 0x04000018 RID: 24
		private YunEdu.BLL.aspnet_Membership bll_membership = new YunEdu.BLL.aspnet_Membership();

		// Token: 0x04000019 RID: 25
		private YunEdu.Model.aspnet_Membership model_membership = new YunEdu.Model.aspnet_Membership();

		// Token: 0x0400001A RID: 26
		private Trip.Model.Trip_check_record model_check_record = new Trip.Model.Trip_check_record();

		// Token: 0x0400001B RID: 27
		private Trip.BLL.Trip_check_record bll_check_record = new Trip.BLL.Trip_check_record();

		// Token: 0x0400001C RID: 28
		private Trip.Model.Trip_check_range model_range = new Trip.Model.Trip_check_range();

		// Token: 0x0400001D RID: 29
		private Trip.BLL.Trip_check_range bll_range = new Trip.BLL.Trip_check_range();

		// Token: 0x0400001E RID: 30
		private Trip.Model.Trip_check_user model_checkUser = new Trip.Model.Trip_check_user();

		// Token: 0x0400001F RID: 31
		private Trip.BLL.Trip_check_user bll_checkUser = new Trip.BLL.Trip_check_user();

		// Token: 0x04000020 RID: 32
		private Trip.Model.Trip_Flow_list model_flowlist = new Trip.Model.Trip_Flow_list();

		// Token: 0x04000021 RID: 33
		private Trip.BLL.Trip_Flow_list bll_flowlist = new Trip.BLL.Trip_Flow_list();

		// Token: 0x04000022 RID: 34
		private Guid Id;

		// Token: 0x04000023 RID: 35
		protected HtmlForm form1;

		// Token: 0x04000024 RID: 36
		protected Repeater Repeater1;

		// Token: 0x04000025 RID: 37
		protected HtmlGenericControl flowlist;

		// Token: 0x04000026 RID: 38
		protected Panel pnlPage;

		// Token: 0x04000027 RID: 39
		protected AspNetPager AspNetPager1;
	}
}
