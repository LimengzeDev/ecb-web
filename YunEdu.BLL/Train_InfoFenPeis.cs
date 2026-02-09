using System;
using System.Collections.Generic;
using System.Data;
using YunEdu.Common;
using YunEdu.DAL;
using YunEdu.Model;

namespace YunEdu.BLL
{
	// Token: 0x02000089 RID: 137
	public class Train_InfoFenPeis
	{
		// Token: 0x06000921 RID: 2337 RVA: 0x00025B98 File Offset: 0x00024B98
		public int GetMaxId()
		{
			return this.dal.GetMaxId();
		}

		// Token: 0x06000922 RID: 2338 RVA: 0x00025BB8 File Offset: 0x00024BB8
		public bool Exists(int FenPeiId)
		{
			return this.dal.Exists(FenPeiId);
		}

		// Token: 0x06000923 RID: 2339 RVA: 0x00025BD8 File Offset: 0x00024BD8
		public int Add(YunEdu.Model.Train_InfoFenPeis model)
		{
			return this.dal.Add(model);
		}

		// Token: 0x06000924 RID: 2340 RVA: 0x00025BF8 File Offset: 0x00024BF8
		public bool Update(YunEdu.Model.Train_InfoFenPeis model)
		{
			return this.dal.Update(model);
		}

		// Token: 0x06000925 RID: 2341 RVA: 0x00025C18 File Offset: 0x00024C18
		public bool Delete(int FenPeiId)
		{
			return this.dal.Delete(FenPeiId);
		}

		// Token: 0x06000926 RID: 2342 RVA: 0x00025C38 File Offset: 0x00024C38
		public bool DeleteList(string FenPeiIdlist)
		{
			return this.dal.DeleteList(FenPeiIdlist);
		}

		// Token: 0x06000927 RID: 2343 RVA: 0x00025C58 File Offset: 0x00024C58
		public YunEdu.Model.Train_InfoFenPeis GetModelByToUserId(Guid UserId)
		{
			return this.dal.GetModelByToUserId(UserId);
		}

		// Token: 0x06000928 RID: 2344 RVA: 0x00025C78 File Offset: 0x00024C78
		public YunEdu.Model.Train_InfoFenPeis GetModelByToUserIdAndProjectId(Guid ToUserId, Guid ProjectId)
		{
			return this.dal.GetModelByToUserIdAndProjectId(ToUserId, ProjectId);
		}

		// Token: 0x06000929 RID: 2345 RVA: 0x00025C98 File Offset: 0x00024C98
		public YunEdu.Model.Train_InfoFenPeis GetModelByColumnPathAndProjectId(string ColumnPath, Guid ProjectId)
		{
			return this.dal.GetModelByColumnPathAndProjectId(ColumnPath, ProjectId);
		}

		// Token: 0x0600092A RID: 2346 RVA: 0x00025CB8 File Offset: 0x00024CB8
		public YunEdu.Model.Train_InfoFenPeis GetModel(int FenPeiId)
		{
			return this.dal.GetModel(FenPeiId);
		}

