using System;
using System.Data;
using System.Linq;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Common.DEncrypt;
using YunEdu.Model;

namespace YunEdu.Web.Admin.sms
{
	// Token: 0x0200008D RID: 141
	public class sms_config_edit : AdminCommonJC
	{
		// Token: 0x0600035C RID: 860 RVA: 0x0003B528 File Offset: 0x00039728
		protected void Page_Load(object sender, EventArgs e)
		{
			if (base.RoleLevel.Contains(1.ToString()))
			{
				if (base.Request.QueryString["act"] != null && base.Request.QueryString["id"] != null)
				{
					this._act = base.Request.QueryString["act"].ToString();
					this._id = new Guid(base.Request.QueryString["id"]);
				}
				if (string.IsNullOrEmpty(base.Request.QueryString["id"]))
				{
					this.GetArea();
				}
				if (!base.IsPostBack)
				{
					YunEdu.BLL.Site_Dictionary site_Dictionary = new YunEdu.BLL.Site_Dictionary();
					DataSet list = site_Dictionary.GetList("DictTypeId=82");
					GetRecordByPageOrder.BindDropDownList(this.ddlSignType, list.Tables[0], "", "DictText", "DictValue", "请选择", "");
					if (this._id != Guid.Empty)
					{
						this.ShowInfo(this._id);
						return;
					}
				}
				return;
			}
			throw new Exception("只有省级以上管理员才有此权限!");
		}

		// Token: 0x0600035D RID: 861 RVA: 0x0003B654 File Offset: 0x00039854
		private void ShowInfo(Guid id)
		{
			this.model_SmsConfig = this.bll_SmsConfig.GetModel(id);
			if (this.model_SmsConfig != null)
			{
				this.hidSchoolId.Value = this.model_SmsConfig.ColumnId.ToString();
				this.modelArea = this.bllArea.GetModel(this.model_SmsConfig.ColumnId.Value);
				if (this.modelArea != null)
				{
					this.lblArea.Text = this.modelArea.AreaName;
				}
				this.txtApiInterfaceg.Text = this.model_SmsConfig.ApiInterfaceg;
				this.txtAccount.Text = this.model_SmsConfig.Account;
				this.txtPassword.Text = DESEncrypt.Decrypt(this.model_SmsConfig.Password, "t@oZh1#888~");
				this.txtSignName.Text = this.model_SmsConfig.SignName;
				this.txtAlipay.Text = this.model_SmsConfig.Alipay;
				this.txtAliService.Text = this.model_SmsConfig.AliService;
				this.txtAlipartner.Text = this.model_SmsConfig.Alipartner;
				this.ddlSignType.SelectedValue = this.model_SmsConfig.AliSignType.ToString();
				this.cbIsEnabled.Checked = this.model_SmsConfig.IsEnable;
				this.txtMaxSendCount.Text = this.model_SmsConfig.MaxSendCount.ToString();
				this.pnlArea.Visible = false;
				this.lblArea.Visible = true;
			}
		}

		// Token: 0x0600035E RID: 862 RVA: 0x0003B800 File Offset: 0x00039A00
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

		// Token: 0x0600035F RID: 863 RVA: 0x0003BCB4 File Offset: 0x00039EB4
		protected void btnSubmit_Click(object sender, EventArgs e)
		{
			string text = string.Empty;
			if (!string.IsNullOrEmpty(this.hidChildSchool.Value))
			{
				text = this.hidChildSchool.Value;
			}
			else if (!string.IsNullOrEmpty(this.hidSchoolId.Value))
			{
				text = this.hidSchoolId.Value;
			}
			this.modelArea = this.bllArea.GetModel(int.Parse(text));
			if (this._act == CodeTable.ActionType.Add.ToString())
			{
				int recordCount = this.bll_SmsConfig.GetRecordCount("ColumnId=" + text);
				if (recordCount > 0)
				{
					MessageBox.Show(this, "当前地区已经存在配置，请重新选择！");
					return;
				}
			}
			this.model_SmsConfig.ColumnId = new int?(this.modelArea.ColumnID);
			this.model_SmsConfig.ColumnPath = this.modelArea.ColumnPath;
			this.model_SmsConfig.UserId = new Guid(base.UserId);
			this.model_SmsConfig.CreateTime = new DateTime?(DateTime.Now);
			this.model_SmsConfig.ApiInterfaceg = this.txtApiInterfaceg.Text.Trim();
			this.model_SmsConfig.Account = this.txtAccount.Text.Trim();
			this.model_SmsConfig.Password = DESEncrypt.Encrypt(this.txtPassword.Text.Trim(), "t@oZh1#888~");
			this.model_SmsConfig.SignName = this.txtSignName.Text.Trim();
			this.model_SmsConfig.Alipay = this.txtAlipay.Text.Trim();
			this.model_SmsConfig.AliService = this.txtAliService.Text.Trim();
			this.model_SmsConfig.Alipartner = this.txtAlipartner.Text.Trim();
			if (!string.IsNullOrEmpty(this.ddlSignType.SelectedValue))
			{
				this.model_SmsConfig.AliSignType = new int?(int.Parse(this.ddlSignType.SelectedValue));
			}
			this.model_SmsConfig.IsEnable = this.cbIsEnabled.Checked;
			if (!string.IsNullOrEmpty(this.txtMaxSendCount.Text.Trim()))
			{
				this.model_SmsConfig.MaxSendCount = new int?(int.Parse(this.txtMaxSendCount.Text.Trim()));
			}
			if (this._act == CodeTable.ActionType.Add.ToString())
			{
				this.bll_SmsConfig.Add(this.model_SmsConfig);
				MessageBox.Show(this, "添加成功！");
			}
			else
			{
				this.model_SmsConfig.Id = this._id;
				this.bll_SmsConfig.Update(this.model_SmsConfig);
				MessageBox.Show(this, "保存成功！");
			}
			base.ClientScript.RegisterClientScriptBlock(base.GetType(), "close", "<script>close();</script>");
		}

