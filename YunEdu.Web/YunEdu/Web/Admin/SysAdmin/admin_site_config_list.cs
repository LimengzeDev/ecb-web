using System;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web.Configuration;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Xml;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace YunEdu.Web.Admin.SysAdmin
{
	// Token: 0x020001CB RID: 459
	public class admin_site_config_list : AdminCommonJC
	{
		// Token: 0x06000D4F RID: 3407 RVA: 0x001200F8 File Offset: 0x0011E2F8
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.RoleLevel.Contains(1.ToString()))
			{
				throw new Exception("只有省级以上管理员才有此权限!");
			}
			this.AppConfigId = ConfigurationManager.AppSettings["AppConfigId"].ToString();
			if (!base.IsPostBack)
			{
				this.BindData();
				return;
			}
		}

		// Token: 0x06000D50 RID: 3408 RVA: 0x00120150 File Offset: 0x0011E350
		private void BindData()
		{
			YunEdu.BLL.BM_Areas bm_Areas = new YunEdu.BLL.BM_Areas();
			DataTable dataTable = new DataTable();
			dataTable.Columns.Add("columnId");
			dataTable.Columns.Add("AreaName");
			dataTable.Columns.Add("Name");
			XmlDocument xmlDocument = new XmlDocument();
			xmlDocument.Load(base.Server.MapPath("/config/site.config.xml"));
			if (xmlDocument != null)
			{
				XmlNodeList xmlNodeList = xmlDocument.SelectNodes("/config/Area");
				if (xmlNodeList != null && xmlNodeList.Count > 0)
				{
					foreach (object obj in xmlNodeList)
					{
						XmlNode xmlNode = (XmlNode)obj;
						DataRow dataRow = dataTable.NewRow();
						dataRow["columnId"] = xmlNode.Attributes["id"].Value;
						dataRow["Name"] = xmlNode.Attributes["name"].Value;
						if (!string.IsNullOrEmpty(xmlNode.Attributes["id"].Value))
						{
							YunEdu.Model.BM_Areas model = bm_Areas.GetModel(int.Parse(xmlNode.Attributes["id"].Value));
							if (model != null)
							{
								dataRow["AreaName"] = model.AreaName;
							}
						}
						dataTable.Rows.Add(dataRow);
					}
				}
			}
			this.gvData.DataSource = dataTable;
			this.gvData.DataBind();
		}

		// Token: 0x06000D51 RID: 3409 RVA: 0x001202F4 File Offset: 0x0011E4F4
		protected void btnDelete_Click(object sender, EventArgs e)
		{
			int num = 0;
			XmlDocument xmlDocument = new XmlDocument();
			xmlDocument.Load(base.Server.MapPath("/config/site.config.xml"));
			XmlNode xmlNode = xmlDocument.SelectSingleNode("/config");
			foreach (object obj in this.gvData.Rows)
			{
				GridViewRow gridViewRow = (GridViewRow)obj;
				CheckBox checkBox = (CheckBox)gridViewRow.FindControl("chkItem1");
				if (checkBox != null && checkBox.Checked)
				{
					num++;
					HiddenField hiddenField = (HiddenField)gridViewRow.FindControl("hfColumnId");
					XmlNode xmlNode2 = xmlDocument.SelectSingleNode("/config/Area[@id='" + hiddenField.Value + "']");
					if (xmlNode2 != null)
					{
						xmlNode.RemoveChild(xmlNode2);
					}
				}
			}
			if (num == 0)
			{
				MessageBox.Show(this, "请选择要删除的记录！");
				return;
			}
			xmlDocument.Save(base.Server.MapPath("/config/site.config.xml"));
			MessageBox.Show(this, "删除成功！");
			this.BindData();
		}

		// Token: 0x06000D52 RID: 3410 RVA: 0x00120414 File Offset: 0x0011E614
		protected void gvData_RowCommand(object sender, GridViewCommandEventArgs e)
		{
			if (e.CommandName == "Apply")
			{
				string text = e.CommandArgument.ToString();
				Configuration configuration = WebConfigurationManager.OpenWebConfiguration(base.Request.ApplicationPath);
				AppSettingsSection appSettingsSection = (AppSettingsSection)configuration.GetSection("appSettings");
				appSettingsSection.Settings["AppConfigId"].Value = text;
				configuration.Save();
				this.AppConfigId = text;
			}
			this.BindData();
		}

		// Token: 0x04001C8B RID: 7307
		protected string AppConfigId;

		// Token: 0x04001C8C RID: 7308
		protected HtmlForm form1;

		// Token: 0x04001C8D RID: 7309
		protected GridView gvData;

		// Token: 0x04001C8E RID: 7310
		protected Panel pnlButtons;

		// Token: 0x04001C8F RID: 7311
		protected HtmlInputButton btnAdd;

		// Token: 0x04001C90 RID: 7312
		protected Button btnDelete;
	}
}
