using System;
using System.Collections.Generic;
using System.Data;
using YunEdu.Common;
using YunEdu.DAL;
using YunEdu.Model;

namespace YunEdu.BLL
{
	// Token: 0x02000073 RID: 115
	public class Other_Users
	{
		// Token: 0x0600079B RID: 1947 RVA: 0x0001BF3C File Offset: 0x0001AF3C
		public bool Exists(Guid UserID)
		{
			return this.dal.Exists(UserID);
		}

		// Token: 0x0600079C RID: 1948 RVA: 0x0001BF5A File Offset: 0x0001AF5A
		public void Add(YunEdu.Model.Other_Users model)
		{
			this.dal.Add(model);
		}

		// Token: 0x0600079D RID: 1949 RVA: 0x0001BF6C File Offset: 0x0001AF6C
		public bool Update(YunEdu.Model.Other_Users model)
		{
			return this.dal.Update(model);
		}

		// Token: 0x0600079E RID: 1950 RVA: 0x0001BF8C File Offset: 0x0001AF8C
		public bool Delete(Guid UserID)
		{
			return this.dal.Delete(UserID);
		}

		// Token: 0x0600079F RID: 1951 RVA: 0x0001BFAC File Offset: 0x0001AFAC
		public bool DeleteList(string UserIDlist)
		{
			return this.dal.DeleteList(UserIDlist);
		}

		// Token: 0x060007A0 RID: 1952 RVA: 0x0001BFCC File Offset: 0x0001AFCC
		public YunEdu.Model.Other_Users GetModel(Guid UserID)
		{
			return this.dal.GetModel(UserID);
		}

		// Token: 0x060007A1 RID: 1953 RVA: 0x0001BFEC File Offset: 0x0001AFEC
		public YunEdu.Model.Other_Users GetModelByCache(Guid UserID)
		{
			string cacheKey = "Other_UsersModel-" + UserID;
			object obj = DataCache.GetCache(cacheKey);
			if (obj == null)
			{
				try
				{
					obj = this.dal.GetModel(UserID);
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
			return (YunEdu.Model.Other_Users)obj;
		}

		// Token: 0x060007A2 RID: 1954 RVA: 0x0001C088 File Offset: 0x0001B088
		public DataSet GetList(string strWhere)
		{
			return this.dal.GetList(strWhere);
		}

		// Token: 0x060007A3 RID: 1955 RVA: 0x0001C0A8 File Offset: 0x0001B0A8
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			return this.dal.GetList(Top, strWhere, filedOrder);
		}

		// Token: 0x060007A4 RID: 1956 RVA: 0x0001C0C8 File Offset: 0x0001B0C8
		public List<YunEdu.Model.Other_Users> GetModelList(string strWhere)
		{
			DataSet list = this.dal.GetList(strWhere);
			return this.DataTableToList(list.Tables[0]);
		}

		// Token: 0x060007A5 RID: 1957 RVA: 0x0001C0FC File Offset: 0x0001B0FC
		public List<YunEdu.Model.Other_Users> DataTableToList(DataTable dt)
		{
			List<YunEdu.Model.Other_Users> list = new List<YunEdu.Model.Other_Users>();
			int count = dt.Rows.Count;
			if (count > 0)
			{
				for (int i = 0; i < count; i++)
				{
					YunEdu.Model.Other_Users other_Users = new YunEdu.Model.Other_Users();
					if (dt.Rows[i]["UserID"].ToString() != "")
					{
						other_Users.UserID = new Guid(dt.Rows[i]["UserID"].ToString());
					}
					other_Users.UserNo = dt.Rows[i]["UserNo"].ToString();
					other_Users.UserName = dt.Rows[i]["UserName"].ToString();
					other_Users.UserPwd = dt.Rows[i]["UserPwd"].ToString();
					other_Users.ColumnParh = dt.Rows[i]["ColumnParh"].ToString();
					if (dt.Rows[i]["ColumnDepth"].ToString() != "")
					{
						other_Users.ColumnDepth = new int?(int.Parse(dt.Rows[i]["ColumnDepth"].ToString()));
					}
					list.Add(other_Users);
				}
			}
			return list;
		}

		// Token: 0x060007A6 RID: 1958 RVA: 0x0001C298 File Offset: 0x0001B298
		public DataSet GetAllList()
		{
			return this.GetList("");
		}

		// Token: 0x04000072 RID: 114
		private readonly YunEdu.DAL.Other_Users dal = new YunEdu.DAL.Other_Users();
	}
}
