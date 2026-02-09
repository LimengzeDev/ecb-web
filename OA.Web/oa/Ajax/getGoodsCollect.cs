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
	// Token: 0x020000BC RID: 188
	public class getGoodsCollect : IHttpHandler
	{
		// Token: 0x06000406 RID: 1030 RVA: 0x0004B0D8 File Offset: 0x000492D8
		public void ProcessRequest(HttpContext context)
		{
			if (context.Request.QueryString["tp"] != null)
			{
				this._type = context.Request.QueryString["tp"];
			}
			string type;
			if ((type = this._type) != null)
			{
				if (type == "collect")
				{
					this.GetCollectList(context);
					return;
				}
				if (type == "getcollectinfo")
				{
					this.GetCollectInfoList(context);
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
				if (!(type == "travelcheck"))
				{
					return;
				}
				this.travelcheck(context);
			}
		}

		// Token: 0x06000407 RID: 1031 RVA: 0x0004B18C File Offset: 0x0004938C
		private void GetCollectList(HttpContext context)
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
			this.sb = new StringBuilder();
			this.GetStrWhere2(context);
			foreach (object obj in GetRecordByPageOrder.GetListByPage("OA_Goods_Collect", this._pageSize, int.Parse(this._page), "*", this._strWhere, "CollectNo desc").Tables[0].Rows)
			{
				DataRow dataRow = (DataRow)obj;
				try
				{
					this.sb.Append("<tr>");
					this.sb.Append("<td><input name=\"chkItem1\" type=\"checkbox\" class=\"checkboxes\" value=\"" + dataRow["CollectID"].ToString() + "\" /></td>");
					this.sb.Append("<td>" + dataRow["CollectNo"].ToString() + "</td>");
					this.sb.Append("<td>" + dataRow["CollectName"].ToString() + "</td>");
					this.sb.Append("<td>" + dataRow["UserName"].ToString() + "</td>");
					this.sb.Append("<td>" + dataRow["DeptName"].ToString() + "</td>");
					this.sb.Append("<td>" + dataRow["CreateTime"].ToString() + "</td>");
					this.sb.Append("<td>" + dataRow["TotalPrice"].ToString() + "</td>");
					this.sb.Append("<td><img src=\"" + StringPlus.GetCheckOrUnCheckImage(dataRow["IsCheck"].ToString()) + "\" style=\"border-width:0px;\" /></td>");
					this.sb.Append("<td>" + this.bllcollect.GetStatus(dataRow["Status"].ToString(), true) + "</td>");
					if (text2.Equals("my"))
					{
						if (dataRow["IsCheck"].ToString().ToLower() == "false")
						{
							this.sb.Append(string.Concat(new string[]
							{
								"<td><a href=\"goods_collect_cu.aspx?ctlId=btnEdit&MenuId=",
								text,
								"&id=",
								dataRow["CollectID"].ToString(),
								"\">修改</a> | "
							}));
							this.sb.Append("<a href=\"javascript:delbyid(" + dataRow["CollectID"].ToString() + ");\">删除</a></td>");
						}
						else
						{
							this.sb.Append("<td><a href=\"javascript:delbyid(" + dataRow["CollectID"].ToString() + ");\">删除</a></td>");
						}
					}
					else if (dataRow["IsCheck"].ToString().ToLower() == "false")
					{
						this.sb.Append(string.Concat(new string[]
						{
							"<td><a href=\"goods_collect_check.aspx?ctlId=btnCheck&MenuId=",
							text,
							"&id=",
							dataRow["CollectID"].ToString(),
							"\">审核</a></td>"
						}));
					}
					else
					{
						this.sb.Append(string.Concat(new string[]
						{
							"<td><a href=\"goods_collect_check.aspx?ctlId=btnLook&MenuId=",
							text,
							"&id=",
							dataRow["CollectID"].ToString(),
							"\">查看</a>"
						}));
						if (dataRow["Status"].ToString().Equals("1"))
						{
							this.sb.Append(string.Concat(new string[]
							{
								" | <a href=\"Goods_StorageOrder_cu.aspx?ctlId=btnZCK&MenuId=",
								text,
								"&collectid=",
								dataRow["CollectID"].ToString(),
								"\">转为出库单</a>"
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
			modelList.Content = this.sb.ToString();
			modelList.totalCount = GetRecordByPageOrder.GetCount("OA_Goods_Collect", this._strWhere);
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

		// Token: 0x06000408 RID: 1032 RVA: 0x0004B800 File Offset: 0x00049A00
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
						this._strWhere = this._strWhere + " and CollectNo like '" + str + "%'";
						return;
					}
					if (!(a2 == "2"))
					{
						return;
					}
					this._strWhere = this._strWhere + " and CollectName like '%" + str + "%'";
				}
			}
		}

		// Token: 0x06000409 RID: 1033 RVA: 0x0004B980 File Offset: 0x00049B80
		private void GetCollectInfoList(HttpContext context)
		{
			this.sb = new StringBuilder();
			new Json();
			string text = context.Request.QueryString["id"];
			if (DataSecurity.IsNumber(text))
			{
				this.modelcollect = this.bllcollect.GetModel(int.Parse(text));
				if (this.modelcollect != null)
				{
					this.sb.Append("{\"data\":[");
					foreach (object obj in this.bllcollectinfo.GetList("CollectNo='" + this.modelcollect.CollectNo + "'").Tables[0].Rows)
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

		// Token: 0x0600040A RID: 1034 RVA: 0x0004BC00 File Offset: 0x00049E00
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
							this.modelcollect = this.bllcollect.GetModel(int.Parse(text2));
							if (this.modelcollect != null && !this.modelcollect.IsCheck)
							{
								this.bllcollect.DeleteCollectInfos(this.modelcollect.CollectID);
								this.bllcollect.Delete(this.modelcollect.CollectID);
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

		// Token: 0x0600040B RID: 1035 RVA: 0x0004BDE8 File Offset: 0x00049FE8
		private void Add(HttpContext context)
		{
			AdminHomePage.OperateResult operateResult = new AdminHomePage.OperateResult();
			string value = context.Request.Form["txtCollectNo"];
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
			string text2 = context.Request.Form["txtCollectName"];
			if (string.IsNullOrEmpty(text2))
			{
				text2 = "";
			}
			string value3 = context.Request.Form["hdCollectUserId"];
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
				if (text6.Equals("") || text6.ToLower().Equals("false"))
				{
					this.modelcollect = new OA.Model.OA_Goods_Collect();
					string autoNumber = GetRecordByPageOrder.GetAutoNumber("LY", "OA_Goods_Collect", "CollectNo");
					this.modelcollect.CollectNo = autoNumber;
					this.modelcollect.CreateUser = new Guid(this._ac.UserId);
				}
				else
				{
					this.modelcollect = this.bllcollect.GetModel(int.Parse(text6));
				}
				this.modelcollect.CreateTime = new DateTime?(DateTime.Now);
				this.modelcollect.UserName = text2;
				OA.BLL.JC_Department jc_Department = new OA.BLL.JC_Department();
				List<OA.Model.JC_Department> modelByUserId = jc_Department.GetModelByUserId(new Guid(this._ac.UserId));
				if (modelByUserId != null)
				{
					this.modelcollect.DeptID = new int?(modelByUserId[0].ID);
					this.modelcollect.DeptName = modelByUserId[0].DeptName;
				}
				this.modelcollect.CollectName = text;
				this.modelcollect.PlanTime = new DateTime?(DateTime.Parse(text3));
				this.modelcollect.CollectMarks = text5;
				this.modelcollect.Status = new int?(0);
				this.modelcollect.CheckUser = new Guid(text4);
				this.modelcollect.IsCheck = false;
				this.modelcollect.AreaId = new int?(this._ac.modelAreaUser.ColumnID);
				this.modelcollect.AreaPath = this._ac.modelAreaUser.ColumnPath;
				bool flag = false;
				if (text6.Equals("") || text6.ToLower().Equals("false"))
				{
					int num = this.bllcollect.Add(this.modelcollect);
					if (num > 0)
					{
						flag = true;
						this.modelcollect.CollectID = num;
					}
				}
				else
				{
					flag = this.bllcollect.Update(this.modelcollect);
				}
				int num2 = 0;
				decimal num3 = 0m;
				if (flag)
				{
					if (this.bllcollectinfo.GetRecordCount("CollectNo='" + this.modelcollect.CollectNo + "'") > 0)
					{
						GetRecordByPageOrder.DeleteAll("OA_Goods_CollectInfos", "CollectNo='" + this.modelcollect.CollectNo + "'");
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
									this.modelcollectinfo = new OA.Model.OA_Goods_CollectInfos();
									this.modelcollectinfo.CollectNo = this.modelcollect.CollectNo;
									this.modelcollectinfo.GoodsID = new int?(this.modelGoodsInfo.GoodsID);
									this.modelcollectinfo.GoodsCount = new int?(int.Parse(text10));
									this.modelcollectinfo.GoodsPrice = this.modelGoodsInfo.GoodPrice;
									OA.Model.OA_Goods_CollectInfos oa_Goods_CollectInfos = this.modelcollectinfo;
									int? goodsCount = this.modelcollectinfo.GoodsCount;
									decimal? goodsPrice = this.modelcollectinfo.GoodsPrice;
									oa_Goods_CollectInfos.TotalPrice = ((goodsCount != null & goodsPrice != null) ? new decimal?(goodsCount.GetValueOrDefault() * goodsPrice.GetValueOrDefault()) : null);
									this.modelcollectinfo.CreateTime = new DateTime?(DateTime.Now);
									this.modelcollectinfo.CreateUser = new Guid(this._ac.UserId);
									if (this.bllcollectinfo.Add(this.modelcollectinfo) > 0)
									{
										num2 += this.modelcollectinfo.GoodsCount.Value;
										num3 += this.modelcollectinfo.TotalPrice.Value;
									}
								}
							}
						}
					}
				}
				this.modelcollect.TotalCount = new int?(num2);
				this.modelcollect.TotalPrice = new decimal?(num3);
				this.bllcollect.Update(this.modelcollect);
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

		// Token: 0x0600040C RID: 1036 RVA: 0x0004C49C File Offset: 0x0004A69C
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
							this.modelcollect = this.bllcollect.GetModel(int.Parse(text2));
							if (this._ac.UserId.Equals(this.modelcollect.CheckUser.ToString()))
							{
								string text3 = context.Request.Form["action"];
								string a;
								if ((a = text3) != null)
								{
									if (!(a == "shenhe"))
									{
										if (a == "unshenhe")
										{
											this.modelcollect.IsCheck = false;
											this.modelcollect.Status = new int?(-1);
											this.modelcollect.CheckTime = new DateTime?(DateTime.Now);
											this.modelcollect.Remark = remark;
											this.bllcollect.Update(this.modelcollect);
											text += "取消审核成功。<br />";
										}
									}
									else
									{
										this.modelcollect.IsCheck = true;
										this.modelcollect.Status = new int?(1);
										this.modelcollect.CheckTime = new DateTime?(DateTime.Now);
										this.modelcollect.Remark = remark;
										this.bllcollect.Update(this.modelcollect);
										text += " 审核成功。<br />";
									}
								}
							}
							else
							{
								text = text + this.modelcollect.CollectName + " 审核失败，您没有这个权限。<br />";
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

		// Token: 0x17000038 RID: 56
		// (get) Token: 0x0600040D RID: 1037 RVA: 0x0004C734 File Offset: 0x0004A934
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x04000915 RID: 2325
		private OA.BLL.OA_Goods_GoodsInfo bllGoodsInfo = new OA.BLL.OA_Goods_GoodsInfo();

		// Token: 0x04000916 RID: 2326
		private OA.Model.OA_Goods_GoodsInfo modelGoodsInfo = new OA.Model.OA_Goods_GoodsInfo();

		// Token: 0x04000917 RID: 2327
		private OA.BLL.OA_Goods_Collect bllcollect = new OA.BLL.OA_Goods_Collect();

		// Token: 0x04000918 RID: 2328
		private OA.Model.OA_Goods_Collect modelcollect = new OA.Model.OA_Goods_Collect();

		// Token: 0x04000919 RID: 2329
		private OA.BLL.OA_Goods_CollectInfos bllcollectinfo = new OA.BLL.OA_Goods_CollectInfos();

		// Token: 0x0400091A RID: 2330
		private OA.Model.OA_Goods_CollectInfos modelcollectinfo = new OA.Model.OA_Goods_CollectInfos();

		// Token: 0x0400091B RID: 2331
		private OA.BLL.OA_Department blldept = new OA.BLL.OA_Department();

		// Token: 0x0400091C RID: 2332
		private OA.BLL.OA_UserInfo bllUserinfo = new OA.BLL.OA_UserInfo();

		// Token: 0x0400091D RID: 2333
		private OA.Model.OA_UserInfo modelUserinfo = new OA.Model.OA_UserInfo();

		// Token: 0x0400091E RID: 2334
		private AdminCommonJC _ac = new AdminCommonJC();

		// Token: 0x0400091F RID: 2335
		private string _type = "";

		// Token: 0x04000920 RID: 2336
		private string _page = "1";

		// Token: 0x04000921 RID: 2337
		private string _idlist = "";

		// Token: 0x04000922 RID: 2338
		private string _strWhere = "1=1";

		// Token: 0x04000923 RID: 2339
		private int _pageSize = 15;

		// Token: 0x04000924 RID: 2340
		private StringBuilder sb = new StringBuilder();
	}
}
