using System;
using System.Collections.Generic;
using System.Data;
using YunEdu.Common;
using YunEdu.DALFactory;
using YunEdu.IDAL;
using YunEdu.Model;

namespace YunEdu.BLL
{
	// Token: 0x0200006C RID: 108
	public class SMS_Records_Detail
	{
		// Token: 0x06000721 RID: 1825 RVA: 0x00019B1C File Offset: 0x00018B1C
		public bool Exists(Guid Id)
		{
			return this.dal.Exists(Id);
		}

		// Token: 0x06000722 RID: 1826 RVA: 0x00019B3C File Offset: 0x00018B3C
		public bool Add(SMS_Records_Detail model)
		{
			return this.dal.Add(model);
		}

		// Token: 0x06000723 RID: 1827 RVA: 0x00019B5C File Offset: 0x00018B5C
		public bool Update(SMS_Records_Detail model)
		{
			return this.dal.Update(model);
		}

		// Token: 0x06000724 RID: 1828 RVA: 0x00019B7C File Offset: 0x00018B7C
		public bool Delete(Guid Id)
		{
			return this.dal.Delete(Id);
		}

		// Token: 0x06000725 RID: 1829 RVA: 0x00019B9C File Offset: 0x00018B9C
		public bool DeleteList(string Idlist)
		{
			return this.dal.DeleteList(PageValidate.SafeLongFilter(Idlist, 0L, ','));
		}

		// Token: 0x06000726 RID: 1830 RVA: 0x00019BC4 File Offset: 0x00018BC4
		public SMS_Records_Detail GetModel(Guid Id)
		{
			return this.dal.GetModel(Id);
		}

		// Token: 0x06000727 RID: 1831 RVA: 0x00019BE4 File Offset: 0x00018BE4
		public SMS_Records_Detail GetModelByCache(Guid Id)
		{
			string cacheKey = "SMS_Records_DetailModel-" + Id;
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
			return (SMS_Records_Detail)obj;
		}

		// Token: 0x06000728 RID: 1832 RVA: 0x00019C80 File Offset: 0x00018C80
		public DataSet GetList(string strWhere)
		{
			return this.dal.GetList(strWhere);
		}

		// Token: 0x06000729 RID: 1833 RVA: 0x00019CA0 File Offset: 0x00018CA0
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			return this.dal.GetList(Top, strWhere, filedOrder);
		}

		// Token: 0x0600072A RID: 1834 RVA: 0x00019CC0 File Offset: 0x00018CC0
		public List<SMS_Records_Detail> GetModelList(string strWhere)
		{
			DataSet list = this.dal.GetList(strWhere);
			return this.DataTableToList(list.Tables[0]);
		}

		// Token: 0x0600072B RID: 1835 RVA: 0x00019CF4 File Offset: 0x00018CF4
		public List<SMS_Records_Detail> DataTableToList(DataTable dt)
		{
			List<SMS_Records_Detail> list = new List<SMS_Records_Detail>();
			int count = dt.Rows.Count;
			if (count > 0)
			{
				for (int i = 0; i < count; i++)
				{
					SMS_Records_Detail sms_Records_Detail = this.dal.DataRowToModel(dt.Rows[i]);
					if (sms_Records_Detail != null)
					{
						list.Add(sms_Records_Detail);
					}
				}
			}
			return list;
		}

		// Token: 0x0600072C RID: 1836 RVA: 0x00019D6C File Offset: 0x00018D6C
		public DataSet GetAllList()
		{
			return this.GetList("");
		}

		// Token: 0x0600072D RID: 1837 RVA: 0x00019D8C File Offset: 0x00018D8C
		public int GetRecordCount(string strWhere)
		{
			return this.dal.GetRecordCount(strWhere);
		}

		// Token: 0x0600072E RID: 1838 RVA: 0x00019DAC File Offset: 0x00018DAC
		public DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex)
		{
			return this.dal.GetListByPage(strWhere, orderby, startIndex, endIndex);
		}

		// Token: 0x0400006B RID: 107
		private readonly ISMS_Records_Detail dal = DataAccess.CreateSMS_Records_Detail();
	}
}
