using System;
using System.Data;
using System.Text;
using System.Web;
using Newtonsoft.Json;
using OA.BLL;
using OA.Common;
using OA.Model;
using OA.Modules.Page;
using YunEdu.Authority;

namespace OA.Web.oa.Ajax
{
	// Token: 0x020000D0 RID: 208
	public class getOfficeTopic_Level : IHttpHandler
	{
		// Token: 0x060004BB RID: 1211 RVA: 0x0005FDDC File Offset: 0x0005DFDC
		public void ProcessRequest(HttpContext context)
		{
			if (context.Request.QueryString["tp"] != null)
			{
				this._type = context.Request.QueryString["tp"];
			}
			string type;
			if ((type = this._type) != null)
			{
				if (type == "topic")
				{
					this.GetTravelList(context);
					return;
				}
				if (!(type == "delop"))
				{
					if (!(type == "travelcheck"))
					{
						return;
					}
				}
				else
				{
					this.DeleteTraver(context);
				}
			}
		}

		// Token: 0x060004BC RID: 1212 RVA: 0x0005FE5C File Offset: 0x0005E05C
		private void GetTravelList(HttpContext context)
		{
			if (context.Request.QueryString["page"] != null)
			{
				this._page = context.Request.QueryString["page"].ToString();
			}
			if (!string.IsNullOrEmpty(context.Request.QueryString["s"]))
			{
				int.TryParse(context.Request.QueryString["s"], out this._pageSize);
			}
			getOfficeTopic_Level.FinanceTravels financeTravels = new getOfficeTopic_Level.FinanceTravels();
			this.GetStrWhere2(context);
			this.sb = new StringBuilder();
			this._strWhere = this._strWhere + "and ( AreaPath Like '" + this._ac.modelAreaUser.ColumnPath + "%')";
			foreach (object obj in GetRecordByPageOrder.GetListByPage("OA_Topic_Level", this._pageSize, int.Parse(this._page), "*", this._strWhere, "ID asc").Tables[0].Rows)
			{
				DataRow dataRow = (DataRow)obj;
				try
				{
					this.modelTopic = this.bllTopic.GetModel(int.Parse(dataRow["ID"].ToString()));
					if (this.modelTopic != null)
					{
						this.sb.Append("<tr>");
						this.sb.Append("<td><input name=\"chkItem1\" type=\"checkbox\" class=\"checkboxes\" value=\"" + dataRow["ID"].ToString() + "\" /></td>");
						this.sb.Append("<td>" + dataRow["ID"].ToString() + "</td>");
						this.sb.Append("<td>" + dataRow["Name"].ToString() + "</td>");
						this.sb.Append("<td><a href=\"javascript:topic_TypeEdit('" + dataRow["ID"].ToString() + "');\">修改</a> | ");
						this.sb.Append("<a href=\"javascript:delbyid(" + dataRow["ID"].ToString() + ");\">删除</a></td>");
						this.sb.Append("</tr>");
					}
					else
					{
						this.sb.Append("<tr class=\"gradeX\">");
						this.sb.Append("<td>&nbsp;</td>");
						this.sb.Append("<td><a href=\"#\">" + dataRow["Name"].ToString() + "</a></td>");
						this.sb.Append("<td colspan=\"9\">未找到报销数据</td>");
						this.sb.Append("</tr>");
					}
				}
				catch (Exception)
				{
				}
			}
			context.Response.Clear();
			financeTravels.Content = this.sb.ToString();
			financeTravels.totalCount = GetRecordByPageOrder.GetCount("OA_Topic_Level", this._strWhere);
			financeTravels.totalPages = (financeTravels.totalCount + this._pageSize - 1) / this._pageSize;
			if (financeTravels.totalPages == 0)
			{
				financeTravels.Content = "<tr><td colspan=\"10\">暂无数据</td></tr>";
				financeTravels.totalCount = 0;
				financeTravels.totalPages = 1;
			}
			context.Response.Write(JsonConvert.SerializeObject(financeTravels));
			context.Response.End();
		}

		// Token: 0x060004BD RID: 1213 RVA: 0x000601F0 File Offset: 0x0005E3F0
		private void GetStrWhere2(HttpContext context)
		{
			if (!string.IsNullOrEmpty(context.Request.Form["dropType"]) && context.Request.Form["dropType"] != "0")
			{
				string str = StringPlus.SQLSafe(context.Request.Form["inputName"].Trim());
				string a;
				if ((a = context.Request.Form["droptype"]) != null)
				{
					if (!(a == "1"))
					{
						return;
					}
					this._strWhere = this._strWhere + " and Name like '%" + str + "%'";
				}
			}
		}

