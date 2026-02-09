using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Web;
using ECB.API.BLL;
using ECB.API.Common;
using ECB.API.Common.DEncrypt;
using ECB.API.Model;
using Newtonsoft.Json;

namespace ECB.API.Web.api.ecb
{
	// Token: 0x02000076 RID: 118
	public class School
	{
		// Token: 0x060004B2 RID: 1202 RVA: 0x0006DBC0 File Offset: 0x0006BDC0
		public void ProcessRequest(HttpContext context)
		{
			string text = context.Request.QueryString["action"];
			string text2 = text;
			switch (text2)
			{
			case "getSchoolVideo":
				this.getSchoolVideo(context);
				break;
			case "getSchoolInfo":
				this.getSchoolInfo(context);
				break;
			case "getSchoolStar":
				this.getSchoolStar(context);
				break;
			case "getSchoolStarDetail":
				this.getSchoolStarDetail(context);
				break;
			case "getSchoolActivity":
				this.getSchoolActivity(context);
				break;
			case "getSchoolUseHeat":
				this.getSchoolUseHeat(context);
				break;
			case "getSchoolContentRank":
				this.getSchoolContentRank(context);
				break;
			case "getSchoolContentCount":
				this.getSchoolContentCount(context);
				break;
			case "getCountyContentRank":
				this.getCountyContentRank(context);
				break;
			}
		}

