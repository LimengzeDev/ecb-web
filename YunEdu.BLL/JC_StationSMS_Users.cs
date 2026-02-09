using System;
using System.Collections.Generic;
using System.Data;
using YunEdu.Common;
using YunEdu.DALFactory;
using YunEdu.IDAL;
using YunEdu.Model;

namespace YunEdu.BLL
{
	// Token: 0x02000036 RID: 54
	public class JC_StationSMS_Users
	{
		// Token: 0x06000370 RID: 880 RVA: 0x0000DB44 File Offset: 0x0000CB44
		public bool Exists(Guid ID)
		{
			return this.dal.Exists(ID);
		}

		// Token: 0x06000371 RID: 881 RVA: 0x0000DB64 File Offset: 0x0000CB64
		public bool Add(JC_StationSMS_Users model)
		{
			return this.dal.Add(model);
		}

		// Token: 0x06000372 RID: 882 RVA: 0x0000DB84 File Offset: 0x0000CB84
		public bool Update(JC_StationSMS_Users model)
		{
			return this.dal.Update(model);
		}

		// Token: 0x06000373 RID: 883 RVA: 0x0000DBA4 File Offset: 0x0000CBA4
		public bool Delete(Guid ID)
		{
			return this.dal.Delete(ID);
		}

		// Token: 0x06000374 RID: 884 RVA: 0x0000DBC4 File Offset: 0x0000CBC4
		public bool DeleteList(string IDlist)
		{
			return this.dal.DeleteList(PageValidate.SafeLongFilter(IDlist, 0L, ','));
		}

		// Token: 0x06000375 RID: 885 RVA: 0x0000DBEC File Offset: 0x0000CBEC
		public JC_StationSMS_Users GetModel(Guid ID)
		{
			return this.dal.GetModel(ID);
		}

		// Token: 0x06000376 RID: 886 RVA: 0x0000DC0C File Offset: 0x0000CC0C
		public JC_StationSMS_Users GetModelByCache(Guid ID)
		{
			string cacheKey = "JC_StationSMS_UsersModel-" + ID;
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
			return (JC_StationSMS_Users)obj;
		}

		// Token: 0x06000377 RID: 887 RVA: 0x0000DCA8 File Offset: 0x0000CCA8
		public DataSet GetList(string strWhere)
		{
			return this.dal.GetList(strWhere);
		}

		// Token: 0x06000378 RID: 888 RVA: 0x0000DCC8 File Offset: 0x0000CCC8
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			return this.dal.GetList(Top, strWhere, filedOrder);
		}

		// Token: 0x06000379 RID: 889 RVA: 0x0000DCE8 File Offset: 0x0000CCE8
		public List<JC_StationSMS_Users> GetModelList(string strWhere)
		{
			DataSet list = this.dal.GetList(strWhere);
			return this.DataTableToList(list.Tables[0]);
		}

		// Token: 0x0600037A RID: 890 RVA: 0x0000DD1C File Offset: 0x0000CD1C
		public List<JC_StationSMS_Users> DataTableToList(DataTable dt)
		{
			List<JC_StationSMS_Users> list = new List<JC_StationSMS_Users>();
			int count = dt.Rows.Count;
			if (count > 0)
			{
				for (int i = 0; i < count; i++)
				{
					JC_StationSMS_Users jc_StationSMS_Users = this.dal.DataRowToModel(dt.Rows[i]);
					if (jc_StationSMS_Users != null)
					{
						list.Add(jc_StationSMS_Users);
					}
				}
			}
			return list;
		}

		// Token: 0x0600037B RID: 891 RVA: 0x0000DD94 File Offset: 0x0000CD94
		public DataSet GetAllList()
		{
			return this.GetList("");
		}

		// Token: 0x0600037C RID: 892 RVA: 0x0000DDB4 File Offset: 0x0000CDB4
		public int GetRecordCount(string strWhere)
		{
			return this.dal.GetRecordCount(strWhere);
		}

		// Token: 0x0600037D RID: 893 RVA: 0x0000DDD4 File Offset: 0x0000CDD4
		public DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex)
		{
			return this.dal.GetListByPage(strWhere, orderby, startIndex, endIndex);
		}

		// Token: 0x0600037E RID: 894 RVA: 0x0000DDF8 File Offset: 0x0000CDF8
		public bool BatAdd(Guid StationSmsId, DataTable Users)
		{
			return this.dal.BatAdd(StationSmsId, Users);
		}

		// Token: 0x0600037F RID: 895 RVA: 0x0000DE18 File Offset: 0x0000CE18
		public JC_StationSMS_Users GetModel(Guid ID, string UserName)
		{
			return this.dal.GetModel(ID, UserName);
		}

		// Token: 0x06000380 RID: 896 RVA: 0x0000DE38 File Offset: 0x0000CE38
		public bool DeleteByStation(Guid StationSmsId)
		{
			return this.dal.DeleteByStation(StationSmsId);
		}

		// Token: 0x04000035 RID: 53
		private readonly IJC_StationSMS_Users dal = DataAccess.CreateJC_StationSMS_Users();
	}
}
