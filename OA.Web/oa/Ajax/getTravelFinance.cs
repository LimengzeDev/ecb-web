using System;
using System.Collections.Generic;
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
	// Token: 0x020000DF RID: 223
	public class getTravelFinance : IHttpHandler
	{
		// Token: 0x0600051D RID: 1309 RVA: 0x00064DDC File Offset: 0x00062FDC
		public void ProcessRequest(HttpContext context)
		{
			if (context.Request.QueryString["tp"] != null)
			{
				this._type = context.Request.QueryString["tp"];
			}
			string type;
			switch (type = this._type)
			{
			case "travel":
				this.GetTravelList(context);
				return;
			case "gettraveinfo":
				this.GetTravelInfo(context);
				return;
			case "myTravel_Finance_list":
				this.myTravelFinance(context);
				return;
			case "TravelInfo":
				this.TravelInfoRead(context);
				return;
			case "delop":
				this.DeleteTraver(context);
				return;
			case "travelcheck":
				this.travelcheck(context);
				return;
			case "add":
				this.Add(context);
				break;

				return;
			}
		}

		// Token: 0x0600051E RID: 1310 RVA: 0x00064F00 File Offset: 0x00063100
		private void myTravelFinance(HttpContext context)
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
			getTravelFinance.FinanceTravels financeTravels = new getTravelFinance.FinanceTravels();
			this.modelUserinfo = this.bllUserinfo.GetModel(new Guid(this._ac.UserId));
			this.myTravelFinanceGetStrWhere(context);
			string strWhere = string.Concat(new string[]
			{
				this._strWhere,
				"and ( UserID = '",
				this._ac.UserId,
				"') and AreaPath Like '",
				this._ac.modelAreaUser.ColumnPath,
				"'"
			});
			this.sb = new StringBuilder();
			foreach (object obj in GetRecordByPageOrder.GetListByPage("OA_Finance_Travels", this._pageSize, int.Parse(this._page), "*", strWhere, "TravelNo desc").Tables[0].Rows)
			{
				DataRow dataRow = (DataRow)obj;
				try
				{
					if (dataRow["IsChecked"].ToString().Equals(true))
					{
						this.bllMessageRead.ReadMessage(CodeTable.MessageType.bao_xiao, dataRow["TravelID"].ToString(), new Guid(this._ac.UserId));
					}
					this.sb.Append("<tr>");
					this.sb.Append("<td><input name=\"chkItem1\" type=\"checkbox\" class=\"checkboxes\" value=\"" + dataRow["TravelID"].ToString() + "\" /></td>");
					this.sb.Append("<td><a href=\"#\">" + dataRow["TravelNo"].ToString() + "</a></td>");
					this.sb.Append("<td>" + dataRow["TravelName"].ToString() + "</td>");
					this.sb.Append("<td>" + dataRow["CreateTime"].ToString() + "</td>");
					this.sb.Append("<td>" + dataRow["TotalMoney"].ToString() + "</td>");
					this.sb.Append("<td><img src=\"" + StringPlus.GetCheckOrUnCheckImage(dataRow["IsChecked"].ToString()) + "\" style=\"border-width:0px;\"></td>");
					this.sb.Append("<td><img src=\"" + StringPlus.GetCheckOrUnCheckImage(dataRow["IsOver"].ToString()) + "\" style=\"border-width:0px;\"></td>");
					this.sb.Append("<td><a href=\"javascript:trverlEdit('" + dataRow["TravelID"].ToString() + "');\">修改</a> | ");
					this.sb.Append(string.Concat(new string[]
					{
						"<a href=\"admin_Finance_TravelInfo.aspx?t=",
						text2,
						"&ctlId=btnLook&MenuId=",
						text,
						"&id=",
						dataRow["TravelID"].ToString(),
						"\">查看</a> | "
					}));
					this.sb.Append("<a href=\"javascript:delbyid(" + dataRow["TravelID"].ToString() + ");\">删除</a></td>");
					this.sb.Append("</tr>");
				}
				catch (Exception)
				{
				}
			}
			context.Response.Clear();
			financeTravels.Content = this.sb.ToString();
			financeTravels.totalCount = GetRecordByPageOrder.GetCount("OA_Finance_Travels", strWhere);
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

		// Token: 0x0600051F RID: 1311 RVA: 0x000653C4 File Offset: 0x000635C4
		private void myTravelFinanceGetStrWhere(HttpContext context)
		{
			if (this._ac.RoleLevel.Contains(4.ToString()))
			{
				this._strWhere = "1=1";
			}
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
						this._strWhere = this._strWhere + " and TravelNo like '" + str + "%'";
						return;
					}
					if (!(a2 == "2"))
					{
						return;
					}
					this._strWhere = this._strWhere + " and TravelName like '%" + str + "%'";
				}
			}
		}

		// Token: 0x06000520 RID: 1312 RVA: 0x0006556C File Offset: 0x0006376C
		private void GetTravelInfo(HttpContext context)
		{
			this.sb = new StringBuilder();
			new Json();
			string text = context.Request.QueryString["id"];
			if (DataSecurity.IsNumber(text))
			{
				this.modelTravels = this.bllTravels.GetModel(int.Parse(text));
				if (this.modelTravels != null)
				{
					this.sb.Append("{\"data\":[");
					foreach (object obj in this.bllTravelsInfo.GetList("TravelID='" + this.modelTravels.TravelID + "'").Tables[0].Rows)
					{
						DataRow dataRow = (DataRow)obj;
						this.modelTravelsInfo = this.bllTravelsInfo.GetModel(int.Parse(dataRow["TravelInfoID"].ToString()));
						if (this.modelTravelsInfo != null)
						{
							this.sb.Append(string.Concat(new string[]
							{
								"{\"TravelID\":\"",
								this.modelTravelsInfo.TravelID.ToString(),
								"\",\"TravelInfoID\":\"",
								dataRow["TravelInfoID"].ToString(),
								"\",\"TravelInfoPlace\":\"",
								dataRow["TravelInfoPlace"].ToString(),
								"\",\"TravelInfoTime\":\"",
								dataRow["TravelInfoTime"].ToString(),
								"\",\"TravelInfoMoney\":\"",
								dataRow["TravelInfoMoney"].ToString(),
								"\",\"TravelInfoUsedFor\":\"",
								dataRow["TravelInfoUsedFor"].ToString(),
								"\"},"
							}));
						}
					}
					if (this.sb.Length > 0)
					{
						this.sb.Remove(this.sb.Length - 1, 1);
					}
					this.sb.Append("]}");
				}
			}
			context.Response.Write(this.sb.ToString());
			context.Response.End();
		}

		// Token: 0x06000521 RID: 1313 RVA: 0x000657CC File Offset: 0x000639CC
		private void TravelInfoRead(HttpContext context)
		{
			string str = "0";
			if (context.Request.QueryString["page"] != null)
			{
				this._page = context.Request.QueryString["page"].ToString();
			}
			if (!string.IsNullOrEmpty(context.Request.Form["dorpShowSize"]))
			{
				int.TryParse(context.Request.Form["dorpShowSize"], out this._pageSize);
			}
			if (!string.IsNullOrEmpty(context.Request.QueryString["travelId"]))
			{
				str = context.Request.QueryString["travelId"];
			}
			this._orderCondition = "CreateTime desc";
			this._strWhere = "TravelID=" + str;
			AdminHomePage.ModelList modelList = new AdminHomePage.ModelList();
			this.sb = new StringBuilder();
			foreach (object obj in GetRecordByPageOrder.GetListByPage("OA_Finance_TravelInfo", this._pageSize, int.Parse(this._page), "*", this._strWhere, this._orderCondition).Tables[0].Rows)
			{
				DataRow dataRow = (DataRow)obj;
				try
				{
					this.sb.Append("<table cellspacing=\"0\" bordercolordark=\"#ffffff\" cellpadding=\"0\" width=\"98%\" align=\"center\" bordercolorlight=\"#cccccc\" border=\"0\" class=\"tbcontent\">");
					this.sb.Append("<tr height=\"25\">");
					this.sb.Append("<td width=\"10%\" align=\"center\" >费用发生地点</td>");
					this.sb.AppendFormat("<td align=\"center\" width=\"40%\">{0}</td>", dataRow["TravelInfoPlace"].ToString());
					this.sb.Append("</tr>");
					this.sb.Append("<tr height=\"25\">");
					this.sb.Append("<td width=\"10%\" align=\"center\" >费用发生时间</td>");
					this.sb.AppendFormat("<td align=\"center\" width=\"40%\">{0}</td>", DateTime.Parse(dataRow["TravelInfoTime"].ToString()).ToShortDateString());
					this.sb.Append("</tr>");
					this.sb.Append("<tr height=\"25\">");
					this.sb.Append("<td width=\"10%\" align=\"center\" >费用金额</td>");
					this.sb.AppendFormat("<td align=\"center\" width=\"40%\">{0}</td>", dataRow["TravelInfoMoney"].ToString());
					this.sb.Append("</tr>");
					this.sb.Append("<tr height=\"25\">");
					this.sb.Append("<td width=\"10%\" align=\"center\">用途</td>");
					this.sb.AppendFormat("<td align=\"center\" width=\"40%\">{0}</td>", dataRow["TravelInfoUsedFor"].ToString());
					this.sb.Append("</tr>");
					this.sb.Append("<tr height=\"25\">");
					this.sb.Append("<td width=\"10%\" align=\"center\">创建用户</td>");
					string cname = new OA.BLL.aspnet_Users().GetCName(new Guid(dataRow["CreateUser"].ToString()));
					this.sb.AppendFormat("<td align=\"center\" width=\"40%\">{0}</td>", cname);
					this.sb.Append("</tr>");
					this.sb.Append("<tr height=\"25\">");
					this.sb.Append("<td width=\"10%\" align=\"center\">创建时间</td>");
					this.sb.AppendFormat("<td align=\"center\" width=\"40%\">{0}</td>", dataRow["CreateTime"].ToString());
					this.sb.Append("</tr>");
					this.sb.Append("</table>");
				}
				catch (Exception)
				{
				}
			}
			context.Response.Clear();
			modelList.Content = this.sb.ToString();
			modelList.totalCount = GetRecordByPageOrder.GetCount("OA_Finance_TravelInfo", this._strWhere);
			modelList.totalPages = (modelList.totalCount + this._pageSize - 1) / this._pageSize;
			if (modelList.totalPages == 0)
			{
				modelList.Content = "暂无数据";
				modelList.totalCount = 0;
				modelList.totalPages = 1;
			}
			context.Response.Write(JsonConvert.SerializeObject(modelList));
			context.Response.End();
		}

		// Token: 0x06000522 RID: 1314 RVA: 0x00065C28 File Offset: 0x00063E28
		private void GetTravelList(HttpContext context)
		{
			string text = context.Request.QueryString["curMenuId"];
			if (context.Request.QueryString["page"] != null)
			{
				this._page = context.Request.QueryString["page"].ToString();
			}
			if (!string.IsNullOrEmpty(context.Request.QueryString["s"]))
			{
				int.TryParse(context.Request.QueryString["s"], out this._pageSize);
			}
			getTravelFinance.FinanceTravels financeTravels = new getTravelFinance.FinanceTravels();
			this.TravelListGetStrWhere(context);
			string strWhere = this._strWhere + "and AreaPath Like '" + this._ac.modelAreaUser.ColumnPath + "%'";
			this.sb = new StringBuilder();
			foreach (object obj in GetRecordByPageOrder.GetListByPage("OA_Finance_Travels", this._pageSize, int.Parse(this._page), "*", strWhere, "TravelNo desc").Tables[0].Rows)
			{
				DataRow dataRow = (DataRow)obj;
				try
				{
					this.modelTravels = this.bllTravels.GetModel(int.Parse(dataRow["TravelID"].ToString()));
					this.sb.Append("<tr>");
					this.sb.Append("<td><input name=\"chkItem1\" type=\"checkbox\" class=\"checkboxes\" value=\"" + dataRow["TravelID"].ToString() + "\" /></td>");
					this.sb.Append("<td><a href=\"#\">" + dataRow["TravelNo"].ToString() + "</a></td>");
					this.sb.Append("<td>" + dataRow["TravelName"].ToString() + "</td>");
					this.sb.Append("<td>" + dataRow["TotalMoney"].ToString() + "</td>");
					this.sb.Append(string.Concat(new string[]
					{
						"<td><a href=\"javascript:void('",
						dataRow["TravelID"].ToString(),
						"');\"><img src=\"",
						StringPlus.GetCheckOrUnCheckImage(dataRow["IsChecked"].ToString()),
						"\" style=\"border-width:0px;\"></a></td>"
					}));
					this.sb.Append("<td><img src=\"" + StringPlus.GetCheckOrUnCheckImage(dataRow["IsOver"].ToString()) + "\" style=\"border-width:0px;\"></td>");
					this.sb.Append("<td><a href=\"javascript:TravelInfo('" + dataRow["TravelID"].ToString() + "');\">查看</a> | ");
					if (dataRow["IsChecked"].ToString() != "True" && dataRow["CheckUser"].ToString().Equals(this._ac.UserId))
					{
						this.sb.Append(string.Concat(new string[]
						{
							"<a href=\"admin_Travel_check.aspx?ctlId=btnCheck&MenuId=",
							text,
							"&id=",
							dataRow["TravelID"].ToString(),
							"\">审核</a> | "
						}));
					}
					this.sb.Append("<a href=\"javascript:delbyid(" + dataRow["TravelID"].ToString() + ");\">删除</a></td>");
					this.sb.Append("</tr>");
				}
				catch (Exception)
				{
				}
			}
			context.Response.Clear();
			financeTravels.Content = this.sb.ToString();
			financeTravels.totalCount = GetRecordByPageOrder.GetCount("OA_Finance_Travels", strWhere);
			financeTravels.totalPages = (financeTravels.totalCount + this._pageSize - 1) / this._pageSize;
			if (financeTravels.totalPages == 0)
			{
				financeTravels.Content = "<tr><td colspan=\"7\">暂无数据</td></tr>";
				financeTravels.totalCount = 0;
				financeTravels.totalPages = 1;
			}
			context.Response.Write(JsonConvert.SerializeObject(financeTravels));
			context.Response.End();
		}

		// Token: 0x06000523 RID: 1315 RVA: 0x00066098 File Offset: 0x00064298
		private void TravelListGetStrWhere(HttpContext context)
		{
			if (this._ac.RoleLevel.Contains(4.ToString()))
			{
				this._strWhere = "1=1";
			}
			else
			{
				this._strWhere = "CheckUser='" + this._ac.UserId + "'";
			}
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
						this._strWhere = this._strWhere + " and TravelNo like '" + str + "%'";
						return;
					}
					if (!(a2 == "2"))
					{
						return;
					}
					this._strWhere = this._strWhere + " and TravelName like '%" + str + "%'";
				}
			}
		}

		// Token: 0x06000524 RID: 1316 RVA: 0x00066260 File Offset: 0x00064460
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
							this.modelTravels = this.bllTravels.GetModel(int.Parse(text2));
							if (this.modelTravels != null)
							{
								this.bllTravels.Delete(this.modelTravels.TravelID);
								if (!this.modelTravels.IsChecked)
								{
									this.bllmessage.DeleteMessage(CodeTable.MessageType.bao_xiu, this.modelTravels.TravelID.ToString(), this.modelTravels.CheckUser);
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

		// Token: 0x06000525 RID: 1317 RVA: 0x00066460 File Offset: 0x00064660
		private void Add(HttpContext context)
		{
			AdminHomePage.OperateResult operateResult = new AdminHomePage.OperateResult();
			string value = context.Request.Form["txtTravelNo"];
			if (string.IsNullOrEmpty(value))
			{
			}
			string text = context.Request.Form["txtReMark"];
			if (string.IsNullOrEmpty(text))
			{
				text = "";
			}
			string text2 = context.Request.Form["txtTravelName"];
			if (string.IsNullOrEmpty(text2))
			{
				text2 = "";
			}
			string g = "";
			string value2 = "[" + context.Request.Form["hfAdminID"] + "]";
			List<AdminHomePage.Receive> list = JsonConvert.DeserializeObject<List<AdminHomePage.Receive>>(value2);
			foreach (AdminHomePage.Receive receive in list)
			{
				g = receive.UserId;
			}
			string value3 = context.Request.Form["txtTraveTime"];
			if (string.IsNullOrEmpty(value3))
			{
			}
			try
			{
				string text3 = context.Request.QueryString["id"];
				if (text3.Equals("") || text3.ToLower().Equals("false"))
				{
					this.modelTravels = new OA.Model.OA_Finance_Travels();
					string autoNumber = GetRecordByPageOrder.GetAutoNumber("BX", "OA_Finance_Travels", "TravelNo");
					this.modelTravels.TravelNo = autoNumber;
					this.modelTravels.UserID = new Guid(this._ac.UserId);
				}
				else
				{
					this.modelTravels = this.bllTravels.GetModel(int.Parse(text3));
				}
				this.modelTravels.TravelName = text2;
				this.modelTravels.CreateTime = new DateTime?(DateTime.Now);
				this.modelTravels.ReMark = text;
				this.modelTravels.CheckUser = new Guid(g);
				this.modelTravels.IsChecked = false;
				this.modelTravels.AreaId = new int?(this._ac.modelAreaUser.ColumnID);
				this.modelTravels.AreaPath = this._ac.modelAreaUser.ColumnPath;
				bool flag = false;
				if (text3.Equals("") || text3.ToLower().Equals("false"))
				{
					int num = this.bllTravels.Add(this.modelTravels);
					if (num > 0)
					{
						flag = true;
						this.modelTravels.TravelID = num;
					}
				}
				else
				{
					flag = this.bllTravels.Update(this.modelTravels);
				}
				decimal num2 = 0m;
				if (flag)
				{
					if (this.bllTravelsInfo.GetRecordCount("TravelID=" + this.modelTravels.TravelID) > 0)
					{
						GetRecordByPageOrder.DeleteAll("OA_Finance_TravelInfo", "TravelID=" + this.modelTravels.TravelID);
					}
					string text4 = context.Request.Form["items"];
					for (int i = 0; i < text4.Split(new char[]
					{
						','
					}).Length; i++)
					{
						string text5 = text4.Split(new char[]
						{
							','
						})[i];
						if (!string.IsNullOrEmpty(text5) && text5.Contains('|'))
						{
							string travelInfoPlace = DataSecurity.FilterSqlKeyword(text5.Split(new char[]
							{
								'|'
							})[0]);
							string s = DataSecurity.FilterSqlKeyword(text5.Split(new char[]
							{
								'|'
							})[1]);
							string travelInfoUsedFor = DataSecurity.FilterSqlKeyword(text5.Split(new char[]
							{
								'|'
							})[2]);
							string s2 = DataSecurity.FilterSqlKeyword(text5.Split(new char[]
							{
								'|'
							})[3]);
							this.modelTravelsInfo = new OA.Model.OA_Finance_TravelInfo();
							this.modelTravelsInfo.TravelID = new int?(this.modelTravels.TravelID);
							this.modelTravelsInfo.TravelInfoPlace = travelInfoPlace;
							this.modelTravelsInfo.TravelInfoTime = new DateTime?(DateTime.Parse(s));
							this.modelTravelsInfo.TravelInfoMoney = new decimal?(decimal.Parse(s2));
							this.modelTravelsInfo.TravelInfoUsedFor = travelInfoUsedFor;
							this.modelTravelsInfo.CreateTime = new DateTime?(DateTime.Now);
							this.modelTravelsInfo.CreateUser = new Guid(this._ac.UserId);
							if (this.bllTravelsInfo.Add(this.modelTravelsInfo) > 0)
							{
								num2 += this.modelTravelsInfo.TravelInfoMoney.Value;
							}
						}
					}
				}
				this.modelTravels.TotalMoney = new decimal?(num2);
				this.bllTravels.Update(this.modelTravels);
				if (list.Count == 1)
				{
					foreach (AdminHomePage.Receive receive2 in list)
					{
						this.bllmessage.AddMessage(new Guid(receive2.UserId), CodeTable.MessageType.bao_xiao, this.modelTravels.TravelID.ToString());
					}
				}
				operateResult.Result = "操作成功！";
				operateResult.rType = "success";
			}
			catch (Exception ex)
			{
				operateResult.Result = ex.Message;
				operateResult.rType = "error";
			}
			finally
			{
				context.Response.Write(JsonConvert.SerializeObject(operateResult));
				context.Response.End();
			}
		}

		// Token: 0x06000526 RID: 1318 RVA: 0x00066A5C File Offset: 0x00064C5C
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
								this.modelTravels = this.bllTravels.GetModel(int.Parse(text2));
								string text3 = context.Request.Form["action"];
								string a;
								if ((a = text3) != null)
								{
									if (!(a == "shenhe"))
									{
										if (a == "unshenhe")
										{
											this.modelTravels.IsChecked = false;
											this.bllTravels.Update(this.modelTravels);
											text += "取消审核成功。<br />";
										}
									}
									else
									{
										this.modelTravels.IsChecked = true;
										this.bllTravels.Update(this.modelTravels);
										this.bllMessageRead.ReadMessage(CodeTable.MessageType.bao_xiao, this.modelTravels.TravelID.ToString(), new Guid(this._ac.UserId));
										this.bllmessage.AddMessage(this.modelTravels.UserID, CodeTable.MessageType.bao_xiao, this.modelTravels.TravelID.ToString());
										text += " 审核成功。<br />";
									}
								}
							}
						}
						operateResult.Result = text;
						operateResult.rType = "success";
					}
					goto IL_222;
				}
				catch (Exception ex)
				{
					operateResult.rType = "error";
					operateResult.Result = "操作失败:" + ex.Message;
					goto IL_222;
				}
			}
			operateResult.rType = "error";
			operateResult.Result = "操作失败: 您的权限不足。";
			IL_222:
			context.Response.Write(JsonConvert.SerializeObject(operateResult));
			context.Response.End();
		}

		// Token: 0x17000074 RID: 116
		// (get) Token: 0x06000527 RID: 1319 RVA: 0x00066CC4 File Offset: 0x00064EC4
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x04000A44 RID: 2628
		private OA.BLL.OA_Finance_Travels bllTravels = new OA.BLL.OA_Finance_Travels();

		// Token: 0x04000A45 RID: 2629
		private OA.Model.OA_Finance_Travels modelTravels = new OA.Model.OA_Finance_Travels();

		// Token: 0x04000A46 RID: 2630
		private OA.BLL.OA_Finance_TravelInfo bllTravelsInfo = new OA.BLL.OA_Finance_TravelInfo();

		// Token: 0x04000A47 RID: 2631
		private OA.Model.OA_Finance_TravelInfo modelTravelsInfo = new OA.Model.OA_Finance_TravelInfo();

		// Token: 0x04000A48 RID: 2632
		private OA.BLL.OA_UserInfo bllUserinfo = new OA.BLL.OA_UserInfo();

		// Token: 0x04000A49 RID: 2633
		private OA.Model.OA_UserInfo modelUserinfo = new OA.Model.OA_UserInfo();

		// Token: 0x04000A4A RID: 2634
		private OA.BLL.JC_Message bllmessage = new OA.BLL.JC_Message();

		// Token: 0x04000A4B RID: 2635
		private OA.Model.JC_Message modelmessage = new OA.Model.JC_Message();

		// Token: 0x04000A4C RID: 2636
		private OA.BLL.JC_MessageRead bllMessageRead = new OA.BLL.JC_MessageRead();

		// Token: 0x04000A4D RID: 2637
		private OA.Model.JC_MessageRead modelMessageRead = new OA.Model.JC_MessageRead();

		// Token: 0x04000A4E RID: 2638
		private AdminCommonJC _ac = new AdminCommonJC();

		// Token: 0x04000A4F RID: 2639
		private string _type = "";

		// Token: 0x04000A50 RID: 2640
		private string _page = "1";

		// Token: 0x04000A51 RID: 2641
		private string _idlist = "";

		// Token: 0x04000A52 RID: 2642
		private string _strWhere = "1=1";

		// Token: 0x04000A53 RID: 2643
		private int _pageSize = 15;

		// Token: 0x04000A54 RID: 2644
		private string _orderCondition = "CreateTime desc";

		// Token: 0x04000A55 RID: 2645
		private StringBuilder sb = new StringBuilder();

		// Token: 0x020000E0 RID: 224
		public class FinanceTravels
		{
			// Token: 0x17000075 RID: 117
			// (get) Token: 0x06000529 RID: 1321 RVA: 0x00066D9E File Offset: 0x00064F9E
			// (set) Token: 0x0600052A RID: 1322 RVA: 0x00066DA6 File Offset: 0x00064FA6
			public string Content { get; set; }

			// Token: 0x17000076 RID: 118
			// (get) Token: 0x0600052B RID: 1323 RVA: 0x00066DAF File Offset: 0x00064FAF
			// (set) Token: 0x0600052C RID: 1324 RVA: 0x00066DB7 File Offset: 0x00064FB7
			public int totalPages { get; set; }

			// Token: 0x17000077 RID: 119
			// (get) Token: 0x0600052D RID: 1325 RVA: 0x00066DC0 File Offset: 0x00064FC0
			// (set) Token: 0x0600052E RID: 1326 RVA: 0x00066DC8 File Offset: 0x00064FC8
			public int totalCount { get; set; }
		}
	}
}
