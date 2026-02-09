using System;
using System.Web.Security;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace YunEdu.Web.Admin.sms
{
	// Token: 0x02000097 RID: 151
	public class sms_user_config_edit : AdminCommonJC
	{
		// Token: 0x060003A6 RID: 934 RVA: 0x00040F0C File Offset: 0x0003F10C
		protected void Page_Load(object sender, EventArgs e)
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
			if (!base.IsPostBack && this._id != Guid.Empty)
			{
				this.ShowInfo(this._id);
			}
		}

		// Token: 0x060003A7 RID: 935 RVA: 0x00040FD0 File Offset: 0x0003F1D0
		private void ShowInfo(Guid id)
		{
			this.model_user_config = this.bll_user_config.GetModel(id);
			if (this.model_user_config != null)
			{
				this.hidSchoolId.Value = this.model_user_config.ColumnId.ToString();
				this.modelArea = this.bllArea.GetModel(this.model_user_config.ColumnId);
				if (this.modelArea != null)
				{
					this.lblArea.Text = this.modelArea.AreaName;
				}
				this.lblUser.Text = this.model_user_config.Name;
				this.txtMaxSendCount.Text = this.model_user_config.MaxCount.ToString();
				this.pnlUser.Visible = false;
				this.lblUser.Visible = true;
				this.pnlArea.Visible = false;
				this.lblArea.Visible = true;
			}
		}

		// Token: 0x060003A8 RID: 936 RVA: 0x000410BC File Offset: 0x0003F2BC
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

		// Token: 0x060003A9 RID: 937 RVA: 0x00041570 File Offset: 0x0003F770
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
			this.modelArea = this.bllArea.GetModel(int.Parse(s));
			int value = 0;
			if (!int.TryParse(this.txtMaxSendCount.Text.Trim(), out value))
			{
				MessageBox.Show(this, "每天短信数量限制请填写有效正整数！");
				return;
			}
			string text = string.Empty;
			if (this._act == CodeTable.ActionType.Edit.ToString())
			{
				this.model_user_config = this.bll_user_config.GetModel(this._id);
				this.model_user_config.MaxCount = new int?(value);
				this.bll_user_config.Update(this.model_user_config);
				text = "编辑成功！";
			}
			else if (this._act == CodeTable.ActionType.Add.ToString())
			{
				if (string.IsNullOrEmpty(this.hidUserNames.Value))
				{
					MessageBox.Show(this, "请选择要配置的用户！");
					return;
				}
				int num = 0;
				int num2 = 0;
				int num3 = 0;
				string[] array = this.hidUserNames.Value.Split(new char[]
				{
					','
				});
				foreach (string text2 in array)
				{
					if (!string.IsNullOrEmpty(text2))
					{
						num++;
						MembershipUser user = Membership.GetUser(text2);
						if (user != null)
						{
							Guid guid = new Guid(user.ProviderUserKey.ToString());
							if (this.bll_user_config.GetRecordCount("UserId='" + guid + "'") > 0)
							{
								num2++;
							}
							else
							{
								this.model_user_config = new YunEdu.Model.SMS_User_Config();
								this.model_user_config.ColumnId = this.modelArea.ColumnID;
								this.model_user_config.ColumnPath = this.modelArea.ColumnPath;
								this.model_user_config.MaxCount = new int?(value);
								this.model_user_config.CreatorUserId = new Guid(base.UserId);
								this.model_user_config.Name = this.bll_user.GetCName(guid);
								this.model_user_config.UserId = guid;
								this.model_user_config.UserName = user.UserName;
								this.model_user_config.CreateTime = new DateTime?(DateTime.Now);
								this.bll_user_config.Add(this.model_user_config);
								num3++;
							}
						}
					}
				}
				text = "成功保存" + num3.ToString() + "条配置";
				if (num2 > 0)
				{
					text = text + "，有" + num2.ToString() + "个用户已经存在配置！";
				}
			}
			base.ClientScript.RegisterClientScriptBlock(base.GetType(), "close", "<script>alert('" + text + "');closeEdit('refresh');</script>");
		}

		// Token: 0x04000755 RID: 1877
		private YunEdu.BLL.BM_Areas bllArea = new YunEdu.BLL.BM_Areas();

		// Token: 0x04000756 RID: 1878
		private YunEdu.Model.BM_Areas modelArea = new YunEdu.Model.BM_Areas();

		// Token: 0x04000757 RID: 1879
		private YunEdu.BLL.SMS_User_Config bll_user_config = new YunEdu.BLL.SMS_User_Config();

		// Token: 0x04000758 RID: 1880
		private YunEdu.Model.SMS_User_Config model_user_config = new YunEdu.Model.SMS_User_Config();

		// Token: 0x04000759 RID: 1881
		private YunEdu.BLL.aspnet_Users bll_user = new YunEdu.BLL.aspnet_Users();

		// Token: 0x0400075A RID: 1882
		private string _act = CodeTable.ActionType.Add.ToString();

		// Token: 0x0400075B RID: 1883
		private Guid _id;

		// Token: 0x0400075C RID: 1884
		protected HtmlForm form1;

		// Token: 0x0400075D RID: 1885
		protected Panel pnlArea;

		// Token: 0x0400075E RID: 1886
		protected Panel pnlSchool;

		// Token: 0x0400075F RID: 1887
		protected DropDownList S1;

		// Token: 0x04000760 RID: 1888
		protected DropDownList S2;

		// Token: 0x04000761 RID: 1889
		protected DropDownList S3;

		// Token: 0x04000762 RID: 1890
		protected DropDownList ddlChildSchool;

		// Token: 0x04000763 RID: 1891
		protected Label lblArea;

		// Token: 0x04000764 RID: 1892
		protected Panel pnlUser;

		// Token: 0x04000765 RID: 1893
		protected TextBox txtUser;

		// Token: 0x04000766 RID: 1894
		protected RequiredFieldValidator RequiredFieldValidator1;

		// Token: 0x04000767 RID: 1895
		protected Label lblUser;

		// Token: 0x04000768 RID: 1896
		protected TextBox txtMaxSendCount;

		// Token: 0x04000769 RID: 1897
		protected RequiredFieldValidator RequiredFieldValidator2;

		// Token: 0x0400076A RID: 1898
		protected Button btnSubmit;

		// Token: 0x0400076B RID: 1899
		protected HiddenField hidSchoolId;

		// Token: 0x0400076C RID: 1900
		protected HiddenField hidChildSchool;

		// Token: 0x0400076D RID: 1901
		protected HiddenField hidUserNames;
	}
}
