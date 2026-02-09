using System;
using System.Data;
using System.Linq;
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
	// Token: 0x020000CE RID: 206
	public class getOfficeTopic : IHttpHandler
	{
		// Token: 0x060004AD RID: 1197 RVA: 0x0005F1F8 File Offset: 0x0005D3F8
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
				if (type == "delop")
				{
					this.DeleteTraver(context);
					return;
				}
				if (!(type == "travelcheck"))
				{
					return;
				}
				this.travelcheck(context);
			}
		}

		// Token: 0x060004AE RID: 1198 RVA: 0x0005F280 File Offset: 0x0005D480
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
			getOfficeTopic.FinanceTravels financeTravels = new getOfficeTopic.FinanceTravels();
			this.GetStrWhere2(context);
			this.sb = new StringBuilder();
			foreach (object obj in GetRecordByPageOrder.GetListByPage("OA_Topic", this._pageSize, int.Parse(this._page), "*", this._strWhere, "CreateTime desc").Tables[0].Rows)
			{
				DataRow dataRow = (DataRow)obj;
				try
				{
					this.modelTopic = this.bllTopic.GetModel(int.Parse(dataRow["TopicID"].ToString()));
					if (this.modelTopic != null)
					{
						this.sb.Append("<tr>");
						this.sb.Append("<td><input name=\"chkItem1\" type=\"checkbox\" class=\"checkboxes\" value=\"" + dataRow["TopicID"].ToString() + "\" /></td>");
						this.sb.Append(string.Concat(new string[]
						{
							"<td><a href=\"/article.aspx?id=",
							dataRow["TopicID"].ToString(),
							"\" target=\"_blank\">",
							dataRow["TopicName"].ToString(),
							"</a></td>"
						}));
						this.sb.Append("<td>" + DateTime.Parse(dataRow["CreateTime"].ToString()).AddHours(8.0).ToString() + "</td>");
						if (this._ac.RoleLevel.Contains(4.ToString()) || dataRow["UserId"].ToString() != this._ac.UserId)
						{
							if (dataRow["IsPublished"].ToString() == "True")
							{
								this.sb.Append(string.Concat(new string[]
								{
									"<td><a href=\"javascript:UnShenhe('",
									dataRow["TopicID"].ToString(),
									"');\"><img src=\"",
									StringPlus.GetCheckOrUnCheckImage(dataRow["IsPublished"].ToString()),
									"\" style=\"border-width:0px;\"></a></td>"
								}));
							}
							else
							{
								this.sb.Append(string.Concat(new string[]
								{
									"<td><a href=\"javascript:Shenhe('",
									dataRow["TopicID"].ToString(),
									"');\"><img src=\"",
									StringPlus.GetCheckOrUnCheckImage(dataRow["IsPublished"].ToString()),
									"\" style=\"border-width:0px;\"></a></td>"
								}));
							}
						}
						else
						{
							this.sb.Append("<td></td>");
						}
						this.sb.Append("<td><img src=\"" + StringPlus.GetCheckOrUnCheckImage(dataRow["IsDelete"].ToString()) + "\" style=\"border-width:0px;\"></td>");
						this.sb.Append("<td><img src=\"" + StringPlus.GetCheckOrUnCheckImage(dataRow["IsPrivate"].ToString()) + "\" style=\"border-width:0px;\"></td>");
						this.sb.Append("<td><img src=\"" + StringPlus.GetCheckOrUnCheckImage(dataRow["IsTop"].ToString()) + "\" style=\"border-width:0px;\"></td>");
						this.sb.Append("<td><a href=\"javascript:topicEdit('" + dataRow["TopicID"].ToString() + "');\">修改</a> | ");
						this.sb.Append("<a href=\"javascript:delbyid(" + dataRow["TopicID"].ToString() + ");\">删除</a></td>");
						this.sb.Append("</tr>");
					}
					else
					{
						this.sb.Append("<tr class=\"gradeX\">");
						this.sb.Append("<td>&nbsp;</td>");
						this.sb.Append("<td><a href=\"#\">" + dataRow["TopicName"].ToString() + "</a></td>");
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
			financeTravels.totalCount = GetRecordByPageOrder.GetCount("OA_Topic", this._strWhere);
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

		// Token: 0x060004AF RID: 1199 RVA: 0x0005F808 File Offset: 0x0005DA08
		private void GetStrWhere2(HttpContext context)
		{
			string a;
			if (!string.IsNullOrEmpty(context.Request.Form["dropState"]) && context.Request.Form["dropState"] != "0" && (a = context.Request.Form["dropState"]) != null)
			{
				if (!(a == "1"))
				{
					if (a == "2")
					{
						this._strWhere += " and IsPublished=0 ";
					}
				}
				else
				{
					this._strWhere += " and IsPublished=1 ";
				}
			}
			if (!string.IsNullOrEmpty(context.Request.Form["dropType"]) && context.Request.Form["dropType"] != "0")
			{
				string str = StringPlus.SQLSafe(context.Request.Form["inputName"].Trim());
				string a2;
				if ((a2 = context.Request.Form["droptype"]) != null)
				{
					if (!(a2 == "1"))
					{
						return;
					}
					this._strWhere = this._strWhere + " and TopicName like '" + str + "%'";
				}
			}
		}

		// Token: 0x060004B0 RID: 1200 RVA: 0x0005F95C File Offset: 0x0005DB5C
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
								this.bllTopic.Delete(this.modelTopic.TopicID);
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
				operateResult.Result = "删除失败:" + ex.Message;
			}
			context.Response.Write(JsonConvert.SerializeObject(operateResult));
			context.Response.End();
		}

		// Token: 0x060004B1 RID: 1201 RVA: 0x0005FB1C File Offset: 0x0005DD1C
		private void travelcheck(HttpContext context)
		{
			AdminHomePage.OperateResult operateResult = new AdminHomePage.OperateResult();
			string text = "";
			if (this._ac.RoleLevel.Contains(4.ToString()))
			{
				try
				{
					if (!string.IsNullOrEmpty(context.Request.Form["val"]))
					{
						this._idlist = DataSecurity.FilterSqlKeyword(context.Request.Form["val"]);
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
								string text3 = context.Request.Form["action"];
								string a;
								if ((a = text3) != null)
								{
									if (!(a == "shenhe"))
									{
										if (a == "unshenhe")
										{
											this.modelTopic.IsPublished = false;
											this.bllTopic.Update(this.modelTopic);
											text += "取消发布。<br />";
										}
									}
									else
									{
										this.modelTopic.IsPublished = true;
										this.bllTopic.Update(this.modelTopic);
										text += " 发布成功。<br />";
									}
								}
							}
						}
						operateResult.Result = text;
						operateResult.rType = "success";
					}
					goto IL_1BA;
				}
				catch (Exception ex)
				{
					operateResult.rType = "error";
					operateResult.Result = "操作失败:" + ex.Message;
					goto IL_1BA;
				}
			}
			operateResult.rType = "error";
			operateResult.Result = "操作失败: 您的权限不足。";
			IL_1BA:
			context.Response.Write(JsonConvert.SerializeObject(operateResult));
			context.Response.End();
		}

		// Token: 0x17000056 RID: 86
		// (get) Token: 0x060004B2 RID: 1202 RVA: 0x0005FD1C File Offset: 0x0005DF1C
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x040009DA RID: 2522
		private OA.BLL.OA_Topic bllTopic = new OA.BLL.OA_Topic();

		// Token: 0x040009DB RID: 2523
		private OA.Model.OA_Topic modelTopic = new OA.Model.OA_Topic();

		// Token: 0x040009DC RID: 2524
		private string _type = "";

		// Token: 0x040009DD RID: 2525
		private string _page = "1";

		// Token: 0x040009DE RID: 2526
		private string _idlist = "";

		// Token: 0x040009DF RID: 2527
		private string _strWhere = "1=1";

		// Token: 0x040009E0 RID: 2528
		private int _pageSize = 15;

		// Token: 0x040009E1 RID: 2529
		private StringBuilder sb = new StringBuilder();

		// Token: 0x040009E2 RID: 2530
		private AdminCommonJC _ac = new AdminCommonJC();

		// Token: 0x040009E3 RID: 2531
		private string vTemplateFatherDir = "/template/";

		// Token: 0x020000CF RID: 207
		public class FinanceTravels
		{
			// Token: 0x17000057 RID: 87
			// (get) Token: 0x060004B4 RID: 1204 RVA: 0x0005FD9E File Offset: 0x0005DF9E
			// (set) Token: 0x060004B5 RID: 1205 RVA: 0x0005FDA6 File Offset: 0x0005DFA6
			public string Content { get; set; }

			// Token: 0x17000058 RID: 88
			// (get) Token: 0x060004B6 RID: 1206 RVA: 0x0005FDAF File Offset: 0x0005DFAF
			// (set) Token: 0x060004B7 RID: 1207 RVA: 0x0005FDB7 File Offset: 0x0005DFB7
			public int totalPages { get; set; }

			// Token: 0x17000059 RID: 89
			// (get) Token: 0x060004B8 RID: 1208 RVA: 0x0005FDC0 File Offset: 0x0005DFC0
			// (set) Token: 0x060004B9 RID: 1209 RVA: 0x0005FDC8 File Offset: 0x0005DFC8
			public int totalCount { get; set; }
		}
	}
}
