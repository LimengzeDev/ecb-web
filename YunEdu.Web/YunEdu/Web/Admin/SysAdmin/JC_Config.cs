using System;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Xml;
using Wuqi.Webdiyer;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace YunEdu.Web.Admin.SysAdmin
{
	// Token: 0x020001D0 RID: 464
	public class JC_Config : AdminCommonJC
	{
		// Token: 0x06000D77 RID: 3447 RVA: 0x001237E8 File Offset: 0x001219E8
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.RoleLevel.Contains(1.ToString()))
			{
				throw new Exception("只有省级以上管理员才有此权限!");
			}
			this.GetArea();
			if (!base.IsPostBack)
			{
				this.BindData();
				return;
			}
		}

		// Token: 0x06000D78 RID: 3448 RVA: 0x0012382C File Offset: 0x00121A2C
		private void GetArea()
		{
			string columnPath;
			if (!base.IsPostBack)
			{
				columnPath = base.modelAreaUser.ColumnPath;
				this.hidSchoolId.Value = base.modelAreaUser.ColumnID.ToString();
			}
			else if (string.IsNullOrEmpty(this.hidSchoolId.Value))
			{
				columnPath = base.modelAreaUser.ColumnPath;
				this.hidSchoolId.Value = base.modelAreaUser.ColumnID.ToString();
			}
			else
			{
				this.modelArea = this.bllArea.GetModel(int.Parse(this.hidSchoolId.Value));
				if (this.modelArea == null)
				{
					return;
				}
				columnPath = this.modelArea.ColumnPath;
			}
			if (string.IsNullOrEmpty(columnPath))
			{
				return;
			}
			string[] array = columnPath.Split(new char[]
			{
				'|'
			});
			this.bllArea.BindAreaDropDown(this.S1, "", base.IsPostBack, "", "请选择市", "", false);
			this.bllArea.BindAreaDropDown(this.S2, "", base.IsPostBack, "", "请选择市", "", false);
			this.bllArea.BindAreaDropDown(this.S3, "", base.IsPostBack, "", "请选择市", "", false);
			this.bllArea.BindAreaDropDown(this.ddlChildSchool, "", base.IsPostBack, "", "请选择市", "", false);
			switch (array.Length)
			{
			case 1:
				this.bllArea.BindAreaDropDown(this.S1, array[0], base.IsPostBack, "", "请选择市", "", false);
				return;
			case 2:
				this.bllArea.BindAreaDropDown(this.S1, array[0], base.IsPostBack, array[1], "请选择市", "", false);
				this.bllArea.BindAreaDropDown(this.S2, array[1], base.IsPostBack, "", "请选择县区", "", false);
				return;
			case 3:
				this.bllArea.BindAreaDropDown(this.S1, array[0], base.IsPostBack, array[1], "请选择市", "", false);
				this.bllArea.BindAreaDropDown(this.S2, array[1], base.IsPostBack, array[2], "请选择县区", "", false);
				this.bllArea.BindAreaDropDown(this.S3, array[2], base.IsPostBack, "", "请选择学校", "", false);
				return;
			case 4:
				this.bllArea.BindAreaDropDown(this.S1, array[0], base.IsPostBack, array[1], "请选择市", "", false);
				this.bllArea.BindAreaDropDown(this.S2, array[1], base.IsPostBack, array[2], "请选择县区", "", false);
				this.bllArea.BindAreaDropDown(this.S3, array[2], base.IsPostBack, array[3], "请选择学校", "", false);
				if (!base.IsPostBack)
				{
					this.pnlSchool.Visible = false;
				}
				this.bllArea.BindAreaDropDown(this.ddlChildSchool, array[3], base.IsPostBack, "", "请选择学校", "", false);
				if (this.ddlChildSchool.Items.Count > 1)
				{
					this.ddlChildSchool.Items.Insert(1, new ListItem(this.S3.SelectedItem.Text, array[3]));
					if (!string.IsNullOrEmpty(this.hidChildSchool.Value))
					{
						this.ddlChildSchool.SelectedValue = this.hidChildSchool.Value;
						return;
					}
				}
				break;
			case 5:
				this.bllArea.BindAreaDropDown(this.S1, array[0], base.IsPostBack, array[1], "请选择市", "", false);
				this.bllArea.BindAreaDropDown(this.S2, array[1], base.IsPostBack, array[2], "请选择县区", "", false);
				this.bllArea.BindAreaDropDown(this.S3, array[2], base.IsPostBack, array[3], "请选择学校", "", false);
				this.pnlSchool.Visible = false;
				this.bllArea.BindAreaDropDown(this.ddlChildSchool, array[3], base.IsPostBack, array[4], "请选择附属学校", "", false);
				this.ddlChildSchool.Items.Insert(1, new ListItem(this.S3.SelectedItem.Text, array[3]));
				if (!base.IsPostBack)
				{
					this.pnlSchool.Visible = false;
				}
				break;
			default:
				return;
			}
		}

		// Token: 0x06000D79 RID: 3449 RVA: 0x00123CE0 File Offset: 0x00121EE0
		private string GetWhere()
		{
			StringBuilder stringBuilder = new StringBuilder();
			string text = string.Empty;
			if (!string.IsNullOrEmpty(this.hidChildSchool.Value))
			{
				text = this.hidChildSchool.Value;
			}
			else if (!string.IsNullOrEmpty(this.hidSchoolId.Value))
			{
				text = this.hidSchoolId.Value;
			}
			if (!string.IsNullOrEmpty(text))
			{
				this.modelArea = this.bllArea.GetModel(int.Parse(text));
				if (this.modelArea != null)
				{
					stringBuilder.Append("AreaPath like '" + this.modelArea.ColumnPath + "%'");
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06000D7A RID: 3450 RVA: 0x00123D88 File Offset: 0x00121F88
		private void BindData()
		{
			string where = this.GetWhere();
			this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount("JC_Config", where, null);
			DataSet list = GetRecordByPageOrder.GetList("JC_Config a left join BM_Areas b on a.AreaId=b.ColumnID", this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, "a.*,b.AreaName as SchoolName", where, "b.ColumnDepth,a.AreaId", null);
			this.gvConfigs.DataSource = list;
			this.gvConfigs.DataBind();
		}

		// Token: 0x06000D7B RID: 3451 RVA: 0x00123DF8 File Offset: 0x00121FF8
		protected void btnDel_Click(object sender, EventArgs e)
		{
			foreach (object obj in this.gvConfigs.Rows)
			{
				GridViewRow gridViewRow = (GridViewRow)obj;
				CheckBox checkBox = (CheckBox)gridViewRow.FindControl("chkItem1");
				if (checkBox != null && checkBox.Checked)
				{
					this.modelConfig = this.bllConfig.GetModel(new Guid(this.gvConfigs.DataKeys[gridViewRow.RowIndex][0].ToString()));
					YunEdu.BLL.OAuth_Config oauth_Config = new YunEdu.BLL.OAuth_Config();
					if (oauth_Config.GetModel(this.modelConfig.ID) != null)
					{
						MessageBox.Show(this, "当前配置存在SSO配置信息，不能删除！");
						break;
					}
					if (this.modelConfig != null && this.bllConfig.Delete(this.modelConfig.ID))
					{
						this.DeleteConfigFiles(this.modelConfig.AreaId, this.modelConfig.ID.ToString());
						MessageBox.Show(this, "删除成功!");
					}
				}
			}
			this.BindData();
		}

		// Token: 0x06000D7C RID: 3452 RVA: 0x00123F34 File Offset: 0x00122134
		protected void btnClearAuthResult_Click(object sender, EventArgs e)
		{
			foreach (object obj in this.gvConfigs.Rows)
			{
				GridViewRow gridViewRow = (GridViewRow)obj;
				CheckBox checkBox = (CheckBox)gridViewRow.FindControl("chkItem1");
				if (checkBox != null)
				{
					if (checkBox.Checked)
					{
						this.modelConfig = this.bllConfig.GetModel(new Guid(this.gvConfigs.DataKeys[gridViewRow.RowIndex][0].ToString()));
						this.modelConfig.AuthResult = "";
						this.bllConfig.Update(this.modelConfig);
					}
					MessageBox.Show(this, "操作成功！");
				}
			}
		}

		// Token: 0x06000D7D RID: 3453 RVA: 0x00124014 File Offset: 0x00122214
		private void DeleteDept(int columnId)
		{
			YunEdu.BLL.JC_Department jc_Department = new YunEdu.BLL.JC_Department();
			jc_Department.DeleteByColumnId(columnId);
		}

		// Token: 0x06000D7E RID: 3454 RVA: 0x00124030 File Offset: 0x00122230
		private void DeleteConfigFiles(int columnId, string configId)
		{
			XmlDocument xmlDocument = new XmlDocument();
			xmlDocument.Load(base.Server.MapPath("/config/site.config.xml"));
			if (xmlDocument != null)
			{
				XmlNode xmlNode = xmlDocument.SelectSingleNode(string.Format("/config/Area[@configId='{0}']", configId));
				if (xmlNode != null)
				{
					xmlNode.ParentNode.RemoveChild(xmlNode);
					xmlDocument.Save(base.Server.MapPath("/config/site.config.xml"));
					string path = base.Server.MapPath(string.Format("/config/{0}-{1}/", columnId, configId));
					if (Directory.Exists(path))
					{
						string[] files = Directory.GetFiles(path);
						foreach (string path2 in files)
						{
							if (File.Exists(path2))
							{
								File.Delete(path2);
							}
						}
						Directory.Delete(path);
					}
				}
			}
		}

		// Token: 0x06000D7F RID: 3455 RVA: 0x001240F9 File Offset: 0x001222F9
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.BindData();
		}

		// Token: 0x06000D80 RID: 3456 RVA: 0x00124101 File Offset: 0x00122301
		protected void btnAdd_Click(object sender, EventArgs e)
		{
			base.Response.Redirect("/admin/SysAdmin/JC_Config_edit.aspx?act=" + CodeTable.ActionType.Add + "&ctlId=btnAdd");
		}

		// Token: 0x06000D81 RID: 3457 RVA: 0x00124123 File Offset: 0x00122323
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.BindData();
		}

		// Token: 0x04001D00 RID: 7424
		private YunEdu.BLL.JC_Config bllConfig = new YunEdu.BLL.JC_Config();

		// Token: 0x04001D01 RID: 7425
		private YunEdu.Model.JC_Config modelConfig = new YunEdu.Model.JC_Config();

		// Token: 0x04001D02 RID: 7426
		private YunEdu.Model.BM_Areas modelArea = new YunEdu.Model.BM_Areas();

		// Token: 0x04001D03 RID: 7427
		private YunEdu.BLL.BM_Areas bllArea = new YunEdu.BLL.BM_Areas();

		// Token: 0x04001D04 RID: 7428
		protected HtmlForm form1;

		// Token: 0x04001D05 RID: 7429
		protected Panel pnlAdminTop;

		// Token: 0x04001D06 RID: 7430
		protected Panel pnlArea;

		// Token: 0x04001D07 RID: 7431
		protected Panel pnlSchool;

		// Token: 0x04001D08 RID: 7432
		protected DropDownList S1;

		// Token: 0x04001D09 RID: 7433
		protected DropDownList S2;

		// Token: 0x04001D0A RID: 7434
		protected DropDownList S3;

		// Token: 0x04001D0B RID: 7435
		protected DropDownList ddlChildSchool;

		// Token: 0x04001D0C RID: 7436
		protected Button btnSearch;

		// Token: 0x04001D0D RID: 7437
		protected CustomValidator CustomValidator1;

		// Token: 0x04001D0E RID: 7438
		protected GridView gvConfigs;

		// Token: 0x04001D0F RID: 7439
		protected Panel pnlPage;

		// Token: 0x04001D10 RID: 7440
		protected AspNetPager AspNetPager1;

		// Token: 0x04001D11 RID: 7441
		protected Panel pnlButtons;

		// Token: 0x04001D12 RID: 7442
		protected Button btnDel;

		// Token: 0x04001D13 RID: 7443
		protected HtmlInputButton btnAdd;

		// Token: 0x04001D14 RID: 7444
		protected Button btnClearAuthResult;

		// Token: 0x04001D15 RID: 7445
		protected HiddenField hidSchoolId;

		// Token: 0x04001D16 RID: 7446
		protected HiddenField hidChildSchool;
	}
}
