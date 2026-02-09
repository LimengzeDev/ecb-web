using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using System.Web;
using Newtonsoft.Json;
using OA.BLL;
using OA.Common;
using OA.Common.DEncrypt;
using OA.Model;
using OA.Modules.Page;
using YunEdu.Authority;
using YunEdu.Common.DEncrypt;
using YunEdu.DBUtility;

namespace OA.Web.oa.Ajax
{
	// Token: 0x020000CB RID: 203
	public class GetOfficeOperation : IHttpHandler
	{
		// Token: 0x06000480 RID: 1152 RVA: 0x00058FC0 File Offset: 0x000571C0
		public void ProcessRequest(HttpContext context)
		{
			if (context.Request.QueryString["tp"] != null)
			{
				this._type = context.Request.QueryString["tp"];
			}
			string type;
			switch (type = this._type)
			{
			case "lablist":
				this.GetLabsList(context);
				return;
			case "workcheck":
				this.GetUserWorkCheck(context);
				return;
			case "workcheckmonthstatistics":
				this.GetUserWorkCheckMonthStatistics(context);
				return;
			case "tongjimonth":
				this.GetTongJiMonth(context);
				return;
			case "delop":
				this.Deletelabs(context);
				return;
			case "tongjilist":
				this.GetUserTongJiList(context);
				return;
			case "gongwen_liucheng_list":
				this.GetGongWenLiuChengList(context);
				return;
			case "delliucheng":
				this.Deleteliucheng(context);
				return;
			case "gongwen_liucheng_text":
				this.GetGongWenLiuChengText(context);
				return;
			case "gongwen_list":
				this.GetGongWenList(context);
				return;
			case "delgongwen":
				this.DeleteGongWen(context);
				return;
			case "gongwen_receive_list":
				this.GetGongWenRecevie(context);
				return;
			case "gongwen_read_list":
				this.GetGongWenRead(context);
				return;
			case "gongwen_check_list":
				this.GetGongWenCheck(context);
				return;
			case "gongwen_check":
				this.DoGongWenCheck(context);
				return;
			case "guidang":
				this.GuiDang(context);
				return;
			case "gongwen_guidang_list":
				this.GetGongWenGuiDang(context);
				return;
			case "gongwen_receipt":
				this.GetGongWenReceipt(context);
				return;
			case "gongwen_guidang_xiafa":
				this.GongWenXiafa(context);
				return;
			case "tuidang":
				this.TuiDang(context);
				break;

				return;
			}
		}

		// Token: 0x06000481 RID: 1153 RVA: 0x0005922C File Offset: 0x0005742C
		private void GetLabsList(HttpContext context)
		{
			string text = context.Request.QueryString["curMenuId"];
			if (context.Request.QueryString["page"] != null)
			{
				this._page = context.Request.QueryString["page"].ToString();
			}
			if (!string.IsNullOrEmpty(context.Request.Form["dorpShowSize"]))
			{
				int.TryParse(context.Request.Form["dorpShowSize"], out this._pageSize);
			}
			this._orderCondition = "LabID desc";
			this.LabsListGetStrWhere(context);
			string strWhere = this._strWhere + "and ( AreaPath Like '" + this._ac.modelAreaUser.ColumnPath + "%')";
			AdminHomePage.ModelList modelList = new AdminHomePage.ModelList();
			this.sb = new StringBuilder();
			foreach (object obj in GetRecordByPageOrder.GetListByPage("OA_Labs", this._pageSize, int.Parse(this._page), "*", strWhere, this._orderCondition).Tables[0].Rows)
			{
				DataRow dataRow = (DataRow)obj;
				try
				{
					this.sb.Append("<tr>");
					this.sb.Append("<td><input name=\"chkItem1\" type=\"checkbox\" class=\"checkboxes\" value=\"" + dataRow["LabID"].ToString() + "\" /></td>");
					this.sb.Append("<td>" + dataRow["LabNo"].ToString() + "</td>");
					this.sb.Append("<td>" + dataRow["LabName"].ToString() + "</td>");
					this.sb.Append("<td>" + dataRow["ManagerName"].ToString() + "</td>");
					this.sb.Append("<td>" + dataRow["Accommodate"].ToString() + "</td>");
					switch (Convert.ToInt32(dataRow["LabStatus"].ToString()))
					{
					case 0:
						this.sb.Append("<td>未启用</td>");
						break;
					case 1:
						this.sb.Append("<td>正常</td>");
						break;
					case 2:
						this.sb.Append("<td>使用中</td>");
						break;
					case 3:
						this.sb.Append("<td>维修中</td>");
						break;
					default:
						this.sb.Append("<td></td>");
						break;
					}
					this.sb.Append(string.Concat(new string[]
					{
						"<td><a href=/oa/Admin/office/Office_Labs_cu.aspx?ctlId=btnEdit&MenuId=",
						text,
						"&lid=",
						dataRow["LabID"].ToString(),
						">修改</a>"
					}));
					this.sb.Append(" | <a href=\"javascript:delbyid(" + dataRow["LabID"].ToString() + ");\">删除</a></td>");
					this.sb.Append("</tr>");
				}
				catch (Exception)
				{
				}
			}
			context.Response.Clear();
			modelList.Content = this.sb.ToString();
			modelList.totalCount = GetRecordByPageOrder.GetCount("OA_Labs", strWhere);
			modelList.totalPages = (modelList.totalCount + this._pageSize - 1) / this._pageSize;
			if (modelList.totalPages == 0)
			{
				modelList.Content = "<tr><td colspan=\"7\">暂无数据</td></tr>";
				modelList.totalCount = 0;
				modelList.totalPages = 1;
			}
			context.Response.Write(JsonConvert.SerializeObject(modelList));
			context.Response.End();
		}

		// Token: 0x06000482 RID: 1154 RVA: 0x00059640 File Offset: 0x00057840
		private void LabsListGetStrWhere(HttpContext context)
		{
			string a;
			if (!string.IsNullOrEmpty(context.Request.Form["dropState"]) && (a = context.Request.Form["dropState"]) != null)
			{
				if (!(a == "0"))
				{
					if (!(a == "1"))
					{
						if (!(a == "2"))
						{
							if (a == "3")
							{
								this._strWhere += " and LabStatus=3";
							}
						}
						else
						{
							this._strWhere += " and LabStatus=2";
						}
					}
					else
					{
						this._strWhere += " and LabStatus=1 ";
					}
				}
				else
				{
					this._strWhere += " and LabStatus=0 ";
				}
			}
			if (!string.IsNullOrEmpty(context.Request.Form["dropType"]))
			{
				string str = StringPlus.SQLSafe(context.Request.Form["inputName"].Trim());
				string a2;
				if ((a2 = context.Request.Form["droptype"]) != null)
				{
					if (a2 == "1")
					{
						this._strWhere = this._strWhere + " and LabNo like '%" + str + "%'";
						return;
					}
					if (!(a2 == "2"))
					{
						return;
					}
					this._strWhere = this._strWhere + " and LabName like '%" + str + "%'";
				}
			}
		}

