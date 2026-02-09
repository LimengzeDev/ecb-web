using System;
using System.Collections.Generic;
using System.Data;
using YunEdu.Common;
using YunEdu.DALFactory;
using YunEdu.IDAL;
using YunEdu.Model;

namespace YunEdu.BLL
{
	// Token: 0x02000046 RID: 70
	public class JC_TeacherTimetable
	{
		// Token: 0x06000485 RID: 1157 RVA: 0x00010B60 File Offset: 0x0000FB60
		public bool Exists(Guid ID)
		{
			return this.dal.Exists(ID);
		}

		// Token: 0x06000486 RID: 1158 RVA: 0x00010B80 File Offset: 0x0000FB80
		public bool Add(JC_TeacherTimetable model)
		{
			return this.dal.Add(model);
		}

		// Token: 0x06000487 RID: 1159 RVA: 0x00010BA0 File Offset: 0x0000FBA0
		public bool Update(JC_TeacherTimetable model)
		{
			return this.dal.Update(model);
		}

		// Token: 0x06000488 RID: 1160 RVA: 0x00010BC0 File Offset: 0x0000FBC0
		public bool Delete(Guid ID)
		{
			return this.dal.Delete(ID);
		}

		// Token: 0x06000489 RID: 1161 RVA: 0x00010BE0 File Offset: 0x0000FBE0
		public bool DeleteList(string IDlist)
		{
			return this.dal.DeleteList(PageValidate.SafeLongFilter(IDlist, 0L, ','));
		}

		// Token: 0x0600048A RID: 1162 RVA: 0x00010C08 File Offset: 0x0000FC08
		public JC_TeacherTimetable GetModel(Guid ID)
		{
			return this.dal.GetModel(ID);
		}

		// Token: 0x0600048B RID: 1163 RVA: 0x00010C28 File Offset: 0x0000FC28
		public JC_TeacherTimetable GetModelByCache(Guid ID)
		{
			string cacheKey = "JC_TeacherTimetableModel-" + ID;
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
			return (JC_TeacherTimetable)obj;
		}

		// Token: 0x0600048C RID: 1164 RVA: 0x00010CC4 File Offset: 0x0000FCC4
		public DataSet GetList(string strWhere)
		{
			return this.dal.GetList(strWhere);
		}

		// Token: 0x0600048D RID: 1165 RVA: 0x00010CE4 File Offset: 0x0000FCE4
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			return this.dal.GetList(Top, strWhere, filedOrder);
		}

		// Token: 0x0600048E RID: 1166 RVA: 0x00010D04 File Offset: 0x0000FD04
		public List<JC_TeacherTimetable> GetModelList(string strWhere)
		{
			DataSet list = this.dal.GetList(strWhere);
			return this.DataTableToList(list.Tables[0]);
		}

		// Token: 0x0600048F RID: 1167 RVA: 0x00010D38 File Offset: 0x0000FD38
		public List<JC_TeacherTimetable> DataTableToList(DataTable dt)
		{
			List<JC_TeacherTimetable> list = new List<JC_TeacherTimetable>();
			int count = dt.Rows.Count;
			if (count > 0)
			{
				for (int i = 0; i < count; i++)
				{
					JC_TeacherTimetable jc_TeacherTimetable = this.dal.DataRowToModel(dt.Rows[i]);
					if (jc_TeacherTimetable != null)
					{
						list.Add(jc_TeacherTimetable);
					}
				}
			}
			return list;
		}

		// Token: 0x06000490 RID: 1168 RVA: 0x00010DB0 File Offset: 0x0000FDB0
		public DataSet GetAllList()
		{
			return this.GetList("");
		}

		// Token: 0x06000491 RID: 1169 RVA: 0x00010DD0 File Offset: 0x0000FDD0
		public int GetRecordCount(string strWhere)
		{
			return this.dal.GetRecordCount(strWhere);
		}

		// Token: 0x06000492 RID: 1170 RVA: 0x00010DF0 File Offset: 0x0000FDF0
		public DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex)
		{
			return this.dal.GetListByPage(strWhere, orderby, startIndex, endIndex);
		}

		// Token: 0x06000493 RID: 1171 RVA: 0x00010E14 File Offset: 0x0000FE14
		public JC_TeacherTimetable GetModel(Guid ClassID, Guid TermID, int Weekday, int Class)
		{
			return this.dal.GetModel(ClassID, TermID, Weekday, Class);
		}

		// Token: 0x06000494 RID: 1172 RVA: 0x00010E38 File Offset: 0x0000FE38
		public DataTable GetTeacherTimetable(Guid TermID, string TeacherNo)
		{
			return this.dal.GetTeacherTimetable(TermID, TeacherNo);
		}

		// Token: 0x06000495 RID: 1173 RVA: 0x00010E58 File Offset: 0x0000FE58
		public DataTable GetAllTeacherTimetable(int ColumnId)
		{
			return this.dal.GetAllTeacherTimetable(ColumnId);
		}

		// Token: 0x04000045 RID: 69
		private readonly IJC_TeacherTimetable dal = DataAccess.CreateJC_TeacherTimetable();
	}
}
