using System;
using System.Collections.Generic;
using System.Data;
using YunEdu.Common;
using YunEdu.DALFactory;
using YunEdu.IDAL;
using YunEdu.Model;

namespace YunEdu.BLL
{
	// Token: 0x0200002E RID: 46
	public class JC_SchoolCalendar
	{
		// Token: 0x060002F5 RID: 757 RVA: 0x0000C49C File Offset: 0x0000B49C
		public bool Exists(Guid ID)
		{
			return this.dal.Exists(ID);
		}

		// Token: 0x060002F6 RID: 758 RVA: 0x0000C4BC File Offset: 0x0000B4BC
		public bool Add(JC_SchoolCalendar model)
		{
			return this.dal.Add(model);
		}

		// Token: 0x060002F7 RID: 759 RVA: 0x0000C4DC File Offset: 0x0000B4DC
		public bool Update(JC_SchoolCalendar model)
		{
			return this.dal.Update(model);
		}

		// Token: 0x060002F8 RID: 760 RVA: 0x0000C4FC File Offset: 0x0000B4FC
		public bool Delete(Guid ID)
		{
			return this.dal.Delete(ID);
		}

		// Token: 0x060002F9 RID: 761 RVA: 0x0000C51C File Offset: 0x0000B51C
		public bool DeleteList(string IDlist)
		{
			return this.dal.DeleteList(PageValidate.SafeLongFilter(IDlist, 0L, ','));
		}

		// Token: 0x060002FA RID: 762 RVA: 0x0000C544 File Offset: 0x0000B544
		public JC_SchoolCalendar GetModel(Guid ID)
		{
			return this.dal.GetModel(ID);
		}

		// Token: 0x060002FB RID: 763 RVA: 0x0000C564 File Offset: 0x0000B564
		public JC_SchoolCalendar GetModelByCache(Guid ID)
		{
			string cacheKey = "JC_SchoolCalendarModel-" + ID;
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
			return (JC_SchoolCalendar)obj;
		}

		// Token: 0x060002FC RID: 764 RVA: 0x0000C600 File Offset: 0x0000B600
		public DataSet GetList(string strWhere)
		{
			return this.dal.GetList(strWhere);
		}

		// Token: 0x060002FD RID: 765 RVA: 0x0000C620 File Offset: 0x0000B620
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			return this.dal.GetList(Top, strWhere, filedOrder);
		}

		// Token: 0x060002FE RID: 766 RVA: 0x0000C640 File Offset: 0x0000B640
		public List<JC_SchoolCalendar> GetModelList(string strWhere)
		{
			DataSet list = this.dal.GetList(strWhere);
			return this.DataTableToList(list.Tables[0]);
		}

		// Token: 0x060002FF RID: 767 RVA: 0x0000C674 File Offset: 0x0000B674
		public List<JC_SchoolCalendar> DataTableToList(DataTable dt)
		{
			List<JC_SchoolCalendar> list = new List<JC_SchoolCalendar>();
			int count = dt.Rows.Count;
			if (count > 0)
			{
				for (int i = 0; i < count; i++)
				{
					JC_SchoolCalendar jc_SchoolCalendar = this.dal.DataRowToModel(dt.Rows[i]);
					if (jc_SchoolCalendar != null)
					{
						list.Add(jc_SchoolCalendar);
					}
				}
			}
			return list;
		}

		// Token: 0x06000300 RID: 768 RVA: 0x0000C6EC File Offset: 0x0000B6EC
		public DataSet GetAllList()
		{
			return this.GetList("");
		}

		// Token: 0x06000301 RID: 769 RVA: 0x0000C70C File Offset: 0x0000B70C
		public int GetRecordCount(string strWhere)
		{
			return this.dal.GetRecordCount(strWhere);
		}

		// Token: 0x06000302 RID: 770 RVA: 0x0000C72C File Offset: 0x0000B72C
		public DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex)
		{
			return this.dal.GetListByPage(strWhere, orderby, startIndex, endIndex);
		}

		// Token: 0x0400002D RID: 45
		private readonly IJC_SchoolCalendar dal = DataAccess.CreateJC_SchoolCalendar();
	}
}
