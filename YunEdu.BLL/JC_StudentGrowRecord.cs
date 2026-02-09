using System;
using System.Collections.Generic;
using System.Data;
using YunEdu.Common;
using YunEdu.DALFactory;
using YunEdu.IDAL;
using YunEdu.Model;

namespace YunEdu.BLL
{
	// Token: 0x0200003C RID: 60
	public class JC_StudentGrowRecord
	{
		// Token: 0x060003C6 RID: 966 RVA: 0x0000EA80 File Offset: 0x0000DA80
		public bool Exists(Guid ID)
		{
			return this.dal.Exists(ID);
		}

		// Token: 0x060003C7 RID: 967 RVA: 0x0000EAA0 File Offset: 0x0000DAA0
		public bool Add(JC_StudentGrowRecord model)
		{
			return this.dal.Add(model);
		}

		// Token: 0x060003C8 RID: 968 RVA: 0x0000EAC0 File Offset: 0x0000DAC0
		public bool Update(JC_StudentGrowRecord model)
		{
			return this.dal.Update(model);
		}

		// Token: 0x060003C9 RID: 969 RVA: 0x0000EAE0 File Offset: 0x0000DAE0
		public bool Delete(Guid ID)
		{
			return this.dal.Delete(ID);
		}

		// Token: 0x060003CA RID: 970 RVA: 0x0000EB00 File Offset: 0x0000DB00
		public bool DeleteList(string IDlist)
		{
			return this.dal.DeleteList(PageValidate.SafeLongFilter(IDlist, 0L, ','));
		}

		// Token: 0x060003CB RID: 971 RVA: 0x0000EB28 File Offset: 0x0000DB28
		public JC_StudentGrowRecord GetModel(Guid ID)
		{
			return this.dal.GetModel(ID);
		}

		// Token: 0x060003CC RID: 972 RVA: 0x0000EB48 File Offset: 0x0000DB48
		public JC_StudentGrowRecord GetModelByCache(Guid ID)
		{
			string cacheKey = "JC_StudentGrowRecordModel-" + ID;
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
			return (JC_StudentGrowRecord)obj;
		}

		// Token: 0x060003CD RID: 973 RVA: 0x0000EBE4 File Offset: 0x0000DBE4
		public DataSet GetList(string strWhere)
		{
			return this.dal.GetList(strWhere);
		}

		// Token: 0x060003CE RID: 974 RVA: 0x0000EC04 File Offset: 0x0000DC04
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			return this.dal.GetList(Top, strWhere, filedOrder);
		}

		// Token: 0x060003CF RID: 975 RVA: 0x0000EC24 File Offset: 0x0000DC24
		public List<JC_StudentGrowRecord> GetModelList(string strWhere)
		{
			DataSet list = this.dal.GetList(strWhere);
			return this.DataTableToList(list.Tables[0]);
		}

		// Token: 0x060003D0 RID: 976 RVA: 0x0000EC58 File Offset: 0x0000DC58
		public List<JC_StudentGrowRecord> DataTableToList(DataTable dt)
		{
			List<JC_StudentGrowRecord> list = new List<JC_StudentGrowRecord>();
			int count = dt.Rows.Count;
			if (count > 0)
			{
				for (int i = 0; i < count; i++)
				{
					JC_StudentGrowRecord jc_StudentGrowRecord = this.dal.DataRowToModel(dt.Rows[i]);
					if (jc_StudentGrowRecord != null)
					{
						list.Add(jc_StudentGrowRecord);
					}
				}
			}
			return list;
		}

		// Token: 0x060003D1 RID: 977 RVA: 0x0000ECD0 File Offset: 0x0000DCD0
		public DataSet GetAllList()
		{
			return this.GetList("");
		}

		// Token: 0x060003D2 RID: 978 RVA: 0x0000ECF0 File Offset: 0x0000DCF0
		public int GetRecordCount(string strWhere)
		{
			return this.dal.GetRecordCount(strWhere);
		}

		// Token: 0x060003D3 RID: 979 RVA: 0x0000ED10 File Offset: 0x0000DD10
		public DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex)
		{
			return this.dal.GetListByPage(strWhere, orderby, startIndex, endIndex);
		}

		// Token: 0x060003D4 RID: 980 RVA: 0x0000ED34 File Offset: 0x0000DD34
		public bool DeleteByStudentId(Guid studentId)
		{
			return this.dal.DeleteByStudentId(studentId);
		}

		// Token: 0x0400003B RID: 59
		private readonly IJC_StudentGrowRecord dal = DataAccess.CreateJC_StudentGrowRecord();
	}
}
