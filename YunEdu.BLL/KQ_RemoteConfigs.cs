using System;
using System.Collections.Generic;
using System.Data;
using YunEdu.Common;
using YunEdu.DALFactory;
using YunEdu.IDAL;
using YunEdu.Model;

namespace YunEdu.BLL
{
	// Token: 0x02000054 RID: 84
	public class KQ_RemoteConfigs
	{
		// Token: 0x06000593 RID: 1427 RVA: 0x00014454 File Offset: 0x00013454
		public bool Exists(Guid ConfigID)
		{
			return this.dal.Exists(ConfigID);
		}

		// Token: 0x06000594 RID: 1428 RVA: 0x00014474 File Offset: 0x00013474
		public bool Add(KQ_RemoteConfigs model)
		{
			return this.dal.Add(model);
		}

		// Token: 0x06000595 RID: 1429 RVA: 0x00014494 File Offset: 0x00013494
		public bool Update(KQ_RemoteConfigs model)
		{
			return this.dal.Update(model);
		}

		// Token: 0x06000596 RID: 1430 RVA: 0x000144B4 File Offset: 0x000134B4
		public bool Delete(Guid ConfigID)
		{
			return this.dal.Delete(ConfigID);
		}

		// Token: 0x06000597 RID: 1431 RVA: 0x000144D4 File Offset: 0x000134D4
		public bool DeleteList(string ConfigIDlist)
		{
			return this.dal.DeleteList(PageValidate.SafeLongFilter(ConfigIDlist, 0L, ','));
		}

		// Token: 0x06000598 RID: 1432 RVA: 0x000144FC File Offset: 0x000134FC
		public KQ_RemoteConfigs GetModel(Guid ConfigID)
		{
			return this.dal.GetModel(ConfigID);
		}

		// Token: 0x06000599 RID: 1433 RVA: 0x0001451C File Offset: 0x0001351C
		public KQ_RemoteConfigs GetModelByCache(Guid ConfigID)
		{
			string cacheKey = "KQ_RemoteConfigsModel-" + ConfigID;
			object obj = YunEdu.Common.DataCache.GetCache(cacheKey);
			if (obj == null)
			{
				try
				{
					obj = this.dal.GetModel(ConfigID);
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
			return (KQ_RemoteConfigs)obj;
		}

		// Token: 0x0600059A RID: 1434 RVA: 0x000145B8 File Offset: 0x000135B8
		public DataSet GetList(string strWhere)
		{
			return this.dal.GetList(strWhere);
		}

		// Token: 0x0600059B RID: 1435 RVA: 0x000145D8 File Offset: 0x000135D8
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			return this.dal.GetList(Top, strWhere, filedOrder);
		}

		// Token: 0x0600059C RID: 1436 RVA: 0x000145F8 File Offset: 0x000135F8
		public List<KQ_RemoteConfigs> GetModelList(string strWhere)
		{
			DataSet list = this.dal.GetList(strWhere);
			return this.DataTableToList(list.Tables[0]);
		}

		// Token: 0x0600059D RID: 1437 RVA: 0x0001462C File Offset: 0x0001362C
		public List<KQ_RemoteConfigs> DataTableToList(DataTable dt)
		{
			List<KQ_RemoteConfigs> list = new List<KQ_RemoteConfigs>();
			int count = dt.Rows.Count;
			if (count > 0)
			{
				for (int i = 0; i < count; i++)
				{
					KQ_RemoteConfigs kq_RemoteConfigs = this.dal.DataRowToModel(dt.Rows[i]);
					if (kq_RemoteConfigs != null)
					{
						list.Add(kq_RemoteConfigs);
					}
				}
			}
			return list;
		}

		// Token: 0x0600059E RID: 1438 RVA: 0x000146A4 File Offset: 0x000136A4
		public DataSet GetAllList()
		{
			return this.GetList("");
		}

		// Token: 0x0600059F RID: 1439 RVA: 0x000146C4 File Offset: 0x000136C4
		public int GetRecordCount(string strWhere)
		{
			return this.dal.GetRecordCount(strWhere);
		}

		// Token: 0x060005A0 RID: 1440 RVA: 0x000146E4 File Offset: 0x000136E4
		public DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex)
		{
			return this.dal.GetListByPage(strWhere, orderby, startIndex, endIndex);
		}

		// Token: 0x060005A1 RID: 1441 RVA: 0x00014708 File Offset: 0x00013708
		public bool Delete(string columnId, DateTime begin, DateTime end)
		{
			return this.dal.Delete(columnId, begin, end);
		}

		// Token: 0x04000053 RID: 83
		private readonly IKQ_RemoteConfigs dal = DataAccess.CreateKQ_RemoteConfigs();
	}
}
