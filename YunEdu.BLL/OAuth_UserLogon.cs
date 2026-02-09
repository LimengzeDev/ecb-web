using System;
using System.Collections.Generic;
using System.Data;
using YunEdu.DALFactory;
using YunEdu.IDAL;
using YunEdu.Model;

namespace YunEdu.BLL
{
	// Token: 0x02000056 RID: 86
	public class OAuth_UserLogon
	{
		// Token: 0x060005B8 RID: 1464 RVA: 0x00014C3C File Offset: 0x00013C3C
		public bool Exists(int LogonID)
		{
			return this.dal.Exists(LogonID);
		}

		// Token: 0x060005B9 RID: 1465 RVA: 0x00014C5C File Offset: 0x00013C5C
		public int Add(OAuth_UserLogon model)
		{
			return this.dal.Add(model);
		}

		// Token: 0x060005BA RID: 1466 RVA: 0x00014C7C File Offset: 0x00013C7C
		public bool Update(OAuth_UserLogon model)
		{
			return this.dal.Update(model);
		}

		// Token: 0x060005BB RID: 1467 RVA: 0x00014C9C File Offset: 0x00013C9C
		public bool Delete(int LogonID)
		{
			return this.dal.Delete(LogonID);
		}

		// Token: 0x060005BC RID: 1468 RVA: 0x00014CBC File Offset: 0x00013CBC
		public bool DeleteList(string LogonIDlist)
		{
			return this.dal.DeleteList(LogonIDlist);
		}

		// Token: 0x060005BD RID: 1469 RVA: 0x00014CDC File Offset: 0x00013CDC
		public OAuth_UserLogon GetModel(int LogonID)
		{
			return this.dal.GetModel(LogonID);
		}

		// Token: 0x060005BE RID: 1470 RVA: 0x00014CFC File Offset: 0x00013CFC
		public DataSet GetList(string strWhere)
		{
			return this.dal.GetList(strWhere);
		}

		// Token: 0x060005BF RID: 1471 RVA: 0x00014D1C File Offset: 0x00013D1C
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			return this.dal.GetList(Top, strWhere, filedOrder);
		}

		// Token: 0x060005C0 RID: 1472 RVA: 0x00014D3C File Offset: 0x00013D3C
		public List<OAuth_UserLogon> GetModelList(string strWhere)
		{
			DataSet list = this.dal.GetList(strWhere);
			return this.DataTableToList(list.Tables[0]);
		}

		// Token: 0x060005C1 RID: 1473 RVA: 0x00014D70 File Offset: 0x00013D70
		public List<OAuth_UserLogon> DataTableToList(DataTable dt)
		{
			List<OAuth_UserLogon> list = new List<OAuth_UserLogon>();
			int count = dt.Rows.Count;
			if (count > 0)
			{
				for (int i = 0; i < count; i++)
				{
					OAuth_UserLogon oauth_UserLogon = this.dal.DataRowToModel(dt.Rows[i]);
					if (oauth_UserLogon != null)
					{
						list.Add(oauth_UserLogon);
					}
				}
			}
			return list;
		}

		// Token: 0x060005C2 RID: 1474 RVA: 0x00014DE8 File Offset: 0x00013DE8
		public DataSet GetAllList()
		{
			return this.GetList("");
		}

		// Token: 0x060005C3 RID: 1475 RVA: 0x00014E08 File Offset: 0x00013E08
		public int GetRecordCount(string strWhere)
		{
			return this.dal.GetRecordCount(strWhere);
		}

		// Token: 0x060005C4 RID: 1476 RVA: 0x00014E28 File Offset: 0x00013E28
		public DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex)
		{
			return this.dal.GetListByPage(strWhere, orderby, startIndex, endIndex);
		}

		// Token: 0x060005C5 RID: 1477 RVA: 0x00014E4C File Offset: 0x00013E4C
		public static void SetLogon(string ticket, string appKey)
		{
			OAuth_UserLogon oauth_UserLogon = new OAuth_UserLogon();
			if (oauth_UserLogon.GetRecordCount(string.Concat(new string[]
			{
				"Ticket='",
				ticket,
				"' and AppKey='",
				appKey,
				"'"
			})) > 0)
			{
				OAuth_UserLogon oauth_UserLogon2 = oauth_UserLogon.GetModelList(string.Concat(new string[]
				{
					"Ticket='",
					ticket,
					"' and AppKey='",
					appKey,
					"'"
				}))[0];
				oauth_UserLogon2.LastUpdateTime = new DateTime?(DateTime.Now);
				oauth_UserLogon.Update(oauth_UserLogon2);
			}
			else
			{
				oauth_UserLogon.Add(new OAuth_UserLogon
				{
					AppKey = appKey,
					Ticket = ticket,
					LogonTime = new DateTime?(DateTime.Now),
					LastUpdateTime = new DateTime?(DateTime.Now)
				});
			}
		}

		// Token: 0x04000055 RID: 85
		private readonly IOAuth_UserLogon dal = DataAccess.CreateOAuth_UserLogon();
	}
}
