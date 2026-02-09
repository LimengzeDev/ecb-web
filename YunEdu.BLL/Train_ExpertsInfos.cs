using System;
using System.Collections.Generic;
using System.Data;
using YunEdu.Common;
using YunEdu.DAL;
using YunEdu.Model;

namespace YunEdu.BLL
{
	// Token: 0x02000088 RID: 136
	public class Train_ExpertsInfos
	{
		// Token: 0x06000913 RID: 2323 RVA: 0x00025768 File Offset: 0x00024768
		public bool Exists(Guid ExpertInfoID)
		{
			return this.dal.Exists(ExpertInfoID);
		}

		// Token: 0x06000914 RID: 2324 RVA: 0x00025786 File Offset: 0x00024786
		public void Add(YunEdu.Model.Train_ExpertsInfos model)
		{
			this.dal.Add(model);
		}

		// Token: 0x06000915 RID: 2325 RVA: 0x00025798 File Offset: 0x00024798
		public bool Update(YunEdu.Model.Train_ExpertsInfos model)
		{
			return this.dal.Update(model);
		}

		// Token: 0x06000916 RID: 2326 RVA: 0x000257B8 File Offset: 0x000247B8
		public bool Delete(Guid ExpertInfoID)
		{
			return this.dal.Delete(ExpertInfoID);
		}

		// Token: 0x06000917 RID: 2327 RVA: 0x000257D8 File Offset: 0x000247D8
		public bool DeleteList(string ExpertInfoIDlist)
		{
			return this.dal.DeleteList(ExpertInfoIDlist);
		}

		// Token: 0x06000918 RID: 2328 RVA: 0x000257F8 File Offset: 0x000247F8
		public YunEdu.Model.Train_ExpertsInfos GetModel(Guid ExpertInfoID)
		{
			return this.dal.GetModel(ExpertInfoID);
		}

		// Token: 0x06000919 RID: 2329 RVA: 0x00025818 File Offset: 0x00024818
		public YunEdu.Model.Train_ExpertsInfos GetModelByCache(Guid ExpertInfoID)
		{
			string cacheKey = "Train_ExpertsInfosModel-" + ExpertInfoID;
			object obj = DataCache.GetCache(cacheKey);
			if (obj == null)
			{
				try
				{
					obj = this.dal.GetModel(ExpertInfoID);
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
			return (YunEdu.Model.Train_ExpertsInfos)obj;
		}

		// Token: 0x0600091A RID: 2330 RVA: 0x000258B4 File Offset: 0x000248B4
		public int GetRecordCount(string strWhere)
		{
			return this.dal.GetRecordCount(strWhere);
		}

		// Token: 0x0600091B RID: 2331 RVA: 0x000258D4 File Offset: 0x000248D4
		public DataSet GetList(string strWhere)
		{
			return this.dal.GetList(strWhere);
		}

		// Token: 0x0600091C RID: 2332 RVA: 0x000258F4 File Offset: 0x000248F4
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			return this.dal.GetList(Top, strWhere, filedOrder);
		}

		// Token: 0x0600091D RID: 2333 RVA: 0x00025914 File Offset: 0x00024914
		public List<YunEdu.Model.Train_ExpertsInfos> GetModelList(string strWhere)
		{
			DataSet list = this.dal.GetList(strWhere);
			return this.DataTableToList(list.Tables[0]);
		}

		// Token: 0x0600091E RID: 2334 RVA: 0x00025948 File Offset: 0x00024948
		public List<YunEdu.Model.Train_ExpertsInfos> DataTableToList(DataTable dt)
		{
			List<YunEdu.Model.Train_ExpertsInfos> list = new List<YunEdu.Model.Train_ExpertsInfos>();
			int count = dt.Rows.Count;
			if (count > 0)
			{
				for (int i = 0; i < count; i++)
				{
					YunEdu.Model.Train_ExpertsInfos train_ExpertsInfos = new YunEdu.Model.Train_ExpertsInfos();
					if (dt.Rows[i]["ExpertInfoID"].ToString() != "")
					{
						train_ExpertsInfos.ExpertInfoID = new Guid(dt.Rows[i]["ExpertInfoID"].ToString());
					}
					if (dt.Rows[i]["ColumnID"].ToString() != "")
					{
						train_ExpertsInfos.ColumnID = int.Parse(dt.Rows[i]["ColumnID"].ToString());
					}
					if (dt.Rows[i]["ExpertID"].ToString() != "")
					{
						train_ExpertsInfos.ExpertID = new Guid(dt.Rows[i]["ExpertID"].ToString());
					}
					if (dt.Rows[i]["ProjectId"].ToString() != "")
					{
						train_ExpertsInfos.ProjectId = new Guid(dt.Rows[i]["ProjectId"].ToString());
					}
					if (dt.Rows[i]["CreateTime"].ToString() != "")
					{
						train_ExpertsInfos.CreateTime = new DateTime?(DateTime.Parse(dt.Rows[i]["CreateTime"].ToString()));
					}
					list.Add(train_ExpertsInfos);
				}
			}
			return list;
		}

		// Token: 0x0600091F RID: 2335 RVA: 0x00025B64 File Offset: 0x00024B64
		public DataSet GetAllList()
		{
			return this.GetList("");
		}

		// Token: 0x04000087 RID: 135
		private readonly YunEdu.DAL.Train_ExpertsInfos dal = new YunEdu.DAL.Train_ExpertsInfos();
	}
}
