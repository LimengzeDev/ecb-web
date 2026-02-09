using System;
using System.Collections.Generic;
using System.Data;
using YunEdu.Common;
using YunEdu.DAL;
using YunEdu.Model;

namespace YunEdu.BLL
{
	// Token: 0x0200009A RID: 154
	public class User_Cultivates
	{
		// Token: 0x06000A2F RID: 2607 RVA: 0x0002DDE4 File Offset: 0x0002CDE4
		public bool Exists(Guid CultivateID)
		{
			return this.dal.Exists(CultivateID);
		}

		// Token: 0x06000A30 RID: 2608 RVA: 0x0002DE02 File Offset: 0x0002CE02
		public void Add(YunEdu.Model.User_Cultivates model)
		{
			this.dal.Add(model);
		}

		// Token: 0x06000A31 RID: 2609 RVA: 0x0002DE14 File Offset: 0x0002CE14
		public bool Update(YunEdu.Model.User_Cultivates model)
		{
			return this.dal.Update(model);
		}

		// Token: 0x06000A32 RID: 2610 RVA: 0x0002DE34 File Offset: 0x0002CE34
		public bool Delete(Guid CultivateID)
		{
			return this.dal.Delete(CultivateID);
		}

		// Token: 0x06000A33 RID: 2611 RVA: 0x0002DE54 File Offset: 0x0002CE54
		public bool DeleteList(string CultivateIDlist)
		{
			return this.dal.DeleteList(CultivateIDlist);
		}

		// Token: 0x06000A34 RID: 2612 RVA: 0x0002DE74 File Offset: 0x0002CE74
		public YunEdu.Model.User_Cultivates GetModel(Guid CultivateID)
		{
			return this.dal.GetModel(CultivateID);
		}

		// Token: 0x06000A35 RID: 2613 RVA: 0x0002DE94 File Offset: 0x0002CE94
		public YunEdu.Model.User_Cultivates GetModelByCache(Guid CultivateID)
		{
			string cacheKey = "User_CultivatesModel-" + CultivateID;
			object obj = DataCache.GetCache(cacheKey);
			if (obj == null)
			{
				try
				{
					obj = this.dal.GetModel(CultivateID);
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
			return (YunEdu.Model.User_Cultivates)obj;
		}

		// Token: 0x06000A36 RID: 2614 RVA: 0x0002DF30 File Offset: 0x0002CF30
		public DataSet GetList(string strWhere)
		{
			return this.dal.GetList(strWhere);
		}

		// Token: 0x06000A37 RID: 2615 RVA: 0x0002DF50 File Offset: 0x0002CF50
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			return this.dal.GetList(Top, strWhere, filedOrder);
		}

		// Token: 0x06000A38 RID: 2616 RVA: 0x0002DF70 File Offset: 0x0002CF70
		public List<YunEdu.Model.User_Cultivates> GetModelList(string strWhere)
		{
			DataSet list = this.dal.GetList(strWhere);
			return this.DataTableToList(list.Tables[0]);
		}

		// Token: 0x06000A39 RID: 2617 RVA: 0x0002DFA4 File Offset: 0x0002CFA4
		public List<YunEdu.Model.User_Cultivates> DataTableToList(DataTable dt)
		{
			List<YunEdu.Model.User_Cultivates> list = new List<YunEdu.Model.User_Cultivates>();
			int count = dt.Rows.Count;
			if (count > 0)
			{
				for (int i = 0; i < count; i++)
				{
					YunEdu.Model.User_Cultivates user_Cultivates = new YunEdu.Model.User_Cultivates();
					if (dt.Rows[i]["CultivateID"].ToString() != "")
					{
						user_Cultivates.CultivateID = new Guid(dt.Rows[i]["CultivateID"].ToString());
					}
					if (dt.Rows[i]["UserID"].ToString() != "")
					{
						user_Cultivates.UserID = new Guid(dt.Rows[i]["UserID"].ToString());
					}
					user_Cultivates.LevelName = dt.Rows[i]["LevelName"].ToString();
					user_Cultivates.CultivateClasses = dt.Rows[i]["CultivateClasses"].ToString();
					if (dt.Rows[i]["CultivateTime"].ToString() != "")
					{
						user_Cultivates.CultivateTime = DateTime.Parse(dt.Rows[i]["CultivateTime"].ToString());
					}
					if (dt.Rows[i]["ClassHour"].ToString() != "")
					{
						user_Cultivates.ClassHour = int.Parse(dt.Rows[i]["ClassHour"].ToString());
					}
					user_Cultivates.CultivateCollege = dt.Rows[i]["CultivateCollege"].ToString();
					user_Cultivates.Remark = dt.Rows[i]["Remark"].ToString();
					if (dt.Rows[i]["IsDelete"].ToString() != "")
					{
						if (dt.Rows[i]["IsDelete"].ToString() == "1" || dt.Rows[i]["IsDelete"].ToString().ToLower() == "true")
						{
							user_Cultivates.IsDelete = true;
						}
						else
						{
							user_Cultivates.IsDelete = false;
						}
					}
					if (dt.Rows[i]["LastEditBy"].ToString() != "")
					{
						user_Cultivates.LastEditBy = new Guid(dt.Rows[i]["LastEditBy"].ToString());
					}
					if (dt.Rows[i]["LastEditDate"].ToString() != "")
					{
						user_Cultivates.LastEditDate = DateTime.Parse(dt.Rows[i]["LastEditDate"].ToString());
					}
					list.Add(user_Cultivates);
				}
			}
			return list;
		}

		// Token: 0x06000A3A RID: 2618 RVA: 0x0002E33C File Offset: 0x0002D33C
		public DataSet GetAllList()
		{
			return this.GetList("");
		}

		// Token: 0x04000099 RID: 153
		private readonly YunEdu.DAL.User_Cultivates dal = new YunEdu.DAL.User_Cultivates();
	}
}
