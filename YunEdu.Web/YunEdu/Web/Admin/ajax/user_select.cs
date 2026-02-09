using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using System.Web;
using JsonHelper;
using Newtonsoft.Json;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Common.DEncrypt;
using YunEdu.DBUtility;
using YunEdu.Model;

namespace YunEdu.Web.Admin.ajax
{
	// Token: 0x02000043 RID: 67
	public class user_select : IHttpHandler
	{
		// Token: 0x06000178 RID: 376 RVA: 0x00016FA8 File Offset: 0x000151A8
		public void ProcessRequest(HttpContext context)
		{
			context.Response.ContentType = "application/json";
			this._applicationId = this.bll_application.GetApplicationId();
			string text = context.Request.Form["type"];
			string key;
			switch (key = text)
			{
			case "GetStudentList":
				this.GetStudentList(context);
				return;
			case "GetParentList":
				this.GetParentList(context);
				return;
			case "GetParentListGrade":
				this.GetParentListGrade(context);
				return;
			case "GetStudentListGrade":
				this.GetStudentListGrade(context);
				return;
			case "GetSchools":
				this.GetSchools(context);
				return;
			case "AnsyData":
				this.AnsyData(context);
				return;
			case "GetRoleUsers":
				this.GetRoleUsers(context);
				return;
			case "GetAllRoleUsers":
				this.GetAllRoleUsers(context);
				return;
			case "GetColumnUsers":
				this.GetColumnUsers(context);
				return;
			case "GetDeptUsers":
				this.GetDeptUsers(context);
				return;
			case "GetAllDeptUser":
				this.GetAllDeptUser(context);
				break;

				return;
			}
		}

		// Token: 0x06000179 RID: 377 RVA: 0x00017134 File Offset: 0x00015334
		private void GetStudentList(HttpContext context)
		{
			Guid classId;
			if (!string.IsNullOrEmpty(context.Request.Form["classId"]) && Guid.TryParse(context.Request.Form["classId"], out classId))
			{
				YunEdu.BLL.JC_StudentInfos jc_StudentInfos = new YunEdu.BLL.JC_StudentInfos();
				DataSet listByClass = jc_StudentInfos.GetListByClass(classId);
				context.Response.Write(Json.DataTableToJSON(listByClass.Tables[0], "dt"));
			}
		}

		// Token: 0x0600017A RID: 378 RVA: 0x000171AC File Offset: 0x000153AC
		private void GetStudentListGrade(HttpContext context)
		{
			Guid gradeId;
			if (!string.IsNullOrEmpty(context.Request.Form["gradeId"]) && Guid.TryParse(context.Request.Form["gradeId"], out gradeId))
			{
				YunEdu.BLL.JC_StudentInfos jc_StudentInfos = new YunEdu.BLL.JC_StudentInfos();
				DataSet listByGrade = jc_StudentInfos.GetListByGrade(gradeId);
				context.Response.Write(Json.DataTableToJSON(listByGrade.Tables[0], "dt"));
			}
		}

		// Token: 0x0600017B RID: 379 RVA: 0x00017224 File Offset: 0x00015424
		private void GetParentList(HttpContext context)
		{
			string s = context.Request.Form["schoolId"];
			Guid guid;
			if (!string.IsNullOrEmpty(context.Request.Form["classId"]) && Guid.TryParse(context.Request.Form["classId"], out guid))
			{
				YunEdu.BLL.JC_FamilyInfos jc_FamilyInfos = new YunEdu.BLL.JC_FamilyInfos();
				List<string> list = new List<string>();
				list.Add(guid.ToString());
				DataSet family = jc_FamilyInfos.GetFamily(int.Parse(s), "", list);
				context.Response.Write(Json.DataTableToJSON(family.Tables[0], "dt"));
			}
		}

