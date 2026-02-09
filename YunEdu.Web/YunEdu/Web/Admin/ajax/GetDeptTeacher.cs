using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Web;
using Newtonsoft.Json;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Common.DEncrypt;
using YunEdu.Model;
using YunEdu.Weixin.Utilities;

namespace YunEdu.Web.Admin.ajax
{
	// Token: 0x020000BC RID: 188
	public class GetDeptTeacher : IHttpHandler
	{
		// Token: 0x06000505 RID: 1285 RVA: 0x00068710 File Offset: 0x00066910
		public void ProcessRequest(HttpContext context)
		{
			try
			{
				string text = context.Request.Form["ajaxMethod"].ToString();
				if (context.Request.Form["teacherVisible"] != null)
				{
					this._teacherVisible = context.Request.Form["teacherVisible"];
				}
				string empty = string.Empty;
				string key;
				switch (key = text)
				{
				case "FirstAnsyData":
					this.FirstAnsyData(context);
					break;
				case "AnsyData":
					this.AnsyData(context.Request["id"], context.Request["curType"], context);
					break;
				case "DelDept":
					this.DelDept(context.Request["SchoolId"], context.Request["ID"], context);
					break;
				case "GetTeacherList":
					this.GetTeacherList(context);
					break;
				case "GetTeacherByDept":
					this.GetTeacherByDept(context);
					break;
				case "GetTeacherBySchoolId":
					this.GetTeachers(context);
					break;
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

		// Token: 0x06000506 RID: 1286 RVA: 0x000688C8 File Offset: 0x00066AC8
		public void FirstAnsyData(HttpContext context)
		{
			try
			{
				string text = context.Request.Form["SchoolId"];
				string s = string.Empty;
				if (!string.IsNullOrEmpty(text))
				{
					DataSet list = this.bllAreas.GetList("ColumnID=" + text);
					if (list != null && list.Tables.Count > 0)
					{
						List<object> list2 = this.GetList(list.Tables[0], "ColumnID", "AreaName", "", "School");
						s = JsonConvert.SerializeObject(list2);
					}
				}
				context.Response.Write(s);
			}
			catch (Exception)
			{
				throw;
			}
		}

		// Token: 0x06000507 RID: 1287 RVA: 0x00068970 File Offset: 0x00066B70
		private bool HasChild(string currentId, string curType)
		{
			int num = 0;
			if (curType == "School")
			{
				string text = "ParentID=" + currentId;
				num = this.bllAreas.GetListCount(text);
				if (num == 0)
				{
					text = "ColumnId=" + currentId;
					num = this.bllDepts.GetRecordCount(text);
				}
			}
			else if (curType == "Dept")
			{
				string strWhere = "ParentId=" + currentId;
				num = this.bllDepts.GetRecordCount(strWhere);
				if (num == 0 && this._teacherVisible == "true")
				{
					strWhere = "DeptId=" + currentId;
					num = this.bllTeacherDept.GetRecordCount(strWhere);
				}
			}
			return num > 0;
		}

		// Token: 0x06000508 RID: 1288 RVA: 0x00068A20 File Offset: 0x00066C20
		public void AnsyData(string id, string curType, HttpContext context)
		{
			if (string.IsNullOrEmpty(id))
			{
				return;
			}
			try
			{
				List<object> list = new List<object>();
				List<object> second = new List<object>();
				if (curType == "School")
				{
					string strWhere = "ColumnId=" + id + " and ParentId=0";
					DataSet list2 = this.bllDepts.GetList(0, strWhere, "ISNULL(OrderId,9999),OrderId");
					if (list2 != null && list2.Tables.Count > 0)
					{
						list = this.GetList(list2.Tables[0], "ID", "DeptName", "", "Dept");
					}
					string s = JsonConvert.SerializeObject(list);
					context.Response.Write(s);
				}
				else
				{
					string strWhere2 = "ParentId=" + id;
					DataSet dataSet = this.bllDepts.GetList(strWhere2);
					if (dataSet != null && dataSet.Tables.Count > 0)
					{
						list = this.GetList(dataSet.Tables[0], "ID", "DeptName", id, "Dept");
					}
					if (this._teacherVisible == "true")
					{
						dataSet = this.bllTeacherDept.GetListByDeptId(id);
						if (dataSet != null && dataSet.Tables.Count > 0)
						{
							second = this.GetList(dataSet.Tables[0], "UserID", "TName", id, "Teacher");
						}
						list = list.Concat(second).ToList<object>();
					}
					context.Response.Write(JsonConvert.SerializeObject(list));
				}
			}
			catch (Exception)
			{
				throw;
			}
		}

		// Token: 0x06000509 RID: 1289 RVA: 0x00068BB8 File Offset: 0x00066DB8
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
					if (curType == "Teacher")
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

		// Token: 0x0600050A RID: 1290 RVA: 0x00068D00 File Offset: 0x00066F00
		public void DelDept(string SchoolId, string DeptId, HttpContext context)
		{
			int id = Convert.ToInt32(DeptId);
			this.modeDept = this.bllDept.GetModel(id);
			if (this.bllDept.Delete(id))
			{
				context.Response.Write("0");
				return;
			}
			context.Response.Write("1");
		}

		// Token: 0x0600050B RID: 1291 RVA: 0x00068D58 File Offset: 0x00066F58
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

		// Token: 0x0600050C RID: 1292 RVA: 0x00068EAC File Offset: 0x000670AC
		public void GetTeacherList(HttpContext context)
		{
			string text = context.Request.Form["SchoolId"];
			if (string.IsNullOrEmpty(text))
			{
				return;
			}
			string value = context.Request.Form["DeptId"];
			int pageIndex = 1;
			if (!string.IsNullOrEmpty(context.Request.Form["currentPage"]))
			{
				pageIndex = int.Parse(context.Request.Form["currentPage"]);
			}
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(" c.Columnpath like '" + this.ac.modelAreaUser.ColumnPath + "%'");
			if (!string.IsNullOrEmpty(value))
			{
				YunEdu.Model.JC_Department model = this.bllDept.GetModel(Convert.ToInt32(value));
				if (model != null)
				{
					stringBuilder.Append(string.Concat(new string[]
					{
						" and ( c.DeptPath like '",
						model.DeptPath,
						"|%' or c.DeptPath='",
						model.DeptPath,
						"')"
					}));
				}
			}
			else if (!string.IsNullOrEmpty(text))
			{
				YunEdu.Model.BM_Areas model2 = this.bllAreas.GetModel(int.Parse(text));
				if (model2 != null)
				{
					stringBuilder.Append(" and c.Columnpath like '" + model2.ColumnPath + "%'");
				}
			}
			DataSet dataSet = new DataSet();
			int count = GetRecordByPageOrder.GetCount("JC_TeacherDept a LEFT JOIN UserInfos b ON a.TeacherNo=b.UserNo left join  JC_Department c on a.DeptId=c.ID", stringBuilder.ToString(), null);
			dataSet = GetRecordByPageOrder.GetList("JC_TeacherDept a LEFT JOIN UserInfos b ON a.TeacherNo=b.UserNo left join  JC_Department c on a.DeptId=c.ID", this._pageSize, pageIndex, "b.UserID,LTRIM(RTRIM(b.TName)) TName,b.Sex,b.TeachingSubject,b.MobilePhone,b.UserTypeName,b.UserNo,b.IdCard,c.DeptName", stringBuilder.ToString(), "b.TName", null);
			if (dataSet != null && dataSet.Tables.Count > 0 && dataSet.Tables[0].Rows.Count > 0)
			{
				foreach (object obj in dataSet.Tables[0].Rows)
				{
					DataRow dataRow = (DataRow)obj;
					if (dataRow["MobilePhone"] != null && !string.IsNullOrEmpty(dataRow["MobilePhone"].ToString()))
					{
						dataRow["MobilePhone"] = DESEncrypt.Decrypt(dataRow["MobilePhone"].ToString());
					}
				}
			}
			int num = (int)Math.Ceiling((double)count / (double)this._pageSize);
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("pages", num);
			dictionary.Add("dt", dataSet.Tables[0]);
			context.Response.Write(JsonConvert.SerializeObject(dictionary));
		}

		// Token: 0x0600050D RID: 1293 RVA: 0x00069168 File Offset: 0x00067368
		private void GetTeacherByDept(HttpContext context)
		{
			string text = context.Request.Form["SchoolId"];
			string text2 = context.Request.Form["DeptId"];
			if (string.IsNullOrEmpty(text) || string.IsNullOrEmpty(text2))
			{
				return;
			}
			YunEdu.BLL.JC_Department jc_Department = new YunEdu.BLL.JC_Department();
			YunEdu.Model.JC_Department model = jc_Department.GetModel(int.Parse(text2));
			DataSet dataSet = new DataSet();
			dataSet = this.bllTeacherDept.GetDeptUsers(int.Parse(text), model.DeptPath);
			if (dataSet != null && dataSet.Tables.Count > 0 && dataSet.Tables[0].Rows.Count > 0)
			{
				foreach (object obj in dataSet.Tables[0].Rows)
				{
					DataRow dataRow = (DataRow)obj;
					if (dataRow["MobilePhone"] != null && !string.IsNullOrEmpty(dataRow["MobilePhone"].ToString()))
					{
						dataRow["MobilePhone"] = DESEncrypt.Decrypt(dataRow["MobilePhone"].ToString());
					}
				}
			}
			context.Response.Write(JsonConvert.SerializeObject(dataSet));
		}

		// Token: 0x0600050E RID: 1294 RVA: 0x000692D0 File Offset: 0x000674D0
		private void GetTeachers(HttpContext context)
		{
			string text = context.Request.Form["SchoolId"];
			if (!string.IsNullOrEmpty(text))
			{
				DataSet userInfosBySchoolId = this.bllTeacherDept.GetUserInfosBySchoolId(int.Parse(text));
				if (userInfosBySchoolId != null && userInfosBySchoolId.Tables.Count > 0 && userInfosBySchoolId.Tables[0].Rows.Count > 0)
				{
					foreach (object obj in userInfosBySchoolId.Tables[0].Rows)
					{
						DataRow dataRow = (DataRow)obj;
						if (dataRow["MobilePhone"] != null && !string.IsNullOrEmpty(dataRow["MobilePhone"].ToString()))
						{
							dataRow["MobilePhone"] = DESEncrypt.Decrypt(dataRow["MobilePhone"].ToString());
						}
					}
				}
				context.Response.Write(JsonConvert.SerializeObject(userInfosBySchoolId));
			}
		}

		// Token: 0x17000032 RID: 50
		// (get) Token: 0x0600050F RID: 1295 RVA: 0x000693EC File Offset: 0x000675EC
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x04000A6C RID: 2668
		private YunEdu.BLL.JC_Department bllDepts = new YunEdu.BLL.JC_Department();

		// Token: 0x04000A6D RID: 2669
		private YunEdu.BLL.JC_TeacherDept bllTeacherDept = new YunEdu.BLL.JC_TeacherDept();

		// Token: 0x04000A6E RID: 2670
		private AdminCommonJC ac = new AdminCommonJC();

		// Token: 0x04000A6F RID: 2671
		private YunEdu.BLL.BM_Areas bllAreas = new YunEdu.BLL.BM_Areas();

		// Token: 0x04000A70 RID: 2672
		private YunEdu.Model.JC_Department modeDept = new YunEdu.Model.JC_Department();

		// Token: 0x04000A71 RID: 2673
		private YunEdu.BLL.JC_Department bllDept = new YunEdu.BLL.JC_Department();

		// Token: 0x04000A72 RID: 2674
		private string _teacherVisible = "true";

		// Token: 0x04000A73 RID: 2675
		private int _pageSize = 6;
	}
}
