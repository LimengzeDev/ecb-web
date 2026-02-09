using System;
using System.Collections.Generic;
using System.Data;
using YunEdu.Common;
using YunEdu.DAL;
using YunEdu.Model;

namespace YunEdu.BLL
{
	// Token: 0x0200008E RID: 142
	public class Train_Sites
	{
		// Token: 0x06000975 RID: 2421 RVA: 0x00028598 File Offset: 0x00027598
		public bool Exists(Guid TrainSiteId)
		{
			return this.dal.Exists(TrainSiteId);
		}

		// Token: 0x06000976 RID: 2422 RVA: 0x000285B8 File Offset: 0x000275B8
		public bool Add(YunEdu.Model.Train_Sites model)
		{
			return this.dal.Add(model);
		}

		// Token: 0x06000977 RID: 2423 RVA: 0x000285D8 File Offset: 0x000275D8
		public bool Update(YunEdu.Model.Train_Sites model)
		{
			return this.dal.Update(model);
		}

		// Token: 0x06000978 RID: 2424 RVA: 0x000285F8 File Offset: 0x000275F8
		public bool Delete(Guid TrainSiteId)
		{
			return this.dal.Delete(TrainSiteId);
		}

		// Token: 0x06000979 RID: 2425 RVA: 0x00028618 File Offset: 0x00027618
		public bool DeleteList(string TrainSiteIdlist)
		{
			return this.dal.DeleteList(TrainSiteIdlist);
		}

		// Token: 0x0600097A RID: 2426 RVA: 0x00028638 File Offset: 0x00027638
		public YunEdu.Model.Train_Sites GetModel(Guid TrainSiteId)
		{
			return this.dal.GetModel(TrainSiteId);
		}

		// Token: 0x0600097B RID: 2427 RVA: 0x00028658 File Offset: 0x00027658
		public YunEdu.Model.Train_Sites GetModelByCache(Guid TrainSiteId)
		{
			string cacheKey = "Train_SitesModel-" + TrainSiteId;
			object obj = DataCache.GetCache(cacheKey);
			if (obj == null)
			{
				try
				{
					obj = this.dal.GetModel(TrainSiteId);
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
			return (YunEdu.Model.Train_Sites)obj;
		}

		// Token: 0x0600097C RID: 2428 RVA: 0x000286F4 File Offset: 0x000276F4
		public DataSet GetList(string strWhere)
		{
			return this.dal.GetList(strWhere);
		}

		// Token: 0x0600097D RID: 2429 RVA: 0x00028714 File Offset: 0x00027714
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			return this.dal.GetList(Top, strWhere, filedOrder);
		}

		// Token: 0x0600097E RID: 2430 RVA: 0x00028734 File Offset: 0x00027734
		public List<YunEdu.Model.Train_Sites> GetModelList(string strWhere)
		{
			DataSet list = this.dal.GetList(strWhere);
			return this.DataTableToList(list.Tables[0]);
		}

		// Token: 0x0600097F RID: 2431 RVA: 0x00028768 File Offset: 0x00027768
		public List<YunEdu.Model.Train_Sites> DataTableToList(DataTable dt)
		{
			List<YunEdu.Model.Train_Sites> list = new List<YunEdu.Model.Train_Sites>();
			int count = dt.Rows.Count;
			if (count > 0)
			{
				for (int i = 0; i < count; i++)
				{
					YunEdu.Model.Train_Sites train_Sites = new YunEdu.Model.Train_Sites();
					if (dt.Rows[i]["TrainSiteId"] != null && dt.Rows[i]["TrainSiteId"].ToString() != "")
					{
						train_Sites.TrainSiteId = new Guid(dt.Rows[i]["TrainSiteId"].ToString());
					}
					if (dt.Rows[i]["ChargeUserId"] != null && dt.Rows[i]["ChargeUserId"].ToString() != "")
					{
						train_Sites.ChargeUserId = new Guid(dt.Rows[i]["ChargeUserId"].ToString());
					}
					if (dt.Rows[i]["SiteTitle"] != null && dt.Rows[i]["SiteTitle"].ToString() != "")
					{
						train_Sites.SiteTitle = dt.Rows[i]["SiteTitle"].ToString();
					}
					if (dt.Rows[i]["SiteUrl"] != null && dt.Rows[i]["SiteUrl"].ToString() != "")
					{
						train_Sites.SiteUrl = dt.Rows[i]["SiteUrl"].ToString();
					}
					if (dt.Rows[i]["ColumnId"] != null && dt.Rows[i]["ColumnId"].ToString() != "")
					{
						train_Sites.ColumnId = new int?(int.Parse(dt.Rows[i]["ColumnId"].ToString()));
					}
					if (dt.Rows[i]["ColumnPath"] != null && dt.Rows[i]["ColumnPath"].ToString() != "")
					{
						train_Sites.ColumnPath = dt.Rows[i]["ColumnPath"].ToString();
					}
					if (dt.Rows[i]["CreateDate"] != null && dt.Rows[i]["CreateDate"].ToString() != "")
					{
						train_Sites.CreateDate = new DateTime?(DateTime.Parse(dt.Rows[i]["CreateDate"].ToString()));
					}
					if (dt.Rows[i]["QualifiedLevel"] != null && dt.Rows[i]["QualifiedLevel"].ToString() != "")
					{
						train_Sites.QualifiedLevel = dt.Rows[i]["QualifiedLevel"].ToString();
					}
					if (dt.Rows[i]["IsTeaching"] != null && dt.Rows[i]["IsOK"].ToString() != "")
					{
						if (dt.Rows[i]["IsTeaching"].ToString() == "1" || dt.Rows[i]["IsTeaching"].ToString().ToLower() == "true")
						{
							train_Sites.IsTeaching = true;
						}
						else
						{
							train_Sites.IsTeaching = false;
						}
					}
					list.Add(train_Sites);
				}
			}
			return list;
		}

		// Token: 0x06000980 RID: 2432 RVA: 0x00028C18 File Offset: 0x00027C18
		public DataSet GetAllList()
		{
			return this.GetList("");
		}

		// Token: 0x06000981 RID: 2433 RVA: 0x00028C38 File Offset: 0x00027C38
		public int GetRecordCount(string strWhere)
		{
			return this.dal.GetRecordCount(strWhere);
		}

		// Token: 0x06000982 RID: 2434 RVA: 0x00028C58 File Offset: 0x00027C58
		public DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex)
		{
			return this.dal.GetListByPage(strWhere, orderby, startIndex, endIndex);
		}

		// Token: 0x0400008D RID: 141
		private readonly YunEdu.DAL.Train_Sites dal = new YunEdu.DAL.Train_Sites();
	}
}
