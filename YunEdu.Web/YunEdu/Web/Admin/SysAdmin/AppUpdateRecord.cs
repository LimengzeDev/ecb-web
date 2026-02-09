using System;
using System.Collections;
using System.Data;
using System.Text;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.BLL;
using YunEdu.Common.DEncrypt;

namespace YunEdu.Web.Admin.SysAdmin
{
	// Token: 0x0200009C RID: 156
	public class AppUpdateRecord : Page
	{
		// Token: 0x060003C5 RID: 965 RVA: 0x00042FE0 File Offset: 0x000411E0
		protected void Page_Load(object sender, EventArgs e)
		{
			string text = base.Request.QueryString["AppId"];
			this._appId = new Guid(DESEncrypt.Decrypt(text));
			this.lblAppName.Text = DESEncrypt.Decrypt(base.Request.QueryString["AppName"]) + "更新记录";
			this.BindList();
		}

		// Token: 0x060003C6 RID: 966 RVA: 0x0004304C File Offset: 0x0004124C
		private void BindList()
		{
			aspnet_AppUpdateRecords aspnet_AppUpdateRecords = new aspnet_AppUpdateRecords();
			string strWhere = string.Format(" AppId='{0}'  ", this._appId);
			DataSet list = aspnet_AppUpdateRecords.GetList(0, strWhere, " UpdateTime desc ");
			StringBuilder stringBuilder = new StringBuilder();
			if (list != null && list.Tables[0].Rows.Count > 0)
			{
				using (IEnumerator enumerator = list.Tables[0].Rows.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						object obj = enumerator.Current;
						DataRow dataRow = (DataRow)obj;
						if (list.Tables[0].Rows.IndexOf(dataRow) == 0)
						{
							stringBuilder.AppendLine("<li class=\"cls highlight\">");
						}
						else
						{
							stringBuilder.AppendLine("<li class=\"cls\">");
						}
						stringBuilder.AppendLine(string.Format("<p class=\"date\">{0}</p>", "&nbsp;"));
						stringBuilder.AppendLine(string.Format("<p class=\"intro\">V{0} {1}</p>", dataRow["VersionNo"], dataRow["UpdateTitle"]));
						stringBuilder.AppendLine(string.Format("<p class=\"version\">{0}</p>", "&nbsp;"));
						stringBuilder.AppendLine(string.Format("<div class=\"more\">{0}</p>", dataRow["UpdateContent"]));
						stringBuilder.AppendLine("</div></li>");
					}
					goto IL_1C5;
				}
			}
			stringBuilder.AppendLine("<li class=\"cls\">");
			stringBuilder.AppendLine(string.Format("<p class=\"date\">{0}</p>", "&nbsp;"));
			stringBuilder.AppendLine(string.Format("<p class=\"intro\">V1.0 {0}</p>", "系统上线"));
			stringBuilder.AppendLine(string.Format("<p class=\"version\">{0}</p>", "&nbsp;"));
			stringBuilder.AppendLine(string.Format("<div class=\"more\">{0}</p>", "&nbsp;"));
			stringBuilder.AppendLine("</div></li>");
			IL_1C5:
			this.ltlContentLi.Text = stringBuilder.ToString();
		}

		// Token: 0x0400079D RID: 1949
		private Guid _appId;

		// Token: 0x0400079E RID: 1950
		protected HtmlForm form1;

		// Token: 0x0400079F RID: 1951
		protected Label lblAppName;

		// Token: 0x040007A0 RID: 1952
		protected Literal ltlContentLi;
	}
}
