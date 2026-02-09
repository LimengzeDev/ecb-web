using System;
using System.Data;
using System.Text;
using System.Text.RegularExpressions;
using System.Web.UI.HtmlControls;
using YunEdu.BLL;

namespace YunEdu.Web.Admin.jc_infos
{
	// Token: 0x02000060 RID: 96
	public class JC_SchoolNote_chooseArea : AdminCommon
	{
		// Token: 0x0600024D RID: 589 RVA: 0x0002C48C File Offset: 0x0002A68C
		protected void Page_Load(object sender, EventArgs e)
		{
			string a;
			if (!base.IsPostBack && base.Request.QueryString["ajax"] == "1" && (a = base.Request.QueryString["action"]) != null)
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
		}

		// Token: 0x0600024E RID: 590 RVA: 0x0002C504 File Offset: 0x0002A704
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
				if (list.Tables[0].Rows.Count != num)
				{
					stringBuilder.Append("},{");
				}
			}
			stringBuilder.Append("}]}");
			base.Response.Write(stringBuilder.ToString());
			base.Response.End();
		}

		// Token: 0x0600024F RID: 591 RVA: 0x0002C6A8 File Offset: 0x0002A8A8
		private void Search()
		{
			string text = base.Request.QueryString["id"];
			string text2 = (base.Request.Form["texts"].Trim() == "全部") ? "" : base.Request.Form["texts"].Trim();
			string text3 = "issub=0 and columnpath like '" + base.modelAreaUser.ColumnPath + "|%' ";
			bool flag = Regex.IsMatch(text2, "[\\u4e00-\\u9fa5]+$");
			DataSet dataSet;
			if (flag)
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
				if (dataSet.Tables[0].Rows.Count != num)
				{
					stringBuilder.Append("},{");
				}
			}
			stringBuilder.Append("}]}");
			base.Response.Write(stringBuilder.ToString());
			base.Response.End();
		}

		// Token: 0x040004C2 RID: 1218
		private BM_Areas bllArea = new BM_Areas();

		// Token: 0x040004C3 RID: 1219
		protected HtmlForm form1;
	}
}
