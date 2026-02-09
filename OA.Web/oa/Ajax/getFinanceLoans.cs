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
	// Token: 0x020000B6 RID: 182
	public class getFinanceLoans : IHttpHandler
	{
		// Token: 0x060003DA RID: 986 RVA: 0x00047C34 File Offset: 0x00045E34
		public void ProcessRequest(HttpContext context)
		{
			if (context.Request.QueryString["tp"] != null)
			{
				this._type = context.Request.QueryString["tp"];
			}
			string type;
			if ((type = this._type) != null)
			{
				if (type == "Loans")
				{
					this.GetTravelList(context);
					return;
				}
				if (type == "myadmin_Finance_Loans_list")
				{
					this.GetLoansList(context);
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

		// Token: 0x060003DB RID: 987 RVA: 0x00047CD4 File Offset: 0x00045ED4
		private void GetLoansList(HttpContext context)
		{
			if (context.Request.QueryString["page"] != null)
			{
				this._page = context.Request.QueryString["page"].ToString();
			}
			if (!string.IsNullOrEmpty(context.Request.QueryString["s"]))
			{
				int.TryParse(context.Request.QueryString["s"], out this._pageSize);
			}
			getFinanceLoans.FinanceTravels financeTravels = new getFinanceLoans.FinanceTravels();
			this.modelUserinfo = this.bllUserinfo.GetModel(new Guid(this._ac.UserId));
			this.GetStrWhere2(context);
			this.sb = new StringBuilder();
			string strWhere = string.Concat(new string[]
			{
				this._strWhere,
				"and ( CreateUser LIKE '%",
				this._ac.UserId,
				"%') and AreaPath Like '",
				this._ac.modelAreaUser.ColumnPath,
				"%'"
			});
			foreach (object obj in GetRecordByPageOrder.GetListByPage("OA_Finance_Loans", this._pageSize, int.Parse(this._page), "*", strWhere, "LoanNo desc").Tables[0].Rows)
			{
				DataRow dataRow = (DataRow)obj;
				try
				{
					this.modelLoans = this.bllLoans.GetModel(int.Parse(dataRow["LoanID"].ToString()));
					this.modelUserinfo = this.bllUserinfo.GetModel(new Guid(dataRow["CreateUser"].ToString()));
					if (this.modelLoans != null)
					{
						if (dataRow["IsChecked"].ToString() == "True")
						{
							this.bllMessageRead.ReadMessage(CodeTable.MessageType.jie_kuan, dataRow["LoanID"].ToString(), new Guid(this._ac.UserId));
						}
						this.sb.Append("<tr>");
						this.sb.Append("<td><input name=\"chkItem1\" type=\"checkbox\" class=\"checkboxes\" value=\"" + dataRow["LoanID"].ToString() + "\" /></td>");
						this.sb.Append("<td><a href=\"#\">" + dataRow["LoanName"].ToString() + "</a></td>");
						this.sb.Append("<td>" + dataRow["LoanNo"].ToString() + "</td>");
						this.sb.Append("<td>" + dataRow["PartAName"].ToString() + "</td>");
						this.sb.Append("<td>" + dataRow["PartBName"].ToString() + "</td>");
						this.sb.Append("<td>" + dataRow["LoanMoney"].ToString() + "</td>");
						string cname = new OA.BLL.aspnet_Users().GetCName(new Guid(dataRow["CreateUser"].ToString()));
						this.sb.Append("<td class=\"hidden-xs\">" + cname + "</td>");
						if (dataRow["IsChecked"].ToString() == "True")
						{
							string cname2 = new OA.BLL.aspnet_Users().GetCName(new Guid(dataRow["CheckUser"].ToString()));
							this.sb.Append(string.Concat(new string[]
							{
								"<td><a href=\"javascript:void('",
								dataRow["LoanID"].ToString(),
								"');\"><img src=\"",
								StringPlus.GetCheckOrUnCheckImage(dataRow["IsChecked"].ToString()),
								"\" style=\"border-width:0px;\"></a></td>"
							}));
							this.sb.Append("<td>" + cname2 + "</td>");
						}
						else
						{
							this.sb.Append(string.Concat(new string[]
							{
								"<td><a href=\"javascript:void('",
								dataRow["LoanID"].ToString(),
								"');\"><img src=\"",
								StringPlus.GetCheckOrUnCheckImage(dataRow["IsChecked"].ToString()),
								"\" style=\"border-width:0px;\"></a></td>"
							}));
							this.sb.Append("<td>未审核</td>");
						}
						this.sb.Append("<td><img src=\"" + StringPlus.GetCheckOrUnCheckImage(dataRow["IsOver"].ToString()) + "\" style=\"border-width:0px;\"></td>");
						this.sb.Append("<td><a href=\"javascript:trverlEdit('" + dataRow["LoanID"].ToString() + "');\">修改</a> | ");
						this.sb.Append("<a href=\"javascript:trverl(" + dataRow["LoanID"].ToString() + ");\">查看详询</a> |");
						this.sb.Append("<a href=\"javascript:delbyid(" + dataRow["LoanID"].ToString() + ");\">删除</a></td>");
						this.sb.Append("</tr>");
					}
					else
					{
						this.sb.Append("<tr class=\"gradeX\">");
						this.sb.Append("<td>&nbsp;</td>");
						this.sb.Append("<td><a href=\"#\">" + dataRow["LoanNo"].ToString() + "</a></td>");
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
			financeTravels.totalCount = GetRecordByPageOrder.GetCount("OA_Finance_Loans", strWhere);
			financeTravels.totalPages = (financeTravels.totalCount + this._pageSize - 1) / this._pageSize;
			if (financeTravels.totalPages == 0)
			{
				financeTravels.Content = "<tr><td colspan=\"11\">暂无数据</td></tr>";
				financeTravels.totalCount = 0;
				financeTravels.totalPages = 1;
			}
			context.Response.Write(JsonConvert.SerializeObject(financeTravels));
			context.Response.End();
		}

		// Token: 0x060003DC RID: 988 RVA: 0x00048370 File Offset: 0x00046570
		private void GetTravelList(HttpContext context)
		{
			if (context.Request.QueryString["page"] != null)
			{
				this._page = context.Request.QueryString["page"].ToString();
			}
			if (!string.IsNullOrEmpty(context.Request.Form["s"]))
			{
				int.TryParse(context.Request.Form["s"], out this._pageSize);
			}
			getFinanceLoans.FinanceTravels financeTravels = new getFinanceLoans.FinanceTravels();
			this.GetStrWhere2(context);
			this.sb = new StringBuilder();
			foreach (object obj in GetRecordByPageOrder.GetListByPage("OA_Finance_Loans", this._pageSize, int.Parse(this._page), "*", this._strWhere, "LoanNo desc").Tables[0].Rows)
			{
				DataRow dataRow = (DataRow)obj;
				try
				{
					this.modelLoans = this.bllLoans.GetModel(int.Parse(dataRow["LoanID"].ToString()));
					this.modelUserinfo = this.bllUserinfo.GetModel(new Guid(dataRow["CreateUser"].ToString()));
					if (this.modelLoans != null)
					{
						this.sb.Append("<tr>");
						this.sb.Append("<td><input name=\"chkItem1\" type=\"checkbox\" class=\"checkboxes\" value=\"" + dataRow["LoanID"].ToString() + "\" /></td>");
						this.sb.Append(string.Concat(new string[]
						{
							"<td><a href=\"javascript:trverl(",
							dataRow["LoanID"].ToString(),
							");\">",
							dataRow["LoanName"].ToString(),
							"</a></td>"
						}));
						this.sb.Append("<td>" + dataRow["LoanNo"].ToString() + "</td>");
						this.sb.Append("<td>" + dataRow["PartAName"].ToString() + "</td>");
						this.sb.Append("<td>" + dataRow["PartBName"].ToString() + "</td>");
						this.sb.Append("<td>" + dataRow["LoanMoney"].ToString() + "</td>");
						string cname = new OA.BLL.aspnet_Users().GetCName(new Guid(dataRow["CreateUser"].ToString()));
						this.sb.Append("<td class=\"hidden-xs\">" + cname + "</td>");
						if (dataRow["IsChecked"].ToString() == "True")
						{
							string cname2 = new OA.BLL.aspnet_Users().GetCName(new Guid(dataRow["CheckUser"].ToString()));
							this.sb.Append(string.Concat(new string[]
							{
								"<td><a href=\"javascript:UnShenhe('",
								dataRow["LoanID"].ToString(),
								"');\"><img src=\"",
								StringPlus.GetCheckOrUnCheckImage(dataRow["IsChecked"].ToString()),
								"\" style=\"border-width:0px;\"></a></td>"
							}));
							this.sb.Append("<td>" + cname2 + "</td>");
						}
						else
						{
							this.sb.Append(string.Concat(new string[]
							{
								"<td><a href=\"javascript:Shenhe('",
								dataRow["LoanID"].ToString(),
								"');\"><img src=\"",
								StringPlus.GetCheckOrUnCheckImage(dataRow["IsChecked"].ToString()),
								"\" style=\"border-width:0px;\"></a></td>"
							}));
							this.sb.Append("<td>未审核</td>");
						}
						this.sb.Append("<td><img src=\"" + StringPlus.GetCheckOrUnCheckImage(dataRow["IsOver"].ToString()) + "\" style=\"border-width:0px;\"></td>");
						this.sb.Append("<td>");
						this.sb.Append("<a href=\"javascript:delbyid(" + dataRow["LoanID"].ToString() + ");\">删除</a></td>");
						this.sb.Append("</tr>");
					}
					else
					{
						this.sb.Append("<tr class=\"gradeX\">");
						this.sb.Append("<td>&nbsp;</td>");
						this.sb.Append("<td><a href=\"#\">" + dataRow["LoanNo"].ToString() + "</a></td>");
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
			financeTravels.totalCount = GetRecordByPageOrder.GetCount("OA_Finance_Loans", this._strWhere);
			financeTravels.totalPages = (financeTravels.totalCount + this._pageSize - 1) / this._pageSize;
			if (financeTravels.totalPages == 0)
			{
				financeTravels.Content = "<tr><td colspan=\"11\">暂无数据</td></tr>";
				financeTravels.totalCount = 0;
				financeTravels.totalPages = 1;
			}
			context.Response.Write(JsonConvert.SerializeObject(financeTravels));
			context.Response.End();
		}

		// Token: 0x060003DD RID: 989 RVA: 0x00048940 File Offset: 0x00046B40
		private void GetStrWhere2(HttpContext context)
		{
			this._strWhere = "AreaPath like '" + this._ac.modelAreaUser.ColumnPath + "%'";
			string a;
			if (!string.IsNullOrEmpty(context.Request.Form["dropState"]) && context.Request.Form["dropState"] != "0" && (a = context.Request.Form["dropState"]) != null)
			{
				if (!(a == "1"))
				{
					if (a == "2")
					{
						this._strWhere += " and IsChecked=0 ";
					}
				}
				else
				{
					this._strWhere += " and IsChecked=1 ";
				}
			}
			if (!string.IsNullOrEmpty(context.Request.Form["dropType"]) && context.Request.Form["dropType"] != "0")
			{
				string str = StringPlus.SQLSafe(context.Request.Form["inputName"].Trim());
				string a2;
				if ((a2 = context.Request.Form["droptype"]) != null)
				{
					if (a2 == "1")
					{
						this._strWhere = this._strWhere + " and LoanName like '" + str + "%'";
						return;
					}
					if (!(a2 == "2"))
					{
						return;
					}
					this._strWhere = this._strWhere + " and LoanNo like '%" + str + "%'";
				}
			}
		}

		// Token: 0x060003DE RID: 990 RVA: 0x00048AE8 File Offset: 0x00046CE8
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
							this.modelLoans = this.bllLoans.GetModel(int.Parse(text2));
							if (this.modelLoans != null)
							{
								this.bllLoans.Delete(this.modelLoans.LoanID);
								if (!this.modelLoans.IsChecked)
								{
									this.bllMessage.DeleteMessage(CodeTable.MessageType.jie_kuan, this.modelLoans.LoanID.ToString(), this.modelLoans.CheckUser);
								}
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

		// Token: 0x060003DF RID: 991 RVA: 0x00048CE8 File Offset: 0x00046EE8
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
								this.modelLoans = this.bllLoans.GetModel(int.Parse(text2));
								string text3 = context.Request.Form["action"];
								string a;
								if ((a = text3) != null)
								{
									if (!(a == "shenhe"))
									{
										if (a == "unshenhe")
										{
											this.modelLoans.IsChecked = false;
											this.bllLoans.Update(this.modelLoans);
											text += "取消审核成功。<br />";
										}
									}
									else
									{
										this.modelLoans.IsChecked = true;
										this.modelLoans.CheckUser = new Guid(this._ac.UserId);
										this.bllLoans.Update(this.modelLoans);
										this.bllMessageRead.ReadMessage(CodeTable.MessageType.jie_kuan, this.modelLoans.LoanID.ToString(), new Guid(this._ac.UserId));
										this.bllMessage.AddMessage(this.modelLoans.CreateUser, CodeTable.MessageType.jie_kuan, this.modelLoans.LoanID.ToString());
										text += " 审核成功。<br />";
									}
								}
							}
						}
						operateResult.Result = text;
						operateResult.rType = "success";
					}
					goto IL_23D;
				}
				catch (Exception ex)
				{
					operateResult.rType = "error";
					operateResult.Result = "操作失败:" + ex.Message;
					goto IL_23D;
				}
			}
			operateResult.rType = "error";
			operateResult.Result = "操作失败: 您的权限不足。";
			IL_23D:
			context.Response.Write(JsonConvert.SerializeObject(operateResult));
			context.Response.End();
		}

		// Token: 0x1700002C RID: 44
		// (get) Token: 0x060003E0 RID: 992 RVA: 0x00048F6C File Offset: 0x0004716C
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x040008DF RID: 2271
		private OA_Finance_Loans bllLoans = new OA_Finance_Loans();

		// Token: 0x040008E0 RID: 2272
		private OA_Finance_Loanss modelLoans = new OA_Finance_Loanss();

		// Token: 0x040008E1 RID: 2273
		private OA.BLL.OA_UserInfo bllUserinfo = new OA.BLL.OA_UserInfo();

		// Token: 0x040008E2 RID: 2274
		private OA.Model.OA_UserInfo modelUserinfo = new OA.Model.OA_UserInfo();

		// Token: 0x040008E3 RID: 2275
		private OA.BLL.JC_MessageRead bllMessageRead = new OA.BLL.JC_MessageRead();

		// Token: 0x040008E4 RID: 2276
		private OA.Model.JC_MessageRead modelMessageRead = new OA.Model.JC_MessageRead();

		// Token: 0x040008E5 RID: 2277
		private OA.BLL.JC_Message bllMessage = new OA.BLL.JC_Message();

		// Token: 0x040008E6 RID: 2278
		private OA.Model.JC_Message modelMessage = new OA.Model.JC_Message();

		// Token: 0x040008E7 RID: 2279
		private AdminCommonJC _ac = new AdminCommonJC();

		// Token: 0x040008E8 RID: 2280
		private string _type = "";

		// Token: 0x040008E9 RID: 2281
		private string _page = "1";

		// Token: 0x040008EA RID: 2282
		private string _idlist = "";

		// Token: 0x040008EB RID: 2283
		private string _strWhere = "1=1";

		// Token: 0x040008EC RID: 2284
		private int _pageSize = 15;

		// Token: 0x040008ED RID: 2285
		private string _orderCondition = "CreateTime desc";

		// Token: 0x040008EE RID: 2286
		private StringBuilder sb = new StringBuilder();

		// Token: 0x020000B7 RID: 183
		public class FinanceTravels
		{
			// Token: 0x1700002D RID: 45
			// (get) Token: 0x060003E2 RID: 994 RVA: 0x00049030 File Offset: 0x00047230
			// (set) Token: 0x060003E3 RID: 995 RVA: 0x00049038 File Offset: 0x00047238
			public string Content { get; set; }

			// Token: 0x1700002E RID: 46
			// (get) Token: 0x060003E4 RID: 996 RVA: 0x00049041 File Offset: 0x00047241
			// (set) Token: 0x060003E5 RID: 997 RVA: 0x00049049 File Offset: 0x00047249
			public int totalPages { get; set; }

			// Token: 0x1700002F RID: 47
			// (get) Token: 0x060003E6 RID: 998 RVA: 0x00049052 File Offset: 0x00047252
			// (set) Token: 0x060003E7 RID: 999 RVA: 0x0004905A File Offset: 0x0004725A
			public int totalCount { get; set; }
		}
	}
}
