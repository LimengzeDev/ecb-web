using System;
using System.Data;
using YunEdu.Model;

namespace YunEdu.IDAL
{
	// Token: 0x0200004A RID: 74
	public interface IOAuth_WebSites
	{
		// Token: 0x060003D4 RID: 980
		bool Exists(int WebSiteID);

		// Token: 0x060003D5 RID: 981
		int Add(OAuth_WebSites model);

		// Token: 0x060003D6 RID: 982
		bool Update(OAuth_WebSites model);

		// Token: 0x060003D7 RID: 983
		bool Delete(int WebSiteID);

		// Token: 0x060003D8 RID: 984
		bool DeleteList(string WebSiteIDlist);

		// Token: 0x060003D9 RID: 985
		OAuth_WebSites GetModel(int WebSiteID);

		// Token: 0x060003DA RID: 986
		OAuth_WebSites DataRowToModel(DataRow row);

		// Token: 0x060003DB RID: 987
		DataSet GetList(string strWhere);

		// Token: 0x060003DC RID: 988
		DataSet GetList(int Top, string strWhere, string filedOrder);

		// Token: 0x060003DD RID: 989
		int GetRecordCount(string strWhere);

		// Token: 0x060003DE RID: 990
		DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex);

		// Token: 0x060003DF RID: 991
		OAuth_WebSites GetModelByAppKey(string appkey);

		// Token: 0x060003E0 RID: 992
		OAuth_WebSites GetModelByAppName(string appName);
	}
}