		// Token: 0x0600017C RID: 380 RVA: 0x000172D8 File Offset: 0x000154D8
		private void GetParentListGrade(HttpContext context)
		{
			string s = context.Request.Form["schoolId"];
			Guid gradeId;
			if (!string.IsNullOrEmpty(context.Request.Form["gradeId"]) && Guid.TryParse(context.Request.Form["gradeId"], out gradeId))
			{
				YunEdu.BLL.JC_FamilyInfos jc_FamilyInfos = new YunEdu.BLL.JC_FamilyInfos();
				DataSet family = jc_FamilyInfos.GetFamily(int.Parse(s), "", gradeId);
				context.Response.Write(Json.DataTableToJSON(family.Tables[0], "dt"));
			}
		}

		// Token: 0x0600017D RID: 381 RVA: 0x00017370 File Offset: 0x00015570
		private void GetRoleUsers(HttpContext context)
		{
			int pageIndex = 1;
			if (!string.IsNullOrEmpty(context.Request.Form["currentPage"]))
			{
				pageIndex = int.Parse(context.Request.Form["currentPage"]);
			}
			string text = "aspnet_Users a left join aspnet_Membership b on a.UserId=b.UserId";
			string showField = "a.*,b.MobilePhone,b.ColumnID";
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("b.ColumnID is not null");
			if (!string.IsNullOrEmpty(context.Request.Form["schoolId"]))
			{
				stringBuilder.Append(" and b.ColumnID=" + context.Request.Form["schoolId"]);
			}
			if (!string.IsNullOrEmpty(context.Request.Form["roleId"]))
			{
				stringBuilder.Append(" and EXISTS (SELECT * FROM dbo.aspnet_UsersInRoles c WHERE c.UserId=a.UserId AND c.RoleId='" + DataSecurity.FilteSQLStr(context.Request.Form["roleId"]) + "')");
			}
			int count = GetRecordByPageOrder.GetCount(text, stringBuilder.ToString(), DbHelperSQL.CommonConnection);
			DataSet list = GetRecordByPageOrder.GetList(text, this._pageSize, pageIndex, showField, stringBuilder.ToString(), "UserName", DbHelperSQL.CommonConnection);
			if (list != null && list.Tables.Count > 0 && list.Tables[0].Rows.Count > 0)
			{
				list.Tables[0].Columns.Add("CName", typeof(string));
				list.Tables[0].Columns.Add("AreaName", typeof(string));
				foreach (object obj in list.Tables[0].Rows)
				{
					DataRow dataRow = (DataRow)obj;
					dataRow["CName"] = this.bll_users.GetCName(new Guid(dataRow["UserId"].ToString()));
					YunEdu.Model.BM_Areas model = this.bllArea.GetModel(int.Parse(dataRow["ColumnID"].ToString()));
					if (model != null)
					{
						dataRow["AreaName"] = model.AreaName;
					}
					if (dataRow["MobilePhone"] != null && !string.IsNullOrEmpty(dataRow["MobilePhone"].ToString()))
					{
						dataRow["MobilePhone"] = DESEncrypt.Decrypt(dataRow["MobilePhone"].ToString());
					}
				}
			}
			int num = (int)Math.Ceiling((double)count / (double)this._pageSize);
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("pages", num);
			dictionary.Add("dt", list.Tables[0]);
			context.Response.Write(JsonConvert.SerializeObject(dictionary));
		}

