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
	// Token: 0x020000D2 RID: 210
	public class getOfficeTopic_New : IHttpHandler
	{
		// Token: 0x060004C8 RID: 1224 RVA: 0x0006051C File Offset: 0x0005E71C
		public void ProcessRequest(HttpContext context)
		{
			this.Fee = context.Request.QueryString["Fee"];
			if (context.Request.QueryString["tp"] != null)
			{
				this._type = context.Request.QueryString["tp"];
			}
			string type;
			if ((type = this._type) != null)
			{
				if (type == "topic")
				{
					this.GetTravelList(context);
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

		// Token: 0x060004C9 RID: 1225 RVA: 0x000605C0 File Offset: 0x0005E7C0
		private void travelcheck(HttpContext context)
		{
			this.bllTopic_New.Check(context.Request.QueryString["checkType"], context.Request.QueryString["val"].Substring(0, context.Request.QueryString["val"].Length - 1));
		}

		// Token: 0x060004CA RID: 1226 RVA: 0x00060628 File Offset: 0x0005E828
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
			getOfficeTopic_New.FinanceTravels financeTravels = new getOfficeTopic_New.FinanceTravels();
			this.GetStrWhere2(context);
			this.modeluser = this.blluser.GetModel(new Guid(this._ac.UserId));
			this._strWhere = this._strWhere + "and  AreaPath Like '" + this._ac.modelAreaUser.ColumnPath + "%'";
			this.sb = new StringBuilder();
			foreach (object obj in GetRecordByPageOrder.GetListByPage("OA_Topic_New", this._pageSize, int.Parse(this._page), "*", this._strWhere, "ID asc").Tables[0].Rows)
			{
				DataRow dataRow = (DataRow)obj;
				try
				{
					this.modelTopic_New = this.bllTopic_New.GetModel(int.Parse(dataRow["ID"].ToString()));
					string cname = new OA.BLL.aspnet_Users().GetCName(new Guid(dataRow["Author"].ToString()));
					if (this.modelTopic_New != null)
					{
						string text2 = "black";
						if (dataRow["CheckState"].ToString() == "已审核")
						{
							text2 = "#4e7cec";
						}
						this.sb.Append("<tr>");
						this.sb.Append("<td><input name=\"chkItem1\" type=\"checkbox\" class=\"checkboxes\" value=\"" + dataRow["ID"].ToString() + "\" /></td>");
						this.sb.Append(string.Concat(new string[]
						{
							"<td style='color:",
							text2,
							"'>",
							dataRow["Topic_Number"].ToString(),
							"</td>"
						}));
						this.sb.Append(string.Concat(new string[]
						{
							"<td style='color:",
							text2,
							"'>",
							cname,
							"</td>"
						}));
						this.sb.Append(string.Concat(new string[]
						{
							"<td style='width:310px;color:",
							text2,
							"'>",
							dataRow["Name"].ToString(),
							"</td>"
						}));
						this.sb.Append(string.Concat(new string[]
						{
							"<td style='width:130px;color:",
							text2,
							"'>",
							this.blltop_type.GetModel(int.Parse(dataRow["Topic_Type"].ToString())).Name,
							"</td>"
						}));
						this.sb.Append(string.Concat(new string[]
						{
							"<td style='color:",
							text2,
							"'>",
							this.blltop_level.GetModel(int.Parse(dataRow["Topic_Level"].ToString())).Name,
							"</td>"
						}));
						this.sb.Append(string.Concat(new string[]
						{
							"<td style='color:",
							text2,
							"'>",
							dataRow["End_Year"].ToString(),
							"</td>"
						}));
						this.sb.Append(string.Concat(new string[]
						{
							"<td style='color:",
							text2,
							"'>",
							dataRow["OrderID"].ToString(),
							"</td>"
						}));
						this.sb.Append(string.Concat(new string[]
						{
							"<td style='color:",
							text2,
							"'>",
							dataRow["Role"].ToString(),
							"</td>"
						}));
						this.sb.Append(string.Concat(new string[]
						{
							"<td style='color:",
							text2,
							"'>",
							(dataRow["Is_H"].ToString() == "False") ? "否" : "是",
							"</td>"
						}));
						this.sb.Append(string.Concat(new string[]
						{
							"<td style='color:",
							text2,
							"'>",
							dataRow["Subject_Name"].ToString(),
							"</td>"
						}));
						this.sb.Append(string.Concat(new string[]
						{
							"<td style='color:",
							text2,
							"'>￥ ",
							dataRow["Fee"].ToString(),
							"</td>"
						}));
						this.sb.Append(string.Concat(new string[]
						{
							"<td style='color:",
							text2,
							"'>",
							dataRow["CheckState"].ToString(),
							"</td>"
						}));
						string str;
						if (dataRow["FileUrl"].ToString() != "")
						{
							str = "<a target=_blank href='" + dataRow["FileUrl"].ToString() + "'>查看附件</a>";
						}
						else
						{
							str = "暂无附件";
						}
						this.sb.Append("<td>" + str + "</td>");
						this.sumFee += Convert.ToDecimal(dataRow["Fee"].ToString());
						if (this._ac.RoleLevel.Contains(4.ToString()))
						{
							if (dataRow["CheckState"].ToString() == "已审核")
							{
								this.sb.Append("<td style='color:" + text2 + "'>---</td>");
							}
							else
							{
								this.sb.Append("<td><a href=\"javascript:delbyid(" + dataRow["ID"].ToString() + ");\">删除</a></td>");
							}
						}
						else if (dataRow["CheckState"].ToString() == "已审核")
						{
							this.sb.Append("<td style='color:" + text2 + "'>---</td>");
						}
						else
						{
							this.sb.Append("<td><a href=\"javascript:topic_TypeEdit('" + dataRow["ID"].ToString() + "');\">修改</a> | ");
							this.sb.Append("<a href=\"javascript:delbyid(" + dataRow["ID"].ToString() + ");\">删除</a></td>");
						}
						this.sb.Append("</tr>");
					}
				}
				catch (Exception)
				{
				}
			}
			if (this.sumFee > 0m)
			{
				this.sb.Append("<tr>");
				this.sb.Append("<td></td>");
				this.sb.Append("<td colspan='10' style='color:red;text-align:right;font-size:16px'>经费总额</td>");
				this.sb.Append("<td colspan='4' style='color:red;font-size:16px'>￥ " + this.sumFee + "(万)</td>");
				this.sb.Append("</tr>");
			}
			context.Response.Clear();
			financeTravels.Content = this.sb.ToString();
			financeTravels.totalCount = GetRecordByPageOrder.GetCount("OA_Topic_New", this._strWhere);
			financeTravels.totalPages = (financeTravels.totalCount + this._pageSize - 1) / this._pageSize;
			if (financeTravels.totalPages == 0)
			{
				financeTravels.Content = "<tr><td colspan=\"15\">暂无数据</td></tr>";
				financeTravels.totalCount = 0;
				financeTravels.totalPages = 1;
			}
			context.Response.Write(JsonConvert.SerializeObject(financeTravels));
			context.Response.End();
		}

		// Token: 0x060004CB RID: 1227 RVA: 0x00060F34 File Offset: 0x0005F134
		private void GetStrWhere2(HttpContext context)
		{
			if (this._ac.RoleLevel.Contains(4.ToString()))
			{
				this._strWhere = " Author='" + this._ac.UserId + "'";
			}
			if (!string.IsNullOrEmpty(context.Request.Form["dropType"]) && context.Request.Form["dropType"] != "0")
			{
				string text = StringPlus.SQLSafe(context.Request.Form["inputName"].Trim());
				string a;
				if ((a = context.Request.Form["droptype"]) != null && a == "1")
				{
					string strWhere = this._strWhere;
					this._strWhere = string.Concat(new string[]
					{
						strWhere,
						" and (Name like '%",
						text,
						"%' or AuthorName like '%",
						text,
						"%' )"
					});
				}
			}
			if (context.Request.QueryString["Topic_Type"] != "''" && context.Request.QueryString["Topic_Type"] != "undefined" && !string.IsNullOrWhiteSpace(context.Request.QueryString["Topic_Type"]))
			{
				this._strWhere = this._strWhere + " and Topic_Type=" + context.Request.QueryString["Topic_Type"];
			}
			if (context.Request.QueryString["Topic_Level"] != "''" && context.Request.QueryString["Topic_Level"] != "undefined" && !string.IsNullOrWhiteSpace(context.Request.QueryString["Topic_Level"]))
			{
				this._strWhere = this._strWhere + " and Topic_Level=" + context.Request.QueryString["Topic_Level"];
			}
			if (context.Request.QueryString["Subject_Name"] != "''" && context.Request.QueryString["Subject_Name"] != "'undefined'" && !string.IsNullOrWhiteSpace(context.Request.QueryString["Subject_Name"]))
			{
				this._strWhere = this._strWhere + " and Subject_Name=" + context.Request.QueryString["Subject_Name"];
			}
			if (context.Request.QueryString["Role"] != "''" && context.Request.QueryString["Role"] != "'undefined'" && !string.IsNullOrWhiteSpace(context.Request.QueryString["Role"]))
			{
				this._strWhere = this._strWhere + " and Role=" + context.Request.QueryString["Role"];
			}
		}

		// Token: 0x060004CC RID: 1228 RVA: 0x00061270 File Offset: 0x0005F470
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
							this.modelTopic_New = this.bllTopic_New.GetModel(int.Parse(text2));
							if (this.modelTopic_New != null)
							{
								this.bllTopic_New.Delete(this.modelTopic_New.ID);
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

		// Token: 0x1700005E RID: 94
		// (get) Token: 0x060004CD RID: 1229 RVA: 0x00061430 File Offset: 0x0005F630
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x040009F3 RID: 2547
		private OA.BLL.OA_Topic_New bllTopic_New = new OA.BLL.OA_Topic_New();

		// Token: 0x040009F4 RID: 2548
		private OA.Model.OA_Topic_New modelTopic_New = new OA.Model.OA_Topic_New();

		// Token: 0x040009F5 RID: 2549
		private OA.BLL.OA_Topic_Type blltop_type = new OA.BLL.OA_Topic_Type();

		// Token: 0x040009F6 RID: 2550
		private OA.BLL.OA_Topic_Level blltop_level = new OA.BLL.OA_Topic_Level();

		// Token: 0x040009F7 RID: 2551
		private OA.BLL.OA_UserInfo blluser = new OA.BLL.OA_UserInfo();

		// Token: 0x040009F8 RID: 2552
		private OA.Model.OA_UserInfo modeluser = new OA.Model.OA_UserInfo();

		// Token: 0x040009F9 RID: 2553
		private string _type = "";

		// Token: 0x040009FA RID: 2554
		private string _page = "1";

		// Token: 0x040009FB RID: 2555
		private string _idlist = "";

		// Token: 0x040009FC RID: 2556
		private string _strWhere = "1=1";

		// Token: 0x040009FD RID: 2557
		private int _pageSize = 15;

		// Token: 0x040009FE RID: 2558
		private StringBuilder sb = new StringBuilder();

		// Token: 0x040009FF RID: 2559
		private AdminCommonJC _ac = new AdminCommonJC();

		// Token: 0x04000A00 RID: 2560
		private string Fee = "";

		// Token: 0x04000A01 RID: 2561
		private decimal sumFee;

		// Token: 0x020000D3 RID: 211
		public class FinanceTravels
		{
			// Token: 0x1700005F RID: 95
			// (get) Token: 0x060004CF RID: 1231 RVA: 0x000614DE File Offset: 0x0005F6DE
			// (set) Token: 0x060004D0 RID: 1232 RVA: 0x000614E6 File Offset: 0x0005F6E6
			public string Content { get; set; }

			// Token: 0x17000060 RID: 96
			// (get) Token: 0x060004D1 RID: 1233 RVA: 0x000614EF File Offset: 0x0005F6EF
			// (set) Token: 0x060004D2 RID: 1234 RVA: 0x000614F7 File Offset: 0x0005F6F7
			public int totalPages { get; set; }

			// Token: 0x17000061 RID: 97
			// (get) Token: 0x060004D3 RID: 1235 RVA: 0x00061500 File Offset: 0x0005F700
			// (set) Token: 0x060004D4 RID: 1236 RVA: 0x00061508 File Offset: 0x0005F708
			public int totalCount { get; set; }
		}
	}
}
