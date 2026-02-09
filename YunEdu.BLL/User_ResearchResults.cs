using System;
using System.Collections.Generic;
using System.Data;
using YunEdu.Common;
using YunEdu.DAL;
using YunEdu.Model;

namespace YunEdu.BLL
{
	// Token: 0x0200009D RID: 157
	public class User_ResearchResults
	{
		// Token: 0x06000A57 RID: 2647 RVA: 0x0002ED30 File Offset: 0x0002DD30
		public bool Exists(Guid ResearchID)
		{
			return this.dal.Exists(ResearchID);
		}

		// Token: 0x06000A58 RID: 2648 RVA: 0x0002ED4E File Offset: 0x0002DD4E
		public void Add(YunEdu.Model.User_ResearchResults model)
		{
			this.dal.Add(model);
		}

		// Token: 0x06000A59 RID: 2649 RVA: 0x0002ED60 File Offset: 0x0002DD60
		public bool Update(YunEdu.Model.User_ResearchResults model)
		{
			return this.dal.Update(model);
		}

		// Token: 0x06000A5A RID: 2650 RVA: 0x0002ED80 File Offset: 0x0002DD80
		public bool Delete(Guid ResearchID)
		{
			return this.dal.Delete(ResearchID);
		}

		// Token: 0x06000A5B RID: 2651 RVA: 0x0002EDA0 File Offset: 0x0002DDA0
		public bool DeleteList(string ResearchIDlist)
		{
			return this.dal.DeleteList(ResearchIDlist);
		}

		// Token: 0x06000A5C RID: 2652 RVA: 0x0002EDC0 File Offset: 0x0002DDC0
		public YunEdu.Model.User_ResearchResults GetModel(Guid ResearchID)
		{
			return this.dal.GetModel(ResearchID);
		}

		// Token: 0x06000A5D RID: 2653 RVA: 0x0002EDE0 File Offset: 0x0002DDE0
		public YunEdu.Model.User_ResearchResults GetModelByCache(Guid ResearchID)
		{
			string cacheKey = "User_ResearchResultsModel-" + ResearchID;
			object obj = DataCache.GetCache(cacheKey);
			if (obj == null)
			{
				try
				{
					obj = this.dal.GetModel(ResearchID);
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
			return (YunEdu.Model.User_ResearchResults)obj;
		}

		// Token: 0x06000A5E RID: 2654 RVA: 0x0002EE7C File Offset: 0x0002DE7C
		public DataSet GetList(string strWhere)
		{
			return this.dal.GetList(strWhere);
		}

		// Token: 0x06000A5F RID: 2655 RVA: 0x0002EE9C File Offset: 0x0002DE9C
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			return this.dal.GetList(Top, strWhere, filedOrder);
		}

		// Token: 0x06000A60 RID: 2656 RVA: 0x0002EEBC File Offset: 0x0002DEBC
		public List<YunEdu.Model.User_ResearchResults> GetModelList(string strWhere)
		{
			DataSet list = this.dal.GetList(strWhere);
			return this.DataTableToList(list.Tables[0]);
		}

		// Token: 0x06000A61 RID: 2657 RVA: 0x0002EEF0 File Offset: 0x0002DEF0
		public List<YunEdu.Model.User_ResearchResults> DataTableToList(DataTable dt)
		{
			List<YunEdu.Model.User_ResearchResults> list = new List<YunEdu.Model.User_ResearchResults>();
			int count = dt.Rows.Count;
			if (count > 0)
			{
				for (int i = 0; i < count; i++)
				{
					YunEdu.Model.User_ResearchResults user_ResearchResults = new YunEdu.Model.User_ResearchResults();
					if (dt.Rows[i]["ResearchID"].ToString() != "")
					{
						user_ResearchResults.ResearchID = new Guid(dt.Rows[i]["ResearchID"].ToString());
					}
					if (dt.Rows[i]["UserID"].ToString() != "")
					{
						user_ResearchResults.UserID = new Guid(dt.Rows[i]["UserID"].ToString());
					}
					if (dt.Rows[i]["Time"].ToString() != "")
					{
						user_ResearchResults.Time = DateTime.Parse(dt.Rows[i]["Time"].ToString());
					}
					user_ResearchResults.Subject = dt.Rows[i]["Subject"].ToString();
					user_ResearchResults.NewspapersORpress = dt.Rows[i]["NewspapersORpress"].ToString();
					if (dt.Rows[i]["Ranking"].ToString() != "")
					{
						user_ResearchResults.Ranking = int.Parse(dt.Rows[i]["Ranking"].ToString());
					}
					if (dt.Rows[i]["IsDelete"].ToString() != "")
					{
						if (dt.Rows[i]["IsDelete"].ToString() == "1" || dt.Rows[i]["IsDelete"].ToString().ToLower() == "true")
						{
							user_ResearchResults.IsDelete = true;
						}
						else
						{
							user_ResearchResults.IsDelete = false;
						}
					}
					if (dt.Rows[i]["LastEditBy"].ToString() != "")
					{
						user_ResearchResults.LastEditBy = new Guid(dt.Rows[i]["LastEditBy"].ToString());
					}
					if (dt.Rows[i]["LastEditDate"].ToString() != "")
					{
						user_ResearchResults.LastEditDate = DateTime.Parse(dt.Rows[i]["LastEditDate"].ToString());
					}
					list.Add(user_ResearchResults);
				}
			}
			return list;
		}

		// Token: 0x06000A62 RID: 2658 RVA: 0x0002F244 File Offset: 0x0002E244
		public DataSet GetAllList()
		{
			return this.GetList("");
		}

		// Token: 0x0400009C RID: 156
		private readonly YunEdu.DAL.User_ResearchResults dal = new YunEdu.DAL.User_ResearchResults();
	}
}
