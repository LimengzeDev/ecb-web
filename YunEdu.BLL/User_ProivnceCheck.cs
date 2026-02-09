using System;
using System.Collections.Generic;
using System.Data;
using YunEdu.Common;
using YunEdu.DAL;
using YunEdu.Model;

namespace YunEdu.BLL
{
	// Token: 0x0200009C RID: 156
	public class User_ProivnceCheck
	{
		// Token: 0x06000A49 RID: 2633 RVA: 0x0002E884 File Offset: 0x0002D884
		public bool Exists(int CheckID)
		{
			return this.dal.Exists(CheckID);
		}

		// Token: 0x06000A4A RID: 2634 RVA: 0x0002E8A4 File Offset: 0x0002D8A4
		public int Add(YunEdu.Model.User_ProivnceCheck model)
		{
			return this.dal.Add(model);
		}

		// Token: 0x06000A4B RID: 2635 RVA: 0x0002E8C4 File Offset: 0x0002D8C4
		public bool Update(YunEdu.Model.User_ProivnceCheck model)
		{
			return this.dal.Update(model);
		}

		// Token: 0x06000A4C RID: 2636 RVA: 0x0002E8E4 File Offset: 0x0002D8E4
		public bool Delete(int CheckID)
		{
			return this.dal.Delete(CheckID);
		}

		// Token: 0x06000A4D RID: 2637 RVA: 0x0002E904 File Offset: 0x0002D904
		public bool DeleteList(string CheckIDlist)
		{
			return this.dal.DeleteList(CheckIDlist);
		}

		// Token: 0x06000A4E RID: 2638 RVA: 0x0002E924 File Offset: 0x0002D924
		public bool DeleteAll()
		{
			return this.dal.DeleteAll();
		}

		// Token: 0x06000A4F RID: 2639 RVA: 0x0002E944 File Offset: 0x0002D944
		public YunEdu.Model.User_ProivnceCheck GetModel(int CheckID)
		{
			return this.dal.GetModel(CheckID);
		}

		// Token: 0x06000A50 RID: 2640 RVA: 0x0002E964 File Offset: 0x0002D964
		public YunEdu.Model.User_ProivnceCheck GetModelByCache(int CheckID)
		{
			string cacheKey = "User_ProivnceCheckModel-" + CheckID;
			object obj = DataCache.GetCache(cacheKey);
			if (obj == null)
			{
				try
				{
					obj = this.dal.GetModel(CheckID);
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
			return (YunEdu.Model.User_ProivnceCheck)obj;
		}

		// Token: 0x06000A51 RID: 2641 RVA: 0x0002EA00 File Offset: 0x0002DA00
		public DataSet GetList(string strWhere)
		{
			return this.dal.GetList(strWhere);
		}

		// Token: 0x06000A52 RID: 2642 RVA: 0x0002EA20 File Offset: 0x0002DA20
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			return this.dal.GetList(Top, strWhere, filedOrder);
		}

		// Token: 0x06000A53 RID: 2643 RVA: 0x0002EA40 File Offset: 0x0002DA40
		public List<YunEdu.Model.User_ProivnceCheck> GetModelList(string strWhere)
		{
			DataSet list = this.dal.GetList(strWhere);
			return this.DataTableToList(list.Tables[0]);
		}

		// Token: 0x06000A54 RID: 2644 RVA: 0x0002EA74 File Offset: 0x0002DA74
		public List<YunEdu.Model.User_ProivnceCheck> DataTableToList(DataTable dt)
		{
			List<YunEdu.Model.User_ProivnceCheck> list = new List<YunEdu.Model.User_ProivnceCheck>();
			int count = dt.Rows.Count;
			if (count > 0)
			{
				for (int i = 0; i < count; i++)
				{
					YunEdu.Model.User_ProivnceCheck user_ProivnceCheck = new YunEdu.Model.User_ProivnceCheck();
					if (dt.Rows[i]["CheckID"].ToString() != "")
					{
						user_ProivnceCheck.CheckID = int.Parse(dt.Rows[i]["CheckID"].ToString());
					}
					user_ProivnceCheck.UserName = dt.Rows[i]["UserName"].ToString();
					if (dt.Rows[i]["CreateTime"].ToString() != "")
					{
						user_ProivnceCheck.CreateTime = DateTime.Parse(dt.Rows[i]["CreateTime"].ToString());
					}
					if (dt.Rows[i]["CheckType"].ToString() != "")
					{
						user_ProivnceCheck.CheckType = int.Parse(dt.Rows[i]["CheckType"].ToString());
					}
					if (dt.Rows[i]["CheckLevel"].ToString() != "")
					{
						user_ProivnceCheck.CheckLevel = new int?(int.Parse(dt.Rows[i]["CheckLevel"].ToString()));
					}
					if (dt.Rows[i]["IsOver"].ToString() != "")
					{
						if (dt.Rows[i]["IsOver"].ToString() == "1" || dt.Rows[i]["IsOver"].ToString().ToLower() == "true")
						{
							user_ProivnceCheck.IsOver = true;
						}
						else
						{
							user_ProivnceCheck.IsOver = false;
						}
					}
					list.Add(user_ProivnceCheck);
				}
			}
			return list;
		}

		// Token: 0x06000A55 RID: 2645 RVA: 0x0002ECFC File Offset: 0x0002DCFC
		public DataSet GetAllList()
		{
			return this.GetList("");
		}

		// Token: 0x0400009B RID: 155
		private readonly YunEdu.DAL.User_ProivnceCheck dal = new YunEdu.DAL.User_ProivnceCheck();
	}
}
