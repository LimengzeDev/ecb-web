using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using Newtonsoft.Json;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Model;

namespace YunEdu.Web.Admin.ajax
{
	// Token: 0x0200010C RID: 268
	public class TreeData : IHttpHandler
	{
		// Token: 0x06000722 RID: 1826 RVA: 0x00099D38 File Offset: 0x00097F38
		public void ProcessRequest(HttpContext context)
		{
			string text = context.Request.Form["ajaxMethod"].ToString();
			this._module = context.Request.Form["module"];
			string a;
			if ((a = text) != null)
			{
				if (a == "FirstAnsyData")
				{
					this.FirstAnsyData(context);
					return;
				}
				if (!(a == "AnsyData"))
				{
					return;
				}
				this.AnsyData(context);
			}
		}

		// Token: 0x06000723 RID: 1827 RVA: 0x00099DAC File Offset: 0x00097FAC
		public void FirstAnsyData(HttpContext context)
		{
			try
			{
				string columnPath = this.ac.modelAreaUser.ColumnPath;
				string strWhere = "ColumnId=" + this.ac.modelAreaUser.ColumnID;
				DataTable table = this.bllArea.GetList(strWhere).Tables[0];
				List<object> value = new List<object>();
				if (this.ac.RoleLevel.Contains(1.ToString()))
				{
					value = this.GetList(table, "ColumnID", "AreaName", "", "City", "Province", true);
				}
				else if (this.ac.RoleLevel.Contains(2.ToString()))
				{
					value = this.GetList(table, "ColumnID", "AreaName", "", "Country", "City", true);
				}
				else if (this.ac.RoleLevel.Contains(3.ToString()))
				{
					value = this.GetList(table, "ColumnID", "AreaName", "", "School", "Country", true);
				}
				else
				{
					value = this.GetList(table, "ColumnID", "AreaName", "", "Grade", "School", true);
				}
				context.Response.Write(JsonConvert.SerializeObject(value));
			}
			catch (Exception)
			{
			}
		}

