using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using Newtonsoft.Json;
using YunEdu.BLL;
using YunEdu.Common.DEncrypt;
using YunEdu.Model;
using YunEdu.Weixin.Utilities;

namespace YunEdu.Web.Admin.ajax
{
	// Token: 0x020000BD RID: 189
	public class GetOrgManage : IHttpHandler
	{
		// Token: 0x06000511 RID: 1297 RVA: 0x00069458 File Offset: 0x00067658
		public void ProcessRequest(HttpContext context)
		{
			try
			{
				string a = context.Request["ajaxMethod"].ToString();
				if (context.Request.Form["orgManageVisible"] != null)
				{
					this._OrgManageVisible = context.Request.Form["orgManageVisible"];
				}
				string empty = string.Empty;
				if (a == "FirstAnsyData")
				{
					this.FirstAnsyData(context);
				}
				else if (a == "AnsyData")
				{
					this.AnsyData(context.Request["id"], context.Request["curType"], context);
				}
				else if (a == "DelDept")
				{
					this.DelDept(context.Request["ID"], context);
				}
				else if (a == "GetDept")
				{
					this.GetDept(context.Request["id"], context);
				}
			}
			catch (Exception)
			{
				throw;
			}
			finally
			{
				context.Response.End();
			}
		}

		// Token: 0x06000512 RID: 1298 RVA: 0x0006957C File Offset: 0x0006777C
		public void FirstAnsyData(HttpContext context)
		{
			try
			{
				string text = context.Request.Form["CountyId"];
				string s = string.Empty;
				if (!string.IsNullOrEmpty(text))
				{
					DataSet list = this.bllAreas.GetList("ColumnID=" + text);
					if (list != null && list.Tables.Count > 0)
					{
						DataRow dataRow = list.Tables[0].Rows[0];
						var value = new
						{
							id = dataRow["ColumnID"],
							pId = 0,
							name = dataRow["AreaName"],
							isParent = true,
							curType = "County"
						};
						s = JsonConvert.SerializeObject(value);
					}
				}
				context.Response.Write(s);
			}
			catch (Exception)
			{
				throw;
			}
		}

		// Token: 0x06000513 RID: 1299 RVA: 0x0006963C File Offset: 0x0006783C
		private bool HasChild(string currentId, string curType)
		{
			int num = 0;
			if (curType == "Dept")
			{
				string strWhere = "ParentId=" + currentId;
				num = this.bllDepts.GetRecordCount(strWhere);
				if (num == 0 && this._OrgManageVisible == "true")
				{
					strWhere = "DeptId=" + currentId;
					num = new YunEdu.BLL.JC_TeacherDept().GetList(strWhere).Tables[0].Rows.Count;
				}
			}
			return num > 0;
		}

		// Token: 0x06000514 RID: 1300 RVA: 0x000696BC File Offset: 0x000678BC
		public void AnsyData(string id, string curType, HttpContext context)
		{
			if (string.IsNullOrEmpty(id))
			{
				return;
			}
			new List<object>();
			try
			{
				if (curType == "County")
				{
					string s = "";
					string strWhere = "ColumnId=" + id + " and ParentId=0";
					DataSet list = this.bllDepts.GetList(0, strWhere, "ISNULL(OrderId,9999),OrderId");
					if (list != null && list.Tables.Count > 0)
					{
						List<object> list2 = this.GetList(list.Tables[0], "ID", "DeptName", "", "Dept");
						s = JsonConvert.SerializeObject(list2);
					}
					context.Response.Write(s);
				}
				else
				{
					string text = context.Request.Form["CountyId"];
					string strWhere2 = "ParentId=" + id;
					DataSet dataSet = this.bllDepts.GetList(0, strWhere2, "ISNULL(OrderId,9999),OrderId");
					List<object> list3 = new List<object>();
					List<object> second = new List<object>();
					if (dataSet != null && dataSet.Tables.Count > 0)
					{
						list3 = this.GetList(dataSet.Tables[0], "ID", "DeptName", id, "Dept");
					}
					if (this._OrgManageVisible == "true")
					{
						dataSet = this.bllTeacherDept.GetListByDeptId(id);
						if (dataSet != null && dataSet.Tables.Count > 0)
						{
							second = this.GetList(dataSet.Tables[0], "UserID", "TName", id, "OraManage");
						}
						list3 = list3.Concat(second).ToList<object>();
					}
					context.Response.Write(JsonConvert.SerializeObject(list3));
				}
			}
			catch (Exception)
			{
				throw;
			}
		}

		// Token: 0x06000515 RID: 1301 RVA: 0x00069878 File Offset: 0x00067A78
		public void GetDept(string id, HttpContext context)
		{
			if (string.IsNullOrEmpty(id))
			{
				return;
			}
			new List<object>();
			try
			{
				string s = "";
				string strWhere = "ColumnId=" + id;
				DataSet list = this.bllDepts.GetList(0, strWhere, "ISNULL(OrderId,9999),OrderId");
				if (list != null && list.Tables.Count > 0)
				{
					List<object> list2 = this.GetList(list.Tables[0], "ID", "DeptName", "", "Dept");
					s = JsonConvert.SerializeObject(list2);
				}
				context.Response.Write(s);
			}
			catch (Exception)
			{
				throw;
			}
		}

