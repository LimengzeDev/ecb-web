using System;
using System.Data;
using System.Text;
using System.Text.RegularExpressions;
using System.Web.UI.HtmlControls;
using YunEdu.Authority;
using YunEdu.BLL;

namespace ECB.PC.Web.ECB.PC
{
	// Token: 0x0200008E RID: 142
	public class JC_SchoolNote_chooseArea : AdminCommonJC
	{
		// Token: 0x0600039B RID: 923 RVA: 0x00046234 File Offset: 0x00044434
		protected void Page_Load(object sender, EventArgs e)
		{
			bool flag = !base.IsPostBack;
			if (flag)
			{
				bool flag2 = base.Request.QueryString["ajax"] == "1";
				if (flag2)
				{
					string text = base.Request.QueryString["action"];
					string a = text;
					if (!(a == "loadschool"))
					{
						if (a == "search")
						{
							this.Search();
						}
					}
					else
					{
						this.LoadUser();
					}
				}
			}
		}

		// Token: 0x0600039C RID: 924 RVA: 0x000462C0 File Offset: 0x000444C0
		private void LoadUser()
		{
			DataSet list = this.bllArea.GetList(0, "issub=0 and columnpath like '" + base.modelAreaUser.ColumnPath + "|%'", "IsSchool,AreaName asc");
			StringBuilder stringBuilder = new StringBuilder("{\"Users\":[{");
			int num = 0;
			foreach (object obj in list.Tables[0].Rows)
			{
				DataRow dataRow = (DataRow)obj;
				stringBuilder.Append("\"AreaName\":\"" + dataRow["AreaName"].ToString() + "\",");
				stringBuilder.Append("\"StageTypeCode\":\"" + dataRow["StageTypeCode"].ToString() + "\",");
				stringBuilder.Append("\"IsSchool\":\"" + ((dataRow["IsSchool"].ToString() == "True") ? "1" : "0") + "\",");
				stringBuilder.Append("\"ColumnId\":\"" + dataRow["ColumnId"].ToString() + "\"");
				num++;
				bool flag = list.Tables[0].Rows.Count != num;
				if (flag)
				{
					stringBuilder.Append("},{");
				}
			}
			stringBuilder.Append("}]}");
			base.Response.Write(stringBuilder.ToString());
			base.Response.End();
		}

		// Token: 0x0600039D RID: 925 RVA: 0x00046484 File Offset: 0x00044684
		private void Search()
		{
			string text = base.Request.QueryString["id"];
			string text2 = (base.Request.Form["texts"].Trim() == "全部") ? "" : base.Request.Form["texts"].Trim();
			string text3 = "issub=0 and columnpath like '" + base.modelAreaUser.ColumnPath + "|%' ";
			bool flag = Regex.IsMatch(text2, "[\\u4e00-\\u9fa5]+$");
			bool flag2 = flag;
			DataSet dataSet;
			if (flag2)
			{
				dataSet = this.bllArea.GetList(0, text3 + " and AreaName like '%" + text2 + "%'", "IsSchool ,AreaName asc");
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
				stringBuilder.Append("\"StageTypeCode\":\"" + dataRow["StageTypeCode"].ToString() + "\",");
				stringBuilder.Append("\"IsSchool\":\"" + ((dataRow["IsSchool"].ToString() == "True") ? "1" : "0") + "\",");
				stringBuilder.Append("\"ColumnId\":\"" + dataRow["ColumnId"].ToString() + "\"");
				num++;
				bool flag3 = dataSet.Tables[0].Rows.Count != num;
				if (flag3)
				{
					stringBuilder.Append("},{");
				}
			}
			stringBuilder.Append("}]}");
			base.Response.Write(stringBuilder.ToString());
			base.Response.End();
		}

		// Token: 0x04000811 RID: 2065
		private BM_Areas bllArea = new BM_Areas();

		// Token: 0x04000812 RID: 2066
		protected HtmlForm form1;
	}
}