		// Token: 0x06000724 RID: 1828 RVA: 0x00099F20 File Offset: 0x00098120
		public void AnsyData(HttpContext context)
		{
			string text = context.Request.Form["id"];
			string text2 = context.Request.Form["childType"];
			new List<object>();
			try
			{
				string columnPath = this.ac.modelAreaUser.ColumnPath;
				columnPath.Split(new char[]
				{
					'|'
				});
				List<object> list = new List<object>();
				if (text2.Contains("City"))
				{
					string strWhere = "ParentID=" + text;
					DataTable table = this.bllArea.GetList(strWhere).Tables[0];
					list.AddRange(this.GetList(table, "ColumnID", "AreaName", text, "Country", "City", true));
				}
				if (text2.Contains("Country"))
				{
					string strWhere = "ParentID=" + text;
					DataTable table = this.bllArea.GetList(strWhere).Tables[0];
					list.AddRange(this.GetList(table, "ColumnID", "AreaName", text, "School", "Country", true));
				}
				if (text2.Contains("School"))
				{
					string strWhere = string.Format("((ParentID={0} and isnull(GroupId,'')='') or GroupId='{0}') and IsDelete=0 and IsSub=0", text);
					DataTable table = this.bllArea.GetList(strWhere).Tables[0];
					list.AddRange(this.GetList(table, "ColumnID", "AreaName", text, "Grade", "School", false));
				}
				if (text2.Contains("Grade"))
				{
					DataTable table = this.GetGrade(text, context);
					list.AddRange(this.GetList(table, "ID", "GradeName", text, "Class", "Grade", false));
				}
				if (text2.Contains("Class"))
				{
					DataTable table = this.GetClass(text, context);
					list.AddRange(this.GetList(table, "ID", "ClassName", text, "Student", "Class", false));
				}
				if (text2.Contains("Student"))
				{
					DataTable table = this.bllStudent.GetList("ClassID='" + text + "'").Tables[0];
					list.AddRange(this.GetList(table, "ID", "StudentName", text, "", "Student", false));
				}
				context.Response.Write(JsonConvert.SerializeObject(list));
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}

		// Token: 0x06000725 RID: 1829 RVA: 0x0009A1A8 File Offset: 0x000983A8
		private bool HasChild(string childType, string currentId)
		{
			int num = 0;
			if (childType == "City" || childType == "Country")
			{
				num = this.bllArea.GetListCount("ParentID=" + currentId + " and IsDelete=0 and IsSub=0");
			}
			else if (childType == "School")
			{
				num = this.bllArea.GetListCount(string.Format("((ParentID={0} and isnull(GroupId,'')='') or GroupId='{0}') and IsDelete=0 and IsSub=0", currentId));
			}
			else if (childType == "Grade")
			{
				num = this.bllGrade.GetRecordCount("SchoolColumnId=" + currentId);
			}
			else if (childType == "Class")
			{
				num = this.bllClass.GetRecordCount("GradeId='" + currentId + "'");
			}
			else if (childType == "Student")
			{
				num = this.bllStudent.GetRecordCount("ClassID='" + currentId + "'");
			}
			return num > 0;
		}

		// Token: 0x06000726 RID: 1830 RVA: 0x0009A29C File Offset: 0x0009849C
		private DataTable GetGrade(string columnId, HttpContext context)
		{
			DataTable result = null;
			YunEdu.Model.JC_TermInfos jc_TermInfos = this.ac.ModelTermInfos(columnId);
			if (this.ac.RoleLevel.Contains(1.ToString()) || this.ac.RoleLevel.Contains(2.ToString()) || this.ac.RoleLevel.Contains(3.ToString()))
			{
				result = this.bllGrade.GetGradeBySchoolYear(jc_TermInfos.SchoolColumnId.ToString(), jc_TermInfos.SchoolYear).Tables[0];
			}
			else if (!this.ac.RoleLevel.Contains(6.ToString()) && this.ac.RoleLevel.Contains(4.ToString()))
			{
				result = this.bllGrade.GetGradeBySchoolYear(jc_TermInfos.SchoolColumnId.ToString(), jc_TermInfos.SchoolYear).Tables[0];
			}
			else if (this.ac.RoleLevel.Contains(6.ToString()))
			{
				if (this._module != null && this._module.ToLower().Equals("teacher"))
				{
					result = this.bllSubjects.GetTeachGrade(jc_TermInfos.SchoolColumnId, this.ac.UserName, jc_TermInfos.SchoolYear).Tables[0];
				}
				else if (this._module != null && this._module.ToLower().Equals("school") && this.ac.RoleLevel.Contains(4.ToString()))
				{
					result = this.bllGrade.GetGradeBySchoolYear(jc_TermInfos.SchoolColumnId.ToString(), jc_TermInfos.SchoolYear).Tables[0];
				}
			}
			else if (this.ac.RoleLevel.Contains(7.ToString()))
			{
				this.modelStudent = this.bllStudent.GetModel(new Guid(this.ac.UserId));
				if (this.modelStudent != null)
				{
					result = this.bllGrade.GetList("ID='" + this.modelStudent.GradeID + "'").Tables[0];
				}
			}
			else if (this.ac.RoleLevel.Contains(8.ToString()))
			{
				this.modelStudent = this.bllStudent.GetModel(this.ac.StudentId);
				if (this.modelStudent != null)
				{
					result = this.bllGrade.GetList("ID='" + this.modelStudent.GradeID + "'").Tables[0];
				}
			}
			return result;
		}

		// Token: 0x06000727 RID: 1831 RVA: 0x0009A584 File Offset: 0x00098784
		private DataTable GetClass(string gradeId, HttpContext context)
		{
			YunEdu.Model.JC_GradeInfos model = this.bllGrade.GetModel(new Guid(gradeId));
			DataTable result = null;
			if (this.ac.RoleLevel.Contains(1.ToString()) || this.ac.RoleLevel.Contains(2.ToString()) || this.ac.RoleLevel.Contains(3.ToString()))
			{
				result = this.bllClass.GetList("GradeId='" + model.ID + "'", "*", "OrderId").Tables[0];
			}
			else if (!this.ac.RoleLevel.Contains(6.ToString()) && this.ac.RoleLevel.Contains(4.ToString()))
			{
				result = this.bllClass.GetList("GradeId='" + model.ID + "'", "*", "OrderId").Tables[0];
			}
			else if (this.ac.RoleLevel.Contains(6.ToString()))
			{
				if (this._module != null && this._module.ToLower().Equals("teacher"))
				{
					result = this.bllSubjects.GetTeachClass(model.SchoolColumnId.Value, this.ac.UserName, model.ID.ToString()).Tables[0];
				}
				else if (this._module != null && this._module.ToLower().Equals("school") && this.ac.RoleLevel.Contains(4.ToString()))
				{
					result = this.bllClass.GetList("GradeId='" + model.ID + "'", "*", "OrderId").Tables[0];
				}
			}
			else if (this.ac.RoleLevel.Contains(7.ToString()))
			{
				this.modelStudent = this.bllStudent.GetModel(new Guid(this.ac.UserId));
				if (this.modelStudent != null)
				{
					result = this.bllClass.GetList("ID='" + this.modelStudent.ClassID + "'", "*", "OrderId").Tables[0];
				}
			}
			else if (this.ac.RoleLevel.Contains(8.ToString()))
			{
				this.modelStudent = this.bllStudent.GetModel(this.ac.StudentId);
				if (this.modelStudent != null)
				{
					result = this.bllClass.GetList("ID='" + this.modelStudent.ClassID + "'", "*", "OrderId").Tables[0];
				}
			}
			return result;
		}

		// Token: 0x06000728 RID: 1832 RVA: 0x0009AC30 File Offset: 0x00098E30
		public List<object> GetList(DataTable table, string colId, string colName, string parentId, string childType, string curType, bool hasAreaCode = false)
		{
			List<object> list = new List<object>();
			if (table != null)
			{
				try
				{
					int num = 0;
					string text = string.Empty;
					foreach (object obj in table.Rows)
					{
						DataRow dataRow = (DataRow)obj;
						text = childType;
						bool isParent = this.HasChild(childType, dataRow[colId].ToString());
						if (curType == "School" && this.HasChild(curType, dataRow[colId].ToString()))
						{
							text += ",School";
							isParent = true;
						}
						var item = new
						{
							id = dataRow[colId],
							pId = parentId,
							name = dataRow[colName],
							isParent = isParent,
							childType = text,
							curType = curType,
							groupId = ((curType != "School") ? "" : ((dataRow["GroupId"] == null) ? "" : dataRow["GroupId"])),
							areaCode = (hasAreaCode ? dataRow["AreaCode"].ToString() : "")
						};
						list.Add(item);
						num++;
					}
				}
				catch (Exception)
				{
				}
			}
			return list;
		}

		// Token: 0x17000063 RID: 99
		// (get) Token: 0x06000729 RID: 1833 RVA: 0x0009AD98 File Offset: 0x00098F98
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x04000D6E RID: 3438
		private AdminCommonJC ac = new AdminCommonJC();

		// Token: 0x04000D6F RID: 3439
		private YunEdu.BLL.JC_GradeInfos bllGrade = new YunEdu.BLL.JC_GradeInfos();

		// Token: 0x04000D70 RID: 3440
		private YunEdu.BLL.JC_ClassInfos bllClass = new YunEdu.BLL.JC_ClassInfos();

		// Token: 0x04000D71 RID: 3441
		private YunEdu.BLL.JC_StudentInfos bllStudent = new YunEdu.BLL.JC_StudentInfos();

		// Token: 0x04000D72 RID: 3442
		private YunEdu.Model.JC_StudentInfos modelStudent = new YunEdu.Model.JC_StudentInfos();

		// Token: 0x04000D73 RID: 3443
		private YunEdu.BLL.UserInfos bllUserInfo = new YunEdu.BLL.UserInfos();

		// Token: 0x04000D74 RID: 3444
		private YunEdu.Model.UserInfos modelUserInfo = new YunEdu.Model.UserInfos();

		// Token: 0x04000D75 RID: 3445
		private YunEdu.BLL.BM_Areas bllArea = new YunEdu.BLL.BM_Areas();

		// Token: 0x04000D76 RID: 3446
		private YunEdu.Model.BM_Areas modelArea = new YunEdu.Model.BM_Areas();

		// Token: 0x04000D77 RID: 3447
		private YunEdu.BLL.JC_Subjects bllSubjects = new YunEdu.BLL.JC_Subjects();

		// Token: 0x04000D78 RID: 3448
		private YunEdu.BLL.JC_FamilyInfos bllFamily = new YunEdu.BLL.JC_FamilyInfos();

		// Token: 0x04000D79 RID: 3449
		private YunEdu.BLL.JC_TermInfos bllTerms = new YunEdu.BLL.JC_TermInfos();

		// Token: 0x04000D7A RID: 3450
		public string _module = string.Empty;
	}
}
