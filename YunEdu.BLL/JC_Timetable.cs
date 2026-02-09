using System;
using System.Collections.Generic;
using System.Data;
using YunEdu.Common;
using YunEdu.DALFactory;
using YunEdu.IDAL;
using YunEdu.Model;

namespace YunEdu.BLL
{
	// Token: 0x0200004A RID: 74
	public class JC_Timetable
	{
		// Token: 0x060004CE RID: 1230 RVA: 0x00011A28 File Offset: 0x00010A28
		public bool Exists(Guid ID)
		{
			return this.dal.Exists(ID);
		}

		// Token: 0x060004CF RID: 1231 RVA: 0x00011A48 File Offset: 0x00010A48
		public bool Add(JC_Timetable model)
		{
			return this.dal.Add(model);
		}

		// Token: 0x060004D0 RID: 1232 RVA: 0x00011A68 File Offset: 0x00010A68
		public bool Update(JC_Timetable model)
		{
			return this.dal.Update(model);
		}

		// Token: 0x060004D1 RID: 1233 RVA: 0x00011A88 File Offset: 0x00010A88
		public bool Delete(Guid TermID, Guid ClassID)
		{
			return this.dal.Delete(TermID, ClassID);
		}

		// Token: 0x060004D2 RID: 1234 RVA: 0x00011AA8 File Offset: 0x00010AA8
		public bool DeleteList(string IDlist)
		{
			return this.dal.DeleteList(PageValidate.SafeLongFilter(IDlist, 0L, ','));
		}

		// Token: 0x060004D3 RID: 1235 RVA: 0x00011AD0 File Offset: 0x00010AD0
		public JC_Timetable GetModel(Guid ID)
		{
			return this.dal.GetModel(ID);
		}

		// Token: 0x060004D4 RID: 1236 RVA: 0x00011AF0 File Offset: 0x00010AF0
		public JC_Timetable GetModelByCache(Guid ID)
		{
			string cacheKey = "JC_TimetableModel-" + ID;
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
			return (JC_Timetable)obj;
		}

		// Token: 0x060004D5 RID: 1237 RVA: 0x00011B8C File Offset: 0x00010B8C
		public DataSet GetList(string strWhere)
		{
			return this.dal.GetList(strWhere);
		}

		// Token: 0x060004D6 RID: 1238 RVA: 0x00011BAC File Offset: 0x00010BAC
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			return this.dal.GetList(Top, strWhere, filedOrder);
		}

		// Token: 0x060004D7 RID: 1239 RVA: 0x00011BCC File Offset: 0x00010BCC
		public List<JC_Timetable> GetModelList(string strWhere)
		{
			DataSet list = this.dal.GetList(strWhere);
			return this.DataTableToList(list.Tables[0]);
		}

		// Token: 0x060004D8 RID: 1240 RVA: 0x00011C00 File Offset: 0x00010C00
		public List<JC_Timetable> DataTableToList(DataTable dt)
		{
			List<JC_Timetable> list = new List<JC_Timetable>();
			int count = dt.Rows.Count;
			if (count > 0)
			{
				for (int i = 0; i < count; i++)
				{
					JC_Timetable jc_Timetable = this.dal.DataRowToModel(dt.Rows[i]);
					if (jc_Timetable != null)
					{
						list.Add(jc_Timetable);
					}
				}
			}
			return list;
		}

		// Token: 0x060004D9 RID: 1241 RVA: 0x00011C78 File Offset: 0x00010C78
		public DataSet GetAllList()
		{
			return this.GetList("");
		}

		// Token: 0x060004DA RID: 1242 RVA: 0x00011C98 File Offset: 0x00010C98
		public int GetRecordCount(string strWhere)
		{
			return this.dal.GetRecordCount(strWhere);
		}

		// Token: 0x060004DB RID: 1243 RVA: 0x00011CB8 File Offset: 0x00010CB8
		public DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex)
		{
			return this.dal.GetListByPage(strWhere, orderby, startIndex, endIndex);
		}

		// Token: 0x060004DC RID: 1244 RVA: 0x00011CDC File Offset: 0x00010CDC
		public DataSet GetTimetableInfos(string ClassID)
		{
			return this.dal.GetTimetableInfos(ClassID);
		}

		// Token: 0x060004DD RID: 1245 RVA: 0x00011CFC File Offset: 0x00010CFC
		public DataTable GetTimetable(Guid ClassID, Guid TermID)
		{
			return this.dal.GetTimetable(ClassID, TermID);
		}

		// Token: 0x060004DE RID: 1246 RVA: 0x00011D1C File Offset: 0x00010D1C
		public DataTable GetTimetableByStudent(Guid StudentId, Guid TermID)
		{
			return this.dal.GetTimetableByStudent(StudentId, TermID);
		}

		// Token: 0x04000049 RID: 73
		private readonly IJC_Timetable dal = DataAccess.CreateJC_Timetable();
	}
}
