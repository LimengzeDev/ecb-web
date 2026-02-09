using System;
using System.Data;
using System.Text;
using System.Web;
using Leave.BLL;
using Leave.Model;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Model;

namespace Leave.Web.m.teacherleave.ajax
{
	// Token: 0x02000006 RID: 6
	public class Present_Flow : IHttpHandler
	{
		// Token: 0x06000016 RID: 22 RVA: 0x00004738 File Offset: 0x00002938
		public void ProcessRequest(HttpContext context)
		{
			context.Response.ContentType = "application/json";
			if (context.User.Identity.IsAuthenticated)
			{
				string text = context.Request.QueryString["type"];
				string text2 = text;
				if (text2 != null)
				{
					if (text2 == "FlowShow")
					{
						this.GetFlowShow(context);
					}
				}
			}
		}

		// Token: 0x06000017 RID: 23 RVA: 0x000047A8 File Offset: 0x000029A8
		private void GetFlowShow(HttpContext context)
		{
			StringBuilder stringBuilder = new StringBuilder();
			Guid empty = Guid.Empty;
			Guid.TryParse(context.Request.QueryString["id"], out empty);
			if (empty != Guid.Empty)
			{
				this.model_Llist = this.bll_Llist.GetModel(empty);
				if (this.model_Llist != null && !string.IsNullOrEmpty(this.model_Llist.CheckFlowCode) && this.model_Llist.FlowGroupId != Guid.Empty)
				{
					DataTable dataTable = this.bll_Llist.GetFlowList(empty).Tables[0];
					int num = 1;
					foreach (object obj in dataTable.Rows)
					{
						DataRow dataRow = (DataRow)obj;
						this.model_flowlist = this.bll_flowlist.GetModel(new Guid(dataRow["FlowGroupId"].ToString()), dataRow["FlowCode"].ToString());
						if (num % 2 == 1)
						{
							if ((bool)dataRow["CheckResult"])
							{
								stringBuilder.Append("<tr style='background-color: #f8f8f8;'>");
							}
							else
							{
								stringBuilder.Append("<tr style='background-color: #f8f8f8;color: Red;'>");
							}
							if (num == 1)
							{
								stringBuilder.Append("<td class= 'pic start' rowspan='2'>&nbsp;</td><td><span>" + this.model_flowlist.FlowName + "</span>");
							}
							else if (num > 1 && num < dataTable.Rows.Count)
							{
								stringBuilder.Append("<td class= 'pic' rowspan='2'>&nbsp;</td><td><span>" + this.model_flowlist.FlowName + "</span>");
							}
							else if (num == dataTable.Rows.Count)
							{
								if (this.model_Llist.StatusCode != Convert.ToString(6))
								{
									stringBuilder.Append("<td class= 'pic' rowspan='2'>&nbsp;</td><td><span>" + this.model_flowlist.FlowName + "</span>");
								}
								else
								{
									stringBuilder.Append("<td class= 'pic end' rowspan='2'>&nbsp;</td><td><span>" + this.model_flowlist.FlowName + "</span>");
								}
							}
						}
						else
						{
							if ((bool)dataRow["CheckResult"])
							{
								stringBuilder.Append("<tr>");
							}
							else
							{
								stringBuilder.Append("<tr style='color: Red;'>");
							}
							if (num == 1)
							{
								stringBuilder.Append("<td class= 'pic start' rowspan='2'>&nbsp;</td><td><span>" + this.model_flowlist.FlowName + "</span>");
							}
							else if (num > 1 && num < dataTable.Rows.Count)
							{
								stringBuilder.Append("<td class= 'pic' rowspan='2'>&nbsp;</td><td><span>" + this.model_flowlist.FlowName + "</span>");
							}
							else if (num == dataTable.Rows.Count)
							{
								if (this.model_Llist.StatusCode != Convert.ToString(6))
								{
									stringBuilder.Append("<td class= 'pic' rowspan='2'>&nbsp;</td><td><span>" + this.model_flowlist.FlowName + "</span>");
								}
								else
								{
									stringBuilder.Append("<td class= 'pic end' rowspan='2'>&nbsp;</td><td><span>" + this.model_flowlist.FlowName + "</span>");
								}
							}
						}
						if (Convert.ToInt32(dataRow["FlowCode"].ToString()) > 600)
						{
							if ((bool)dataRow["CheckResult"])
							{
								stringBuilder.Append("<span>状态：销假已审核/通过</span>");
							}
							else
							{
								stringBuilder.Append("<span>状态：销假已审核/不通过</span>");
							}
						}
						else if ((bool)dataRow["CheckResult"])
						{
							stringBuilder.Append("<span>状态：请假已审核/通过</span>");
						}
						else
						{
							stringBuilder.Append("<span>状态：请假已审核/不通过</span>");
						}
						stringBuilder.Append("<br/><span>审核人：" + dataRow["CName"].ToString() + "</span>");
						stringBuilder.Append("<span>审核时间：" + string.Format("{0:yyyy-MM-dd}", Convert.ToDateTime(dataRow["LastEditTime"].ToString())) + "</span></td></tr>");
						if (num % 2 == 1)
						{
							if ((bool)dataRow["CheckResult"])
							{
								stringBuilder.Append("<tr style='background-color: #f8f8f8;'><td><span>审核意见：" + dataRow["Reason"].ToString() + "</span></td></tr>");
							}
							else
							{
								stringBuilder.Append("<tr style='background-color: #f8f8f8; color: Red;''><td><span>审核意见：" + dataRow["Reason"].ToString() + "</span></td></tr>");
							}
						}
						else if ((bool)dataRow["CheckResult"])
						{
							stringBuilder.Append("<tr><td><span>审核意见：" + dataRow["Reason"].ToString() + "</span></td></tr>");
						}
						else
						{
							stringBuilder.Append("<tr style='color: Red;'><td><span>审核意见：" + dataRow["Reason"].ToString() + "</span></td></tr>");
						}
						num++;
					}
					this.model_flowlist = this.bll_flowlist.GetModel(this.model_Llist.FlowGroupId, this.model_Llist.CheckFlowCode);
					this.model_checkUser = this.bll_checkUser.GetModelBYFlowGroupId(this.model_Llist.FlowGroupId, this.model_Llist.CheckFlowCode);
					this.model_membership = this.bll_membership.GetModel(this.model_checkUser.CheckUserId);
					if (this.model_Llist.StatusCode != Convert.ToString(6))
					{
						if (this.bll_flowlist.Exists(this.model_Llist.FlowGroupId, this.model_Llist.CheckFlowCode) || !this.bll_check_record.Exists(this.model_Llist.Id, this.model_Llist.CheckFlowCode))
						{
							if (num % 2 == 1)
							{
								stringBuilder.Append("<tr style='background-color: #f8f8f8;color: green;'>");
							}
							else
							{
								stringBuilder.Append("<tr style='color: green;'>");
							}
							stringBuilder.Append(string.Concat(new string[]
							{
								"<td class= 'pic nowlast' rowspan='2'>&nbsp;</td><td><span>",
								this.model_flowlist.FlowName,
								"</span><span>状态：待审核</span><span>审核人：",
								this.model_membership.CName,
								"</span></td></tr>"
							}));
						}
					}
				}
			}
			context.Response.Write(stringBuilder.ToString());
		}

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x06000018 RID: 24 RVA: 0x00004EF8 File Offset: 0x000030F8
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x04000009 RID: 9
		private Leave.BLL.Leave_list bll_Llist = new Leave.BLL.Leave_list();

