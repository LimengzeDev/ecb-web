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
	// Token: 0x020000BA RID: 186
	public class getGoodsApply : IHttpHandler
	{
		// Token: 0x060003F6 RID: 1014 RVA: 0x00049930 File Offset: 0x00047B30
		public void ProcessRequest(HttpContext context)
		{
			if (context.Request.QueryString["tp"] != null)
			{
				this._type = context.Request.QueryString["tp"];
			}
			string type;
			if ((type = this._type) != null)
			{
				if (type == "Apply")
				{
					this.GetApplyList(context);
					return;
				}
				if (type == "getapplyinfo")
				{
					this.GetApplyInfoList(context);
					return;
				}
				if (type == "add")
				{
					this.Add(context);
					return;
				}
				if (type == "delop")
				{
					this.DeleteTraver(context);
					return;
				}
				if (!(type == "check"))
				{
					return;
				}
				this.travelcheck(context);
			}
		}

		// Token: 0x060003F7 RID: 1015 RVA: 0x000499E4 File Offset: 0x00047BE4
		private void GetApplyList(HttpContext context)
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
			getGoodsApply.FinanceTravels financeTravels = new getGoodsApply.FinanceTravels();
			string text3 = "";
			string a;
			if ((a = context.Request.QueryString["show"]) != null)
			{
				if (a == "my")
				{
					text3 = "my";
					this._strWhere = "CreateUser='" + this._ac.UserId + "'";
					goto IL_14B;
				}
				if (a == "shenhe")
				{
					text3 = "shenhe";
					this._strWhere = "CheckUser='" + this._ac.UserId + "'";
					goto IL_14B;
				}
			}
			text3 = "my";
			this._strWhere = "CreateUser='" + this._ac.UserId + "'";
			IL_14B:
			this.GetStrWhere2(context);
			this.sb = new StringBuilder();
			foreach (object obj in GetRecordByPageOrder.GetListByPage("OA_Goods_Apply", this._pageSize, int.Parse(this._page), "*", this._strWhere, "ApplyNo desc").Tables[0].Rows)
			{
				DataRow dataRow = (DataRow)obj;
				try
				{
					this.sb.Append("<tr>");
					this.sb.Append("<td><input name=\"chkItem1\" type=\"checkbox\" class=\"checkboxes\" value=\"" + dataRow["ApplyID"].ToString() + "\" /></td>");
					this.sb.Append("<td>" + dataRow["ApplyNo"].ToString() + "</td>");
					this.sb.Append("<td>" + dataRow["ApplyName"].ToString() + "</td>");
					this.sb.Append("<td>" + dataRow["UserName"].ToString() + "</td>");
					this.sb.Append("<td>" + dataRow["DeptName"].ToString() + "</td>");
					this.sb.Append("<td>" + dataRow["CreateTime"].ToString() + "</td>");
					this.sb.Append("<td>" + dataRow["TotalPrice"].ToString() + "</td>");
					this.sb.Append("<td><img src=\"" + StringPlus.GetCheckOrUnCheckImage(dataRow["IsCheck"].ToString()) + "\" style=\"border-width:0px;\" /></td>");
					this.sb.Append("<td>" + this.bllapply.GetStatus(dataRow["Status"].ToString(), true) + "</td>");
					if (text3.Equals("my"))
					{
						if (dataRow["IsCheck"].ToString().ToLower() == "false")
						{
							this.sb.Append(string.Concat(new string[]
							{
								"<td><a href=\"goods_apply_cu.aspx?ctlId=btnEdit&MenuId=",
								text,
								"&id=",
								dataRow["ApplyID"].ToString(),
								"\">修改</a> | "
							}));
							this.sb.Append("<a href=\"javascript:delbyid(" + dataRow["ApplyID"].ToString() + ");\">删除</a></td>");
						}
						else
						{
							this.sb.Append("<td><a href=\"javascript:delbyid(" + dataRow["ApplyID"].ToString() + ");\">删除</a></td>");
						}
					}
					else if (dataRow["IsCheck"].ToString().ToLower() == "false")
					{
						this.sb.Append(string.Concat(new string[]
						{
							"<td><a href=\"goods_apply_check.aspx?t=",
							text2,
							"&ctlId=btnCheck&MenuId=",
							text,
							"&id=",
							dataRow["ApplyID"].ToString(),
							"\">审核</a></td>"
						}));
					}
					else
					{
						this.sb.Append(string.Concat(new string[]
						{
							"<td><a href=\"goods_apply_check.aspx?t=",
							text2,
							"&ctlId=btnShow&MenuId=",
							text,
							"&id=",
							dataRow["ApplyID"].ToString(),
							"\">查看</a>"
						}));
						if (dataRow["Status"].ToString().Equals("1"))
						{
							this.sb.Append(string.Concat(new string[]
							{
								" | <a href=\"Goods_StorageOrder_cu.aspx?t=",
								text2,
								"&ctlId=btnAddStorage&MenuId=",
								text,
								"&applyid=",
								dataRow["ApplyID"].ToString(),
								"\">转为入库单</a>"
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
			financeTravels.totalCount = GetRecordByPageOrder.GetCount("OA_Goods_Apply", this._strWhere);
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

		// Token: 0x060003F8 RID: 1016 RVA: 0x0004A0A0 File Offset: 0x000482A0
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
					if (a2 == "1")
					{
						this._strWhere = this._strWhere + " and ApplyNo like '" + str + "%'";
						return;
					}
					if (!(a2 == "2"))
					{
						return;
					}
					this._strWhere = this._strWhere + " and ApplyName like '%" + str + "%'";
				}
			}
		}

		// Token: 0x060003F9 RID: 1017 RVA: 0x0004A220 File Offset: 0x00048420
		private void GetApplyInfoList(HttpContext context)
		{
			this.sb = new StringBuilder();
			new Json();
			string text = context.Request.QueryString["id"];
			if (DataSecurity.IsNumber(text))
			{
				this.modelapply = this.bllapply.GetModel(int.Parse(text));
				if (this.modelapply != null)
				{
					this.sb.Append("{\"data\":[");
					foreach (object obj in this.bllappinfo.GetList("ApplyNo='" + this.modelapply.ApplyNo + "'").Tables[0].Rows)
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

		// Token: 0x060003FA RID: 1018 RVA: 0x0004A4A0 File Offset: 0x000486A0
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
							this.modelapply = this.bllapply.GetModel(int.Parse(text2));
							if (this.modelapply != null && !this.modelapply.IsCheck)
							{
								this.bllapply.DeleteApplyInfos(this.modelapply.ApplyID);
								this.bllapply.Delete(this.modelapply.ApplyID);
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

		// Token: 0x060003FB RID: 1019 RVA: 0x0004A688 File Offset: 0x00048888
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
			else
			{
				AdminHomePage.Receive receive = JsonConvert.DeserializeObject<AdminHomePage.Receive>(text4);
				text4 = receive.UserId;
			}
			string text5 = context.Request.Form["Text4"];
			if (string.IsNullOrEmpty(text5))
			{
				text5 = "";
			}
			try
			{
				string text6 = context.Request.QueryString["id"];
				List<OA.Model.JC_Department> modelByUserId = this.bllDept.GetModelByUserId(new Guid(this._ac.UserId));
				if (text6.Equals("") || text6.ToLower().Equals("false"))
				{
					this.modelapply = new OA.Model.OA_Goods_Apply();
					string autoNumber = GetRecordByPageOrder.GetAutoNumber("SG", "OA_Goods_Apply", "ApplyNo");
					this.modelapply.ApplyNo = autoNumber;
					this.modelapply.CreateUser = new Guid(this._ac.UserId);
				}
				else
				{
					this.modelapply = this.bllapply.GetModel(int.Parse(text6));
				}
				this.modelapply.CreateTime = new DateTime?(DateTime.Now);
				this.modelapply.UserName = text2;
				if (modelByUserId != null && modelByUserId.Count > 0)
				{
					this.modelapply.DeptID = new int?(modelByUserId[0].ID);
					this.modelapply.DeptName = modelByUserId[0].DeptName;
				}
				this.modelapply.ApplyName = text;
				this.modelapply.PlanTime = new DateTime?(DateTime.Parse(text3));
				this.modelapply.ApplyMarks = text5;
				this.modelapply.Status = new int?(0);
				this.modelapply.CheckUser = new Guid(text4);
				this.modelapply.IsCheck = false;
				this.modelapply.AreaId = new int?(this._ac.modelAreaUser.ColumnID);
				this.modelapply.AreaPath = this._ac.modelAreaUser.ColumnPath;
				bool flag = false;
				if (text6.Equals("") || text6.ToLower().Equals("false"))
				{
					int num = this.bllapply.Add(this.modelapply);
					if (num > 0)
					{
						flag = true;
						this.modelapply.ApplyID = num;
					}
				}
				else
				{
					flag = this.bllapply.Update(this.modelapply);
				}
				int num2 = 0;
				decimal num3 = 0m;
				if (flag)
				{
					if (this.bllappinfo.GetRecordCount("ApplyNo='" + this.modelapply.ApplyNo + "'") > 0)
					{
						GetRecordByPageOrder.DeleteAll("OA_Goods_ApplyInfos", "ApplyNo='" + this.modelapply.ApplyNo + "'");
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
							if (DataSecurity.IsNumber(text9) && DataSecurity.IsNumber(text10))
							{
								this.modelGoodsInfo = this.bllGoodsInfo.GetModel(int.Parse(text9));
								if (this.modelGoodsInfo != null)
								{
									this.modelappinfo = new OA.Model.OA_Goods_ApplyInfos();
									this.modelappinfo.ApplyNo = this.modelapply.ApplyNo;
									this.modelappinfo.GoodsID = new int?(this.modelGoodsInfo.GoodsID);
									this.modelappinfo.GoodsCount = new int?(int.Parse(text10));
									this.modelappinfo.GoodsPrice = this.modelGoodsInfo.GoodPrice;
									OA.Model.OA_Goods_ApplyInfos oa_Goods_ApplyInfos = this.modelappinfo;
									int? goodsCount = this.modelappinfo.GoodsCount;
									decimal? goodsPrice = this.modelappinfo.GoodsPrice;
									oa_Goods_ApplyInfos.TotalPrice = ((goodsCount != null & goodsPrice != null) ? new decimal?(goodsCount.GetValueOrDefault() * goodsPrice.GetValueOrDefault()) : null);
									this.modelappinfo.CreateTime = new DateTime?(DateTime.Now);
									this.modelappinfo.CreateUser = new Guid(this._ac.UserId);
									if (this.bllappinfo.Add(this.modelappinfo) > 0)
									{
										num2 += this.modelappinfo.GoodsCount.Value;
										num3 += this.modelappinfo.TotalPrice.Value;
									}
								}
							}
						}
					}
				}
				this.modelapply.TotalCount = new int?(num2);
				this.modelapply.TotalPrice = new decimal?(num3);
				this.bllapply.Update(this.modelapply);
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

		// Token: 0x060003FC RID: 1020 RVA: 0x0004AD40 File Offset: 0x00048F40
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
							this.modelapply = this.bllapply.GetModel(int.Parse(text2));
							if (this._ac.UserId.Equals(this.modelapply.CheckUser.ToString()))
							{
								string text3 = context.Request.Form["action"];
								string a;
								if ((a = text3) != null)
								{
									if (!(a == "shenhe"))
									{
										if (a == "unshenhe")
										{
											this.modelapply.IsCheck = false;
											this.modelapply.Status = new int?(-1);
											this.modelapply.CheckTime = new DateTime?(DateTime.Now);
											this.modelapply.Remark = remark;
											this.bllapply.Update(this.modelapply);
											text += "取消审核成功。<br />";
										}
									}
									else
									{
										this.modelapply.IsCheck = true;
										this.modelapply.Status = new int?(1);
										this.modelapply.CheckTime = new DateTime?(DateTime.Now);
										this.modelapply.Remark = remark;
										this.bllapply.Update(this.modelapply);
										text += " 审核成功。<br />";
									}
								}
							}
							else
							{
								text = text + this.modelapply.ApplyName + " 审核失败，您没有这个权限。<br />";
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

		// Token: 0x17000034 RID: 52
		// (get) Token: 0x060003FD RID: 1021 RVA: 0x0004AFD8 File Offset: 0x000491D8
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x04000902 RID: 2306
		private OA.BLL.OA_Goods_GoodsInfo bllGoodsInfo = new OA.BLL.OA_Goods_GoodsInfo();

		// Token: 0x04000903 RID: 2307
		private OA.Model.OA_Goods_GoodsInfo modelGoodsInfo = new OA.Model.OA_Goods_GoodsInfo();

		// Token: 0x04000904 RID: 2308
		private OA.BLL.OA_Goods_Apply bllapply = new OA.BLL.OA_Goods_Apply();

		// Token: 0x04000905 RID: 2309
		private OA.Model.OA_Goods_Apply modelapply = new OA.Model.OA_Goods_Apply();

		// Token: 0x04000906 RID: 2310
		private OA.BLL.OA_Goods_ApplyInfos bllappinfo = new OA.BLL.OA_Goods_ApplyInfos();

		// Token: 0x04000907 RID: 2311
		private OA.Model.OA_Goods_ApplyInfos modelappinfo = new OA.Model.OA_Goods_ApplyInfos();

		// Token: 0x04000908 RID: 2312
		private OA.BLL.JC_Department bllDept = new OA.BLL.JC_Department();

		// Token: 0x04000909 RID: 2313
		private OA.BLL.OA_UserInfo bllUserinfo = new OA.BLL.OA_UserInfo();

		// Token: 0x0400090A RID: 2314
		private OA.Model.OA_UserInfo modelUserinfo = new OA.Model.OA_UserInfo();

		// Token: 0x0400090B RID: 2315
		private string _type = "";

		// Token: 0x0400090C RID: 2316
		private string _page = "1";

		// Token: 0x0400090D RID: 2317
		private string _idlist = "";

		// Token: 0x0400090E RID: 2318
		private string _strWhere = "1=1";

		// Token: 0x0400090F RID: 2319
		private int _pageSize = 15;

		// Token: 0x04000910 RID: 2320
		private StringBuilder sb = new StringBuilder();

		// Token: 0x04000911 RID: 2321
		private AdminCommonJC _ac = new AdminCommonJC();

		// Token: 0x020000BB RID: 187
		public class FinanceTravels
		{
			// Token: 0x17000035 RID: 53
			// (get) Token: 0x060003FF RID: 1023 RVA: 0x0004B09C File Offset: 0x0004929C
			// (set) Token: 0x06000400 RID: 1024 RVA: 0x0004B0A4 File Offset: 0x000492A4
			public string Content { get; set; }

			// Token: 0x17000036 RID: 54
			// (get) Token: 0x06000401 RID: 1025 RVA: 0x0004B0AD File Offset: 0x000492AD
			// (set) Token: 0x06000402 RID: 1026 RVA: 0x0004B0B5 File Offset: 0x000492B5
			public int totalPages { get; set; }

			// Token: 0x17000037 RID: 55
			// (get) Token: 0x06000403 RID: 1027 RVA: 0x0004B0BE File Offset: 0x000492BE
			// (set) Token: 0x06000404 RID: 1028 RVA: 0x0004B0C6 File Offset: 0x000492C6
			public int totalCount { get; set; }
		}
	}
}
