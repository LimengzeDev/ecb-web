using System;
using System.Data;
using System.Text;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using ECB.PC.BLL;
using ECB.PC.Model;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Wuqi.Webdiyer;
using YunEdu.Authority;
using YunEdu.Common;

namespace ECB.PC.Web.ECB.PC
{
	// Token: 0x02000052 RID: 82
	public class ecb_reboot_rule_list : AdminCommonJC
	{
		// Token: 0x0600020C RID: 524 RVA: 0x00027A64 File Offset: 0x00025C64
		protected void Page_Load(object sender, EventArgs e)
		{
			bool flag = !base.IsPostBack;
			if (flag)
			{
				this.Bind();
			}
		}

		// Token: 0x0600020D RID: 525 RVA: 0x00027A88 File Offset: 0x00025C88
		public void Bind()
		{
			string where = this.GetWhere();
			string fileName = "*";
			string orderby = " LastEditTime DESC";
			this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount("(select id, ColumnID, ColumnPath, RuleName, Ids, CONVERT(nvarchar(100), BeginDate, 23) as BeginDate, CONVERT(nvarchar(100), EndDate, 23) EndDate, LastEditTime \r\n                                                                          from ecb_reboot_once\r\n                                                                          union\r\n                                                                          select id, ColumnID, ColumnPath, RuleName, Ids, '' BeginDate, '' EndDate, LastEditTime from ecb_reboot_rule) T", where, null);
			DataTable dataSource = this.bllRule.GetListByPage(fileName, "(select id, ColumnID, ColumnPath, RuleName, Ids, CONVERT(nvarchar(100), BeginDate, 23) as BeginDate, CONVERT(nvarchar(100), EndDate, 23) EndDate, LastEditTime \r\n                                                                          from ecb_reboot_once\r\n                                                                          union\r\n                                                                          select id, ColumnID, ColumnPath, RuleName, Ids, '' BeginDate, '' EndDate, LastEditTime from ecb_reboot_rule) T", where, orderby, Convert.ToInt32(Convert.ToInt32(this.AspNetPager1.CurrentPageIndex) - 1) * this.AspNetPager1.PageSize + 1, Convert.ToInt32(Convert.ToInt32(this.AspNetPager1.CurrentPageIndex)) * this.AspNetPager1.PageSize).Tables[0];
			this.gvInfo.DataSource = dataSource;
			this.gvInfo.DataBind();
		}

