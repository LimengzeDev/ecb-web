using System;
using System.Collections.Generic;
using System.Data;
using YunEdu.Common;
using YunEdu.DALFactory;
using YunEdu.IDAL;
using YunEdu.Model;

namespace YunEdu.BLL
{
	// Token: 0x02000064 RID: 100
	public class rt_report_data
	{
		// Token: 0x0600069A RID: 1690 RVA: 0x000178A4 File Offset: 0x000168A4
		public int GetMaxId()
		{
			return this.dal.GetMaxId();
		}

		// Token: 0x0600069B RID: 1691 RVA: 0x000178C4 File Offset: 0x000168C4
		public bool Exists(Guid AppId, int ColumnId, int ReportCode)
		{
			return this.dal.Exists(AppId, ColumnId, ReportCode);
		}

		// Token: 0x0600069C RID: 1692 RVA: 0x000178E4 File Offset: 0x000168E4
		public bool Add(rt_report_data model)
		{
			return this.dal.Add(model);
		}

		// Token: 0x0600069D RID: 1693 RVA: 0x00017904 File Offset: 0x00016904
		public bool Update(rt_report_data model)
		{
			return this.dal.Update(model);
		}

		// Token: 0x0600069E RID: 1694 RVA: 0x00017924 File Offset: 0x00016924
		public bool Delete(Guid AppId, int ColumnId, int ReportCode)
		{
			return this.dal.Delete(AppId, ColumnId, ReportCode);
		}

		// Token: 0x0600069F RID: 1695 RVA: 0x00017944 File Offset: 0x00016944
		public rt_report_data GetModel(Guid AppId, int ColumnId, int ReportCode)
		{
			return this.dal.GetModel(AppId, ColumnId, ReportCode);
		}

		// Token: 0x060006A0 RID: 1696 RVA: 0x00017964 File Offset: 0x00016964
		public rt_report_data GetModelByCache(Guid AppId, int ColumnId, int ReportCode)
		{
			string cacheKey = string.Concat(new object[]
			{
				"rt_report_dataModel-",
				AppId,
				ColumnId,
				ReportCode
			});
			object obj = YunEdu.Common.DataCache.GetCache(cacheKey);
			if (obj == null)
			{
				try
				{
					obj = this.dal.GetModel(AppId, ColumnId, ReportCode);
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
			return (rt_report_data)obj;
		}

		// Token: 0x060006A1 RID: 1697 RVA: 0x00017A28 File Offset: 0x00016A28
		public DataSet GetList(string strWhere)
		{
			return this.dal.GetList(strWhere);
		}

		// Token: 0x060006A2 RID: 1698 RVA: 0x00017A48 File Offset: 0x00016A48
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			return this.dal.GetList(Top, strWhere, filedOrder);
		}

		// Token: 0x060006A3 RID: 1699 RVA: 0x00017A68 File Offset: 0x00016A68
		public List<rt_report_data> GetModelList(string strWhere)
		{
			DataSet list = this.dal.GetList(strWhere);
			return this.DataTableToList(list.Tables[0]);
		}

		// Token: 0x060006A4 RID: 1700 RVA: 0x00017A9C File Offset: 0x00016A9C
		public List<rt_report_data> DataTableToList(DataTable dt)
		{
			List<rt_report_data> list = new List<rt_report_data>();
			int count = dt.Rows.Count;
			if (count > 0)
			{
				for (int i = 0; i < count; i++)
				{
					rt_report_data rt_report_data = this.dal.DataRowToModel(dt.Rows[i]);
					if (rt_report_data != null)
					{
						list.Add(rt_report_data);
					}
				}
			}
			return list;
		}

		// Token: 0x060006A5 RID: 1701 RVA: 0x00017B14 File Offset: 0x00016B14
		public DataSet GetAllList()
		{
			return this.GetList("");
		}

		// Token: 0x060006A6 RID: 1702 RVA: 0x00017B34 File Offset: 0x00016B34
		public int GetRecordCount(string strWhere)
		{
			return this.dal.GetRecordCount(strWhere);
		}

		// Token: 0x060006A7 RID: 1703 RVA: 0x00017B54 File Offset: 0x00016B54
		public DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex)
		{
			return this.dal.GetListByPage(strWhere, orderby, startIndex, endIndex);
		}

		// Token: 0x04000063 RID: 99
		private readonly Irt_report_data dal = DataAccess.Creatert_report_data();
	}
}
