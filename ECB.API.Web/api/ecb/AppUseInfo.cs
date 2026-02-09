using System;
using System.Collections.Generic;
using System.Data;
using System.Web;
using ECB.API.BLL;
using ECB.API.Common.DEncrypt;
using ECB.API.Model;
using Newtonsoft.Json;

namespace ECB.API.Web.api.ecb
{
	// Token: 0x02000060 RID: 96
	public class AppUseInfo
	{
		// Token: 0x060003F6 RID: 1014 RVA: 0x00051388 File Offset: 0x0004F588
		public void ProcessRequest(HttpContext context)
		{
			string text = context.Request.QueryString["action"];
			string text2 = text;
			if (text2 != null)
			{
				if (text2 == "getAppUseCount")
				{
					this.getAppUseCount(context);
				}
			}
		}

		// Token: 0x060003F7 RID: 1015 RVA: 0x000513CC File Offset: 0x0004F5CC
		private void getAppUseCount(HttpContext context)
		{
			string s = string.Empty;
			string s2 = context.Request.QueryString["columnId"];
			string text = context.Request.QueryString["webUrl"];
			int value;
			if (int.TryParse(s2, out value) && !string.IsNullOrEmpty(text))
			{
				text = text.Replace("http://", "").Replace("https://", "").Replace("/", "");
				string domainName = DESEncrypt.Encrypt(text, "Xue@Yun%66");
				ECB.API.BLL.JC_Config jc_Config = new ECB.API.BLL.JC_Config();
				ECB.API.Model.JC_Config model = jc_Config.GetModel(Convert.ToInt32(value), domainName);
				string text2 = "";
				if (model != null && !string.IsNullOrEmpty(model.SchoolIds))
				{
					string[] array = model.SchoolIds.Split(new char[]
					{
						','
					});
					foreach (string str in array)
					{
						text2 = text2 + "'" + str + "',";
					}
					if (text2 != "")
					{
						text2 = text2.Substring(0, text2.Length - 1);
					}
					DataTable dataTable = this.bllMembership.GetAppUseCount("a.ColumnID IN (" + text2 + ")").Tables[0];
					if (dataTable.Rows.Count > 0)
					{
						int num = 0;
						List<string> list = new List<string>();
						List<int> list2 = new List<int>();
						List<int> list3 = new List<int>();
						List<string> list4 = new List<string>();
						List<string> list5 = new List<string>();
						foreach (object obj in dataTable.Rows)
						{
							DataRow dataRow = (DataRow)obj;
							int num2 = int.Parse(dataRow["useCount"].ToString());
							int num3 = int.Parse(dataRow["parentCount"].ToString());
							int num4 = int.Parse(dataRow["teacherCount"].ToString());
							list.Add(dataRow["AreaName"].ToString());
							list2.Add(num3);
							list3.Add(num4);
							if (num2 != 0)
							{
								list4.Add(Math.Round(Convert.ToDecimal(dataRow["parentCount"].ToString()) * 100m / num2, 2) + "%");
								list5.Add(Math.Round(Convert.ToDecimal(dataRow["teacherCount"].ToString()) * 100m / num2, 2) + "%");
							}
							else
							{
								list4.Add("0%");
								list5.Add("0%");
							}
							num = num + num3 + num4;
						}
						s = string.Concat(new object[]
						{
							"{\"xdata\":",
							JsonConvert.SerializeObject(list),
							",\"ydataParent\":",
							JsonConvert.SerializeObject(list2),
							",\"ydataTeacher\":",
							JsonConvert.SerializeObject(list3),
							",\"parentRate\":",
							JsonConvert.SerializeObject(list4),
							",\"teacherRate\":",
							JsonConvert.SerializeObject(list5),
							",\"total\":\"",
							num,
							"\",\"code\":1}"
						});
					}
					else
					{
						s = "{\"code\":0,\"msg\":\"暂无数据\"}";
					}
				}
				else
				{
					s = "{\"code\":0}";
				}
			}
			context.Response.Write(s);
		}

		// Token: 0x060003F8 RID: 1016 RVA: 0x00051800 File Offset: 0x0004FA00
		public string Substring(string _text)
		{
			string text = _text;
			if (!string.IsNullOrEmpty(text))
			{
				text = text.Substring(0, text.Length - 1);
			}
			return text;
		}

		// Token: 0x040001AA RID: 426
		private ECB.API.Model.BM_Areas modelArea = new ECB.API.Model.BM_Areas();

		// Token: 0x040001AB RID: 427
		private ECB.API.BLL.BM_Areas bllArea = new ECB.API.BLL.BM_Areas();

		// Token: 0x040001AC RID: 428
		private ECB.API.BLL.aspnet_Membership bllMembership = new ECB.API.BLL.aspnet_Membership();
	}
}
