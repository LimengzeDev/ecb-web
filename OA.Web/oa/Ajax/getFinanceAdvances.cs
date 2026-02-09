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
	// Token: 0x020000B4 RID: 180
	public class getFinanceAdvances : IHttpHandler
	{
		// Token: 0x060003CB RID: 971 RVA: 0x00046874 File Offset: 0x00044A74
		public void ProcessRequest(HttpContext context)
		{
			if (context.Request.QueryString["tp"] != null)
			{
				this._type = context.Request.QueryString["tp"];
			}
			string type;
			if ((type = this._type) != null)
			{
				if (type == "Advances")
				{
					this.GetTravelList(context);
					return;
				}
				if (type == "FinanceAdvances")
				{
					this.GetAdvancesList(context);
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

		// Token: 0x060003CC RID: 972 RVA: 0x00046914 File Offset: 0x00044B14
		private void GetAdvancesList(HttpContext context)
		{
			if (context.Request.QueryString["page"] != null)
			{
				this._page = context.Request.QueryString["page"].ToString();
			}
			if (!string.IsNullOrEmpty(context.Request.QueryString["s"]))
			{
				int.TryParse(context.Request.QueryString["s"], out this._pageSize);
			}
			getFinanceAdvances.FinanceTravels financeTravels = new getFinanceAdvances.FinanceTravels();
			this.modelUserinfo = this.bllUserinfo.GetModel(new Guid(this._ac.UserId));
			this.GetStrWhere2(context);
			this.sb = new StringBuilder();
			string strWhere = string.Concat(new string[]
			{
				this._strWhere,
				"and ( AdvanceUser LIKE '%",
				this._ac.UserId,
				"%') and AreaPath Like '",
				this._ac.modelAreaUser.ColumnPath,
				"%'"
			});
			foreach (object obj in GetRecordByPageOrder.GetListByPage("OA_Finance_Advances", this._pageSize, int.Parse(this._page), "*", strWhere, "AdvanceTime desc").Tables[0].Rows)
			{
				DataRow dataRow = (DataRow)obj;
				try
				{
					this.modelAdvances = this.bllAdvances.GetModel(int.Parse(dataRow["AdvanceID"].ToString()));
					this.modelUserinfo = this.bllUserinfo.GetModel(new Guid(dataRow["AdvanceUser"].ToString()));
					if (this.modelAdvances != null)
					{
						if (dataRow["IsChecked"].ToString() == "True")
						{
							this.bllMessageRead.ReadMessage(CodeTable.MessageType.yu_zhi, dataRow["AdvanceID"].ToString(), new Guid(this._ac.UserId));
						}
						this.sb.Append("<tr>");
						this.sb.Append("<td><input name=\"chkItem1\" type=\"checkbox\" class=\"checkboxes\" value=\"" + dataRow["AdvanceID"].ToString() + "\" /></td>");
						string cname = new OA.BLL.aspnet_Users().GetCName(this.modelAdvances.AdvanceUser);
						this.sb.Append("<td class=\"hidden-xs\">" + cname + "</td>");
						this.sb.Append("<td>" + DateTime.Parse(dataRow["AdvanceTime"].ToString()).AddHours(8.0).ToString() + "</td>");
						this.sb.Append("<td>" + dataRow["AdvanceReason"].ToString() + "</td>");
						this.sb.Append("<td>" + dataRow["AdvanceMoney"].ToString() + "</td>");
						this.sb.Append("<td><img src=\"" + StringPlus.GetCheckOrUnCheckImage(dataRow["IsHuanKuan"].ToString()) + "\" style=\"border-width:0px;\"></td>");
						this.sb.Append("<td><img src=\"" + StringPlus.GetCheckOrUnCheckImage(dataRow["IsOver"].ToString()) + "\" style=\"border-width:0px;\"></td>");
						this.sb.Append("<td><a href=\"javascript:trverlEdit(" + dataRow["AdvanceID"].ToString() + ");\">修改</a> | ");
						this.sb.Append("<a href=\"javascript:delbyid(" + dataRow["AdvanceID"].ToString() + ");\">删除</a></td> ");
						this.sb.Append("</tr>");
					}
					else
					{
						this.sb.Append("<tr class=\"gradeX\">");
						this.sb.Append("<td>&nbsp;</td>");
						this.sb.Append("<td><a href=\"#\">" + dataRow["AdvanceUser"].ToString() + "</a></td>");
						this.sb.Append("<td colspan=\"6\">未找到报销数据</td>");
						this.sb.Append("</tr>");
					}
				}
				catch (Exception)
				{
				}
			}
			context.Response.Clear();
			financeTravels.Content = this.sb.ToString();
			financeTravels.totalCount = GetRecordByPageOrder.GetCount("OA_Finance_Advances", strWhere);
			financeTravels.totalPages = (financeTravels.totalCount + this._pageSize - 1) / this._pageSize;
			if (financeTravels.totalPages == 0)
			{
				financeTravels.Content = "<tr><td colspan=\"8\">暂无数据</td></tr>";
				financeTravels.totalCount = 0;
				financeTravels.totalPages = 1;
			}
			context.Response.Write(JsonConvert.SerializeObject(financeTravels));
			context.Response.End();
		}

		// Token: 0x060003CD RID: 973 RVA: 0x00046E48 File Offset: 0x00045048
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
			getFinanceAdvances.FinanceTravels financeTravels = new getFinanceAdvances.FinanceTravels();
			this.GetStrWhere2(context);
			this.sb = new StringBuilder();
			foreach (object obj in GetRecordByPageOrder.GetListByPage("OA_Finance_Advances", this._pageSize, int.Parse(this._page), "*", this._strWhere, "AdvanceTime").Tables[0].Rows)
			{
				DataRow dataRow = (DataRow)obj;
				try
				{
					this.modelAdvances = this.bllAdvances.GetModel(int.Parse(dataRow["AdvanceID"].ToString()));
					this.modelUserinfo = this.bllUserinfo.GetModel(new Guid(dataRow["AdvanceUser"].ToString()));
					if (this.modelAdvances != null)
					{
						this.sb.Append("<tr>");
						this.sb.Append("<td><input name=\"chkItem1\" type=\"checkbox\" class=\"checkboxes\" value=\"" + dataRow["AdvanceID"].ToString() + "\" /></td>");
						string cname = new OA.BLL.aspnet_Users().GetCName(this.modelAdvances.AdvanceUser);
						this.sb.Append("<td class=\"hidden-xs\">" + cname + "</td>");
						this.sb.Append("<td>" + DateTime.Parse(dataRow["AdvanceTime"].ToString()).AddHours(8.0).ToString() + "</td>");
						this.sb.Append("<td>" + dataRow["AdvanceReason"].ToString() + "</td>");
						this.sb.Append("<td>" + dataRow["AdvanceMoney"].ToString() + "</td>");
						if (dataRow["IsChecked"].ToString() == "True")
						{
							this.sb.Append(string.Concat(new string[]
							{
								"<td><a href=\"javascript:UnShenhe('",
								dataRow["AdvanceID"].ToString(),
								"');\"><img src=\"",
								StringPlus.GetCheckOrUnCheckImage(dataRow["IsChecked"].ToString()),
								"\" style=\"border-width:0px;\"></a></td>"
							}));
							this.sb.Append("<td>" + DateTime.Now + "</td>");
							this.sb.Append("<td>" + this._ac.UserName + "</td>");
						}
						else
						{
							this.sb.Append(string.Concat(new string[]
							{
								"<td><a href=\"javascript:Shenhe('",
								dataRow["AdvanceID"].ToString(),
								"');\"><img src=\"",
								StringPlus.GetCheckOrUnCheckImage(dataRow["IsChecked"].ToString()),
								"\" style=\"border-width:0px;\"></a></td>"
							}));
							this.sb.Append("<td></td>");
							this.sb.Append("<td>未审核</td>");
						}
						if (dataRow["IsChecked"].ToString() == "True")
						{
							this.sb.Append(string.Concat(new string[]
							{
								"<td><a href=\"javascript:UnAccept('",
								dataRow["AdvanceID"].ToString(),
								"');\"><img src=\"",
								StringPlus.GetCheckOrUnCheckImage(dataRow["IsAccept"].ToString()),
								"\" style=\"border-width:0px;\"></a></td>"
							}));
						}
						else
						{
							this.sb.Append(string.Concat(new string[]
							{
								"<td><a href=\"javascript:Accept('",
								dataRow["AdvanceID"].ToString(),
								"');\"><img src=\"",
								StringPlus.GetCheckOrUnCheckImage(dataRow["IsAccept"].ToString()),
								"\" style=\"border-width:0px;\"></a></td>"
							}));
						}
						this.sb.Append("<td><img src=\"" + StringPlus.GetCheckOrUnCheckImage(dataRow["IsHuanKuan"].ToString()) + "\" style=\"border-width:0px;\"></td>");
						this.sb.Append("<td><img src=\"" + StringPlus.GetCheckOrUnCheckImage(dataRow["IsOver"].ToString()) + "\" style=\"border-width:0px;\"></td>");
						this.sb.Append("<td>");
						this.sb.Append("<a href=\"javascript:delbyid(" + dataRow["AdvanceID"].ToString() + ");\">删除</a> ");
						this.sb.Append("</td>");
						this.sb.Append("</tr>");
					}
					else
					{
						this.sb.Append("<tr class=\"gradeX\">");
						this.sb.Append("<td>&nbsp;</td>");
						this.sb.Append("<td><a href=\"#\">" + dataRow["AdvanceUser"].ToString() + "</a></td>");
						this.sb.Append("<td colspan=\"10\">未找到报销数据</td>");
						this.sb.Append("</tr>");
					}
				}
				catch (Exception)
				{
				}
			}
			context.Response.Clear();
			financeTravels.Content = this.sb.ToString();
			financeTravels.totalCount = GetRecordByPageOrder.GetCount("OA_Finance_Advances", this._strWhere);
			financeTravels.totalPages = (financeTravels.totalCount + this._pageSize - 1) / this._pageSize;
			if (financeTravels.totalPages == 0)
			{
				financeTravels.Content = "<tr><td colspan=\"12\">暂无数据</td></tr>";
				financeTravels.totalCount = 0;
				financeTravels.totalPages = 1;
			}
			context.Response.Write(JsonConvert.SerializeObject(financeTravels));
			context.Response.End();
		}

		// Token: 0x060003CE RID: 974 RVA: 0x000474F0 File Offset: 0x000456F0
		private void GetStrWhere2(HttpContext context)
		{
			this._strWhere = this._strWhere + " and AreaId=" + this._ac.modelAreaUser.ColumnID.ToString();
			string a;
			if (!string.IsNullOrEmpty(context.Request.Form["dropState"]) && context.Request.Form["dropState"] != "0" && (a = context.Request.Form["dropState"]) != null)
			{
				if (a == "1")
				{
					this._strWhere += " and IsChecked=1 ";
					return;
				}
				if (!(a == "2"))
				{
					return;
				}
				this._strWhere += " and IsChecked=0 ";
			}
		}

		// Token: 0x060003CF RID: 975 RVA: 0x000475CC File Offset: 0x000457CC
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
							this.modelAdvances = this.bllAdvances.GetModel(int.Parse(text2));
							if (this.modelAdvances != null)
							{
								this.bllAdvances.Delete(this.modelAdvances.AdvanceID);
								if (!this.modelAdvances.IsChecked)
								{
									this.bllMessage.DeleteMessage(CodeTable.MessageType.yu_zhi, this.modelAdvances.AdvanceID.ToString(), this.modelAdvances.CheckUser);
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

		// Token: 0x060003D0 RID: 976 RVA: 0x000477CC File Offset: 0x000459CC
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
						operateResult.rType = "success";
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
								this.modelAdvances = this.bllAdvances.GetModel(int.Parse(text2));
								string text3 = context.Request.Form["action"];
								string a;
								if ((a = text3) != null)
								{
									if (!(a == "shenhe"))
									{
										if (!(a == "unshenhe"))
										{
											if (!(a == "ReceivePay"))
											{
												if (a == "GivePay")
												{
													if (this.modelAdvances.IsChecked)
													{
														this.modelAdvances.IsHuanKuan = true;
														if (this.modelAdvances.IsAccept)
														{
															this.modelAdvances.IsOver = true;
														}
														this.bllAdvances.Update(this.modelAdvances);
														text += "还款成功。<br />";
													}
													else
													{
														text += "还款失败，该单尚未审核。<br />";
														operateResult.rType = "info";
													}
												}
											}
											else if (this.modelAdvances.IsChecked)
											{
												this.modelAdvances.IsAccept = true;
												if (this.modelAdvances.IsHuanKuan)
												{
													this.modelAdvances.IsOver = true;
												}
												this.bllAdvances.Update(this.modelAdvances);
												text += "接收款项成功。<br />";
											}
											else
											{
												text += "接收款项失败，该单尚未审核。<br />";
												operateResult.rType = "info";
											}
										}
										else
										{
											this.modelAdvances.IsChecked = false;
											this.bllAdvances.Update(this.modelAdvances);
											text += "取消审核成功。<br />";
										}
									}
									else
									{
										this.modelAdvances.IsChecked = true;
										this.bllAdvances.Update(this.modelAdvances);
										this.bllMessageRead.ReadMessage(CodeTable.MessageType.yu_zhi, this.modelAdvances.AdvanceID.ToString(), new Guid(this._ac.UserId));
										this.bllMessage.AddMessage(this.modelAdvances.AdvanceUser, CodeTable.MessageType.yu_zhi, this.modelAdvances.AdvanceID.ToString());
										text += " 审核成功。<br />";
									}
								}
							}
						}
						operateResult.Result = text;
					}
					goto IL_323;
				}
				catch (Exception ex)
				{
					operateResult.rType = "error";
					operateResult.Result = "操作失败:" + ex.Message;
					goto IL_323;
				}
			}
			operateResult.rType = "error";
			operateResult.Result = "操作失败: 您的权限不足。";
			IL_323:
			context.Response.Write(JsonConvert.SerializeObject(operateResult));
			context.Response.End();
		}

		// Token: 0x17000028 RID: 40
		// (get) Token: 0x060003D1 RID: 977 RVA: 0x00047B34 File Offset: 0x00045D34
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x040008CC RID: 2252
		private AdminCommonJC _ac = new AdminCommonJC();

		// Token: 0x040008CD RID: 2253
		private OA.BLL.OA_Finance_Advances bllAdvances = new OA.BLL.OA_Finance_Advances();

		// Token: 0x040008CE RID: 2254
		private OA.Model.OA_Finance_Advances modelAdvances = new OA.Model.OA_Finance_Advances();

		// Token: 0x040008CF RID: 2255
		private OA.BLL.UserInfos bllUserinfo = new OA.BLL.UserInfos();

		// Token: 0x040008D0 RID: 2256
		private OA.Model.UserInfos modelUserinfo = new OA.Model.UserInfos();

		// Token: 0x040008D1 RID: 2257
		private OA.BLL.JC_MessageRead bllMessageRead = new OA.BLL.JC_MessageRead();

		// Token: 0x040008D2 RID: 2258
		private OA.Model.JC_MessageRead modelMessageRead = new OA.Model.JC_MessageRead();

		// Token: 0x040008D3 RID: 2259
		private OA.BLL.JC_Message bllMessage = new OA.BLL.JC_Message();

		// Token: 0x040008D4 RID: 2260
		private OA.Model.JC_Message modelMessage = new OA.Model.JC_Message();

		// Token: 0x040008D5 RID: 2261
		private string _type = "";

		// Token: 0x040008D6 RID: 2262
		private string _page = "1";

		// Token: 0x040008D7 RID: 2263
		private string _idlist = "";

		// Token: 0x040008D8 RID: 2264
		private string _strWhere = "1=1";

		// Token: 0x040008D9 RID: 2265
		private int _pageSize = 15;

		// Token: 0x040008DA RID: 2266
		private StringBuilder sb = new StringBuilder();

		// Token: 0x040008DB RID: 2267
		private string vTemplateFatherDir = "/template/";

		// Token: 0x020000B5 RID: 181
		public class FinanceTravels
		{
			// Token: 0x17000029 RID: 41
			// (get) Token: 0x060003D3 RID: 979 RVA: 0x00047BF8 File Offset: 0x00045DF8
			// (set) Token: 0x060003D4 RID: 980 RVA: 0x00047C00 File Offset: 0x00045E00
			public string Content { get; set; }

			// Token: 0x1700002A RID: 42
			// (get) Token: 0x060003D5 RID: 981 RVA: 0x00047C09 File Offset: 0x00045E09
			// (set) Token: 0x060003D6 RID: 982 RVA: 0x00047C11 File Offset: 0x00045E11
			public int totalPages { get; set; }

			// Token: 0x1700002B RID: 43
			// (get) Token: 0x060003D7 RID: 983 RVA: 0x00047C1A File Offset: 0x00045E1A
			// (set) Token: 0x060003D8 RID: 984 RVA: 0x00047C22 File Offset: 0x00045E22
			public int totalCount { get; set; }
		}
	}
}
