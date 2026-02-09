using System;
using System.Collections.Generic;
using System.Data;
using YunEdu.Common;
using YunEdu.DALFactory;
using YunEdu.IDAL;
using YunEdu.Model;

namespace YunEdu.BLL
{
	// Token: 0x02000051 RID: 81
	public class JK_UserAuthority
	{
		// Token: 0x06000565 RID: 1381 RVA: 0x00013BC4 File Offset: 0x00012BC4
		public bool Exists(Guid UserId, Guid JK_ID)
		{
			return this.dal.Exists(UserId, JK_ID);
		}

		// Token: 0x06000566 RID: 1382 RVA: 0x00013BE4 File Offset: 0x00012BE4
		public bool Add(JK_UserAuthority model)
		{
			return this.dal.Add(model);
		}

		// Token: 0x06000567 RID: 1383 RVA: 0x00013C04 File Offset: 0x00012C04
		public bool Update(JK_UserAuthority model)
		{
			return this.dal.Update(model);
		}

		// Token: 0x06000568 RID: 1384 RVA: 0x00013C24 File Offset: 0x00012C24
		public bool Delete(Guid UserId, Guid JK_ID)
		{
			return this.dal.Delete(UserId, JK_ID);
		}

		// Token: 0x06000569 RID: 1385 RVA: 0x00013C44 File Offset: 0x00012C44
		public JK_UserAuthority GetModel(Guid UserId, Guid JK_ID)
		{
			return this.dal.GetModel(UserId, JK_ID);
		}

		// Token: 0x0600056A RID: 1386 RVA: 0x00013C64 File Offset: 0x00012C64
		public JK_UserAuthority GetModelByCache(Guid UserId, Guid JK_ID)
		{
			string cacheKey = "JK_UserAuthorityModel-" + UserId + JK_ID;
			object obj = YunEdu.Common.DataCache.GetCache(cacheKey);
			if (obj == null)
			{
				try
				{
					obj = this.dal.GetModel(UserId, JK_ID);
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
			return (JK_UserAuthority)obj;
		}

		// Token: 0x0600056B RID: 1387 RVA: 0x00013D08 File Offset: 0x00012D08
		public DataSet GetList(string strWhere)
		{
			return this.dal.GetList(strWhere);
		}

		// Token: 0x0600056C RID: 1388 RVA: 0x00013D28 File Offset: 0x00012D28
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			return this.dal.GetList(Top, strWhere, filedOrder);
		}

		// Token: 0x0600056D RID: 1389 RVA: 0x00013D48 File Offset: 0x00012D48
		public List<JK_UserAuthority> GetModelList(string strWhere)
		{
			DataSet list = this.dal.GetList(strWhere);
			return this.DataTableToList(list.Tables[0]);
		}

		// Token: 0x0600056E RID: 1390 RVA: 0x00013D7C File Offset: 0x00012D7C
		public List<JK_UserAuthority> DataTableToList(DataTable dt)
		{
			List<JK_UserAuthority> list = new List<JK_UserAuthority>();
			int count = dt.Rows.Count;
			if (count > 0)
			{
				for (int i = 0; i < count; i++)
				{
					JK_UserAuthority jk_UserAuthority = this.dal.DataRowToModel(dt.Rows[i]);
					if (jk_UserAuthority != null)
					{
						list.Add(jk_UserAuthority);
					}
				}
			}
			return list;
		}

		// Token: 0x0600056F RID: 1391 RVA: 0x00013DF4 File Offset: 0x00012DF4
		public DataSet GetAllList()
		{
			return this.GetList("");
		}

		// Token: 0x06000570 RID: 1392 RVA: 0x00013E14 File Offset: 0x00012E14
		public int GetRecordCount(string strWhere)
		{
			return this.dal.GetRecordCount(strWhere);
		}

		// Token: 0x06000571 RID: 1393 RVA: 0x00013E34 File Offset: 0x00012E34
		public DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex)
		{
			return this.dal.GetListByPage(strWhere, orderby, startIndex, endIndex);
		}

		// Token: 0x04000050 RID: 80
		private readonly IJK_UserAuthority dal = DataAccess.CreateJK_UserAuthority();
	}
}
