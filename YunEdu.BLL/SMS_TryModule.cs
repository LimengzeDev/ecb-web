using System;
using System.Collections.Generic;
using System.Data;
using YunEdu.Common;
using YunEdu.DALFactory;
using YunEdu.IDAL;
using YunEdu.Model;

namespace YunEdu.BLL
{
	// Token: 0x0200006D RID: 109
	public class SMS_TryModule
	{
		// Token: 0x06000730 RID: 1840 RVA: 0x00019DE4 File Offset: 0x00018DE4
		public bool Exists(Guid Id)
		{
			return this.dal.Exists(Id);
		}

		// Token: 0x06000731 RID: 1841 RVA: 0x00019E04 File Offset: 0x00018E04
		public bool Add(SMS_TryModule model)
		{
			return this.dal.Add(model);
		}

		// Token: 0x06000732 RID: 1842 RVA: 0x00019E24 File Offset: 0x00018E24
		public bool Update(SMS_TryModule model)
		{
			return this.dal.Update(model);
		}

		// Token: 0x06000733 RID: 1843 RVA: 0x00019E44 File Offset: 0x00018E44
		public bool Delete(Guid Id)
		{
			return this.dal.Delete(Id);
		}

		// Token: 0x06000734 RID: 1844 RVA: 0x00019E64 File Offset: 0x00018E64
		public bool DeleteList(string Idlist)
		{
			return this.dal.DeleteList(PageValidate.SafeLongFilter(Idlist, 0L, ','));
		}

		// Token: 0x06000735 RID: 1845 RVA: 0x00019E8C File Offset: 0x00018E8C
		public SMS_TryModule GetModel(Guid Id)
		{
			return this.dal.GetModel(Id);
		}

		// Token: 0x06000736 RID: 1846 RVA: 0x00019EAC File Offset: 0x00018EAC
		public SMS_TryModule GetModelByCache(Guid Id)
		{
			string cacheKey = "SMS_TryModuleModel-" + Id;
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
			return (SMS_TryModule)obj;
		}

		// Token: 0x06000737 RID: 1847 RVA: 0x00019F48 File Offset: 0x00018F48
		public DataSet GetList(string strWhere)
		{
			return this.dal.GetList(strWhere);
		}

		// Token: 0x06000738 RID: 1848 RVA: 0x00019F68 File Offset: 0x00018F68
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			return this.dal.GetList(Top, strWhere, filedOrder);
		}

		// Token: 0x06000739 RID: 1849 RVA: 0x00019F88 File Offset: 0x00018F88
		public List<SMS_TryModule> GetModelList(string strWhere)
		{
			DataSet list = this.dal.GetList(strWhere);
			return this.DataTableToList(list.Tables[0]);
		}

		// Token: 0x0600073A RID: 1850 RVA: 0x00019FBC File Offset: 0x00018FBC
		public List<SMS_TryModule> DataTableToList(DataTable dt)
		{
			List<SMS_TryModule> list = new List<SMS_TryModule>();
			int count = dt.Rows.Count;
			if (count > 0)
			{
				for (int i = 0; i < count; i++)
				{
					SMS_TryModule sms_TryModule = this.dal.DataRowToModel(dt.Rows[i]);
					if (sms_TryModule != null)
					{
						list.Add(sms_TryModule);
					}
				}
			}
			return list;
		}

		// Token: 0x0600073B RID: 1851 RVA: 0x0001A034 File Offset: 0x00019034
		public DataSet GetAllList()
		{
			return this.GetList("");
		}

		// Token: 0x0600073C RID: 1852 RVA: 0x0001A054 File Offset: 0x00019054
		public int GetRecordCount(string strWhere)
		{
			return this.dal.GetRecordCount(strWhere);
		}

		// Token: 0x0600073D RID: 1853 RVA: 0x0001A074 File Offset: 0x00019074
		public DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex)
		{
			return this.dal.GetListByPage(strWhere, orderby, startIndex, endIndex);
		}

		// Token: 0x0600073E RID: 1854 RVA: 0x0001A098 File Offset: 0x00019098
		public SMS_TryModule GetModel(Guid moduleId, Guid userId)
		{
			return this.dal.GetModel(moduleId, userId);
		}

		// Token: 0x0400006C RID: 108
		private readonly ISMS_TryModule dal = DataAccess.CreateSMS_TryModule();
	}
}
