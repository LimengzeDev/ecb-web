using System;
using System.Data;
using System.Text;
using System.Web;
using Newtonsoft.Json;
using OA.BLL;
using OA.Common;
using OA.Model;
using OA.Modules;
using OA.Modules.Page;
using YunEdu.Authority;

namespace OA.Web.oa.Ajax
{
	// Token: 0x020000DE RID: 222
	public class GetSystemOperation : IHttpHandler
	{
		// Token: 0x06000511 RID: 1297 RVA: 0x00063ACC File Offset: 0x00061CCC
		public void ProcessRequest(HttpContext context)
		{
			if (context.Request.QueryString["tp"] != null)
			{
				this._type = context.Request.QueryString["tp"];
			}
			string type;
			switch (type = this._type)
			{
			case "deptlist":
				this.GetDepartmentList(context);
				return;
			case "deptmod":
				this.GetDepartmentModel(context);
				return;
			case "deptcu":
				this.DoDepartmentCu(context);
				return;
			case "deptdel":
				this.DoDepartmentDelete(context);
				return;
			case "move":
				this.MoveDepartment(context);
				return;
			case "oplist":
				this.GetOperationList(context);
				return;
			case "delop":
				this.DeleteOperation("", context);
				return;
			case "delopall":
				this.DeleteOperation("all", context);
				break;

				return;
			}
		}