		// Token: 0x0600017E RID: 382 RVA: 0x00017680 File Offset: 0x00015880
		private void GetAllRoleUsers(HttpContext context)
		{
			Guid roleId;
			if (!string.IsNullOrEmpty(context.Request.Form["roleId"]) && !string.IsNullOrEmpty(context.Request.Form["schoolId"]) && Guid.TryParse(context.Request.Form["roleId"], out roleId))
			{
				DataSet list = this.bll_users.GetList(int.Parse(context.Request.Form["schoolId"]), roleId);
				if (list != null && list.Tables.Count > 0 && list.Tables[0].Rows.Count > 0)
				{
					list.Tables[0].Columns.Add("CName", typeof(string));
					list.Tables[0].Columns.Add("AreaName", typeof(string));
					foreach (object obj in list.Tables[0].Rows)
					{
						DataRow dataRow = (DataRow)obj;
						dataRow["CName"] = this.bll_users.GetCName(new Guid(dataRow["UserId"].ToString()));
						YunEdu.Model.BM_Areas model = this.bllArea.GetModel(int.Parse(dataRow["ColumnID"].ToString()));
						if (model != null)
						{
							dataRow["AreaName"] = model.AreaName;
						}
						if (dataRow["MobilePhone"] != null && !string.IsNullOrEmpty(dataRow["MobilePhone"].ToString()))
						{
							dataRow["MobilePhone"] = DESEncrypt.Decrypt(dataRow["MobilePhone"].ToString());
						}
					}
				}
				context.Response.Write(JsonConvert.SerializeObject(list));
			}
		}

		// Token: 0x0600017F RID: 383 RVA: 0x000178A4 File Offset: 0x00015AA4
		private void GetColumnUsers(HttpContext context)
		{
			if (!string.IsNullOrEmpty(context.Request.Form["columnId"]))
			{
				int columnId = 0;
				if (int.TryParse(context.Request.Form["columnId"], out columnId))
				{
					DataSet list = this.bll_users.GetList(columnId);
					if (list != null && list.Tables.Count > 0 && list.Tables[0].Rows.Count > 0)
					{
						list.Tables[0].Columns.Add("CName", typeof(string));
						list.Tables[0].Columns.Add("AreaName", typeof(string));
						foreach (object obj in list.Tables[0].Rows)
						{
							DataRow dataRow = (DataRow)obj;
							dataRow["CName"] = this.bll_users.GetCName(new Guid(dataRow["UserId"].ToString()));
							YunEdu.Model.BM_Areas model = this.bllArea.GetModel(int.Parse(dataRow["ColumnID"].ToString()));
							if (model != null)
							{
								dataRow["AreaName"] = model.AreaName;
							}
							if (dataRow["MobilePhone"] != null && !string.IsNullOrEmpty(dataRow["MobilePhone"].ToString()))
							{
								dataRow["MobilePhone"] = DESEncrypt.Decrypt(dataRow["MobilePhone"].ToString());
							}
						}
						context.Response.Write(JsonConvert.SerializeObject(list));
					}
				}
			}
		}

		// Token: 0x06000180 RID: 384 RVA: 0x00017A94 File Offset: 0x00015C94
		private void GetSchools(HttpContext context)
		{
			if (!string.IsNullOrEmpty(context.Request.Form["columnId"]))
			{
				DataSet list = this.bllArea.GetList("ParentId=" + context.Request.Form["columnId"] + " and IsSchool=1 and IsDelete=0");
				List<object> list2 = this.GetList(list.Tables[0], "ColumnID", "AreaName", "", "Role", "School", true);
				string s = JsonConvert.SerializeObject(list2);
				context.Response.Write(s);
			}
		}

