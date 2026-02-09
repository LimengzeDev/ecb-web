using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;
using Newtonsoft.Json;
using OA.BLL;
using OA.Model;

namespace OA.Web.oa.Ajax
{
	// Token: 0x020000DA RID: 218
	public class getSchoolChose : IHttpHandler
	{
		// Token: 0x060004FF RID: 1279 RVA: 0x00063204 File Offset: 0x00061404
		public void ProcessRequest(HttpContext context)
		{
			context.Response.ContentType = "application/json";
			string a;
			if (context.Request.QueryString["action"] != null && (a = context.Request.QueryString["action"]) != null)
			{
				if (a == "loadschool")
				{
					this.LoadUser(context);
					return;
				}
				if (a == "search")
				{
					this.Search(context);
					return;
				}
				if (!(a == "CheckSchool"))
				{
					return;
				}
				this.CheckSchool(context);
			}
		}

		// Token: 0x06000500 RID: 1280 RVA: 0x00063290 File Offset: 0x00061490
		private void LoadUser(HttpContext context)
		{
			int columnID = 0;
			if (context.Request.QueryString["id"] != null && int.TryParse(context.Request.QueryString["id"].ToString(), out columnID))
			{
				OA.Model.BM_Areas model = this.bllArea.GetModel(columnID);
				if (model != null)
				{
					DataSet list = this.bllArea.GetList(0, "issub=0 and ParentID=" + model.ColumnID, "AreaName asc");
					StringBuilder stringBuilder = new StringBuilder("{\"Users\":[{");
					int num = 0;
					foreach (object obj in list.Tables[0].Rows)
					{
						DataRow dataRow = (DataRow)obj;
						stringBuilder.Append("\"AreaName\":\"" + dataRow["AreaName"].ToString() + "\",");
						stringBuilder.Append("\"ColumnId\":\"" + dataRow["ColumnId"].ToString() + "\"");
						num++;
						if (list.Tables[0].Rows.Count != num)
						{
							stringBuilder.Append("},{");
						}
					}
					stringBuilder.Append("}]}");
					context.Response.Write(stringBuilder.ToString());
				}
			}
		}

		// Token: 0x06000501 RID: 1281 RVA: 0x0006341C File Offset: 0x0006161C
		private void Search(HttpContext context)
		{
			string str = context.Request.QueryString["id"];
			string text = (context.Request.Form["texts"].Trim() == "全部") ? "" : context.Request.Form["texts"].Trim();
			string text2 = "issub=0 and ParentId=" + str;
			bool flag = Regex.IsMatch(text, "[\\u4e00-\\u9fa5]+$");
			DataSet dataSet;
			if (flag)
			{
				dataSet = this.bllArea.GetList(0, text2 + " and AreaName like '" + text + "%'", "AreaName asc");
			}
			else
			{
				dataSet = this.bllArea.SearchBypinYin(0, text2, text, "ColumnID");
			}
			StringBuilder stringBuilder = new StringBuilder("{\"Users\":[{");
			int num = 0;
			foreach (object obj in dataSet.Tables[0].Rows)
			{
				DataRow dataRow = (DataRow)obj;
				stringBuilder.Append("\"AreaName\":\"" + dataRow["AreaName"].ToString() + "\",");
				stringBuilder.Append("\"ColumnId\":\"" + dataRow["ColumnId"].ToString() + "\"");
				num++;
				if (dataSet.Tables[0].Rows.Count != num)
				{
					stringBuilder.Append("},{");
				}
			}
			stringBuilder.Append("}]}");
			context.Response.Write(stringBuilder.ToString());
		}

		// Token: 0x06000502 RID: 1282 RVA: 0x000635E8 File Offset: 0x000617E8
		private void CheckSchool(HttpContext context)
		{
			string text = context.Request.QueryString["columnIds"];
			getSchoolChose.ReceiverList receiverList = new getSchoolChose.ReceiverList();
			if (!string.IsNullOrEmpty(text))
			{
				string[] array = text.Split(new char[]
				{
					','
				});
				if (array.Length > 0)
				{
					OA.BLL.aspnet_Applications aspnet_Applications = new OA.BLL.aspnet_Applications();
					OA.BLL.aspnet_Users aspnet_Users = new OA.BLL.aspnet_Users();
					string roleName = "oaGonWenReceiver";
					Guid applicationId = aspnet_Applications.GetApplicationId("OA");
					foreach (string s in array)
					{
						int num = 0;
						if (int.TryParse(s, out num))
						{
							OA.Model.BM_Areas model = this.bllArea.GetModel(num);
							if (model != null)
							{
								getSchoolChose.GonWenReceiver gonWenReceiver = new getSchoolChose.GonWenReceiver();
								gonWenReceiver.ColumnId = num;
								gonWenReceiver.AreaName = model.AreaName;
								DataSet list = aspnet_Users.GetList(applicationId, num, roleName);
								if (list != null && list.Tables.Count > 0 && list.Tables[0].Rows.Count > 0)
								{
									foreach (object obj in list.Tables[0].Rows)
									{
										DataRow dataRow = (DataRow)obj;
										gonWenReceiver.UserIds.Add(dataRow["UserId"].ToString());
									}
									receiverList.ValidUsers.Add(gonWenReceiver);
								}
								else
								{
									receiverList.InvalidCount++;
									receiverList.InvalidUsers.Add(gonWenReceiver);
								}
							}
							else
							{
								receiverList.InvalidCount++;
							}
						}
					}
				}
			}
			context.Response.Write(JsonConvert.SerializeObject(receiverList));
		}

		// Token: 0x1700006E RID: 110
		// (get) Token: 0x06000503 RID: 1283 RVA: 0x000637C8 File Offset: 0x000619C8
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x04000A2E RID: 2606
		private OA.BLL.BM_Areas bllArea = new OA.BLL.BM_Areas();

		// Token: 0x020000DB RID: 219
		public class GonWenReceiver
		{
			// Token: 0x1700006F RID: 111
			// (get) Token: 0x06000505 RID: 1285 RVA: 0x000637DE File Offset: 0x000619DE
			// (set) Token: 0x06000506 RID: 1286 RVA: 0x000637E6 File Offset: 0x000619E6
			public int ColumnId { get; set; }

			// Token: 0x17000070 RID: 112
			// (get) Token: 0x06000507 RID: 1287 RVA: 0x000637EF File Offset: 0x000619EF
			// (set) Token: 0x06000508 RID: 1288 RVA: 0x000637F7 File Offset: 0x000619F7
			public string AreaName { get; set; }

			// Token: 0x04000A2F RID: 2607
			public List<string> UserIds = new List<string>();
		}

		// Token: 0x020000DC RID: 220
		public class ReceiverList
		{
			// Token: 0x17000071 RID: 113
			// (get) Token: 0x0600050A RID: 1290 RVA: 0x00063813 File Offset: 0x00061A13
			// (set) Token: 0x0600050B RID: 1291 RVA: 0x0006381B File Offset: 0x00061A1B
			public int InvalidCount { get; set; }

			// Token: 0x04000A32 RID: 2610
			public List<getSchoolChose.GonWenReceiver> InvalidUsers = new List<getSchoolChose.GonWenReceiver>();

			// Token: 0x04000A33 RID: 2611
			public List<getSchoolChose.GonWenReceiver> ValidUsers = new List<getSchoolChose.GonWenReceiver>();
		}
	}
}
