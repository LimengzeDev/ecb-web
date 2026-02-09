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
using YunEdu.Common.DEncrypt;

namespace OA.Web.oa.Ajax
{
	// Token: 0x020000D6 RID: 214
	public class getOfficeWorkLeave : IHttpHandler
	{
		// Token: 0x060004E3 RID: 1251 RVA: 0x00061C7C File Offset: 0x0005FE7C
		public void ProcessRequest(HttpContext context)
		{
			if (context.Request.QueryString["tp"] != null)
			{
				this._type = context.Request.QueryString["tp"];
			}
			string type;
			if ((type = this._type) != null)
			{
				if (type == "Leaver")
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

		// Token: 0x060004E4 RID: 1252 RVA: 0x00061D04 File Offset: 0x0005FF04
		private void GetTravelList(HttpContext context)
		{
			string text = context.Request.QueryString["curMenuId"];
			string text2 = DESEncrypt.Decrypt(text);
			if (context.Request.QueryString["page"] != null)
			{
				this._page = context.Request.QueryString["page"].ToString();
			}
			if (!string.IsNullOrEmpty(context.Request.QueryString["s"]))
			{
				int.TryParse(context.Request.QueryString["s"], out this._pageSize);
			}
			getOfficeWorkLeave.FinanceTravels financeTravels = new getOfficeWorkLeave.FinanceTravels();
			this.modelUserinfo = this.bllUserinfo.GetModel(new Guid(this._ac.UserId));
			this.GetStrWhere2(context);
			string strWhere = string.Concat(new string[]
			{
				this._strWhere,
				" and (UserID='",
				this._ac.UserId,
				"' or CheckUser='",
				this._ac.UserId,
				"') and AreaPath Like '",
				this._ac.modelAreaUser.ColumnPath,
				"%'"
			});
			this.sb = new StringBuilder();
			foreach (object obj in GetRecordByPageOrder.GetListByPage("OA_WorkLeave", this._pageSize, int.Parse(this._page), "*", strWhere, "CreateTime desc").Tables[0].Rows)
			{
				DataRow dataRow = (DataRow)obj;
				try
				{
					this.modelWorkLeave = this.bllWorkLeave.GetModel(int.Parse(dataRow["LeaveID"].ToString()));
					this.sb.Append("<tr>");
					this.sb.Append("<td><input name=\"chkItem1\" type=\"checkbox\" class=\"checkboxes\" value=\"" + dataRow["LeaveID"].ToString() + "\" /></td>");
					string cname = new OA.BLL.aspnet_Users().GetCName(new Guid(dataRow["UserID"].ToString()));
					this.sb.Append("<td class=\"hidden-xs\">" + cname + "</td>");
					this.sb.Append("<td>" + dataRow["LeaveName"].ToString() + "</td>");
					this.sb.Append("<td>" + this.bllWorkLeave.GetLeaveType(dataRow["LeaveType"].ToString()) + "</td>");
					this.sb.Append("<td>" + dataRow["LeaveReason"].ToString() + "</td>");
					this.sb.Append("<td>" + dataRow["BeginTime"].ToString() + "</td>");
					this.sb.Append("<td>" + dataRow["EndTime"].ToString() + "</td>");
					this.sb.Append(string.Concat(new string[]
					{
						"<td><a href=\"javascript:void('",
						dataRow["LeaveID"].ToString(),
						"');\"><img src=\"",
						StringPlus.GetCheckOrUnCheckImage(dataRow["IsChecked"].ToString()),
						"\" style=\"border-width:0px;\"></a></td>"
					}));
					this.sb.Append("<td><img src=\"" + StringPlus.GetCheckOrUnCheckImage(dataRow["IsOver"].ToString()) + "\" style=\"border-width:0px;\"></td>");
					this.sb.Append("<td>");
					if (dataRow["IsChecked"].ToString().ToLower().Equals("false"))
					{
						if (dataRow["UserID"].ToString().Equals(this._ac.UserId))
						{
							this.sb.Append("<a href=\"javascript:trverlEdit('" + dataRow["LeaveID"].ToString() + "');\">修改</a>");
							this.sb.Append(" | <a href=\"javascript:delbyid(" + dataRow["LeaveID"].ToString() + ");\">删除</a>");
						}
						if (dataRow["CheckUser"].ToString().Equals(this._ac.UserId))
						{
							this.sb.Append(string.Concat(new string[]
							{
								"<a href=\"office_workleave_check.aspx?t=",
								text2,
								"&ctlId=btnLeaveDetail&id=",
								dataRow["LeaveID"].ToString(),
								"\">  查看</a>"
							}));
							this.sb.Append(string.Concat(new string[]
							{
								" | <a href=\"office_workleave_check.aspx?t=",
								text2,
								"&ctlId=btnLieaveCheck&MenuId=",
								text,
								"&id=",
								dataRow["LeaveID"].ToString(),
								"\">审核</a>"
							}));
						}
					}
					else
					{
						this.sb.Append(string.Concat(new string[]
						{
							"<a href=\"office_workleave_check.aspx?t=",
							text2,
							"&ctlId=btnLieaveCheck&id=",
							dataRow["LeaveID"].ToString(),
							"\">查看</a>"
						}));
					}
					this.sb.Append("</td>");
					this.sb.Append("</tr>");
				}
				catch (Exception)
				{
				}
			}
			context.Response.Clear();
			financeTravels.Content = this.sb.ToString();
			financeTravels.totalCount = GetRecordByPageOrder.GetCount("OA_WorkLeave", strWhere);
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

		// Token: 0x060004E5 RID: 1253 RVA: 0x00062398 File Offset: 0x00060598
		private void GetStrWhere2(HttpContext context)
		{
			string a;
			if (!string.IsNullOrEmpty(context.Request.Form["dropState"]) && (a = context.Request.Form["dropState"]) != null)
			{
				if (!(a == "1"))
				{
					if (a == "2")
					{
						this._strWhere += "and IsChecked=0 ";
					}
				}
				else
				{
					this._strWhere += "and IsChecked=1 ";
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
					this._strWhere = this._strWhere + " and LeaveName like '%" + str + "%'";
				}
			}
		}

		// Token: 0x060004E6 RID: 1254 RVA: 0x000624C8 File Offset: 0x000606C8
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
							this.modelWorkLeave = this.bllWorkLeave.GetModel(int.Parse(text2));
							if (this.modelWorkLeave != null)
							{
								this.bllWorkLeave.Delete(this.modelWorkLeave.LeaveID);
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

		// Token: 0x060004E7 RID: 1255 RVA: 0x00062688 File Offset: 0x00060888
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
								this.modelWorkLeave = this.bllWorkLeave.GetModel(int.Parse(text2));
								string text3 = context.Request.Form["action"];
								string a;
								if ((a = text3) != null)
								{
									if (!(a == "shenhe"))
									{
										if (a == "unshenhe")
										{
											this.modelWorkLeave.IsChecked = false;
											this.bllWorkLeave.Update(this.modelWorkLeave);
											text += "取消审核成功。<br />";
										}
									}
									else
									{
										this.modelWorkLeave.IsChecked = true;
										this.bllWorkLeave.Update(this.modelWorkLeave);
										text += " 审核成功。<br />";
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

		// Token: 0x17000066 RID: 102
		// (get) Token: 0x060004E8 RID: 1256 RVA: 0x00062888 File Offset: 0x00060A88
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x04000A14 RID: 2580
		private OA.BLL.OA_WorkLeave bllWorkLeave = new OA.BLL.OA_WorkLeave();

		// Token: 0x04000A15 RID: 2581
		private OA.Model.OA_WorkLeave modelWorkLeave = new OA.Model.OA_WorkLeave();

		// Token: 0x04000A16 RID: 2582
		private OA.BLL.UserInfos bllUserinfo = new OA.BLL.UserInfos();

		// Token: 0x04000A17 RID: 2583
		private OA.Model.UserInfos modelUserinfo = new OA.Model.UserInfos();

		// Token: 0x04000A18 RID: 2584
		private AdminCommonJC _ac = new AdminCommonJC();

		// Token: 0x04000A19 RID: 2585
		private string _type = "";

		// Token: 0x04000A1A RID: 2586
		private string _page = "1";

		// Token: 0x04000A1B RID: 2587
		private string _idlist = "";

		// Token: 0x04000A1C RID: 2588
		private string _strWhere = "1=1";

		// Token: 0x04000A1D RID: 2589
		private int _pageSize = 15;

		// Token: 0x04000A1E RID: 2590
		private StringBuilder sb = new StringBuilder();

		// Token: 0x020000D7 RID: 215
		public class FinanceTravels
		{
			// Token: 0x17000067 RID: 103
			// (get) Token: 0x060004EA RID: 1258 RVA: 0x00062915 File Offset: 0x00060B15
			// (set) Token: 0x060004EB RID: 1259 RVA: 0x0006291D File Offset: 0x00060B1D
			public string Content { get; set; }

			// Token: 0x17000068 RID: 104
			// (get) Token: 0x060004EC RID: 1260 RVA: 0x00062926 File Offset: 0x00060B26
			// (set) Token: 0x060004ED RID: 1261 RVA: 0x0006292E File Offset: 0x00060B2E
			public int totalPages { get; set; }

			// Token: 0x17000069 RID: 105
			// (get) Token: 0x060004EE RID: 1262 RVA: 0x00062937 File Offset: 0x00060B37
			// (set) Token: 0x060004EF RID: 1263 RVA: 0x0006293F File Offset: 0x00060B3F
			public int totalCount { get; set; }
		}
	}
}