		// Token: 0x06000516 RID: 1302 RVA: 0x0006991C File Offset: 0x00067B1C
		public List<object> GetList(DataTable table, string colId, string colName, string parentId, string curType)
		{
			List<object> result;
			try
			{
				int num = 0;
				List<object> list = new List<object>();
				foreach (object obj in table.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					string empty = string.Empty;
					bool isParent = this.HasChild(dataRow[colId].ToString(), curType);
					if (curType == "OraManage")
					{
						var item = new
						{
							id = dataRow[colId],
							pId = parentId,
							name = dataRow[colName],
							isParent = isParent,
							curType = curType,
							icon = "/admin/images/person.png"
						};
						list.Add(item);
					}
					else if (curType == "Dept")
					{
						var item2 = new
						{
							id = dataRow[colId],
							pId = parentId,
							name = dataRow[colName],
							isParent = isParent,
							curType = curType,
							icon = "/admin/images/Dept.png"
						};
						list.Add(item2);
					}
					else
					{
						var item3 = new
						{
							id = dataRow[colId],
							pId = parentId,
							name = dataRow[colName],
							isParent = isParent,
							curType = curType
						};
						list.Add(item3);
					}
					num++;
				}
				result = list;
			}
			catch (Exception)
			{
				throw;
			}
			return result;
		}

		// Token: 0x06000517 RID: 1303 RVA: 0x00069A64 File Offset: 0x00067C64
		public void DelDept(string DeptId, HttpContext context)
		{
			int id = Convert.ToInt32(DeptId);
			this.modeDept = this.bllDept.GetModel(id);
			if (this.modeDept != null && this.bllDept.Delete(id))
			{
				context.Response.Write("0");
				return;
			}
			context.Response.Write("1");
		}

		// Token: 0x06000518 RID: 1304 RVA: 0x00069AC4 File Offset: 0x00067CC4
		private void SyncDelDeptToOtherSystem(string domain, YunEdu.Model.JC_Department model)
		{
			YunEdu.BLL.OAuth_Config oauth_Config = new YunEdu.BLL.OAuth_Config();
			YunEdu.Model.OAuth_Config modelByDomain = oauth_Config.GetModelByDomain(domain);
			if (modelByDomain != null)
			{
				YunEdu.BLL.OAuth_WebSites oauth_WebSites = new YunEdu.BLL.OAuth_WebSites();
				DataSet list = oauth_WebSites.GetList("ConfigID='" + modelByDomain.ConfigID + "' and SiteName='JCJS'");
				if (list.Tables[0].Rows.Count > 0)
				{
					YunEdu.Model.OAuth_WebSites oauth_WebSites2 = oauth_WebSites.DataTableToList(list.Tables[0])[0];
					var value = new
					{
						oauth_WebSites2.AppKey,
						oauth_WebSites2.AppSecret
					};
					string text = DESEncrypt.Encrypt(JsonConvert.SerializeObject(value), "Xue@Yun%66");
					string siteDomain = oauth_WebSites2.SiteDomain;
					if (siteDomain != "")
					{
						string url = string.Concat(new object[]
						{
							siteDomain,
							siteDomain.EndsWith("/") ? "" : "/",
							"api/Dept.ashx?action=delete&columnId=",
							model.ColumnId,
							"&deptNames=",
							model.DeptName,
							"&access_token=",
							text
						});
						try
						{
							CommonHttpUtility.HttpGet<string>(url, "");
						}
						catch (Exception)
						{
						}
					}
				}
			}
		}

		// Token: 0x17000033 RID: 51
		// (get) Token: 0x06000519 RID: 1305 RVA: 0x00069C18 File Offset: 0x00067E18
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x04000A74 RID: 2676
		private YunEdu.BLL.JC_Department bllDepts = new YunEdu.BLL.JC_Department();

		// Token: 0x04000A75 RID: 2677
		private YunEdu.BLL.JC_TeacherDept bllTeacherDept = new YunEdu.BLL.JC_TeacherDept();

		// Token: 0x04000A76 RID: 2678
		private YunEdu.BLL.BM_Areas bllAreas = new YunEdu.BLL.BM_Areas();

		// Token: 0x04000A77 RID: 2679
		private YunEdu.Model.JC_Department modeDept = new YunEdu.Model.JC_Department();

		// Token: 0x04000A78 RID: 2680
		private YunEdu.BLL.JC_Department bllDept = new YunEdu.BLL.JC_Department();

		// Token: 0x04000A79 RID: 2681
		private string _OrgManageVisible = "true";
	}
}