		// Token: 0x06000360 RID: 864 RVA: 0x0003BF82 File Offset: 0x0003A182
		protected override void OnLoadComplete(EventArgs e)
		{
			base.InitControlAuthority(this);
		}

		// Token: 0x040006D2 RID: 1746
		private YunEdu.BLL.BM_Areas bllArea = new YunEdu.BLL.BM_Areas();

		// Token: 0x040006D3 RID: 1747
		private YunEdu.Model.BM_Areas modelArea = new YunEdu.Model.BM_Areas();

		// Token: 0x040006D4 RID: 1748
		private YunEdu.BLL.SMS_Config bll_SmsConfig = new YunEdu.BLL.SMS_Config();

		// Token: 0x040006D5 RID: 1749
		private YunEdu.Model.SMS_Config model_SmsConfig = new YunEdu.Model.SMS_Config();

		// Token: 0x040006D6 RID: 1750
		private string _act = CodeTable.ActionType.Add.ToString();

		// Token: 0x040006D7 RID: 1751
		private Guid _id;

		// Token: 0x040006D8 RID: 1752
		protected HtmlForm form1;

		// Token: 0x040006D9 RID: 1753
		protected Panel pnlArea;

		// Token: 0x040006DA RID: 1754
		protected Panel pnlSchool;

		// Token: 0x040006DB RID: 1755
		protected DropDownList S1;

		// Token: 0x040006DC RID: 1756
		protected DropDownList S2;

		// Token: 0x040006DD RID: 1757
		protected DropDownList S3;

		// Token: 0x040006DE RID: 1758
		protected DropDownList ddlChildSchool;

		// Token: 0x040006DF RID: 1759
		protected Label lblArea;

		// Token: 0x040006E0 RID: 1760
		protected TextBox txtApiInterfaceg;

		// Token: 0x040006E1 RID: 1761
		protected TextBox txtAccount;

		// Token: 0x040006E2 RID: 1762
		protected RequiredFieldValidator RequiredFieldValidator3;

		// Token: 0x040006E3 RID: 1763
		protected TextBox txtPassword;

		// Token: 0x040006E4 RID: 1764
		protected RequiredFieldValidator RequiredFieldValidator2;

		// Token: 0x040006E5 RID: 1765
		protected TextBox txtSignName;

		// Token: 0x040006E6 RID: 1766
		protected RequiredFieldValidator RequiredFieldValidator1;

		// Token: 0x040006E7 RID: 1767
		protected TextBox txtAlipay;

		// Token: 0x040006E8 RID: 1768
		protected TextBox txtAliService;

		// Token: 0x040006E9 RID: 1769
		protected TextBox txtAlipartner;

		// Token: 0x040006EA RID: 1770
		protected DropDownList ddlSignType;

		// Token: 0x040006EB RID: 1771
		protected CheckBox cbIsEnabled;

		// Token: 0x040006EC RID: 1772
		protected TextBox txtMaxSendCount;

		// Token: 0x040006ED RID: 1773
		protected Button btnSubmit;

		// Token: 0x040006EE RID: 1774
		protected HiddenField hidSchoolId;

		// Token: 0x040006EF RID: 1775
		protected HiddenField hidChildSchool;

		// Token: 0x040006F0 RID: 1776
		protected HiddenField hid_old_DomainName;
	}
}
