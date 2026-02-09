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
	// Token: 0x020000D4 RID: 212
	public class getOfficeTopic_Type : IHttpHandler
	{
		// Token: 0x060004D6 RID: 1238 RVA: 0x0006151C File Offset: 0x0005F71C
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

		// Token: 0x060004D7 RID: 1239 RVA: 0x0006159C File Offset: 0x0005F79C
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
			getOfficeTopic_Type.FinanceTravels financeTravels = new getOfficeTopic_Type.FinanceTravels();
			this.GetStrWhere2(context);
			this.sb = new StringBuilder();
			this._strWhere = this._strWhere + "and ( AreaPath Like '" + this._ac.modelAreaUser.ColumnPath + "%')";
			foreach (object obj in GetRecordByPageOrder.GetListByPage("OA_Topic_Type", this._pageSize, int.Parse(this._page), "*", this._strWhere, "ID asc").Tables[0].Rows)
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
			financeTravels.totalCount = GetRecordByPageOrder.GetCount("OA_Topic_Type", this._strWhere);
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

		// Token: 0x060004D8 RID: 1240 RVA: 0x00061930 File Offset: 0x0005FB30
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

		// Token: 0x060004D9 RID: 1241 RVA: 0x000619E0 File Offset: 0x0005FBE0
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
				if (ex.Message.Contains("DELETE 语句与 REFERENCE 约束\"FK_Office_Topic_New_Office_Topic_Type\"冲突。该冲突发生于数据库\"XueYunOA\"，表\"dbo.Office_Topic_New\", column 'Topic_Type'。"))
				{
					operateResult.Result = "存在关联数据，该课题类型无法删除";
				}
			}
			context.Response.Write(JsonConvert.SerializeObject(operateResult));
			context.Response.End();
		}

		// Token: 0x17000062 RID: 98
		// (get) Token: 0x060004DA RID: 1242 RVA: 0x00061BA8 File Offset: 0x0005FDA8
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x04000A05 RID: 2565
		private OA.BLL.OA_Topic_Type bllTopic = new OA.BLL.OA_Topic_Type();

		// Token: 0x04000A06 RID: 2566
		private OA.Model.OA_Topic_Type modelTopic = new OA.Model.OA_Topic_Type();

		// Token: 0x04000A07 RID: 2567
		private OA.BLL.OA_Topic_New bllTopic_New = new OA.BLL.OA_Topic_New();

		// Token: 0x04000A08 RID: 2568
		private OA.Model.OA_Topic_New modelTopic_New = new OA.Model.OA_Topic_New();

		// Token: 0x04000A09 RID: 2569
		private AdminCommonJC _ac = new AdminCommonJC();

		// Token: 0x04000A0A RID: 2570
		private string _type = "";

		// Token: 0x04000A0B RID: 2571
		private string _page = "1";

		// Token: 0x04000A0C RID: 2572
		private string _idlist = "";

		// Token: 0x04000A0D RID: 2573
		private string _strWhere = "1=1";

		// Token: 0x04000A0E RID: 2574
		private int _pageSize = 15;

		// Token: 0x04000A0F RID: 2575
		private StringBuilder sb = new StringBuilder();

		// Token: 0x04000A10 RID: 2576
		private string vTemplateFatherDir = "/template/";

		// Token: 0x020000D5 RID: 213
		public class FinanceTravels
		{
			// Token: 0x17000063 RID: 99
			// (get) Token: 0x060004DC RID: 1244 RVA: 0x00061C40 File Offset: 0x0005FE40
			// (set) Token: 0x060004DD RID: 1245 RVA: 0x00061C48 File Offset: 0x0005FE48
			public string Content { get; set; }

			// Token: 0x17000064 RID: 100
			// (get) Token: 0x060004DE RID: 1246 RVA: 0x00061C51 File Offset: 0x0005FE51
			// (set) Token: 0x060004DF RID: 1247 RVA: 0x00061C59 File Offset: 0x0005FE59
			public int totalPages { get; set; }

			// Token: 0x17000065 RID: 101
			// (get) Token: 0x060004E0 RID: 1248 RVA: 0x00061C62 File Offset: 0x0005FE62
			// (set) Token: 0x060004E1 RID: 1249 RVA: 0x00061C6A File Offset: 0x0005FE6A
			public int totalCount { get; set; }
		}
	}
}
