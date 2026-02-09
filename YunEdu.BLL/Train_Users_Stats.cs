using System;
using System.Collections.Generic;
using System.Data;
using YunEdu.Common;
using YunEdu.DAL;
using YunEdu.Model;

namespace YunEdu.BLL
{
	// Token: 0x02000071 RID: 113
	public class Train_Users_Stats
	{
		// Token: 0x06000776 RID: 1910 RVA: 0x0001AD08 File Offset: 0x00019D08
		public bool Exists(Guid TrainUserStatId)
		{
			return this.dal.Exists(TrainUserStatId);
		}

		// Token: 0x06000777 RID: 1911 RVA: 0x0001AD26 File Offset: 0x00019D26
		public void Add(YunEdu.Model.Train_Users_Stats model)
		{
			this.dal.Add(model);
		}

		// Token: 0x06000778 RID: 1912 RVA: 0x0001AD38 File Offset: 0x00019D38
		public bool Update(YunEdu.Model.Train_Users_Stats model)
		{
			return this.dal.Update(model);
		}

		// Token: 0x06000779 RID: 1913 RVA: 0x0001AD58 File Offset: 0x00019D58
		public bool Delete(Guid TrainUserStatId)
		{
			return this.dal.Delete(TrainUserStatId);
		}

		// Token: 0x0600077A RID: 1914 RVA: 0x0001AD78 File Offset: 0x00019D78
		public bool DeleteList(string TrainUserStatIdlist)
		{
			return this.dal.DeleteList(TrainUserStatIdlist);
		}

		// Token: 0x0600077B RID: 1915 RVA: 0x0001AD98 File Offset: 0x00019D98
		public YunEdu.Model.Train_Users_Stats GetModel(Guid TrainUserStatId)
		{
			return this.dal.GetModel(TrainUserStatId);
		}

