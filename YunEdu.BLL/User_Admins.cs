using System;
using System.Collections.Generic;
using System.Data;
using YunEdu.Common;
using YunEdu.DAL;
using YunEdu.Model;

namespace YunEdu.BLL
{
	// Token: 0x02000099 RID: 153
	public class User_Admins
	{
		// Token: 0x06000A20 RID: 2592 RVA: 0x0002D870 File Offset: 0x0002C870
		public bool Exists(Guid AdminID)
		{
			return this.dal.Exists(AdminID);
		}

		// Token: 0x06000A21 RID: 2593 RVA: 0x0002D88E File Offset: 0x0002C88E
		public void Add(YunEdu.Model.User_Admins model)
		{
			this.dal.Add(model);
		}

		// Token: 0x06000A22 RID: 2594 RVA: 0x0002D8A0 File Offset: 0x0002C8A0
		public bool Update(YunEdu.Model.User_Admins model)
		{
			return this.dal.Update(model);
		}

		// Token: 0x06000A23 RID: 2595 RVA: 0x0002D8C0 File Offset: 0x0002C8C0
		public bool Delete(Guid AdminID)
		{
			return this.dal.Delete(AdminID);
		}

		// Token: 0x06000A24 RID: 2596 RVA: 0x0002D8E0 File Offset: 0x0002C8E0
		public bool DeleteList(string AdminIDlist)
		{
			return this.dal.DeleteList(AdminIDlist);
		}

		// Token: 0x06000A25 RID: 2597 RVA: 0x0002D900 File Offset: 0x0002C900
		public YunEdu.Model.User_Admins GetModel(Guid AdminID)
		{
			return this.dal.GetModel(AdminID);
		}

		// Token: 0x06000A26 RID: 2598 RVA: 0x0002D920 File Offset: 0x0002C920
		public YunEdu.Model.User_Admins GetModelByCache(Guid AdminID)
		{
			string cacheKey = "User_AdminsModel-" + AdminID;
			object obj = DataCache.GetCache(cacheKey);
			if (obj == null)
			{
				try
				{
					obj = this.dal.GetModel(AdminID);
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
			return (YunEdu.Model.User_Admins)obj;
		}

		// Token: 0x06000A27 RID: 2599 RVA: 0x0002D9BC File Offset: 0x0002C9BC
		public DataSet GetList(string strWhere)
		{
			return this.dal.GetList(strWhere);
		}

		// Token: 0x06000A28 RID: 2600 RVA: 0x0002D9DC File Offset: 0x0002C9DC
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			return this.dal.GetList(Top, strWhere, filedOrder);
		}

		// Token: 0x06000A29 RID: 2601 RVA: 0x0002D9FC File Offset: 0x0002C9FC
		public int GetListCount(string strWhere)
		{
			return this.dal.GetListCount(DataSecurity.FilterSqlKeyword(strWhere));
		}

		// Token: 0x06000A2A RID: 2602 RVA: 0x0002DA20 File Offset: 0x0002CA20
		public List<YunEdu.Model.User_Admins> GetModelList(string strWhere)
		{
			DataSet list = this.dal.GetList(strWhere);
			return this.DataTableToList(list.Tables[0]);
		}

		// Token: 0x06000A2B RID: 2603 RVA: 0x0002DA54 File Offset: 0x0002CA54
		public List<YunEdu.Model.User_Admins> DataTableToList(DataTable dt)
		{
			List<YunEdu.Model.User_Admins> list = new List<YunEdu.Model.User_Admins>();
			int count = dt.Rows.Count;
			if (count > 0)
			{
				for (int i = 0; i < count; i++)
				{
					YunEdu.Model.User_Admins user_Admins = new YunEdu.Model.User_Admins();
					if (dt.Rows[i]["AdminID"].ToString() != "")
					{
						user_Admins.AdminID = new Guid(dt.Rows[i]["AdminID"].ToString());
					}
					user_Admins.UserName = dt.Rows[i]["UserName"].ToString();
					user_Admins.TName = dt.Rows[i]["TName"].ToString();
					user_Admins.WorkDepartment = dt.Rows[i]["WorkDepartment"].ToString();
					user_Admins.OfficePhone = dt.Rows[i]["OfficePhone"].ToString();
					user_Admins.MobilePhone = dt.Rows[i]["MobilePhone"].ToString();
					user_Admins.Email = dt.Rows[i]["Email"].ToString();
					user_Admins.Address = dt.Rows[i]["Address"].ToString();
					user_Admins.Postcode = dt.Rows[i]["Postcode"].ToString();
					user_Admins.QQ = dt.Rows[i]["QQ"].ToString();
					if (dt.Rows[i]["IsDelete"].ToString() != "")
					{
						if (dt.Rows[i]["IsDelete"].ToString() == "1" || dt.Rows[i]["IsDelete"].ToString().ToLower() == "true")
						{
							user_Admins.IsDelete = true;
						}
						else
						{
							user_Admins.IsDelete = false;
						}
					}
					if (dt.Rows[i]["LastEditBy"].ToString() != "")
					{
						user_Admins.LastEditBy = new Guid(dt.Rows[i]["LastEditBy"].ToString());
					}
					if (dt.Rows[i]["LastEditDate"].ToString() != "")
					{
						user_Admins.LastEditDate = DateTime.Parse(dt.Rows[i]["LastEditDate"].ToString());
					}
					list.Add(user_Admins);
				}
			}
			return list;
		}

		// Token: 0x06000A2C RID: 2604 RVA: 0x0002DD90 File Offset: 0x0002CD90
		public DataSet GetAllList()
		{
			return this.GetList("");
		}

		// Token: 0x06000A2D RID: 2605 RVA: 0x0002DDB0 File Offset: 0x0002CDB0
		public int GetModelListCount(string where)
		{
			return this.GetModelList(where).Count;
		}

		// Token: 0x04000098 RID: 152
		private readonly YunEdu.DAL.User_Admins dal = new YunEdu.DAL.User_Admins();
	}
}
