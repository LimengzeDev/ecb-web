using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using System.Web;
using Newtonsoft.Json;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Common.DEncrypt;
using YunEdu.Model;

namespace YunEdu.Web.Admin.ajax
{
	// Token: 0x0200003E RID: 62
	public class teacher_info : IHttpHandler
	{
		// Token: 0x0600015C RID: 348 RVA: 0x00015020 File Offset: 0x00013220
		public void ProcessRequest(HttpContext context)
		{
			context.Response.ContentType = "application/json";
			string text = context.Request.Form["type"];
			string a;
			if (text != null && (a = text) != null)
			{
				if (a == "GetAddress")
				{
					this.GetAddress(context);
					return;
				}
				if (!(a == "GetBirthDay"))
				{
					return;
				}
				this.GetBirthDay(context);
			}
		}

		// Token: 0x0600015D RID: 349 RVA: 0x00015088 File Offset: 0x00013288
		private void GetAddress(HttpContext context)
		{
			string s = string.Empty;
			YunEdu.Model.BM_Areas bm_Areas = null;
			if (context.Request.Cookies["UserId"] != null)
			{
				string text = context.Request.Form["columnId"];
				string deptId = context.Request.Form["deptId"];
				string name = DataSecurity.FilteSQLStrAll(context.Request.Form["name"]);
				if (!string.IsNullOrEmpty(text))
				{
					bm_Areas = this.bllArea.GetModel(int.Parse(text));
				}
				else
				{
					Guid userId = new Guid(DESEncrypt.Decrypt(context.Request.Cookies["UserId"].Value));
					DataSet areaInfo = this.bllArea.GetAreaInfo(userId);
					if (areaInfo != null && areaInfo.Tables.Count > 0 && areaInfo.Tables[0].Rows.Count > 0)
					{
						bm_Areas = this.bllArea.DataTableToList(areaInfo.Tables[0])[0];
					}
				}
				if (bm_Areas != null && bm_Areas.ColumnDepth < 4)
				{
					s = this.GetSchoolAddress(bm_Areas.ColumnID.ToString(), deptId, name);
				}
				else
				{
					s = this.GetSchoolAddress(bm_Areas.ColumnID.ToString(), deptId, name);
				}
			}
			context.Response.Write(s);
		}

		// Token: 0x0600015E RID: 350 RVA: 0x000151EC File Offset: 0x000133EC
		private void GetBirthDay(HttpContext context)
		{
			string s = string.Empty;
			Dictionary<string, List<teacher_info.TeacherInfo>> dictionary = new Dictionary<string, List<teacher_info.TeacherInfo>>();
			if (context.Request.Cookies["UserId"] != null)
			{
				string str = context.Request.Form["columnId"];
				string text = context.Request.Form["deptId"];
				string month = context.Request.Form["month"];
				string name = context.Request.Form["name"];
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append("ColumnId=" + str);
				if (!string.IsNullOrEmpty(text))
				{
					stringBuilder.Append(" and ID=" + text);
				}
				DataSet list = this.bllDept.GetList(0, stringBuilder.ToString(), "OrderId");
				if (list != null && list.Tables.Count > 0)
				{
					foreach (object obj in list.Tables[0].Rows)
					{
						DataRow dataRow = (DataRow)obj;
						DataSet listByDeptId = this.bllTeacherDept.GetListByDeptId(dataRow["ID"].ToString(), month, name);
						if (listByDeptId != null && listByDeptId.Tables.Count > 0 && listByDeptId.Tables[0].Rows.Count > 0)
						{
							List<teacher_info.TeacherInfo> list2 = new List<teacher_info.TeacherInfo>();
							foreach (object obj2 in listByDeptId.Tables[0].Rows)
							{
								DataRow dataRow2 = (DataRow)obj2;
								list2.Add(new teacher_info.TeacherInfo
								{
									Name = dataRow2["TName"].ToString(),
									BirthDay = dataRow2["Birthday"].ToString()
								});
							}
							dictionary.Add(dataRow["ID"].ToString() + "," + dataRow["DeptName"], list2);
						}
					}
				}
			}
			s = JsonConvert.SerializeObject(dictionary);
			context.Response.Write(s);
		}