		// Token: 0x0600077C RID: 1916 RVA: 0x0001ADB8 File Offset: 0x00019DB8
		public YunEdu.Model.Train_Users_Stats GetModelByCache(Guid TrainUserStatId)
		{
			string cacheKey = "Train_Users_StatsModel-" + TrainUserStatId;
			object obj = DataCache.GetCache(cacheKey);
			if (obj == null)
			{
				try
				{
					obj = this.dal.GetModel(TrainUserStatId);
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
			return (YunEdu.Model.Train_Users_Stats)obj;
		}

		// Token: 0x0600077D RID: 1917 RVA: 0x0001AE54 File Offset: 0x00019E54
		public DataSet GetList(string strWhere)
		{
			return this.dal.GetList(strWhere);
		}

		// Token: 0x0600077E RID: 1918 RVA: 0x0001AE74 File Offset: 0x00019E74
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			return this.dal.GetList(Top, strWhere, filedOrder);
		}

		// Token: 0x0600077F RID: 1919 RVA: 0x0001AE94 File Offset: 0x00019E94
		public List<YunEdu.Model.Train_Users_Stats> GetModelList(string strWhere)
		{
			DataSet list = this.dal.GetList(strWhere);
			return this.DataTableToList(list.Tables[0]);
		}

		// Token: 0x06000780 RID: 1920 RVA: 0x0001AEC8 File Offset: 0x00019EC8
		public List<YunEdu.Model.Train_Users_Stats> DataTableToList(DataTable dt)
		{
			List<YunEdu.Model.Train_Users_Stats> list = new List<YunEdu.Model.Train_Users_Stats>();
			int count = dt.Rows.Count;
			if (count > 0)
			{
				for (int i = 0; i < count; i++)
				{
					YunEdu.Model.Train_Users_Stats train_Users_Stats = new YunEdu.Model.Train_Users_Stats();
					if (dt.Rows[i]["TrainUserStatId"] != null && dt.Rows[i]["TrainUserStatId"].ToString() != "")
					{
						train_Users_Stats.TrainUserStatId = new Guid(dt.Rows[i]["TrainUserStatId"].ToString());
					}
					if (dt.Rows[i]["UserNo"] != null && dt.Rows[i]["UserNo"].ToString() != "")
					{
						train_Users_Stats.UserNo = dt.Rows[i]["UserNo"].ToString();
					}
					if (dt.Rows[i]["UserId"] != null && dt.Rows[i]["UserId"].ToString() != "")
					{
						train_Users_Stats.UserId = new Guid(dt.Rows[i]["UserId"].ToString());
					}
					if (dt.Rows[i]["AreaName"] != null && dt.Rows[i]["AreaName"].ToString() != "")
					{
						train_Users_Stats.AreaName = dt.Rows[i]["AreaName"].ToString();
					}
					if (dt.Rows[i]["TName"] != null && dt.Rows[i]["TName"].ToString() != "")
					{
						train_Users_Stats.TName = dt.Rows[i]["TName"].ToString();
					}
					if (dt.Rows[i]["ColumnId"] != null && dt.Rows[i]["ColumnId"].ToString() != "")
					{
						train_Users_Stats.ColumnId = new int?(int.Parse(dt.Rows[i]["ColumnId"].ToString()));
					}
					if (dt.Rows[i]["ColumnPath"] != null && dt.Rows[i]["ColumnPath"].ToString() != "")
					{
						train_Users_Stats.ColumnPath = dt.Rows[i]["ColumnPath"].ToString();
					}
					if (dt.Rows[i]["StatNum1"] != null && dt.Rows[i]["StatNum1"].ToString() != "")
					{
						train_Users_Stats.StatNum1 = new int?(int.Parse(dt.Rows[i]["StatNum1"].ToString()));
					}
					if (dt.Rows[i]["StatNum2"] != null && dt.Rows[i]["StatNum2"].ToString() != "")
					{
						train_Users_Stats.StatNum2 = new int?(int.Parse(dt.Rows[i]["StatNum2"].ToString()));
					}
					if (dt.Rows[i]["StatNum3"] != null && dt.Rows[i]["StatNum3"].ToString() != "")
					{
						train_Users_Stats.StatNum3 = new int?(int.Parse(dt.Rows[i]["StatNum3"].ToString()));
					}
					if (dt.Rows[i]["StatNum4"] != null && dt.Rows[i]["StatNum4"].ToString() != "")
					{
						train_Users_Stats.StatNum4 = new int?(int.Parse(dt.Rows[i]["StatNum4"].ToString()));
					}
					if (dt.Rows[i]["StatNum5"] != null && dt.Rows[i]["StatNum5"].ToString() != "")
					{
						train_Users_Stats.StatNum5 = new int?(int.Parse(dt.Rows[i]["StatNum5"].ToString()));
					}
					if (dt.Rows[i]["StatNum6"] != null && dt.Rows[i]["StatNum6"].ToString() != "")
					{
						train_Users_Stats.StatNum6 = new int?(int.Parse(dt.Rows[i]["StatNum6"].ToString()));
					}
					if (dt.Rows[i]["StatNum7"] != null && dt.Rows[i]["StatNum7"].ToString() != "")
					{
						train_Users_Stats.StatNum7 = new int?(int.Parse(dt.Rows[i]["StatNum7"].ToString()));
					}
					if (dt.Rows[i]["StatNumSum"] != null && dt.Rows[i]["StatNumSum"].ToString() != "")
					{
						train_Users_Stats.StatNumSum = new int?(int.Parse(dt.Rows[i]["StatNumSum"].ToString()));
					}
					if (dt.Rows[i]["StatYear"] != null && dt.Rows[i]["StatYear"].ToString() != "")
					{
						train_Users_Stats.StatYear = new int?(int.Parse(dt.Rows[i]["StatYear"].ToString()));
					}
					if (dt.Rows[i]["LastUpdateTime"] != null && dt.Rows[i]["LastUpdateTime"].ToString() != "")
					{
						train_Users_Stats.LastUpdateTime = new DateTime?(DateTime.Parse(dt.Rows[i]["LastUpdateTime"].ToString()));
					}
					list.Add(train_Users_Stats);
				}
			}
			return list;
		}

		// Token: 0x06000781 RID: 1921 RVA: 0x0001B6F0 File Offset: 0x0001A6F0
		public DataSet GetAllList()
		{
			return this.GetList("");
		}

		// Token: 0x06000782 RID: 1922 RVA: 0x0001B710 File Offset: 0x0001A710
		public int GetRecordCount(string strWhere)
		{
			return this.dal.GetRecordCount(strWhere);
		}

		// Token: 0x06000783 RID: 1923 RVA: 0x0001B730 File Offset: 0x0001A730
		public DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex)
		{
			return this.dal.GetListByPage(strWhere, orderby, startIndex, endIndex);
		}

		// Token: 0x04000070 RID: 112
		private readonly YunEdu.DAL.Train_Users_Stats dal = new YunEdu.DAL.Train_Users_Stats();
	}
}