		// Token: 0x06000512 RID: 1298 RVA: 0x00063C10 File Offset: 0x00061E10
		private void GetDepartmentList(HttpContext context)
		{
			if (context.Request.QueryString["page"] != null)
			{
				this._page = context.Request.QueryString["page"].ToString();
			}
			if (!string.IsNullOrEmpty(context.Request.Form["dorpShowSize"]))
			{
				int.TryParse(context.Request.Form["dorpShowSize"], out this._pageSize);
			}
			this._orderCondition = "AreaID asc,DeptOrder asc";
			this.GetStringWhere(context);
			AdminHomePage.ModelList modelList = new AdminHomePage.ModelList();
			this.sb = new StringBuilder();
			string deptName = "";
			foreach (object obj in GetRecordByPageOrder.GetListByPage("OA_Department", this._pageSize, int.Parse(this._page), "*", this._strWhere, this._orderCondition).Tables[0].Rows)
			{
				DataRow dataRow = (DataRow)obj;
				try
				{
					string str;
					if (dataRow["DeptDepth"].ToString() == "0")
					{
						str = "<span style=\"font-weight:bold;\">" + dataRow["DeptName"].ToString() + "</span>";
					}
					else
					{
						str = "<span style=\"color:#CCC\">" + UIFunction.SpaceLength(int.Parse(dataRow["DeptDepth"].ToString())) + "|&#8211;</span>" + dataRow["DeptName"].ToString();
					}
					OA.Model.OA_Department oa_Department = this.blldepart.GetModel(int.Parse(dataRow["ParentID"].ToString()));
					if (oa_Department == null)
					{
						oa_Department = new OA.Model.OA_Department();
						oa_Department.DeptName = deptName;
					}
					this.sb.Append("<tr>");
					this.sb.Append("<td>" + str + "</td>");
					this.sb.Append("<td>" + oa_Department.DeptName + "</td>");
					this.sb.Append("<td>" + dataRow["LeaderName"].ToString() + "</td>");
					this.sb.Append("<td>" + dataRow["DeptPhone"].ToString() + "</td>");
					this.sb.Append("<td>" + dataRow["DeptFax"].ToString() + "</td>");
					this.sb.Append("<td>" + this.blluser.GetRecordCount("DeptID=" + dataRow["DeptID"].ToString()) + "</td>");
					this.sb.Append("<td>" + dataRow["Description"].ToString() + "</td>");
					this.sb.Append("<td>" + this.bllarea.GetAreaNameByPath(dataRow["AreaPath"].ToString()) + "</td>");
					this.sb.Append("<td>");
					if (dataRow["DeptDepth"].ToString() == "0")
					{
						this.sb.Append("<a href=\"/oa/Admin/sysadmin/admin_department_cu.aspx?pid=" + dataRow["DeptID"].ToString() + "\">添加子部门</a> | ");
					}
					this.sb.Append("<a href=\"/oa/Admin/sysadmin/admin_department_cu.aspx?id=" + dataRow["DeptID"].ToString() + "\">修改</a> | ");
					this.sb.Append("<a href=\"javascript:del(" + dataRow["DeptID"].ToString() + ");\">删除</a></td>");
					this.sb.Append("</tr>");
				}
				catch (Exception)
				{
				}
			}
			context.Response.Clear();
			modelList.Content = this.sb.ToString();
			modelList.totalCount = GetRecordByPageOrder.GetCount("OA_Department", this._strWhere);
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

		// Token: 0x06000513 RID: 1299 RVA: 0x000640E0 File Offset: 0x000622E0
		private void GetStringWhere(HttpContext context)
		{
			this._strWhere = "AreaID=" + this._ac.modelAreaUser.ColumnID.ToString();
			if (!string.IsNullOrEmpty(context.Request.QueryString["dropCity"]))
			{
				int num = int.Parse(context.Request.QueryString["dropCity"]);
				if (num <= this._ac.modelAreaUser.ColumnID)
				{
					this._strWhere = "AreaPath like '%" + num + "%'";
				}
			}
			if (!string.IsNullOrEmpty(context.Request.QueryString["dropCounty"]))
			{
				int num2 = int.Parse(context.Request.QueryString["dropCounty"]);
				if (num2 <= this._ac.modelAreaUser.ColumnID)
				{
					this._strWhere = "AreaPath like '%" + num2 + "%'";
				}
			}
			if (!string.IsNullOrEmpty(context.Request.QueryString["dropSchool"]))
			{
				int num3 = int.Parse(context.Request.QueryString["dropSchool"]);
				if (num3 <= this._ac.modelAreaUser.ColumnID)
				{
					this._strWhere = "AreaPath like '%" + num3 + "%'";
				}
			}
		}

		// Token: 0x06000514 RID: 1300 RVA: 0x00064244 File Offset: 0x00062444
		private void GetDepartmentModel(HttpContext context)
		{
			string str = context.Request.QueryString["id"];
			string strWhere = "ColumnId=" + str;
			DataTable dataTable = this.blldepart.GetList(strWhere).Tables[0];
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("<?xml version=\"1.0\" encoding=\"gb2312\"?>");
			stringBuilder.Append("<xml>");
			foreach (object obj in dataTable.Rows)
			{
				DataRow dataRow = (DataRow)obj;
				stringBuilder.Append("<content id=\"" + dataRow["columnid"] + "\">");
				stringBuilder.Append("<parentid>").Append(dataRow["ParentID"]).Append("</parentid>");
				stringBuilder.Append("<cname>").Append(dataRow["ColumnName"]).Append("</cname>");
				stringBuilder.Append("<ctype>" + dataRow["ColumnType"] + "</ctype>");
				stringBuilder.Append("<cpic>" + dataRow["ColumnPic"] + "</cpic>");
				stringBuilder.Append("<clinkuri>" + dataRow["ColumnUrl"] + "</clinkuri>");
				stringBuilder.Append("<curlt>" + dataRow["ColumnUrlTarget"] + "</curlt>");
				stringBuilder.Append("<cdock>" + dataRow["ColumnDock"] + "</cdock>");
				stringBuilder.Append("<cstyle>" + dataRow["ColumnStyle"] + "</cstyle>");
				stringBuilder.Append("<cintro>" + dataRow["ColumnIntro"] + "</cintro>");
				stringBuilder.Append("<keyword>" + dataRow["KeyWord"] + "</keyword>");
				stringBuilder.Append("<desc>" + dataRow["Description"] + "</desc>");
				stringBuilder.Append("</content>");
			}
			stringBuilder.Append("</xml>");
			context.Response.Write(stringBuilder.ToString());
			context.Response.End();
		}

		// Token: 0x06000515 RID: 1301 RVA: 0x000644E0 File Offset: 0x000626E0
		private void DoDepartmentCu(HttpContext context)
		{
			context.Response.End();
		}

		// Token: 0x06000516 RID: 1302 RVA: 0x000644F0 File Offset: 0x000626F0
		private void MoveDepartment(HttpContext context)
		{
			try
			{
				Convert.ToInt32(context.Request.Params["cid"]);
				Convert.ToInt32(context.Request.Params["ncid"]);
				Convert.ToInt32(context.Request.Params["uord"]);
				Convert.ToInt32(context.Request.Params["issubitem"]);
				context.Response.Write(1);
			}
			catch (Exception ex)
			{
				context.Response.Write(ex.Message);
			}
			finally
			{
				context.Response.End();
			}
		}

		// Token: 0x06000517 RID: 1303 RVA: 0x000645BC File Offset: 0x000627BC
		private void DoDepartmentDelete(HttpContext context)
		{
			string text = "0";
			AdminHomePage.OperateResult operateResult = new AdminHomePage.OperateResult();
			if (!string.IsNullOrEmpty(context.Request.Form["val"]))
			{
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
						this.modeldepart = this.blldepart.GetModel(int.Parse(text2));
						if (this.modeldepart != null)
						{
							if (this.blluser.GetRecordCount("DeptID=" + this.modeldepart.DeptID) > 0)
							{
								text += "2";
							}
							else
							{
								this.blldepart.Delete(int.Parse(text2));
								text += "1";
							}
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
				operateResult.Result = "部分操作失败！部门下存在用户，无法删除。";
				operateResult.rType = "info";
			}
			else
			{
				operateResult.Result = "操作成功！";
				operateResult.rType = "success";
			}
			context.Response.Write(JsonConvert.SerializeObject(operateResult));
			context.Response.End();
		}

		// Token: 0x06000518 RID: 1304 RVA: 0x00064758 File Offset: 0x00062958
		private void GetOperationList(HttpContext context)
		{
			if (context.Request.QueryString["page"] != null)
			{
				this._page = context.Request.QueryString["page"].ToString();
			}
			if (!string.IsNullOrEmpty(context.Request.Form["dorpShowSize"]))
			{
				int.TryParse(context.Request.Form["dorpShowSize"], out this._pageSize);
			}
			this._orderCondition = "CreateTime desc";
			this.GetStrWhere2(context);
			AdminHomePage.ModelList modelList = new AdminHomePage.ModelList();
			this.sb = new StringBuilder();
			foreach (object obj in GetRecordByPageOrder.GetListByPage("OA_Logs", this._pageSize, int.Parse(this._page), "*", this._strWhere, this._orderCondition).Tables[0].Rows)
			{
				DataRow dataRow = (DataRow)obj;
				try
				{
					this.sb.Append("<tr>");
					this.sb.Append("<td><input name=\"chkItem1\" type=\"checkbox\" class=\"checkboxes\" value=\"" + dataRow["LogID"].ToString() + "\" /></td>");
					this.sb.Append("<td>" + dataRow["Summary"].ToString() + "</td>");
					this.sb.Append("<td>" + LogApp.GetEnumDescription(dataRow["Module"].ToString()) + "</td>");
					this.sb.Append("<td>" + dataRow["UserName"].ToString() + "</td>");
					this.sb.Append("<td>" + dataRow["UserIP"].ToString() + "</td>");
					this.sb.Append("<td>" + dataRow["CreateTime"].ToString() + "</td>");
					this.sb.Append("<td><a href=\"javascript:delbyid(" + dataRow["LogID"].ToString() + ");\">删除</a></td>");
					this.sb.Append("</tr>");
				}
				catch (Exception)
				{
				}
			}
			context.Response.Clear();
			modelList.Content = this.sb.ToString();
			modelList.totalCount = GetRecordByPageOrder.GetCount("OA_Logs", this._strWhere);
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

		// Token: 0x06000519 RID: 1305 RVA: 0x00064A88 File Offset: 0x00062C88
		private void GetStrWhere2(HttpContext context)
		{
			if (!string.IsNullOrEmpty(context.Request.Form["dropType"]) && context.Request.Form["dropType"] != "0")
			{
				this._strWhere = this._strWhere + " and Module='" + LogApp.GetEnumText(context.Request.Form["dropType"]) + "'";
			}
		}

		// Token: 0x0600051A RID: 1306 RVA: 0x00064B08 File Offset: 0x00062D08
		private void DeleteOperation(string type, HttpContext context)
		{
			string text = "0";
			AdminHomePage.OperateResult operateResult = new AdminHomePage.OperateResult();
			try
			{
				if (type == "all")
				{
					string str = DateTime.Now.AddMonths(-3).ToShortDateString();
					GetRecordByPageOrder.DeleteAll("OA_Logs", "CreateTime<'" + str + " 00:00:00'");
					text += "1";
				}
				else if (!string.IsNullOrEmpty(context.Request.Form["val"]))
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
							this.modellog = this.blllog.GetModel(int.Parse(text2));
							if (this.modellog != null)
							{
								this.blllog.Delete(this.modellog.LogId);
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

		// Token: 0x17000073 RID: 115
		// (get) Token: 0x0600051B RID: 1307 RVA: 0x00064D20 File Offset: 0x00062F20
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x04000A35 RID: 2613
		private OA.BLL.OA_UserInfo blluser = new OA.BLL.OA_UserInfo();

		// Token: 0x04000A36 RID: 2614
		private OA.Model.OA_UserInfo modeluser = new OA.Model.OA_UserInfo();

		// Token: 0x04000A37 RID: 2615
		private OA.BLL.OA_Areas bllarea = new OA.BLL.OA_Areas();

		// Token: 0x04000A38 RID: 2616
		private OA.BLL.OA_Department blldepart = new OA.BLL.OA_Department();

		// Token: 0x04000A39 RID: 2617
		private OA.Model.OA_Department modeldepart = new OA.Model.OA_Department();

		// Token: 0x04000A3A RID: 2618
		private OA.BLL.OA_Logs blllog = new OA.BLL.OA_Logs();

		// Token: 0x04000A3B RID: 2619
		private OA.Model.OA_Logs modellog = new OA.Model.OA_Logs();

		// Token: 0x04000A3C RID: 2620
		private string _idlist = "";

		// Token: 0x04000A3D RID: 2621
		private string _type = "";

		// Token: 0x04000A3E RID: 2622
		private string _page = "1";

		// Token: 0x04000A3F RID: 2623
		private string _strWhere = "1=1";

		// Token: 0x04000A40 RID: 2624
		private string _orderCondition = "CreateTime desc,UserID asc";

		// Token: 0x04000A41 RID: 2625
		private int _pageSize = 15;

		// Token: 0x04000A42 RID: 2626
		private StringBuilder sb = new StringBuilder();

		// Token: 0x04000A43 RID: 2627
		private AdminCommonJC _ac = new AdminCommonJC();
	}
}
