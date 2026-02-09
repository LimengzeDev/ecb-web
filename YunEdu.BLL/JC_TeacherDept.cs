using System;
using System.Collections.Generic;
using System.Data;
using YunEdu.Common;
using YunEdu.DALFactory;
using YunEdu.IDAL;
using YunEdu.Model;

namespace YunEdu.BLL
{
	// Token: 0x02000042 RID: 66
	public class JC_TeacherDept
	{
		// Token: 0x0600043E RID: 1086 RVA: 0x0000FEE0 File Offset: 0x0000EEE0
		public bool Exists(Guid ID)
		{
			return this.dal.Exists(ID);
		}

		// Token: 0x0600043F RID: 1087 RVA: 0x0000FF00 File Offset: 0x0000EF00
		public bool Add(JC_TeacherDept model)
		{
			return this.dal.Add(model);
		}

		// Token: 0x06000440 RID: 1088 RVA: 0x0000FF20 File Offset: 0x0000EF20
		public bool Update(JC_TeacherDept model)
		{
			return this.dal.Update(model);
		}

		// Token: 0x06000441 RID: 1089 RVA: 0x0000FF40 File Offset: 0x0000EF40
		public bool Delete(Guid ID)
		{
			return this.dal.Delete(ID);
		}

		// Token: 0x06000442 RID: 1090 RVA: 0x0000FF60 File Offset: 0x0000EF60
		public bool DeleteList(string IDlist)
		{
			return this.dal.DeleteList(PageValidate.SafeLongFilter(IDlist, 0L, ','));
		}

		// Token: 0x06000443 RID: 1091 RVA: 0x0000FF88 File Offset: 0x0000EF88
		public JC_TeacherDept GetModel(Guid ID)
		{
			return this.dal.GetModel(ID);
		}

		// Token: 0x06000444 RID: 1092 RVA: 0x0000FFA8 File Offset: 0x0000EFA8
		public JC_TeacherDept GetModelByCache(Guid ID)
		{
			string cacheKey = "JC_TeacherDeptModel-" + ID;
			object obj = YunEdu.Common.DataCache.GetCache(cacheKey);
			if (obj == null)
			{
				try
				{
					obj = this.dal.GetModel(ID);
					if (obj != null)
					{
						int configInt = ConfigHelper.GetConfigInt("ModelCache");
						YunEdu.Common.DataCache.SetCache(cacheKey, obj, DateTime.Now.AddMinutes((double)configInt), TimeSpan.Zero);
					}
				}
				catch
				{
				}
			}
			return (JC_TeacherDept)obj;
		}

		// Token: 0x06000445 RID: 1093 RVA: 0x00010044 File Offset: 0x0000F044
		public DataSet GetList(string strWhere)
		{
			return this.dal.GetList(strWhere);
		}

		// Token: 0x06000446 RID: 1094 RVA: 0x00010064 File Offset: 0x0000F064
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			return this.dal.GetList(Top, strWhere, filedOrder);
		}

		// Token: 0x06000447 RID: 1095 RVA: 0x00010084 File Offset: 0x0000F084
		public List<JC_TeacherDept> GetModelList(string strWhere)
		{
			DataSet list = this.dal.GetList(strWhere);
			return this.DataTableToList(list.Tables[0]);
		}

		// Token: 0x06000448 RID: 1096 RVA: 0x000100B8 File Offset: 0x0000F0B8
		public List<JC_TeacherDept> DataTableToList(DataTable dt)
		{
			List<JC_TeacherDept> list = new List<JC_TeacherDept>();
			int count = dt.Rows.Count;
			if (count > 0)
			{
				for (int i = 0; i < count; i++)
				{
					JC_TeacherDept jc_TeacherDept = this.dal.DataRowToModel(dt.Rows[i]);
					if (jc_TeacherDept != null)
					{
						list.Add(jc_TeacherDept);
					}
				}
			}
			return list;
		}

		// Token: 0x06000449 RID: 1097 RVA: 0x00010130 File Offset: 0x0000F130
		public DataSet GetAllList()
		{
			return this.GetList("");
		}

		// Token: 0x0600044A RID: 1098 RVA: 0x00010150 File Offset: 0x0000F150
		public int GetRecordCount(string strWhere)
		{
			return this.dal.GetRecordCount(strWhere);
		}

		// Token: 0x0600044B RID: 1099 RVA: 0x00010170 File Offset: 0x0000F170
		public DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex)
		{
			return this.dal.GetListByPage(strWhere, orderby, startIndex, endIndex);
		}

		// Token: 0x0600044C RID: 1100 RVA: 0x00010194 File Offset: 0x0000F194
		public DataSet GetListByDeptId(string deptId, string month, string name)
		{
			return this.dal.GetListByDeptId(deptId, month, name);
		}

		// Token: 0x0600044D RID: 1101 RVA: 0x000101B4 File Offset: 0x0000F1B4
		public DataSet GetListByDeptId(string deptId)
		{
			return this.dal.GetListByDeptId(deptId);
		}

		// Token: 0x0600044E RID: 1102 RVA: 0x000101D4 File Offset: 0x0000F1D4
		public DataSet GetListByDeptId(string deptId, string name)
		{
			return this.dal.GetListByDeptId(deptId, name);
		}

		// Token: 0x0600044F RID: 1103 RVA: 0x000101F4 File Offset: 0x0000F1F4
		public bool DeleteByTeacherNo(string teacherNo, string deptId)
		{
			return this.dal.DeleteByTeacherNo(teacherNo, deptId);
		}

		// Token: 0x06000450 RID: 1104 RVA: 0x00010214 File Offset: 0x0000F214
		public DataSet GetUserInfos(int columnId, int deptId)
		{
			return this.dal.GetUserInfos(columnId, deptId);
		}

		// Token: 0x06000451 RID: 1105 RVA: 0x00010234 File Offset: 0x0000F234
		public DataSet GetUserInfos(int columnId, string keyword)
		{
			return this.dal.GetUserInfos(columnId, keyword);
		}

		// Token: 0x06000452 RID: 1106 RVA: 0x00010254 File Offset: 0x0000F254
		public DataSet GetDeptUsers(int columnId, string deptPath)
		{
			return this.dal.GetDeptUsers(columnId, deptPath);
		}

		// Token: 0x06000453 RID: 1107 RVA: 0x00010274 File Offset: 0x0000F274
		public DataSet GetTeacherDepts(string teacherNo)
		{
			return this.dal.GetTeacherDepts(teacherNo);
		}

		// Token: 0x06000454 RID: 1108 RVA: 0x00010294 File Offset: 0x0000F294
		public DataSet GetUserInfosBySchoolId(int schoolId)
		{
			return this.dal.GetUserInfosBySchoolId(schoolId);
		}

		// Token: 0x06000455 RID: 1109 RVA: 0x000102B4 File Offset: 0x0000F2B4
		public DataSet GetTeacherBySchoolId(int schoolId)
		{
			return this.dal.GetTeacherBySchoolId(schoolId);
		}

		// Token: 0x06000456 RID: 1110 RVA: 0x000102D4 File Offset: 0x0000F2D4
		public DataSet GetOrgUserInfos(string where)
		{
			return this.dal.GetOrgUserInfos(where);
		}

		// Token: 0x04000041 RID: 65
		private readonly IJC_TeacherDept dal = DataAccess.CreateJC_TeacherDept();
	}
}