		// Token: 0x0600015F RID: 351 RVA: 0x00015490 File Offset: 0x00013690
		private string GetOrgAddress(string columnId, string deptId)
		{
			string empty = string.Empty;
			Dictionary<string, List<teacher_info.TeacherInfo>> dictionary = new Dictionary<string, List<teacher_info.TeacherInfo>>();
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("ColumnId=" + columnId);
			if (!string.IsNullOrEmpty(deptId))
			{
				stringBuilder.Append(" and ID=" + deptId);
			}
			DataSet list = this.bllDept.GetList(0, stringBuilder.ToString(), "OrderId");
			if (list != null && list.Tables.Count > 0)
			{
				foreach (object obj in list.Tables[0].Rows)
				{
					DataRow dataRow = (DataRow)obj;
					DataSet list2 = this.bllArea.GetList("DeptId=" + dataRow["ID"].ToString());
					if (list2 != null && list2.Tables.Count > 0 && list2.Tables[0].Rows.Count > 0)
					{
						List<teacher_info.TeacherInfo> list3 = new List<teacher_info.TeacherInfo>();
						foreach (object obj2 in list2.Tables[0].Rows)
						{
							DataRow dataRow2 = (DataRow)obj2;
							list3.Add(new teacher_info.TeacherInfo
							{
								Name = dataRow2["AreaName"].ToString(),
								Phone = dataRow2["Phone"].ToString()
							});
						}
						dictionary.Add(dataRow["ID"].ToString() + "," + dataRow["DeptName"], list3);
					}
				}
			}
			return JsonConvert.SerializeObject(dictionary);
		}

		// Token: 0x06000160 RID: 352 RVA: 0x000156B4 File Offset: 0x000138B4
		private string GetSchoolAddress(string columnId, string deptId, string _name)
		{
			string empty = string.Empty;
			Dictionary<string, List<teacher_info.TeacherInfo>> dictionary = new Dictionary<string, List<teacher_info.TeacherInfo>>();
			StringBuilder stringBuilder = new StringBuilder();
			this.bllArea.GetModel(int.Parse(columnId));
			stringBuilder.Append("ColumnId=" + columnId);
			if (!string.IsNullOrEmpty(deptId))
			{
				stringBuilder.Append(" and ID=" + deptId);
			}
			DataSet list = this.bllDept.GetList(0, stringBuilder.ToString(), "OrderId");
			if (list != null && list.Tables.Count > 0)
			{
				foreach (object obj in list.Tables[0].Rows)
				{
					DataRow dataRow = (DataRow)obj;
					DataSet listByDeptId = this.bllTeacherDept.GetListByDeptId(dataRow["ID"].ToString(), _name);
					if (listByDeptId != null && listByDeptId.Tables.Count > 0 && listByDeptId.Tables[0].Rows.Count > 0)
					{
						List<teacher_info.TeacherInfo> list2 = new List<teacher_info.TeacherInfo>();
						foreach (object obj2 in listByDeptId.Tables[0].Rows)
						{
							DataRow dataRow2 = (DataRow)obj2;
							teacher_info.TeacherInfo teacherInfo = new teacher_info.TeacherInfo();
							teacherInfo.Name = dataRow2["TName"].ToString();
							if (dataRow2["MobilePhone"] != null && !string.IsNullOrEmpty(dataRow2["MobilePhone"].ToString()))
							{
								teacherInfo.Phone = DESEncrypt.Decrypt(dataRow2["MobilePhone"].ToString());
							}
							else
							{
								teacherInfo.Phone = "";
							}
							list2.Add(teacherInfo);
						}
						dictionary.Add(dataRow["ID"].ToString() + "," + dataRow["DeptName"], list2);
					}
				}
			}
			return JsonConvert.SerializeObject(dictionary);
		}

		// Token: 0x1700001C RID: 28
		// (get) Token: 0x06000161 RID: 353 RVA: 0x00015920 File Offset: 0x00013B20
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x040002A6 RID: 678
		private YunEdu.BLL.BM_Areas bllArea = new YunEdu.BLL.BM_Areas();

		// Token: 0x040002A7 RID: 679
		private YunEdu.BLL.JC_Department bllDept = new YunEdu.BLL.JC_Department();

		// Token: 0x040002A8 RID: 680
		private YunEdu.BLL.JC_TeacherDept bllTeacherDept = new YunEdu.BLL.JC_TeacherDept();

		// Token: 0x0200003F RID: 63
		private class TeacherInfo
		{
			// Token: 0x1700001D RID: 29
			// (get) Token: 0x06000163 RID: 355 RVA: 0x0001594C File Offset: 0x00013B4C
			// (set) Token: 0x06000164 RID: 356 RVA: 0x00015954 File Offset: 0x00013B54
			public string Name { get; set; }

			// Token: 0x1700001E RID: 30
			// (get) Token: 0x06000165 RID: 357 RVA: 0x0001595D File Offset: 0x00013B5D
			// (set) Token: 0x06000166 RID: 358 RVA: 0x00015965 File Offset: 0x00013B65
			[JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
			public string Phone { get; set; }

			// Token: 0x1700001F RID: 31
			// (get) Token: 0x06000167 RID: 359 RVA: 0x0001596E File Offset: 0x00013B6E
			// (set) Token: 0x06000168 RID: 360 RVA: 0x00015976 File Offset: 0x00013B76
			[JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
			public string BirthDay { get; set; }
		}
	}
}
