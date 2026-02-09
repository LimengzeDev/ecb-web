using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web.UI.HtmlControls;
using YunEdu.Authority;
using YunEdu.BLL;

namespace YunEdu.Web.Admin.Analysis
{
	// Token: 0x02000114 RID: 276
	public class A_students_score_spline : AdminCommonJC
	{
		// Token: 0x06000760 RID: 1888 RVA: 0x000A03C8 File Offset: 0x0009E5C8
		protected void Page_Load(object sender, EventArgs e)
		{
			string testId = "";
			if (base.Request.QueryString["testId"] != null)
			{
				testId = base.Request.QueryString["testId"];
			}
			this.BindData(testId);
		}

		// Token: 0x06000761 RID: 1889 RVA: 0x000A0410 File Offset: 0x0009E610
		private void BindData(string testId)
		{
			DataSet dataSet = null;
			if (base.User.IsInRole("Students"))
			{
				dataSet = this.bllTestScore.GetScores(new Guid(base.UserId), testId);
			}
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			Dictionary<string, string> dictionary2 = new Dictionary<string, string>();
			if (dataSet != null && dataSet.Tables.Count > 0 && dataSet.Tables[0].Rows.Count > 0)
			{
				dataSet.Tables[0].Columns.Remove("StudentId");
				dictionary2.Add(dataSet.Tables[0].Columns[0].ColumnName, "");
				foreach (object obj in dataSet.Tables[0].Columns)
				{
					DataColumn dataColumn = (DataColumn)obj;
					dictionary.Add(dataColumn.ColumnName, "{name:'" + dataColumn.ColumnName + "',data:[");
				}
				dictionary.Remove("考试名称");
				foreach (object obj2 in dataSet.Tables[0].Rows)
				{
					DataRow dataRow = (DataRow)obj2;
					for (int i = 0; i < dataSet.Tables[0].Columns.Count; i++)
					{
						if (i == 0)
						{
							dictionary2[dataSet.Tables[0].Columns[i].ColumnName] = dictionary2[dataSet.Tables[0].Columns[i].ColumnName] + "'" + dataRow[dataSet.Tables[0].Columns[i].ColumnName].ToString() + "',";
						}
						else
						{
							dictionary[dataSet.Tables[0].Columns[i].ColumnName] = dictionary[dataSet.Tables[0].Columns[i].ColumnName] + dataRow[dataSet.Tables[0].Columns[i].ColumnName].ToString() + ",";
						}
					}
				}
			}
			this._xData = "[";
			if (dictionary2.Count > 0)
			{
				this._xData += dictionary2.ElementAt(0).Value.Substring(0, dictionary2.ElementAt(0).Value.LastIndexOf(","));
			}
			this._xData += "]";
			this._splineData = "[";
			if (dictionary.Count > 0)
			{
				for (int j = 0; j < dictionary.Count; j++)
				{
					this._splineData = this._splineData + dictionary.ElementAt(j).Value.Substring(0, dictionary.ElementAt(j).Value.LastIndexOf(",")) + "]},";
				}
				this._splineData = this._splineData.Substring(0, this._splineData.LastIndexOf(","));
			}
			this._splineData += "]";
			base.ClientScript.RegisterClientScriptBlock(base.GetType(), "loading", "<script>$('#loading').hide();</script>");
		}

		// Token: 0x04000DE9 RID: 3561
		public string _splineData = "";

		// Token: 0x04000DEA RID: 3562
		public string _xData = "";

		// Token: 0x04000DEB RID: 3563
		private JC_TestScores bllTestScore = new JC_TestScores();

		// Token: 0x04000DEC RID: 3564
		protected HtmlForm form1;
	}
}
