using System;
using System.Collections.Generic;
using System.Data;
using YunEdu.Common;
using YunEdu.DALFactory;
using YunEdu.IDAL;
using YunEdu.Model;

namespace YunEdu.BLL
{
	// Token: 0x02000025 RID: 37
	public class JC_HoliDay
	{
		// Token: 0x06000256 RID: 598 RVA: 0x0000A2E4 File Offset: 0x000092E4
		public bool Exists(Guid ID)
		{
			return this.dal.Exists(ID);
		}

		// Token: 0x06000257 RID: 599 RVA: 0x0000A304 File Offset: 0x00009304
		public bool Add(JC_HoliDay model)
		{
			return this.dal.Add(model);
		}

		// Token: 0x06000258 RID: 600 RVA: 0x0000A324 File Offset: 0x00009324
		public bool Update(JC_HoliDay model)
		{
			return this.dal.Update(model);
		}

		// Token: 0x06000259 RID: 601 RVA: 0x0000A344 File Offset: 0x00009344
		public bool Delete(Guid ID)
		{
			return this.dal.Delete(ID);
		}

		// Token: 0x0600025A RID: 602 RVA: 0x0000A364 File Offset: 0x00009364
		public bool DeleteList(string IDlist)
		{
			return this.dal.DeleteList(PageValidate.SafeLongFilter(IDlist, 0L, ','));
		}

		// Token: 0x0600025B RID: 603 RVA: 0x0000A38C File Offset: 0x0000938C
		public JC_HoliDay GetModel(Guid ID)
		{
			return this.dal.GetModel(ID);
		}

		// Token: 0x0600025C RID: 604 RVA: 0x0000A3AC File Offset: 0x000093AC
		public JC_HoliDay GetModelByCache(Guid ID)
		{
			string cacheKey = "JC_HoliDayModel-" + ID;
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
			return (JC_HoliDay)obj;
		}

		// Token: 0x0600025D RID: 605 RVA: 0x0000A448 File Offset: 0x00009448
		public DataSet GetList(string strWhere)
		{
			return this.dal.GetList(strWhere);
		}

		// Token: 0x0600025E RID: 606 RVA: 0x0000A468 File Offset: 0x00009468
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			return this.dal.GetList(Top, strWhere, filedOrder);
		}

		// Token: 0x0600025F RID: 607 RVA: 0x0000A488 File Offset: 0x00009488
		public List<JC_HoliDay> GetModelList(string strWhere)
		{
			DataSet list = this.dal.GetList(strWhere);
			return this.DataTableToList(list.Tables[0]);
		}

		// Token: 0x06000260 RID: 608 RVA: 0x0000A4BC File Offset: 0x000094BC
		public List<JC_HoliDay> DataTableToList(DataTable dt)
		{
			List<JC_HoliDay> list = new List<JC_HoliDay>();
			int count = dt.Rows.Count;
			if (count > 0)
			{
				for (int i = 0; i < count; i++)
				{
					JC_HoliDay jc_HoliDay = this.dal.DataRowToModel(dt.Rows[i]);
					if (jc_HoliDay != null)
					{
						list.Add(jc_HoliDay);
					}
				}
			}
			return list;
		}

		// Token: 0x06000261 RID: 609 RVA: 0x0000A534 File Offset: 0x00009534
		public DataSet GetAllList()
		{
			return this.GetList("");
		}

		// Token: 0x06000262 RID: 610 RVA: 0x0000A554 File Offset: 0x00009554
		public int GetRecordCount(string strWhere)
		{
			return this.dal.GetRecordCount(strWhere);
		}

		// Token: 0x06000263 RID: 611 RVA: 0x0000A574 File Offset: 0x00009574
		public DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex)
		{
			return this.dal.GetListByPage(strWhere, orderby, startIndex, endIndex);
		}

		// Token: 0x06000264 RID: 612 RVA: 0x0000A598 File Offset: 0x00009598
		public DataSet GetDaysByMonth(Guid gradeId, int month)
		{
			return this.dal.GetDaysByMonth(gradeId, month);
		}

		// Token: 0x06000265 RID: 613 RVA: 0x0000A5B8 File Offset: 0x000095B8
		public int SetHoliday(int columnid, string columnpath, Guid gradeid, int month, string daylist)
		{
			return this.dal.SetHoliday(columnid, columnpath, gradeid, month, daylist);
		}

		// Token: 0x04000024 RID: 36
		private readonly IJC_HoliDay dal = DataAccess.CreateJC_HoliDay();
	}
}
