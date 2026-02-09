using System;
using System.Collections.Generic;
using System.Data;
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
	// Token: 0x020000BD RID: 189
	public class getGoodsGoodsInfo : IHttpHandler
	{
		// Token: 0x0600040F RID: 1039 RVA: 0x0004C7F8 File Offset: 0x0004A9F8
		public void ProcessRequest(HttpContext context)
		{
			if (context.Request.QueryString["tp"] != null)
			{
				this._type = context.Request.QueryString["tp"];
			}
			string type;
			if ((type = this._type) != null)
			{
				if (type == "GoodsInfo")
				{
					this.GetGoodsInfoList(context);
					return;
				}
				if (type == "delop")
				{
					this.DeleteTraver(context);
					return;
				}
				if (type == "goodchoose")
				{
					this.GoodsChoose(context);
					return;
				}
				if (type == "info")
				{
					this.GetInfo(context);
					return;
				}
				if (!(type == "goodsrepair"))
				{
					return;
				}
				this.GoodsChooseRepair(context);
			}
		}

		// Token: 0x06000410 RID: 1040 RVA: 0x0004C8AC File Offset: 0x0004AAAC
		private void GetGoodsInfoList(HttpContext context)
		{
			if (context.Request.QueryString["page"] != null)
			{
				this._page = context.Request.QueryString["page"].ToString();
			}
			if (!string.IsNullOrEmpty(context.Request.Form["s"]))
			{
				int.TryParse(context.Request.Form["s"], out this._pageSize);
			}
			getGoodsGoodsInfo.FinanceTravels financeTravels = new getGoodsGoodsInfo.FinanceTravels();
			this.GetStrWhere3(context);
			this.sb = new StringBuilder();
			foreach (object obj in GetRecordByPageOrder.GetListByPage("OA_Goods_GoodsInfo", this._pageSize, int.Parse(this._page), "*", this._strWhere, "CreateTime desc").Tables[0].Rows)
			{
				DataRow dataRow = (DataRow)obj;
				try
				{
					this.modelGoodsInfo = this.bllGoodsInfo.GetModel(int.Parse(dataRow["GoodsID"].ToString()));
					this.modelUserinfo = this.bllUserinfo.GetModel(new Guid(dataRow["CreateUser"].ToString()));
					if (this.modelGoodsInfo != null)
					{
						this.sb.Append("<tr>");
						this.sb.Append("<td><input name=\"chkItem1\" type=\"checkbox\" class=\"checkboxes\" value=\"" + dataRow["GoodsID"].ToString() + "\" /></td>");
						this.sb.Append("<td>" + dataRow["GoodsNo"].ToString() + "</td>");
						this.sb.Append("<td><a href=\"#\">" + dataRow["GoodsName"].ToString() + "</a></td>");
						this.sb.Append("<td>" + dataRow["GoodPrice"].ToString() + "</td>");
						this.sb.Append("<td>" + dataRow["Specification"].ToString() + "</td>");
						this.sb.Append("<td>" + dataRow["Unit"].ToString() + "</td>");
						this.sb.Append("<td>" + dataRow["GoodsCount"].ToString() + "</td>");
						this.modelJC_Department = this.bllJC_Department.GetModel(int.Parse(dataRow["DeptID"].ToString()));
						if (this.modelJC_Department != null)
						{
							this.sb.Append("<td>" + this.modelJC_Department.DeptName + "</td>");
						}
						else
						{
							this.sb.Append("<td>-</td>");
						}
						this.sb.Append("<td>" + this.bllGoodsInfo.GetGoodStatus(dataRow["State"].ToString()) + "</td>");
						string cname = new OA.BLL.aspnet_Users().GetCName(new Guid(dataRow["CreateUser"].ToString()));
						this.sb.Append("<td class=\"hidden-xs\">" + cname + "</td>");
						this.sb.Append("<td>" + dataRow["CreateTime"].ToString() + "</td>");
						this.sb.Append("<td><a href=\"javascript:trverlEdit('" + dataRow["GoodsID"].ToString() + "');\">修改</a> | ");
						this.sb.Append("<a href=\"javascript:delbyid(" + dataRow["GoodsID"].ToString() + ");\">删除</a></td>");
						this.sb.Append("</tr>");
					}
					else
					{
						this.sb.Append("<tr class=\"gradeX\">");
						this.sb.Append("<td>&nbsp;</td>");
						this.sb.Append("<td><a href=\"#\">" + dataRow["GoodsName"].ToString() + "</a></td>");
						this.sb.Append("<td colspan=\"9\">未找到数据</td>");
						this.sb.Append("</tr>");
					}
				}
				catch (Exception)
				{
				}
			}
			context.Response.Clear();
			financeTravels.Content = this.sb.ToString();
			financeTravels.totalCount = GetRecordByPageOrder.GetCount("OA_Goods_GoodsInfo", this._strWhere);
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

		// Token: 0x06000411 RID: 1041 RVA: 0x0004CDF0 File Offset: 0x0004AFF0
		private void GetStrWhere3(HttpContext context)
		{
			this._strWhere = "AreaId=" + this._ac.modelAreaUser.ColumnID;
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
						this._strWhere = this._strWhere + " and GoodsNo like '" + str + "%'";
						return;
					}
					if (!(a2 == "2"))
					{
						return;
					}
					this._strWhere = this._strWhere + " and GoodsName like '%" + str + "%'";
				}
			}
		}

		// Token: 0x06000412 RID: 1042 RVA: 0x0004CF98 File Offset: 0x0004B198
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
							this.modelGoodsInfo = this.bllGoodsInfo.GetModel(int.Parse(text2));
							if (this.modelGoodsInfo != null)
							{
								this.bllGoodsInfo.Delete(this.modelGoodsInfo.GoodsID);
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

		// Token: 0x06000413 RID: 1043 RVA: 0x0004D158 File Offset: 0x0004B358
		private void GoodsChoose(HttpContext context)
		{
			if (context.Request.QueryString["page"] != null)
			{
				this._page = context.Request.QueryString["page"].ToString();
			}
			if (!string.IsNullOrEmpty(context.Request.QueryString["s"]))
			{
				int.TryParse(context.Request.QueryString["s"], out this._pageSize);
			}
			getGoodsGoodsInfo.FinanceTravels financeTravels = new getGoodsGoodsInfo.FinanceTravels();
			this.sb = new StringBuilder();
			this._strWhere = "State=1 and AreaID=" + this._ac.modelAreaUser.ColumnID;
			foreach (object obj in GetRecordByPageOrder.GetListByPage("OA_Goods_GoodsInfo", this._pageSize, int.Parse(this._page), "*", this._strWhere, "CreateTime desc").Tables[0].Rows)
			{
				DataRow dataRow = (DataRow)obj;
				try
				{
					this.sb.Append("<tr>");
					this.sb.Append("<td>" + dataRow["GoodsNo"].ToString() + "</td>");
					this.sb.Append("<td><a href=\"#\">" + dataRow["GoodsName"].ToString() + "</a></td>");
					this.sb.Append("<td>" + dataRow["Specification"].ToString() + "</td>");
					this.sb.Append("<td>" + dataRow["Unit"].ToString() + "</td>");
					this.sb.Append("<td>" + dataRow["GoodPrice"].ToString() + "</td>");
					this.sb.Append("<td>" + dataRow["GoodsCount"].ToString() + "</td>");
					this.sb.Append("<td><a href=\"javascript:Choose('" + dataRow["GoodsID"].ToString() + "');\">选择</a></td>");
					this.sb.Append("</tr>");
				}
				catch (Exception)
				{
				}
			}
			context.Response.Clear();
			financeTravels.Content = this.sb.ToString();
			financeTravels.totalCount = GetRecordByPageOrder.GetCount("OA_Goods_GoodsInfo", this._strWhere);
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

		// Token: 0x06000414 RID: 1044 RVA: 0x0004D494 File Offset: 0x0004B694
		private void GoodsChooseRepair(HttpContext context)
		{
			if (context.Request.QueryString["page"] != null)
			{
				this._page = context.Request.QueryString["page"].ToString();
			}
			if (!string.IsNullOrEmpty(context.Request.QueryString["s"]))
			{
				int.TryParse(context.Request.QueryString["s"], out this._pageSize);
			}
			getGoodsGoodsInfo.FinanceTravels financeTravels = new getGoodsGoodsInfo.FinanceTravels();
			this.sb = new StringBuilder();
			int num = -1;
			OA.BLL.JC_Department jc_Department = new OA.BLL.JC_Department();
			List<OA.Model.JC_Department> modelByUserId = jc_Department.GetModelByUserId(new Guid(this._ac.UserId));
			if (modelByUserId != null)
			{
				num = modelByUserId[0].ID;
			}
			this._strWhere = string.Concat(new object[]
			{
				"State=1 and AreaID=",
				this._ac.modelAreaUser.ColumnID,
				"and DeptID=",
				num
			});
			foreach (object obj in GetRecordByPageOrder.GetListByPage("OA_Goods_GoodsInfo", this._pageSize, int.Parse(this._page), "*", this._strWhere, "CreateTime desc").Tables[0].Rows)
			{
				DataRow dataRow = (DataRow)obj;
				try
				{
					this.sb.Append("<tr>");
					this.sb.Append("<td>" + dataRow["GoodsNo"].ToString() + "</td>");
					this.sb.Append("<td><a href=\"#\">" + dataRow["GoodsName"].ToString() + "</a></td>");
					this.sb.Append("<td>" + dataRow["Specification"].ToString() + "</td>");
					this.sb.Append("<td>" + dataRow["Unit"].ToString() + "</td>");
					this.sb.Append("<td>" + dataRow["GoodPrice"].ToString() + "</td>");
					this.sb.Append("<td>" + dataRow["GoodsCount"].ToString() + "</td>");
					this.sb.Append("<td><a href=\"javascript:Choose('" + dataRow["GoodsID"].ToString() + "');\">选择</a></td>");
					this.sb.Append("</tr>");
				}
				catch (Exception)
				{
				}
			}
			context.Response.Clear();
			financeTravels.Content = this.sb.ToString();
			financeTravels.totalCount = GetRecordByPageOrder.GetCount("OA_Goods_GoodsInfo", this._strWhere);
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

		// Token: 0x06000415 RID: 1045 RVA: 0x0004D834 File Offset: 0x0004BA34
		private void GetInfo(HttpContext context)
		{
			string text = context.Request.Form["id"].ToString();
			if (!string.IsNullOrEmpty(text))
			{
				this.modelGoodsInfo = this.bllGoodsInfo.GetModel(int.Parse(text));
				if (this.modelGoodsInfo != null)
				{
					new Json();
					context.Response.Write(string.Concat(new object[]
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
						"\"}"
					}));
					context.Response.End();
				}
			}
		}

		// Token: 0x17000039 RID: 57
		// (get) Token: 0x06000416 RID: 1046 RVA: 0x0004D974 File Offset: 0x0004BB74
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x04000925 RID: 2341
		private OA.BLL.OA_Goods_GoodsInfo bllGoodsInfo = new OA.BLL.OA_Goods_GoodsInfo();

		// Token: 0x04000926 RID: 2342
		private OA.Model.OA_Goods_GoodsInfo modelGoodsInfo = new OA.Model.OA_Goods_GoodsInfo();

		// Token: 0x04000927 RID: 2343
		private OA.BLL.UserInfos bllUserinfo = new OA.BLL.UserInfos();

		// Token: 0x04000928 RID: 2344
		private OA.Model.UserInfos modelUserinfo = new OA.Model.UserInfos();

		// Token: 0x04000929 RID: 2345
		private OA.BLL.OA_Department blldept = new OA.BLL.OA_Department();

		// Token: 0x0400092A RID: 2346
		private OA.Model.OA_Department modeldept = new OA.Model.OA_Department();

		// Token: 0x0400092B RID: 2347
		private OA.BLL.JC_Department bllJC_Department = new OA.BLL.JC_Department();

		// Token: 0x0400092C RID: 2348
		private OA.Model.JC_Department modelJC_Department = new OA.Model.JC_Department();

		// Token: 0x0400092D RID: 2349
		private OA.BLL.OA_Goods_Apply bllapply = new OA.BLL.OA_Goods_Apply();

		// Token: 0x0400092E RID: 2350
		private OA.Model.OA_Goods_Apply modelapply = new OA.Model.OA_Goods_Apply();

		// Token: 0x0400092F RID: 2351
		private OA.BLL.OA_Goods_ApplyInfos bllappinfo = new OA.BLL.OA_Goods_ApplyInfos();

		// Token: 0x04000930 RID: 2352
		private OA.Model.OA_Goods_ApplyInfos modelappinfo = new OA.Model.OA_Goods_ApplyInfos();

		// Token: 0x04000931 RID: 2353
		private string _type = "";

		// Token: 0x04000932 RID: 2354
		private string _page = "1";

		// Token: 0x04000933 RID: 2355
		private string _idlist = "";

		// Token: 0x04000934 RID: 2356
		private string _strWhere = "1=1";

		// Token: 0x04000935 RID: 2357
		private int _pageSize = 15;

		// Token: 0x04000936 RID: 2358
		private StringBuilder sb = new StringBuilder();

		// Token: 0x04000937 RID: 2359
		private AdminCommonJC _ac = new AdminCommonJC();

		// Token: 0x020000BE RID: 190
		public class FinanceTravels
		{
			// Token: 0x1700003A RID: 58
			// (get) Token: 0x06000418 RID: 1048 RVA: 0x0004DA59 File Offset: 0x0004BC59
			// (set) Token: 0x06000419 RID: 1049 RVA: 0x0004DA61 File Offset: 0x0004BC61
			public string Content { get; set; }

			// Token: 0x1700003B RID: 59
			// (get) Token: 0x0600041A RID: 1050 RVA: 0x0004DA6A File Offset: 0x0004BC6A
			// (set) Token: 0x0600041B RID: 1051 RVA: 0x0004DA72 File Offset: 0x0004BC72
			public int totalPages { get; set; }

			// Token: 0x1700003C RID: 60
			// (get) Token: 0x0600041C RID: 1052 RVA: 0x0004DA7B File Offset: 0x0004BC7B
			// (set) Token: 0x0600041D RID: 1053 RVA: 0x0004DA83 File Offset: 0x0004BC83
			public int totalCount { get; set; }
		}
	}
}
