using System;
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
	// Token: 0x020000C1 RID: 193
	public class getGoodsStorage : IHttpHandler
	{
		// Token: 0x06000437 RID: 1079 RVA: 0x00051220 File Offset: 0x0004F420
		public void ProcessRequest(HttpContext context)
		{
			if (context.Request.QueryString["tp"] != null)
			{
				this._type = context.Request.QueryString["tp"];
			}
			string type;
			if ((type = this._type) != null)
			{
				if (type == "Storage")
				{
					this.GetStorageList(context);
					return;
				}
				if (!(type == "delop"))
				{
					return;
				}
				this.DeleteTraver(context);
			}
		}

		// Token: 0x06000438 RID: 1080 RVA: 0x00051294 File Offset: 0x0004F494
		private void GetStorageList(HttpContext context)
		{
			if (context.Request.QueryString["page"] != null)
			{
				this._page = context.Request.QueryString["page"].ToString();
			}
			if (!string.IsNullOrEmpty(context.Request.QueryString["s"]))
			{
				int.TryParse(context.Request.QueryString["s"], out this._pageSize);
			}
			getGoodsStorage.FinanceTravels financeTravels = new getGoodsStorage.FinanceTravels();
			this.GetStrWhere2(context);
			this.sb = new StringBuilder();
			foreach (object obj in GetRecordByPageOrder.GetListByPage("OA_Goods_Storage", this._pageSize, int.Parse(this._page), "*", this._strWhere, "CreateTime desc").Tables[0].Rows)
			{
				DataRow dataRow = (DataRow)obj;
				try
				{
					this.modelStorage = this.bllStorage.GetModel(int.Parse(dataRow["StorageID"].ToString()));
					this.modelUserinfo = this.bllUserinfo.GetModel(new Guid(dataRow["CreateUser"].ToString()));
					this.modelGoodsInfo = this.bllGoodsInfo.GetModel(int.Parse(dataRow["GoodsID"].ToString()));
					this.sb.Append("<tr>");
					this.sb.Append("<td><input name=\"chkItem1\" type=\"checkbox\" class=\"checkboxes\" value=\"" + dataRow["StorageID"].ToString() + "\" /></td>");
					this.sb.Append("<td>" + this.bllorder.GetOrderType(dataRow["StorageType"].ToString()) + "</td>");
					this.sb.Append("<td>" + this.modelGoodsInfo.GoodsName + "</td>");
					this.sb.Append("<td>" + dataRow["StorageCount"].ToString() + "</td>");
					this.sb.Append("<td>" + dataRow["BeforeCount"].ToString() + "</td>");
					this.sb.Append("<td>" + dataRow["AfterCount"].ToString() + "</td>");
					string cname = new OA.BLL.aspnet_Users().GetCName(new Guid(dataRow["CreateUser"].ToString()));
					this.sb.Append("<td class=\"hidden-xs\">" + cname + "</td>");
					this.sb.Append("<td>" + dataRow["CreateTime"].ToString() + "</td>");
					if (dataRow["IsChecked"].ToString() == "True")
					{
						this.sb.Append(string.Concat(new string[]
						{
							"<td><a href=\"javascript:UnShenhe('",
							dataRow["StorageID"].ToString(),
							"');\"><img src=\"",
							StringPlus.GetCheckOrUnCheckImage(dataRow["IsChecked"].ToString()),
							"\" style=\"border-width:0px;\"></a></td>"
						}));
						this.sb.Append("<td>" + this._ac.UserName + "</td>");
					}
					else
					{
						this.sb.Append(string.Concat(new string[]
						{
							"<td><a href=\"javascript:Shenhe('",
							dataRow["StorageID"].ToString(),
							"');\"><img src=\"",
							StringPlus.GetCheckOrUnCheckImage(dataRow["IsChecked"].ToString()),
							"\" style=\"border-width:0px;\"></a></td>"
						}));
						this.sb.Append("<td>未审核</td>");
					}
					this.sb.Append("<td><img src=\"" + StringPlus.GetCheckOrUnCheckImage(dataRow["IsOver"].ToString()) + "\" style=\"border-width:0px;\"></td>");
					this.sb.Append("</tr>");
				}
				catch (Exception)
				{
				}
			}
			context.Response.Clear();
			financeTravels.Content = this.sb.ToString();
			financeTravels.totalCount = GetRecordByPageOrder.GetCount("OA_Goods_Storage", this._strWhere);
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

		// Token: 0x06000439 RID: 1081 RVA: 0x000517B8 File Offset: 0x0004F9B8
		private void GetStrWhere2(HttpContext context)
		{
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

		// Token: 0x0600043A RID: 1082 RVA: 0x00051868 File Offset: 0x0004FA68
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
							this.modelStorage = this.bllStorage.GetModel(int.Parse(text2));
							if (this.modelStorage != null)
							{
								this.bllStorage.Delete(this.modelStorage.StorageID);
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

		// Token: 0x17000041 RID: 65
		// (get) Token: 0x0600043B RID: 1083 RVA: 0x00051A28 File Offset: 0x0004FC28
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x04000950 RID: 2384
		private OA.BLL.OA_Goods_GoodsInfo bllGoodsInfo = new OA.BLL.OA_Goods_GoodsInfo();

		// Token: 0x04000951 RID: 2385
		private OA.Model.OA_Goods_GoodsInfo modelGoodsInfo = new OA.Model.OA_Goods_GoodsInfo();

		// Token: 0x04000952 RID: 2386
		private OA.BLL.OA_Goods_Storage bllStorage = new OA.BLL.OA_Goods_Storage();

		// Token: 0x04000953 RID: 2387
		private OA.Model.OA_Goods_Storage modelStorage = new OA.Model.OA_Goods_Storage();

		// Token: 0x04000954 RID: 2388
		private OA.BLL.OA_Goods_StorageOrder bllorder = new OA.BLL.OA_Goods_StorageOrder();

		// Token: 0x04000955 RID: 2389
		private OA.Model.OA_Goods_StorageOrder modelorder = new OA.Model.OA_Goods_StorageOrder();

		// Token: 0x04000956 RID: 2390
		private OA.BLL.OA_Goods_StorageOrderInfos bllorderinfo = new OA.BLL.OA_Goods_StorageOrderInfos();

		// Token: 0x04000957 RID: 2391
		private OA.Model.OA_Goods_StorageOrderInfos modelorderinfo = new OA.Model.OA_Goods_StorageOrderInfos();

		// Token: 0x04000958 RID: 2392
		private OA.BLL.OA_UserInfo bllUserinfo = new OA.BLL.OA_UserInfo();

		// Token: 0x04000959 RID: 2393
		private OA.Model.OA_UserInfo modelUserinfo = new OA.Model.OA_UserInfo();

		// Token: 0x0400095A RID: 2394
		private string _type = "";

		// Token: 0x0400095B RID: 2395
		private string _page = "1";

		// Token: 0x0400095C RID: 2396
		private string _idlist = "";

		// Token: 0x0400095D RID: 2397
		private string _strWhere = "1=1";

		// Token: 0x0400095E RID: 2398
		private int _pageSize = 15;

		// Token: 0x0400095F RID: 2399
		private StringBuilder sb = new StringBuilder();

		// Token: 0x04000960 RID: 2400
		private AdminCommonJC _ac = new AdminCommonJC();

		// Token: 0x020000C2 RID: 194
		public class FinanceTravels
		{
			// Token: 0x17000042 RID: 66
			// (get) Token: 0x0600043D RID: 1085 RVA: 0x00051AF7 File Offset: 0x0004FCF7
			// (set) Token: 0x0600043E RID: 1086 RVA: 0x00051AFF File Offset: 0x0004FCFF
			public string Content { get; set; }

			// Token: 0x17000043 RID: 67
			// (get) Token: 0x0600043F RID: 1087 RVA: 0x00051B08 File Offset: 0x0004FD08
			// (set) Token: 0x06000440 RID: 1088 RVA: 0x00051B10 File Offset: 0x0004FD10
			public int totalPages { get; set; }

			// Token: 0x17000044 RID: 68
			// (get) Token: 0x06000441 RID: 1089 RVA: 0x00051B19 File Offset: 0x0004FD19
			// (set) Token: 0x06000442 RID: 1090 RVA: 0x00051B21 File Offset: 0x0004FD21
			public int totalCount { get; set; }
		}
	}
}
