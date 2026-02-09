using System;
using System.Data;
using System.IO;
using System.Text;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using WJDC.BLL;
using WJDC.Common;
using WJDC.Model;
using Wuqi.Webdiyer;
using YunEdu.Authority;
using YunEdu.BLL;

namespace WJDC.Web.WJDC
{
	// Token: 0x02000004 RID: 4
	public class question_detail : Page
	{
		// Token: 0x06000008 RID: 8 RVA: 0x00002B30 File Offset: 0x00000D30
		protected void Page_Load(object sender, EventArgs e)
		{
			try
			{
				AdminCommonJC adminCommonJC = new AdminCommonJC();
				adminCommonJC.CheckIsHistory(false);
			}
			catch
			{
			}
			if (!string.IsNullOrEmpty(base.Request.QueryString["ItemId"]))
			{
				Guid.TryParse(base.Request.QueryString["ItemId"], out this.itemId);
			}
			if (!base.IsPostBack)
			{
				this.Bind();
			}
		}

		// Token: 0x06000009 RID: 9 RVA: 0x00002BB8 File Offset: 0x00000DB8
		private void Bind()
		{
			string text = string.Empty;
			if (base.Request.QueryString["classid"] != null && !string.IsNullOrEmpty(base.Request.QueryString["classid"].ToString()))
			{
				text = " AND WJDC_ResponseOptions.UserID in(SELECT ID FROM dbo.JC_StudentInfos WHERE JC_StudentInfos.ID IN(SELECT UserId FROM WJDC_ResponseUsers WHERE WJDC_ResponseUsers.SuerveryId=WJDC_ResponseOptions.SuerveryId)AND ClassID='" + base.Request.QueryString["classid"] + "')";
			}
			this.AspNetPager2.RecordCount = new WJDC.BLL.WJDC_ResponseOptions().GetRecordCount(string.Concat(new object[]
			{
				"itemid='",
				this.itemId,
				"'",
				text
			}));
			this.gvItem.DataSource = GetRecordByPageOrder.GetList("WJDC_ResponseOptions INNER JOIN WJDC_ResponseUsers ON WJDC_ResponseOptions.SuerveryId=WJDC_ResponseUsers.SuerveryId and WJDC_ResponseOptions.ResponseUsersId=WJDC_ResponseUsers.Id", this.AspNetPager2.PageSize, this.AspNetPager2.CurrentPageIndex, "WJDC_ResponseOptions.SuerveryId,WJDC_ResponseOptions.UserId,AnswerText,WJDC_ResponseUsers.PostTime", this.GetWhere() + text, "PostTime desc", null);
			this.gvItem.DataBind();
		}

		// Token: 0x0600000A RID: 10 RVA: 0x00002CC8 File Offset: 0x00000EC8
		private string GetWhere()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("itemid='" + this.itemId + "'");
			if (!string.IsNullOrEmpty(this.txtKeywords.Text.Trim()))
			{
				stringBuilder.Append(" and CHARINDEX('" + DataSecurity.FilteSQLStrAll(this.txtKeywords.Text.Trim()) + "',AnswerText)>0");
			}
			stringBuilder.Append(" and PostTime  is not null ");
			return stringBuilder.ToString();
		}

		// Token: 0x0600000B RID: 11 RVA: 0x00002D5C File Offset: 0x00000F5C
		public string GetUserName(Guid userId)
		{
			return new aspnet_Users().GetCName(userId);
		}

		// Token: 0x0600000C RID: 12 RVA: 0x00002D79 File Offset: 0x00000F79
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x0600000D RID: 13 RVA: 0x00002D84 File Offset: 0x00000F84
		protected void btnExport_Click(object sender, EventArgs e)
		{
			WJDC.Model.WJDC_Items model = new WJDC.BLL.WJDC_Items().GetModel(this.itemId);
			if (model != null)
			{
				DataTable dataTable = GetRecordByPageOrder.GetModel("WJDC_ResponseOptions INNER JOIN WJDC_ResponseUsers ON WJDC_ResponseOptions.UserId=WJDC_ResponseUsers.UserId AND WJDC_ResponseOptions.SuerveryId=WJDC_ResponseUsers.SuerveryId and WJDC_ResponseOptions.ResponseUsersId=WJDC_ResponseUsers.Id", "WJDC_ResponseUsers.PostTime,AnswerText,WJDC_ResponseOptions.UserId", this.GetWhere() + " order by posttime desc", null).Tables[0];
				StringWriter stringWriter = new StringWriter();
				stringWriter.WriteLine("提交时间\t答案文本\t答卷人");
				foreach (object obj in dataTable.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					stringWriter.WriteLine(string.Concat(new object[]
					{
						dataRow["PostTime"].ToString(),
						"\t",
						dataRow["AnswerText"],
						"\t",
						new aspnet_Users().GetCName((Guid)dataRow["UserId"])
					}));
				}
				stringWriter.Close();
				base.Response.AddHeader("Content-Disposition", "attachment; filename=详细信息--第" + model.SortId + "题答案.xls");
				base.Response.ContentType = "application/ms-excel";
				base.Response.ContentEncoding = Encoding.GetEncoding("GB2312");
				base.Response.Write(stringWriter);
				base.Response.End();
			}
		}

		// Token: 0x0600000E RID: 14 RVA: 0x00002F2C File Offset: 0x0000112C
		protected void AspNetPager2_PageChanged(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x04000002 RID: 2
		private Guid itemId = Guid.Empty;

		// Token: 0x04000003 RID: 3
		protected HtmlForm form1;

		// Token: 0x04000004 RID: 4
		protected TextBox txtKeywords;

		// Token: 0x04000005 RID: 5
		protected Button btnSearch;

		// Token: 0x04000006 RID: 6
		protected Button btnExport;

		// Token: 0x04000007 RID: 7
		protected GridView gvItem;

		// Token: 0x04000008 RID: 8
		protected AspNetPager AspNetPager2;
	}
}
