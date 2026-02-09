using System;
using System.IO;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using WXZB.BLL;
using WXZB.Common;
using WXZB.Model;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Common.DEncrypt;
using YunEdu.Model;

namespace WXZB.Web
{
	// Token: 0x02000004 RID: 4
	public class Qyreg : Page
	{
		// Token: 0x06000009 RID: 9 RVA: 0x000033DC File Offset: 0x000015DC
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.IsPostBack)
			{
				this.init();
			}
		}

		// Token: 0x0600000A RID: 10 RVA: 0x00003400 File Offset: 0x00001600
		private void init()
		{
			this.RegCity.DataSource = (this.City.DataSource = this.bllBM_Areas.GetList(0, "ParentID='1' AND IsSub=0", "ColumnOrder"));
			this.RegCity.DataTextField = (this.City.DataTextField = "AreaName");
			this.RegCity.DataValueField = (this.City.DataValueField = "ColumnID");
			this.RegCity.DataBind();
			this.City.DataBind();
			this.RegCounty.DataSource = (this.County.DataSource = this.bllBM_Areas.GetList(0, "ParentID='" + this.City.SelectedValue + "' AND IsSub=0", "ColumnOrder"));
			this.RegCounty.DataTextField = (this.County.DataTextField = "AreaName");
			this.RegCounty.DataValueField = (this.County.DataValueField = "ColumnID");
			this.RegCounty.DataBind();
			this.County.DataBind();
		}

		// Token: 0x0600000B RID: 11 RVA: 0x00003538 File Offset: 0x00001738
		protected void SaveFrom_Click(object sender, EventArgs e)
		{
			int num = 0;
			YunEdu.Model.BM_Areas bm_Areas = new YunEdu.Model.BM_Areas();
			if (string.IsNullOrEmpty(this.AcctName.Text.Trim()) || !DataValidator.IsValidUserName(this.AcctName.Text.Trim()) || new YunEdu.BLL.aspnet_Users().GetListCount("UserName='" + this.AcctName.Text.Trim() + "'") > 0)
			{
				this.AcctName.Focus();
				MessageBox.ResponseScript(this, "layer.alert('请检查注册帐号格式是否错误', { icon: 7 });");
			}
			else if (string.IsNullOrEmpty(this.ConfirmPwd.Text.Trim()) || this.ConfirmPwd.Text.Trim().Length < 6 || this.ConfirmPwd.Text.Trim().Length > 16 || this.ConfirmPwd.Text.Trim() != this.Pwd.Text.Trim())
			{
				MessageBox.ResponseScript(this, "layer.alert('请检查密码格式是否错误', { icon: 7 });");
			}
			else if (string.IsNullOrEmpty(this.hidRegColumn.Value) || !int.TryParse(this.hidRegColumn.Value, out num) || (bm_Areas = this.bllBM_Areas.GetModel(num)) == null || bm_Areas.ColumnDepth != 3)
			{
				MessageBox.ResponseScript(this, "layer.alert('请检查企业注册地存在错误', { icon: 7 });");
			}
			else
			{
				num = 0;
				if (string.IsNullOrEmpty(this.hidColumn.Value) || !int.TryParse(this.hidColumn.Value, out num) || this.bllBM_Areas.GetListCount("ColumnDepth=3 AND IsSub=0 AND ColumnId=" + num) == 0)
				{
					MessageBox.ResponseScript(this, "layer.alert('请检查企业所在地存在错误', { icon: 7 });");
				}
				else if (string.IsNullOrEmpty(this.CompanyName.Text.Trim()) || new WXZB.BLL.ZB_Companiess().GetRecordCount("Name='" + this.CompanyName.Text.Trim() + "'") > 0)
				{
					this.CompanyName.Focus();
					MessageBox.ResponseScript(this, "layer.alert('企业名称不能为空或已存在', { icon: 7 });");
				}
				else if (string.IsNullOrEmpty(this.LegalPerson.Text))
				{
					this.LegalPerson.Focus();
					MessageBox.ResponseScript(this, "layer.alert('法人代表不能为空', { icon: 7 });");
				}
				else if (new WXZB.BLL.ZB_Companiess().GetRecordCount("OrgCode='" + this.OrganizationCode.Text.Trim() + "'") > 0)
				{
					this.OrganizationCode.Focus();
					MessageBox.ResponseScript(this, "layer.alert('组织机构代码不能为空或已存在', { icon: 7 });");
				}
				else if (string.IsNullOrEmpty(this.CName.Text))
				{
					this.CName.Focus();
					MessageBox.ResponseScript(this, "layer.alert('联系人不能为空', { icon: 7 });");
				}
				else if (string.IsNullOrEmpty(this.MobilePhone.Text) || !DataValidator.IsNumber(this.MobilePhone.Text))
				{
					this.MobilePhone.Focus();
					MessageBox.ResponseScript(this, "layer.alert('请输入正确手机号码', { icon: 7 });");
				}
				else if (new YunEdu.BLL.aspnet_Membership().GetRecordCount("MobilePhone='" + DESEncrypt.Encrypt(this.MobilePhone.Text) + "'") > 0)
				{
					this.MobilePhone.Focus();
					MessageBox.ResponseScript(this, "layer.alert('该手机号已被其他用户绑定', { icon: 7,title:\"手机号码\" });");
				}
				else if (this.rbtnSzhy.SelectedValue == "true" && !this.checkFileImg(this.ThreeInOne))
				{
					MessageBox.ResponseScript(this, "layer.alert('请上传正确的图片格式', { icon: 7,title:\"三证合一照片\" });");
				}
				else if (this.rbtnSzhy.SelectedValue != "true" && !this.checkFileImg(this.OrgCode))
				{
					MessageBox.ResponseScript(this, "layer.alert('请上传正确的图片格式', { icon: 7,title: \"组织机构代码证\" });");
				}
				else if (this.rbtnSzhy.SelectedValue != "true" && !this.checkFileImg(this.BusinessLicense))
				{
					MessageBox.ResponseScript(this, "layer.alert('请上传正确的图片格式', { icon: 7,title: \"营业执照\" });");
				}
				else
				{
					WXZB.Model.ZB_Companiess zb_Companiess = new WXZB.Model.ZB_Companiess();
					zb_Companiess.RegAddress = num;
					zb_Companiess.ColumnId = bm_Areas.ColumnID;
					zb_Companiess.ColumnPath = bm_Areas.ColumnPath;
					zb_Companiess.UserName = this.AcctName.Text.Trim();
					zb_Companiess.Name = this.CompanyName.Text.Trim();
					zb_Companiess.CorporateRepresentative = this.LegalPerson.Text;
					zb_Companiess.OrgCode = this.OrganizationCode.Text.Trim();
					zb_Companiess.ContactPhone = this.ContactPhone.Text;
					zb_Companiess.Address = this.Address.Text;
					zb_Companiess.ContactUserCName = this.CName.Text;
					zb_Companiess.MobilePhone = this.MobilePhone.Text;
					zb_Companiess.CreateTime = new DateTime?(DateTime.Now);
					zb_Companiess.Id = Guid.NewGuid();
					MembershipUser membershipUser = Membership.CreateUser(zb_Companiess.UserName, this.ConfirmPwd.Text.Trim());
					if (membershipUser != null)
					{
						zb_Companiess.UserId = new Guid(membershipUser.ProviderUserKey.ToString());
						try
						{
							YunEdu.BLL.aspnet_UsersInRoles aspnet_UsersInRoles = new YunEdu.BLL.aspnet_UsersInRoles();
							YunEdu.BLL.aspnet_Roles aspnet_Roles = new YunEdu.BLL.aspnet_Roles();
							YunEdu.Model.aspnet_Roles model = aspnet_Roles.GetModel(AdminCommonJC.ApplicationId, "QyAdmin", 0);
							if (model != null)
							{
								aspnet_UsersInRoles.Add(new YunEdu.Model.aspnet_UsersInRoles
								{
									RoleId = model.RoleId,
									UserId = zb_Companiess.UserId,
									ColumnID = model.ColumnID,
									ColumnDepth = model.ColumnDepth,
									ColumnPath = model.ColumnPath
								});
								YunEdu.Model.aspnet_Membership model2 = this.bllAspnet_Membership.GetModel(zb_Companiess.UserId);
								model2.ColumnID = bm_Areas.ColumnID;
								model2.ColumnPath = bm_Areas.ColumnPath;
								model2.DPassword = DESEncrypt.Encrypt(this.ConfirmPwd.Text.Trim(), "t@oZh1#888~");
								model2.CName = zb_Companiess.Name;
								model2.MobilePhone = DESEncrypt.Encrypt(zb_Companiess.MobilePhone);
								model2.IsLockedOut = true;
								this.bllAspnet_Membership.Update(model2);
							}
							else
							{
								this.bllAspnet_Users.Delete(AdminCommonJC.ApplicationName, zb_Companiess.UserId);
								MessageBox.ResponseScript(this, "layer.alert('系统丢失角色！请联系管理员.', { icon: 2, title: \"系统提示\" });");
							}
						}
						catch
						{
							this.bllAspnet_Users.Delete(AdminCommonJC.ApplicationName, zb_Companiess.UserId);
							MessageBox.ResponseScript(this, "layer.alert('网络错误,请重新注册帐号', { icon: 2, title: \"系统提示\" });");
						}
					}
					if (this.bllAspnet_Membership.Exists(zb_Companiess.UserId))
					{
						string directory = CodeTable.GetDirectory(zb_Companiess.ColumnPath, zb_Companiess.UserName, CodeTable.FileType.images);
						string text = base.Server.MapPath(directory);
						if (!Directory.Exists(text))
						{
							Directory.CreateDirectory(text);
						}
						try
						{
							if (this.rbtnSzhy.SelectedValue == "true")
							{
								string str = DateTime.Now.ToString("yyyyMMddHHmmssfff") + this.ThreeInOne.FileName.Substring(this.ThreeInOne.FileName.LastIndexOf(".")).ToLower();
								zb_Companiess.ThreeInOneImg = directory + str;
								this.ThreeInOne.SaveAs(text + str);
							}
							else
							{
								string str2 = DateTime.Now.ToString("yyyyMMddHHmmssfff") + "_org" + this.OrgCode.FileName.Substring(this.OrgCode.FileName.LastIndexOf(".")).ToLower();
								string str3 = DateTime.Now.ToString("yyyyMMddHHmmssfff") + "_bul" + this.BusinessLicense.FileName.Substring(this.BusinessLicense.FileName.LastIndexOf(".")).ToLower();
								zb_Companiess.OrgCodeImg = directory + str2;
								zb_Companiess.BusinessLicenceImg = directory + str3;
								this.OrgCode.SaveAs(text + str2);
								this.BusinessLicense.SaveAs(text + str3);
							}
						}
						catch
						{
							this.bllAspnet_Users.Delete(AdminCommonJC.ApplicationName, zb_Companiess.UserId);
							if (!string.IsNullOrEmpty(zb_Companiess.ThreeInOneImg) && File.Exists(base.Server.MapPath(zb_Companiess.ThreeInOneImg)))
							{
								File.Delete(base.Server.MapPath(zb_Companiess.ThreeInOneImg));
							}
							if (!string.IsNullOrEmpty(zb_Companiess.OrgCodeImg) && File.Exists(base.Server.MapPath(zb_Companiess.OrgCodeImg)))
							{
								File.Delete(base.Server.MapPath(zb_Companiess.OrgCodeImg));
							}
							if (!string.IsNullOrEmpty(zb_Companiess.BusinessLicenceImg) && File.Exists(base.Server.MapPath(zb_Companiess.BusinessLicenceImg)))
							{
								File.Delete(base.Server.MapPath(zb_Companiess.BusinessLicenceImg));
							}
							zb_Companiess = null;
							MessageBox.ResponseScript(this, "layer.alert('网络错误,请重新上传文件', { icon: 2, title: \"系统提示\" });");
						}
						if (zb_Companiess != null && new WXZB.BLL.ZB_Companiess().Add(zb_Companiess))
						{
							base.Response.Redirect("msg.aspx?t=reg_success");
						}
					}
				}
			}
		}

		// Token: 0x0600000C RID: 12 RVA: 0x00003F68 File Offset: 0x00002168
		private bool checkFileImg(FileUpload fileUpload)
		{
			bool result;
			if (!fileUpload.HasFile)
			{
				result = false;
			}
			else
			{
				FileExtension[] fileEx = new FileExtension[]
				{
					FileExtension.BMP,
					FileExtension.JPG,
					FileExtension.PNG,
					FileExtension.GIF
				};
				result = FileValidation.IsAllowedExtension(fileUpload, fileEx);
			}
			return result;
		}

		// Token: 0x04000018 RID: 24
		private YunEdu.BLL.BM_Areas bllBM_Areas = new YunEdu.BLL.BM_Areas();

		// Token: 0x04000019 RID: 25
		private YunEdu.BLL.aspnet_Membership bllAspnet_Membership = new YunEdu.BLL.aspnet_Membership();

		// Token: 0x0400001A RID: 26
		private YunEdu.BLL.aspnet_Users bllAspnet_Users = new YunEdu.BLL.aspnet_Users();

		// Token: 0x0400001B RID: 27
		protected HtmlForm order_form;

		// Token: 0x0400001C RID: 28
		protected TextBox AcctName;

		// Token: 0x0400001D RID: 29
		protected TextBox Pwd;

		// Token: 0x0400001E RID: 30
		protected TextBox ConfirmPwd;

		// Token: 0x0400001F RID: 31
		protected TextBox CompanyName;

		// Token: 0x04000020 RID: 32
		protected TextBox LegalPerson;

		// Token: 0x04000021 RID: 33
		protected TextBox OrganizationCode;

		// Token: 0x04000022 RID: 34
		protected RadioButtonList rbtnSzhy;

		// Token: 0x04000023 RID: 35
		protected TextBox hidThreeInOne;

		// Token: 0x04000024 RID: 36
		protected FileUpload ThreeInOne;

		// Token: 0x04000025 RID: 37
		protected TextBox hidOrgCode;

		// Token: 0x04000026 RID: 38
		protected FileUpload OrgCode;

		// Token: 0x04000027 RID: 39
		protected TextBox hidBusinessLicence;

		// Token: 0x04000028 RID: 40
		protected FileUpload BusinessLicense;

		// Token: 0x04000029 RID: 41
		protected TextBox ContactPhone;

		// Token: 0x0400002A RID: 42
		protected DropDownList RegCity;

		// Token: 0x0400002B RID: 43
		protected DropDownList RegCounty;

		// Token: 0x0400002C RID: 44
		protected HiddenField hidRegColumn;

		// Token: 0x0400002D RID: 45
		protected DropDownList City;

		// Token: 0x0400002E RID: 46
		protected DropDownList County;

		// Token: 0x0400002F RID: 47
		protected HiddenField hidColumn;

		// Token: 0x04000030 RID: 48
		protected TextBox Address;

		// Token: 0x04000031 RID: 49
		protected TextBox CName;

		// Token: 0x04000032 RID: 50
		protected TextBox MobilePhone;

		// Token: 0x04000033 RID: 51
		protected Button SaveFrom;
	}
}
