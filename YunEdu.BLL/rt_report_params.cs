using System;
using System.Collections.Generic;
using System.Data;
using YunEdu.Common;
using YunEdu.DALFactory;
using YunEdu.IDAL;
using YunEdu.Model;

namespace YunEdu.BLL
{
	// Token: 0x02000065 RID: 101
	public class rt_report_params
	{
		// Token: 0x060006A9 RID: 1705 RVA: 0x00017B8C File Offset: 0x00016B8C
		public bool Exists(Guid ID)
		{
			return this.dal.Exists(ID);
		}

		// Token: 0x060006AA RID: 1706 RVA: 0x00017BAC File Offset: 0x00016BAC
		public bool Add(rt_report_params model)
		{
			return this.dal.Add(model);
		}

		// Token: 0x060006AB RID: 1707 RVA: 0x00017BCC File Offset: 0x00016BCC
		public bool Update(rt_report_params model)
		{
			return this.dal.Update(model);
		}

		// Token: 0x060006AC RID: 1708 RVA: 0x00017BEC File Offset: 0x00016BEC
		public bool Delete(Guid ID)
		{
			return this.dal.Delete(ID);
		}

		// Token: 0x060006AD RID: 1709 RVA: 0x00017C0C File Offset: 0x00016C0C
		public bool DeleteList(string IDlist)
		{
			return this.dal.DeleteList(PageValidate.SafeLongFilter(IDlist, 0L, ','));
		}

		// Token: 0x060006AE RID: 1710 RVA: 0x00017C34 File Offset: 0x00016C34
		public rt_report_params GetModel(Guid ID)
		{
			return this.dal.GetModel(ID);
		}

		// Token: 0x060006AF RID: 1711 RVA: 0x00017C54 File Offset: 0x00016C54
		public rt_report_params GetModelByCache(Guid ID)
		{
			string cacheKey = "rt_report_paramsModel-" + ID;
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
			return (rt_report_params)obj;
		}

		// Token: 0x060006B0 RID: 1712 RVA: 0x00017CF0 File Offset: 0x00016CF0
		public DataSet GetList(string strWhere)
		{
			return this.dal.GetList(strWhere);
		}

		// Token: 0x060006B1 RID: 1713 RVA: 0x00017D10 File Offset: 0x00016D10
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			return this.dal.GetList(Top, strWhere, filedOrder);
		}

		// Token: 0x060006B2 RID: 1714 RVA: 0x00017D30 File Offset: 0x00016D30
		public List<rt_report_params> GetModelList(string strWhere)
		{
			DataSet list = this.dal.GetList(strWhere);
			return this.DataTableToList(list.Tables[0]);
		}

		// Token: 0x060006B3 RID: 1715 RVA: 0x00017D64 File Offset: 0x00016D64
		public List<rt_report_params> GetModelList(int top, string strWhere, string filedOrder)
		{
			DataSet list = this.dal.GetList(top, strWhere, filedOrder);
			return this.DataTableToList(list.Tables[0]);
		}

		// Token: 0x060006B4 RID: 1716 RVA: 0x00017D98 File Offset: 0x00016D98
		public List<rt_report_params> DataTableToList(DataTable dt)
		{
			List<rt_report_params> list = new List<rt_report_params>();
			int count = dt.Rows.Count;
			if (count > 0)
			{
				for (int i = 0; i < count; i++)
				{
					rt_report_params rt_report_params = this.dal.DataRowToModel(dt.Rows[i]);
					if (rt_report_params != null)
					{
						list.Add(rt_report_params);
					}
				}
			}
			return list;
		}

		// Token: 0x060006B5 RID: 1717 RVA: 0x00017E10 File Offset: 0x00016E10
		public DataSet GetAllList()
		{
			return this.GetList("");
		}

		// Token: 0x060006B6 RID: 1718 RVA: 0x00017E30 File Offset: 0x00016E30
		public int GetRecordCount(string strWhere)
		{
			return this.dal.GetRecordCount(strWhere);
		}

		// Token: 0x060006B7 RID: 1719 RVA: 0x00017E50 File Offset: 0x00016E50
		public DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex)
		{
			return this.dal.GetListByPage(strWhere, orderby, startIndex, endIndex);
		}

		// Token: 0x060006B8 RID: 1720 RVA: 0x00017E74 File Offset: 0x00016E74
		public bool Delete(Guid appId, int columnId, int repairCode)
		{
			return this.dal.Delete(appId, columnId, repairCode);
		}

		// Token: 0x04000064 RID: 100
		private readonly Irt_report_params dal = DataAccess.Creatert_report_params();
	}
}
