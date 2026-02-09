using System;
using System.Collections.Generic;
using System.Data;
using YunEdu.Common;
using YunEdu.DAL;
using YunEdu.Model;

namespace YunEdu.BLL
{
	// Token: 0x0200009B RID: 155
	public class User_Honors
	{
		// Token: 0x06000A3C RID: 2620 RVA: 0x0002E370 File Offset: 0x0002D370
		public bool Exists(Guid HonorID)
		{
			return this.dal.Exists(HonorID);
		}

		// Token: 0x06000A3D RID: 2621 RVA: 0x0002E38E File Offset: 0x0002D38E
		public void Add(YunEdu.Model.User_Honors model)
		{
			this.dal.Add(model);
		}

		// Token: 0x06000A3E RID: 2622 RVA: 0x0002E3A0 File Offset: 0x0002D3A0
		public bool Update(YunEdu.Model.User_Honors model)
		{
			return this.dal.Update(model);
		}

		// Token: 0x06000A3F RID: 2623 RVA: 0x0002E3C0 File Offset: 0x0002D3C0
		public bool Delete(Guid HonorID)
		{
			return this.dal.Delete(HonorID);
		}

		// Token: 0x06000A40 RID: 2624 RVA: 0x0002E3E0 File Offset: 0x0002D3E0
		public bool DeleteList(string HonorIDlist)
		{
			return this.dal.DeleteList(HonorIDlist);
		}

		// Token: 0x06000A41 RID: 2625 RVA: 0x0002E400 File Offset: 0x0002D400
		public YunEdu.Model.User_Honors GetModel(Guid HonorID)
		{
			return this.dal.GetModel(HonorID);
		}

		// Token: 0x06000A42 RID: 2626 RVA: 0x0002E420 File Offset: 0x0002D420
		public YunEdu.Model.User_Honors GetModelByCache(Guid HonorID)
		{
			string cacheKey = "User_HonorsModel-" + HonorID;
			object obj = DataCache.GetCache(cacheKey);
			if (obj == null)
			{
				try
				{
					obj = this.dal.GetModel(HonorID);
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
			return (YunEdu.Model.User_Honors)obj;
		}

		// Token: 0x06000A43 RID: 2627 RVA: 0x0002E4BC File Offset: 0x0002D4BC
		public DataSet GetList(string strWhere)
		{
			return this.dal.GetList(strWhere);
		}

		// Token: 0x06000A44 RID: 2628 RVA: 0x0002E4DC File Offset: 0x0002D4DC
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			return this.dal.GetList(Top, strWhere, filedOrder);
		}

		// Token: 0x06000A45 RID: 2629 RVA: 0x0002E4FC File Offset: 0x0002D4FC
		public List<YunEdu.Model.User_Honors> GetModelList(string strWhere)
		{
			DataSet list = this.dal.GetList(strWhere);
			return this.DataTableToList(list.Tables[0]);
		}

		// Token: 0x06000A46 RID: 2630 RVA: 0x0002E530 File Offset: 0x0002D530
		public List<YunEdu.Model.User_Honors> DataTableToList(DataTable dt)
		{
			List<YunEdu.Model.User_Honors> list = new List<YunEdu.Model.User_Honors>();
			int count = dt.Rows.Count;
			if (count > 0)
			{
				for (int i = 0; i < count; i++)
				{
					YunEdu.Model.User_Honors user_Honors = new YunEdu.Model.User_Honors();
					if (dt.Rows[i]["HonorID"].ToString() != "")
					{
						user_Honors.HonorID = new Guid(dt.Rows[i]["HonorID"].ToString());
					}
					if (dt.Rows[i]["UserID"].ToString() != "")
					{
						user_Honors.UserID = new Guid(dt.Rows[i]["UserID"].ToString());
					}
					user_Honors.LevelName = dt.Rows[i]["LevelName"].ToString();
					user_Honors.HonorName = dt.Rows[i]["HonorName"].ToString();
					if (dt.Rows[i]["HonorTime"].ToString() != "")
					{
						user_Honors.HonorTime = DateTime.Parse(dt.Rows[i]["HonorTime"].ToString());
					}
					user_Honors.ConferDepartment = dt.Rows[i]["ConferDepartment"].ToString();
					if (dt.Rows[i]["IsDelete"].ToString() != "")
					{
						if (dt.Rows[i]["IsDelete"].ToString() == "1" || dt.Rows[i]["IsDelete"].ToString().ToLower() == "true")
						{
							user_Honors.IsDelete = true;
						}
						else
						{
							user_Honors.IsDelete = false;
						}
					}
					if (dt.Rows[i]["LastEditBy"].ToString() != "")
					{
						user_Honors.LastEditBy = new Guid(dt.Rows[i]["LastEditBy"].ToString());
					}
					if (dt.Rows[i]["LastEditDate"].ToString() != "")
					{
						user_Honors.LastEditDate = DateTime.Parse(dt.Rows[i]["LastEditDate"].ToString());
					}
					list.Add(user_Honors);
				}
			}
			return list;
		}

		// Token: 0x06000A47 RID: 2631 RVA: 0x0002E850 File Offset: 0x0002D850
		public DataSet GetAllList()
		{
			return this.GetList("");
		}

		// Token: 0x0400009A RID: 154
		private readonly YunEdu.DAL.User_Honors dal = new YunEdu.DAL.User_Honors();
	}
}
