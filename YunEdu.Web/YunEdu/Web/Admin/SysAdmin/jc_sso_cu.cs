using System;
using System.Linq;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Common.DEncrypt;
using YunEdu.Model;

namespace YunEdu.Web.Admin.SysAdmin
{
	// Token: 0x020001D3 RID: 467
	public class jc_sso_cu : AdminCommonJC
	{
		// Token: 0x06000D95 RID: 3477 RVA: 0x001254A8 File Offset: 0x001236A8
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.RoleLevel.Contains(1.ToString()))
			{
				throw new Exception("只有省级以上管理员才有此权限!");
			}
			if (!base.IsPostBack)
			{
				this.GetArea();
				this.DefaultDataBound();
				return;
			}
		}

		// Token: 0x06000D96 RID: 3478 RVA: 0x001254EC File Offset: 0x001236EC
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
				this.bllArea.BindAreaDropDown(this.ddlChildSchool, array[3], base.IsPostBack, array[4], "请选择附属学校", "", false);
				this.ddlChildSchool.Items.Insert(1, new ListItem(this.S3.SelectedItem.Text, array[3]));
				break;
			default:
				return;
			}
		}

		// Token: 0x06000D97 RID: 3479 RVA: 0x0012596C File Offset: 0x00123B6C
		private void DefaultDataBound()
		{
			if (base.Request.QueryString["act"].Equals("Edit"))
			{
				string s = base.Request.QueryString["value"];
				this.modelwebsite = this.bllwebsite.GetModel(int.Parse(s));
				if (this.modelwebsite != null)
				{
					this.modeloauth_config = this.blloauth_config.GetModel(this.modelwebsite.ConfigID);
					if (this.modeloauth_config != null)
					{
						this.Panel1.Visible = false;
						this.Panel2.Visible = true;
						this.lblPinTai.Text = this.blloauth_config.GetJc_ConfigName(this.modeloauth_config.ConfigID.ToString());
						this.hdWebSiteID.Value = this.modelwebsite.WebSiteID.ToString();
						this.txtAppName.Text = this.modelwebsite.SiteName;
						this.txtSummary.Text = this.modelwebsite.SiteSummary;
						this.txtWeburl.Text = this.modelwebsite.SiteDomain;
						this.txtWebLogout.Text = this.modelwebsite.LogOutUrl;
						this.chkIsUse.Checked = this.modelwebsite.IsUsed;
						this.hid_ModuleImg.Value = this.modelwebsite.SiteImg;
						return;
					}
					MessageBox.Show(this, "该配置有误，请删除。");
					MessageBox.ResponseScript(this, "CloseColorbox();");
				}
			}
		}

		// Token: 0x06000D98 RID: 3480 RVA: 0x00125AFC File Offset: 0x00123CFC
		protected void btnSubmit_Click(object sender, EventArgs e)
		{
			if (string.IsNullOrWhiteSpace(this.hdWebSiteID.Value))
			{
				int recordCount = this.bllwebsite.GetRecordCount("SiteDomain like '" + this.txtWeburl.Text + "%'");
				if (recordCount > 0)
				{
					MessageBox.Show(this, "已存在相同的网站地址。");
					return;
				}
				this.modelwebsite = new YunEdu.Model.OAuth_WebSites();
				Random random = new Random();
				int num = random.Next(10000000, 99999999);
				this.modelwebsite.AppKey = num.ToString();
				this.modelwebsite.AppSecret = DESEncrypt.Encrypt(num.ToString()).ToLower();
				this.modelwebsite.CreateTime = new DateTime?(DateTime.Now);
				this.modelwebsite.CreateUser = new Guid(base.UserId);
				this.modeloauth_config = YunEdu.BLL.OAuth_Config.GetConfig(this.hidPingTai.Value);
				if (this.modeloauth_config != null)
				{
					this.modelwebsite.ConfigID = this.modeloauth_config.ConfigID;
				}
			}
			else
			{
				int recordCount2 = this.bllwebsite.GetRecordCount("SiteDomain like '" + this.txtWeburl.Text + "%' and WebSiteID<>" + this.hdWebSiteID.Value);
				if (recordCount2 > 0)
				{
					MessageBox.Show(this, "已存在相同的网站地址。");
					return;
				}
				this.modelwebsite = this.bllwebsite.GetModel(int.Parse(this.hdWebSiteID.Value));
			}
			this.modelwebsite.SiteName = this.txtAppName.Text;
			this.modelwebsite.SiteSummary = this.txtSummary.Text;
			this.modelwebsite.SiteDomain = this.txtWeburl.Text;
			this.modelwebsite.LogOutUrl = this.txtWebLogout.Text;
			this.modelwebsite.IsUsed = this.chkIsUse.Checked;
			this.modelwebsite.SiteImg = this.hid_ModuleImg.Value;
			this.modelwebsite.UpdateTime = new DateTime?(DateTime.Now);
			this.modelwebsite.UpdateUser = new Guid(base.UserId);
			if (string.IsNullOrWhiteSpace(this.hdWebSiteID.Value))
			{
				this.bllwebsite.Add(this.modelwebsite);
			}
			else
			{
				this.bllwebsite.Update(this.modelwebsite);
			}
			MessageBox.Show(this, "保存成功");
			MessageBox.ResponseScript(this, "CloseColorbox();");
		}

		// Token: 0x04001D3E RID: 7486
		private YunEdu.BLL.OAuth_WebSites bllwebsite = new YunEdu.BLL.OAuth_WebSites();

		// Token: 0x04001D3F RID: 7487
		private YunEdu.Model.OAuth_WebSites modelwebsite = new YunEdu.Model.OAuth_WebSites();

		// Token: 0x04001D40 RID: 7488
		private YunEdu.BLL.JC_Config bllConfig = new YunEdu.BLL.JC_Config();

		// Token: 0x04001D41 RID: 7489
		private YunEdu.Model.JC_Config modConfig = new YunEdu.Model.JC_Config();

		// Token: 0x04001D42 RID: 7490
		private YunEdu.Model.BM_Areas modelArea = new YunEdu.Model.BM_Areas();

		// Token: 0x04001D43 RID: 7491
		private YunEdu.BLL.BM_Areas bllArea = new YunEdu.BLL.BM_Areas();

		// Token: 0x04001D44 RID: 7492
		private YunEdu.BLL.OAuth_Config blloauth_config = new YunEdu.BLL.OAuth_Config();

		// Token: 0x04001D45 RID: 7493
		private YunEdu.Model.OAuth_Config modeloauth_config = new YunEdu.Model.OAuth_Config();

		// Token: 0x04001D46 RID: 7494
		protected HtmlForm form1;

		// Token: 0x04001D47 RID: 7495
		protected HiddenField hdWebSiteID;

		// Token: 0x04001D48 RID: 7496
		protected Panel Panel1;

		// Token: 0x04001D49 RID: 7497
		protected DropDownList S1;

		// Token: 0x04001D4A RID: 7498
		protected DropDownList S2;

		// Token: 0x04001D4B RID: 7499
		protected DropDownList S3;

		// Token: 0x04001D4C RID: 7500
		protected DropDownList ddlChildSchool;

		// Token: 0x04001D4D RID: 7501
		protected DropDownList S5;

		// Token: 0x04001D4E RID: 7502
		protected Panel Panel2;

		// Token: 0x04001D4F RID: 7503
		protected Label lblPinTai;

		// Token: 0x04001D50 RID: 7504
		protected TextBox txtAppName;

		// Token: 0x04001D51 RID: 7505
		protected TextBox txtSummary;

		// Token: 0x04001D52 RID: 7506
		protected TextBox txtWeburl;

		// Token: 0x04001D53 RID: 7507
		protected TextBox txtWebLogout;

		// Token: 0x04001D54 RID: 7508
		protected CheckBox chkIsUse;

		// Token: 0x04001D55 RID: 7509
		protected Image img_ModuleImg;

		// Token: 0x04001D56 RID: 7510
		protected HiddenField hid_ModuleImg;

		// Token: 0x04001D57 RID: 7511
		protected Button btnSubmit;

		// Token: 0x04001D58 RID: 7512
		protected HiddenField hidSchoolId;

		// Token: 0x04001D59 RID: 7513
		protected HiddenField hidChildSchool;

		// Token: 0x04001D5A RID: 7514
		protected HiddenField hidPingTai;
	}
}
