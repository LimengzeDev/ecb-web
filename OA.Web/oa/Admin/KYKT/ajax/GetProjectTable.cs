using System;
using System.Data;
using System.Text;
using System.Web;
using OA.BLL;
using OA.Model;
using YunEdu.BLL;

namespace OA.Web.oa.Admin.KYKT.ajax
{
	// Token: 0x0200006D RID: 109
	public class GetProjectTable : IHttpHandler
	{
		// Token: 0x06000271 RID: 625 RVA: 0x00031254 File Offset: 0x0002F454
		public void ProcessRequest(HttpContext context)
		{
			context.Response.ContentType = "application/json";
			string text = context.Request.QueryString["type"];
			if (!string.IsNullOrEmpty(context.Request.QueryString["level"]) && context.Request.QueryString["level"] == "true")
			{
				this.isEdit = true;
			}
			if (!string.IsNullOrEmpty(context.Request.QueryString["show"]) && context.Request.QueryString["show"] == "true")
			{
				this.isShow = true;
			}
			string a;
			if ((a = text) != null)
			{
				if (!(a == "getData"))
				{
					return;
				}
				this.getData(context);
			}
		}

		// Token: 0x06000272 RID: 626 RVA: 0x0003132C File Offset: 0x0002F52C
		private void getData(HttpContext context)
		{
			StringBuilder stringBuilder = new StringBuilder();
			this.model_project = this.bll_project.GetModel(new Guid(context.Request.QueryString["id"]));
			stringBuilder.Append("<table border=\"1\" id=\"tbContent\">");
			if (this.model_project != null)
			{
				try
				{
					this.getTabelMain(stringBuilder, this.model_project);
				}
				catch (Exception)
				{
					throw new Exception("主表数据加载异常");
				}
				try
				{
					this.getTabelType(stringBuilder, this.model_project);
				}
				catch (Exception)
				{
					throw new Exception("表格类型加载异常");
				}
				try
				{
					this.getTabelEnd(stringBuilder, this.model_project);
					goto IL_A2;
				}
				catch (Exception)
				{
					throw new Exception("附件与经费数据加载异常");
				}
			}
			stringBuilder.Append("<tr><td>参数错误</td></tr>");
			IL_A2:
			stringBuilder.Append("</table>");
			context.Response.Write(stringBuilder.ToString());
		}

		// Token: 0x06000273 RID: 627 RVA: 0x00031420 File Offset: 0x0002F620
		private void getTabelMain(StringBuilder sb_content, OA.Model.OA_KYXM_Project model_project)
		{
			sb_content.Append("<tr><td class=\"td_title\">课题名称：</td><td>");
			sb_content.Append(model_project.ProjectName);
			sb_content.Append("</td><tr>");
			sb_content.Append("<tr><td class=\"td_title\">课题周期：</td><td>");
			string str = (model_project.StartTime == null) ? "" : model_project.StartTime.Value.ToString("yyyy-MM-dd");
			string str2 = (model_project.EndTime == null) ? "" : model_project.EndTime.Value.AddDays(-1.0).ToString("yyyy-MM-dd");
			sb_content.Append(str + " 到 " + str2);
			sb_content.Append("</td><tr>");
			sb_content.Append("<tr><td class=\"td_title\">课题负责人：</td><td>");
			sb_content.Append(new YunEdu.BLL.aspnet_Users().GetCName(model_project.MasterUser));
			sb_content.Append("</td><tr>");
			sb_content.Append("<tr><td class=\"td_title\">课题成员：</td><td>");
			DataTable dataTable = this.bll_member.GetList(string.Format("ProjectID = '{0}'", model_project.Id.ToString())).Tables[0];
			if (dataTable.Rows.Count > 0)
			{
				StringBuilder stringBuilder = new StringBuilder();
				string str3 = "";
				foreach (object obj in dataTable.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					stringBuilder.Append(new YunEdu.BLL.aspnet_Users().GetCName(new Guid(dataRow["UserID"].ToString())) + ",");
					str3 = str3 + dataRow["UserID"].ToString() + ",";
				}
				string value = stringBuilder.Remove(stringBuilder.Length - 1, 1).ToString();
				sb_content.Append(value);
			}
			sb_content.Append("</td><tr>");
			sb_content.Append("<tr><td class=\"td_title\">课题执行情况：</td><td>");
			sb_content.Append(model_project.ProjectProgress);
			sb_content.Append("</td><tr>");
			sb_content.Append("<tr><td class=\"td_title\">课题状态:</td><td>");
			int value2 = model_project.ProjectState.Value;
			string value3 = "";
			if (value2 == 0)
			{
				value3 = "未开始";
			}
			if (value2 == 3)
			{
				value3 = "超期";
			}
			if (value2 == 4)
			{
				value3 = "完成";
			}
			if (value2 == 1)
			{
				value3 = "进行中";
			}
			if (value2 == 2)
			{
				value3 = "延期";
			}
			sb_content.Append(value3);
			sb_content.Append("</td><tr>");
		}

