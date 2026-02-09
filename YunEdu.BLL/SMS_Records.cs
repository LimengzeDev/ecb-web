using System;
using System.Collections.Generic;
using System.Data;
using YunEdu.Common;
using YunEdu.DALFactory;
using YunEdu.IDAL;
using YunEdu.Model;

namespace YunEdu.BLL
{
	// Token: 0x0200006B RID: 107
	public class SMS_Records
	{
		// Token: 0x0600070C RID: 1804 RVA: 0x000196F4 File Offset: 0x000186F4
		public bool Exists(Guid Id)
		{
			return this.dal.Exists(Id);
		}

		// Token: 0x0600070D RID: 1805 RVA: 0x00019714 File Offset: 0x00018714
		public bool Add(SMS_Records model)
		{
			return this.dal.Add(model);
		}

		// Token: 0x0600070E RID: 1806 RVA: 0x00019734 File Offset: 0x00018734
		public bool Update(SMS_Records model)
		{
			return this.dal.Update(model);
		}

		// Token: 0x0600070F RID: 1807 RVA: 0x00019754 File Offset: 0x00018754
		public bool Delete(Guid Id)
		{
			return this.dal.Delete(Id);
		}

		// Token: 0x06000710 RID: 1808 RVA: 0x00019774 File Offset: 0x00018774
		public bool DeleteList(string Idlist)
		{
			return this.dal.DeleteList(PageValidate.SafeLongFilter(Idlist, 0L, ','));
		}

		// Token: 0x06000711 RID: 1809 RVA: 0x0001979C File Offset: 0x0001879C
		public SMS_Records GetModel(Guid Id)
		{
			return this.dal.GetModel(Id);
		}

		// Token: 0x06000712 RID: 1810 RVA: 0x000197BC File Offset: 0x000187BC
		public SMS_Records GetModelByCache(Guid Id)
		{
			string cacheKey = "SMS_RecordsModel-" + Id;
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
			return (SMS_Records)obj;
		}

		// Token: 0x06000713 RID: 1811 RVA: 0x00019858 File Offset: 0x00018858
		public DataSet GetList(string strWhere)
		{
			return this.dal.GetList(strWhere);
		}

		// Token: 0x06000714 RID: 1812 RVA: 0x00019878 File Offset: 0x00018878
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			return this.dal.GetList(Top, strWhere, filedOrder);
		}

		// Token: 0x06000715 RID: 1813 RVA: 0x00019898 File Offset: 0x00018898
		public List<SMS_Records> GetModelList(string strWhere)
		{
			DataSet list = this.dal.GetList(strWhere);
			return this.DataTableToList(list.Tables[0]);
		}

		// Token: 0x06000716 RID: 1814 RVA: 0x000198CC File Offset: 0x000188CC
		public List<SMS_Records> DataTableToList(DataTable dt)
		{
			List<SMS_Records> list = new List<SMS_Records>();
			int count = dt.Rows.Count;
			if (count > 0)
			{
				for (int i = 0; i < count; i++)
				{
					SMS_Records sms_Records = this.dal.DataRowToModel(dt.Rows[i]);
					if (sms_Records != null)
					{
						list.Add(sms_Records);
					}
				}
			}
			return list;
		}

		// Token: 0x06000717 RID: 1815 RVA: 0x00019944 File Offset: 0x00018944
		public DataSet GetAllList()
		{
			return this.GetList("");
		}

		// Token: 0x06000718 RID: 1816 RVA: 0x00019964 File Offset: 0x00018964
		public int GetRecordCount(string strWhere)
		{
			return this.dal.GetRecordCount(strWhere);
		}

		// Token: 0x06000719 RID: 1817 RVA: 0x00019984 File Offset: 0x00018984
		public DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex)
		{
			return this.dal.GetListByPage(strWhere, orderby, startIndex, endIndex);
		}

		// Token: 0x0600071A RID: 1818 RVA: 0x000199A8 File Offset: 0x000189A8
		public DataSet GetRecords(string columnId, string userId = "")
		{
			return this.dal.GetRecords(columnId, userId);
		}

		// Token: 0x0600071B RID: 1819 RVA: 0x000199C8 File Offset: 0x000189C8
		public DataSet GetRecords(string columnId, int pageSize, int pageIndex, string where, string userId = "")
		{
			string text = "ColumnId=" + columnId;
			if (!string.IsNullOrEmpty(userId))
			{
				text = text + " and SendUserId='" + userId + "'";
			}
			if (!string.IsNullOrEmpty(where))
			{
				text = text + " and " + where;
			}
			return GetRecordByPageOrder.GetList("SMS_Records left join Site_Dictionary on DictTypeId=84 and SendStatus=DictValue", pageSize, pageIndex, "id,ColumnId,ColumnPath,SendUserName,DictText SendStatus,SuccessCount,FailCount,isnull(SuccessCount,0)+isnull(FailCount,0) totalNum,SendTime,Description", text, "SendTime desc", null);
		}

		// Token: 0x0600071C RID: 1820 RVA: 0x00019A3C File Offset: 0x00018A3C
		public int GetRecordsCount(string columnId, string where, string userId = "")
		{
			string text = "ColumnId=" + columnId;
			if (!string.IsNullOrEmpty(userId))
			{
				text = text + " and SendUserId='" + userId + "'";
			}
			if (!string.IsNullOrEmpty(where))
			{
				text = text + " and " + where;
			}
			return GetRecordByPageOrder.GetCount("SMS_Records left join Site_Dictionary on DictTypeId=84 and SendStatus=DictValue", text, null);
		}

		// Token: 0x0600071D RID: 1821 RVA: 0x00019AA0 File Offset: 0x00018AA0
		public int GetSendCount(int columnId, Guid userId)
		{
			return this.dal.GetSendCount(columnId, userId);
		}

		// Token: 0x0600071E RID: 1822 RVA: 0x00019AC0 File Offset: 0x00018AC0
		public DataSet GetRecordsStat(string columnPath, CodeTable.PaymentModule module, DateTime? begin, DateTime? end)
		{
			return this.dal.GetRecordsStat(columnPath, module, begin, end);
		}

		// Token: 0x0600071F RID: 1823 RVA: 0x00019AE4 File Offset: 0x00018AE4
		public DataSet GetStatBySchool(string columnPath, DateTime? begin, DateTime? end)
		{
			return this.dal.GetStatBySchool(columnPath, begin, end);
		}

		// Token: 0x0400006A RID: 106
		private readonly ISMS_Records dal = DataAccess.CreateSMS_Records();
	}
}
