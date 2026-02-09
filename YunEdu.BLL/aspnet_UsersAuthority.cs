using System;
using System.Collections.Generic;
using System.Data;
using YunEdu.Common;
using YunEdu.DALFactory;
using YunEdu.IDAL;
using YunEdu.Model;

namespace YunEdu.BLL
{
	// Token: 0x0200000B RID: 11
	public class aspnet_UsersAuthority
	{
		// Token: 0x060000A3 RID: 163 RVA: 0x00003C28 File Offset: 0x00002C28
		public bool Exists(Guid UserId)
		{
			return this.dal.Exists(UserId);
		}

		// Token: 0x060000A4 RID: 164 RVA: 0x00003C48 File Offset: 0x00002C48
		public bool Add(aspnet_UsersAuthority model)
		{
			return this.dal.Add(model);
		}

		// Token: 0x060000A5 RID: 165 RVA: 0x00003C68 File Offset: 0x00002C68
		public bool Update(aspnet_UsersAuthority model)
		{
			return this.dal.Update(model);
		}

		// Token: 0x060000A6 RID: 166 RVA: 0x00003C88 File Offset: 0x00002C88
		public bool Delete(Guid UserId)
		{
			return this.dal.Delete(UserId);
		}

		// Token: 0x060000A7 RID: 167 RVA: 0x00003CA8 File Offset: 0x00002CA8
		public bool DeleteList(string UserIdlist)
		{
			return this.dal.DeleteList(PageValidate.SafeLongFilter(UserIdlist, 0L, ','));
		}

		// Token: 0x060000A8 RID: 168 RVA: 0x00003CD0 File Offset: 0x00002CD0
		public aspnet_UsersAuthority GetModel(Guid UserId)
		{
			return this.dal.GetModel(UserId);
		}

		// Token: 0x060000A9 RID: 169 RVA: 0x00003CF0 File Offset: 0x00002CF0
		public aspnet_UsersAuthority GetModelByCache(Guid UserId)
		{
			string cacheKey = "aspnet_UsersAuthorityModel-" + UserId;
			object obj = YunEdu.Common.DataCache.GetCache(cacheKey);
			if (obj == null)
			{
				try
				{
					obj = this.dal.GetModel(UserId);
					if (obj != null)
					{
						int configInt = ConfigHelper.GetConfigInt("ModelCache");
						YunEdu.Common.DataCache.SetCache(cacheKey, obj, DateTime.Now.AddMinutes((double)configInt), TimeSpan.Zero);
					}
				}
				catch
				{
				}
			}
			return (aspnet_UsersAuthority)obj;
		}

		// Token: 0x060000AA RID: 170 RVA: 0x00003D8C File Offset: 0x00002D8C
		public DataSet GetList(string strWhere)
		{
			return this.dal.GetList(strWhere);
		}

		// Token: 0x060000AB RID: 171 RVA: 0x00003DAC File Offset: 0x00002DAC
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			return this.dal.GetList(Top, strWhere, filedOrder);
		}

		// Token: 0x060000AC RID: 172 RVA: 0x00003DCC File Offset: 0x00002DCC
		public List<aspnet_UsersAuthority> GetModelList(string strWhere)
		{
			DataSet list = this.dal.GetList(strWhere);
			return this.DataTableToList(list.Tables[0]);
		}

		// Token: 0x060000AD RID: 173 RVA: 0x00003E00 File Offset: 0x00002E00
		public List<aspnet_UsersAuthority> DataTableToList(DataTable dt)
		{
			List<aspnet_UsersAuthority> list = new List<aspnet_UsersAuthority>();
			int count = dt.Rows.Count;
			if (count > 0)
			{
				for (int i = 0; i < count; i++)
				{
					aspnet_UsersAuthority aspnet_UsersAuthority = this.dal.DataRowToModel(dt.Rows[i]);
					if (aspnet_UsersAuthority != null)
					{
						list.Add(aspnet_UsersAuthority);
					}
				}
			}
			return list;
		}

		// Token: 0x060000AE RID: 174 RVA: 0x00003E78 File Offset: 0x00002E78
		public DataSet GetAllList()
		{
			return this.GetList("");
		}

		// Token: 0x060000AF RID: 175 RVA: 0x00003E98 File Offset: 0x00002E98
		public int GetRecordCount(string strWhere)
		{
			return this.dal.GetRecordCount(strWhere);
		}

		// Token: 0x060000B0 RID: 176 RVA: 0x00003EB8 File Offset: 0x00002EB8
		public DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex)
		{
			return this.dal.GetListByPage(strWhere, orderby, startIndex, endIndex);
		}

		// Token: 0x0400000A RID: 10
		private readonly Iaspnet_UsersAuthority dal = DataAccess.Createaspnet_UsersAuthority();
	}
}
