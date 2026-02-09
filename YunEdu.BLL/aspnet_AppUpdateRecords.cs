using System;
using System.Collections.Generic;
using System.Data;
using YunEdu.Common;
using YunEdu.DAL;
using YunEdu.Model;

namespace YunEdu.BLL
{
	// Token: 0x02000004 RID: 4
	public class aspnet_AppUpdateRecords
	{
		// Token: 0x06000020 RID: 32 RVA: 0x00002580 File Offset: 0x00001580
		public bool Exists(Guid id)
		{
			return this.dal.Exists(id);
		}

		// Token: 0x06000021 RID: 33 RVA: 0x000025A0 File Offset: 0x000015A0
		public bool Add(YunEdu.Model.aspnet_AppUpdateRecords model)
		{
			return this.dal.Add(model);
		}

		// Token: 0x06000022 RID: 34 RVA: 0x000025C0 File Offset: 0x000015C0
		public bool Update(YunEdu.Model.aspnet_AppUpdateRecords model)
		{
			return this.dal.Update(model);
		}

		// Token: 0x06000023 RID: 35 RVA: 0x000025E0 File Offset: 0x000015E0
		public bool Delete(Guid id)
		{
			return this.dal.Delete(id);
		}

		// Token: 0x06000024 RID: 36 RVA: 0x00002600 File Offset: 0x00001600
		public bool DeleteList(string idlist)
		{
			return this.dal.DeleteList(PageValidate.SafeLongFilter(idlist, 0L, ','));
		}

		// Token: 0x06000025 RID: 37 RVA: 0x00002628 File Offset: 0x00001628
		public YunEdu.Model.aspnet_AppUpdateRecords GetModel(Guid id)
		{
			return this.dal.GetModel(id);
		}

		// Token: 0x06000026 RID: 38 RVA: 0x00002648 File Offset: 0x00001648
		public YunEdu.Model.aspnet_AppUpdateRecords GetModelByCache(Guid id)
		{
			string cacheKey = "aspnet_AppUpdateRecordsModel-" + id;
			object obj = DataCache.GetCache(cacheKey);
			if (obj == null)
			{
				try
				{
					obj = this.dal.GetModel(id);
					if (obj != null)
					{
						int configInt = ConfigHelper.GetConfigInt("ModelCache");
						DataCache.SetCache(cacheKey, obj, DateTime.Now.AddMinutes((double)configInt), TimeSpan.Zero);
					}
				}
				catch
				{
				}
			}
			return (YunEdu.Model.aspnet_AppUpdateRecords)obj;
		}

		// Token: 0x06000027 RID: 39 RVA: 0x000026E4 File Offset: 0x000016E4
		public DataSet GetList(string strWhere)
		{
			return this.dal.GetList(strWhere);
		}

		// Token: 0x06000028 RID: 40 RVA: 0x00002704 File Offset: 0x00001704
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			return this.dal.GetList(Top, strWhere, filedOrder);
		}

		// Token: 0x06000029 RID: 41 RVA: 0x00002724 File Offset: 0x00001724
		public List<YunEdu.Model.aspnet_AppUpdateRecords> GetModelList(string strWhere)
		{
			DataSet list = this.dal.GetList(strWhere);
			return this.DataTableToList(list.Tables[0]);
		}

		// Token: 0x0600002A RID: 42 RVA: 0x00002758 File Offset: 0x00001758
		public List<YunEdu.Model.aspnet_AppUpdateRecords> DataTableToList(DataTable dt)
		{
			List<YunEdu.Model.aspnet_AppUpdateRecords> list = new List<YunEdu.Model.aspnet_AppUpdateRecords>();
			int count = dt.Rows.Count;
			if (count > 0)
			{
				for (int i = 0; i < count; i++)
				{
					YunEdu.Model.aspnet_AppUpdateRecords aspnet_AppUpdateRecords = this.dal.DataRowToModel(dt.Rows[i]);
					if (aspnet_AppUpdateRecords != null)
					{
						list.Add(aspnet_AppUpdateRecords);
					}
				}
			}
			return list;
		}

		// Token: 0x0600002B RID: 43 RVA: 0x000027D0 File Offset: 0x000017D0
		public DataSet GetAllList()
		{
			return this.GetList("");
		}

		// Token: 0x0600002C RID: 44 RVA: 0x000027F0 File Offset: 0x000017F0
		public int GetRecordCount(string strWhere)
		{
			return this.dal.GetRecordCount(strWhere);
		}

		// Token: 0x0600002D RID: 45 RVA: 0x00002810 File Offset: 0x00001810
		public DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex)
		{
			return this.dal.GetListByPage(strWhere, orderby, startIndex, endIndex);
		}

		// Token: 0x04000003 RID: 3
		private readonly YunEdu.DAL.aspnet_AppUpdateRecords dal = new YunEdu.DAL.aspnet_AppUpdateRecords();
	}
}
