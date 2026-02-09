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
	// Token: 0x020000B8 RID: 184
	public class getFinanceTravelInfo : IHttpHandler
	{
		// Token: 0x060003E9 RID: 1001 RVA: 0x0004906C File Offset: 0x0004726C
		public void ProcessRequest(HttpContext context)
		{
			if (context.Request.QueryString["tp"] != null)
			{
				this._type = context.Request.QueryString["tp"];
			}
			string type;
			if ((type = this._type) != null)
			{
				if (type == "TravelInfo")
				{
					this.GetTravelList(context);
					return;
				}
				if (!(type == "delop"))
				{
					return;
				}
				this.DeleteTraver(context);
			}
		}

		// Token: 0x060003EA RID: 1002 RVA: 0x000490E0 File Offset: 0x000472E0
		private void GetTravelList(HttpContext context)
		{
			if (context.Request.QueryString["page"] != null)
			{
				this._page = context.Request.QueryString["page"].ToString();
			}
			if (!string.IsNullOrEmpty(context.Request.QueryString["s"]))
			{
				int.TryParse(context.Request.QueryString["s"], out this._pageSize);
			}
			getFinanceTravelInfo.FinanceTravels financeTravels = new getFinanceTravelInfo.FinanceTravels();
			this.GetStrWhere2(context);
			this.sb = new StringBuilder();
			foreach (object obj in GetRecordByPageOrder.GetListByPage("OA_Finance_TravelInfo", this._pageSize, int.Parse(this._page), "*", this._strWhere, "CreateTime").Tables[0].Rows)
			{
				DataRow dataRow = (DataRow)obj;
				try
				{
					this.modelTravelInfo = this.bllTravelInfo.GetModel(int.Parse(dataRow["TravelInfoID"].ToString()));
					this.modelTravels = this.bllTravels.GetModel(int.Parse(dataRow["TravelID"].ToString()));
					this.modelUserinfo = this.bllUserinfo.GetModel(new Guid(dataRow["CreateUser"].ToString()));
					if (this.modelTravelInfo != null)
					{
						this.sb.Append("<tr>");
						this.sb.Append("<td><input name=\"chkItem1\" type=\"checkbox\" class=\"checkboxes\" value=\"" + dataRow["TravelInfoID"].ToString() + "\" /></td>");
						if (this.bllTravels.Exists(this.modelTravels.TravelID))
						{
							this.sb.Append("<td class=\"hidden-xs\">" + this.modelTravels.TravelNo + "</td>");
						}
						else
						{
							this.sb.Append("<td class=\"hidden-xs\">订单号不存在</td>");
						}
						this.sb.Append("<td>" + dataRow["TravelInfoPlace"].ToString() + "</td>");
						this.sb.Append("<td>" + DateTime.Parse(dataRow["TravelInfoTime"].ToString()).AddHours(8.0).ToString() + "</td>");
						this.sb.Append("<td>" + dataRow["TravelInfoMoney"].ToString() + "</td>");
						this.sb.Append("<td>" + dataRow["TravelInfoUsedFor"].ToString() + "</td>");
						if (this.modelUserinfo.UserID == this.modelTravelInfo.CreateUser)
						{
							this.sb.Append("<td class=\"hidden-xs\">" + this.modelUserinfo.UserName + "</td>");
						}
						else
						{
							this.sb.Append("<td class=\"hidden-xs\"></td>");
						}
						this.sb.Append("<td>" + DateTime.Parse(dataRow["CreateTime"].ToString()).AddHours(8.0).ToString() + "</td>");
						this.sb.Append("<td><a href=\"javascript:delbyid(" + dataRow["TravelInfoID"].ToString() + ");\">删除</a></td> ");
						this.sb.Append("</tr>");
					}
					else
					{
						this.sb.Append("<tr class=\"gradeX\">");
						this.sb.Append("<td>&nbsp;</td>");
						this.sb.Append("<td><a href=\"#\">" + dataRow["TravelID"].ToString() + "</a></td>");
						this.sb.Append("<td colspan=\"9\">未找到报销数据</td>");
						this.sb.Append("</tr>");
					}
				}
				catch (Exception)
				{
				}
			}
			context.Response.Clear();
			financeTravels.Content = this.sb.ToString();
			financeTravels.totalCount = GetRecordByPageOrder.GetCount("OA_Finance_TravelInfo", this._strWhere);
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

		// Token: 0x060003EB RID: 1003 RVA: 0x000495E0 File Offset: 0x000477E0
		private void GetStrWhere2(HttpContext context)
		{
			if (!string.IsNullOrEmpty(context.Request.Form["dropType"]) && context.Request.Form["dropType"] != "0")
			{
				string str = StringPlus.SQLSafe(context.Request.Form["inputName"].Trim());
				string a;
				if ((a = context.Request.Form["droptype"]) != null)
				{
					if (!(a == "1"))
					{
						return;
					}
					this._strWhere = this._strWhere + " and TravelID in (select TravelID from OA_Finance_Travels where TravelID= '" + str + "%'";
				}
			}
		}

		// Token: 0x060003EC RID: 1004 RVA: 0x00049690 File Offset: 0x00047890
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
							this.modelTravelInfo = this.bllTravelInfo.GetModel(int.Parse(text2));
							if (this.modelTravelInfo != null)
							{
								this.bllTravelInfo.Delete(this.modelTravelInfo.TravelInfoID);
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

		// Token: 0x17000030 RID: 48
		// (get) Token: 0x060003ED RID: 1005 RVA: 0x00049850 File Offset: 0x00047A50
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x040008F2 RID: 2290
		private OA.BLL.OA_Finance_TravelInfo bllTravelInfo = new OA.BLL.OA_Finance_TravelInfo();

		// Token: 0x040008F3 RID: 2291
		private OA.Model.OA_Finance_TravelInfo modelTravelInfo = new OA.Model.OA_Finance_TravelInfo();

		// Token: 0x040008F4 RID: 2292
		private OA.BLL.OA_Finance_Travels bllTravels = new OA.BLL.OA_Finance_Travels();

		// Token: 0x040008F5 RID: 2293
		private OA.Model.OA_Finance_Travels modelTravels = new OA.Model.OA_Finance_Travels();

		// Token: 0x040008F6 RID: 2294
		private OA.BLL.OA_UserInfo bllUserinfo = new OA.BLL.OA_UserInfo();

		// Token: 0x040008F7 RID: 2295
		private OA.Model.OA_UserInfo modelUserinfo = new OA.Model.OA_UserInfo();

		// Token: 0x040008F8 RID: 2296
		private string _type = "";

		// Token: 0x040008F9 RID: 2297
		private string _page = "1";

		// Token: 0x040008FA RID: 2298
		private string _idlist = "";

		// Token: 0x040008FB RID: 2299
		private string _strWhere = "1=1";

		// Token: 0x040008FC RID: 2300
		private int _pageSize = 15;

		// Token: 0x040008FD RID: 2301
		private StringBuilder sb = new StringBuilder();

		// Token: 0x040008FE RID: 2302
		private AdminCommonJC _ac = new AdminCommonJC();

		// Token: 0x020000B9 RID: 185
		public class FinanceTravels
		{
			// Token: 0x17000031 RID: 49
			// (get) Token: 0x060003EF RID: 1007 RVA: 0x000498F3 File Offset: 0x00047AF3
			// (set) Token: 0x060003F0 RID: 1008 RVA: 0x000498FB File Offset: 0x00047AFB
			public string Content { get; set; }

			// Token: 0x17000032 RID: 50
			// (get) Token: 0x060003F1 RID: 1009 RVA: 0x00049904 File Offset: 0x00047B04
			// (set) Token: 0x060003F2 RID: 1010 RVA: 0x0004990C File Offset: 0x00047B0C
			public int totalPages { get; set; }

			// Token: 0x17000033 RID: 51
			// (get) Token: 0x060003F3 RID: 1011 RVA: 0x00049915 File Offset: 0x00047B15
			// (set) Token: 0x060003F4 RID: 1012 RVA: 0x0004991D File Offset: 0x00047B1D
			public int totalCount { get; set; }
		}
	}
}
