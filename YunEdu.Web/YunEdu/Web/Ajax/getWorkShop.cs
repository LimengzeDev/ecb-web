using System;
using System.Configuration;
using System.Data;
using System.Text;
using System.Web.UI.HtmlControls;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace YunEdu.Web.Ajax
{
	// Token: 0x020001E9 RID: 489
	public class getWorkShop : UserCommon
	{
		// Token: 0x06000E3B RID: 3643 RVA: 0x0012B878 File Offset: 0x00129A78
		protected void Page_Load(object sender, EventArgs e)
		{
			if (base.Request.QueryString["site"] != null)
			{
				this._site = base.Request.QueryString["site"].ToString();
			}
			string connStr = ConfigurationManager.AppSettings["Jxteacher_Database"].ToString();
			DataTable dataTable = GetRecordByPageOrder.GetListByVW("cms_sites_users", 0, "*", " userid in (select userid from aspnet_users where username='" + base.MyUser.UserName + "')  and isAdmin>=3 and CreateDate>'2013-9-23 0:00:00'", "", connStr).Tables[0];
			foreach (object obj in dataTable.Rows)
			{
				DataRow dataRow = (DataRow)obj;
				this._siteId = dataRow["siteId"].ToString();
			}
			new StringBuilder();
			YunEdu.BLL.Train_NewUsers train_NewUsers = new YunEdu.BLL.Train_NewUsers();
			YunEdu.Model.Train_NewUsers train_NewUsers2 = new YunEdu.Model.Train_NewUsers();
			train_NewUsers2 = train_NewUsers.GetModelUserIdModelId(new Guid(base.MyUser.ProviderUserKey.ToString()), 2);
			if (train_NewUsers2 != null)
			{
				if (!this._siteId.Equals(Guid.Empty.ToString()))
				{
					train_NewUsers2.IsCheckedBy = new Guid(this._siteId);
					train_NewUsers.Update(train_NewUsers2);
				}
				if (train_NewUsers2.IsCheckedBy.ToString().Equals(Guid.Empty.ToString()))
				{
					if (this._site.Equals(""))
					{
						this._strWhere += " and  SiteStyle='教师工作室'";
					}
					else
					{
						this._strWhere = this._strWhere + " and siteColumnId in (select columnId from cms_sitecolumns where columnName like '" + this._site + "%') and SiteStyle='教师工作室'";
					}
				}
				else
				{
					this._strWhere = "  siteId='" + train_NewUsers2.IsCheckedBy.ToString() + "'";
				}
			}
			else
			{
				this._strWhere += " and  SiteStyle='教师工作室'";
			}
			DataTable dataTable2 = GetRecordByPageOrder.GetListByVW("cms_sites", 0, "siteId,siteTitle,IsPublished,sitename,SiteContentNum,SiteScore,PictureUrl,SiteColumnId", this._strWhere, "SiteColumnId asc,newid() asc", connStr).Tables[0];
			DataTable dataTable3 = new DataTable();
			foreach (object obj2 in dataTable2.Columns)
			{
				DataColumn dataColumn = (DataColumn)obj2;
				dataTable3.Columns.Add(dataColumn.ColumnName);
			}
			dataTable3.Columns.Add("SiteColumnName");
			dataTable3.Columns.Add("ColumnName");
			dataTable3.Columns.Add("ColumnUrl");
			foreach (object obj3 in dataTable2.Rows)
			{
				DataRow dataRow2 = (DataRow)obj3;
				DataRow dataRow3 = dataTable3.NewRow();
				int num = 0;
				foreach (object obj4 in dataTable2.Columns)
				{
					DataColumn dataColumn2 = (DataColumn)obj4;
					dataRow3[dataColumn2.ColumnName] = dataRow2[dataColumn2.ColumnName].ToString();
					num++;
				}
				foreach (object obj5 in GetRecordByPageOrder.GetListByVW("Cms_SiteColumns", 0, "columnName", "columnId='" + dataRow2["sitecolumnId"].ToString() + "'", "columnorder asc", connStr).Tables[0].Rows)
				{
					DataRow dataRow4 = (DataRow)obj5;
					dataRow3["SiteColumnName"] = dataRow4["columnName"].ToString();
				}
				string str = dataRow2["siteId"].ToString();
				string strWhere = " applicationId='" + str + "' and IsRelated=1 and parentId=0";
				foreach (object obj6 in GetRecordByPageOrder.GetListByVW("cms_columns", 0, "ColumnID,ColumnName,ParentID,ColumnPath,ColumnDepth,ColumnOrder,ColumnIntro", strWhere, "columnid asc", connStr).Tables[0].Rows)
				{
					DataRow dataRow5 = (DataRow)obj6;
					dataRow3["ColumnName"] = dataRow5["columnName"].ToString();
					dataRow3["ColumnUrl"] = string.Concat(new string[]
					{
						"http://www.jxteacher.com/",
						dataRow2["siteName"].ToString(),
						"/column",
						dataRow5["columnId"].ToString(),
						".html"
					});
				}
				dataTable3.Rows.Add(dataRow3);
			}
			string s = JsonConvert.SerializeObject(dataTable3, new JsonConverter[]
			{
				new DataTableConverter()
			});
			base.Response.Clear();
			base.Response.Write(s);
			base.Response.End();
		}

		// Token: 0x04001E32 RID: 7730
		private string _strWhere = " IsLinkHome=1 and OpenFileUpload=1 and SiteColumnId<29";

		// Token: 0x04001E33 RID: 7731
		private string _site = "0";

		// Token: 0x04001E34 RID: 7732
		private string _siteId = Guid.Empty.ToString();

		// Token: 0x04001E35 RID: 7733
		protected HtmlForm form1;
	}
}
