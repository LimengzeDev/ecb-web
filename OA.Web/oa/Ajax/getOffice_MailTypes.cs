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
	// Token: 0x020000D8 RID: 216
	public class getOffice_MailTypes : IHttpHandler
	{
		// Token: 0x060004F1 RID: 1265 RVA: 0x00062950 File Offset: 0x00060B50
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
					return;
				}
				this.DeleteTraver(context);
			}
		}

		// Token: 0x060004F2 RID: 1266 RVA: 0x000629C4 File Offset: 0x00060BC4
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
			getOffice_MailTypes.FinanceTravels financeTravels = new getOffice_MailTypes.FinanceTravels();
			this.GetStrWhere(context);
			this.sb = new StringBuilder();
			foreach (object obj in GetRecordByPageOrder.GetListByPage("OA_MailTypes", this._pageSize, int.Parse(this._page), "*", this._strWhere, "TypeID asc").Tables[0].Rows)
			{
				DataRow dataRow = (DataRow)obj;
				try
				{
					this.modelMailType = this.bllMailType.GetModel(int.Parse(dataRow["TypeID"].ToString()));
					if (this.modelMailType != null)
					{
						this.sb.Append("<tr>");
						this.sb.Append("<td><input name=\"chkItem1\" type=\"checkbox\" class=\"checkboxes\" value=\"" + dataRow["TypeID"].ToString() + "\" /></td>");
						this.sb.Append("<td>" + dataRow["TypeID"].ToString() + "</td>");
						this.sb.Append("<td>" + dataRow["TypeName"].ToString() + "</td>");
						this.sb.Append("<td>" + this.GetRankText((int)dataRow["Rank"]) + "</td>");
						this.sb.Append("<td><label class=\"dfinput\" style=\"width:24px;height:24px;border-radius:4px;border:3px solid Gray;background:url() repeat-x; background-color:" + dataRow["Color"] + ";\"/></td>");
						this.sb.Append("<td><img src=\"/oa/Assets/images/" + dataRow["IsUsed"].ToString() + ".gif\"/></td>");
						this.sb.Append("<td><a href=\"javascript:mailTypeEdit('" + dataRow["TypeID"].ToString() + "');\">修改</a> | ");
						this.sb.Append("<a href=\"javascript:delbyid(" + dataRow["TypeID"].ToString() + ");\">删除</a></td>");
						this.sb.Append("</tr>");
					}
					else
					{
						this.sb.Append("<tr class=\"gradeX\">");
						this.sb.Append("<td>&nbsp;</td>");
						this.sb.Append("<td><a href=\"#\">" + dataRow["TypeName"].ToString() + "</a></td>");
						this.sb.Append("<td>" + this.GetRankText((int)dataRow["Rank"]) + "</td>");
						this.sb.Append("<td><label class=\"dfinput\" style=\"width:24px;height:24px;border-radius:4px;border:3px solid Gray;background:url() repeat-x;background-color:" + dataRow["Color"] + ";\"/></td>");
						this.sb.Append("<td><img src=\"/oa/Assets/images/" + dataRow["IsUsed"].ToString() + ".gif\"/></td>");
						this.sb.Append("<td colspan=\"2\">未找到分类</td>");
						this.sb.Append("</tr>");
					}
				}
				catch (Exception)
				{
				}
			}
			context.Response.Clear();
			financeTravels.Content = this.sb.ToString();
			financeTravels.totalCount = GetRecordByPageOrder.GetCount("OA_MailTypes", this._strWhere);
			financeTravels.totalPages = (financeTravels.totalCount + this._pageSize - 1) / this._pageSize;
			if (financeTravels.totalPages == 0)
			{
				financeTravels.Content = "<tr><td colspan=\"7\">暂无分类</td></tr>";
				financeTravels.totalCount = 0;
				financeTravels.totalPages = 1;
			}
			context.Response.Write(JsonConvert.SerializeObject(financeTravels));
			context.Response.End();
		}

		// Token: 0x060004F3 RID: 1267 RVA: 0x00062E34 File Offset: 0x00061034
		private void GetStrWhere(HttpContext context)
		{
			this._strWhere = "CreateUser='" + this._ac.UserId + "'";
			if (!string.IsNullOrEmpty(context.Request.Form["inputName"]))
			{
				this._strWhere = this._strWhere + " and TypeName like '%" + StringPlus.SQLSafe(context.Request.Form["inputName"].Trim()) + "%'";
			}
			if (!string.IsNullOrEmpty(context.Request.Form["dropRank"]))
			{
				this._strWhere = this._strWhere + " and Rank=" + context.Request.Form["dropRank"].Trim();
			}
			if (!string.IsNullOrEmpty(context.Request.Form["dropUsed"]))
			{
				this._strWhere = this._strWhere + " and IsUsed=" + context.Request.Form["dropUsed"].Trim();
			}
		}

		// Token: 0x060004F4 RID: 1268 RVA: 0x00062F50 File Offset: 0x00061150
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
							this.modelMailType = this.bllMailType.GetModel(int.Parse(text2));
							if (this.modelMailType != null)
							{
								this.bllMailType.Delete(this.modelMailType.TypeID);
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
				operateResult.Result = "未知错误！" + ex.Message;
				operateResult.rType = "error";
			}
			context.Response.Write(JsonConvert.SerializeObject(operateResult));
			context.Response.End();
		}

		// Token: 0x060004F5 RID: 1269 RVA: 0x00063110 File Offset: 0x00061310
		private string GetRankText(int rank)
		{
			string result = string.Empty;
			switch (rank)
			{
			case 0:
				result = "紧急";
				break;
			case 1:
				result = "普通";
				break;
			case 2:
				result = "缓慢";
				break;
			}
			return result;
		}

		// Token: 0x1700006A RID: 106
		// (get) Token: 0x060004F6 RID: 1270 RVA: 0x00063150 File Offset: 0x00061350
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x04000A22 RID: 2594
		private OA.BLL.OA_MailTypes bllMailType = new OA.BLL.OA_MailTypes();

		// Token: 0x04000A23 RID: 2595
		private OA.Model.OA_MailTypes modelMailType = new OA.Model.OA_MailTypes();

		// Token: 0x04000A24 RID: 2596
		private string _type = "";

		// Token: 0x04000A25 RID: 2597
		private string _page = "1";

		// Token: 0x04000A26 RID: 2598
		private string _idlist = "";

		// Token: 0x04000A27 RID: 2599
		private string _strWhere = "1=1";

		// Token: 0x04000A28 RID: 2600
		private int _pageSize = 10;

		// Token: 0x04000A29 RID: 2601
		private StringBuilder sb = new StringBuilder();

		// Token: 0x04000A2A RID: 2602
		private AdminCommonJC _ac = new AdminCommonJC();

		// Token: 0x020000D9 RID: 217
		public class FinanceTravels
		{
			// Token: 0x1700006B RID: 107
			// (get) Token: 0x060004F8 RID: 1272 RVA: 0x000631C7 File Offset: 0x000613C7
			// (set) Token: 0x060004F9 RID: 1273 RVA: 0x000631CF File Offset: 0x000613CF
			public string Content { get; set; }

			// Token: 0x1700006C RID: 108
			// (get) Token: 0x060004FA RID: 1274 RVA: 0x000631D8 File Offset: 0x000613D8
			// (set) Token: 0x060004FB RID: 1275 RVA: 0x000631E0 File Offset: 0x000613E0
			public int totalPages { get; set; }

			// Token: 0x1700006D RID: 109
			// (get) Token: 0x060004FC RID: 1276 RVA: 0x000631E9 File Offset: 0x000613E9
			// (set) Token: 0x060004FD RID: 1277 RVA: 0x000631F1 File Offset: 0x000613F1
			public int totalCount { get; set; }
		}
	}
}
