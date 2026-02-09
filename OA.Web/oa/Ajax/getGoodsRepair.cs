using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Script.Serialization;
using Newtonsoft.Json;
using OA.BLL;
using OA.Common;
using OA.Model;
using OA.Modules.Page;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Common.DEncrypt;
using YunEdu.Model;
using YunEdu.Weixin;
using YunEdu.Weixin.Apis;
using YunEdu.Weixin.Entities.Json;
using YunEdu.Weixin.Entities.SendMessage;

namespace OA.Web.oa.Ajax
{
	// Token: 0x020000BF RID: 191
	public class getGoodsRepair : IHttpHandler
	{
		// Token: 0x0600041F RID: 1055 RVA: 0x0004DA94 File Offset: 0x0004BC94
		public void ProcessRequest(HttpContext context)
		{
			if (context.Request.QueryString["tp"] != null)
			{
				this._type = context.Request.QueryString["tp"];
			}
			string type;
			switch (type = this._type)
			{
			case "repairtype":
				this.GetRepairTypes(context);
				return;
			case "delrepair_type":
				this.DelRepairType(context);
				return;
			case "repair":
				this.GetrepairList(context);
				return;
			case "repairlist":
				this.GetRepairList(context);
				return;
			case "getrepairinfo":
				this.GetRepairInfoList(context);
				return;
			case "add":
				this.Add(context);
				return;
			case "delop":
				this.DeleteTraver(context);
				return;
			case "check":
				this.RepairCheck(context);
				return;
			case "finishrepair":
				this.SetRepair(context);
				return;
			case "repair_report":
				this.GetRepairReport(context);
				return;
			case "repairover":
				this.Setconfirmtime(context);
				break;

				return;
			}
		}