		// Token: 0x06000181 RID: 385 RVA: 0x00017B30 File Offset: 0x00015D30
		private void GetDeptUsers(HttpContext context)
		{
			int pageIndex = 1;
			if (!string.IsNullOrEmpty(context.Request.Form["currentPage"]))
			{
				pageIndex = int.Parse(context.Request.Form["currentPage"]);
			}
			string text = "JC_TeacherDept b LEFT JOIN UserInfos a ON a.UserNo = b.TeacherNo LEFT JOIN JC_Department c ON b.DeptId = c.ID left join BM_Areas d on a.ColumnId=d.ColumnId";
			string showField = "a.UserNo UserName ,a.TName,a.MobilePhone Phone,a.UserId";
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("a.IsOrg=1");
			if (!string.IsNullOrEmpty(context.Request.Form["columnId"]))
			{
				stringBuilder.Append(" and a.ColumnID=" + context.Request.Form["columnId"]);
			}
			if (!string.IsNullOrEmpty(context.Request.Form["deptId"]))
			{
				this.modelDept = this.bllDept.GetModel(Convert.ToInt32(context.Request.Form["deptId"]));
				stringBuilder.Append(" and c.DeptPath+'|' like '" + this.modelDept.DeptPath + "|%'");
			}
			int count = GetRecordByPageOrder.GetCount(text, stringBuilder.ToString(), null);
			DataSet list = GetRecordByPageOrder.GetList(text, this._pageSize, pageIndex, showField, stringBuilder.ToString(), "a.UserNo", null);
			if (list != null && list.Tables.Count > 0 && list.Tables[0].Rows.Count > 0)
			{
				foreach (object obj in list.Tables[0].Rows)
				{
					DataRow dataRow = (DataRow)obj;
					if (dataRow["Phone"] != null && !string.IsNullOrEmpty(dataRow["Phone"].ToString()))
					{
						dataRow["Phone"] = DESEncrypt.Decrypt(dataRow["Phone"].ToString());
					}
				}
			}
			int num = (int)Math.Ceiling((double)count / (double)this._pageSize);
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("pages", num);
			dictionary.Add("dt", list.Tables[0]);
			context.Response.Write(JsonConvert.SerializeObject(dictionary));
		}

		// Token: 0x06000182 RID: 386 RVA: 0x00017D98 File Offset: 0x00015F98
		private void GetAllDeptUser(HttpContext context)
		{
			string text = context.Request.Form["columnId"];
			string value = context.Request.Form["deptId"];
			StringBuilder stringBuilder = new StringBuilder();
			if (!string.IsNullOrEmpty(text))
			{
				stringBuilder.Append("b.ColumnId=" + text);
				if (!string.IsNullOrEmpty(value))
				{
					this.modelDept = this.bllDept.GetModel(Convert.ToInt32(value));
					stringBuilder.Append(" and c.DeptPath+'|' like '" + this.modelDept.DeptPath + "|%'");
				}
				DataSet orgUserInfos = this.bll_teacherDept.GetOrgUserInfos(stringBuilder.ToString());
				if (orgUserInfos != null && orgUserInfos.Tables.Count > 0 && orgUserInfos.Tables[0].Rows.Count > 0)
				{
					foreach (object obj in orgUserInfos.Tables[0].Rows)
					{
						DataRow dataRow = (DataRow)obj;
						if (dataRow["Phone"] != null && !string.IsNullOrEmpty(dataRow["Phone"].ToString()))
						{
							dataRow["Phone"] = DESEncrypt.Decrypt(dataRow["Phone"].ToString());
						}
					}
				}
				context.Response.Write(JsonConvert.SerializeObject(orgUserInfos));
			}
		}

