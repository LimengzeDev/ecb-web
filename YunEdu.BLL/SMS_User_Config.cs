using System;
using System.Collections.Generic;
using System.Data;
using YunEdu.Common;
using YunEdu.DALFactory;
using YunEdu.IDAL;
using YunEdu.Model;

namespace YunEdu.BLL
{
	// Token: 0x0200006E RID: 110
	public class SMS_User_Config
	{
		// Token: 0x06000740 RID: 1856 RVA: 0x0001A0D0 File Offset: 0x000190D0
		public bool Exists(Guid Id)
		{
			return this.dal.Exists(Id);
		}

		// Token: 0x06000741 RID: 1857 RVA: 0x0001A0F0 File Offset: 0x000190F0
		public bool Add(SMS_User_Config model)
		{
			return this.dal.Add(model);
		}

		// Token: 0x06000742 RID: 1858 RVA: 0x0001A110 File Offset: 0x00019110
		public bool Update(SMS_User_Config model)
		{
			return this.dal.Update(model);
		}

		// Token: 0x06000743 RID: 1859 RVA: 0x0001A130 File Offset: 0x00019130
		public bool Delete(Guid Id)
		{
			return this.dal.Delete(Id);
		}

		// Token: 0x06000744 RID: 1860 RVA: 0x0001A150 File Offset: 0x00019150
		public bool DeleteList(string Idlist)
		{
			return this.dal.DeleteList(PageValidate.SafeLongFilter(Idlist, 0L, ','));
		}

		// Token: 0x06000745 RID: 1861 RVA: 0x0001A178 File Offset: 0x00019178
		public SMS_User_Config GetModel(Guid Id)
		{
			return this.dal.GetModel(Id);
		}

		// Token: 0x06000746 RID: 1862 RVA: 0x0001A198 File Offset: 0x00019198
		public SMS_User_Config GetModelByCache(Guid Id)
		{
			string cacheKey = "SMS_User_ConfigModel-" + Id;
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
			return (SMS_User_Config)obj;
		}

		// Token: 0x06000747 RID: 1863 RVA: 0x0001A234 File Offset: 0x00019234
		public DataSet GetList(string strWhere)
		{
			return this.dal.GetList(strWhere);
		}

		// Token: 0x06000748 RID: 1864 RVA: 0x0001A254 File Offset: 0x00019254
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			return this.dal.GetList(Top, strWhere, filedOrder);
		}

		// Token: 0x06000749 RID: 1865 RVA: 0x0001A274 File Offset: 0x00019274
		public List<SMS_User_Config> GetModelList(string strWhere)
		{
			DataSet list = this.dal.GetList(strWhere);
			return this.DataTableToList(list.Tables[0]);
		}

		// Token: 0x0600074A RID: 1866 RVA: 0x0001A2A8 File Offset: 0x000192A8
		public List<SMS_User_Config> DataTableToList(DataTable dt)
		{
			List<SMS_User_Config> list = new List<SMS_User_Config>();
			int count = dt.Rows.Count;
			if (count > 0)
			{
				for (int i = 0; i < count; i++)
				{
					SMS_User_Config sms_User_Config = this.dal.DataRowToModel(dt.Rows[i]);
					if (sms_User_Config != null)
					{
						list.Add(sms_User_Config);
					}
				}
			}
			return list;
		}

		// Token: 0x0600074B RID: 1867 RVA: 0x0001A320 File Offset: 0x00019320
		public DataSet GetAllList()
		{
			return this.GetList("");
		}

		// Token: 0x0600074C RID: 1868 RVA: 0x0001A340 File Offset: 0x00019340
		public int GetRecordCount(string strWhere)
		{
			return this.dal.GetRecordCount(strWhere);
		}

		// Token: 0x0600074D RID: 1869 RVA: 0x0001A360 File Offset: 0x00019360
		public DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex)
		{
			return this.dal.GetListByPage(strWhere, orderby, startIndex, endIndex);
		}

		// Token: 0x0600074E RID: 1870 RVA: 0x0001A384 File Offset: 0x00019384
		public SMS_User_Config GetModel(int columnId, Guid userId)
		{
			return this.dal.GetModel(columnId, userId);
		}

		// Token: 0x0400006D RID: 109
		private readonly ISMS_User_Config dal = DataAccess.CreateSMS_User_Config();
	}
}