		// Token: 0x06000420 RID: 1056 RVA: 0x0004DC20 File Offset: 0x0004BE20
		private void Setconfirmtime(HttpContext context)
		{
			string text = "0";
			AdminHomePage.OperateResult operateResult = new AdminHomePage.OperateResult();
			try
			{
				if (!string.IsNullOrEmpty(context.Request.Form["val"]))
				{
					text = "";
					this._idlist = OA.Common.StringPlus.SQLSafe(context.Request.Form["val"]);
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
							this.modelRepair = this.bllRepair.GetModel(int.Parse(text2));
							if (this.modelRepair != null && this.modelRepair.IsMaintenance)
							{
								this.modelRepair.ConfirmMaintenanceTime = new DateTime?(DateTime.Now);
								this.modelRepair.Status = new int?(9);
								this.bllRepair.Update(this.modelRepair);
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
				operateResult.Result = "确认失败:" + ex.Message;
			}
			context.Response.Write(JsonConvert.SerializeObject(operateResult));
			context.Response.End();
		}

		// Token: 0x06000421 RID: 1057 RVA: 0x0004DE14 File Offset: 0x0004C014
		private void GetRepairTypes(HttpContext context)
		{
			string text = context.Request.QueryString["curMenuId"];
			if (context.Request.QueryString["page"] != null)
			{
				this._page = context.Request.QueryString["page"].ToString();
			}
			if (!string.IsNullOrEmpty(context.Request.Form["s"]))
			{
				int.TryParse(context.Request.Form["s"], out this._pageSize);
			}
			AdminHomePage.ModelList modelList = new AdminHomePage.ModelList();
			this.GetStrWhere1(context);
			this.sb = new StringBuilder();
			foreach (object obj in OA.Common.GetRecordByPageOrder.GetListByPage("OA_Goods_RepairType", this._pageSize, int.Parse(this._page), "*", this._strWhere, "SortID asc,CreateTime desc").Tables[0].Rows)
			{
				DataRow dataRow = (DataRow)obj;
				try
				{
					string cname = new OA.BLL.aspnet_Users().GetCName(new Guid(dataRow["CreateUser"].ToString()));
					this.sb.Append("<tr>");
					if (context.Request.QueryString["r"].ToString().Equals("operation"))
					{
						this.sb.Append("<td><input name=\"chkItem1\" type=\"checkbox\" class=\"checkboxes\" value=\"" + dataRow["TypeID"].ToString() + "\" /></td>");
						this.sb.Append("<td>" + dataRow["TypeNo"].ToString() + "</td>");
						this.sb.Append("<td>" + dataRow["TypeName"].ToString() + "</td>");
						this.sb.Append("<td>" + OA.BLL.OA_Goods_RepairType.GetRepairStyle(int.Parse(dataRow["StyleID"].ToString())) + "</td>");
						this.sb.Append("<td>" + dataRow["SortID"].ToString() + "</td>");
						this.sb.Append("<td>" + cname + "</td>");
						this.sb.Append("<td>" + dataRow["CreateTime"].ToString() + "</td>");
						this.sb.Append(string.Concat(new string[]
						{
							"<td><a href=\"Goods_Repair_Type_cu.aspx?t=",
							DESEncrypt.Decrypt(text),
							"&ctlId=btnEdit&MenuId=",
							text,
							"&style=",
							dataRow["StyleID"].ToString(),
							"&id=",
							dataRow["TypeID"].ToString(),
							"\">修改</a>"
						}));
						this.sb.Append(" | <a href=\"javascript:delbyid('" + dataRow["TypeID"].ToString() + "');\">删除</a>");
						this.sb.Append("</td>");
					}
					else if (context.Request.QueryString["r"].ToString().Equals("choose"))
					{
						this.sb.Append("<td>" + dataRow["TypeNo"].ToString() + "</td>");
						this.sb.Append("<td>" + dataRow["TypeName"].ToString() + "</td>");
						this.sb.Append("<td>" + OA.BLL.OA_Goods_RepairType.GetRepairStyle(int.Parse(dataRow["StyleID"].ToString())) + "</td>");
						this.sb.Append("<td><a href=\"javascript:Choose('" + dataRow["TypeID"].ToString() + "');\">选择</a></td>");
					}
					this.sb.Append("</tr>");
				}
				catch (Exception)
				{
				}
			}
			context.Response.Clear();
			modelList.Content = this.sb.ToString();
			modelList.totalCount = OA.Common.GetRecordByPageOrder.GetCount("OA_Goods_RepairType", this._strWhere);
			modelList.totalPages = (modelList.totalCount + this._pageSize - 1) / this._pageSize;
			if (modelList.totalPages == 0)
			{
				modelList.Content = "<tr><td colspan=\"11\">暂无数据</td></tr>";
				modelList.totalCount = 0;
				modelList.totalPages = 1;
			}
			context.Response.Write(JsonConvert.SerializeObject(modelList));
			context.Response.End();
		}

		// Token: 0x06000422 RID: 1058 RVA: 0x0004E334 File Offset: 0x0004C534
		private void GetStrWhere1(HttpContext context)
		{
			int num = int.Parse(context.Request.QueryString["style"]);
			this._strWhere = string.Concat(new object[]
			{
				"ColumnID =",
				this._ac.modelAreaUser.ColumnID,
				" and StyleID=",
				num
			});
			if (!string.IsNullOrEmpty(context.Request.Form["dropType"]) && context.Request.Form["dropType"] != "0")
			{
				string str = OA.Common.StringPlus.SQLSafe(context.Request.Form["inputName"].Trim());
				string a;
				if ((a = context.Request.Form["droptype"]) != null)
				{
					if (a == "1")
					{
						this._strWhere = this._strWhere + " and TypeNo like '" + str + "%'";
						return;
					}
					if (!(a == "2"))
					{
						return;
					}
					this._strWhere = this._strWhere + " and TypeName like '%" + str + "%'";
				}
			}
		}

		// Token: 0x06000423 RID: 1059 RVA: 0x0004E470 File Offset: 0x0004C670
		private void DelRepairType(HttpContext context)
		{
			string text = "0";
			AdminHomePage.OperateResult operateResult = new AdminHomePage.OperateResult();
			try
			{
				if (!string.IsNullOrEmpty(context.Request.Form["val"]))
				{
					text = "";
					this._idlist = OA.Common.StringPlus.SQLSafe(context.Request.Form["val"]);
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
							this.modelreptype = this.bllreptype.GetModel(int.Parse(text2));
							if (this.modelreptype != null)
							{
								this.bllreptype.Delete(this.modelreptype.TypeID);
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

		// Token: 0x06000424 RID: 1060 RVA: 0x0004E630 File Offset: 0x0004C830
		private void GetrepairList(HttpContext context)
		{
			string text = context.Request.QueryString["curMenuId"];
			string text2 = DESEncrypt.Decrypt(text);
			if (context.Request.QueryString["page"] != null)
			{
				this._page = context.Request.QueryString["page"].ToString();
			}
			if (!string.IsNullOrEmpty(context.Request.Form["s"]))
			{
				int.TryParse(context.Request.Form["s"], out this._pageSize);
			}
			getGoodsRepair.FinanceTravels financeTravels = new getGoodsRepair.FinanceTravels();
			string text3 = "";
			string a;
			if ((a = context.Request.QueryString["show"]) != null)
			{
				if (a == "my")
				{
					text3 = "my";
					this._strWhere = "CreateUser='" + this._ac.UserId + "'";
					goto IL_1C5;
				}
				if (a == "shenhe")
				{
					text3 = "shenhe";
					this._strWhere = string.Concat(new object[]
					{
						"AreaID='",
						this._ac.modelAreaUser.ColumnID,
						"'  and RepairTypeID IN (SELECT TypeID FROM dbo.OA_Goods_RepairType WHERE StyleID IN(SELECT (CASE WHEN [type]=12 THEN 1  WHEN [type]=22 THEN 2 END) AS StyleID FROM OA_Goods_UserConfig  WHERE UserId='",
						this._ac.UserId,
						"'))"
					});
					goto IL_1C5;
				}
				if (a == "fix")
				{
					text3 = "fix";
					this._strWhere = "MaintenanceUserId='" + this._ac.UserId + "'";
					goto IL_1C5;
				}
			}
			text3 = "my";
			this._strWhere = "CreateUser='" + this._ac.UserId + "'";
			IL_1C5:
			string text4 = "";
			if (!string.IsNullOrEmpty(context.Request.QueryString["style"]) && context.Request.QueryString["style"] != "false")
			{
				text4 = context.Request.QueryString["style"];
				this._strWhere = this._strWhere + " and RepairTypeID in (SELECT TypeID FROM OA_Goods_RepairType WHERE StyleID=" + context.Request.QueryString["style"] + ")";
			}
			else
			{
				text4 = "1";
				this._strWhere += " and RepairTypeID in (SELECT TypeID FROM OA_Goods_RepairType)";
			}
			this.GetStrWhere2(context);
			this.sb = new StringBuilder();
			foreach (object obj in OA.Common.GetRecordByPageOrder.GetListByPage("OA_Goods_Repair", this._pageSize, int.Parse(this._page), "*", this._strWhere, "RepairNo desc").Tables[0].Rows)
			{
				DataRow dataRow = (DataRow)obj;
				try
				{
					this.sb.Append("<tr>");
					this.sb.Append("<td><input name=\"chkItem1\" type=\"checkbox\" class=\"checkboxes\" value=\"" + dataRow["RepairID"].ToString() + "\" /></td>");
					this.sb.Append("<td>" + dataRow["RepairNo"].ToString() + "</td>");
					this.sb.Append("<td>" + dataRow["RepairName"].ToString() + "</td>");
					this.sb.Append("<td>" + this.bllreptype.GetModel(int.Parse(dataRow["RepairTypeID"].ToString())).TypeName + "</td>");
					this.sb.Append("<td>" + dataRow["UserName"].ToString() + "</td>");
					this.sb.Append("<td>" + dataRow["DeptName"].ToString() + "</td>");
					this.sb.Append("<td>" + dataRow["CreateTime"].ToString() + "</td>");
					this.sb.Append("<td>" + this.bllRepair.GetStatus(dataRow["Status"].ToString(), true) + "</td>");
					this.sb.Append("<td>" + dataRow["MaintenanceDate"].ToString() + "</td>");
					this.sb.Append("<td>" + dataRow["ConfirmMaintenanceTime"].ToString() + "</td>");
					if (text3.Equals("my"))
					{
						if (dataRow["CheckTime"].ToString().ToLower() == "")
						{
							this.sb.Append(string.Concat(new string[]
							{
								"<td><a href=\"goods_repair_cu.aspx?t=",
								text2,
								"&ctlId=btnEdit&MenuId=",
								text,
								"&repairId=",
								dataRow["RepairID"].ToString(),
								"&style=",
								text4,
								"\">修改</a> | "
							}));
							this.sb.Append("<a href=\"javascript:delbyid(" + dataRow["RepairID"].ToString() + ");\">删除</a></td>");
						}
						else if (dataRow["IsMaintenance"] != null && (dataRow["IsMaintenance"].ToString() == "1" || dataRow["IsMaintenance"].ToString().ToLower() == "true"))
						{
							this.sb.Append(string.Concat(new string[]
							{
								"<td><a href=\"Goods_Repair_finish.aspx?t=",
								text2,
								"&ctlId=btnLook&MenuId=",
								text,
								"&id=",
								dataRow["RepairID"].ToString(),
								"&style=",
								text4,
								"&type=",
								text3,
								"\">查看</a>"
							}));
							if (dataRow["ConfirmMaintenanceTime"] == null || string.IsNullOrEmpty(dataRow["ConfirmMaintenanceTime"].ToString()))
							{
								this.sb.Append(" | <a href=\"javascript:confirmrepairbyid(" + dataRow["RepairID"].ToString() + ");\">维修确认</a></td>");
							}
						}
						else
						{
							this.sb.Append(string.Concat(new string[]
							{
								"<td><a href=\"Goods_Repair_finish.aspx?t=",
								text2,
								"&ctlId=btnLook&MenuId=",
								text,
								"&id=",
								dataRow["RepairID"].ToString(),
								"&style=",
								text4,
								"&type=",
								text3,
								"\">查看</a>"
							}));
						}
					}
					else if (text3.Equals("shenhe"))
					{
						if (dataRow["CheckTime"].ToString().ToLower() == "")
						{
							this.sb.Append(string.Concat(new string[]
							{
								"<td><a href=\"goods_repair_check.aspx?t=",
								text2,
								"&ctlId=btnCheck&MenuId=",
								text,
								"&id=",
								dataRow["RepairID"].ToString(),
								"&style=",
								text4,
								"\">审核</a></td>"
							}));
						}
						else
						{
							this.sb.Append(string.Concat(new string[]
							{
								"<td><a href=\"Goods_Repair_finish.aspx?t=",
								text2,
								"&ctlId=btnLook&MenuId=",
								text,
								"&id=",
								dataRow["RepairID"].ToString(),
								"&style=",
								text4,
								"&type=",
								text3,
								"\">查看</a>"
							}));
							this.sb.Append("</td>");
						}
					}
					else if (text3.Equals("fix"))
					{
						this.sb.Append("<td>");
						if (dataRow["Status"].ToString().Equals("1") && this._ac.UserId == dataRow["MaintenanceUserId"].ToString())
						{
							this.sb.Append(string.Concat(new string[]
							{
								"<a href=\"Goods_Repair_fix.aspx?t=",
								text2,
								"&ctlId=btnMaintence&MenuId=",
								text,
								"&id=",
								dataRow["RepairID"].ToString(),
								"&style=",
								text4,
								"\">维修</a>"
							}));
						}
						else if (dataRow["IsMaintenance"] != null && (dataRow["IsMaintenance"].ToString() == "1" || dataRow["IsMaintenance"].ToString().ToLower() == "true"))
						{
							this.sb.Append(string.Concat(new string[]
							{
								"<a href=\"Goods_Repair_finish.aspx?t=",
								text2,
								"&ctlId=btnMaintenceLook&MenuId=",
								text,
								"&id=",
								dataRow["RepairID"].ToString(),
								"&style=",
								text4,
								"&type=",
								text3,
								"\">查看</a>"
							}));
						}
						this.sb.Append("</td>");
					}
					this.sb.Append("</tr>");
				}
				catch (Exception)
				{
				}
			}
			context.Response.Clear();
			financeTravels.Content = this.sb.ToString();
			financeTravels.totalCount = OA.Common.GetRecordByPageOrder.GetCount("OA_Goods_Repair", this._strWhere);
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

		// Token: 0x06000425 RID: 1061 RVA: 0x0004F168 File Offset: 0x0004D368
		private void GetRepairList(HttpContext context)
		{
			string text = context.Request.QueryString["curMenuId"];
			string text2 = DESEncrypt.Decrypt(text);
			this._strWhere = "AreaID='" + this._ac.modelAreaUser.ColumnID + "'";
			if (context.Request.QueryString["page"] != null)
			{
				this._page = context.Request.QueryString["page"].ToString();
			}
			if (!string.IsNullOrEmpty(context.Request.Form["s"]))
			{
				int.TryParse(context.Request.Form["s"], out this._pageSize);
			}
			getGoodsRepair.FinanceTravels financeTravels = new getGoodsRepair.FinanceTravels();
			string text3 = "";
			if (!string.IsNullOrEmpty(context.Request.QueryString["style"]) && context.Request.QueryString["style"] != "false")
			{
				text3 = context.Request.QueryString["style"];
				this._strWhere = this._strWhere + " and RepairTypeID in (SELECT TypeID FROM OA_Goods_RepairType WHERE StyleID=" + context.Request.QueryString["style"] + ")";
			}
			else
			{
				text3 = "1";
				this._strWhere += " and RepairTypeID in (SELECT TypeID FROM OA_Goods_RepairType)";
			}
			if (!string.IsNullOrEmpty(context.Request.Form["txtBegin"]))
			{
				this._strWhere = this._strWhere + " and CreateTime>cast('" + DateTime.Parse(context.Request.Form["txtBegin"]).AddDays(-1.0).ToString("yyyy-MM-dd 23:59:59") + "' as DateTime)";
			}
			if (!string.IsNullOrEmpty(context.Request.Form["txtEnd"]))
			{
				this._strWhere = this._strWhere + " and CreateTime<cast('" + DateTime.Parse(context.Request.Form["txtEnd"]).AddDays(1.0).ToString("yyyy-MM-dd 00:00:00") + "' as DateTime)";
			}
			int num = 0;
			if (!string.IsNullOrEmpty(context.Request.Form["ddlStatus"]) && int.TryParse(context.Request.Form["ddlStatus"], out num))
			{
				this._strWhere = this._strWhere + " and Status=" + num.ToString();
			}
			this.GetStrWhere2(context);
			this.sb = new StringBuilder();
			foreach (object obj in OA.Common.GetRecordByPageOrder.GetListByPage("OA_Goods_Repair", this._pageSize, int.Parse(this._page), "*", this._strWhere, "RepairNo desc").Tables[0].Rows)
			{
				DataRow dataRow = (DataRow)obj;
				try
				{
					this.sb.Append("<tr>");
					this.sb.Append("<td><input name=\"chkItem1\" type=\"checkbox\" class=\"checkboxes\" value=\"" + dataRow["RepairID"].ToString() + "\" /></td>");
					this.sb.Append("<td>" + dataRow["RepairNo"].ToString() + "</td>");
					this.sb.Append("<td>" + dataRow["RepairName"].ToString() + "</td>");
					this.sb.Append("<td>" + this.bllreptype.GetModel(int.Parse(dataRow["RepairTypeID"].ToString())).TypeName + "</td>");
					this.sb.Append("<td>" + dataRow["UserName"].ToString() + "</td>");
					this.sb.Append("<td>" + dataRow["DeptName"].ToString() + "</td>");
					this.sb.Append("<td>" + dataRow["CreateTime"].ToString() + "</td>");
					this.sb.Append("<td>" + this.bllRepair.GetStatus(dataRow["Status"].ToString(), true) + "</td>");
					this.sb.Append("<td>" + dataRow["MaintenanceDate"].ToString() + "</td>");
					this.sb.Append("<td>" + dataRow["ConfirmMaintenanceTime"].ToString() + "</td>");
					this.sb.Append(string.Concat(new string[]
					{
						"<td><a href=\"Goods_Repair_finish.aspx?t=",
						text2,
						"&ctlId=btnLook&MenuId=",
						text,
						"&id=",
						dataRow["RepairID"].ToString(),
						"&style=",
						text3,
						"&type=my\">查看</a>"
					}));
					this.sb.Append("</td>");
					this.sb.Append("</tr>");
				}
				catch (Exception)
				{
				}
			}
			context.Response.Clear();
			financeTravels.Content = this.sb.ToString();
			financeTravels.totalCount = OA.Common.GetRecordByPageOrder.GetCount("OA_Goods_Repair", this._strWhere);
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

		// Token: 0x06000426 RID: 1062 RVA: 0x0004F7E0 File Offset: 0x0004D9E0
		private void GetStrWhere2(HttpContext context)
		{
			string a;
			if (!string.IsNullOrEmpty(context.Request.Form["dropState"]) && context.Request.Form["dropState"] != "0" && (a = context.Request.Form["dropState"]) != null)
			{
				if (!(a == "1"))
				{
					if (a == "2")
					{
						this._strWhere += " and IsCheck=0 ";
					}
				}
				else
				{
					this._strWhere += " and IsCheck=1 ";
				}
			}
			if (!string.IsNullOrEmpty(context.Request.Form["dropType"]) && context.Request.Form["dropType"] != "0" && context.Request.Form["inputName"].Trim() != "")
			{
				string str = OA.Common.StringPlus.SQLSafe(context.Request.Form["inputName"].Trim());
				string a2;
				if ((a2 = context.Request.Form["droptype"]) != null)
				{
					if (a2 == "1")
					{
						this._strWhere = this._strWhere + " and RepairNo like '" + str + "%'";
						return;
					}
					if (!(a2 == "2"))
					{
						return;
					}
					this._strWhere = this._strWhere + " and RepairName like '%" + str + "%'";
				}
			}
		}

		// Token: 0x06000427 RID: 1063 RVA: 0x0004F98C File Offset: 0x0004DB8C
		private void GetRepairReport(HttpContext context)
		{
			bool flag = false;
			string text = string.Empty;
			this._strWhere = "AreaID='" + this._ac.modelAreaUser.ColumnID + "'";
			if (!string.IsNullOrEmpty(context.Request.QueryString["style"]) && context.Request.QueryString["style"] != "false")
			{
				this._strWhere = this._strWhere + " and RepairTypeID in (SELECT TypeID FROM OA_Goods_RepairType WHERE StyleID=" + context.Request.QueryString["style"] + ")";
			}
			else
			{
				this._strWhere += " and RepairTypeID in (SELECT TypeID FROM OA_Goods_RepairType)";
			}
			if (!string.IsNullOrEmpty(context.Request.Form["txtBegin"]))
			{
				this._strWhere = this._strWhere + " and CreateTime>cast('" + DateTime.Parse(context.Request.Form["txtBegin"]).AddDays(-1.0).ToString("yyyy-MM-dd 23:59:59") + "' as DateTime)";
			}
			if (!string.IsNullOrEmpty(context.Request.Form["txtEnd"]))
			{
				this._strWhere = this._strWhere + " and CreateTime<cast('" + DateTime.Parse(context.Request.Form["txtEnd"]).AddDays(1.0).ToString("yyyy-MM-dd 00:00:00") + "' as DateTime)";
			}
			int num = 0;
			if (context.Request.Form["ddlStatus"] != null && !string.IsNullOrEmpty(context.Request.Form["ddlStatus"]) && int.TryParse(context.Request.Form["ddlStatus"], out num))
			{
				this._strWhere = this._strWhere + " and Status=" + num.ToString();
			}
			this.GetStrWhere2(context);
			OA.BLL.OA_Goods_Repair oa_Goods_Repair = new OA.BLL.OA_Goods_Repair();
			DataSet list = oa_Goods_Repair.GetList(0, this._strWhere, "RepairNo '报修编号',RepairName '报修单名称',cast(RepairTypeID as nvarchar) '报修类别',UserName '报修人',DeptName '部门名称',CreateTime '创建时间',cast(Status as nvarchar) '状态',MaintenanceDate '维修时间',ConfirmMaintenanceTime '确认维修时间'", "RepairNo desc");
			if (list != null && list.Tables.Count > 0 && list.Tables[0].Rows.Count > 0)
			{
				foreach (object obj in list.Tables[0].Rows)
				{
					DataRow dataRow = (DataRow)obj;
					try
					{
						dataRow["报修类别"] = this.bllreptype.GetModel(int.Parse(dataRow["报修类别"].ToString())).TypeName;
						dataRow["状态"] = this.bllRepair.GetStatus(dataRow["状态"].ToString(), false);
					}
					catch (Exception)
					{
						dataRow["报修类别"] = "";
						dataRow["状态"] = "";
					}
				}
				text = YunEdu.Common.CodeTable.GetDirectoryTemp(this._ac.modelAreaUser.ColumnPath, this._ac.UserName, YunEdu.Common.CodeTable.FileType.files) + "维修统计报表.xls";
				DataToExcel.ExportEasy(list.Tables[0], "", text, context.Server.MapPath("/"));
				flag = true;
			}
			if (flag)
			{
				context.Response.Write("{\"code\":\"ok\",\"file_path\":\"" + text + "\"}");
				return;
			}
			context.Response.Write("{\"code\":\"fail\"");
		}

		// Token: 0x06000428 RID: 1064 RVA: 0x0004FD70 File Offset: 0x0004DF70
		private void GetRepairInfoList(HttpContext context)
		{
			this.sb = new StringBuilder();
			new Json();
			string text = context.Request.QueryString["id"];
			if (OA.Common.DataSecurity.IsNumber(text))
			{
				this.modelRepair = this.bllRepair.GetModel(int.Parse(text));
				if (this.modelRepair != null)
				{
					this.sb.Append("{\"data\":[");
					foreach (object obj in this.bllrepairinfo.GetList("RepairNo='" + this.modelRepair.RepairNo + "'").Tables[0].Rows)
					{
						DataRow dataRow = (DataRow)obj;
						this.modelGoodsInfo = this.bllGoodsInfo.GetModel(int.Parse(dataRow["GoodsID"].ToString()));
						if (this.modelGoodsInfo != null)
						{
							this.sb.Append(string.Concat(new object[]
							{
								"{\"GoodsNo\":\"",
								this.modelGoodsInfo.GoodsNo.ToString(),
								"\",\"GoodsID\":\"",
								this.modelGoodsInfo.GoodsID,
								"\",\"GoodsName\":\"",
								Json.String2Json(this.modelGoodsInfo.GoodsName),
								"\",\"Specification\":\"",
								this.modelGoodsInfo.Specification,
								"\",\"Unit\":\"",
								this.modelGoodsInfo.Unit,
								"\",\"GoodsCount\":\"",
								this.modelGoodsInfo.GoodsCount,
								"\",\"GoodPrice\":\"",
								this.modelGoodsInfo.GoodPrice,
								"\",\"ChooseCount\":\"",
								dataRow["GoodsCount"].ToString(),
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

		// Token: 0x06000429 RID: 1065 RVA: 0x0004FFF0 File Offset: 0x0004E1F0
		private void DeleteTraver(HttpContext context)
		{
			string text = "0";
			AdminHomePage.OperateResult operateResult = new AdminHomePage.OperateResult();
			try
			{
				if (!string.IsNullOrEmpty(context.Request.Form["val"]))
				{
					text = "";
					this._idlist = OA.Common.StringPlus.SQLSafe(context.Request.Form["val"]);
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
							this.modelRepair = this.bllRepair.GetModel(int.Parse(text2));
							if (this.modelRepair != null && !this.modelRepair.IsCheck)
							{
								this.bllRepair.DeleteApplyInfos(this.modelRepair.RepairID);
								this.bllRepair.Delete(this.modelRepair.RepairID);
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

		// Token: 0x0600042A RID: 1066 RVA: 0x000501D8 File Offset: 0x0004E3D8
		private void SetRepair(HttpContext context)
		{
			string text = "0";
			AdminHomePage.OperateResult operateResult = new AdminHomePage.OperateResult();
			try
			{
				if (!string.IsNullOrEmpty(context.Request.Form["val"]))
				{
					text = "";
					this._idlist = OA.Common.StringPlus.SQLSafe(context.Request.Form["val"]);
					string maintenanceName = context.Request.Form["txtMaintenance"];
					string maintenancePhone = context.Request.Form["txtPhone"];
					bool maintenanceResult = true;
					if (!string.IsNullOrEmpty(context.Request.Form["MaintenanceResult"]) && context.Request.Form["MaintenanceResult"] == "0")
					{
						maintenanceResult = false;
					}
					string maintenanceDesc = context.Request.Form["txtWxDesc"];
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
							this.modelRepair = this.bllRepair.GetModel(int.Parse(text2));
							if (this.modelRepair != null)
							{
								this.modelRepair.MaintenanceDate = new DateTime?(DateTime.Now);
								this.modelRepair.MaintenanceDesc = maintenanceDesc;
								this.modelRepair.MaintenanceName = maintenanceName;
								this.modelRepair.MaintenancePhone = maintenancePhone;
								this.modelRepair.MaintenanceResult = maintenanceResult;
								this.modelRepair.MaintenanceUserId = new Guid(this._ac.UserId);
								this.modelRepair.IsMaintenance = true;
								this.modelRepair.Status = new int?(2);
								if (this.bllRepair.Update(this.modelRepair))
								{
									text += "1";
								}
								else
								{
									text += "2";
								}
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
				operateResult.Result = "操作失败:" + ex.Message;
			}
			context.Response.Write(JsonConvert.SerializeObject(operateResult));
			context.Response.End();
		}

		// Token: 0x0600042B RID: 1067 RVA: 0x000504B8 File Offset: 0x0004E6B8
		private void Add(HttpContext context)
		{
			AdminHomePage.OperateResult operateResult = new AdminHomePage.OperateResult();
			string value = context.Request.Form["txtApplyNo"];
			if (string.IsNullOrEmpty(value))
			{
			}
			string text = context.Request.Form["txtName"];
			if (string.IsNullOrEmpty(text))
			{
				text = "";
			}
			string value2 = context.Request.Form["txtTime"];
			if (string.IsNullOrEmpty(value2))
			{
			}
			string text2 = context.Request.Form["txtShenGouName"];
			if (string.IsNullOrEmpty(text2))
			{
				text2 = "";
			}
			string value3 = context.Request.Form["hdShenGouUserId"];
			if (string.IsNullOrEmpty(value3))
			{
			}
			string text3 = context.Request.Form["txtJiHua"];
			if (string.IsNullOrEmpty(text3))
			{
				text3 = "";
			}
			string text4 = context.Request.Form["txtCheckID"];
			if (string.IsNullOrEmpty(text4))
			{
				text4 = "";
			}
			string text5 = context.Request.Form["Text4"];
			if (string.IsNullOrEmpty(text5))
			{
				text5 = "";
			}
			try
			{
				string text6 = context.Request.QueryString["id"];
				if (text6.Equals("") || text6.ToLower().Equals("false"))
				{
					this.modelRepair = new OA.Model.OA_Goods_Repair();
					string autoNumber = OA.Common.GetRecordByPageOrder.GetAutoNumber("RE", "OA_Goods_Repair", "RepairNo");
					this.modelRepair.RepairNo = autoNumber;
					this.modelRepair.CreateUser = new Guid(this._ac.UserId);
				}
				else
				{
					this.modelRepair = this.bllRepair.GetModel(int.Parse(text6));
				}
				this.modelRepair.CreateTime = new DateTime?(DateTime.Now);
				this.modelRepair.UserName = text2;
				List<OA.Model.JC_Department> modelByUserId = this.bllDept.GetModelByUserId(new Guid(this._ac.UserId));
				if (modelByUserId != null && modelByUserId.Count > 0)
				{
					this.modelRepair.DeptID = new int?(modelByUserId[0].ID);
					this.modelRepair.DeptName = modelByUserId[0].DeptName;
				}
				this.modelRepair.RepairName = text;
				this.modelRepair.PlanTime = new DateTime?(DateTime.Parse(text3));
				this.modelRepair.RepairMarks = text5;
				this.modelRepair.Status = new int?(0);
				AdminHomePage.Receive receive = new JavaScriptSerializer().Deserialize(text4, typeof(AdminHomePage.Receive)) as AdminHomePage.Receive;
				this.modelRepair.CheckUser = new Guid(receive.UserId);
				this.modelRepair.IsCheck = false;
				bool flag = false;
				if (text6.Equals("") || text6.ToLower().Equals("false"))
				{
					int num = this.bllRepair.Add(this.modelRepair);
					if (num > 0)
					{
						flag = true;
						this.modelRepair.RepairID = num;
					}
				}
				else
				{
					flag = this.bllRepair.Update(this.modelRepair);
				}
				int num2 = 0;
				decimal num3 = 0m;
				if (flag)
				{
					if (this.bllrepairinfo.GetRecordCount("RepairNo='" + this.modelRepair.RepairNo + "'") > 0)
					{
						OA.Common.GetRecordByPageOrder.DeleteAll("Goods_RepairInfos", "RepairNo='" + this.modelRepair.RepairNo + "'");
					}
					string text7 = context.Request.Form["items"];
					for (int i = 0; i < text7.Split(new char[]
					{
						','
					}).Length; i++)
					{
						string text8 = text7.Split(new char[]
						{
							','
						})[i];
						if (!string.IsNullOrEmpty(text8) && text8.Contains('|'))
						{
							string text9 = text8.Split(new char[]
							{
								'|'
							})[0];
							string text10 = text8.Split(new char[]
							{
								'|'
							})[1];
							if (OA.Common.DataSecurity.IsNumber(text9) && OA.Common.DataSecurity.IsNumber(text10))
							{
								this.modelGoodsInfo = this.bllGoodsInfo.GetModel(int.Parse(text9));
								if (this.modelGoodsInfo != null)
								{
									this.modelrepairinfo = new OA.Model.OA_Goods_RepairInfos();
									this.modelrepairinfo.RepairNo = this.modelRepair.RepairNo;
									this.modelrepairinfo.GoodsID = new int?(this.modelGoodsInfo.GoodsID);
									this.modelrepairinfo.GoodsCount = new int?(int.Parse(text10));
									this.modelrepairinfo.GoodsPrice = this.modelGoodsInfo.GoodPrice;
									OA.Model.OA_Goods_RepairInfos oa_Goods_RepairInfos = this.modelrepairinfo;
									int? goodsCount = this.modelrepairinfo.GoodsCount;
									decimal? goodsPrice = this.modelrepairinfo.GoodsPrice;
									oa_Goods_RepairInfos.TotalPrice = ((goodsCount != null & goodsPrice != null) ? new decimal?(goodsCount.GetValueOrDefault() * goodsPrice.GetValueOrDefault()) : null);
									this.modelrepairinfo.CreateTime = new DateTime?(DateTime.Now);
									this.modelrepairinfo.CreateUser = new Guid(this._ac.UserId);
									if (this.bllrepairinfo.Add(this.modelrepairinfo) > 0)
									{
										num2 += this.modelrepairinfo.GoodsCount.Value;
										num3 += this.modelrepairinfo.TotalPrice.Value;
									}
								}
							}
						}
					}
				}
				this.modelRepair.TotalCount = new int?(num2);
				this.modelRepair.TotalPrice = new decimal?(num3);
				this.bllRepair.Update(this.modelRepair);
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

		// Token: 0x0600042C RID: 1068 RVA: 0x00050B44 File Offset: 0x0004ED44
		private void RepairCheck(HttpContext context)
		{
			AdminHomePage.OperateResult operateResult = new AdminHomePage.OperateResult();
			string text = "";
			try
			{
				if (!string.IsNullOrEmpty(context.Request.Form["val"]))
				{
					this._idlist = OA.Common.DataSecurity.FilterSqlKeyword(context.Request.Form["val"]);
					string remark = context.Request.Form["txtMarks"];
					string maintenanceName = context.Request.Form["txtMaintenanceName"];
					string maintenancePhone = context.Request.Form["txtMaintenancePhone"];
					string g = context.Request.Form["UserId"];
					string value = context.Request.Form["TypeId"];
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
							this.modelRepair = this.bllRepair.GetModel(int.Parse(text2));
							string text3 = context.Request.Form["action"];
							string a;
							if ((a = text3) != null)
							{
								if (!(a == "shenhe"))
								{
									if (a == "unshenhe")
									{
										this.modelRepair.IsCheck = false;
										this.modelRepair.Status = new int?(-1);
										this.modelRepair.CheckTime = new DateTime?(DateTime.Now);
										this.modelRepair.Remark = remark;
										this.modelRepair.CheckUser = new Guid(this._ac.UserId);
										this.bllRepair.Update(this.modelRepair);
										this.GoodsRepairCheck(context, this.modelRepair, false);
										text += "审核成功。<br />";
									}
								}
								else
								{
									this.modelRepair.IsCheck = true;
									this.modelRepair.Status = new int?(1);
									this.modelRepair.CheckTime = new DateTime?(DateTime.Now);
									this.modelRepair.Remark = remark;
									this.modelRepair.MaintenanceName = maintenanceName;
									this.modelRepair.MaintenancePhone = maintenancePhone;
									this.modelRepair.MaintenanceUserId = new Guid(g);
									this.modelRepair.CheckUser = new Guid(this._ac.UserId);
									if (!string.IsNullOrEmpty(value))
									{
										this.modelRepair.RepairTypeID = new int?(Convert.ToInt32(value));
									}
									this.bllRepair.Update(this.modelRepair);
									text += " 审核成功。<br />";
								}
							}
						}
					}
					operateResult.Result = text;
					operateResult.rType = "success";
				}
			}
			catch (Exception ex)
			{
				operateResult.rType = "error";
				operateResult.Result = "审核失败:" + ex.Message;
			}
			context.Response.Write(JsonConvert.SerializeObject(operateResult));
			context.Response.End();
		}

		// Token: 0x0600042D RID: 1069 RVA: 0x00050E88 File Offset: 0x0004F088
		private void GoodsRepairCheck(HttpContext context, OA.Model.OA_Goods_Repair model, bool check)
		{
			QySendMessageApi qySendMessageApi = new QySendMessageApi();
			string typeName = this.bllreptype.GetModel(model.RepairTypeID.Value).TypeName;
			YunEdu.Model.aspnet_Users model2 = this.bll_users.GetModel(model.CreateUser);
			if (model2 != null)
			{
				string str = DESEncrypt.Encrypt(this.bllmodule_m.GetList("ModuleUrl like '/m/oa/goods/goods_repair_list.html%'").Tables[0].Rows[0]["ModuleId"].ToString());
				QyNewsMessage qyNewsMessage = new QyNewsMessage();
				QyArticlesNews qyArticlesNews = new QyArticlesNews();
				if (!check)
				{
					qyArticlesNews.title = "您申请维修的" + typeName + "，管理员已经退回！";
				}
				else
				{
					qyArticlesNews.title = "您申请维修的" + typeName + "，管理员已经审核通过！";
				}
				qyArticlesNews.picurl = "http://" + context.Request.Url.Authority + "/m/images/repair.png";
				qyArticlesNews.url = context.Request.Url.Authority + "/m/oa/goods/goods_repair_list.html?category=oa&MenuId=" + str;
				qyNewsMessage.news.articles.Add(qyArticlesNews);
				qyNewsMessage.agentid = CommonApi.GetAgentId(AgentList.物品报修, "");
				qyNewsMessage.touser = model2.UserName;
				qyNewsMessage.toparty = null;
				qyNewsMessage.totag = null;
				qySendMessageApi.SendMessage(qyNewsMessage);
			}
			if (check && model.MaintenanceUserId != Guid.Empty)
			{
				YunEdu.Model.aspnet_Users model3 = this.bll_users.GetModel(model.MaintenanceUserId);
				string str2 = DESEncrypt.Encrypt(this.bllmodule_m.GetList("ModuleUrl like '/m/oa/goods/goods_repair_fixer.html%'").Tables[0].Rows[0]["ModuleId"].ToString());
				QyNewsMessage qyNewsMessage2 = new QyNewsMessage();
				QyArticlesNews qyArticlesNews2 = new QyArticlesNews();
				qyArticlesNews2.title = "有一个新的物品：" + typeName + "需要维修，请查看！";
				qyArticlesNews2.picurl = "http://" + context.Request.Url.Authority + "/m/images/repair.png";
				qyArticlesNews2.url = context.Request.Url.Authority + "/m/oa/goods/goods_repair_fixer.html?category=oa&MenuId=" + str2;
				qyNewsMessage2.news.articles.Add(qyArticlesNews2);
				qyNewsMessage2.agentid = CommonApi.GetAgentId(AgentList.物品报修, "");
				qyNewsMessage2.touser = model3.UserName;
				qyNewsMessage2.toparty = null;
				qyNewsMessage2.totag = null;
				qySendMessageApi.SendMessage(qyNewsMessage2);
			}
		}

		// Token: 0x1700003D RID: 61
		// (get) Token: 0x0600042E RID: 1070 RVA: 0x00051108 File Offset: 0x0004F308
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0400093B RID: 2363
		private OA.BLL.OA_Goods_GoodsInfo bllGoodsInfo = new OA.BLL.OA_Goods_GoodsInfo();

		// Token: 0x0400093C RID: 2364
		private OA.Model.OA_Goods_GoodsInfo modelGoodsInfo = new OA.Model.OA_Goods_GoodsInfo();

		// Token: 0x0400093D RID: 2365
		private OA.BLL.OA_Goods_Repair bllRepair = new OA.BLL.OA_Goods_Repair();

		// Token: 0x0400093E RID: 2366
		private OA.Model.OA_Goods_Repair modelRepair = new OA.Model.OA_Goods_Repair();

		// Token: 0x0400093F RID: 2367
		private OA.BLL.OA_Goods_RepairInfos bllrepairinfo = new OA.BLL.OA_Goods_RepairInfos();

		// Token: 0x04000940 RID: 2368
		private OA.Model.OA_Goods_RepairInfos modelrepairinfo = new OA.Model.OA_Goods_RepairInfos();

		// Token: 0x04000941 RID: 2369
		private OA.BLL.JC_Department bllDept = new OA.BLL.JC_Department();

		// Token: 0x04000942 RID: 2370
		private OA.BLL.OA_Goods_RepairType bllreptype = new OA.BLL.OA_Goods_RepairType();

		// Token: 0x04000943 RID: 2371
		private OA.Model.OA_Goods_RepairType modelreptype = new OA.Model.OA_Goods_RepairType();

		// Token: 0x04000944 RID: 2372
		private YunEdu.BLL.aspnet_Users bll_users = new YunEdu.BLL.aspnet_Users();

		// Token: 0x04000945 RID: 2373
		private YunEdu.BLL.aspnet_Modules_m bllmodule_m = new YunEdu.BLL.aspnet_Modules_m();

		// Token: 0x04000946 RID: 2374
		private string _type = "";

		// Token: 0x04000947 RID: 2375
		private string _page = "1";

		// Token: 0x04000948 RID: 2376
		private string _idlist = "";

		// Token: 0x04000949 RID: 2377
		private string _strWhere = "1=1";

		// Token: 0x0400094A RID: 2378
		private int _pageSize = 15;

		// Token: 0x0400094B RID: 2379
		private AdminCommonJC _ac = new AdminCommonJC();

		// Token: 0x0400094C RID: 2380
		private StringBuilder sb = new StringBuilder();

		// Token: 0x020000C0 RID: 192
		public class FinanceTravels
		{
			// Token: 0x1700003E RID: 62
			// (get) Token: 0x06000430 RID: 1072 RVA: 0x000511E2 File Offset: 0x0004F3E2
			// (set) Token: 0x06000431 RID: 1073 RVA: 0x000511EA File Offset: 0x0004F3EA
			public string Content { get; set; }

			// Token: 0x1700003F RID: 63
			// (get) Token: 0x06000432 RID: 1074 RVA: 0x000511F3 File Offset: 0x0004F3F3
			// (set) Token: 0x06000433 RID: 1075 RVA: 0x000511FB File Offset: 0x0004F3FB
			public int totalPages { get; set; }

			// Token: 0x17000040 RID: 64
			// (get) Token: 0x06000434 RID: 1076 RVA: 0x00051204 File Offset: 0x0004F404
			// (set) Token: 0x06000435 RID: 1077 RVA: 0x0005120C File Offset: 0x0004F40C
			public int totalCount { get; set; }
		}
	}
}
