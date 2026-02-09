using System;
using System.Collections.Generic;
using System.Data;
using YunEdu.Common;
using YunEdu.DALFactory;
using YunEdu.IDAL;
using YunEdu.Model;

namespace YunEdu.BLL
{
	// Token: 0x02000041 RID: 65
	public class JC_Subjects
	{
		// Token: 0x06000424 RID: 1060 RVA: 0x0000FAB0 File Offset: 0x0000EAB0
		public bool Exists(Guid ID)
		{
			return this.dal.Exists(ID);
		}

		// Token: 0x06000425 RID: 1061 RVA: 0x0000FAD0 File Offset: 0x0000EAD0
		public bool Add(JC_Subjects model)
		{
			return this.dal.Add(model);
		}

		// Token: 0x06000426 RID: 1062 RVA: 0x0000FAF0 File Offset: 0x0000EAF0
		public bool Update(JC_Subjects model)
		{
			return this.dal.Update(model);
		}

		// Token: 0x06000427 RID: 1063 RVA: 0x0000FB10 File Offset: 0x0000EB10
		public bool Delete(Guid ID)
		{
			return this.dal.Delete(ID);
		}

		// Token: 0x06000428 RID: 1064 RVA: 0x0000FB30 File Offset: 0x0000EB30
		public bool DeleteList(string IDlist)
		{
			return this.dal.DeleteList(PageValidate.SafeLongFilter(IDlist, 0L, ','));
		}

		// Token: 0x06000429 RID: 1065 RVA: 0x0000FB58 File Offset: 0x0000EB58
		public JC_Subjects GetModel(Guid ID)
		{
			return this.dal.GetModel(ID);
		}

		// Token: 0x0600042A RID: 1066 RVA: 0x0000FB78 File Offset: 0x0000EB78
		public JC_Subjects GetModelByCache(Guid ID)
		{
			string cacheKey = "JC_SubjectsModel-" + ID;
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
			return (JC_Subjects)obj;
		}

		// Token: 0x0600042B RID: 1067 RVA: 0x0000FC14 File Offset: 0x0000EC14
		public DataSet GetList(string strWhere)
		{
			return this.dal.GetList(strWhere);
		}

		// Token: 0x0600042C RID: 1068 RVA: 0x0000FC34 File Offset: 0x0000EC34
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			return this.dal.GetList(Top, strWhere, filedOrder);
		}

		// Token: 0x0600042D RID: 1069 RVA: 0x0000FC54 File Offset: 0x0000EC54
		public List<JC_Subjects> GetModelList(string strWhere)
		{
			DataSet list = this.dal.GetList(strWhere);
			return this.DataTableToList(list.Tables[0]);
		}

		// Token: 0x0600042E RID: 1070 RVA: 0x0000FC88 File Offset: 0x0000EC88
		public List<JC_Subjects> DataTableToList(DataTable dt)
		{
			List<JC_Subjects> list = new List<JC_Subjects>();
			int count = dt.Rows.Count;
			if (count > 0)
			{
				for (int i = 0; i < count; i++)
				{
					JC_Subjects jc_Subjects = this.dal.DataRowToModel(dt.Rows[i]);
					if (jc_Subjects != null)
					{
						list.Add(jc_Subjects);
					}
				}
			}
			return list;
		}

		// Token: 0x0600042F RID: 1071 RVA: 0x0000FD00 File Offset: 0x0000ED00
		public DataSet GetAllList()
		{
			return this.GetList("");
		}

		// Token: 0x06000430 RID: 1072 RVA: 0x0000FD20 File Offset: 0x0000ED20
		public int GetRecordCount(string strWhere)
		{
			return this.dal.GetRecordCount(strWhere);
		}

		// Token: 0x06000431 RID: 1073 RVA: 0x0000FD40 File Offset: 0x0000ED40
		public DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex)
		{
			return this.dal.GetListByPage(strWhere, orderby, startIndex, endIndex);
		}

		// Token: 0x06000432 RID: 1074 RVA: 0x0000FD64 File Offset: 0x0000ED64
		public bool DeleteByClassID(Guid ClassId)
		{
			return this.dal.DeleteByClassID(ClassId);
		}

		// Token: 0x06000433 RID: 1075 RVA: 0x0000FD84 File Offset: 0x0000ED84
		public DataSet GetSubjectByClassTeacherNo(string ClassID, string TeacherNo)
		{
			return this.dal.GetSubjectByClassTeacherNo(ClassID, TeacherNo);
		}

		// Token: 0x06000434 RID: 1076 RVA: 0x0000FDA4 File Offset: 0x0000EDA4
		public DataSet GetTeachGrade(int columnId, string teacherNo)
		{
			return this.dal.GetTeachGrade(columnId, teacherNo);
		}

		// Token: 0x06000435 RID: 1077 RVA: 0x0000FDC4 File Offset: 0x0000EDC4
		public DataSet GetGradeByTeacher(int columnId, string teacherNo)
		{
			return this.dal.GetGradeByTeacher(columnId, teacherNo);
		}

		// Token: 0x06000436 RID: 1078 RVA: 0x0000FDE4 File Offset: 0x0000EDE4
		public DataSet GetTeachClass(int columnId, string teacherNo, string gradeId = "")
		{
			return this.dal.GetTeachClass(columnId, teacherNo, gradeId);
		}

		// Token: 0x06000437 RID: 1079 RVA: 0x0000FE04 File Offset: 0x0000EE04
		public string GetTeachClassIds(int columnId, string teacherNo, string gradeId = "")
		{
			return this.dal.GetTeachClassIds(columnId, teacherNo, gradeId);
		}

		// Token: 0x06000438 RID: 1080 RVA: 0x0000FE24 File Offset: 0x0000EE24
		public DataSet GetSubjects(Guid classId)
		{
			return this.dal.GetSubjects(classId);
		}

		// Token: 0x06000439 RID: 1081 RVA: 0x0000FE44 File Offset: 0x0000EE44
		public DataSet GetSubjects(int columnId, Guid gradeId, Guid classId)
		{
			return this.dal.GetSubjects(columnId, gradeId, classId);
		}

		// Token: 0x0600043A RID: 1082 RVA: 0x0000FE64 File Offset: 0x0000EE64
		public DataSet GetTeachGrade(int columnId, string teacherNo, string schoolYear)
		{
			return this.dal.GetTeachGrade(columnId, teacherNo, schoolYear);
		}

		// Token: 0x0600043B RID: 1083 RVA: 0x0000FE84 File Offset: 0x0000EE84
		public DataSet GetSubjects(int top, int columnId, Guid gradeId, Guid classId)
		{
			return this.dal.GetSubjects(top, columnId, gradeId, classId);
		}

		// Token: 0x0600043C RID: 1084 RVA: 0x0000FEA8 File Offset: 0x0000EEA8
		public bool UpdateSubjectTeacher(Guid classId, string subjectCode, Guid teacherId)
		{
			return this.dal.UpdateSubjectTeacher(classId, subjectCode, teacherId);
		}

		// Token: 0x04000040 RID: 64
		private readonly IJC_Subjects dal = DataAccess.CreateJC_Subjects();
	}
}
