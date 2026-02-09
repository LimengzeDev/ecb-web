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
	// Token: 0x020000CC RID: 204
	public class getOfficePersonnel : IHttpHandler
	{
		// Token: 0x0600049E RID: 1182 RVA: 0x0005E30C File Offset: 0x0005C50C
		public void ProcessRequest(HttpContext context)
		{
			if (context.Request.QueryString["tp"] != null)
			{
				this._type = context.Request.QueryString["tp"];
			}
			string type;
			if ((type = this._type) != null)
			{
				if (type == "Personnel")
				{
					this.GetPersonnelList(context);
					return;
				}
				if (type == "delop")
				{
					this.DeleteTraver(context);
					return;
				}
				if (type == "officework")
				{
					this.officework(context);
					return;
				}
				if (type == "officepass")
				{
					this.officepass(context);
					return;
				}
				if (!(type == "delbyid"))
				{
					return;
				}
				this.DeleteTraver(context);
			}
		}

		// Token: 0x0600049F RID: 1183 RVA: 0x0005E3C0 File Offset: 0x0005C5C0
		private void GetPersonnelList(HttpContext context)
		{
			if (context.Request.QueryString["page"] != null)
			{
				this._page = context.Request.QueryString["page"].ToString();
			}
			if (!string.IsNullOrEmpty(context.Request.QueryString["s"]))
			{
				int.TryParse(context.Request.QueryString["s"], out this._pageSize);
			}
			getOfficePersonnel.FinanceTravels financeTravels = new getOfficePersonnel.FinanceTravels();
			this.GetStrWhere2(context);
			this.modelUserinfo = this.bllUserinfo.GetModel(new Guid(this._ac.UserId));
			string strWhere = this._strWhere + "and ColumnPath Like'" + this._ac.modelAreaUser.ColumnPath + "%'";
			this.sb = new StringBuilder();
			foreach (object obj in GetRecordByPageOrder.GetListByPage("OA_UserInfo", this._pageSize, int.Parse(this._page), "*", strWhere, "CreateTime desc").Tables[0].Rows)
			{
				DataRow dataRow = (DataRow)obj;
				try
				{
					this.modelUserinfo = this.bllUserinfo.GetModel(new Guid(dataRow["UserID"].ToString()));
					if (this.modelUserinfo != null)
					{
						this.sb.Append("<tr>");
						this.sb.Append("<td><input name=\"chkItem1\" type=\"checkbox\" class=\"checkboxes\" value=\"" + dataRow["UserID"].ToString() + "\" /></td>");
						this.sb.Append("<td><a href=\"#\">" + dataRow["UserName"].ToString() + "</a></td>");
						this.sb.Append("<td>" + dataRow["ShowName"].ToString() + "</td>");
						this.sb.Append("<td>" + this.blldept.GetUserDeptStr(dataRow["DeptID"].ToString(), "") + "</td>");
						this.sb.Append("<td>" + dataRow["CardId"].ToString() + "</td>");
						this.sb.Append("<td>" + dataRow["QQ"].ToString() + "</td>");
						this.sb.Append("<td>" + dataRow["Email"].ToString() + "</td>");
						this.sb.Append("<td>" + dataRow["Sex"].ToString() + "</td>");
						this.sb.Append("<td>" + dataRow["MobilePhone"].ToString() + "</td>");
						this.sb.Append("<td><img src=\"" + StringPlus.GetCheckOrUnCheckImage(dataRow["IsPass"].ToString()) + "\" style=\"border-width:0px;\"></td>");
						this.sb.Append("<td><img src=\"" + StringPlus.GetCheckOrUnCheckImage(dataRow["isWork"].ToString()) + "\" style=\"border-width:0px;\"></td>");
						this.sb.Append("<td><img src=\"" + StringPlus.GetCheckOrUnCheckImage(dataRow["IsDelete"].ToString()) + "\" style=\"border-width:0px;\"></td>");
						this.sb.Append("<td><a href=\"javascript:PersonnelEdit('" + dataRow["UserID"].ToString() + "');\">修改</a> | ");
						this.sb.Append("<a href=\"javascript:OfficePersonnel('" + dataRow["UserID"].ToString() + "');\">查看详询</a> | ");
						if (dataRow["IsDelete"].ToString().ToLower().Equals("true"))
						{
							this.sb.Append("<a href=\"javascript:delcancel('" + dataRow["UserID"].ToString() + "');\">取消删除</a></td>");
						}
						else
						{
							this.sb.Append("<a href=\"javascript:delbyid('" + dataRow["UserID"].ToString() + "');\">删除</a></td>");
						}
						this.sb.Append("</tr>");
					}
					else
					{
						this.sb.Append("<tr class=\"gradeX\">");
						this.sb.Append("<td>&nbsp;</td>");
						this.sb.Append("<td><a href=\"#\">" + dataRow["UserName"].ToString() + "</a></td>");
						this.sb.Append("<td colspan=\"11\">未找到数据</td>");
						this.sb.Append("</tr>");
					}
				}
				catch (Exception)
				{
				}
			}
			context.Response.Clear();
			financeTravels.Content = this.sb.ToString();
			financeTravels.totalCount = GetRecordByPageOrder.GetCount("OA_UserInfo", strWhere);
			financeTravels.totalPages = (financeTravels.totalCount + this._pageSize - 1) / this._pageSize;
			if (financeTravels.totalPages == 0)
			{
				financeTravels.Content = "<tr><td colspan=\"13\">暂无数据</td></tr>";
				financeTravels.totalCount = 0;
				financeTravels.totalPages = 1;
			}
			context.Response.Write(JsonConvert.SerializeObject(financeTravels));
			context.Response.End();
		}

		// Token: 0x060004A0 RID: 1184 RVA: 0x0005E984 File Offset: 0x0005CB84
		private void GetStrWhere2(HttpContext context)
		{
			string a;
			if (!string.IsNullOrEmpty(context.Request.Form["dropState"]) && context.Request.Form["dropState"] != "0" && (a = context.Request.Form["dropState"]) != null)
			{
				if (!(a == "1"))
				{
					if (a == "2")
					{
						this._strWhere += " and isWork=0 ";
					}
				}
				else
				{
					this._strWhere += " and isWork=1 ";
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
						this._strWhere = this._strWhere + " and UserName like '%" + str + "%'";
						return;
					}
					if (a2 == "2")
					{
						this._strWhere = this._strWhere + " and CnName like '%" + str + "%'";
						return;
					}
					if (!(a2 == "3"))
					{
						return;
					}
					this._strWhere = this._strWhere + " and MobilePhone like '%" + str + "%'";
				}
			}
		}

		// Token: 0x060004A1 RID: 1185 RVA: 0x0005EB30 File Offset: 0x0005CD30
		private void DeleteTraver(HttpContext context)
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
								this.modelUserinfo = this.bllUserinfo.GetModel(new Guid(text2));
								string text3 = context.Request.Form["action"];
								string a;
								if ((a = text3) != null)
								{
									if (!(a == "del"))
									{
										if (a == "delcancel")
										{
											this.modelUserinfo.IsDelete = false;
											this.bllUserinfo.Update(this.modelUserinfo);
											text += " 取消删除成功。<br />";
										}
									}
									else
									{
										this.modelUserinfo.IsDelete = true;
										this.bllUserinfo.Update(this.modelUserinfo);
										text += " 删除成功。<br />";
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

		// Token: 0x060004A2 RID: 1186 RVA: 0x0005ED30 File Offset: 0x0005CF30
		private void officework(HttpContext context)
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
								this.modelUserinfo = this.bllUserinfo.GetModel(new Guid(text2));
								string text3 = context.Request.Form["action"];
								string a;
								if ((a = text3) != null)
								{
									if (!(a == "work"))
									{
										if (a == "Unwork")
										{
											this.modelUserinfo.isWork = false;
											this.bllUserinfo.Update(this.modelUserinfo);
											text += "设置离职成功。<br />";
										}
									}
									else
									{
										this.modelUserinfo.isWork = true;
										this.bllUserinfo.Update(this.modelUserinfo);
										text += " 设置在职成功。<br />";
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

		// Token: 0x060004A3 RID: 1187 RVA: 0x0005EF30 File Offset: 0x0005D130
		private void officepass(HttpContext context)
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
								this.modelUserinfo = this.bllUserinfo.GetModel(new Guid(text2));
								string text3 = context.Request.Form["action"];
								string a;
								if ((a = text3) != null)
								{
									if (!(a == "pass"))
									{
										if (a == "unpass")
										{
											this.modelUserinfo.IsPass = false;
											this.bllUserinfo.Update(this.modelUserinfo);
											text += "取消审核成功。<br />";
										}
									}
									else
									{
										this.modelUserinfo.IsPass = true;
										this.bllUserinfo.Update(this.modelUserinfo);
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

		// Token: 0x17000052 RID: 82
		// (get) Token: 0x060004A4 RID: 1188 RVA: 0x0005F130 File Offset: 0x0005D330
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x040009CC RID: 2508
		private OA.BLL.OA_UserInfo bllUserinfo = new OA.BLL.OA_UserInfo();

		// Token: 0x040009CD RID: 2509
		private OA.Model.OA_UserInfo modelUserinfo = new OA.Model.OA_UserInfo();

		// Token: 0x040009CE RID: 2510
		private OA.BLL.OA_Department blldept = new OA.BLL.OA_Department();

		// Token: 0x040009CF RID: 2511
		private OA.Model.OA_Department modeldept = new OA.Model.OA_Department();

		// Token: 0x040009D0 RID: 2512
		private string _type = "";

		// Token: 0x040009D1 RID: 2513
		private string _page = "1";

		// Token: 0x040009D2 RID: 2514
		private string _idlist = "";

		// Token: 0x040009D3 RID: 2515
		private string _strWhere = "1=1";

		// Token: 0x040009D4 RID: 2516
		private int _pageSize = 15;

		// Token: 0x040009D5 RID: 2517
		private StringBuilder sb = new StringBuilder();

		// Token: 0x040009D6 RID: 2518
		private AdminCommonJC _ac = new AdminCommonJC();

		// Token: 0x020000CD RID: 205
		public class FinanceTravels
		{
			// Token: 0x17000053 RID: 83
			// (get) Token: 0x060004A6 RID: 1190 RVA: 0x0005F1BD File Offset: 0x0005D3BD
			// (set) Token: 0x060004A7 RID: 1191 RVA: 0x0005F1C5 File Offset: 0x0005D3C5
			public string Content { get; set; }

			// Token: 0x17000054 RID: 84
			// (get) Token: 0x060004A8 RID: 1192 RVA: 0x0005F1CE File Offset: 0x0005D3CE
			// (set) Token: 0x060004A9 RID: 1193 RVA: 0x0005F1D6 File Offset: 0x0005D3D6
			public int totalPages { get; set; }

			// Token: 0x17000055 RID: 85
			// (get) Token: 0x060004AA RID: 1194 RVA: 0x0005F1DF File Offset: 0x0005D3DF
			// (set) Token: 0x060004AB RID: 1195 RVA: 0x0005F1E7 File Offset: 0x0005D3E7
			public int totalCount { get; set; }
		}
	}
}
