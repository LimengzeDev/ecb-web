using System;
using System.Collections.Generic;
using System.Data;
using YunEdu.Common;
using YunEdu.DAL;
using YunEdu.Model;

namespace YunEdu.BLL
{
	// Token: 0x02000070 RID: 112
	public class Train_NewUsers
	{
		// Token: 0x06000765 RID: 1893 RVA: 0x0001AA08 File Offset: 0x00019A08
		public bool Exists(Guid TrainUserID)
		{
			return this.dal.Exists(TrainUserID);
		}

		// Token: 0x06000766 RID: 1894 RVA: 0x0001AA28 File Offset: 0x00019A28
		public bool Add(YunEdu.Model.Train_NewUsers model)
		{
			return this.dal.Add(model);
		}

		// Token: 0x06000767 RID: 1895 RVA: 0x0001AA48 File Offset: 0x00019A48
		public bool Update(YunEdu.Model.Train_NewUsers model)
		{
			return this.dal.Update(model);
		}

		// Token: 0x06000768 RID: 1896 RVA: 0x0001AA68 File Offset: 0x00019A68
		public bool Delete(Guid TrainUserID)
		{
			return this.dal.Delete(TrainUserID);
		}

		// Token: 0x06000769 RID: 1897 RVA: 0x0001AA88 File Offset: 0x00019A88
		public bool DeleteList(string TrainUserIDlist)
		{
			return this.dal.DeleteList(TrainUserIDlist);
		}

		// Token: 0x0600076A RID: 1898 RVA: 0x0001AAA8 File Offset: 0x00019AA8
		public YunEdu.Model.Train_NewUsers GetModel(Guid TrainUserID)
		{
			return this.dal.GetModel(TrainUserID);
		}

		// Token: 0x0600076B RID: 1899 RVA: 0x0001AAC8 File Offset: 0x00019AC8
		public YunEdu.Model.Train_NewUsers GetModelUserIdProjectId(Guid UserID, Guid ProjectId)
		{
			return this.dal.GetModelUserIdProjectId(UserID, ProjectId);
		}

		// Token: 0x0600076C RID: 1900 RVA: 0x0001AAE8 File Offset: 0x00019AE8
		public YunEdu.Model.Train_NewUsers GetModelUserIdModelId(Guid UserID, int ModelId)
		{
			return this.dal.GetModelUserIdModelId(UserID, ModelId);
		}

		// Token: 0x0600076D RID: 1901 RVA: 0x0001AB08 File Offset: 0x00019B08
		public YunEdu.Model.Train_NewUsers GetModelByCache(Guid TrainUserID)
		{
			string cacheKey = "Train_NewUsersModel-" + TrainUserID;
			object obj = DataCache.GetCache(cacheKey);
			if (obj == null)
			{
				try
				{
					obj = this.dal.GetModel(TrainUserID);
					if (obj != null)
					{
						int configInt = ConfigHelper.GetConfigInt("ModelCache");
						DataCache.SetCache(cacheKey, obj, DateTime.Now.AddMinutes((double)configInt), TimeSpan.Zero);
					}
				}
				catch
				{
				}
			}
			return (YunEdu.Model.Train_NewUsers)obj;
		}

		// Token: 0x0600076E RID: 1902 RVA: 0x0001ABA4 File Offset: 0x00019BA4
		public DataSet GetList(string strWhere)
		{
			return this.dal.GetList(strWhere);
		}

		// Token: 0x0600076F RID: 1903 RVA: 0x0001ABC4 File Offset: 0x00019BC4
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			return this.dal.GetList(Top, strWhere, filedOrder);
		}

		// Token: 0x06000770 RID: 1904 RVA: 0x0001ABE4 File Offset: 0x00019BE4
		public List<YunEdu.Model.Train_NewUsers> GetModelList(string strWhere)
		{
			DataSet list = this.dal.GetList(strWhere);
			return this.DataTableToList(list.Tables[0]);
		}

		// Token: 0x06000771 RID: 1905 RVA: 0x0001AC18 File Offset: 0x00019C18
		public List<YunEdu.Model.Train_NewUsers> DataTableToList(DataTable dt)
		{
			List<YunEdu.Model.Train_NewUsers> list = new List<YunEdu.Model.Train_NewUsers>();
			int count = dt.Rows.Count;
			if (count > 0)
			{
				for (int i = 0; i < count; i++)
				{
					YunEdu.Model.Train_NewUsers train_NewUsers = this.dal.DataRowToModel(dt.Rows[i]);
					if (train_NewUsers != null)
					{
						list.Add(train_NewUsers);
					}
				}
			}
			return list;
		}

		// Token: 0x06000772 RID: 1906 RVA: 0x0001AC90 File Offset: 0x00019C90
		public DataSet GetAllList()
		{
			return this.GetList("");
		}

		// Token: 0x06000773 RID: 1907 RVA: 0x0001ACB0 File Offset: 0x00019CB0
		public int GetRecordCount(string strWhere)
		{
			return this.dal.GetRecordCount(strWhere);
		}

		// Token: 0x06000774 RID: 1908 RVA: 0x0001ACD0 File Offset: 0x00019CD0
		public DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex)
		{
			return this.dal.GetListByPage(strWhere, orderby, startIndex, endIndex);
		}

		// Token: 0x0400006F RID: 111
		private readonly YunEdu.DAL.Train_NewUsers dal = new YunEdu.DAL.Train_NewUsers();
	}
}
