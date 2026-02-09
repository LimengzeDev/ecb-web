using System;
using System.Collections.Generic;
using System.Data;
using YunEdu.DALFactory;
using YunEdu.IDAL;
using YunEdu.Model;

namespace YunEdu.BLL
{
	// Token: 0x02000057 RID: 87
	public class OAuth_WebSites
	{
		// Token: 0x060005C7 RID: 1479 RVA: 0x00014F4C File Offset: 0x00013F4C
		public bool Exists(int WebSiteID)
		{
			return this.dal.Exists(WebSiteID);
		}

		// Token: 0x060005C8 RID: 1480 RVA: 0x00014F6C File Offset: 0x00013F6C
		public int Add(OAuth_WebSites model)
		{
			return this.dal.Add(model);
		}

		// Token: 0x060005C9 RID: 1481 RVA: 0x00014F8C File Offset: 0x00013F8C
		public bool Update(OAuth_WebSites model)
		{
			return this.dal.Update(model);
		}

		// Token: 0x060005CA RID: 1482 RVA: 0x00014FAC File Offset: 0x00013FAC
		public bool Delete(int WebSiteID)
		{
			return this.dal.Delete(WebSiteID);
		}

		// Token: 0x060005CB RID: 1483 RVA: 0x00014FCC File Offset: 0x00013FCC
		public bool DeleteList(string WebSiteIDlist)
		{
			return this.dal.DeleteList(WebSiteIDlist);
		}

		// Token: 0x060005CC RID: 1484 RVA: 0x00014FEC File Offset: 0x00013FEC
		public OAuth_WebSites GetModel(int WebSiteID)
		{
			return this.dal.GetModel(WebSiteID);
		}

		// Token: 0x060005CD RID: 1485 RVA: 0x0001500C File Offset: 0x0001400C
		public DataSet GetList(string strWhere)
		{
			return this.dal.GetList(strWhere);
		}

		// Token: 0x060005CE RID: 1486 RVA: 0x0001502C File Offset: 0x0001402C
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			return this.dal.GetList(Top, strWhere, filedOrder);
		}

		// Token: 0x060005CF RID: 1487 RVA: 0x0001504C File Offset: 0x0001404C
		public List<OAuth_WebSites> GetModelList(string strWhere)
		{
			DataSet list = this.dal.GetList(strWhere);
			return this.DataTableToList(list.Tables[0]);
		}

		// Token: 0x060005D0 RID: 1488 RVA: 0x00015080 File Offset: 0x00014080
		public List<OAuth_WebSites> DataTableToList(DataTable dt)
		{
			List<OAuth_WebSites> list = new List<OAuth_WebSites>();
			int count = dt.Rows.Count;
			if (count > 0)
			{
				for (int i = 0; i < count; i++)
				{
					OAuth_WebSites oauth_WebSites = this.dal.DataRowToModel(dt.Rows[i]);
					if (oauth_WebSites != null)
					{
						list.Add(oauth_WebSites);
					}
				}
			}
			return list;
		}

		// Token: 0x060005D1 RID: 1489 RVA: 0x000150F8 File Offset: 0x000140F8
		public DataSet GetAllList()
		{
			return this.GetList("");
		}

		// Token: 0x060005D2 RID: 1490 RVA: 0x00015118 File Offset: 0x00014118
		public int GetRecordCount(string strWhere)
		{
			return this.dal.GetRecordCount(strWhere);
		}

		// Token: 0x060005D3 RID: 1491 RVA: 0x00015138 File Offset: 0x00014138
		public DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex)
		{
			return this.dal.GetListByPage(strWhere, orderby, startIndex, endIndex);
		}

		// Token: 0x060005D4 RID: 1492 RVA: 0x0001515C File Offset: 0x0001415C
		public OAuth_WebSites GetModelByAppKey(string appkey)
		{
			return this.dal.GetModelByAppKey(appkey);
		}

		// Token: 0x060005D5 RID: 1493 RVA: 0x0001517C File Offset: 0x0001417C
		public static bool ValidateAppKey(string appKey, string appSecret, out string returnMsg)
		{
			bool result = false;
			OAuth_WebSites oauth_WebSites = new OAuth_WebSites();
			if (oauth_WebSites.GetRecordCount("AppKey='" + appKey + "'") > 0)
			{
				OAuth_WebSites oauth_WebSites2 = oauth_WebSites.GetModelList("AppKey='" + appKey + "'")[0];
				if (oauth_WebSites2.AppSecret.Equals(appSecret))
				{
					result = true;
					returnMsg = "验证成功";
				}
				else
				{
					returnMsg = "AppSecret错误" + appSecret;
				}
			}
			else
			{
				returnMsg = "不存在该AppKey";
			}
			return result;
		}

		// Token: 0x060005D6 RID: 1494 RVA: 0x00015210 File Offset: 0x00014210
		public OAuth_WebSites GetModelByAppName(string appName)
		{
			return this.dal.GetModelByAppName(appName);
		}

		// Token: 0x04000056 RID: 86
		private readonly IOAuth_WebSites dal = DataAccess.CreateOAuth_WebSites();
	}
}
