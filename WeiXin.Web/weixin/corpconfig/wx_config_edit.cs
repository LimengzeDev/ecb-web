using System;
using System.Linq;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using WeiXin.BLL;
using WeiXin.Model;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Common.DEncrypt;
using YunEdu.Model;

namespace WeiXin.Web.weixin.corpconfig
{
	// Token: 0x0200001A RID: 26
	public class wx_config_edit : AdminCommonJC
	{
		// Token: 0x06000087 RID: 135 RVA: 0x000078BC File Offset: 0x00005ABC
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.RoleLevel.Contains(1.ToString()))
			{
				throw new Exception("只有省级以上管理员才有此权限!");
			}
			if (base.Request.QueryString["act"] != null && base.Request.QueryString["id"] != null)
			{
				this._act = base.Request.QueryString["act"].ToString();
				this._id = new Guid(base.Request.QueryString["id"]);
			}
			if (string.IsNullOrEmpty(base.Request.QueryString["id"]))
			{
				this.GetArea();
			}
			if (!base.IsPostBack && this._id != Guid.Empty)
			{
				this.ShowInfo(this._id);
				return;
			}
		}

		// Token: 0x06000088 RID: 136 RVA: 0x000079A4 File Offset: 0x00005BA4
		private void ShowInfo(Guid id)
		{
			this.modelWxConfig = this.bllWxConfig.GetModel(id);
			if (this.modelWxConfig != null)
			{
				this.hidSchoolId.Value = this.modelWxConfig.ColumnId.ToString();
				this.modelArea = this.bllArea.GetModel(this.modelWxConfig.ColumnId.Value);
				if (this.modelArea != null)
				{
					this.lblArea.Text = this.modelArea.AreaName;
				}
				this.txtConfigName.Text = this.modelWxConfig.ConfigName;
				this.txtDomainName.Text = DESEncrypt.Decrypt(this.modelWxConfig.DomainName, "Xue@Yun%66");
				this.hid_old_DomainName.Value = this.modelWxConfig.DomainName;
				this.txtCorpId.Text = this.modelWxConfig.CorpID;
				this.txtSecret.Text = this.modelWxConfig.Secret;
				this.cbIsEnabled.Checked = this.modelWxConfig.IsEnabled;
				this.txtIndate.Text = DESEncrypt.Decrypt(this.modelWxConfig.Indate, "Xue@Yun%66");
				this.pnlArea.Visible = false;
				this.lblArea.Visible = true;
			}
		}

		// Token: 0x06000089 RID: 137 RVA: 0x00007AFC File Offset: 0x00005CFC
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

		// Token: 0x0600008A RID: 138 RVA: 0x00007FB0 File Offset: 0x000061B0
		protected void btnSubmit_Click(object sender, EventArgs e)
		{
			string s = string.Empty;
			if (!string.IsNullOrEmpty(this.hidChildSchool.Value))
			{
				s = this.hidChildSchool.Value;
			}
			else if (!string.IsNullOrEmpty(this.hidSchoolId.Value))
			{
				s = this.hidSchoolId.Value;
			}
			string text = DESEncrypt.Encrypt(this.txtDomainName.Text.Trim(), "Xue@Yun%66");
			this.modelArea = this.bllArea.GetModel(int.Parse(s));
			this.modelWxConfig.ColumnId = new int?(this.modelArea.ColumnID);
			this.modelWxConfig.ColumnPath = this.modelArea.ColumnPath;
			this.modelWxConfig.ConfigName = this.txtConfigName.Text.Trim();
			this.modelWxConfig.DomainName = text;
			this.modelWxConfig.CorpID = this.txtCorpId.Text.Trim();
			this.modelWxConfig.Secret = this.txtSecret.Text.Trim();
			this.modelWxConfig.IsEnabled = this.cbIsEnabled.Checked;
			this.modelWxConfig.Indate = DESEncrypt.Encrypt(this.txtIndate.Text.Trim(), "Xue@Yun%66");
			if (this._act == CodeTable.ActionType.Add.ToString())
			{
				if (this.bllWxConfig.GetRecordCount(string.Format("DomainName='{0}'", text)) > 0)
				{
					MessageBox.Show(this, "域名已经使用，请重新填写");
					return;
				}
				if (this.bllWxConfig.GetRecordCount(string.Format("ColumnId={0} and DomainName='{1}'", this.modelArea.ColumnID, text)) > 0)
				{
					MessageBox.Show(this, "当前机构已存在配置！");
					return;
				}
				this.bllWxConfig.Add(this.modelWxConfig);
				MessageBox.Show(this, "添加成功！");
			}
			else
			{
				if (this.bllWxConfig.GetRecordCount(string.Format(" DomainName='{0}' and DomainName<>'{1}' ", text, this.hid_old_DomainName.Value)) > 0)
				{
					MessageBox.Show(this, "域名已经使用，请重新输入!");
					return;
				}
				if (this.bllWxConfig.GetRecordCount(string.Format(" ColumnId={0} and  DomainName='{1}'  and DomainName<>'{2}' ", this.modelWxConfig.ColumnId, text, this.hid_old_DomainName.Value)) > 0)
				{
					MessageBox.Show(this, "当前学校已存在配置！");
					return;
				}
				this.modelWxConfig.ConfigId = this._id;
				this.bllWxConfig.Update(this.modelWxConfig);
				MessageBox.Show(this, "保存成功！");
			}
			base.ClientScript.RegisterClientScriptBlock(base.GetType(), "close", "<script>closeEdit('refresh');</script>");
		}

		// Token: 0x040000DB RID: 219
		private YunEdu.BLL.BM_Areas bllArea = new YunEdu.BLL.BM_Areas();

		// Token: 0x040000DC RID: 220
		private YunEdu.Model.BM_Areas modelArea = new YunEdu.Model.BM_Areas();

		// Token: 0x040000DD RID: 221
		private WeiXin.BLL.wx_config bllWxConfig = new WeiXin.BLL.wx_config();

		// Token: 0x040000DE RID: 222
		private WeiXin.Model.wx_config modelWxConfig = new WeiXin.Model.wx_config();

		// Token: 0x040000DF RID: 223
		private string _act = CodeTable.ActionType.Add.ToString();

		// Token: 0x040000E0 RID: 224
		private Guid _id;

		// Token: 0x040000E1 RID: 225
		protected HtmlForm form1;

		// Token: 0x040000E2 RID: 226
		protected Panel pnlArea;

		// Token: 0x040000E3 RID: 227
		protected Panel pnlSchool;

		// Token: 0x040000E4 RID: 228
		protected DropDownList S1;

		// Token: 0x040000E5 RID: 229
		protected DropDownList S2;

		// Token: 0x040000E6 RID: 230
		protected DropDownList S3;

		// Token: 0x040000E7 RID: 231
		protected DropDownList ddlChildSchool;

		// Token: 0x040000E8 RID: 232
		protected Label lblArea;

		// Token: 0x040000E9 RID: 233
		protected TextBox txtConfigName;

		// Token: 0x040000EA RID: 234
		protected RequiredFieldValidator RequiredFieldValidator4;

		// Token: 0x040000EB RID: 235
		protected TextBox txtDomainName;

		// Token: 0x040000EC RID: 236
		protected RequiredFieldValidator RequiredFieldValidator3;

		// Token: 0x040000ED RID: 237
		protected TextBox txtCorpId;

		// Token: 0x040000EE RID: 238
		protected RequiredFieldValidator RequiredFieldValidator2;

		// Token: 0x040000EF RID: 239
		protected TextBox txtSecret;

		// Token: 0x040000F0 RID: 240
		protected RequiredFieldValidator RequiredFieldValidator5;

		// Token: 0x040000F1 RID: 241
		protected CheckBox cbIsEnabled;

		// Token: 0x040000F2 RID: 242
		protected TextBox txtIndate;

		// Token: 0x040000F3 RID: 243
		protected RequiredFieldValidator RequiredFieldValidator1;

		// Token: 0x040000F4 RID: 244
		protected HiddenField HiddenField1;

		// Token: 0x040000F5 RID: 245
		protected Button btnSubmit;

		// Token: 0x040000F6 RID: 246
		protected HiddenField hidSchoolId;

		// Token: 0x040000F7 RID: 247
		protected HiddenField hidChildSchool;

		// Token: 0x040000F8 RID: 248
		protected HiddenField hid_old_DomainName;
	}
}
