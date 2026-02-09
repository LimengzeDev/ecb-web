using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Web.UI.HtmlControls;
using Newtonsoft.Json;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace YunEdu.Web.Admin.jc_infos
{
	// Token: 0x020000D1 RID: 209
	public class Area_Choose : AdminCommon
	{
		// Token: 0x060005BC RID: 1468 RVA: 0x0007F570 File Offset: 0x0007D770
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.IsPostBack)
			{
				if (base.Request.QueryString["ajax"] == "1")
				{
					string a;
					if ((a = base.Request.QueryString["action"]) != null)
					{
						if (a == "loadschool")
						{
							this.LoadUser();
							return;
						}
						if (!(a == "search"))
						{
							return;
						}
						this.Search();
					}
					return;
				}
				if (base.Request.QueryString["ajax"] == "ScoreAnalyse" && !string.IsNullOrEmpty(base.Request.QueryString["testid"]))
				{
					this.LoadSchool();
				}
			}
		}

		// Token: 0x060005BD RID: 1469 RVA: 0x0007F630 File Offset: 0x0007D830
		private void LoadUser()
		{
			string text = base.Request.QueryString["id"];
			string[] array = base.Request.QueryString["exclude"].Split(new char[]
			{
				','
			}, StringSplitOptions.RemoveEmptyEntries);
			if (!string.IsNullOrEmpty(text))
			{
				YunEdu.Model.BM_Areas model = this.bllArea.GetModel(int.Parse(text));
				string text2 = "issub=0 and isSchool=1 and ColumnPath like '" + model.ColumnPath + "|%'";
				List<int> list = new List<int>();
				if (array != null && array.Length > 0)
				{
					foreach (string s in array)
					{
						int item = 0;
						if (int.TryParse(s, out item))
						{
							list.Add(item);
						}
					}
					if (list.Count<int>() > 0)
					{
						text2 = text2 + " and ColumnId not in (" + string.Join<int>(",", list) + ")";
					}
				}
				DataSet list2 = this.bllArea.GetList(0, text2, "AreaName asc");
				StringBuilder stringBuilder = new StringBuilder("{\"Users\":[{");
				int num = 0;
				foreach (object obj in list2.Tables[0].Rows)
				{
					DataRow dataRow = (DataRow)obj;
					stringBuilder.Append("\"AreaName\":\"" + dataRow["AreaName"].ToString() + "\",");
					stringBuilder.Append("\"ColumnId\":\"" + dataRow["ColumnId"].ToString() + "\",");
					stringBuilder.Append("\"GroupId\":\"" + ((dataRow["GroupId"] == null) ? "" : dataRow["GroupId"].ToString()) + "\"");
					num++;
					if (list2.Tables[0].Rows.Count != num)
					{
						stringBuilder.Append("},{");
					}
				}
				stringBuilder.Append("}]}");
				base.Response.Write(stringBuilder.ToString());
				base.Response.End();
			}
		}

		// Token: 0x060005BE RID: 1470 RVA: 0x0007F884 File Offset: 0x0007DA84
		private void Search()
		{
			string text = base.Request.QueryString["id"];
			string text2 = (base.Request.Form["texts"].Trim() == "全部") ? "" : DataSecurity.FilteSQLStr(base.Request.Form["texts"].Trim());
			string[] array = base.Request.QueryString["exclude"].Split(new char[]
			{
				','
			}, StringSplitOptions.RemoveEmptyEntries);
			if (!string.IsNullOrEmpty(text))
			{
				YunEdu.Model.BM_Areas model = this.bllArea.GetModel(int.Parse(text));
				if (model != null)
				{
					string text3 = "issub=0 and isSchool=1 and ColumnPath like '" + model.ColumnPath + "|%'";
					List<int> list = new List<int>();
					if (array != null && array.Length > 0)
					{
						foreach (string s in array)
						{
							int item = 0;
							if (int.TryParse(s, out item))
							{
								list.Add(item);
							}
						}
						if (list.Count<int>() > 0)
						{
							text3 = text3 + " and ColumnId not in (" + string.Join<int>(",", list) + ")";
						}
					}
					bool flag = Regex.IsMatch(text2, "[\\u4e00-\\u9fa5]+$");
					DataSet dataSet;
					if (flag)
					{
						dataSet = this.bllArea.GetList(0, text3 + " and AreaName like '%" + text2 + "%'", "AreaName asc");
					}
					else
					{
						dataSet = this.bllArea.SearchByPinYin(0, text3, text2, "ColumnID");
					}
					StringBuilder stringBuilder = new StringBuilder("{\"Users\":[{");
					int num = 0;
					foreach (object obj in dataSet.Tables[0].Rows)
					{
						DataRow dataRow = (DataRow)obj;
						stringBuilder.Append("\"AreaName\":\"" + dataRow["AreaName"].ToString() + "\",");
						stringBuilder.Append("\"ColumnId\":\"" + dataRow["ColumnId"].ToString() + "\",");
						stringBuilder.Append("\"GroupId\":\"" + ((dataRow["GroupId"] == null) ? "" : dataRow["GroupId"].ToString()) + "\"");
						num++;
						if (dataSet.Tables[0].Rows.Count != num)
						{
							stringBuilder.Append("},{");
						}
					}
					stringBuilder.Append("}]}");
					base.Response.Write(stringBuilder.ToString());
					base.Response.End();
				}
			}
		}

		// Token: 0x060005BF RID: 1471 RVA: 0x0007FB6C File Offset: 0x0007DD6C
		private void LoadSchool()
		{
			string str = base.Request.QueryString["testid"];
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("TestID like'%" + str + "%'");
			if (!string.IsNullOrEmpty(base.Request.Form["texts"]))
			{
				string text = (base.Request.Form["texts"].Trim() == "全部") ? "" : base.Request.Form["texts"].Trim();
				bool flag = Regex.IsMatch(text, "^[A-Za-z]+$");
				if (flag)
				{
					stringBuilder.Append(string.Concat(new string[]
					{
						" AND(dbo.fun_getPY(AreaName) like '",
						text,
						"%' OR AreaName like '%",
						text,
						"%')"
					}));
				}
				else
				{
					stringBuilder.Append(" AND AreaName like '%" + text + "%'");
				}
			}
			StringBuilder stringBuilder2 = new StringBuilder();
			stringBuilder2.Append("{\"Users\":" + JsonConvert.SerializeObject(GetRecordByPageOrder.GetModel("BM_Areas INNER JOIN JC_StudentInfos stu on stu.ColumnId = BM_Areas.ColumnID INNER JOIN JC_TestScores ON stu.ID=JC_TestScores.UserID", "distinct AreaName,stu.ColumnId", stringBuilder.ToString(), null).Tables[0]) + "}");
			base.Response.Write(stringBuilder2.ToString());
			base.Response.End();
		}

		// Token: 0x04000B83 RID: 2947
		private YunEdu.BLL.BM_Areas bllArea = new YunEdu.BLL.BM_Areas();

		// Token: 0x04000B84 RID: 2948
		protected HtmlForm form1;
	}
}