		// Token: 0x06000274 RID: 628 RVA: 0x000316EC File Offset: 0x0002F8EC
		private void getTabelType(StringBuilder sb_content, OA.Model.OA_KYXM_Project model_project)
		{
			if (model_project.ProjectType)
			{
				sb_content.Append("<tr><td class=\"td_title\">批准文号：</td><td>");
				sb_content.Append(model_project.WenHao);
				sb_content.Append("</td><tr>");
				sb_content.Append("<tr><td class=\"td_title\">课题来源：</td><td>");
				sb_content.Append(model_project.ComeFrom);
				sb_content.Append("</td><tr>");
				return;
			}
			if (!model_project.ProjectType)
			{
				sb_content.Append("<tr><td class=\"td_title\">甲方：</td><td>");
				sb_content.Append(model_project.NameJia);
				sb_content.Append("</td><tr>");
				sb_content.Append("<tr><td class=\"td_title\">合同编号：</td><td>");
				sb_content.Append(model_project.HeTongNum);
				sb_content.Append("</td><tr>");
				sb_content.Append("<tr><td class=\"td_title\">合同金额：</td><td>");
				sb_content.Append(model_project.HeTongMoney.ToString());
				sb_content.Append("</td><tr>");
				sb_content.Append("<tr><td class=\"td_title\">支付方式及要求：</td><td>");
				sb_content.Append(model_project.YaoQiu);
				sb_content.Append("</td><tr>");
				sb_content.Append("<tr><td class=\"td_title\">经费到账情况：</td><td>");
				int value = model_project.MoneyState.Value;
				string value2 = "";
				if (value == 2)
				{
					value2 = "结款";
				}
				if (value == 1)
				{
					value2 = "预付款";
				}
				if (value == 0)
				{
					value2 = "未付款";
				}
				sb_content.Append(value2);
				sb_content.Append("</td><tr>");
			}
		}

		// Token: 0x06000275 RID: 629 RVA: 0x0003184C File Offset: 0x0002FA4C
		private void getTabelEnd(StringBuilder sb_content, OA.Model.OA_KYXM_Project model_project)
		{
			sb_content.Append("<tr><td class=\"td_title\">附件：</td><td>");
			StringBuilder stringBuilder = new StringBuilder("");
			DataTable dataTable = this.bllAttach.GetList(0, "ProjectID='" + model_project.Id.ToString() + "'", "CreateDate").Tables[0];
			if (dataTable.Rows.Count > 0)
			{
				foreach (object obj in dataTable.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					stringBuilder.Append(string.Concat(new object[]
					{
						"<a href=\"",
						dataRow["Attachment"],
						"\">",
						dataRow["AttachName"],
						"</a>"
					}));
					stringBuilder.Append("，");
				}
				stringBuilder.Remove(stringBuilder.Length - 1, 1);
				stringBuilder.Append("。");
				sb_content.Append(stringBuilder);
			}
			sb_content.Append("</td><tr>");
			if (!string.IsNullOrEmpty(model_project.ReMark))
			{
				this.contentAppend(sb_content, "备注", model_project.ReMark);
			}
			if (this.isShow)
			{
				sb_content.Append("<tr id=\"td_money\" ><td class=\"td_title\">经费：</td><td>");
				sb_content.Append(string.Concat(new string[]
				{
					"总经费：",
					model_project.MoneyAll.ToString(),
					" (元)； 已使用：",
					model_project.MoneySpent.ToString(),
					"(元)"
				}));
				sb_content.Append("</td><tr>");
				this.getMoneyTabelRow(model_project, sb_content);
				if (this.isEdit)
				{
					sb_content.Append("<tr>");
					if (this.checkLevle(model_project))
					{
						sb_content.Append("<tr id=\"td_addbtn\"><td colspan=\"3\" >");
						sb_content.Append("<input id=\"btn\" type=\"button\" onclick=\"addYuSuan()\" class=\"btnGray\" value=\"+新增预算列\" />");
						sb_content.Append("</td></tr>");
					}
				}
			}
		}