		// Token: 0x06000183 RID: 387 RVA: 0x00017F2C File Offset: 0x0001612C
		public void AnsyData(HttpContext context)
		{
			string text = context.Request.Form["id"];
			string a = context.Request.Form["childType"];
			new List<object>();
			try
			{
				List<object> list = new List<object>();
				if (a == "School")
				{
					string strWhere = "ParentID=" + text + " and IsDelete=0 and IsSub=0";
					DataTable table = this.bllArea.GetList(strWhere).Tables[0];
					list = this.GetList(table, "ColumnID", "AreaName", text, "Role", "School", false);
					List<object> allRoles = this.GetAllRoles(text);
					list.AddRange(allRoles);
				}
				else if (a == "Role")
				{
					list = this.GetAllRoles(text);
				}
				context.Response.Write(JsonConvert.SerializeObject(list));
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}

		// Token: 0x06000184 RID: 388 RVA: 0x00018020 File Offset: 0x00016220
		private List<object> GetAllRoles(string columnId)
		{
			List<object> result = new List<object>();
			DataSet list = this.bll_roles.GetList(string.Concat(new object[]
			{
				"ApplicationId='",
				this._applicationId,
				"' and ColumnId=",
				columnId
			}));
			if (list != null && list.Tables.Count > 0 && list.Tables[0].Rows.Count > 0)
			{
				result = this.GetList(list.Tables[0], "RoleId", "Description", columnId, "", "Role", false);
			}
			return result;
		}

		// Token: 0x06000185 RID: 389 RVA: 0x000183BC File Offset: 0x000165BC
		public List<object> GetList(DataTable table, string colId, string colName, string parentId, string childType, string curType, bool hasAreaCode = false)
		{
			List<object> result;
			try
			{
				int num = 0;
				List<object> list = new List<object>();
				string childType2 = string.Empty;
				foreach (object obj in table.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					childType2 = childType;
					bool flag = this.HasChild(childType, dataRow[colId].ToString());
					if (curType == "School")
					{
						if (flag)
						{
							if (curType == "School" && int.Parse(dataRow["ChildNum"].ToString()) > 0)
							{
								childType2 = "School";
								flag = true;
							}
							var item = new
							{
								id = dataRow[colId],
								pId = parentId,
								name = dataRow[colName],
								isParent = flag,
								childType = childType2,
								curType = curType,
								areaCode = (hasAreaCode ? dataRow["AreaCode"].ToString() : "")
							};
							list.Add(item);
							num++;
						}
					}
					else
					{
						var item2 = new
						{
							id = dataRow[colId],
							pId = parentId,
							name = dataRow[colName],
							isParent = flag,
							childType = childType2,
							curType = curType,
							areaCode = (hasAreaCode ? dataRow["AreaCode"].ToString() : "")
						};
						list.Add(item2);
						num++;
					}
				}
				result = list;
			}
			catch (Exception)
			{
				throw;
			}
			return result;
		}

		// Token: 0x06000186 RID: 390 RVA: 0x00018544 File Offset: 0x00016744
		private bool HasChild(string childType, string currentId)
		{
			int num = 0;
			if (childType == "School")
			{
				num = this.bllArea.GetListCount("ParentID=" + currentId);
			}
			else if (childType == "Role")
			{
				DataSet list = this.bll_roles.GetList(string.Concat(new object[]
				{
					"ApplicationId='",
					this._applicationId,
					"' and ColumnId=",
					currentId
				}));
				if (list != null && list.Tables.Count > 0 && list.Tables[0].Rows.Count > 0)
				{
					num = list.Tables[0].Rows.Count;
				}
			}
			return num > 0;
		}

		// Token: 0x17000022 RID: 34
		// (get) Token: 0x06000187 RID: 391 RVA: 0x0001860C File Offset: 0x0001680C
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x040002B9 RID: 697
		private YunEdu.BLL.BM_Areas bllArea = new YunEdu.BLL.BM_Areas();

		// Token: 0x040002BA RID: 698
		private YunEdu.BLL.aspnet_Roles bll_roles = new YunEdu.BLL.aspnet_Roles();

		// Token: 0x040002BB RID: 699
		private YunEdu.BLL.aspnet_Users bll_users = new YunEdu.BLL.aspnet_Users();

		// Token: 0x040002BC RID: 700
		private YunEdu.BLL.aspnet_Applications bll_application = new YunEdu.BLL.aspnet_Applications();

		// Token: 0x040002BD RID: 701
		private YunEdu.BLL.JC_Department bllDept = new YunEdu.BLL.JC_Department();

		// Token: 0x040002BE RID: 702
		private YunEdu.Model.JC_Department modelDept = new YunEdu.Model.JC_Department();

		// Token: 0x040002BF RID: 703
		private YunEdu.BLL.JC_TeacherDept bll_teacherDept = new YunEdu.BLL.JC_TeacherDept();

		// Token: 0x040002C0 RID: 704
		private Guid _applicationId;

		// Token: 0x040002C1 RID: 705
		private int _pageSize = 6;
	}
}
