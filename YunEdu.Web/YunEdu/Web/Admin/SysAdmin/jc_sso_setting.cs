using System;
using System.Linq;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace YunEdu.Web.Admin.SysAdmin
{
	// Token: 0x020001D6 RID: 470
	public class jc_sso_setting : AdminCommonJC
	{
		// Token: 0x06000D9F RID: 3487 RVA: 0x00126348 File Offset: 0x00124548
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.RoleLevel.Contains(1.ToString()))
			{
				throw new Exception("只有省级以上管理员才有此权限!");
			}
			this.GetArea();
			if (!base.IsPostBack)
			{
				this.DefaultDataBound();
				return;
			}
		}

		// Token: 0x06000DA0 RID: 3488 RVA: 0x0012638C File Offset: 0x0012458C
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

		// Token: 0x06000DA1 RID: 3489 RVA: 0x00126840 File Offset: 0x00124A40
		private void DefaultDataBound()
		{
			string value = string.Empty;
			if (!string.IsNullOrEmpty(this.hidChildSchool.Value))
			{
				value = this.hidChildSchool.Value;
			}
			else if (!string.IsNullOrEmpty(this.hidSchoolId.Value))
			{
				value = this.hidSchoolId.Value;
			}
			string.IsNullOrEmpty(value);
			if (!string.IsNullOrEmpty(base.Request.QueryString["id"]))
			{
				this.pnlArea.Visible = false;
				this.modeloauth_config = this.blloauth_config.GetModel(new Guid(base.Request.QueryString["id"]));
				this.modjc_Config = this.blljc_Config.GetModel(this.modeloauth_config.JC_ID);
				this.S5.Items.Clear();
				this.S5.Items.Add(new ListItem(this.modjc_Config.SystemName, this.modjc_Config.ID.ToString()));
				this.hidPingTai.Value = this.modjc_Config.ID.ToString();
				this.txtSSOSERVICEPATH.Text = this.modeloauth_config.SSOServicePath;
				this.txtLOGINPATH.Text = this.modeloauth_config.SSOLoginPath;
				this.txtLOGOUTPATH.Text = this.modeloauth_config.SSOLogoutPath;
			}
		}

		// Token: 0x06000DA2 RID: 3490 RVA: 0x001269B9 File Offset: 0x00124BB9
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.DefaultDataBound();
		}

		// Token: 0x06000DA3 RID: 3491 RVA: 0x001269C4 File Offset: 0x00124BC4
		protected void btnSubmit_Click(object sender, EventArgs e)
		{
			if (this.hidPingTai.Value != "")
			{
				YunEdu.Model.OAuth_Config oauth_Config = YunEdu.BLL.OAuth_Config.GetConfig(this.hidPingTai.Value);
				if (oauth_Config != null)
				{
					Guid configID = oauth_Config.ConfigID;
					oauth_Config.IsOpenSSO = (this.dllIsOpenSSO.SelectedValue == "1");
					oauth_Config.SSOServicePath = this.txtSSOSERVICEPATH.Text;
					oauth_Config.SSOLoginPath = this.txtLOGINPATH.Text;
					oauth_Config.SSOLogoutPath = this.txtLOGOUTPATH.Text;
					new YunEdu.BLL.OAuth_Config().Update(oauth_Config);
				}
				else
				{
					oauth_Config = new YunEdu.Model.OAuth_Config();
					oauth_Config.ConfigID = Guid.NewGuid();
					oauth_Config.JC_ID = new Guid(this.hidPingTai.Value);
					this.modelArea = this.bllArea.GetModel(int.Parse(this.hidSchoolId.Value));
					oauth_Config.AreaID = new int?(this.modelArea.ColumnID);
					oauth_Config.AreaPath = this.modelArea.ColumnPath;
					oauth_Config.IsOpenSSO = (this.dllIsOpenSSO.SelectedValue == "1");
					oauth_Config.SSOServicePath = this.hdSSOSERVICEPATH.Value + this.txtSSOSERVICEPATH.Text;
					oauth_Config.SSOLoginPath = this.hdSSOSERVICEPATH.Value + this.txtLOGINPATH.Text;
					oauth_Config.SSOLogoutPath = this.hdSSOSERVICEPATH.Value + this.txtLOGOUTPATH.Text;
					new YunEdu.BLL.OAuth_Config().Add(oauth_Config);
				}
				MessageBox.ShowAndRedirect(this, "操作成功", "jc_sso_setting_list.aspx?MenuId=306458CF4B68504B6C4C009B644C51A0");
			}
		}

		// Token: 0x04001D6C RID: 7532
		private YunEdu.BLL.JC_Config blljc_Config = new YunEdu.BLL.JC_Config();

		// Token: 0x04001D6D RID: 7533
		private YunEdu.Model.JC_Config modjc_Config = new YunEdu.Model.JC_Config();

		// Token: 0x04001D6E RID: 7534
		private YunEdu.Model.BM_Areas modelArea = new YunEdu.Model.BM_Areas();

		// Token: 0x04001D6F RID: 7535
		private YunEdu.BLL.BM_Areas bllArea = new YunEdu.BLL.BM_Areas();

		// Token: 0x04001D70 RID: 7536
		private YunEdu.BLL.OAuth_Config blloauth_config = new YunEdu.BLL.OAuth_Config();

		// Token: 0x04001D71 RID: 7537
		private YunEdu.Model.OAuth_Config modeloauth_config = new YunEdu.Model.OAuth_Config();

		// Token: 0x04001D72 RID: 7538
		protected HtmlForm form1;

		// Token: 0x04001D73 RID: 7539
		protected Panel pnlArea;

		// Token: 0x04001D74 RID: 7540
		protected Panel pnlSchool;

		// Token: 0x04001D75 RID: 7541
		protected DropDownList S1;

		// Token: 0x04001D76 RID: 7542
		protected DropDownList S2;

		// Token: 0x04001D77 RID: 7543
		protected DropDownList S3;

		// Token: 0x04001D78 RID: 7544
		protected DropDownList ddlChildSchool;

		// Token: 0x04001D79 RID: 7545
		protected DropDownList S5;

		// Token: 0x04001D7A RID: 7546
		protected DropDownList dllIsOpenSSO;

		// Token: 0x04001D7B RID: 7547
		protected Label lblSSOSERVICEPATH;

		// Token: 0x04001D7C RID: 7548
		protected HiddenField hdSSOSERVICEPATH;

		// Token: 0x04001D7D RID: 7549
		protected TextBox txtSSOSERVICEPATH;

		// Token: 0x04001D7E RID: 7550
		protected Label lblLOGINPATH;

		// Token: 0x04001D7F RID: 7551
		protected TextBox txtLOGINPATH;

		// Token: 0x04001D80 RID: 7552
		protected Label lblLOGOUTPATH;

		// Token: 0x04001D81 RID: 7553
		protected TextBox txtLOGOUTPATH;

		// Token: 0x04001D82 RID: 7554
		protected Button btnSubmit;

		// Token: 0x04001D83 RID: 7555
		protected HiddenField hidSchoolId;

		// Token: 0x04001D84 RID: 7556
		protected HiddenField hidChildSchool;

		// Token: 0x04001D85 RID: 7557
		protected HiddenField hidPingTai;
	}
}
