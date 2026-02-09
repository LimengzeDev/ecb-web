using System;
using System.Collections.Generic;
using System.Data;
using System.Web.Http;
using YunEdu.BLL;
using YunEdu.Model;

namespace YunEdu.SSO
{
	// Token: 0x02000003 RID: 3
	public class AreaController : ApiController
	{
		// Token: 0x06000003 RID: 3 RVA: 0x00002094 File Offset: 0x00000294
		public string GetAreaInfo()
		{
			return "获取地区数据";
		}

		// Token: 0x06000004 RID: 4 RVA: 0x000020AC File Offset: 0x000002AC
		[HttpPost]
		public IList<AreaController.AreaModel> GetAreaInfo(AreaController.AreaForm af)
		{
			IList<AreaController.AreaModel> list = new List<AreaController.AreaModel>();
			string text = "(";
			text += af.ColumnPath.Replace("|", ",");
			text += ")";
			string strWhere = string.Concat(new string[]
			{
				"(columnId in ",
				text,
				") or ColumnPath like '%",
				af.ColumnPath,
				"'"
			});
			DataSet list2 = this.bllarea.GetList(strWhere);
			foreach (object obj in list2.Tables[0].Rows)
			{
				DataRow dataRow = (DataRow)obj;
				list.Add(new AreaController.AreaModel
				{
					ColumnID = int.Parse(dataRow["ColumnID"].ToString()),
					AreaID = dataRow["AreaID"].ToString(),
					AreaName = dataRow["AreaName"].ToString(),
					ParentID = int.Parse(dataRow["ParentID"].ToString()),
					ColumnPath = dataRow["ColumnPath"].ToString()
				});
			}
			return list;
		}

		// Token: 0x04000001 RID: 1
		private YunEdu.BLL.BM_Areas bllarea = new YunEdu.BLL.BM_Areas();

		// Token: 0x04000002 RID: 2
		private YunEdu.Model.BM_Areas modelarea = new YunEdu.Model.BM_Areas();

		// Token: 0x02000004 RID: 4
		public class AreaForm
		{
			// Token: 0x17000001 RID: 1
			// (get) Token: 0x06000006 RID: 6 RVA: 0x00002264 File Offset: 0x00000464
			// (set) Token: 0x06000007 RID: 7 RVA: 0x0000227B File Offset: 0x0000047B
			public string ColumnPath { get; set; }
		}

		// Token: 0x02000005 RID: 5
		public class AreaModel
		{
			// Token: 0x17000002 RID: 2
			// (get) Token: 0x06000009 RID: 9 RVA: 0x0000228C File Offset: 0x0000048C
			// (set) Token: 0x0600000A RID: 10 RVA: 0x000022A3 File Offset: 0x000004A3
			public int ColumnID { get; set; }

			// Token: 0x17000003 RID: 3
			// (get) Token: 0x0600000B RID: 11 RVA: 0x000022AC File Offset: 0x000004AC
			// (set) Token: 0x0600000C RID: 12 RVA: 0x000022C3 File Offset: 0x000004C3
			public string AreaID { get; set; }

			// Token: 0x17000004 RID: 4
			// (get) Token: 0x0600000D RID: 13 RVA: 0x000022CC File Offset: 0x000004CC
			// (set) Token: 0x0600000E RID: 14 RVA: 0x000022E3 File Offset: 0x000004E3
			public string AreaName { get; set; }

			// Token: 0x17000005 RID: 5
			// (get) Token: 0x0600000F RID: 15 RVA: 0x000022EC File Offset: 0x000004EC
			// (set) Token: 0x06000010 RID: 16 RVA: 0x00002303 File Offset: 0x00000503
			public int ParentID { get; set; }

			// Token: 0x17000006 RID: 6
			// (get) Token: 0x06000011 RID: 17 RVA: 0x0000230C File Offset: 0x0000050C
			// (set) Token: 0x06000012 RID: 18 RVA: 0x00002323 File Offset: 0x00000523
			public string ColumnPath { get; set; }
		}
	}
}