		// Token: 0x06000483 RID: 1155 RVA: 0x000597C8 File Offset: 0x000579C8
		private void Deletelabs(HttpContext context)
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
							this.modellabs = this.blllabs.GetModel(int.Parse(text2));
							if (this.modellabs != null)
							{
								this.blllabs.Delete(this.modellabs.LabID);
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

		// Token: 0x06000484 RID: 1156 RVA: 0x00059988 File Offset: 0x00057B88
		private void GetUserWorkCheck(HttpContext context)
		{
			this.sb = new StringBuilder();
			string text = context.Request.Form["star"];
			string text2 = context.Request.Form["end"];
			if (!string.IsNullOrEmpty(text) || !string.IsNullOrEmpty(text2))
			{
				this.sb.Append("[");
				DataSet list = this.bllsheet.GetList(0, string.Concat(new string[]
				{
					"KaoQingTime BETWEEN '",
					text,
					"' AND '",
					text2,
					"' AND UserID='",
					this._ac.UserId,
					"'"
				}), "KaoQingTime asc");
				foreach (object obj in list.Tables[0].Rows)
				{
					DataRow dataRow = (DataRow)obj;
					string arg = "";
					DateTime dateTime = DateTime.Parse(dataRow["KaoQingTime"].ToString());
					string a;
					if ((a = dataRow["Type"].ToString()) == null)
					{
						goto IL_17D;
					}
					string arg2;
					if (!(a == "1"))
					{
						if (!(a == "2"))
						{
							goto IL_17D;
						}
						arg2 = "下班时间：" + dateTime.ToString("HH:mm");
						arg = "#ff3300";
					}
					else
					{
						arg2 = "上班时间：" + dateTime.ToString("HH:mm");
						arg = "#3a87ad";
					}
					IL_183:
					this.sb.Append("{");
					this.sb.AppendFormat("title:'{0}',start:'{1}',color:'{2}'", arg2, dateTime.ToShortDateString(), arg);
					this.sb.Append("},");
					continue;
					IL_17D:
					arg2 = "";
					goto IL_183;
				}
				if (this.sb.Length > 0)
				{
					this.sb = this.sb.Remove(this.sb.Length - 1, 1);
				}
				this.sb.Append("]");
			}
			context.Response.Write(this.sb.ToString());
			context.Response.End();
		}

		// Token: 0x06000485 RID: 1157 RVA: 0x00059BE8 File Offset: 0x00057DE8
		private void GetUserWorkCheckMonthStatistics(HttpContext context)
		{
			this.sb = new StringBuilder();
			string text = DataSecurity.FilterSqlKeyword(context.Request.Form["star"]);
			string text2 = DataSecurity.FilterSqlKeyword(context.Request.Form["end"]);
			if (!string.IsNullOrEmpty(text) || !string.IsNullOrEmpty(text2))
			{
				this._strWhere = string.Concat(new string[]
				{
					"KaoQingTime BETWEEN '",
					text,
					"' AND '",
					text2,
					"' AND UserID='",
					this._ac.UserId,
					"'"
				});
				DataSet list = this.bllsheet.GetList(0, this._strWhere, "KaoQingTime asc");
				double totalDays = DateTime.Parse(text2).Subtract(DateTime.Parse(text)).TotalDays;
				int recordCount = this.bllsheet.GetRecordCount(this._strWhere + " and Type=1");
				int num = 0;
				int num2 = 0;
				int num3 = Convert.ToInt32(totalDays) - recordCount;
				foreach (object obj in list.Tables[0].Rows)
				{
					DataRow dataRow = (DataRow)obj;
					DateTime value = DateTime.Parse(dataRow["KaoQingTime"].ToString());
					DateTime dateTime = new DateTime(value.Year, value.Month, value.Day, int.Parse(dataRow["WorkBeginTime"].ToString().Split(new char[]
					{
						':'
					})[0].ToString()), int.Parse(dataRow["WorkBeginTime"].ToString().Split(new char[]
					{
						':'
					})[1].ToString()), 0);
					DateTime dateTime2 = new DateTime(value.Year, value.Month, value.Day, int.Parse(dataRow["WorkEndTime"].ToString().Split(new char[]
					{
						':'
					})[0].ToString()), int.Parse(dataRow["WorkEndTime"].ToString().Split(new char[]
					{
						':'
					})[1].ToString()), 0);
					double totalSeconds = dateTime.Subtract(value).TotalSeconds;
					double totalSeconds2 = dateTime2.Subtract(value).TotalSeconds;
					if (totalSeconds < 0.0)
					{
						num++;
					}
					if (totalSeconds2 > 0.0)
					{
						num2++;
					}
				}
				this.sb.Append("{");
				this.sb.AppendFormat("\"chuqing\":\"{0}\",\"chidao\":\"{1}\",\"zaotui\":\"{2}\",\"queka\":\"{3}\"", new object[]
				{
					recordCount,
					num,
					num2,
					num3
				});
				this.sb.Append("}");
			}
			context.Response.Write(this.sb.ToString());
			context.Response.End();
		}

		// Token: 0x06000486 RID: 1158 RVA: 0x00059F5C File Offset: 0x0005815C
		private void GetTongJiMonth(HttpContext context)
		{
			string text = context.Request.Form["year"];
			string text2 = context.Request.Form["month"];
			double num = 0.0;
			int num2 = 0;
			int num3 = 0;
			int num4 = 0;
			if (text != "0" && text2 != "0")
			{
				DateTime someday = new DateTime(int.Parse(text), int.Parse(text2), 1);
				DateTime firstDayOfMonth = TimeParse.GetFirstDayOfMonth(someday);
				DateTime lastDayOfMonth = TimeParse.GetLastDayOfMonth(someday);
				num = lastDayOfMonth.Subtract(firstDayOfMonth).TotalDays;
				num4 = this.bllsheet.GetListByGroup(0, string.Concat(new string[]
				{
					"KaoQingTime between '",
					firstDayOfMonth.ToShortDateString(),
					" 00:00:00' and '",
					lastDayOfMonth.ToShortDateString(),
					" 23:59:59' "
				}), "UserID").Tables[0].Rows.Count;
				DataSet chiDaoZaoTui = this.bllsheet.GetChiDaoZaoTui(firstDayOfMonth, lastDayOfMonth);
				num2 = int.Parse(chiDaoZaoTui.Tables[0].Rows[0][0].ToString());
				num3 = int.Parse(chiDaoZaoTui.Tables[0].Rows[0][1].ToString());
			}
			this.sb.Append("{");
			this.sb.AppendFormat("\"chuqing\":\"{0}\",\"chidao\":\"{1}\",\"zaotui\":\"{2}\",\"queka\":\"{3}\"", new object[]
			{
				num,
				num2,
				num3,
				num4
			});
			this.sb.Append("}");
			context.Response.Write(this.sb.ToString());
			context.Response.End();
		}

		// Token: 0x06000487 RID: 1159 RVA: 0x0005A154 File Offset: 0x00058354
		private void GetUserTongJiList(HttpContext context)
		{
			if (context.Request.QueryString["page"] != null)
			{
				this._page = context.Request.QueryString["page"].ToString();
			}
			this.sb = new StringBuilder();
			AdminHomePage.ModelList modelList = new AdminHomePage.ModelList();
			int num = 0;
			int num2 = 0;
			int num3 = 0;
			int num4 = 0;
			foreach (object obj in GetRecordByPageOrder.GetListOfCommon("aspnet_Users", this._pageSize, int.Parse(this._page), "*", this._strWhere, "LastActivityDate desc").Tables[0].Rows)
			{
				DataRow dataRow = (DataRow)obj;
				try
				{
					string cname = this.blluser.GetCName(new Guid(dataRow["UserId"].ToString()));
					this.sb.Append("<tr>");
					this.sb.Append("<td>" + dataRow["UserName"].ToString() + "</td>");
					this.sb.Append("<td>" + cname + "</td>");
					this.sb.Append("<td>" + num + "</td>");
					this.sb.Append("<td>" + num2 + "</td>");
					this.sb.Append("<td>" + num3 + "</td>");
					this.sb.Append("<td>" + num4 + "</td>");
					this.sb.Append("</tr>");
				}
				catch (Exception)
				{
				}
			}
			context.Response.Clear();
			modelList.Content = this.sb.ToString();
			modelList.totalCount = GetRecordByPageOrder.GetCount("aspnet_Users", this._strWhere, DbHelperSQL.CommonConnection[0]);
			modelList.totalPages = (modelList.totalCount + this._pageSize - 1) / this._pageSize;
			if (modelList.totalPages == 0)
			{
				modelList.Content = "<tr><td colspan=\"10\">暂无数据</td></tr>";
				modelList.totalCount = 0;
				modelList.totalPages = 1;
			}
			context.Response.Write(JsonConvert.SerializeObject(modelList));
			context.Response.End();
		}

		// Token: 0x06000488 RID: 1160 RVA: 0x0005A408 File Offset: 0x00058608
		private void GetGongWenLiuChengList(HttpContext context)
		{
			string menuId = context.Request.QueryString["curMenuId"];
			if (context.Request.QueryString["page"] != null)
			{
				this._page = context.Request.QueryString["page"].ToString();
			}
			if (!string.IsNullOrEmpty(context.Request.Form["dorpShowSize"]))
			{
				int.TryParse(context.Request.Form["dorpShowSize"], out this._pageSize);
			}
			this.GetStrWhereLiuCheng(context);
			this._strWhere = this._strWhere + "and IsDelete=0 and ParentID=0 and CreateUser='" + this._ac.UserId + "'";
			this._orderCondition = "SortID asc,CreateTime asc";
			AdminHomePage.ModelList modelList = new AdminHomePage.ModelList();
			StringBuilder stringBuilder = new StringBuilder();
			foreach (object obj in GetRecordByPageOrder.GetListByPage("OA_LiuCheng", this._pageSize, int.Parse(this._page), "*", this._strWhere, this._orderCondition).Tables[0].Rows)
			{
				DataRow dataRow = (DataRow)obj;
				try
				{
					stringBuilder.Append(this.BindStr(dataRow, menuId));
					string strWhere = "IsDelete=0 and ParentID=" + dataRow["LiuChengID"].ToString();
					foreach (object obj2 in this.bllliucheng.GetList(0, strWhere, this._orderCondition).Tables[0].Rows)
					{
						DataRow item = (DataRow)obj2;
						stringBuilder.Append(this.BindStr(item, menuId));
					}
				}
				catch (Exception)
				{
				}
			}
			context.Response.Clear();
			modelList.Content = stringBuilder.ToString();
			modelList.totalCount = GetRecordByPageOrder.GetCount("OA_LiuCheng", this._strWhere);
			modelList.totalPages = (modelList.totalCount + this._pageSize - 1) / this._pageSize;
			if (modelList.totalPages == 0)
			{
				modelList.Content = "<tr><td colspan=\"9\">暂无数据</td></tr>";
				modelList.totalCount = 0;
				modelList.totalPages = 1;
			}
			context.Response.Write(JsonConvert.SerializeObject(modelList));
			context.Response.End();
		}

		// Token: 0x06000489 RID: 1161 RVA: 0x0005A6A4 File Offset: 0x000588A4
		private void GetStrWhereLiuCheng(HttpContext context)
		{
			string text = context.Request.Form["dropState"];
			string a;
			if (!string.IsNullOrEmpty(context.Request.Form["dropState"]) && context.Request.Form["dropState"] != "0" && (a = context.Request.Form["dropState"]) != null)
			{
				if (!(a == "1"))
				{
					if (a == "2")
					{
						this._strWhere += " and IsOverNode=0 ";
					}
				}
				else
				{
					this._strWhere += " and IsOverNode=1 ";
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
					this._strWhere = this._strWhere + " and LiuChengName like '%" + str + "%'";
				}
			}
		}

		// Token: 0x0600048A RID: 1162 RVA: 0x0005A810 File Offset: 0x00058A10
		private string BindStr(DataRow item, string menuId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("<tr>");
			stringBuilder.Append("<td><input name=\"chkItem1\" type=\"checkbox\" class=\"checkboxes\" value=\"" + item["LiuChengID"].ToString() + "\" /></td>");
			if (item["ParentID"].ToString() == "0")
			{
				stringBuilder.Append("<td>" + item["LiuChengName"].ToString() + "</td>");
				stringBuilder.Append("<td>" + this.bllliucheng.GetRecordCount("ParentID=" + item["LiuChengID"].ToString()) + "</td>");
			}
			else
			{
				stringBuilder.Append("<td>|&#8211; " + item["LiuChengName"].ToString() + "</td>");
				stringBuilder.Append("<td>-</td>");
			}
			if (this.bllliucheng.GetUseCount(item["LiuChengID"].ToString()).Equals(0))
			{
				stringBuilder.Append("<td>-</td>");
			}
			else
			{
				stringBuilder.Append("<td>" + this.bllliucheng.GetUseCount(item["LiuChengID"].ToString()) + "</td>");
			}
			stringBuilder.Append("<td><img src=\"" + StringPlus.GetCheckOrUnCheckImage(item["IsRequired"].ToString()) + "\" style=\"border-width:0px;\"></td>");
			stringBuilder.Append("<td><img src=\"" + StringPlus.GetCheckOrUnCheckImage(item["IsOverNode"].ToString()) + "\" style=\"border-width:0px;\"></td>");
			stringBuilder.Append("<td>" + item["SortID"].ToString() + "</td>");
			stringBuilder.Append("<td>" + this.bllliucheng.GetLiuChengType(item["LiuChengType"].ToString()) + "</td>");
			stringBuilder.Append(string.Concat(new string[]
			{
				"<td><a href=\"Office_GongWen_LiuCheng_cu.aspx?t=",
				YunEdu.Common.DEncrypt.DESEncrypt.Decrypt(menuId),
				"&ctlId=btnEdit&MenuId=",
				menuId,
				"&id=",
				item["LiuChengID"].ToString(),
				"\"><i class=\"fa fa-pencil\"></i> 修改</a> "
			}));
			if (item["ParentID"].ToString().ToLower().Equals("0") && this.bllliucheng.GetUseCount(item["LiuChengID"].ToString()).Equals(0))
			{
				stringBuilder.Append(" |<a href=\"javascript:delbyid('" + item["LiuChengID"].ToString() + "');\"> 删除 </a></td>");
			}
			stringBuilder.Append("</tr>");
			return stringBuilder.ToString();
		}

		// Token: 0x0600048B RID: 1163 RVA: 0x0005AAF8 File Offset: 0x00058CF8
		private void Deleteliucheng(HttpContext context)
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
							this.modelliucheng = this.bllliucheng.GetModel(int.Parse(text2));
							if (this.modelliucheng != null)
							{
								foreach (object obj in this.bllliucheng.GetList("ParentID=" + this.modelliucheng.LiuChengID).Tables[0].Rows)
								{
									DataRow dataRow = (DataRow)obj;
									int liuChengID = int.Parse(dataRow["LiuChengID"].ToString());
									this.bllliucheng.Delete(liuChengID);
								}
								this.bllliucheng.Delete(this.modelliucheng.LiuChengID);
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

		// Token: 0x0600048C RID: 1164 RVA: 0x0005AD6C File Offset: 0x00058F6C
		private void GetGongWenLiuChengText(HttpContext context)
		{
			this.sb = new StringBuilder();
			string text = context.Request.Form["lcid"];
			if (!string.IsNullOrEmpty(text))
			{
				this.modelliucheng = this.bllliucheng.GetModel(int.Parse(text));
				DataSet list = this.bllliucheng.GetList(0, "ParentID=" + text, "SortID asc");
				foreach (object obj in list.Tables[0].Rows)
				{
					DataRow dataRow = (DataRow)obj;
					this.sb.Append("→ " + dataRow["LiuChengName"].ToString());
					this.sb.Append(" 【审核人：" + dataRow["UserNames"].ToString() + "】");
					this.sb.Append(" 【审核方式：" + this.bllliucheng.GetLiuChengType(dataRow["LiuChengType"].ToString()) + "】");
					if (dataRow["IsOverNode"].ToString().ToLower().Equals("true"))
					{
						this.sb.Append("<font color=red>【结束】</font>");
					}
					this.sb.Append("<br />");
				}
			}
			context.Response.Write(this.sb.ToString());
			context.Response.End();
		}

		// Token: 0x0600048D RID: 1165 RVA: 0x0005AF20 File Offset: 0x00059120
		private void GetGongWenList(HttpContext context)
		{
			string text = context.Request.QueryString["curMenuId"];
			if (context.Request.QueryString["page"] != null)
			{
				this._page = context.Request.QueryString["page"].ToString();
			}
			if (!string.IsNullOrEmpty(context.Request.Form["dorpShowSize"]))
			{
				int.TryParse(context.Request.Form["dorpShowSize"], out this._pageSize);
			}
			this.GetStrWhere2(context);
			this._orderCondition = "GongWenID desc";
			string strWhere = this._strWhere;
			this._strWhere = string.Concat(new string[]
			{
				strWhere,
				"and SendUserID='",
				this._ac.UserId,
				"'and AreaPath Like '",
				this._ac.modelAreaUser.ColumnPath,
				"%' and IsOver=0"
			});
			AdminHomePage.ModelList modelList = new AdminHomePage.ModelList();
			this.sb = new StringBuilder();
			foreach (object obj in GetRecordByPageOrder.GetListByPage("OA_GongWen", this._pageSize, int.Parse(this._page), "*", this._strWhere, this._orderCondition).Tables[0].Rows)
			{
				DataRow dataRow = (DataRow)obj;
				try
				{
					this.sb.Append("<tr>");
					this.sb.Append("<td><input name=\"chkItem1\" type=\"checkbox\" class=\"checkboxes\" value=\"" + dataRow["GongWenID"].ToString() + "\" /></td>");
					this.sb.Append("<td>" + dataRow["GongWenNO"].ToString() + "</td>");
					string str = string.Empty;
					if (this.bllcheck.GetRecordCount("GongWenID=" + dataRow["GongWenID"].ToString() + " and IsCheck=1 and IsPassed=0") > 0)
					{
						str = "<font color=red>" + dataRow["GongWenTitle"].ToString() + "</font>";
					}
					else
					{
						str = dataRow["GongWenTitle"].ToString();
					}
					this.sb.Append("<td>" + str + "</td>");
					this.sb.Append("<td>" + this.bllgongwen.GetGongWenLiuCheng(dataRow["GongWenID"].ToString()) + "</td>");
					this.sb.Append("<td>" + this.bllgongwen.GetGongWenLiuChengDetail(dataRow["GongWenID"].ToString()) + "</td>");
					this.sb.Append("<td>" + dataRow["SendTime"].ToString() + "</td>");
					if (dataRow["GongWenStatus"].ToString() == "3")
					{
						this.sb.Append("<td>" + this.bllcheck.GetRecordCount("GongWenID=" + dataRow["GongWenID"].ToString() + " and IsPassed=1") + "</td>");
					}
					else
					{
						this.sb.Append("<td>" + this.bllcheck.GetRecordCount("GongWenID=" + dataRow["GongWenID"].ToString()) + "</td>");
					}
					this.sb.Append("<td><img src=\"" + StringPlus.GetCheckOrUnCheckImage(dataRow["CanForward"].ToString()) + "\" style=\"border-width:0px;\"></td>");
					this.sb.Append("<td>" + this.bllgongwen.GetReceipt(dataRow["GongWenID"].ToString()) + "</td>");
					this.sb.Append("<td>" + this.bllgongwen.GetStatus(dataRow["GongWenStatus"].ToString(), true) + "</td>");
					this.sb.Append("<td>");
					this.sb.Append(string.Concat(new string[]
					{
						"<a href=\"Office_GongWen_Look.aspx?t=",
						YunEdu.Common.DEncrypt.DESEncrypt.Decrypt(text),
						"&ctlId=btnDetail&id=",
						dataRow["GongWenID"].ToString(),
						"&MenuId=",
						text,
						"\">查看</a>"
					}));
					if ((dataRow["GongWenStatus"].ToString().Equals("2") || dataRow["GongWenStatus"].ToString() == "3") && dataRow["IsOver"].ToString().ToLower() == "false")
					{
						if (dataRow["GongWenStatus"].ToString() == "2")
						{
							this.sb.Append("  |  <a href=\"#\" onclick=\"send('" + dataRow["GongWenID"].ToString() + "')\">下发</a>");
						}
						this.sb.Append("  |  <a href=\"javascript:guidang('" + dataRow["GongWenID"].ToString() + "');\">归档</a>");
					}
					if (this.bllcheck.GetRecordCount("GongWenID=" + dataRow["GongWenID"].ToString()) == 0)
					{
						this.sb.Append("  |  <a href=\"javascript:delbyid('" + dataRow["GongWenID"].ToString() + "');\">删除</a>");
					}
					this.sb.Append("</td>");
					this.sb.Append("</tr>");
				}
				catch (Exception)
				{
				}
			}
			context.Response.Clear();
			modelList.Content = this.sb.ToString();
			modelList.totalCount = GetRecordByPageOrder.GetCount("OA_GongWen", this._strWhere);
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

		// Token: 0x0600048E RID: 1166 RVA: 0x0005B5F8 File Offset: 0x000597F8
		private void GetStrWhere2(HttpContext context)
		{
			if (!string.IsNullOrEmpty(context.Request.Form["dropState"]))
			{
				this._strWhere = this._strWhere + " and GongWenStatus=" + context.Request.Form["dropState"];
			}
			if (!string.IsNullOrEmpty(context.Request.Form["dropType"]) && context.Request.Form["dropType"] != "0")
			{
				string str = StringPlus.SQLSafe(context.Request.Form["inputName"].Trim());
				string a;
				if ((a = context.Request.Form["droptype"]) != null && a == "1")
				{
					this._strWhere = this._strWhere + " and GongWenTitle like '%" + str + "%'";
				}
			}
			if (!string.IsNullOrEmpty(context.Request.Form["txtBegin"]))
			{
				DateTime minValue = DateTime.MinValue;
				if (DateTime.TryParse(context.Request.Form["txtBegin"], out minValue))
				{
					this._strWhere = this._strWhere + " and SendTime>=Convert(DateTime,'" + minValue.ToString() + "',120) ";
				}
			}
			if (!string.IsNullOrEmpty(context.Request.Form["txtEnd"]))
			{
				DateTime minValue2 = DateTime.MinValue;
				if (DateTime.TryParse(context.Request.Form["txtEnd"], out minValue2))
				{
					this._strWhere = this._strWhere + " and SendTime<=Convert(DateTime,'" + minValue2.ToString() + "',120) ";
				}
			}
		}

		// Token: 0x0600048F RID: 1167 RVA: 0x0005B7C0 File Offset: 0x000599C0
		private void DeleteGongWen(HttpContext context)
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
							this.modelgongwen = this.bllgongwen.GetModel(int.Parse(text2));
							if (this.modelgongwen != null)
							{
								this.bllgongwen.Delete(this.modelgongwen.GongWenID);
								string[] array = this.modelgongwen.ReceiveUsers.Split(new char[]
								{
									','
								}, StringSplitOptions.RemoveEmptyEntries);
								for (int j = 0; j < array.Length; j++)
								{
									this.bllmessage.DeleteMessage(CodeTable.MessageType.gong_wen, this.modelgongwen.GongWenID.ToString(), new Guid(array[j]));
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

		// Token: 0x06000490 RID: 1168 RVA: 0x0005B9EC File Offset: 0x00059BEC
		private void GuiDang(HttpContext context)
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
							this.modelgongwen = this.bllgongwen.GetModel(int.Parse(text2));
							if (this.modelgongwen != null)
							{
								this.modelgongwen.IsOver = true;
								this.bllgongwen.Update(this.modelgongwen);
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

		// Token: 0x06000491 RID: 1169 RVA: 0x0005BBB8 File Offset: 0x00059DB8
		private void TuiDang(HttpContext context)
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
							this.modelgongwen = this.bllgongwen.GetModel(int.Parse(text2));
							if (this.modelgongwen != null)
							{
								this.modelgongwen.IsOver = false;
								this.bllgongwen.Update(this.modelgongwen);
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
				operateResult.Result = "退档失败:" + ex.Message;
			}
			context.Response.Write(JsonConvert.SerializeObject(operateResult));
			context.Response.End();
		}

		// Token: 0x06000492 RID: 1170 RVA: 0x0005BD84 File Offset: 0x00059F84
		private void GetGongWenRecevie(HttpContext context)
		{
			string text = context.Request.QueryString["curMenuId"];
			if (context.Request.QueryString["page"] != null)
			{
				this._page = context.Request.QueryString["page"].ToString();
			}
			if (!string.IsNullOrEmpty(context.Request.Form["dorpShowSize"]))
			{
				int.TryParse(context.Request.Form["dorpShowSize"], out this._pageSize);
			}
			this.GetStrWhere3(context);
			this._orderCondition = "a.GongWenID desc";
			string strWhere = this._strWhere;
			this._strWhere = string.Concat(new string[]
			{
				strWhere,
				"and ((a.LiuChengID > 0 and a.NowNode in (SELECT LiuChengID FROM OA_LiuCheng WHERE CheckUsers LIKE '%",
				this._ac.UserId,
				"%')) or (a.ReceiveUsers LIKE '%",
				this._ac.UserId,
				"%') or (b.CheckUser='",
				this._ac.UserId,
				"')) "
			});
			AdminHomePage.ModelList modelList = new AdminHomePage.ModelList();
			this.sb = new StringBuilder();
			foreach (object obj in GetRecordByPageOrder.GetListByPage("OA_GongWen a left join OA_GongWen_Check b on a.GongWenID=b.GongWenID and b.CheckUser='" + this._ac.UserId + "'", this._pageSize, int.Parse(this._page), "a.*,b.CheckID", this._strWhere, this._orderCondition).Tables[0].Rows)
			{
				DataRow dataRow = (DataRow)obj;
				try
				{
					string text2 = (dataRow["CheckID"] == null) ? "" : dataRow["CheckID"].ToString();
					string str = "-";
					string cname = new OA.BLL.aspnet_Users().GetCName(new Guid(dataRow["SendUserID"].ToString()));
					OA.BLL.JC_Department jc_Department = new OA.BLL.JC_Department();
					List<OA.Model.JC_Department> modelByUserId = jc_Department.GetModelByUserId(new Guid(dataRow["SendUserID"].ToString()));
					if (modelByUserId != null)
					{
						str = modelByUserId[0].DeptName;
					}
					this.sb.Append("<tr>");
					this.sb.Append("<td><input name=\"chkItem1\" type=\"checkbox\" class=\"checkboxes\" value=\"" + dataRow["GongWenID"].ToString() + "\" /></td>");
					this.sb.Append("<td>" + dataRow["GongWenNO"].ToString() + "</td>");
					this.sb.Append("<td>" + dataRow["GongWenDept"].ToString() + "</td>");
					string str2 = string.Empty;
					OA.Model.OA_GongWen_Check model = this.bllcheck.GetModel(int.Parse(dataRow["GongWenID"].ToString()), new Guid(this._ac.UserId), text2);
					if (model != null && model.IsCheck && !model.IsPassed)
					{
						str2 = "<font color=red>" + dataRow["GongWenTitle"].ToString() + "</font>";
					}
					else
					{
						str2 = dataRow["GongWenTitle"].ToString();
					}
					this.sb.Append("<td>" + str2 + ((dataRow["IsReceipt"].ToString().ToLower() == "true") ? "(<font color=red>需要回执</font>)" : "") + "</td>");
					this.sb.Append("<td>" + cname + "</td>");
					this.sb.Append("<td>" + str + "</td>");
					this.sb.Append("<td>" + dataRow["UpdateTime"].ToString() + "</td>");
					this.sb.Append("<td>" + this.bllgongwen.GetStatusOfMine(dataRow["GongWenID"].ToString(), this._ac.UserId, text2) + "</td>");
					this.sb.Append("<td>");
					this.sb.Append(string.Concat(new string[]
					{
						"<a href=\"Office_GongWen_Look.aspx?t=",
						YunEdu.Common.DEncrypt.DESEncrypt.Decrypt(text),
						"&CtlId=btnLook&id=",
						dataRow["GongWenID"].ToString(),
						"&CheckID=",
						text2,
						"&MenuId=",
						text,
						"\">查看</a>"
					}));
					this.sb.Append("</td>");
					this.sb.Append("</tr>");
				}
				catch (Exception)
				{
				}
			}
			context.Response.Clear();
			modelList.Content = this.sb.ToString();
			modelList.totalCount = GetRecordByPageOrder.GetCount("OA_GongWen a left join OA_GongWen_Check b on a.GongWenID=b.GongWenID", this._strWhere);
			modelList.totalPages = (modelList.totalCount + this._pageSize - 1) / this._pageSize;
			if (modelList.totalPages == 0)
			{
				modelList.Content = "<tr><td colspan=\"9\">暂无数据</td></tr>";
				modelList.totalCount = 0;
				modelList.totalPages = 1;
			}
			context.Response.Write(JsonConvert.SerializeObject(modelList));
			context.Response.End();
		}

		// Token: 0x06000493 RID: 1171 RVA: 0x0005C334 File Offset: 0x0005A534
		private void GetStrWhere3(HttpContext context)
		{
			if (!string.IsNullOrEmpty(context.Request.Form["inputName"]))
			{
				string text = StringPlus.SQLSafe(context.Request.Form["inputName"].Trim());
				string a;
				if ((a = context.Request.Form["droptype"]) != null)
				{
					if (a == "1")
					{
						this._strWhere = this._strWhere + " and a.GongWenTitle like '%" + text + "%' ";
						return;
					}
					if (!(a == "0"))
					{
						return;
					}
					string strWhere = this._strWhere;
					this._strWhere = string.Concat(new string[]
					{
						strWhere,
						" and (a.GongWenTitle like '",
						text,
						"%' or a.GongWenDept like '",
						text,
						"%' or a.GongWenNO like '",
						text,
						"%')"
					});
				}
			}
		}

		// Token: 0x06000494 RID: 1172 RVA: 0x0005C420 File Offset: 0x0005A620
		private void GetGongWenRead(HttpContext context)
		{
			string text = "0";
			if (context.Request.QueryString["page"] != null)
			{
				this._page = context.Request.QueryString["page"].ToString();
			}
			if (!string.IsNullOrEmpty(context.Request.Form["dorpShowSize"]))
			{
				int.TryParse(context.Request.Form["dorpShowSize"], out this._pageSize);
			}
			if (!string.IsNullOrEmpty(context.Request.QueryString["gongwenId"]))
			{
				text = context.Request.QueryString["gongwenId"];
			}
			this._strWhere = "GongWenID=" + text;
			AdminHomePage.ModelList modelList = new AdminHomePage.ModelList();
			this.sb = new StringBuilder();
			this.modelgongwen = this.bllgongwen.GetModel(int.Parse(text));
			string text2 = string.Empty;
			string a;
			if (!string.IsNullOrEmpty(context.Request.QueryString["sortfiled"]) && (a = context.Request.QueryString["sortfiled"]) != null)
			{
				if (!(a == "is_receipt"))
				{
					if (a == "check_time")
					{
						text2 = "CheckTime";
					}
				}
				else if (this.modelgongwen.IsReceipt)
				{
					text2 = "IsPassed";
				}
				else
				{
					text2 = "IsCheck";
				}
			}
			string str = string.Empty;
			if (!string.IsNullOrEmpty(context.Request.QueryString["sorttype"]))
			{
				string a2;
				if ((a2 = context.Request.QueryString["sorttype"]) != null)
				{
					if (a2 == "asc")
					{
						str = "asc";
						goto IL_1D2;
					}
					if (a2 == "desc")
					{
						str = "desc";
						goto IL_1D2;
					}
				}
				str = "desc";
			}
			IL_1D2:
			if (!string.IsNullOrEmpty(text2))
			{
				this._orderCondition = text2 + " " + str;
			}
			else
			{
				this._orderCondition = "LiuChengID asc,CheckTime desc";
			}
			if (!this.modelgongwen.SendUserID.ToString().Equals(this._ac.UserId))
			{
				this._strWhere = this._strWhere + " and CheckUser='" + this._ac.UserId + "'";
			}
			this.sb.Append("<table cellspacing=\"0\" bordercolordark=\"#ffffff\" cellpadding=\"0\" width=\"100%\" align=\"center\" bordercolorlight=\"#cccccc\" border=\"0\" class=\"tbcontent\">");
			this.sb.Append("<tr align=\"center\" style=\"font-weight: bold;\">");
			this.sb.Append("<td>接收人员</td><td class='sort-td'><span class='check_time sort' onclick='Sort(\"check_time\")'><span class='drag'></span>阅读时间</span></td>");
			if (this.modelgongwen.IsReceipt)
			{
				this.sb.Append("<td class='sort-td'><span class='is_receipt sort' onclick='Sort(\"is_receipt\")'><span class='drag'></span>是否回执</span></td><td>回执信息</td>");
			}
			else
			{
				this.sb.Append("<td>是否通过</td><td>处理意见</td>");
			}
			this.sb.Append("</tr>");
			foreach (object obj in GetRecordByPageOrder.GetListByPage("OA_GongWen_Check", this._pageSize, int.Parse(this._page), "*", this._strWhere, this._orderCondition).Tables[0].Rows)
			{
				DataRow dataRow = (DataRow)obj;
				try
				{
					if (!dataRow["LiuChengID"].ToString().Equals("0"))
					{
						this.modelliucheng = this.bllliucheng.GetModel(int.Parse(dataRow["LiuChengID"].ToString()));
						this.sb.Append("<tr height=\"25\">");
						this.sb.AppendFormat("<td align=\"center\" colspan=\"4\" style=\"background:#ccc\">{0}</td>", this.modelliucheng.LiuChengName);
						this.sb.Append("</tr>");
					}
					this.sb.Append("<tr height=\"25\">");
					this.sb.AppendFormat("<td align=\"center\">{0}</td>", dataRow["CheckName"].ToString());
					this.sb.AppendFormat("<td align=\"center\">{0}</td>", dataRow["CheckTime"].ToString());
					if (this.modelgongwen.IsReceipt)
					{
						this.sb.AppendFormat("<td align=\"center\">{0}</td>", dataRow["IsPassed"].ToString().ToLower().Equals("true") ? "已回执" : "未回执");
					}
					else if (dataRow["IsCheck"].ToString().ToLower().Equals("true"))
					{
						this.sb.AppendFormat("<td align=\"center\">{0}</td>", dataRow["IsPassed"].ToString().ToLower().Equals("true") ? "已通过" : "未通过");
					}
					else
					{
						this.sb.AppendFormat("<td align=\"center\">{0}</td>", "未审核");
					}
					if (bool.Parse(dataRow["IsToOther"].ToString()))
					{
						this.sb.AppendFormat("<td>{0}</td>", dataRow["Remark"].ToString() + " (" + this.bllgongwen.GetStatusOfMine(dataRow["GongWenID"].ToString(), dataRow["CheckUser"].ToString()) + ")");
					}
					else
					{
						this.sb.AppendFormat("<td>{0}</td>", dataRow["Remark"].ToString());
					}
					this.sb.Append("</tr>");
				}
				catch (Exception)
				{
				}
			}
			this.sb.Append("</table>");
			context.Response.Clear();
			modelList.Content = this.sb.ToString();
			modelList.totalCount = GetRecordByPageOrder.GetCount("OA_GongWen_Check", this._strWhere);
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

		// Token: 0x06000495 RID: 1173 RVA: 0x0005CA84 File Offset: 0x0005AC84
		private void GetGongWenCheck(HttpContext context)
		{
			if (context.Request.QueryString["page"] != null)
			{
				this._page = context.Request.QueryString["page"].ToString();
			}
			if (!string.IsNullOrEmpty(context.Request.Form["dorpShowSize"]))
			{
				int.TryParse(context.Request.Form["dorpShowSize"], out this._pageSize);
			}
			this.GetStrWhereCheck(context);
			this._orderCondition = "SendTime desc";
			this._strWhere = this._strWhere + "and AreaPath ='" + this._ac.modelAreaUser.ColumnPath + "'";
			AdminHomePage.ModelList modelList = new AdminHomePage.ModelList();
			this.sb = new StringBuilder();
			foreach (object obj in GetRecordByPageOrder.GetListByPage("OA_GongWen", this._pageSize, int.Parse(this._page), "*", this._strWhere, this._orderCondition).Tables[0].Rows)
			{
				DataRow dataRow = (DataRow)obj;
				try
				{
					string cname = new OA.BLL.aspnet_Users().GetCName(new Guid(dataRow["SendUserID"].ToString()));
					this.sb.Append("<tr>");
					this.sb.Append("<td><input name=\"chkItem1\" type=\"checkbox\" class=\"checkboxes\" value=\"" + dataRow["GongWenID"].ToString() + "\" /></td>");
					this.sb.Append("<td>" + dataRow["GongWenTitle"].ToString() + "</td>");
					this.sb.Append("<td>" + cname + "</td>");
					this.sb.Append("<td>-</td>");
					this.sb.Append("<td>" + this.bllgongwen.GetGongWenLiuChengDetail(dataRow["GongWenID"].ToString()) + "</td>");
					this.sb.Append("<td>" + dataRow["UpdateTime"].ToString() + "</td>");
					this.sb.Append("<td>" + this.bllgongwen.GetStatus(dataRow["GongWenStatus"].ToString(), true) + "</td>");
					this.sb.Append("<td>");
					if (dataRow["GongWenStatus"].ToString().ToLower().Equals("0"))
					{
						this.sb.Append(" <a href=\"javascript:shenhe('" + dataRow["GongWenID"].ToString() + "');\">审核</a>");
					}
					this.sb.Append("</td>");
					this.sb.Append("</tr>");
				}
				catch (Exception)
				{
				}
			}
			context.Response.Clear();
			modelList.Content = this.sb.ToString();
			modelList.totalCount = GetRecordByPageOrder.GetCount("OA_GongWen", this._strWhere);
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

		// Token: 0x06000496 RID: 1174 RVA: 0x0005CE58 File Offset: 0x0005B058
		private void GetStrWhereCheck(HttpContext context)
		{
			string text = context.Request.Form["dropState"];
			string a;
			if (!string.IsNullOrEmpty(context.Request.Form["dropState"]) && (a = context.Request.Form["dropState"]) != null)
			{
				if (!(a == "0"))
				{
					if (!(a == "1"))
					{
						if (a == "2")
						{
							this._strWhere += " and GongWenStatus=2 ";
						}
					}
					else
					{
						this._strWhere += " and GongWenStatus=1 ";
					}
				}
				else
				{
					this._strWhere += " and GongWenStatus=0 ";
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
					this._strWhere = this._strWhere + " and GongWenTitle like '%" + str + "%'";
				}
			}
		}

		// Token: 0x06000497 RID: 1175 RVA: 0x0005CFC8 File Offset: 0x0005B1C8
		private void DoGongWenCheck(HttpContext context)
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
							this.modelgongwen = this.bllgongwen.GetModel(int.Parse(text2));
							if (this.modelgongwen != null)
							{
								this.modelgongwen.GongWenStatus = new int?(1);
								if (this.modelgongwen.IsGlobal)
								{
									OA.BLL.OA_Messages.SendMessage(this._ac.UserId, "您有一个新公文需要签收", " [来自 " + this._ac.UserName + "] " + this.modelgongwen.GongWenTitle, false, false);
								}
								else if (this.modelgongwen.ReceiveUsers != "")
								{
									OA.BLL.OA_Messages.SendMessage(this._ac.UserId, this.modelgongwen.ReceiveUsers, "您有一个新公文需要签收", " [来自 " + this._ac.UserName + "] " + this.modelgongwen.GongWenTitle, false, false);
								}
								else if (this.modelgongwen.LiuChengID > 0 && this.modelgongwen.NowNode == 0)
								{
									string toUserList = "";
									this.modelgongwen.NowNode = new int?(this.bllliucheng.FindNowNode(this.modelgongwen.LiuChengID.Value, out toUserList));
									OA.BLL.OA_Messages.SendMessage(this._ac.UserId, toUserList, "您有一个新公文需要签收", " [来自 " + this._ac.UserName + "] " + this.modelgongwen.GongWenTitle, false, false);
								}
								this.bllgongwen.Update(this.modelgongwen);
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
				operateResult.Result = "操作失败:" + ex.Message;
			}
			context.Response.Write(JsonConvert.SerializeObject(operateResult));
			context.Response.End();
		}

		// Token: 0x06000498 RID: 1176 RVA: 0x0005D30C File Offset: 0x0005B50C
		private void GetGongWenGuiDang(HttpContext context)
		{
			string text = context.Request.QueryString["curMenuId"];
			if (context.Request.QueryString["page"] != null)
			{
				this._page = context.Request.QueryString["page"].ToString();
			}
			if (!string.IsNullOrEmpty(context.Request.Form["dorpShowSize"]))
			{
				int.TryParse(context.Request.Form["dorpShowSize"], out this._pageSize);
			}
			this.GetStrWhereGuiDang(context);
			this._orderCondition = "GongWenID desc";
			string strWhere = this._strWhere;
			this._strWhere = string.Concat(new string[]
			{
				strWhere,
				"and IsOver=1 and (IsGlobal=1 or GongWenID in (SELECT GongWenID FROM OA_GongWen_Check WHERE CheckUser='",
				this._ac.UserId,
				"') or SendUserID='",
				this._ac.UserId,
				"')"
			});
			AdminHomePage.ModelList modelList = new AdminHomePage.ModelList();
			this.sb = new StringBuilder();
			foreach (object obj in GetRecordByPageOrder.GetListByPage("OA_GongWen", this._pageSize, int.Parse(this._page), "*", this._strWhere, this._orderCondition).Tables[0].Rows)
			{
				DataRow dataRow = (DataRow)obj;
				try
				{
					string str = "-";
					string cname = new OA.BLL.aspnet_Users().GetCName(new Guid(dataRow["SendUserID"].ToString()));
					OA.BLL.JC_Department jc_Department = new OA.BLL.JC_Department();
					List<OA.Model.JC_Department> modelByUserId = jc_Department.GetModelByUserId(new Guid(dataRow["SendUserID"].ToString()));
					if (modelByUserId != null)
					{
						str = modelByUserId[0].DeptName;
					}
					this.sb.Append("<tr>");
					this.sb.Append("<td><input name=\"chkItem1\" type=\"checkbox\" class=\"checkboxes\" value=\"" + dataRow["GongWenID"].ToString() + "\" /></td>");
					this.sb.Append("<td>" + dataRow["GongWenTitle"].ToString() + "</td>");
					this.sb.Append("<td>" + cname + "</td>");
					this.sb.Append("<td>" + str + "</td>");
					this.sb.Append("<td>" + dataRow["UpdateTime"].ToString() + "</td>");
					this.sb.Append("<td>" + this.bllgongwen.GetStatus(dataRow["GongWenStatus"].ToString(), true) + "</td>");
					this.sb.Append("<td>");
					this.sb.Append(string.Concat(new string[]
					{
						"<a href=\"Office_GongWen_Look.aspx?t=",
						YunEdu.Common.DEncrypt.DESEncrypt.Decrypt(text),
						"&MenuId=",
						text,
						"&ctlId=btnLook&id=",
						dataRow["GongWenID"].ToString(),
						"\">查看</a>"
					}));
					if (dataRow["SendUserID"].ToString().Equals(this._ac.UserId))
					{
						this.sb.Append("<a style=\"margin-left:5px;\" href=\"#\" onclick=\"tuidang('" + dataRow["GongWenID"].ToString() + "')\">退档</a>");
					}
					this.sb.Append("</td>");
					this.sb.Append("</tr>");
				}
				catch (Exception)
				{
				}
			}
			context.Response.Clear();
			modelList.Content = this.sb.ToString();
			modelList.totalCount = GetRecordByPageOrder.GetCount("OA_GongWen", this._strWhere);
			modelList.totalPages = (modelList.totalCount + this._pageSize - 1) / this._pageSize;
			if (modelList.totalPages == 0)
			{
				modelList.Content = "<tr><td colspan=\"7\">暂无数据</td></tr>";
				modelList.totalCount = 0;
				modelList.totalPages = 1;
			}
			context.Response.Write(JsonConvert.SerializeObject(modelList));
			context.Response.End();
		}

		// Token: 0x06000499 RID: 1177 RVA: 0x0005D7A0 File Offset: 0x0005B9A0
		private void GetStrWhereGuiDang(HttpContext context)
		{
			string text = context.Request.Form["dropState"];
			string a;
			if (!string.IsNullOrEmpty(context.Request.Form["dropState"]) && (a = context.Request.Form["dropState"]) != null)
			{
				if (!(a == "0"))
				{
					if (!(a == "1"))
					{
						if (a == "2")
						{
							this._strWhere += " and GongWenStatus=2 ";
						}
					}
					else
					{
						this._strWhere += " and GongWenStatus=1 ";
					}
				}
				else
				{
					this._strWhere += " and GongWenStatus=0 ";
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
					this._strWhere = this._strWhere + " and GongWenTitle like '%" + str + "%'";
				}
			}
		}

		// Token: 0x0600049A RID: 1178 RVA: 0x0005D910 File Offset: 0x0005BB10
		private void GongWenXiafa(HttpContext context)
		{
			string s = context.Request.Form["id"];
			string text = context.Request.Form["receiver"];
			string value = "[" + text.Remove(text.Length - 1) + "]";
			List<AdminHomePage.Receive> list = JsonConvert.DeserializeObject<List<AdminHomePage.Receive>>(value);
			int gongWenID = 0;
			bool flag = false;
			DataTable dataTable = new DataTable();
			dataTable.Columns.Add("UserId");
			dataTable.Columns.Add("Name");
			dataTable.Columns.Add("Phone");
			if (int.TryParse(s, out gongWenID))
			{
				OA.Model.OA_GongWen model = this.bllgongwen.GetModel(gongWenID);
				if (model != null)
				{
					this.modelgongwen = new OA.Model.OA_GongWen();
					this.modelgongwen.GongWenTitle = model.GongWenTitle;
					this.modelgongwen.GongWenContent = model.GongWenContent;
					this.modelgongwen.IsGlobal = false;
					this.modelgongwen.LiuChengID = new int?(0);
					this.modelgongwen.ReceiveUsers = "";
					this.modelgongwen.GongWenStatus = new int?(3);
					this.modelgongwen.Views = new int?(0);
					this.modelgongwen.SendTime = new DateTime?(DateTime.Now);
					this.modelgongwen.SendUserID = new Guid(this._ac.UserId);
					this.modelgongwen.UpdateTime = new DateTime?(DateTime.Now);
					this.modelgongwen.CanForward = model.CanForward;
					this.modelgongwen.IsReceipt = true;
					this.modelgongwen.GongWenNO = model.GongWenNO;
					this.modelgongwen.GongWenDept = model.GongWenDept;
					this.modelgongwen.AreaId = new int?(this._ac.modelAreaUser.ColumnID);
					this.modelgongwen.AreaPath = this._ac.modelAreaUser.ColumnPath;
					int num = this.bllgongwen.Add(this.modelgongwen);
					if (num > 0)
					{
						OA.BLL.OA_GongWen_Files oa_GongWen_Files = new OA.BLL.OA_GongWen_Files();
						List<OA.Model.OA_GongWen_Files> modelList = oa_GongWen_Files.GetModelList("GongWenID=" + model.GongWenID.ToString());
						foreach (OA.Model.OA_GongWen_Files oa_GongWen_Files2 in modelList)
						{
							OA.Model.OA_GongWen_Files oa_GongWen_Files3 = new OA.Model.OA_GongWen_Files();
							oa_GongWen_Files3.FilePath = oa_GongWen_Files2.FilePath;
							oa_GongWen_Files3.GongWenID = new int?(num);
							oa_GongWen_Files3.FileName = oa_GongWen_Files3.FileName;
							oa_GongWen_Files3.Size = oa_GongWen_Files3.Size;
							oa_GongWen_Files3.IsDelete = oa_GongWen_Files3.IsDelete;
							oa_GongWen_Files3.CreateTime = new DateTime?(DateTime.Now);
							oa_GongWen_Files3.CreateUser = new Guid(this._ac.UserId);
							oa_GongWen_Files.Add(oa_GongWen_Files3);
						}
						if (list != null && list.Count > 0)
						{
							new OA.BLL.aspnet_Users();
							OA.BLL.BM_Areas bm_Areas = new OA.BLL.BM_Areas();
							OA.BLL.aspnet_Membership aspnet_Membership = new OA.BLL.aspnet_Membership();
							new OA.BLL.UserGroup_detail();
							foreach (AdminHomePage.Receive receive in list)
							{
								OA.Model.OA_GongWen_Check oa_GongWen_Check = new OA.Model.OA_GongWen_Check();
								Guid guid = new Guid(receive.UserId);
								string name = receive.Name;
								OA.Model.BM_Areas model2 = bm_Areas.GetModel(int.Parse(receive.ColumnId));
								oa_GongWen_Check.CheckName = name;
								oa_GongWen_Check.CheckTime = new DateTime?(DateTime.Now);
								oa_GongWen_Check.CheckUser = guid;
								oa_GongWen_Check.GongWenID = new int?(num);
								oa_GongWen_Check.IsPassed = false;
								oa_GongWen_Check.LiuChengID = new int?(0);
								oa_GongWen_Check.IsToOther = false;
								oa_GongWen_Check.SchoolID = new int?(model2.ColumnID);
								oa_GongWen_Check.SchoolName = model2.AreaName;
								this.bllcheck.Add(oa_GongWen_Check);
								DataRow dataRow = dataTable.NewRow();
								dataRow["UserId"] = guid;
								dataRow["Name"] = name;
								OA.Model.aspnet_Membership model3 = aspnet_Membership.GetModel(guid);
								if (model3 != null && !string.IsNullOrEmpty(model3.MobilePhone))
								{
									dataRow["Phone"] = OA.Common.DEncrypt.DESEncrypt.Decrypt(model3.MobilePhone);
								}
								dataTable.Rows.Add(new object[]
								{
									text
								});
								this.bllmessage.AddMessage(guid, CodeTable.MessageType.gong_wen, num.ToString());
							}
						}
						flag = true;
					}
				}
			}
			string s2 = string.Empty;
			if (flag)
			{
				s2 = string.Concat(new object[]
				{
					"{\"code\":\"ok\",\"title\":\"",
					this.modelgongwen.GongWenTitle,
					"\",\"sendUserId\":\"",
					this.modelgongwen.SendUserID,
					"\",\"receivers\":",
					JsonConvert.SerializeObject(dataTable),
					"}"
				});
			}
			else
			{
				s2 = "{\"code\":\"error\"}";
			}
			context.Response.Clear();
			context.Response.Write(s2);
			context.Response.End();
		}

		// Token: 0x0600049B RID: 1179 RVA: 0x0005DE7C File Offset: 0x0005C07C
		private void GetGongWenReceipt(HttpContext context)
		{
			if (context.Request.QueryString["page"] != null)
			{
				this._page = context.Request.QueryString["page"].ToString();
			}
			string orderConditon = "CheckTime desc";
			this._strWhere = "GongWenID='" + context.Request.Form["id"] + "'";
			AdminHomePage.ModelList modelList = new AdminHomePage.ModelList();
			this.sb = new StringBuilder();
			foreach (object obj in GetRecordByPageOrder.GetListByPage("OA_GongWen_Check", this._pageSize, int.Parse(this._page), "*", this._strWhere, orderConditon).Tables[0].Rows)
			{
				DataRow dataRow = (DataRow)obj;
				try
				{
					this.sb.Append("<tr>");
					this.sb.Append("<td>" + dataRow["SchoolName"].ToString() + "</td>");
					this.sb.Append("<td>" + this.blluser.GetCName(new Guid(dataRow["CheckUser"].ToString())) + "</td>");
					this.sb.Append("<td>" + (bool.Parse(dataRow["IsCheck"].ToString()) ? "<font color=green>是</font>" : "否") + "</td>");
					this.sb.Append("<td>" + dataRow["CheckTime"].ToString() + "</td>");
					this.sb.Append("<td>" + dataRow["Remark"].ToString() + "</td>");
					this.sb.Append("<td>");
					if (dataRow["UpLoadFile"].ToString() != "")
					{
						this.sb.AppendFormat("<a href=\"{0}\" target=_blank>[附件]</a>", dataRow["UpLoadFile"].ToString());
					}
					else
					{
						this.sb.Append("-");
					}
					this.sb.Append("</td>");
					this.sb.Append("</tr>");
				}
				catch (Exception)
				{
				}
			}
			context.Response.Clear();
			modelList.Content = this.sb.ToString();
			modelList.totalCount = GetRecordByPageOrder.GetCount("OA_GongWen_Check", this._strWhere);
			modelList.totalPages = (modelList.totalCount + this._pageSize - 1) / this._pageSize;
			if (modelList.totalPages == 0)
			{
				modelList.Content = "<tr><td colspan=\"6\">暂无数据</td></tr>";
				modelList.totalCount = 0;
				modelList.totalPages = 1;
			}
			context.Response.Write(JsonConvert.SerializeObject(modelList));
			context.Response.End();
		}

		// Token: 0x17000051 RID: 81
		// (get) Token: 0x0600049C RID: 1180 RVA: 0x0005E1C4 File Offset: 0x0005C3C4
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x040009B0 RID: 2480
		private OA.BLL.OA_Labs blllabs = new OA.BLL.OA_Labs();

		// Token: 0x040009B1 RID: 2481
		private OA.Model.OA_Labs modellabs = new OA.Model.OA_Labs();

		// Token: 0x040009B2 RID: 2482
		private OA.BLL.OA_TimeSheets bllsheet = new OA.BLL.OA_TimeSheets();

		// Token: 0x040009B3 RID: 2483
		private OA.Model.OA_TimeSheets modelsheet = new OA.Model.OA_TimeSheets();

		// Token: 0x040009B4 RID: 2484
		private OA.BLL.OA_WorkCheckSetting bllset = new OA.BLL.OA_WorkCheckSetting();

		// Token: 0x040009B5 RID: 2485
		private OA.Model.OA_WorkCheckSetting modelset = new OA.Model.OA_WorkCheckSetting();

		// Token: 0x040009B6 RID: 2486
		private OA.BLL.OA_Department blldept = new OA.BLL.OA_Department();

		// Token: 0x040009B7 RID: 2487
		private OA.BLL.OA_LiuCheng bllliucheng = new OA.BLL.OA_LiuCheng();

		// Token: 0x040009B8 RID: 2488
		private OA.Model.OA_LiuCheng modelliucheng = new OA.Model.OA_LiuCheng();

		// Token: 0x040009B9 RID: 2489
		private OA.BLL.OA_GongWen bllgongwen = new OA.BLL.OA_GongWen();

		// Token: 0x040009BA RID: 2490
		private OA.Model.OA_GongWen modelgongwen = new OA.Model.OA_GongWen();

		// Token: 0x040009BB RID: 2491
		private OA.BLL.OA_GongWen_Check bllcheck = new OA.BLL.OA_GongWen_Check();

		// Token: 0x040009BC RID: 2492
		private OA.Model.OA_GongWen_Check mdoelcheck = new OA.Model.OA_GongWen_Check();

		// Token: 0x040009BD RID: 2493
		private OA.BLL.aspnet_Users blluser = new OA.BLL.aspnet_Users();

		// Token: 0x040009BE RID: 2494
		private OA.BLL.JC_TeacherDept bllteacherdept = new OA.BLL.JC_TeacherDept();

		// Token: 0x040009BF RID: 2495
		private OA.Model.JC_Department modelteacherdept = new OA.Model.JC_Department();

		// Token: 0x040009C0 RID: 2496
		private OA.BLL.BM_Areas bllbmArea = new OA.BLL.BM_Areas();

		// Token: 0x040009C1 RID: 2497
		private OA.Model.BM_Areas modelbnArea = new OA.Model.BM_Areas();

		// Token: 0x040009C2 RID: 2498
		private OA.BLL.JC_Message bllmessage = new OA.BLL.JC_Message();

		// Token: 0x040009C3 RID: 2499
		private OA.Model.JC_Message modelmessage = new OA.Model.JC_Message();

		// Token: 0x040009C4 RID: 2500
		private string _idlist = "";

		// Token: 0x040009C5 RID: 2501
		private string _type = "";

		// Token: 0x040009C6 RID: 2502
		private string _page = "1";

		// Token: 0x040009C7 RID: 2503
		private string _strWhere = "1=1";

		// Token: 0x040009C8 RID: 2504
		private string _orderCondition = "CreateTime desc,UserID asc";

		// Token: 0x040009C9 RID: 2505
		private int _pageSize = 15;

		// Token: 0x040009CA RID: 2506
		private StringBuilder sb = new StringBuilder();

		// Token: 0x040009CB RID: 2507
		private AdminCommonJC _ac = new AdminCommonJC();
	}
}