		// Token: 0x060004B3 RID: 1203 RVA: 0x0006DD0C File Offset: 0x0006BF0C
		private void getSchoolInfo(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			string text = context.Request.QueryString["columnId"];
			int num;
			if (!string.IsNullOrEmpty(text) && int.TryParse(text, out num))
			{
				this.modelArea = this.bllArea.GetModel(num);
				if (this.modelArea != null)
				{
					actionResult.obj = this.modelArea.AreaName;
				}
				ECB.API.Model.ecb_config model = this.bllConfig.GetModel(num);
				if (model != null)
				{
					actionResult.obj1 = model.SchoolDesc;
					actionResult.obj2 = model.SchoolMotto;
				}
				actionResult.code = true;
			}
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x060004B4 RID: 1204 RVA: 0x0006DDD8 File Offset: 0x0006BFD8
		private void getSchoolVideo(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			string text = context.Request.QueryString["columnId"];
			int num;
			if (!string.IsNullOrEmpty(text) && int.TryParse(text, out num))
			{
				DataTable data = new ECB.API.BLL.ecb_SchoolVideo().GetList(3, "IsTop=1 and len(Path)>0 and ColumnId=" + num, "Sort").Tables[0];
				ECB.API.Model.ecb_config model = new ECB.API.BLL.ecb_config().GetModel(num);
				if (model != null)
				{
					actionResult.obj = model.QiniuDomain;
					actionResult.obj1 = model.VideoType;
				}
				else
				{
					actionResult.obj = "";
				}
				actionResult.data = data;
				actionResult.code = true;
			}
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x060004B5 RID: 1205 RVA: 0x0006DEC0 File Offset: 0x0006C0C0
		private void getSchoolStar(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			string s = context.Request.QueryString["columnId"];
			int pageSize = 3;
			int pageIndex = 1;
			string text = context.Request.QueryString["pageSize"];
			string text2 = context.Request.QueryString["currentPageIndex"];
			if (!string.IsNullOrEmpty(text) && text != "0")
			{
				int.TryParse(text, out pageSize);
			}
			if (!string.IsNullOrEmpty(text2) && text2 != "0")
			{
				int.TryParse(text2, out pageIndex);
			}
			int num;
			if (int.TryParse(s, out num))
			{
				DataTable dataTable = GetRecordByPageOrder.GetList("[ecb_SchoolStars] a LEFT JOIN ecb_SchoolStarsType b ON a.TypeId=b.ID LEFT JOIN aspnet_Membership c ON a.StudentId=c.UserId left JOIN JC_GradeInfos d ON a.GradeId=d.ID left JOIN JC_ClassInfos e ON a.ClassId=e.ID", pageSize, pageIndex, "a.*,b.Name,c.CName,c.Photo,d.GradeName,e.ClassName", "a.ColumnId=" + num, " a.CreateTime DESC ", null).Tables[0];
				if (dataTable.Rows.Count > 0)
				{
					actionResult.data = dataTable;
					actionResult.code = true;
				}
				else
				{
					actionResult.code = false;
					actionResult.msg = "无校园之星数据";
				}
			}
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x060004B6 RID: 1206 RVA: 0x0006E014 File Offset: 0x0006C214
		private void getSchoolStarDetail(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			Guid id;
			if (Guid.TryParse(context.Request.QueryString["id"], out id))
			{
				DataTable detail = this.bllStar.GetDetail(id);
				actionResult.data = detail;
				actionResult.code = true;
			}
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x060004B7 RID: 1207 RVA: 0x0006E07C File Offset: 0x0006C27C
		private void getSchoolActivity(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			string s = context.Request.QueryString["columnId"];
			int num;
			if (int.TryParse(s, out num))
			{
				DataTable dataTable = this.bll_SchoolActivity.GetList(0, "ColumnId=" + num + " AND IsEnable=1", "CreateTime DESC").Tables[0];
				if (dataTable.Rows.Count > 0)
				{
					actionResult.data = dataTable;
					actionResult.code = true;
				}
				else
				{
					actionResult.code = false;
				}
			}
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x060004B8 RID: 1208 RVA: 0x0006E134 File Offset: 0x0006C334
		private void getSchoolUseHeat(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			string s = context.Request.QueryString["columnId"];
			string text = context.Request.QueryString["webUrl"];
			int value;
			if (int.TryParse(s, out value) && !string.IsNullOrEmpty(text))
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
					DataTable dataTable = this.bll_activeschool.getactiveRank("DATEDIFF(month,a.RecordDate,GETDATE())=0  AND a.ColumnId IN (" + text2 + ")").Tables[0];
					if (dataTable.Rows.Count > 0)
					{
						dataTable.Columns.Add("compare");
						foreach (object obj in dataTable.Rows)
						{
							DataRow dataRow = (DataRow)obj;
							DataTable dataTable2 = this.bll_activeschool.getactiveRank("DATEDIFF(month,a.RecordDate,GETDATE())=0 AND Datediff(day,a.RecordDate,GETDATE())>0  AND a.ColumnId IN (" + text2 + ")").Tables[0];
							if (dataTable2.Rows.Count > 0)
							{
								DataRow[] array3 = dataTable2.Select("ColumnId =" + dataRow["ColumnId"].ToString());
								if (array3.Length > 0)
								{
									dataRow["compare"] = int.Parse(dataRow["sort"].ToString()) - int.Parse(array3[0]["sort"].ToString());
								}
							}
						}
						actionResult.data = dataTable;
						actionResult.code = true;
					}
					else
					{
						actionResult.code = false;
					}
				}
			}
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x060004B9 RID: 1209 RVA: 0x0006E438 File Offset: 0x0006C638
		private void getSchoolContentRank(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			string s = context.Request.QueryString["columnId"];
			string text = context.Request.QueryString["webUrl"];
			int value;
			if (int.TryParse(s, out value) && !string.IsNullOrEmpty(text))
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
					DataTable dataTable = this.bll_activeschool.getcontentRank(text2).Tables[0];
					if (dataTable.Rows.Count > 0)
					{
						actionResult.data = dataTable;
						actionResult.code = true;
						DataTable dataTable2 = dataTable.Copy();
						dataTable2.Columns["total"].ColumnName = "y";
						dataTable2.Columns["SchoolName"].ColumnName = "name";
						dataTable2.Columns["ColumnId"].ColumnName = "drilldown";
						actionResult.obj = dataTable2;
					}
					else
					{
						actionResult.code = false;
					}
				}
			}
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x060004BA RID: 1210 RVA: 0x0006E660 File Offset: 0x0006C860
		private void getSchoolContentCount(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			string s = context.Request.QueryString["columnId"];
			string text = context.Request.QueryString["webUrl"];
			int value;
			if (int.TryParse(s, out value) && !string.IsNullOrEmpty(text))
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
					DataTable dataTable = this.bll_activeschool.getschoolcontent(text2).Tables[0];
					if (dataTable.Rows.Count > 0)
					{
						List<School.CollapseEntity> list = new List<School.CollapseEntity>();
						foreach (object obj in dataTable.Rows)
						{
							DataRow dataRow = (DataRow)obj;
							ArrayList arrayList = new ArrayList();
							DataRow[] array3 = dataTable.Select("ColumnId=" + dataRow["ColumnId"].ToString());
							if (array3.Length > 0)
							{
								object[] value2 = new object[]
								{
									"风采",
									int.Parse(array3[0]["风采"].ToString())
								};
								object[] value3 = new object[]
								{
									"荣誉",
									int.Parse(array3[0]["荣誉"].ToString())
								};
								object[] value4 = new object[]
								{
									"作品",
									int.Parse(array3[0]["作品"].ToString())
								};
								object[] value5 = new object[]
								{
									"表扬",
									int.Parse(array3[0]["表扬"].ToString())
								};
								arrayList.Add(value2);
								arrayList.Add(value3);
								arrayList.Add(value4);
								arrayList.Add(value5);
							}
							School.CollapseEntity item = new School.CollapseEntity
							{
								id = int.Parse(dataRow["ColumnId"].ToString()),
								name = dataRow["SchoolName"].ToString(),
								data = arrayList.ToArray()
							};
							list.Add(item);
						}
						actionResult.data = list;
						actionResult.code = true;
					}
					else
					{
						actionResult.code = false;
					}
				}
			}
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x060004BB RID: 1211 RVA: 0x0006EA34 File Offset: 0x0006CC34
		private void getCountyContentRank(HttpContext context)
		{
			string s = context.Request.QueryString["columnId"];
			string text = context.Request.QueryString["webUrl"];
			string text2 = "0";
			int num = 0;
			bool flag = false;
			int value;
			if (int.TryParse(s, out value) && !string.IsNullOrEmpty(text))
			{
				text = text.Replace("http://", "").Replace("https://", "").Replace("/", "");
				string domainName = DESEncrypt.Encrypt(text, "Xue@Yun%66");
				ECB.API.BLL.JC_Config jc_Config = new ECB.API.BLL.JC_Config();
				ECB.API.Model.JC_Config model = jc_Config.GetModel(Convert.ToInt32(value), domainName);
				string text3 = "";
				if (model != null && !string.IsNullOrEmpty(model.SchoolIds))
				{
					string[] array = model.SchoolIds.Split(new char[]
					{
						','
					});
					foreach (string str in array)
					{
						text3 = text3 + "'" + str + "',";
					}
					if (text3 != "")
					{
						text3 = text3.Substring(0, text3.Length - 1);
					}
					DataTable dataTable = this.bll_activeschool.getcontentRank(text3).Tables[0];
					if (dataTable.Rows.Count > 0 && !string.IsNullOrEmpty(dataTable.Compute("SUM(total)", "1=1").ToString()))
					{
						int num2 = Convert.ToInt32(dataTable.Compute("SUM(total)", "1=1"));
						text2 = num2.ToString("###,###");
						if (num2 > 10000)
						{
							text2 = Math.Round(Convert.ToDouble((double)num2 / 10000.0), 2).ToString() + "万";
						}
						if (num2 > 100000)
						{
							text2 = Math.Round(Convert.ToDouble((double)num2 / 10000.0), 1).ToString() + "万";
						}
						if (num2 > 1000000)
						{
							text2 = Math.Round(Convert.ToDouble((double)num2 / 10000.0), 0).ToString() + "万";
						}
						flag = true;
					}
					DataTable dataTable2 = new Interface().GetList(" CEILING(SUM(Score)/COUNT(ColumnPath))  avgFrequency ", "(SELECT SUM(Score) Score,COUNT(ColumnPath) ColumnPath FROM ecb_Active_School WHERE ColumnId IN (" + text3 + ") AND RecordDate<=GETDATE() GROUP BY ColumnPath) ecb_Active_School", "1=1").Tables[0];
					if (dataTable2.Rows.Count > 0 && !string.IsNullOrEmpty(dataTable2.Rows[0]["avgFrequency"].ToString()))
					{
						num = Convert.ToInt32(dataTable2.Rows[0]["avgFrequency"].ToString());
						flag = true;
					}
				}
			}
			string text4 = string.Concat(new object[]
			{
				"{\"CountyContentRank\":\"",
				text2,
				"\",\"avgFrequency\":\"",
				num,
				"\",\"code\":\"",
				flag,
				"\"}"
			});
			context.Response.Write(text4.ToString());
		}

		// Token: 0x0400023C RID: 572
		private ECB.API.BLL.BM_Areas bllArea = new ECB.API.BLL.BM_Areas();

		// Token: 0x0400023D RID: 573
		private ECB.API.Model.BM_Areas modelArea = new ECB.API.Model.BM_Areas();

		// Token: 0x0400023E RID: 574
		private ECB.API.BLL.ecb_config bllConfig = new ECB.API.BLL.ecb_config();

		// Token: 0x0400023F RID: 575
		private ECB.API.BLL.ecb_SchoolStars bllStar = new ECB.API.BLL.ecb_SchoolStars();

		// Token: 0x04000240 RID: 576
		private ECB.API.BLL.ecb_Active_School bll_activeschool = new ECB.API.BLL.ecb_Active_School();

		// Token: 0x04000241 RID: 577
		private ECB.API.BLL.ecb_SchoolActivity bll_SchoolActivity = new ECB.API.BLL.ecb_SchoolActivity();

		// Token: 0x02000077 RID: 119
		private class CollapseEntity
		{
			// Token: 0x170000EB RID: 235
			// (get) Token: 0x060004BD RID: 1213 RVA: 0x0006EE24 File Offset: 0x0006D024
			// (set) Token: 0x060004BE RID: 1214 RVA: 0x0006EE3B File Offset: 0x0006D03B
			public int id { get; set; }

			// Token: 0x170000EC RID: 236
			// (get) Token: 0x060004BF RID: 1215 RVA: 0x0006EE44 File Offset: 0x0006D044
			// (set) Token: 0x060004C0 RID: 1216 RVA: 0x0006EE5B File Offset: 0x0006D05B
			public string name { get; set; }

			// Token: 0x04000242 RID: 578
			public object[] data = new string[0];
		}
	}
}
