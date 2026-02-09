using System;
using System.Collections.Generic;
using System.Data;
using System.Web;
using ECB.PC.BLL;
using Newtonsoft.Json;
using YunEdu.Authority;
using YunEdu.BLL;

namespace ECB.PC.Web.ECB.PC.ajax
{
	// Token: 0x020000A5 RID: 165
	public class ecb_praise : IHttpHandler
	{
		// Token: 0x0600045F RID: 1119 RVA: 0x0005F5FC File Offset: 0x0005D7FC
		public void ProcessRequest(HttpContext context)
		{
			string text = context.Request["type"];
			string a = text;
			if (a == "GetChart")
			{
				this.GetChart(context);
			}
		}

		// Token: 0x06000460 RID: 1120 RVA: 0x0005F638 File Offset: 0x0005D838
		private void GetChart(HttpContext context)
		{
			try
			{
				ecb_praise.ActionResult actionResult = new ecb_praise.ActionResult();
				List<int> list = new List<int>();
				List<int> list2 = new List<int>();
				List<string> list3 = new List<string>();
				List<double> list4 = new List<double>();
				DataTable dataTable = null;
				string text = string.Empty;
				Guid empty = Guid.Empty;
				string value = context.Request.Form["beginTime"];
				string value2 = context.Request.Form["endTime"];
				DataTable dataTable2 = new JC_TermInfos().GetCurrentTerm(this._ac.modelAreaUser.ColumnID.ToString()).Tables[0];
				bool flag = dataTable2.Rows.Count > 0;
				if (flag)
				{
					string str = " 1=1 and TermID='";
					object obj = dataTable2.Rows[0]["Id"];
					text = str + ((obj != null) ? obj.ToString() : null) + "'";
					string text2 = "";
					bool flag2 = !string.IsNullOrEmpty(value);
					if (flag2)
					{
						text2 = text2 + " and CreateTime>='" + Convert.ToDateTime(value).ToString("yyyy-MM-dd 00:00") + "'";
					}
					bool flag3 = !string.IsNullOrEmpty(value2);
					if (flag3)
					{
						text2 = text2 + " and CreateTime<='" + Convert.ToDateTime(value2).ToString("yyyy-MM-dd 23:59") + "'";
					}
					bool flag4 = context.Request.Form["gradeId"] == "0";
					if (flag4)
					{
						text = text + " and SchoolColumnId='" + this._ac.modelAreaUser.ColumnID.ToString() + "'";
						dataTable = this.bllPraise.GetGradePraiseC(text2, text).Tables[0];
					}
					else
					{
						bool flag5 = Guid.TryParse(context.Request.Form["gradeId"], out empty);
						if (flag5)
						{
							string[] array = new string[6];
							array[0] = text;
							array[1] = " and a.SchoolId='";
							array[2] = this._ac.modelAreaUser.ColumnID.ToString();
							array[3] = "' and a.GradeId='";
							int num = 4;
							Guid guid = empty;
							array[num] = guid.ToString();
							array[5] = "'";
							text = string.Concat(array);
							dataTable = this.bllPraise.GetClassPraiseC(text2, text, empty).Tables[0];
						}
					}
					foreach (object obj2 in dataTable.Rows)
					{
						DataRow dataRow = (DataRow)obj2;
						list3.Add(dataRow["name"].ToString());
						list.Add(int.Parse(dataRow["stuNum"].ToString()));
						list2.Add(int.Parse(dataRow["praiseNum"].ToString()));
						list4.Add(Convert.ToDouble(dataRow["pers"].ToString()));
					}
				}
				actionResult.Name = list3;
				actionResult.PraiseNum = list2;
				actionResult.StuNum = list;
				actionResult.PraisePer = list4;
				context.Response.Write(JsonConvert.SerializeObject(actionResult));
			}
			catch (Exception ex)
			{
				context.Response.Write(ex.Message);
			}
			context.Response.End();
		}

		// Token: 0x17000009 RID: 9
		// (get) Token: 0x06000461 RID: 1121 RVA: 0x0005F9F8 File Offset: 0x0005DBF8
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x04000954 RID: 2388
		private ecb_Praise bllPraise = new ecb_Praise();

		// Token: 0x04000955 RID: 2389
		private AdminCommonJC _ac = new AdminCommonJC();

		// Token: 0x020000C3 RID: 195
		public class ActionResult
		{
			// Token: 0x17000015 RID: 21
			// (get) Token: 0x060005AC RID: 1452 RVA: 0x0009007E File Offset: 0x0008E27E
			// (set) Token: 0x060005AD RID: 1453 RVA: 0x00090086 File Offset: 0x0008E286
			public object Name { get; set; }

			// Token: 0x17000016 RID: 22
			// (get) Token: 0x060005AE RID: 1454 RVA: 0x0009008F File Offset: 0x0008E28F
			// (set) Token: 0x060005AF RID: 1455 RVA: 0x00090097 File Offset: 0x0008E297
			public object StuNum { get; set; }

			// Token: 0x17000017 RID: 23
			// (get) Token: 0x060005B0 RID: 1456 RVA: 0x000900A0 File Offset: 0x0008E2A0
			// (set) Token: 0x060005B1 RID: 1457 RVA: 0x000900A8 File Offset: 0x0008E2A8
			public object PraiseNum { get; set; }

			// Token: 0x17000018 RID: 24
			// (get) Token: 0x060005B2 RID: 1458 RVA: 0x000900B1 File Offset: 0x0008E2B1
			// (set) Token: 0x060005B3 RID: 1459 RVA: 0x000900B9 File Offset: 0x0008E2B9
			public object PraisePer { get; set; }
		}
	}
}
