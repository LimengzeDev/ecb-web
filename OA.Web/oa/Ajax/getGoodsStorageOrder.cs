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

namespace OA.Web.oa.Ajax
{
	// Token: 0x020000C3 RID: 195
	public class getGoodsStorageOrder : IHttpHandler
	{
		// Token: 0x06000444 RID: 1092 RVA: 0x00051B34 File Offset: 0x0004FD34
		public void ProcessRequest(HttpContext context)
		{
			if (context.Request.QueryString["tp"] != null)
			{
				this._type = context.Request.QueryString["tp"];
			}
			string type;
			switch (type = this._type)
			{
			case "orderlist":
				this.GetStorageList(context);
				return;
			case "getorderinfo":
				this.GetApplyInfoList(context);
				return;
			case "add":
				this.Add(context);
				return;
			case "delop":
				this.DeleteTraver(context);
				return;
			case "check":
				this.travelcheck(context);
				return;
			case "doOrder":
				this.doOrder(context);
				break;

				return;
			}
		}

		// Token: 0x06000445 RID: 1093 RVA: 0x00051C40 File Offset: 0x0004FE40
		private void GetStorageList(HttpContext context)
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
			getGoodsStorageOrder.FinanceTravels financeTravels = new getGoodsStorageOrder.FinanceTravels();
			string text2 = "";
			string a;
			if ((a = context.Request.QueryString["show"]) != null)
			{
				if (a == "my")
				{
					text2 = "my";
					this._strWhere = "CreateUser='" + this._ac.UserId + "'";
					goto IL_144;
				}
				if (a == "shenhe")
				{
					text2 = "shenhe";
					this._strWhere = "CheckUser='" + this._ac.UserId + "'";
					goto IL_144;
				}
			}
			text2 = "my";
			this._strWhere = "CreateUser='" + this._ac.UserId + "'";
			IL_144:
			this.GetStrWhere2(context);
			this.sb = new StringBuilder();
			foreach (object obj in GetRecordByPageOrder.GetListByPage("OA_Goods_StorageOrder", this._pageSize, int.Parse(this._page), "*", this._strWhere, "CreateTime desc").Tables[0].Rows)
			{
				DataRow dataRow = (DataRow)obj;
				try
				{
					this.sb.Append("<tr>");
					this.sb.Append("<td><input name=\"chkItem1\" type=\"checkbox\" class=\"checkboxes\" value=\"" + dataRow["StorageOrderID"].ToString() + "\" /></td>");
					this.sb.Append("<td>" + dataRow["StorOrderNo"].ToString() + "</td>");
					this.sb.Append("<td>" + dataRow["StorOrderName"].ToString() + "</td>");
					this.sb.Append("<td>" + this.bllstrorder.GetOrderType(dataRow["StorageType"].ToString()) + "</td>");
					this.sb.Append("<td>" + dataRow["UserName"].ToString() + "</td>");
					this.sb.Append("<td>" + dataRow["DeptName"].ToString() + "</td>");
					this.sb.Append("<td>" + dataRow["CreateTime"].ToString() + "</td>");
					this.sb.Append("<td>" + dataRow["TotalPrice"].ToString() + "</td>");
					this.sb.Append("<td><img src=\"" + StringPlus.GetCheckOrUnCheckImage(dataRow["IsCheck"].ToString()) + "\" style=\"border-width:0px;\" /></td>");
					this.sb.Append("<td>" + this.bllstrorder.GetStatus(dataRow["Status"].ToString(), true) + "</td>");
					if (text2.Equals("my"))
					{
						this.sb.Append("<td>");
						this.sb.Append("<a href=\"javascript:delbyid('" + dataRow["StorageOrderID"].ToString() + "');\">删除</a></td>");
					}
					else if (dataRow["IsCheck"].ToString().ToLower() == "false")
					{
						this.sb.Append(string.Concat(new string[]
						{
							"<td><a href=\"goods_StorageOrder_check.aspx?ctlId=btnCheck&MenuId=",
							text,
							"&id=",
							dataRow["StorageOrderID"].ToString(),
							"\">审核</a></td>"
						}));
					}
					else
					{
						this.sb.Append(string.Concat(new string[]
						{
							"<td><a href=\"goods_StorageOrder_check.aspx?ctlId=btnLook&MenuId=",
							text,
							"&id=",
							dataRow["StorageOrderID"].ToString(),
							"\">查看</a>"
						}));
						if (dataRow["Status"].ToString().Equals("1"))
						{
							this.sb.Append(string.Concat(new string[]
							{
								" | <a href=\"javascript:doStorageOrder(",
								dataRow["StorageOrderID"].ToString(),
								");\">",
								this.bllstrorder.GetOrderType(dataRow["StorageType"].ToString()),
								"</a>"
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
			financeTravels.totalCount = GetRecordByPageOrder.GetCount("OA_Goods_StorageOrder", this._strWhere);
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

		// Token: 0x06000446 RID: 1094 RVA: 0x00052274 File Offset: 0x00050474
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
			if (!string.IsNullOrEmpty(context.Request.Form["dropType"]) && context.Request.Form["dropType"] != "0")
			{
				string str = StringPlus.SQLSafe(context.Request.Form["inputName"].Trim());
				string a2;
				if ((a2 = context.Request.Form["droptype"]) != null)
				{
					if (!(a2 == "1"))
					{
						if (a2 == "2")
						{
							this._strWhere = this._strWhere + " and StorOrderName like '%" + str + "%'";
						}
					}
					else
					{
						this._strWhere = this._strWhere + " and StorOrderNo like '" + str + "%'";
					}
				}
			}
			if (!string.IsNullOrEmpty(context.Request.Form["inputName"]))
			{
				string arg = DataSecurity.FilteSQLStrAll(context.Request.Form["inputName"]);
				this._strWhere += string.Format(" and (StorOrderName like '{0}%' or UserName like '{0}%' or DeptName like '{0}%')", arg);
			}
		}

		// Token: 0x06000447 RID: 1095 RVA: 0x0005244C File Offset: 0x0005064C
		private void GetApplyInfoList(HttpContext context)
		{
			this.sb = new StringBuilder();
			new Json();
			string text = context.Request.QueryString["id"];
			if (DataSecurity.IsNumber(text))
			{
				this.modelstrorder = this.bllstrorder.GetModel(int.Parse(text));
				if (this.modelstrorder != null)
				{
					this.sb.Append("{\"data\":[");
					foreach (object obj in this.bllorderinfo.GetList("StorOrderNo='" + this.modelstrorder.StorOrderNo + "'").Tables[0].Rows)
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

		// Token: 0x06000448 RID: 1096 RVA: 0x000526CC File Offset: 0x000508CC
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
							this.modelstrorder = this.bllstrorder.GetModel(int.Parse(text2));
							if (this.modelstrorder != null)
							{
								this.bllstrorder.Delete(this.modelstrorder.StorageOrderID);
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

		// Token: 0x06000449 RID: 1097 RVA: 0x0005288C File Offset: 0x00050A8C
		private void Add(HttpContext context)
		{
			AdminHomePage.OperateResult operateResult = new AdminHomePage.OperateResult();
			string value = context.Request.Form["txtOrderNo"];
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
			string text2 = context.Request.Form["txtUName"];
			if (string.IsNullOrEmpty(text2))
			{
				text2 = "";
			}
			string value3 = context.Request.Form["hdUserId"];
			if (string.IsNullOrEmpty(value3))
			{
			}
			string text3 = context.Request.Form["txtJiHua"];
			if (string.IsNullOrEmpty(text3))
			{
				text3 = "";
			}
			string text4 = context.Request.Form["Text4"];
			if (string.IsNullOrEmpty(text4))
			{
				text4 = "";
			}
			string text5 = context.Request.Form["txtCheckID"];
			if (string.IsNullOrEmpty(text5))
			{
				text5 = "";
			}
			else
			{
				AdminHomePage.Receive receive = JsonConvert.DeserializeObject<AdminHomePage.Receive>(text5);
				text5 = receive.UserId;
			}
			try
			{
				string text6 = context.Request.QueryString["id"];
				if (text6.Equals("") || text6.ToLower().Equals("false"))
				{
					this.modelstrorder = new OA.Model.OA_Goods_StorageOrder();
					string autoNumber = GetRecordByPageOrder.GetAutoNumber("KC", "OA_Goods_StorageOrder", "StorOrderNo");
					this.modelstrorder.StorOrderNo = autoNumber;
				}
				else
				{
					this.modelstrorder = this.bllstrorder.GetModel(int.Parse(text6));
				}
				this.modelUserinfo = this.bllUserinfo.GetModel(new Guid(this._ac.UserId));
				this.modelstrorder.CreateTime = new DateTime?(DateTime.Now);
				this.modelstrorder.CreateUser = new Guid(this._ac.UserId);
				this.modelstrorder.UserName = text2;
				OA.BLL.JC_Department jc_Department = new OA.BLL.JC_Department();
				List<OA.Model.JC_Department> modelByUserId = jc_Department.GetModelByUserId(new Guid(this._ac.UserId));
				if (modelByUserId != null)
				{
					this.modelstrorder.DeptID = new int?(modelByUserId[0].ID);
					this.modelstrorder.DeptName = modelByUserId[0].DeptName;
				}
				this.modelstrorder.StorOrderName = text;
				this.modelstrorder.PlanTime = new DateTime?(DateTime.Parse(text3));
				this.modelstrorder.StorOrderMarks = text4;
				this.modelstrorder.Status = new int?(0);
				this.modelstrorder.CheckUser = new Guid(text5);
				this.modelstrorder.IsCheck = false;
				this.modelstrorder.AreaId = new int?(this._ac.modelAreaUser.ColumnID);
				this.modelstrorder.AreaPath = this._ac.modelAreaUser.ColumnPath;
				if (!context.Request.Form["applyid"].Equals("") && !context.Request.Form["applyid"].ToLower().Equals("false"))
				{
					this.modelstrorder.FromApplyID = new int?(int.Parse(context.Request.Form["applyid"]));
				}
				if (!context.Request.Form["collectid"].Equals("") && !context.Request.Form["collectid"].ToLower().Equals("false"))
				{
					this.modelstrorder.FromCollectID = new int?(int.Parse(context.Request.Form["collectid"]));
				}
				if (!context.Request.Form["repairid"].Equals("") && !context.Request.Form["repairid"].ToLower().Equals("false"))
				{
					this.modelstrorder.FromRepairID = new int?(int.Parse(context.Request.Form["repairid"]));
				}
				string text7 = context.Request.QueryString["type"];
				if (text7.Equals("rk"))
				{
					this.modelstrorder.StorageType = new int?(1);
				}
				else if (text7.Equals("ck"))
				{
					this.modelstrorder.StorageType = new int?(2);
				}
				else
				{
					this.modelstrorder.StorageType = new int?(1);
				}
				bool flag = false;
				if (text6.Equals("") || text6.ToLower().Equals("false"))
				{
					int num = this.bllstrorder.Add(this.modelstrorder);
					if (num > 0)
					{
						flag = true;
						this.modelstrorder.StorageOrderID = num;
					}
				}
				else
				{
					flag = this.bllstrorder.Update(this.modelstrorder);
				}
				int num2 = 0;
				decimal num3 = 0m;
				if (flag)
				{
					string text8 = context.Request.Form["items"];
					for (int i = 0; i < text8.Split(new char[]
					{
						','
					}).Length; i++)
					{
						string text9 = text8.Split(new char[]
						{
							','
						})[i];
						if (!string.IsNullOrEmpty(text9) && text9.Contains('|'))
						{
							string text10 = text9.Split(new char[]
							{
								'|'
							})[0];
							string text11 = text9.Split(new char[]
							{
								'|'
							})[1];
							if (DataSecurity.IsNumber(text10) && DataSecurity.IsNumber(text11))
							{
								this.modelGoodsInfo = this.bllGoodsInfo.GetModel(int.Parse(text10));
								if (this.modelGoodsInfo != null)
								{
									this.modelorderinfo = new OA.Model.OA_Goods_StorageOrderInfos();
									this.modelorderinfo.StorOrderNo = this.modelstrorder.StorOrderNo;
									this.modelorderinfo.GoodsID = new int?(this.modelGoodsInfo.GoodsID);
									this.modelorderinfo.GoodsCount = new int?(int.Parse(text11));
									this.modelorderinfo.GoodsPrice = this.modelGoodsInfo.GoodPrice;
									OA.Model.OA_Goods_StorageOrderInfos oa_Goods_StorageOrderInfos = this.modelorderinfo;
									int? goodsCount = this.modelorderinfo.GoodsCount;
									decimal? goodsPrice = this.modelorderinfo.GoodsPrice;
									oa_Goods_StorageOrderInfos.TotalPrice = ((goodsCount != null & goodsPrice != null) ? new decimal?(goodsCount.GetValueOrDefault() * goodsPrice.GetValueOrDefault()) : null);
									this.modelorderinfo.CreateTime = new DateTime?(DateTime.Now);
									this.modelorderinfo.CreateUser = new Guid(this._ac.UserId);
									if (this.bllorderinfo.Add(this.modelorderinfo) > 0)
									{
										num2 += this.modelorderinfo.GoodsCount.Value;
										num3 += this.modelorderinfo.TotalPrice.Value;
									}
								}
							}
						}
					}
				}
				this.modelstrorder.TotalCount = new int?(num2);
				this.modelstrorder.TotalPrice = new decimal?(num3);
				if (this.bllstrorder.Update(this.modelstrorder))
				{
					if (this.modelstrorder.FromApplyID.Value > 0)
					{
						this.modelapply = this.bllapply.GetModel(this.modelstrorder.FromApplyID.Value);
						if (this.modelapply != null)
						{
							this.modelapply.Status = new int?(3);
							this.bllapply.Update(this.modelapply);
						}
					}
					else if (this.modelstrorder.FromCollectID.Value > 0)
					{
						this.modelcollect = this.bllcollect.GetModel(this.modelstrorder.FromCollectID.Value);
						if (this.modelcollect != null)
						{
							this.modelcollect.Status = new int?(3);
							this.bllcollect.Update(this.modelcollect);
						}
					}
					else if (this.modelstrorder.FromRepairID.Value > 0)
					{
						this.modelrepair = this.bllrepair.GetModel(this.modelstrorder.FromRepairID.Value);
						if (this.modelrepair != null)
						{
							this.modelrepair.Status = new int?(3);
							this.bllrepair.Update(this.modelrepair);
						}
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

		// Token: 0x0600044A RID: 1098 RVA: 0x00053214 File Offset: 0x00051414
		private void travelcheck(HttpContext context)
		{
			AdminHomePage.OperateResult operateResult = new AdminHomePage.OperateResult();
			string text = "";
			try
			{
				if (!string.IsNullOrEmpty(context.Request.Form["val"]))
				{
					this._idlist = DataSecurity.FilterSqlKeyword(context.Request.Form["val"]);
					string remark = context.Request.Form["txtMarks"];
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
							this.modelstrorder = this.bllstrorder.GetModel(int.Parse(text2));
							if (this._ac.UserId.Equals(this.modelstrorder.CheckUser.ToString()))
							{
								string text3 = context.Request.Form["action"];
								string a;
								if ((a = text3) != null)
								{
									if (!(a == "shenhe"))
									{
										if (a == "unshenhe")
										{
											this.modelstrorder.IsCheck = false;
											this.modelstrorder.Status = new int?(-1);
											this.modelstrorder.CheckTime = new DateTime?(DateTime.Now);
											this.modelstrorder.Remark = remark;
											this.bllstrorder.Update(this.modelstrorder);
											text += "取消审核成功。<br />";
										}
									}
									else
									{
										this.modelstrorder.IsCheck = true;
										this.modelstrorder.Status = new int?(1);
										this.modelstrorder.CheckTime = new DateTime?(DateTime.Now);
										this.modelstrorder.Remark = remark;
										this.bllstrorder.Update(this.modelstrorder);
										text += " 审核成功。<br />";
									}
								}
							}
							else
							{
								text = text + this.modelstrorder.StorOrderName + " 审核失败，您没有这个权限。<br />";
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
				operateResult.Result = "操作失败:" + ex.Message;
			}
			context.Response.Write(JsonConvert.SerializeObject(operateResult));
			context.Response.End();
		}

		// Token: 0x0600044B RID: 1099 RVA: 0x000534AC File Offset: 0x000516AC
		private void doOrder(HttpContext context)
		{
			string s = "";
			try
			{
				string text = DataSecurity.FilterSqlKeyword(context.Request.Form["val"]);
				if (!string.IsNullOrEmpty(text) && DataSecurity.IsNumber(text))
				{
					this.modelstrorder = this.bllstrorder.GetModel(int.Parse(text));
					if (this.modelstrorder != null && this.modelstrorder.IsCheck)
					{
						if (this.modelstrorder.StorageType == 1)
						{
							foreach (object obj in this.bllorderinfo.GetList("StorOrderNo='" + this.modelstrorder.StorOrderNo + "'").Tables[0].Rows)
							{
								DataRow dataRow = (DataRow)obj;
								this.modelGoodsInfo = this.bllGoodsInfo.GetModel(int.Parse(dataRow["GoodsID"].ToString()));
								if (this.modelGoodsInfo != null)
								{
									this.modelstorage = new OA.Model.OA_Goods_Storage();
									this.modelstorage.StorageType = this.modelstrorder.StorageType;
									this.modelstorage.GoodsID = new int?(int.Parse(dataRow["GoodsID"].ToString()));
									this.modelstorage.StorageCount = new int?(int.Parse(dataRow["GoodsCount"].ToString()));
									this.modelstorage.BeforeCount = this.modelGoodsInfo.GoodsCount;
									this.modelstorage.AfterCount = this.modelGoodsInfo.GoodsCount + this.modelstorage.StorageCount;
									this.modelstorage.CreateTime = new DateTime?(DateTime.Now);
									this.modelstorage.CreateUser = new Guid(this._ac.UserId);
									this.modelstorage.IsChecked = true;
									this.modelstorage.CheckUser = new Guid(this._ac.UserId);
									this.modelstorage.CheckTime = new DateTime?(DateTime.Now);
									this.modelstorage.IsOver = true;
									if (this.bllstorage.Add(this.modelstorage) > 0)
									{
										this.modelGoodsInfo.GoodsCount = this.modelstorage.AfterCount;
										this.bllGoodsInfo.Update(this.modelGoodsInfo);
									}
								}
							}
							this.modelstrorder.IsOver = true;
							this.modelstrorder.Status = new int?(2);
							this.bllstrorder.Update(this.modelstrorder);
							this.bllapply.SetOver(this.modelstrorder.FromApplyID.Value);
							s = "操作成功，该单物品已入库。";
						}
						else if (this.modelstrorder.StorageType == 2)
						{
							foreach (object obj2 in this.bllorderinfo.GetList("StorOrderNo='" + this.modelstrorder.StorOrderNo + "'").Tables[0].Rows)
							{
								DataRow dataRow2 = (DataRow)obj2;
								this.modelGoodsInfo = this.bllGoodsInfo.GetModel(int.Parse(dataRow2["GoodsID"].ToString()));
								if (this.modelGoodsInfo != null)
								{
									this.modelstorage = new OA.Model.OA_Goods_Storage();
									this.modelstorage.StorageType = this.modelstrorder.StorageType;
									this.modelstorage.GoodsID = new int?(int.Parse(dataRow2["GoodsID"].ToString()));
									this.modelstorage.StorageCount = new int?(int.Parse(dataRow2["GoodsCount"].ToString()));
									this.modelstorage.BeforeCount = this.modelGoodsInfo.GoodsCount;
									this.modelstorage.AfterCount = this.modelGoodsInfo.GoodsCount - this.modelstorage.StorageCount;
									this.modelstorage.CreateTime = new DateTime?(DateTime.Now);
									this.modelstorage.CreateUser = new Guid(this._ac.UserId);
									this.modelstorage.IsChecked = true;
									this.modelstorage.CheckUser = new Guid(this._ac.UserId);
									this.modelstorage.CheckTime = new DateTime?(DateTime.Now);
									this.modelstorage.IsOver = true;
									if (this.bllstorage.Add(this.modelstorage) > 0)
									{
										this.modelGoodsInfo.GoodsCount = this.modelstorage.AfterCount;
										this.bllGoodsInfo.Update(this.modelGoodsInfo);
									}
								}
							}
							this.modelstrorder.IsOver = true;
							this.modelstrorder.Status = new int?(2);
							this.bllstrorder.Update(this.modelstrorder);
							if (this.modelstrorder.FromCollectID.Value > 0)
							{
								this.bllcollect.SetOver(this.modelstrorder.FromCollectID.Value);
							}
							if (this.modelstrorder.FromRepairID.Value > 0)
							{
								this.bllrepair.SetOver(this.modelstrorder.FromRepairID.Value);
							}
							s = "操作成功，该单物品已出库。";
						}
					}
					else
					{
						s = "该单不存在或未通过审核。";
					}
				}
				else
				{
					s = "传输参数错误。";
				}
			}
			catch (Exception ex)
			{
				s = ex.Message;
			}
			finally
			{
				context.Response.Write(s);
				context.Response.End();
			}
		}

		// Token: 0x17000045 RID: 69
		// (get) Token: 0x0600044C RID: 1100 RVA: 0x00053B60 File Offset: 0x00051D60
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x04000964 RID: 2404
		private OA.BLL.OA_Goods_GoodsInfo bllGoodsInfo = new OA.BLL.OA_Goods_GoodsInfo();

		// Token: 0x04000965 RID: 2405
		private OA.Model.OA_Goods_GoodsInfo modelGoodsInfo = new OA.Model.OA_Goods_GoodsInfo();

		// Token: 0x04000966 RID: 2406
		private OA.BLL.OA_Goods_StorageOrder bllstrorder = new OA.BLL.OA_Goods_StorageOrder();

		// Token: 0x04000967 RID: 2407
		private OA.Model.OA_Goods_StorageOrder modelstrorder = new OA.Model.OA_Goods_StorageOrder();

		// Token: 0x04000968 RID: 2408
		private OA.BLL.OA_Goods_StorageOrderInfos bllorderinfo = new OA.BLL.OA_Goods_StorageOrderInfos();

		// Token: 0x04000969 RID: 2409
		private OA.Model.OA_Goods_StorageOrderInfos modelorderinfo = new OA.Model.OA_Goods_StorageOrderInfos();

		// Token: 0x0400096A RID: 2410
		private OA.BLL.OA_Goods_Apply bllapply = new OA.BLL.OA_Goods_Apply();

		// Token: 0x0400096B RID: 2411
		private OA.Model.OA_Goods_Apply modelapply = new OA.Model.OA_Goods_Apply();

		// Token: 0x0400096C RID: 2412
		private OA.BLL.OA_Goods_Collect bllcollect = new OA.BLL.OA_Goods_Collect();

		// Token: 0x0400096D RID: 2413
		private OA.Model.OA_Goods_Collect modelcollect = new OA.Model.OA_Goods_Collect();

		// Token: 0x0400096E RID: 2414
		private OA.BLL.OA_Goods_Repair bllrepair = new OA.BLL.OA_Goods_Repair();

		// Token: 0x0400096F RID: 2415
		private OA.Model.OA_Goods_Repair modelrepair = new OA.Model.OA_Goods_Repair();

		// Token: 0x04000970 RID: 2416
		private OA.BLL.OA_Goods_Storage bllstorage = new OA.BLL.OA_Goods_Storage();

		// Token: 0x04000971 RID: 2417
		private OA.Model.OA_Goods_Storage modelstorage = new OA.Model.OA_Goods_Storage();

		// Token: 0x04000972 RID: 2418
		private OA.BLL.OA_Department blldept = new OA.BLL.OA_Department();

		// Token: 0x04000973 RID: 2419
		private OA.BLL.OA_UserInfo bllUserinfo = new OA.BLL.OA_UserInfo();

		// Token: 0x04000974 RID: 2420
		private OA.Model.OA_UserInfo modelUserinfo = new OA.Model.OA_UserInfo();

		// Token: 0x04000975 RID: 2421
		private string _type = "";

		// Token: 0x04000976 RID: 2422
		private string _page = "1";

		// Token: 0x04000977 RID: 2423
		private string _idlist = "";

		// Token: 0x04000978 RID: 2424
		private string _strWhere = "1=1";

		// Token: 0x04000979 RID: 2425
		private int _pageSize = 15;

		// Token: 0x0400097A RID: 2426
		private StringBuilder sb = new StringBuilder();

		// Token: 0x0400097B RID: 2427
		private AdminCommonJC _ac = new AdminCommonJC();

		// Token: 0x020000C4 RID: 196
		public class FinanceTravels
		{
			// Token: 0x17000046 RID: 70
			// (get) Token: 0x0600044E RID: 1102 RVA: 0x00053C7C File Offset: 0x00051E7C
			// (set) Token: 0x0600044F RID: 1103 RVA: 0x00053C84 File Offset: 0x00051E84
			public string Content { get; set; }

			// Token: 0x17000047 RID: 71
			// (get) Token: 0x06000450 RID: 1104 RVA: 0x00053C8D File Offset: 0x00051E8D
			// (set) Token: 0x06000451 RID: 1105 RVA: 0x00053C95 File Offset: 0x00051E95
			public int totalPages { get; set; }

			// Token: 0x17000048 RID: 72
			// (get) Token: 0x06000452 RID: 1106 RVA: 0x00053C9E File Offset: 0x00051E9E
			// (set) Token: 0x06000453 RID: 1107 RVA: 0x00053CA6 File Offset: 0x00051EA6
			public int totalCount { get; set; }
		}
	}
}
