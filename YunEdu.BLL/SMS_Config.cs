using System;
using System.Collections.Generic;
using System.Data;
using YunEdu.Common;
using YunEdu.DALFactory;
using YunEdu.IDAL;
using YunEdu.Model;

namespace YunEdu.BLL
{
	// Token: 0x0200006A RID: 106
	public class SMS_Config
	{
		// Token: 0x060006FC RID: 1788 RVA: 0x00019408 File Offset: 0x00018408
		public bool Exists(Guid Id)
		{
			return this.dal.Exists(Id);
		}

		// Token: 0x060006FD RID: 1789 RVA: 0x00019428 File Offset: 0x00018428
		public bool Add(SMS_Config model)
		{
			return this.dal.Add(model);
		}

		// Token: 0x060006FE RID: 1790 RVA: 0x00019448 File Offset: 0x00018448
		public bool Update(SMS_Config model)
		{
			return this.dal.Update(model);
		}

		// Token: 0x060006FF RID: 1791 RVA: 0x00019468 File Offset: 0x00018468
		public bool Delete(Guid Id)
		{
			return this.dal.Delete(Id);
		}

		// Token: 0x06000700 RID: 1792 RVA: 0x00019488 File Offset: 0x00018488
		public bool DeleteList(string Idlist)
		{
			return this.dal.DeleteList(PageValidate.SafeLongFilter(Idlist, 0L, ','));
		}

		// Token: 0x06000701 RID: 1793 RVA: 0x000194B0 File Offset: 0x000184B0
		public SMS_Config GetModel(Guid Id)
		{
			return this.dal.GetModel(Id);
		}

		// Token: 0x06000702 RID: 1794 RVA: 0x000194D0 File Offset: 0x000184D0
		public SMS_Config GetModelByCache(Guid Id)
		{
			string cacheKey = "SMS_ConfigModel-" + Id;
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
			return (SMS_Config)obj;
		}

		// Token: 0x06000703 RID: 1795 RVA: 0x0001956C File Offset: 0x0001856C
		public DataSet GetList(string strWhere)
		{
			return this.dal.GetList(strWhere);
		}

		// Token: 0x06000704 RID: 1796 RVA: 0x0001958C File Offset: 0x0001858C
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			return this.dal.GetList(Top, strWhere, filedOrder);
		}

		// Token: 0x06000705 RID: 1797 RVA: 0x000195AC File Offset: 0x000185AC
		public List<SMS_Config> GetModelList(string strWhere)
		{
			DataSet list = this.dal.GetList(strWhere);
			return this.DataTableToList(list.Tables[0]);
		}

		// Token: 0x06000706 RID: 1798 RVA: 0x000195E0 File Offset: 0x000185E0
		public List<SMS_Config> DataTableToList(DataTable dt)
		{
			List<SMS_Config> list = new List<SMS_Config>();
			int count = dt.Rows.Count;
			if (count > 0)
			{
				for (int i = 0; i < count; i++)
				{
					SMS_Config sms_Config = this.dal.DataRowToModel(dt.Rows[i]);
					if (sms_Config != null)
					{
						list.Add(sms_Config);
					}
				}
			}
			return list;
		}

		// Token: 0x06000707 RID: 1799 RVA: 0x00019658 File Offset: 0x00018658
		public DataSet GetAllList()
		{
			return this.GetList("");
		}

		// Token: 0x06000708 RID: 1800 RVA: 0x00019678 File Offset: 0x00018678
		public int GetRecordCount(string strWhere)
		{
			return this.dal.GetRecordCount(strWhere);
		}

		// Token: 0x06000709 RID: 1801 RVA: 0x00019698 File Offset: 0x00018698
		public DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex)
		{
			return this.dal.GetListByPage(strWhere, orderby, startIndex, endIndex);
		}

		// Token: 0x0600070A RID: 1802 RVA: 0x000196BC File Offset: 0x000186BC
		public SMS_Config GetModel(int columnId, string columnPath)
		{
			return this.dal.GetModel(columnId, columnPath);
		}

		// Token: 0x04000069 RID: 105
		private readonly ISMS_Config dal = DataAccess.CreateSMS_Config();
	}
}
