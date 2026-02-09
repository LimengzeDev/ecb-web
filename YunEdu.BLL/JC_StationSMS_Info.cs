using System;
using System.Collections.Generic;
using System.Data;
using YunEdu.Common;
using YunEdu.DALFactory;
using YunEdu.IDAL;
using YunEdu.Model;

namespace YunEdu.BLL
{
	// Token: 0x02000035 RID: 53
	public class JC_StationSMS_Info
	{
		// Token: 0x06000361 RID: 865 RVA: 0x0000D87C File Offset: 0x0000C87C
		public bool Exists(Guid ID)
		{
			return this.dal.Exists(ID);
		}

		// Token: 0x06000362 RID: 866 RVA: 0x0000D89C File Offset: 0x0000C89C
		public bool Add(JC_StationSMS_Info model)
		{
			return this.dal.Add(model);
		}

		// Token: 0x06000363 RID: 867 RVA: 0x0000D8BC File Offset: 0x0000C8BC
		public bool Update(JC_StationSMS_Info model)
		{
			return this.dal.Update(model);
		}

		// Token: 0x06000364 RID: 868 RVA: 0x0000D8DC File Offset: 0x0000C8DC
		public bool Delete(Guid ID)
		{
			return this.dal.Delete(ID);
		}

		// Token: 0x06000365 RID: 869 RVA: 0x0000D8FC File Offset: 0x0000C8FC
		public bool DeleteList(string IDlist)
		{
			return this.dal.DeleteList(PageValidate.SafeLongFilter(IDlist, 0L, ','));
		}

		// Token: 0x06000366 RID: 870 RVA: 0x0000D924 File Offset: 0x0000C924
		public JC_StationSMS_Info GetModel(Guid ID)
		{
			return this.dal.GetModel(ID);
		}

		// Token: 0x06000367 RID: 871 RVA: 0x0000D944 File Offset: 0x0000C944
		public JC_StationSMS_Info GetModelByCache(Guid ID)
		{
			string cacheKey = "JC_StationSMS_InfoModel-" + ID;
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
			return (JC_StationSMS_Info)obj;
		}

		// Token: 0x06000368 RID: 872 RVA: 0x0000D9E0 File Offset: 0x0000C9E0
		public DataSet GetList(string strWhere)
		{
			return this.dal.GetList(strWhere);
		}

		// Token: 0x06000369 RID: 873 RVA: 0x0000DA00 File Offset: 0x0000CA00
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			return this.dal.GetList(Top, strWhere, filedOrder);
		}

		// Token: 0x0600036A RID: 874 RVA: 0x0000DA20 File Offset: 0x0000CA20
		public List<JC_StationSMS_Info> GetModelList(string strWhere)
		{
			DataSet list = this.dal.GetList(strWhere);
			return this.DataTableToList(list.Tables[0]);
		}

		// Token: 0x0600036B RID: 875 RVA: 0x0000DA54 File Offset: 0x0000CA54
		public List<JC_StationSMS_Info> DataTableToList(DataTable dt)
		{
			List<JC_StationSMS_Info> list = new List<JC_StationSMS_Info>();
			int count = dt.Rows.Count;
			if (count > 0)
			{
				for (int i = 0; i < count; i++)
				{
					JC_StationSMS_Info jc_StationSMS_Info = this.dal.DataRowToModel(dt.Rows[i]);
					if (jc_StationSMS_Info != null)
					{
						list.Add(jc_StationSMS_Info);
					}
				}
			}
			return list;
		}

		// Token: 0x0600036C RID: 876 RVA: 0x0000DACC File Offset: 0x0000CACC
		public DataSet GetAllList()
		{
			return this.GetList("");
		}

		// Token: 0x0600036D RID: 877 RVA: 0x0000DAEC File Offset: 0x0000CAEC
		public int GetRecordCount(string strWhere)
		{
			return this.dal.GetRecordCount(strWhere);
		}

		// Token: 0x0600036E RID: 878 RVA: 0x0000DB0C File Offset: 0x0000CB0C
		public DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex)
		{
			return this.dal.GetListByPage(strWhere, orderby, startIndex, endIndex);
		}

		// Token: 0x04000034 RID: 52
		private readonly IJC_StationSMS_Info dal = DataAccess.CreateJC_StationSMS_Info();
	}
}