		// Token: 0x0600092B RID: 2347 RVA: 0x00025CD8 File Offset: 0x00024CD8
		public YunEdu.Model.Train_InfoFenPeis GetModelByCache(int FenPeiId)
		{
			string cacheKey = "Train_InfoFenPeisModel-" + FenPeiId;
			object obj = DataCache.GetCache(cacheKey);
			if (obj == null)
			{
				try
				{
					obj = this.dal.GetModel(FenPeiId);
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
			return (YunEdu.Model.Train_InfoFenPeis)obj;
		}

		// Token: 0x0600092C RID: 2348 RVA: 0x00025D74 File Offset: 0x00024D74
		public DataSet GetList(string strWhere)
		{
			return this.dal.GetList(strWhere);
		}

		// Token: 0x0600092D RID: 2349 RVA: 0x00025D94 File Offset: 0x00024D94
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			return this.dal.GetList(Top, strWhere, filedOrder);
		}

		// Token: 0x0600092E RID: 2350 RVA: 0x00025DB4 File Offset: 0x00024DB4
		public List<YunEdu.Model.Train_InfoFenPeis> GetModelList(string strWhere)
		{
			DataSet list = this.dal.GetList(strWhere);
			return this.DataTableToList(list.Tables[0]);
		}

		// Token: 0x0600092F RID: 2351 RVA: 0x00025DE8 File Offset: 0x00024DE8
		public List<YunEdu.Model.Train_InfoFenPeis> DataTableToList(DataTable dt)
		{
			List<YunEdu.Model.Train_InfoFenPeis> list = new List<YunEdu.Model.Train_InfoFenPeis>();
			int count = dt.Rows.Count;
			if (count > 0)
			{
				for (int i = 0; i < count; i++)
				{
					YunEdu.Model.Train_InfoFenPeis train_InfoFenPeis = new YunEdu.Model.Train_InfoFenPeis();
					if (dt.Rows[i]["FenPeiId"] != null && dt.Rows[i]["FenPeiId"].ToString() != "")
					{
						train_InfoFenPeis.FenPeiId = int.Parse(dt.Rows[i]["FenPeiId"].ToString());
					}
					if (dt.Rows[i]["ColumnId"] != null && dt.Rows[i]["ColumnId"].ToString() != "")
					{
						train_InfoFenPeis.ColumnId = new int?(int.Parse(dt.Rows[i]["ColumnId"].ToString()));
					}
					if (dt.Rows[i]["ProjectId"] != null && dt.Rows[i]["ProjectId"].ToString() != "")
					{
						train_InfoFenPeis.ProjectId = new Guid(dt.Rows[i]["ProjectId"].ToString());
					}
					if (dt.Rows[i]["FenPeiNum"] != null && dt.Rows[i]["FenPeiNum"].ToString() != "")
					{
						train_InfoFenPeis.FenPeiNum = new int?(int.Parse(dt.Rows[i]["FenPeiNum"].ToString()));
					}
					if (dt.Rows[i]["FenPeiStyle"] != null && dt.Rows[i]["FenPeiStyle"].ToString() != "")
					{
						train_InfoFenPeis.FenPeiStyle = new int?(int.Parse(dt.Rows[i]["FenPeiStyle"].ToString()));
					}
					if (dt.Rows[i]["FenPeiCreateDate"] != null && dt.Rows[i]["FenPeiCreateDate"].ToString() != "")
					{
						train_InfoFenPeis.FenPeiCreateDate = new DateTime?(DateTime.Parse(dt.Rows[i]["FenPeiCreateDate"].ToString()));
					}
					if (dt.Rows[i]["ToUserId"] != null && dt.Rows[i]["ToUserId"].ToString() != "")
					{
						train_InfoFenPeis.ToUserId = new Guid(dt.Rows[i]["ToUserId"].ToString());
					}
					if (dt.Rows[i]["FromUserId"] != null && dt.Rows[i]["FromUserId"].ToString() != "")
					{
						train_InfoFenPeis.FromUserId = new Guid(dt.Rows[i]["FromUserId"].ToString());
					}
					list.Add(train_InfoFenPeis);
				}
			}
			return list;
		}

		// Token: 0x06000930 RID: 2352 RVA: 0x000261F8 File Offset: 0x000251F8
		public DataSet GetAllList()
		{
			return this.GetList("");
		}

		// Token: 0x06000931 RID: 2353 RVA: 0x00026218 File Offset: 0x00025218
		public int GetRecordCount(string strWhere)
		{
			return this.dal.GetRecordCount(strWhere);
		}

		// Token: 0x06000932 RID: 2354 RVA: 0x00026238 File Offset: 0x00025238
		public DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex)
		{
			return this.dal.GetListByPage(strWhere, orderby, startIndex, endIndex);
		}

		// Token: 0x04000088 RID: 136
		private readonly YunEdu.DAL.Train_InfoFenPeis dal = new YunEdu.DAL.Train_InfoFenPeis();
	}
}
