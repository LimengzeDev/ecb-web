using System;
using System.Data;
using OA.Common;

namespace OA.SSO
{
	// Token: 0x02000002 RID: 2
	public class AppConnection
	{
		// Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00000250
		public static AppConnection.AppModel GetOauth(string url)
		{
			AppConnection.AppModel appModel = new AppConnection.AppModel();
			string strWhere = "SiteDomain like 'http://" + url + "%'";
			DataSet listByVWOfCommon = GetRecordByPageOrder.GetListByVWOfCommon("OAuth_WebSites", 0, "*", strWhere, "SiteDomain asc");
			if (listByVWOfCommon.Tables[0].Rows.Count > 0)
			{
				try
				{
					DataRow dataRow = listByVWOfCommon.Tables[0].Rows[0];
					DataSet listByVWOfCommon2 = GetRecordByPageOrder.GetListByVWOfCommon("OAuth_Config", 0, "*", "ConfigID='" + dataRow["ConfigID"].ToString() + "'", "ConfigID asc");
					appModel.AppKey = dataRow["AppKey"].ToString();
					appModel.AppSecret = dataRow["AppSecret"].ToString();
					appModel.SiteName = dataRow["SiteName"].ToString();
					appModel.ConfigID = dataRow["ConfigID"].ToString();
					appModel.IsOpenSSO = bool.Parse(listByVWOfCommon2.Tables[0].Rows[0]["IsOpenSSO"].ToString());
					appModel.SSOServicePath = listByVWOfCommon2.Tables[0].Rows[0]["SSOServicePath"].ToString();
					appModel.SSOLoginPath = listByVWOfCommon2.Tables[0].Rows[0]["SSOLoginPath"].ToString();
					appModel.SSOLogoutPath = listByVWOfCommon2.Tables[0].Rows[0]["SSOLogoutPath"].ToString();
				}
				catch (Exception)
				{
					appModel = new AppConnection.AppModel();
				}
			}
			return appModel;
		}

		// Token: 0x02000003 RID: 3
		public class AppModel
		{
			// Token: 0x17000001 RID: 1
			// (get) Token: 0x06000003 RID: 3 RVA: 0x00002240 File Offset: 0x00000440
			// (set) Token: 0x06000004 RID: 4 RVA: 0x00002248 File Offset: 0x00000448
			public string AppKey { get; set; }

			// Token: 0x17000002 RID: 2
			// (get) Token: 0x06000005 RID: 5 RVA: 0x00002251 File Offset: 0x00000451
			// (set) Token: 0x06000006 RID: 6 RVA: 0x00002259 File Offset: 0x00000459
			public string AppSecret { get; set; }

			// Token: 0x17000003 RID: 3
			// (get) Token: 0x06000007 RID: 7 RVA: 0x00002262 File Offset: 0x00000462
			// (set) Token: 0x06000008 RID: 8 RVA: 0x0000226A File Offset: 0x0000046A
			public string SiteName { get; set; }

			// Token: 0x17000004 RID: 4
			// (get) Token: 0x06000009 RID: 9 RVA: 0x00002273 File Offset: 0x00000473
			// (set) Token: 0x0600000A RID: 10 RVA: 0x0000227B File Offset: 0x0000047B
			public string ConfigID { get; set; }

			// Token: 0x17000005 RID: 5
			// (get) Token: 0x0600000B RID: 11 RVA: 0x00002284 File Offset: 0x00000484
			// (set) Token: 0x0600000C RID: 12 RVA: 0x0000228C File Offset: 0x0000048C
			public bool IsOpenSSO { get; set; }

			// Token: 0x17000006 RID: 6
			// (get) Token: 0x0600000D RID: 13 RVA: 0x00002295 File Offset: 0x00000495
			// (set) Token: 0x0600000E RID: 14 RVA: 0x0000229D File Offset: 0x0000049D
			public string SSOServicePath { get; set; }

			// Token: 0x17000007 RID: 7
			// (get) Token: 0x0600000F RID: 15 RVA: 0x000022A6 File Offset: 0x000004A6
			// (set) Token: 0x06000010 RID: 16 RVA: 0x000022AE File Offset: 0x000004AE
			public string SSOLoginPath { get; set; }

			// Token: 0x17000008 RID: 8
			// (get) Token: 0x06000011 RID: 17 RVA: 0x000022B7 File Offset: 0x000004B7
			// (set) Token: 0x06000012 RID: 18 RVA: 0x000022BF File Offset: 0x000004BF
			public string SSOLogoutPath { get; set; }
		}
	}
}