		// Token: 0x0600020E RID: 526 RVA: 0x00027B40 File Offset: 0x00025D40
		private string GetWhere()
		{
			StringBuilder stringBuilder = new StringBuilder("ColumnId =" + base.modelAreaUser.ColumnID.ToString());
			bool flag = !string.IsNullOrEmpty(this.txtSearch.Text.Trim());
			if (flag)
			{
				stringBuilder.AppendFormat(" AND CHARINDEX('{0}',RuleName)>0  ", DataSecurity.FilteSQLStrAll(this.txtSearch.Text.Trim()));
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0600020F RID: 527 RVA: 0x00027BBA File Offset: 0x00025DBA
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x06000210 RID: 528 RVA: 0x00027BBA File Offset: 0x00025DBA
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x06000211 RID: 529 RVA: 0x00027BC4 File Offset: 0x00025DC4
		protected void gvInfo_RowCommand(object sender, GridViewCommandEventArgs e)
		{
			bool flag = e.CommandName == "Del";
			if (flag)
			{
				int index = Convert.ToInt32(e.CommandArgument);
				string g = this.gvInfo.DataKeys[index][0].ToString();
				new ECB.PC.BLL.ecb_reboot_time().DeletebyRule(new Guid(g));
				this.bllRule.Delete(new Guid(g));
				new ECB.PC.BLL.ecb_reboot_once().Delete(new Guid(g));
				this.Bind();
			}
		}

		// Token: 0x06000212 RID: 530 RVA: 0x00027C4C File Offset: 0x00025E4C
		public string getRange(string JsonDate)
		{
			string text = "";
			bool flag = JsonDate == "{0}";
			if (flag)
			{
				text = "全体";
			}
			else
			{
				JObject jobject = (JObject)JsonConvert.DeserializeObject(JsonDate);
				bool flag2 = jobject.Property("1") != null && jobject.Property("1").ToString() != "";
				if (flag2)
				{
					string text2 = jobject["1"].ToString();
					DataSet list = new ECB.PC.BLL.ecb_reboot_rule().GetList("dbo.JC_ClassInfos a LEFT JOIN dbo.JC_GradeInfos b ON a.GradeId=b.ID", "a.*", " A.ID IN('" + text2.Replace("|", "','") + "')", "B.OrderId,A.OrderId");
					foreach (object obj in list.Tables[0].Rows)
					{
						DataRow dataRow = (DataRow)obj;
						string str = text;
						object obj2 = dataRow["ClassName"];
						text = str + ((obj2 != null) ? obj2.ToString() : null) + ",";
					}
				}
				bool flag3 = jobject.Property("2") != null && jobject.Property("2").ToString() != "";
				if (flag3)
				{
					string text3 = jobject["2"].ToString();
					DataSet list2 = new ECB.PC.BLL.ecb_FunctionRoom().GetList("ID IN('" + text3.Replace("|", "','") + "')");
					foreach (object obj3 in list2.Tables[0].Rows)
					{
						DataRow dataRow2 = (DataRow)obj3;
						string str2 = text;
						object obj4 = dataRow2["RoomName"];
						text = str2 + ((obj4 != null) ? obj4.ToString() : null) + ",";
					}
				}
				bool flag4 = jobject.Property("3") != null && jobject.Property("3").ToString() != "";
				if (flag4)
				{
					string text4 = jobject["3"].ToString();
					DataSet list3 = new ECB.PC.BLL.ecb_loupai_info().GetList("ID IN('" + text4.Replace("|", "','") + "')");
					foreach (object obj5 in list3.Tables[0].Rows)
					{
						DataRow dataRow3 = (DataRow)obj5;
						string str3 = text;
						object obj6 = dataRow3["Name"];
						text = str3 + ((obj6 != null) ? obj6.ToString() : null) + ",";
					}
				}
				bool flag5 = jobject.Property("4") != null && jobject.Property("4").ToString() != "";
				if (flag5)
				{
					text += "管理看板,";
				}
				bool flag6 = jobject.Property("5") != null && jobject.Property("5").ToString() != "";
				if (flag6)
				{
					text += "门卫牌,";
				}
				bool flag7 = text.Length > 0;
				if (flag7)
				{
					text = text.Substring(0, text.Length - 1);
				}
			}
			return text;
		}

		// Token: 0x06000213 RID: 531 RVA: 0x00028010 File Offset: 0x00026210
		protected void gvInfo_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			bool flag = e.Row.RowType == DataControlRowType.DataRow;
			if (flag)
			{
				DataRowView dataRowView = e.Row.DataItem as DataRowView;
				LinkButton linkButton = (LinkButton)e.Row.FindControl("btnDel");
				linkButton.CommandArgument = e.Row.RowIndex.ToString();
				linkButton.Attributes.Add("onclick", "return _confirm()");
			}
		}

		// Token: 0x04000484 RID: 1156
		private ECB.PC.Model.ecb_reboot_rule modelRule = new ECB.PC.Model.ecb_reboot_rule();

		// Token: 0x04000485 RID: 1157
		private ECB.PC.BLL.ecb_reboot_rule bllRule = new ECB.PC.BLL.ecb_reboot_rule();

		// Token: 0x04000486 RID: 1158
		protected HtmlForm form1;

		// Token: 0x04000487 RID: 1159
		protected Panel pnlAdminMB;

		// Token: 0x04000488 RID: 1160
		protected Panel pnlMb;

		// Token: 0x04000489 RID: 1161
		protected TextBox txtSearch;

		// Token: 0x0400048A RID: 1162
		protected Button btnSearch;

		// Token: 0x0400048B RID: 1163
		protected HtmlInputButton btnAdd;

		// Token: 0x0400048C RID: 1164
		protected GridView gvInfo;

		// Token: 0x0400048D RID: 1165
		protected Panel pnlPage;

		// Token: 0x0400048E RID: 1166
		protected AspNetPager AspNetPager1;
	}
}
