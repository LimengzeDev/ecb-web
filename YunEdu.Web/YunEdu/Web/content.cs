using System;
using System.Collections;
using System.Configuration;
using System.Data;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace YunEdu.Web
{
	// Token: 0x020001F1 RID: 497
	public class content : Page
	{
		// Token: 0x06000E8A RID: 3722 RVA: 0x00132660 File Offset: 0x00130860
		protected void Page_Load(object sender, EventArgs e)
		{
			string connStr = ConfigurationManager.AppSettings["Jxteacher_Database"].ToString();
			if (!this.Page.IsPostBack)
			{
				string text = Guid.Empty.ToString();
				if (base.Request.QueryString["contentId"] != null)
				{
					text = base.Request.QueryString["contentId"].ToString();
					YunEdu.Model.Cms_Contents cms_Contents = new YunEdu.Model.Cms_Contents();
					YunEdu.BLL.Cms_Contents cms_Contents2 = new YunEdu.BLL.Cms_Contents();
					cms_Contents = cms_Contents2.GetModel(new Guid(text));
					if (cms_Contents != null)
					{
						this.ltlContentTitle.Text = cms_Contents.ContentTitle;
						this.ltlContentText.Text = cms_Contents.ContentText;
						Literal literal = this.ltlContentText;
						literal.Text = literal.Text + "<div class=\"modal-footer\"><button id=\"close" + text + "\" type=\"button\"data-dismiss=\"modal\"class=\"btn red\">关闭</button>";
						return;
					}
					this.ltlContentText.Text = "文章不存在!";
					return;
				}
				else
				{
					if (base.Request.QueryString["siteId"] != null)
					{
						string text2 = base.Request.QueryString["siteId"].ToString();
						string strWhere = " applicationId='" + text2 + "' and IsRelated=1 and parentId=0";
						using (IEnumerator enumerator = GetRecordByPageOrder.GetListByVW("cms_columns", 0, "ColumnID,ColumnName,ParentID,ColumnPath,ColumnDepth,ColumnOrder,ColumnIntro", strWhere, "columnid asc", connStr).Tables[0].Rows.GetEnumerator())
						{
							while (enumerator.MoveNext())
							{
								object obj = enumerator.Current;
								DataRow dataRow = (DataRow)obj;
								this.ltlContentTitle.Text = dataRow["columnName"].ToString();
								this.ltlContentText.Text = dataRow["ColumnIntro"].ToString().Replace("\"/userfiles/", "\"http://www.jxteacher.com/userfiles/");
								Literal literal2 = this.ltlContentText;
								string text3 = literal2.Text;
								literal2.Text = string.Concat(new string[]
								{
									text3,
									"<p><a href=\"http://www.jxteacher.com/column.aspx?id=",
									dataRow["columnId"].ToString(),
									"\" target=\"_blank\"><h3>前往工作室专题了解详细</h3></a><div class=\"modal-footer\"><button id=\"close",
									text2,
									"\" type=\"button\"data-dismiss=\"modal\"class=\"btn\">关闭</button><button id=\"site",
									text2,
									"\" class=\"btn red\" rel=\"",
									text2,
									"\" type=\"button\">确认选择此工作室专题学习</button></div></p>"
								});
							}
							return;
						}
					}
					string str = base.Request.QueryString["projectId"].ToString();
					string strWhere2 = " projectId='" + str + "'";
					foreach (object obj2 in GetRecordByPageOrder.GetListByVW("Train_Infos", 0, "ProjectId,ProjectTitle,ProjectContent", strWhere2, "projectId asc", null).Tables[0].Rows)
					{
						DataRow dataRow2 = (DataRow)obj2;
						this.ltlContentTitle.Text = dataRow2["ProjectTitle"].ToString();
						this.ltlContentText.Text = dataRow2["ProjectContent"].ToString();
						Literal literal3 = this.ltlContentText;
						string text4 = literal3.Text;
						literal3.Text = string.Concat(new string[]
						{
							text4,
							"<p></a><div class=\"modal-footer\"><button id=\"close",
							dataRow2["projectId"].ToString(),
							"\" type=\"button\"data-dismiss=\"modal\"class=\"btn\">关闭</button><button id=\"btn",
							dataRow2["projectId"].ToString(),
							"\" class=\"btn red\" rel=\"",
							dataRow2["projectId"].ToString(),
							"\" type=\"button\">确认选择此培训机构的课程进行学习</button></div></p>"
						});
					}
				}
			}
		}

		// Token: 0x04001EE9 RID: 7913
		protected HtmlForm form1;

		// Token: 0x04001EEA RID: 7914
		protected Literal ltlContentTitle;

		// Token: 0x04001EEB RID: 7915
		protected Literal ltlContentText;
	}
}
