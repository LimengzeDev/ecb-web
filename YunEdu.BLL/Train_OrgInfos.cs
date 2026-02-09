using System;
using System.Collections.Generic;
using System.Data;
using YunEdu.Common;
using YunEdu.DAL;
using YunEdu.Model;

namespace YunEdu.BLL
{
	// Token: 0x0200008C RID: 140
	public class Train_OrgInfos
	{
		// Token: 0x06000957 RID: 2391 RVA: 0x00027D20 File Offset: 0x00026D20
		public bool Exists(Guid OrgInfoID)
		{
			return this.dal.Exists(OrgInfoID);
		}

		// Token: 0x06000958 RID: 2392 RVA: 0x00027D40 File Offset: 0x00026D40
		public int Add(YunEdu.Model.Train_OrgInfos model)
		{
			return this.dal.Add(model);
		}

		// Token: 0x06000959 RID: 2393 RVA: 0x00027D60 File Offset: 0x00026D60
		public bool Update(YunEdu.Model.Train_OrgInfos model)
		{
			return this.dal.Update(model);
		}

		// Token: 0x0600095A RID: 2394 RVA: 0x00027D80 File Offset: 0x00026D80
		public bool Delete(Guid OrgInfoID)
		{
			return this.dal.Delete(OrgInfoID);
		}

		// Token: 0x0600095B RID: 2395 RVA: 0x00027DA0 File Offset: 0x00026DA0
		public bool DeleteList(string OrgInfoIDlist)
		{
			return this.dal.DeleteList(OrgInfoIDlist);
		}

		// Token: 0x0600095C RID: 2396 RVA: 0x00027DC0 File Offset: 0x00026DC0
		public YunEdu.Model.Train_OrgInfos GetModel(Guid OrgInfoID)
		{
			return this.dal.GetModel(OrgInfoID);
		}

		// Token: 0x0600095D RID: 2397 RVA: 0x00027DE0 File Offset: 0x00026DE0
		public YunEdu.Model.Train_OrgInfos GetModelByCache(Guid OrgInfoID)
		{
			string cacheKey = "Train_OrgInfosModel-" + OrgInfoID;
			object obj = DataCache.GetCache(cacheKey);
			if (obj == null)
			{
				try
				{
					obj = this.dal.GetModel(OrgInfoID);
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
			return (YunEdu.Model.Train_OrgInfos)obj;
		}

		// Token: 0x0600095E RID: 2398 RVA: 0x00027E7C File Offset: 0x00026E7C
		public DataSet GetList(string strWhere)
		{
			return this.dal.GetList(strWhere);
		}

		// Token: 0x0600095F RID: 2399 RVA: 0x00027E9C File Offset: 0x00026E9C
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			return this.dal.GetList(Top, strWhere, filedOrder);
		}

		// Token: 0x06000960 RID: 2400 RVA: 0x00027EBC File Offset: 0x00026EBC
		public List<YunEdu.Model.Train_OrgInfos> GetModelList(string strWhere)
		{
			DataSet list = this.dal.GetList(strWhere);
			return this.DataTableToList(list.Tables[0]);
		}

		// Token: 0x06000961 RID: 2401 RVA: 0x00027EF0 File Offset: 0x00026EF0
		public List<YunEdu.Model.Train_OrgInfos> DataTableToList(DataTable dt)
		{
			List<YunEdu.Model.Train_OrgInfos> list = new List<YunEdu.Model.Train_OrgInfos>();
			int count = dt.Rows.Count;
			if (count > 0)
			{
				for (int i = 0; i < count; i++)
				{
					YunEdu.Model.Train_OrgInfos train_OrgInfos = new YunEdu.Model.Train_OrgInfos();
					if (dt.Rows[i]["OrgInfoID"] != null && dt.Rows[i]["OrgInfoID"].ToString() != "")
					{
						train_OrgInfos.OrgInfoID = new Guid(dt.Rows[i]["OrgInfoID"].ToString());
					}
					if (dt.Rows[i]["OrgID"] != null && dt.Rows[i]["OrgID"].ToString() != "")
					{
						train_OrgInfos.OrgID = new Guid(dt.Rows[i]["OrgID"].ToString());
					}
					if (dt.Rows[i]["ProjectId"] != null && dt.Rows[i]["ProjectId"].ToString() != "")
					{
						train_OrgInfos.ProjectId = new Guid(dt.Rows[i]["ProjectId"].ToString());
					}
					if (dt.Rows[i]["CreateTime"] != null && dt.Rows[i]["CreateTime"].ToString() != "")
					{
						train_OrgInfos.CreateTime = new DateTime?(DateTime.Parse(dt.Rows[i]["CreateTime"].ToString()));
					}
					if (dt.Rows[i]["ParentProjectId"] != null && dt.Rows[i]["ParentProjectId"].ToString() != "")
					{
						train_OrgInfos.ParentProjectId = new Guid(dt.Rows[i]["ParentProjectId"].ToString());
					}
					list.Add(train_OrgInfos);
				}
			}
			return list;
		}

		// Token: 0x06000962 RID: 2402 RVA: 0x00028198 File Offset: 0x00027198
		public DataSet GetAllList()
		{
			return this.GetList("");
		}

		// Token: 0x06000963 RID: 2403 RVA: 0x000281B8 File Offset: 0x000271B8
		public int GetRecordCount(string strWhere)
		{
			return this.dal.GetRecordCount(strWhere);
		}

		// Token: 0x06000964 RID: 2404 RVA: 0x000281D8 File Offset: 0x000271D8
		public DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex)
		{
			return this.dal.GetListByPage(strWhere, orderby, startIndex, endIndex);
		}

		// Token: 0x0400008B RID: 139
		private readonly YunEdu.DAL.Train_OrgInfos dal = new YunEdu.DAL.Train_OrgInfos();
	}
}