		// Token: 0x060004BE RID: 1214 RVA: 0x000602A0 File Offset: 0x0005E4A0
		private void DeleteTraver(HttpContext context)
		{
			string text = "0";
			AdminHomePage.OperateResult operateResult = new AdminHomePage.OperateResult();
			try
			{
				if (!string.IsNullOrEmpty(context.Request.Form["val"]))
				{
					text = "";
					this._idlist = StringPlus.SQLSafe(context.Request.Form["val"]);
					for (int i = 0; i < this._idlist.Split(new char[]
					{
						','
					}).Length; i++)
					{
						string text2 = this._idlist.Split(new char[]
						{
							','
						})[i];
						if (!string.IsNullOrWhiteSpace(text2))
						{
							this.modelTopic = this.bllTopic.GetModel(int.Parse(text2));
							if (this.modelTopic != null)
							{
								this.bllTopic.Delete(this.modelTopic.ID);
								text += "1";
							}
							else
							{
								text += "2";
							}
						}
					}
				}
				if (text == "0")
				{
					operateResult.Result = "操作失败！请重新尝试或刷新页面。";
					operateResult.rType = "error";
				}
				else if (text.Contains("2"))
				{
					operateResult.Result = "部分操作失败！可能是ID不存在。";
					operateResult.rType = "info";
				}
				else
				{
					operateResult.Result = "操作成功！";
					operateResult.rType = "success";
				}
			}
			catch (Exception ex)
			{
				operateResult.rType = "error";
				if (ex.Message.Contains("DELETE 语句与 REFERENCE 约束\"FK_Office_Topic_New_Office_Topic_Level\"冲突。该冲突发生于数据库\"XueYunOA\"，表\"dbo.Office_Topic_New\", column 'Topic_Level'。"))
				{
					operateResult.Result = "存在关联数据，该课题级别无法删除";
				}
			}
			context.Response.Write(JsonConvert.SerializeObject(operateResult));
			context.Response.End();
		}

		// Token: 0x1700005A RID: 90
		// (get) Token: 0x060004BF RID: 1215 RVA: 0x00060468 File Offset: 0x0005E668
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x040009E7 RID: 2535
		private OA.BLL.OA_Topic_Level bllTopic = new OA.BLL.OA_Topic_Level();

		// Token: 0x040009E8 RID: 2536
		private OA.Model.OA_Topic_Level modelTopic = new OA.Model.OA_Topic_Level();

		// Token: 0x040009E9 RID: 2537
		private string _type = "";

		// Token: 0x040009EA RID: 2538
		private string _page = "1";

		// Token: 0x040009EB RID: 2539
		private string _idlist = "";

		// Token: 0x040009EC RID: 2540
		private string _strWhere = "1=1";

		// Token: 0x040009ED RID: 2541
		private int _pageSize = 15;

		// Token: 0x040009EE RID: 2542
		private StringBuilder sb = new StringBuilder();

		// Token: 0x040009EF RID: 2543
		private AdminCommonJC _ac = new AdminCommonJC();

		// Token: 0x020000D1 RID: 209
		public class FinanceTravels
		{
			// Token: 0x1700005B RID: 91
			// (get) Token: 0x060004C1 RID: 1217 RVA: 0x000604DF File Offset: 0x0005E6DF
			// (set) Token: 0x060004C2 RID: 1218 RVA: 0x000604E7 File Offset: 0x0005E6E7
			public string Content { get; set; }

			// Token: 0x1700005C RID: 92
			// (get) Token: 0x060004C3 RID: 1219 RVA: 0x000604F0 File Offset: 0x0005E6F0
			// (set) Token: 0x060004C4 RID: 1220 RVA: 0x000604F8 File Offset: 0x0005E6F8
			public int totalPages { get; set; }

			// Token: 0x1700005D RID: 93
			// (get) Token: 0x060004C5 RID: 1221 RVA: 0x00060501 File Offset: 0x0005E701
			// (set) Token: 0x060004C6 RID: 1222 RVA: 0x00060509 File Offset: 0x0005E709
			public int totalCount { get; set; }
		}
	}
}
