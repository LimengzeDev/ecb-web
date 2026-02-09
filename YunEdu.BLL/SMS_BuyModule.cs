using System;
using System.Collections.Generic;
using System.Data;
using YunEdu.Common;
using YunEdu.DALFactory;
using YunEdu.IDAL;
using YunEdu.Model;

namespace YunEdu.BLL
{
	// Token: 0x02000069 RID: 105
	public class SMS_BuyModule
	{
		// Token: 0x060006EC RID: 1772 RVA: 0x0001911C File Offset: 0x0001811C
		public bool Exists(Guid Id)
		{
			return this.dal.Exists(Id);
		}

		// Token: 0x060006ED RID: 1773 RVA: 0x0001913C File Offset: 0x0001813C
		public bool Add(SMS_BuyModule model)
		{
			return this.dal.Add(model);
		}

		// Token: 0x060006EE RID: 1774 RVA: 0x0001915C File Offset: 0x0001815C
		public bool Update(SMS_BuyModule model)
		{
			return this.dal.Update(model);
		}

		// Token: 0x060006EF RID: 1775 RVA: 0x0001917C File Offset: 0x0001817C
		public bool Delete(Guid Id)
		{
			return this.dal.Delete(Id);
		}

		// Token: 0x060006F0 RID: 1776 RVA: 0x0001919C File Offset: 0x0001819C
		public bool DeleteList(string Idlist)
		{
			return this.dal.DeleteList(PageValidate.SafeLongFilter(Idlist, 0L, ','));
		}

		// Token: 0x060006F1 RID: 1777 RVA: 0x000191C4 File Offset: 0x000181C4
		public SMS_BuyModule GetModel(Guid Id)
		{
			return this.dal.GetModel(Id);
		}

		// Token: 0x060006F2 RID: 1778 RVA: 0x000191E4 File Offset: 0x000181E4
		public SMS_BuyModule GetModelByCache(Guid Id)
		{
			string cacheKey = "SMS_BuyModuleModel-" + Id;
			object obj = YunEdu.Common.DataCache.GetCache(cacheKey);
			if (obj == null)
			{
				try
				{
					obj = this.dal.GetModel(Id);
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
			return (SMS_BuyModule)obj;
		}

		// Token: 0x060006F3 RID: 1779 RVA: 0x00019280 File Offset: 0x00018280
		public DataSet GetList(string strWhere)
		{
			return this.dal.GetList(strWhere);
		}

		// Token: 0x060006F4 RID: 1780 RVA: 0x000192A0 File Offset: 0x000182A0
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			return this.dal.GetList(Top, strWhere, filedOrder);
		}

		// Token: 0x060006F5 RID: 1781 RVA: 0x000192C0 File Offset: 0x000182C0
		public List<SMS_BuyModule> GetModelList(string strWhere)
		{
			DataSet list = this.dal.GetList(strWhere);
			return this.DataTableToList(list.Tables[0]);
		}

		// Token: 0x060006F6 RID: 1782 RVA: 0x000192F4 File Offset: 0x000182F4
		public List<SMS_BuyModule> DataTableToList(DataTable dt)
		{
			List<SMS_BuyModule> list = new List<SMS_BuyModule>();
			int count = dt.Rows.Count;
			if (count > 0)
			{
				for (int i = 0; i < count; i++)
				{
					SMS_BuyModule sms_BuyModule = this.dal.DataRowToModel(dt.Rows[i]);
					if (sms_BuyModule != null)
					{
						list.Add(sms_BuyModule);
					}
				}
			}
			return list;
		}

		// Token: 0x060006F7 RID: 1783 RVA: 0x0001936C File Offset: 0x0001836C
		public DataSet GetAllList()
		{
			return this.GetList("");
		}

		// Token: 0x060006F8 RID: 1784 RVA: 0x0001938C File Offset: 0x0001838C
		public int GetRecordCount(string strWhere)
		{
			return this.dal.GetRecordCount(strWhere);
		}

		// Token: 0x060006F9 RID: 1785 RVA: 0x000193AC File Offset: 0x000183AC
		public DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex)
		{
			return this.dal.GetListByPage(strWhere, orderby, startIndex, endIndex);
		}

		// Token: 0x060006FA RID: 1786 RVA: 0x000193D0 File Offset: 0x000183D0
		public SMS_BuyModule GetModel(Guid moduleId, Guid userId)
		{
			return this.dal.GetModel(moduleId, userId);
		}

		// Token: 0x04000068 RID: 104
		private readonly ISMS_BuyModule dal = DataAccess.CreateSMS_BuyModule();
	}
}
