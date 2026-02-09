using System;
using System.Collections.Generic;
using System.Data;
using YunEdu.Common;
using YunEdu.DAL;
using YunEdu.Model;

namespace YunEdu.BLL
{
	// Token: 0x0200008F RID: 143
	public class Train_SiteUsers
	{
		// Token: 0x06000984 RID: 2436 RVA: 0x00028C90 File Offset: 0x00027C90
		public bool Exists(Guid SiteUserId)
		{
			return this.dal.Exists(SiteUserId);
		}

		// Token: 0x06000985 RID: 2437 RVA: 0x00028CB0 File Offset: 0x00027CB0
		public bool Add(YunEdu.Model.Train_SiteUsers model)
		{
			return this.dal.Add(model);
		}

		// Token: 0x06000986 RID: 2438 RVA: 0x00028CD0 File Offset: 0x00027CD0
		public bool Update(YunEdu.Model.Train_SiteUsers model)
		{
			return this.dal.Update(model);
		}

		// Token: 0x06000987 RID: 2439 RVA: 0x00028CF0 File Offset: 0x00027CF0
		public bool Delete(Guid SiteUserId)
		{
			return this.dal.Delete(SiteUserId);
		}

		// Token: 0x06000988 RID: 2440 RVA: 0x00028D10 File Offset: 0x00027D10
		public bool DeleteList(string SiteUserIdlist)
		{
			return this.dal.DeleteList(SiteUserIdlist);
		}

		// Token: 0x06000989 RID: 2441 RVA: 0x00028D30 File Offset: 0x00027D30
		public YunEdu.Model.Train_SiteUsers GetModel(Guid SiteUserId)
		{
			return this.dal.GetModel(SiteUserId);
		}

		// Token: 0x0600098A RID: 2442 RVA: 0x00028D50 File Offset: 0x00027D50
		public YunEdu.Model.Train_SiteUsers GetModelByCache(Guid SiteUserId)
		{
			string cacheKey = "Train_SiteUsersModel-" + SiteUserId;
			object obj = DataCache.GetCache(cacheKey);
			if (obj == null)
			{
				try
				{
					obj = this.dal.GetModel(SiteUserId);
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
			return (YunEdu.Model.Train_SiteUsers)obj;
		}

		// Token: 0x0600098B RID: 2443 RVA: 0x00028DEC File Offset: 0x00027DEC
		public DataSet GetList(string strWhere)
		{
			return this.dal.GetList(strWhere);
		}

		// Token: 0x0600098C RID: 2444 RVA: 0x00028E0C File Offset: 0x00027E0C
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			return this.dal.GetList(Top, strWhere, filedOrder);
		}

		// Token: 0x0600098D RID: 2445 RVA: 0x00028E2C File Offset: 0x00027E2C
		public List<YunEdu.Model.Train_SiteUsers> GetModelList(string strWhere)
		{
			DataSet list = this.dal.GetList(strWhere);
			return this.DataTableToList(list.Tables[0]);
		}

		// Token: 0x0600098E RID: 2446 RVA: 0x00028E60 File Offset: 0x00027E60
		public List<YunEdu.Model.Train_SiteUsers> DataTableToList(DataTable dt)
		{
			List<YunEdu.Model.Train_SiteUsers> list = new List<YunEdu.Model.Train_SiteUsers>();
			int count = dt.Rows.Count;
			if (count > 0)
			{
				for (int i = 0; i < count; i++)
				{
					YunEdu.Model.Train_SiteUsers train_SiteUsers = new YunEdu.Model.Train_SiteUsers();
					if (dt.Rows[i]["SiteUserId"] != null && dt.Rows[i]["SiteUserId"].ToString() != "")
					{
						train_SiteUsers.SiteUserId = new Guid(dt.Rows[i]["SiteUserId"].ToString());
					}
					if (dt.Rows[i]["TeacherId"] != null && dt.Rows[i]["TeacherId"].ToString() != "")
					{
						train_SiteUsers.TeacherId = new Guid(dt.Rows[i]["TeacherId"].ToString());
					}
					if (dt.Rows[i]["SiteId"] != null && dt.Rows[i]["SiteId"].ToString() != "")
					{
						train_SiteUsers.SiteId = new Guid(dt.Rows[i]["SiteId"].ToString());
					}
					if (dt.Rows[i]["JoinStyle"] != null && dt.Rows[i]["JoinStyle"].ToString() != "")
					{
						train_SiteUsers.JoinStyle = new int?(int.Parse(dt.Rows[i]["JoinStyle"].ToString()));
					}
					if (dt.Rows[i]["Achievement"] != null && dt.Rows[i]["Achievement"].ToString() != "")
					{
						train_SiteUsers.Achievement = dt.Rows[i]["Achievement"].ToString();
					}
					if (dt.Rows[i]["PostDate"] != null && dt.Rows[i]["PostDate"].ToString() != "")
					{
						train_SiteUsers.PostDate = new DateTime?(DateTime.Parse(dt.Rows[i]["PostDate"].ToString()));
					}
					if (dt.Rows[i]["StudyDate"] != null && dt.Rows[i]["StudyDate"].ToString() != "")
					{
						train_SiteUsers.StudyDate = new DateTime?(DateTime.Parse(dt.Rows[i]["StudyDate"].ToString()));
					}
					if (dt.Rows[i]["DocPath"] != null && dt.Rows[i]["DocPath"].ToString() != "")
					{
						train_SiteUsers.DocPath = dt.Rows[i]["DocPath"].ToString();
					}
					if (dt.Rows[i]["IsOK"] != null && dt.Rows[i]["IsOK"].ToString() != "")
					{
						train_SiteUsers.IsOK = new bool?(bool.Parse(dt.Rows[i]["IsOK"].ToString()));
					}
					if (dt.Rows[i]["IsCheck"] != null && dt.Rows[i]["IsCheck"].ToString() != "")
					{
						if (dt.Rows[i]["IsCheck"].ToString() == "1" || dt.Rows[i]["IsCheck"].ToString().ToLower() == "true")
						{
							train_SiteUsers.IsCheck = new bool?(true);
						}
						else
						{
							train_SiteUsers.IsCheck = new bool?(false);
						}
					}
					if (dt.Rows[i]["CheckUserId"] != null && dt.Rows[i]["CheckUserId"].ToString() != "")
					{
						train_SiteUsers.CheckUserId = new Guid(dt.Rows[i]["CheckUserId"].ToString());
					}
					if (dt.Rows[i]["CheckDate"] != null && dt.Rows[i]["CheckDate"].ToString() != "")
					{
						train_SiteUsers.CheckDate = new DateTime?(DateTime.Parse(dt.Rows[i]["CheckDate"].ToString()));
					}
					list.Add(train_SiteUsers);
				}
			}
			return list;
		}

		// Token: 0x0600098F RID: 2447 RVA: 0x00029490 File Offset: 0x00028490
		public DataSet GetAllList()
		{
			return this.GetList("");
		}

		// Token: 0x06000990 RID: 2448 RVA: 0x000294B0 File Offset: 0x000284B0
		public int GetRecordCount(string strWhere)
		{
			return this.dal.GetRecordCount(strWhere);
		}

		// Token: 0x06000991 RID: 2449 RVA: 0x000294D0 File Offset: 0x000284D0
		public DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex)
		{
			return this.dal.GetListByPage(strWhere, orderby, startIndex, endIndex);
		}

		// Token: 0x0400008E RID: 142
		private readonly YunEdu.DAL.Train_SiteUsers dal = new YunEdu.DAL.Train_SiteUsers();
	}
}