		// Token: 0x06000276 RID: 630 RVA: 0x00031A88 File Offset: 0x0002FC88
		private void getMoneyTabelRow(OA.Model.OA_KYXM_Project model_project, StringBuilder sb_content)
		{
			DataTable dataTable = this.bll_money.GetList("ProjectID = '" + model_project.Id.ToString() + "' AND Depth = 0").Tables[0];
			if (dataTable.Rows.Count > 0)
			{
				foreach (object obj in dataTable.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					StringBuilder stringBuilder = new StringBuilder();
					if (this.isEdit)
					{
						stringBuilder.Append("<input class=\"btnGray\" type=\"button\" value=\"编辑\" style=\"float: right; margin: 3px;\" onclick=\"editMoney(" + dataRow["ID"].ToString() + ")\">");
					}
					string text = (Convert.ToDouble(dataRow["AllOfMoney"].ToString()) / Convert.ToDouble(model_project.MoneyAll)).ToString("p2") ?? "";
					string text2 = (Convert.ToDecimal(dataRow["AllOfMoney"]) - Convert.ToDecimal(dataRow["SpentOfMonty"])).ToString();
					sb_content.Append("<tr style=\"background: #EFF7FF;\"><td class=\"td_title\">");
					sb_content.Append(dataRow["AboutName"].ToString() + "：");
					sb_content.Append("</td><td>");
					sb_content.Append(string.Concat(new string[]
					{
						"预算：",
						dataRow["AllOfMoney"].ToString(),
						" (占比",
						text,
						") 已使用：",
						dataRow["SpentOfMonty"].ToString(),
						"  剩余：",
						text2
					}));
					sb_content.Append(stringBuilder);
					sb_content.Append("</td></tr>");
					DataTable dataTable2 = this.bll_money.GetList(string.Concat(new string[]
					{
						"ProjectID = '",
						model_project.Id.ToString(),
						"' AND Depth = 1 AND ParentID = '",
						dataRow["ID"].ToString(),
						"'"
					})).Tables[0];
					if (dataTable2.Rows.Count > 0)
					{
						foreach (object obj2 in dataTable2.Rows)
						{
							DataRow dataRow2 = (DataRow)obj2;
							StringBuilder stringBuilder2 = new StringBuilder();
							if (this.isEdit)
							{
								stringBuilder2.Append(string.Concat(new string[]
								{
									"<input type=\"button\" class=\"btnGray\"  value=\"编辑\" style=\"float: right; margin: 3px;\" onclick=\"editMoneyChild(",
									dataRow["ID"].ToString(),
									",",
									dataRow2["ID"].ToString(),
									")\">"
								}));
							}
							string text3 = (dataRow2["SpentTime"].ToString() == null) ? "" : Convert.ToDateTime(dataRow2["SpentTime"]).ToString("yyyy-MM-dd");
							sb_content.Append("<tr style=\"background: #F8F7F7;\" ><td class=\"td_title\"></td><td>");
							sb_content.Append(string.Concat(new string[]
							{
								text3,
								"  ",
								dataRow2["Name"].ToString(),
								"：",
								dataRow2["AllOfMoney"].ToString(),
								"（元）"
							}));
							sb_content.Append(string.Concat(new string[]
							{
								"报销人：",
								new YunEdu.BLL.aspnet_Users().GetCName(new Guid(dataRow2["UserOfBaoXiao"].ToString())),
								"。经办人：",
								new YunEdu.BLL.aspnet_Users().GetCName(new Guid(dataRow2["UserOfJingBan"].ToString())),
								"。"
							}));
							sb_content.Append("用途：" + dataRow2["UseOfMoney"].ToString());
							sb_content.Append(stringBuilder2);
							sb_content.Append("</td></tr>");
						}
					}
					if (this.isEdit)
					{
						sb_content.Append("<tr style=\"background: #F8F7F7;\"><td></td><td>");
						sb_content.Append("<input class=\"btnGray\" type=\"button\" value=\"+新增详情列\" onclick=\"addMoney(" + dataRow["ID"].ToString() + ")\">");
						sb_content.Append("</td></tr>");
					}
				}
			}
		}

		// Token: 0x06000277 RID: 631 RVA: 0x00031F84 File Offset: 0x00030184
		private void contentAppend(StringBuilder sb_content, string title, string content)
		{
			sb_content.Append("<tr><td class=\"td_title\">" + title + "：</td><td>");
			sb_content.Append(content);
			sb_content.Append("</td><tr>");
		}

		// Token: 0x06000278 RID: 632 RVA: 0x00031FB1 File Offset: 0x000301B1
		private bool checkLevle(OA.Model.OA_KYXM_Project model_project)
		{
			return true;
		}

		// Token: 0x17000019 RID: 25
		// (get) Token: 0x06000279 RID: 633 RVA: 0x00031FB4 File Offset: 0x000301B4
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x04000545 RID: 1349
		private OA.Model.OA_KYXM_Project model_project = new OA.Model.OA_KYXM_Project();

		// Token: 0x04000546 RID: 1350
		private OA.BLL.OA_KYXM_Project bll_project = new OA.BLL.OA_KYXM_Project();

		// Token: 0x04000547 RID: 1351
		private OA.BLL.OA_KYXM_Member bll_member = new OA.BLL.OA_KYXM_Member();

		// Token: 0x04000548 RID: 1352
		private OA.BLL.OA_KYXM_Attachment bllAttach = new OA.BLL.OA_KYXM_Attachment();

		// Token: 0x04000549 RID: 1353
		private OA.BLL.OA_KYXM_Money bll_money = new OA.BLL.OA_KYXM_Money();

		// Token: 0x0400054A RID: 1354
		private OA.Model.OA_KYXM_Money model_money = new OA.Model.OA_KYXM_Money();

		// Token: 0x0400054B RID: 1355
		public bool isEdit;

		// Token: 0x0400054C RID: 1356
		public bool isShow;
	}
}
