using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using Newtonsoft.Json;
using XYArea;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace YunEdu.Web.Admin.ajax
{
	// Token: 0x0200002B RID: 43
	public class area_select : IHttpHandler
	{
		// Token: 0x060000EA RID: 234 RVA: 0x0000C9F4 File Offset: 0x0000ABF4
		public void ProcessRequest(HttpContext context)
		{
			if (context.User.Identity.IsAuthenticated)
			{
				string text = context.Request.QueryString["action"];
				string text2 = context.Request.QueryString["isHistory"];
				text2 = (string.IsNullOrEmpty(text2) ? "false" : text2);
				this._ac.CheckIsHistory(false);
				string key;
				switch (key = text)
				{
				case "GetArea":
					this.GetArea(context);
					break;
				case "GetSchool":
					this.GetSchool(context);
					break;
				case "GetGroupSchool":
					this.GetGroupSchool(context);
					break;
				case "GetTerm":
					this.GetTerm(context);
					break;
				case "GetGrade":
					this.GetGrade(context);
					break;
				case "GetClass":
					this.GetClass(context);
					break;
				case "GetSchoolAutoComplete":
					this.GetSchoolAutoComplete(context);
					break;
				}
				this._ac.CheckIsHistory(text2.Equals("true"));
			}
		}

		// Token: 0x060000EB RID: 235 RVA: 0x0000CB5C File Offset: 0x0000AD5C
		private void GetSchoolAutoComplete(HttpContext context)
		{
			string text = DataSecurity.FilterSqlKeyword(HttpUtility.UrlDecode(context.Request.QueryString["name"].Trim()));
			string text2 = string.Concat(new string[]
			{
				"IsDelete=0 and IsSub=0 and AreaName like '%",
				text,
				"%' and ColumnPath like '",
				this._ac.modelAreaUser.ColumnPath,
				"|%'"
			});
			if (context.Request.QueryString["ischool"] == "1")
			{
				text2 += " and IsSchool>0";
			}
			DataTable dataTable = new YunEdu.BLL.BM_Areas().GetList(50, text2, "customOrderId asc,ColumnOrder asc").Tables[0];
			if (dataTable != null && dataTable.Rows.Count > 0)
			{
				foreach (object obj in dataTable.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					int num = int.Parse(dataRow["ColumnDepth"].ToString());
					if (num > 4)
					{
						YunEdu.Model.BM_Areas model = this.bllArea.GetModel(int.Parse(dataRow["ParentId"].ToString()));
						dataRow["GroupId"] = model.GroupId;
					}
					else if (num == 4 && int.Parse(dataRow["IsSchool"].ToString()) == 2)
					{
						dataRow["GroupId"] = dataRow["ColumnId"];
					}
				}
			}
			context.Response.Write(JsonConvert.SerializeObject(dataTable));
		}

		// Token: 0x060000EC RID: 236 RVA: 0x0000CD1C File Offset: 0x0000AF1C
		private void GetArea(HttpContext context)
		{
			int num = 0;
			if (int.TryParse(context.Request.QueryString["ParentId"], out num))
			{
				Dictionary<string, object> dictionary = new Dictionary<string, object>();
				List<AreaInfo> list = new List<AreaInfo>();
				string text = "ParentID=" + num.ToString() + " and IsDelete=0 and IsSub=0 and IsSchool=0";
				if (num == 0)
				{
					text += " and ColumnId=1";
				}
				List<YunEdu.Model.BM_Areas> modelList = this.bllArea.GetModelList(text);
				foreach (YunEdu.Model.BM_Areas bm_Areas in modelList)
				{
					list.Add(new AreaInfo
					{
						ColumnId = bm_Areas.ColumnID,
						ColumnPath = bm_Areas.ColumnPath,
						ColumnDepth = bm_Areas.ColumnDepth,
						AreaName = bm_Areas.AreaName,
						ParentId = bm_Areas.ParentID.Value,
						IsSchool = bm_Areas.IsSchool,
						GroupId = bm_Areas.GroupId
					});
				}
				dictionary.Add("dt", list);
				context.Response.Write(JsonConvert.SerializeObject(dictionary));
			}
		}

		// Token: 0x060000ED RID: 237 RVA: 0x0000CE68 File Offset: 0x0000B068
		private void GetSchool(HttpContext context)
		{
			int num = 0;
			if (int.TryParse(context.Request.QueryString["ParentId"], out num))
			{
				Dictionary<string, object> dictionary = new Dictionary<string, object>();
				List<AreaInfo> list = new List<AreaInfo>();
				string text = "ParentID=" + num.ToString() + " and IsDelete=0 and IsSub=0 and IsSchool>0 and ISNULL(GroupId,'')=''";
				if (num == 0)
				{
					text += " and ColumnId=1";
				}
				List<YunEdu.Model.BM_Areas> modelList = this.bllArea.GetModelList(text);
				foreach (YunEdu.Model.BM_Areas bm_Areas in modelList)
				{
					list.Add(new AreaInfo
					{
						ColumnId = bm_Areas.ColumnID,
						ColumnPath = bm_Areas.ColumnPath,
						ColumnDepth = bm_Areas.ColumnDepth,
						AreaName = bm_Areas.AreaName,
						ParentId = bm_Areas.ParentID.Value,
						IsSchool = bm_Areas.IsSchool,
						GroupId = bm_Areas.GroupId
					});
				}
				dictionary.Add("dt", list);
				context.Response.Write(JsonConvert.SerializeObject(dictionary));
			}
		}

		// Token: 0x060000EE RID: 238 RVA: 0x0000CFB4 File Offset: 0x0000B1B4
		private void GetGroupSchool(HttpContext context)
		{
			int num = 0;
			if (int.TryParse(context.Request.QueryString["GroupId"], out num))
			{
				Dictionary<string, object> dictionary = new Dictionary<string, object>();
				List<AreaInfo> list = new List<AreaInfo>();
				string strWhere = "GroupId='" + num.ToString() + "' and IsDelete=0 and IsSub=0";
				List<YunEdu.Model.BM_Areas> modelList = this.bllArea.GetModelList(strWhere);
				foreach (YunEdu.Model.BM_Areas bm_Areas in modelList)
				{
					list.Add(new AreaInfo
					{
						ColumnId = bm_Areas.ColumnID,
						ColumnPath = bm_Areas.ColumnPath,
						ColumnDepth = bm_Areas.ColumnDepth,
						AreaName = bm_Areas.AreaName,
						ParentId = bm_Areas.ParentID.Value,
						IsSchool = bm_Areas.IsSchool,
						GroupId = bm_Areas.GroupId
					});
				}
				dictionary.Add("dt", list);
				context.Response.Write(JsonConvert.SerializeObject(dictionary));
			}
		}

		// Token: 0x060000EF RID: 239 RVA: 0x0000D0F0 File Offset: 0x0000B2F0
		private void GetTerm(HttpContext context)
		{
			int schoolColumnId = 0;
			if (int.TryParse(context.Request.QueryString["ColumnId"], out schoolColumnId))
			{
				Dictionary<string, object> dictionary = new Dictionary<string, object>();
				List<TermInfo> list = new List<TermInfo>();
				DataSet termList = this.bllTerm.GetTermList(schoolColumnId);
				if (termList != null && termList.Tables.Count > 0 && termList.Tables[0].Rows.Count > 0)
				{
					foreach (object obj in termList.Tables[0].Rows)
					{
						DataRow dataRow = (DataRow)obj;
						list.Add(new TermInfo
						{
							Id = dataRow["ID"].ToString() + "|" + dataRow["IsCurrentTerm"].ToString(),
							Name = dataRow["FullTermName"].ToString(),
							SchoolYear = dataRow["SchoolYear"].ToString(),
							IsCurrent = bool.Parse(dataRow["IsCurrentTerm"].ToString())
						});
					}
				}
				dictionary.Add("dt", list);
				context.Response.Write(JsonConvert.SerializeObject(dictionary));
			}
		}

		// Token: 0x060000F0 RID: 240 RVA: 0x0000D278 File Offset: 0x0000B478
		private void GetGrade(HttpContext context)
		{
			string text = context.Request.QueryString["ParentId"];
			YunEdu.Model.JC_TermInfos jc_TermInfos;
			if (!bool.Parse(context.Request.QueryString["IsTermEnable"]))
			{
				int schoolColumnId;
				if (!int.TryParse(text, out schoolColumnId))
				{
					return;
				}
				jc_TermInfos = this.bllTerm.GetCurTerm(schoolColumnId);
			}
			else
			{
				string[] array = text.Split(new char[]
				{
					'|'
				});
				Guid id;
				if (!Guid.TryParse(array[0], out id))
				{
					return;
				}
				jc_TermInfos = this.bllTerm.GetModel(id);
			}
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			List<GradeInfo> list = new List<GradeInfo>();
			if (jc_TermInfos != null)
			{
				DataSet dataSet = null;
				if (this._ac.RoleLevel != null && this._ac.RoleLevel.Length > 0 && !string.IsNullOrEmpty(this._ac.UserId))
				{
					if (this._ac.RoleLevel.Contains(1.ToString()) || this._ac.RoleLevel.Contains(2.ToString()) || this._ac.RoleLevel.Contains(3.ToString()) || this._ac.RoleLevel.Contains(4.ToString()))
					{
						dataSet = this.bllGrade.GetGradeBySchoolYear(jc_TermInfos.SchoolColumnId.ToString(), jc_TermInfos.SchoolYear);
					}
					else if (this._ac.RoleLevel.Contains(6.ToString()))
					{
						dataSet = this.bllSubjects.GetTeachGrade(jc_TermInfos.SchoolColumnId, this._ac.UserName, jc_TermInfos.SchoolYear);
					}
					else if (this._ac.RoleLevel.Contains(8.ToString()))
					{
						if (this._ac.StudentId != Guid.Empty)
						{
							YunEdu.Model.JC_StudentInfos model = this.bllStudent.GetModel(this._ac.StudentId);
							if (model != null)
							{
								YunEdu.Model.JC_GradeInfos model2 = this.bllGrade.GetModel(model.GradeID);
								if (model2 != null)
								{
									list.Add(new GradeInfo
									{
										Id = model2.ID.ToString(),
										Name = model2.GradeName
									});
								}
							}
						}
					}
					else if (this._ac.RoleLevel.Contains(7.ToString()))
					{
						YunEdu.Model.JC_StudentInfos model3 = this.bllStudent.GetModel(new Guid(this._ac.UserId));
						YunEdu.Model.JC_GradeInfos model4 = this.bllGrade.GetModel(model3.GradeID);
						list.Add(new GradeInfo
						{
							Id = model4.ID.ToString(),
							Name = model4.GradeName
						});
					}
				}
				else
				{
					dataSet = this.bllGrade.GetGradeBySchoolYear(jc_TermInfos.SchoolColumnId.ToString(), jc_TermInfos.SchoolYear);
				}
				if (dataSet != null && dataSet.Tables.Count > 0 && dataSet.Tables[0].Rows.Count > 0)
				{
					foreach (object obj in dataSet.Tables[0].Rows)
					{
						DataRow dataRow = (DataRow)obj;
						list.Add(new GradeInfo
						{
							Id = dataRow["ID"].ToString(),
							Name = dataRow["GradeName"].ToString()
						});
					}
				}
			}
			dictionary.Add("dt", list);
			context.Response.Write(JsonConvert.SerializeObject(dictionary));
		}

		// Token: 0x060000F1 RID: 241 RVA: 0x0000D688 File Offset: 0x0000B888
		private void GetClass(HttpContext context)
		{
			Guid guid = Guid.Parse(context.Request.QueryString["ParentId"]);
			try
			{
				YunEdu.Model.JC_GradeInfos model = this.bllGrade.GetModel(guid);
				int value = model.SchoolColumnId.Value;
				Dictionary<string, object> dictionary = new Dictionary<string, object>();
				List<ClassInfo> list = new List<ClassInfo>();
				DataSet dataSet = null;
				if (this._ac.RoleLevel != null && this._ac.RoleLevel.Length > 0 && !string.IsNullOrEmpty(this._ac.UserId))
				{
					if (this._ac.RoleLevel.Contains(1.ToString()) || this._ac.RoleLevel.Contains(2.ToString()) || this._ac.RoleLevel.Contains(3.ToString()) || this._ac.RoleLevel.Contains(4.ToString()))
					{
						dataSet = this.bllClass.GetList("GradeId='" + guid + "'", "*", "OrderId");
					}
					else if (this._ac.RoleLevel.Contains(6.ToString()))
					{
						dataSet = this.bllSubjects.GetTeachClass(value, this._ac.UserName, guid.ToString());
					}
					else if (this._ac.RoleLevel.Contains(8.ToString()))
					{
						if (this._ac.StudentId != Guid.Empty)
						{
							YunEdu.Model.JC_StudentInfos model2 = this.bllStudent.GetModel(this._ac.StudentId);
							if (model2 != null)
							{
								YunEdu.Model.JC_ClassInfos model3 = this.bllClass.GetModel(model2.ClassID);
								if (model3 != null)
								{
									list.Add(new ClassInfo
									{
										Id = model3.ID.ToString(),
										Name = model3.ClassName
									});
								}
							}
						}
					}
					else if (this._ac.RoleLevel.Contains(7.ToString()))
					{
						YunEdu.Model.JC_StudentInfos model4 = this.bllStudent.GetModel(new Guid(this._ac.UserId));
						YunEdu.Model.JC_ClassInfos model5 = this.bllClass.GetModel(model4.ClassID);
						list.Add(new ClassInfo
						{
							Id = model5.ID.ToString(),
							Name = model5.ClassName
						});
					}
				}
				else
				{
					dataSet = this.bllClass.GetList("GradeId='" + guid + "'", "*", "OrderId");
				}
				if (dataSet != null && dataSet.Tables.Count > 0 && dataSet.Tables[0].Rows.Count > 0)
				{
					foreach (object obj in dataSet.Tables[0].Rows)
					{
						DataRow dataRow = (DataRow)obj;
						list.Add(new ClassInfo
						{
							Id = dataRow["ID"].ToString(),
							Name = dataRow["ClassName"].ToString()
						});
					}
				}
				dictionary.Add("dt", list);
				context.Response.Write(JsonConvert.SerializeObject(dictionary));
			}
			catch (Exception)
			{
			}
		}

		// Token: 0x17000009 RID: 9
		// (get) Token: 0x060000F2 RID: 242 RVA: 0x0000DA80 File Offset: 0x0000BC80
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0400025A RID: 602
		private YunEdu.BLL.BM_Areas bllArea = new YunEdu.BLL.BM_Areas();

		// Token: 0x0400025B RID: 603
		private YunEdu.BLL.JC_TermInfos bllTerm = new YunEdu.BLL.JC_TermInfos();

		// Token: 0x0400025C RID: 604
		private YunEdu.BLL.JC_GradeInfos bllGrade = new YunEdu.BLL.JC_GradeInfos();

		// Token: 0x0400025D RID: 605
		private YunEdu.BLL.JC_ClassInfos bllClass = new YunEdu.BLL.JC_ClassInfos();

		// Token: 0x0400025E RID: 606
		private YunEdu.BLL.JC_Subjects bllSubjects = new YunEdu.BLL.JC_Subjects();

		// Token: 0x0400025F RID: 607
		private YunEdu.BLL.JC_StudentInfos bllStudent = new YunEdu.BLL.JC_StudentInfos();

		// Token: 0x04000260 RID: 608
		private AdminCommonJC _ac = new AdminCommonJC();
	}
}
