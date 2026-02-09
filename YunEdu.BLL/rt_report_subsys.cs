using System;
using System.Collections.Generic;
using System.Data;
using YunEdu.Common;
using YunEdu.DALFactory;
using YunEdu.IDAL;
using YunEdu.Model;

namespace YunEdu.BLL
{
	// Token: 0x02000066 RID: 102
	public class rt_report_subsys
	{
		// Token: 0x060006BA RID: 1722 RVA: 0x00017EAC File Offset: 0x00016EAC
		public int GetMaxId()
		{
			return this.dal.GetMaxId();
		}

		// Token: 0x060006BB RID: 1723 RVA: 0x00017ECC File Offset: 0x00016ECC
		public bool Exists(Guid AppId, int ColumnId, int ReportCode)
		{
			return this.dal.Exists(AppId, ColumnId, ReportCode);
		}

		// Token: 0x060006BC RID: 1724 RVA: 0x00017EEC File Offset: 0x00016EEC
		public bool Add(rt_report_subsys model)
		{
			return this.dal.Add(model);
		}

		// Token: 0x060006BD RID: 1725 RVA: 0x00017F0C File Offset: 0x00016F0C
		public bool Update(rt_report_subsys model)
		{
			return this.dal.Update(model);
		}

		// Token: 0x060006BE RID: 1726 RVA: 0x00017F2C File Offset: 0x00016F2C
		public bool Delete(Guid AppId, int ColumnId, int ReportCode)
		{
			return this.dal.Delete(AppId, ColumnId, ReportCode);
		}

		// Token: 0x060006BF RID: 1727 RVA: 0x00017F4C File Offset: 0x00016F4C
		public rt_report_subsys GetModel(Guid AppId, int ColumnId, int ReportCode)
		{
			return this.dal.GetModel(AppId, ColumnId, ReportCode);
		}

		// Token: 0x060006C0 RID: 1728 RVA: 0x00017F6C File Offset: 0x00016F6C
		public rt_report_subsys GetModelByCache(Guid AppId, int ColumnId, int ReportCode)
		{
			string cacheKey = string.Concat(new object[]
			{
				"rt_report_subsysModel-",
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
			return (rt_report_subsys)obj;
		}

		// Token: 0x060006C1 RID: 1729 RVA: 0x00018030 File Offset: 0x00017030
		public DataSet GetList(string strWhere)
		{
			return this.dal.GetList(strWhere);
		}

		// Token: 0x060006C2 RID: 1730 RVA: 0x00018050 File Offset: 0x00017050
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			return this.dal.GetList(Top, strWhere, filedOrder);
		}

		// Token: 0x060006C3 RID: 1731 RVA: 0x00018070 File Offset: 0x00017070
		public List<rt_report_subsys> GetModelList(string strWhere)
		{
			DataSet list = this.dal.GetList(strWhere);
			return this.DataTableToList(list.Tables[0]);
		}

		// Token: 0x060006C4 RID: 1732 RVA: 0x000180A4 File Offset: 0x000170A4
		public List<rt_report_subsys> DataTableToList(DataTable dt)
		{
			List<rt_report_subsys> list = new List<rt_report_subsys>();
			int count = dt.Rows.Count;
			if (count > 0)
			{
				for (int i = 0; i < count; i++)
				{
					rt_report_subsys rt_report_subsys = this.dal.DataRowToModel(dt.Rows[i]);
					if (rt_report_subsys != null)
					{
						list.Add(rt_report_subsys);
					}
				}
			}
			return list;
		}

		// Token: 0x060006C5 RID: 1733 RVA: 0x0001811C File Offset: 0x0001711C
		public DataSet GetAllList()
		{
			return this.GetList("");
		}

		// Token: 0x060006C6 RID: 1734 RVA: 0x0001813C File Offset: 0x0001713C
		public int GetRecordCount(string strWhere)
		{
			return this.dal.GetRecordCount(strWhere);
		}

		// Token: 0x060006C7 RID: 1735 RVA: 0x0001815C File Offset: 0x0001715C
		public DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex)
		{
			return this.dal.GetListByPage(strWhere, orderby, startIndex, endIndex);
		}

		// Token: 0x060006C8 RID: 1736 RVA: 0x0001817E File Offset: 0x0001717E
		public void MoveUp(Guid AppId, int ColumnId, int ReportCode)
		{
			this.dal.MoveUp(AppId, ColumnId, ReportCode);
		}

		// Token: 0x060006C9 RID: 1737 RVA: 0x00018190 File Offset: 0x00017190
		public void MoveDown(Guid AppId, int ColumnId, int ReportCode)
		{
			this.dal.MoveDown(AppId, ColumnId, ReportCode);
		}

		// Token: 0x04000065 RID: 101
		private readonly Irt_report_subsys dal = DataAccess.Creatert_report_subsys();
	}
}