		// Token: 0x0400000A RID: 10
		private Leave.Model.Leave_list model_Llist = new Leave.Model.Leave_list();

		// Token: 0x0400000B RID: 11
		private YunEdu.BLL.aspnet_Membership bll_membership = new YunEdu.BLL.aspnet_Membership();

		// Token: 0x0400000C RID: 12
		private YunEdu.Model.aspnet_Membership model_membership = new YunEdu.Model.aspnet_Membership();

		// Token: 0x0400000D RID: 13
		private Leave.Model.Leave_check_record model_check_record = new Leave.Model.Leave_check_record();

		// Token: 0x0400000E RID: 14
		private Leave.BLL.Leave_check_record bll_check_record = new Leave.BLL.Leave_check_record();

		// Token: 0x0400000F RID: 15
		private Leave.Model.Leave_check_range model_range = new Leave.Model.Leave_check_range();

		// Token: 0x04000010 RID: 16
		private Leave.BLL.Leave_check_range bll_range = new Leave.BLL.Leave_check_range();

		// Token: 0x04000011 RID: 17
		private Leave.Model.Leave_check_user model_checkUser = new Leave.Model.Leave_check_user();

		// Token: 0x04000012 RID: 18
		private Leave.BLL.Leave_check_user bll_checkUser = new Leave.BLL.Leave_check_user();

		// Token: 0x04000013 RID: 19
		private Leave.Model.Leave_Flow_list model_flowlist = new Leave.Model.Leave_Flow_list();

		// Token: 0x04000014 RID: 20
		private Leave.BLL.Leave_Flow_list bll_flowlist = new Leave.BLL.Leave_Flow_list();

		// Token: 0x04000015 RID: 21
		private AdminCommonJC ac = new AdminCommonJC();
	}
}
