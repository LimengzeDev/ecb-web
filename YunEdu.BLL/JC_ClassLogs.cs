using System;
using System.Collections.Generic;
using System.Data;
using YunEdu.Common;
using YunEdu.DALFactory;
using YunEdu.IDAL;
using YunEdu.Model;

namespace YunEdu.BLL
{
	// Token: 0x02000018 RID: 24
	public class JC_ClassLogs
	{
		// Token: 0x0600016E RID: 366 RVA: 0x00007054 File Offset: 0x00006054
		public bool Exists(Guid ID)
		{
			return this.dal.Exists(ID);
		}

		// Token: 0x0600016F RID: 367 RVA: 0x00007074 File Offset: 0x00006074
		public bool Add(JC_ClassLogs model)
		{
			return this.dal.Add(model);
		}

		// Token: 0x06000170 RID: 368 RVA: 0x00007094 File Offset: 0x00006094
		public bool Update(JC_ClassLogs model)
		{
			return this.dal.Update(model);
		}

		// Token: 0x06000171 RID: 369 RVA: 0x000070B4 File Offset: 0x000060B4
		public bool Delete(Guid ID)
		{
			return this.dal.Delete(ID);
		}

		// Token: 0x06000172 RID: 370 RVA: 0x000070D4 File Offset: 0x000060D4
		public bool DeleteList(string IDlist)
		{
			return this.dal.DeleteList(PageValidate.SafeLongFilter(IDlist, 0L, ','));
		}

		// Token: 0x06000173 RID: 371 RVA: 0x000070FC File Offset: 0x000060FC
		public JC_ClassLogs GetModel(Guid ID)
		{
			return this.dal.GetModel(ID);
		}

		// Token: 0x06000174 RID: 372 RVA: 0x0000711C File Offset: 0x0000611C
		public JC_ClassLogs GetModelByCache(Guid ID)
		{
			string cacheKey = "JC_ClassLogsModel-" + ID;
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
			return (JC_ClassLogs)obj;
		}

		// Token: 0x06000175 RID: 373 RVA: 0x000071B8 File Offset: 0x000061B8
		public DataSet GetList(string strWhere)
		{
			return this.dal.GetList(strWhere);
		}

		// Token: 0x06000176 RID: 374 RVA: 0x000071D8 File Offset: 0x000061D8
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			return this.dal.GetList(Top, strWhere, filedOrder);
		}

		// Token: 0x06000177 RID: 375 RVA: 0x000071F8 File Offset: 0x000061F8
		public List<JC_ClassLogs> GetModelList(string strWhere)
		{
			DataSet list = this.dal.GetList(strWhere);
			return this.DataTableToList(list.Tables[0]);
		}

		// Token: 0x06000178 RID: 376 RVA: 0x0000722C File Offset: 0x0000622C
		public List<JC_ClassLogs> DataTableToList(DataTable dt)
		{
			List<JC_ClassLogs> list = new List<JC_ClassLogs>();
			int count = dt.Rows.Count;
			if (count > 0)
			{
				for (int i = 0; i < count; i++)
				{
					JC_ClassLogs jc_ClassLogs = this.dal.DataRowToModel(dt.Rows[i]);
					if (jc_ClassLogs != null)
					{
						list.Add(jc_ClassLogs);
					}
				}
			}
			return list;
		}

		// Token: 0x06000179 RID: 377 RVA: 0x000072A4 File Offset: 0x000062A4
		public DataSet GetAllList()
		{
			return this.GetList("");
		}

		// Token: 0x0600017A RID: 378 RVA: 0x000072C4 File Offset: 0x000062C4
		public int GetRecordCount(string strWhere)
		{
			return this.dal.GetRecordCount(strWhere);
		}

		// Token: 0x0600017B RID: 379 RVA: 0x000072E4 File Offset: 0x000062E4
		public DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex)
		{
			return this.dal.GetListByPage(strWhere, orderby, startIndex, endIndex);
		}

		// Token: 0x04000017 RID: 23
		private readonly IJC_ClassLogs dal = DataAccess.CreateJC_ClassLogs();
	}
}
