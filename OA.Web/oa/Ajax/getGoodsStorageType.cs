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
	// Token: 0x020000C5 RID: 197
	public class getGoodsStorageType : IHttpHandler
	{
		// Token: 0x06000455 RID: 1109 RVA: 0x00053CB8 File Offset: 0x00051EB8
		public void ProcessRequest(HttpContext context)
		{
			if (context.Request.QueryString["tp"] != null)
			{
				this._type = context.Request.QueryString["tp"];
			}
			string type;
			if ((type = this._type) != null)
			{
				if (type == "StorageType")
				{
					this.GetStorageTypeList(context);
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

		// Token: 0x06000456 RID: 1110 RVA: 0x00053D40 File Offset: 0x00051F40
		private void GetStorageTypeList(HttpContext context)
		{
			if (context.Request.QueryString["page"] != null)
			{
				this._page = context.Request.QueryString["page"].ToString();
			}
			if (!string.IsNullOrEmpty(context.Request.QueryString["s"]))
			{
				int.TryParse(context.Request.QueryString["s"], out this._pageSize);
			}
			getGoodsStorageType.FinanceTravels financeTravels = new getGoodsStorageType.FinanceTravels();
			this.GetStrWhere2(context);
			this.sb = new StringBuilder();
			foreach (object obj in GetRecordByPageOrder.GetListByPage("OA_Goods_StorageType", this._pageSize, int.Parse(this._page), "*", this._strWhere, "CreateTime desc").Tables[0].Rows)
			{
				DataRow dataRow = (DataRow)obj;
				try
				{
					this.modelStorageType = this.bllStorageType.GetModel(int.Parse(dataRow["StorageTypeID"].ToString()));
					this.modelUserinfo = this.bllUserinfo.GetModel(new Guid(dataRow["CreateUser"].ToString()));
					if (this.modelStorageType != null)
					{
						this.sb.Append("<tr>");
						this.sb.Append("<td><input name=\"chkItem1\" type=\"checkbox\" class=\"checkboxes\" value=\"" + dataRow["StorageTypeID"].ToString() + "\" /></td>");
						this.sb.Append("<td>" + dataRow["StorTypeName"].ToString() + "</td>");
						this.sb.Append("<td>" + this.bllStorageType.GetStorageType(dataRow["StorModule"].ToString()) + "</td>");
						if (dataRow["IsUsed"].ToString() == "True")
						{
							this.sb.Append(string.Concat(new string[]
							{
								"<td><a href=\"javascript:UnShenhe('",
								dataRow["StorageTypeID"].ToString(),
								"');\"><img src=\"",
								StringPlus.GetCheckOrUnCheckImage(dataRow["IsUsed"].ToString()),
								"\" style=\"border-width:0px;\"></a></td>"
							}));
						}
						else
						{
							this.sb.Append(string.Concat(new string[]
							{
								"<td><a href=\"javascript:Shenhe('",
								dataRow["StorageTypeID"].ToString(),
								"');\"><img src=\"",
								StringPlus.GetCheckOrUnCheckImage(dataRow["IsUsed"].ToString()),
								"\" style=\"border-width:0px;\"></a></td>"
							}));
						}
						this.sb.Append("<td class=\"hidden-xs\">" + this.modelUserinfo.UserName + "</td>");
						this.sb.Append("<td>" + dataRow["CreateTime"].ToString() + "</td>");
						this.sb.Append("<td><a href=\"javascript:trverlEdit('" + dataRow["StorageTypeID"].ToString() + "');\">修改</a> | ");
						this.sb.Append("<a href=\"javascript:delbyid(" + dataRow["StorageTypeID"].ToString() + ");\">删除</a></td>");
						this.sb.Append("</tr>");
					}
					else
					{
						this.sb.Append("<tr class=\"gradeX\">");
						this.sb.Append("<td>&nbsp;</td>");
						this.sb.Append("<td><a href=\"#\">" + dataRow["StorTypeName"].ToString() + "</a></td>");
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
			financeTravels.totalCount = GetRecordByPageOrder.GetCount("OA_Goods_StorageType", this._strWhere);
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

		// Token: 0x06000457 RID: 1111 RVA: 0x0005420C File Offset: 0x0005240C
		private void GetStrWhere2(HttpContext context)
		{
			string a;
			if (!string.IsNullOrEmpty(context.Request.Form["dropState"]) && context.Request.Form["dropState"] != "0" && (a = context.Request.Form["dropState"]) != null)
			{
				if (!(a == "1"))
				{
					if (a == "2")
					{
						this._strWhere += " and IsUsed=0 ";
					}
				}
				else
				{
					this._strWhere += " and IsUsed=1 ";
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
					this._strWhere = this._strWhere + " and StorTypeName like '" + str + "%'";
				}
			}
		}

		// Token: 0x06000458 RID: 1112 RVA: 0x00054360 File Offset: 0x00052560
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
							this.modelStorageType = this.bllStorageType.GetModel(int.Parse(text2));
							if (this.modelStorageType != null)
							{
								this.bllStorageType.Delete(this.modelStorageType.StorageTypeID);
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

		// Token: 0x06000459 RID: 1113 RVA: 0x00054520 File Offset: 0x00052720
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
								this.modelStorageType = this.bllStorageType.GetModel(int.Parse(text2));
								string text3 = context.Request.Form["action"];
								string a;
								if ((a = text3) != null)
								{
									if (!(a == "shenhe"))
									{
										if (a == "unshenhe")
										{
											this.modelStorageType.IsUsed = false;
											this.bllStorageType.Update(this.modelStorageType);
											text += "取消审核成功。<br />";
										}
									}
									else
									{
										this.modelStorageType.IsUsed = true;
										this.bllStorageType.Update(this.modelStorageType);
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

		// Token: 0x17000049 RID: 73
		// (get) Token: 0x0600045A RID: 1114 RVA: 0x00054720 File Offset: 0x00052920
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0400097F RID: 2431
		private OA.BLL.OA_Goods_StorageType bllStorageType = new OA.BLL.OA_Goods_StorageType();

		// Token: 0x04000980 RID: 2432
		private OA.Model.OA_Goods_StorageType modelStorageType = new OA.Model.OA_Goods_StorageType();

		// Token: 0x04000981 RID: 2433
		private OA.BLL.OA_UserInfo bllUserinfo = new OA.BLL.OA_UserInfo();

		// Token: 0x04000982 RID: 2434
		private OA.Model.OA_UserInfo modelUserinfo = new OA.Model.OA_UserInfo();

		// Token: 0x04000983 RID: 2435
		private string _type = "";

		// Token: 0x04000984 RID: 2436
		private string _page = "1";

		// Token: 0x04000985 RID: 2437
		private string _idlist = "";

		// Token: 0x04000986 RID: 2438
		private string _strWhere = "1=1";

		// Token: 0x04000987 RID: 2439
		private int _pageSize = 15;

		// Token: 0x04000988 RID: 2440
		private StringBuilder sb = new StringBuilder();

		// Token: 0x04000989 RID: 2441
		private AdminCommonJC _ac = new AdminCommonJC();

		// Token: 0x0400098A RID: 2442
		private string vTemplateFatherDir = "/template/";

		// Token: 0x020000C6 RID: 198
		public class FinanceTravels
		{
			// Token: 0x1700004A RID: 74
			// (get) Token: 0x0600045C RID: 1116 RVA: 0x000547B8 File Offset: 0x000529B8
			// (set) Token: 0x0600045D RID: 1117 RVA: 0x000547C0 File Offset: 0x000529C0
			public string Content { get; set; }

			// Token: 0x1700004B RID: 75
			// (get) Token: 0x0600045E RID: 1118 RVA: 0x000547C9 File Offset: 0x000529C9
			// (set) Token: 0x0600045F RID: 1119 RVA: 0x000547D1 File Offset: 0x000529D1
			public int totalPages { get; set; }

			// Token: 0x1700004C RID: 76
			// (get) Token: 0x06000460 RID: 1120 RVA: 0x000547DA File Offset: 0x000529DA
			// (set) Token: 0x06000461 RID: 1121 RVA: 0x000547E2 File Offset: 0x000529E2
			public int totalCount { get; set; }
		}
	}
}
