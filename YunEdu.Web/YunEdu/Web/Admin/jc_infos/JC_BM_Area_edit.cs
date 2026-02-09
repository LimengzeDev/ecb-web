using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web.Security;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Newtonsoft.Json;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Common.DEncrypt;
using YunEdu.Model;
using YunEdu.Weixin.Utilities;

namespace YunEdu.Web.Admin.jc_infos
{
	// Token: 0x02000052 RID: 82
	public class JC_BM_Area_edit : AdminCommonJC
	{
		// Token: 0x060001D5 RID: 469 RVA: 0x0001E35C File Offset: 0x0001C55C
		protected void Page_Load(object sender, EventArgs e)
		{
			if (string.IsNullOrEmpty(base.Request.QueryString["id"]))
			{
				throw new Exception("参数不合法");
			}
			this._parentColumnId = int.Parse(base.Request.QueryString["id"]);
			if (!base.IsPostBack)
			{
				this.SetParentInfo();
				return;
			}
		}

		// Token: 0x060001D6 RID: 470 RVA: 0x0001E3C0 File Offset: 0x0001C5C0
		private void SetParentInfo()
		{
			if (this._parentColumnId > 0)
			{
				this.modelArea = this.bllArea.GetModel(this._parentColumnId);
				if (this.modelArea != null)
				{
					this.lblParentArea.Text = this.modelArea.AreaName;
					this.hidParentArea.Value = this.modelArea.ColumnID.ToString();
				}
			}
		}

		// Token: 0x060001D7 RID: 471 RVA: 0x0001E42C File Offset: 0x0001C62C
		protected void btnSubmit_Click(object sender, EventArgs e)
		{
			YunEdu.BLL.aspnet_Roles aspnet_Roles = new YunEdu.BLL.aspnet_Roles();
			YunEdu.BLL.aspnet_UsersInRoles aspnet_UsersInRoles = new YunEdu.BLL.aspnet_UsersInRoles();
			YunEdu.BLL.aspnet_Users aspnet_Users = new YunEdu.BLL.aspnet_Users();
			YunEdu.BLL.aspnet_Membership aspnet_Membership = new YunEdu.BLL.aspnet_Membership();
			MembershipUser membershipUser = null;
			Guid userId = Guid.Empty;
			this.modelArea = null;
			YunEdu.Model.aspnet_Roles aspnet_Roles2 = null;
			YunEdu.Model.aspnet_UsersInRoles aspnet_UsersInRoles2 = null;
			try
			{
				if (string.IsNullOrEmpty(this.txtAreaCode.Text.Trim()))
				{
					MessageBox.ResponseScript(this, "layer.msg('请正确填写行政区划代码!');");
				}
				else if (string.IsNullOrEmpty(this.txtAreaName.Text.Trim()))
				{
					MessageBox.ResponseScript(this, "layer.msg('请填写地区名称!');");
				}
				else
				{
					YunEdu.Model.BM_Areas model = this.bllArea.GetModel(this._parentColumnId);
					string[] source = new YunEdu.BLL.aspnet_Roles().GetRoleLevel(model.UserId).Split(new char[]
					{
						','
					});
					JC_BM_Area_edit.RoleLevelEntity roleLevelEntity = null;
					if (source.Contains(1.ToString()))
					{
						roleLevelEntity = new JC_BM_Area_edit.RoleLevelEntity
						{
							Name = CodeTable.AdminRoleLevel.CityAdmin.ToString(),
							Value = 2,
							Description = EnumDescription.GetDescription(CodeTable.AdminRoleLevel.CityAdmin)
						};
						if (this.txtAreaCode.Text.Trim().Length != 6)
						{
							MessageBox.ResponseScript(this, "layer.msg('添加市级地区，请填写6位行政区划代码!');");
							return;
						}
					}
					if (source.Contains(2.ToString()))
					{
						roleLevelEntity = new JC_BM_Area_edit.RoleLevelEntity
						{
							Name = CodeTable.AdminRoleLevel.CountyAdmin.ToString(),
							Value = 3,
							Description = EnumDescription.GetDescription(CodeTable.AdminRoleLevel.CountyAdmin)
						};
						if (this.txtAreaCode.Text.Trim().Length != 6)
						{
							MessageBox.ResponseScript(this, "layer.msg('添加县级地区，请填写6位行政区划代码!');");
							return;
						}
					}
					if (roleLevelEntity == null)
					{
						MessageBox.ResponseScript(this, "layer.msg('未找到指定区域角色信息!');");
					}
					else
					{
						string text = string.Empty;
						if (this.txtAreaCode.Text.Trim().Length == 6)
						{
							text = string.Format("{0}000000", this.txtAreaCode.Text.Trim());
						}
						else
						{
							text = string.Format("{0}0000", this.txtAreaCode.Text.Trim());
						}
						membershipUser = Membership.GetUser(text);
						if (membershipUser != null)
						{
							MessageBox.ResponseScript(this, "layer.msg('填写的地区已经创建!');");
						}
						else
						{
							string text2 = "Aa123456";
							membershipUser = Membership.CreateUser(text, text2);
							userId = new Guid(membershipUser.ProviderUserKey.ToString());
							this.modelArea = new YunEdu.Model.BM_Areas();
							this.modelArea.ParentID = new int?(model.ColumnID);
							this.modelArea.AreaPwd = "";
							this.modelArea.UserName = text;
							this.modelArea.Address = this.txtAddress.Text.Trim();
							this.modelArea.AreaComment = this.txtComment.Text.Trim();
							this.modelArea.AreaCode = this.txtAreaCode.Text.Trim();
							this.modelArea.AreaId = text;
							this.modelArea.UserId = userId;
							this.modelArea.AreaName = this.txtAreaName.Text.Trim();
							this.modelArea.IsSchool = 0;
							this.modelArea.IsSub = new int?(0);
							this.modelArea.Postcode = this.txtMailCode.Text.Trim();
							this.modelArea.Phone = this.txtPhone.Text.Trim();
							this.modelArea.HigherDepartments = "";
							this.modelArea.SchoolProperties = "";
							this.modelArea.SchoolPeriod = "";
							this.modelArea.Location = "";
							int columnID = this.bllArea.Add(this.modelArea);
							this.modelArea = this.bllArea.GetModel(columnID);
							YunEdu.Model.aspnet_Membership model2 = aspnet_Membership.GetModel(userId);
							model2.ColumnID = this.modelArea.ColumnID;
							model2.ColumnPath = this.modelArea.ColumnPath;
							model2.DPassword = DESEncrypt.Encrypt(text2, "t@oZh1#888~");
							model2.CName = this.modelArea.AreaName;
							model2.UserName = text;
							aspnet_Membership.Update(model2);
							aspnet_Roles2 = aspnet_Roles.GetModel(roleLevelEntity.Name, this.modelArea.ColumnID);
							if (aspnet_Roles2 == null)
							{
								Guid roleId = Guid.NewGuid();
								aspnet_Roles2 = new YunEdu.Model.aspnet_Roles();
								aspnet_Roles2.ApplicationId = AdminCommonJC.ApplicationId;
								aspnet_Roles2.RoleId = roleId;
								aspnet_Roles2.ColumnID = this.modelArea.ColumnID;
								aspnet_Roles2.ColumnPath = this.modelArea.ColumnPath;
								aspnet_Roles2.RoleName = roleLevelEntity.Name;
								aspnet_Roles2.LoweredRoleName = roleLevelEntity.Name.ToLower();
								aspnet_Roles2.Description = roleLevelEntity.Description;
								aspnet_Roles2.ColumnDepth = roleLevelEntity.Value;
								aspnet_Roles.Add(aspnet_Roles2);
							}
							aspnet_UsersInRoles2 = new YunEdu.Model.aspnet_UsersInRoles();
							aspnet_UsersInRoles2.RoleId = aspnet_Roles2.RoleId;
							aspnet_UsersInRoles2.UserId = userId;
							aspnet_UsersInRoles2.ColumnID = aspnet_Roles2.ColumnID;
							aspnet_UsersInRoles2.ColumnDepth = aspnet_Roles2.ColumnDepth;
							aspnet_UsersInRoles2.ColumnPath = aspnet_Roles2.ColumnPath;
							aspnet_UsersInRoles.Add(aspnet_UsersInRoles2);
							model.ChildNum++;
							this.bllArea.Update(model);
							MessageBox.ResponseScript(this, "ShowMessage(true,'添加成功！','/admin/jc_infos/JC_SchoolInfos_list.aspx?MenuId=" + base.Request.QueryString["MenuId"] + "')");
						}
					}
				}
			}
			catch (Exception ex)
			{
				if (membershipUser != null)
				{
					if (aspnet_Roles2 != null && aspnet_Roles2.RoleId != Guid.Empty)
					{
						if (aspnet_UsersInRoles2 != null)
						{
							aspnet_UsersInRoles.Delete(new Guid(membershipUser.ProviderUserKey.ToString()), aspnet_Roles2.RoleId, aspnet_UsersInRoles2.ColumnID);
						}
						aspnet_Roles.Delete(AdminCommonJC.ApplicationId, aspnet_Roles2.RoleId, aspnet_Roles2.ColumnID);
					}
					if (this.modelArea != null)
					{
						this.bllArea.Delete(this.modelArea.ColumnID);
					}
					aspnet_Membership.Delete(userId);
					aspnet_Users.Delete(AdminCommonJC.ApplicationName, userId);
				}
				MessageBox.ResponseScript(this, "layer.msg(\"添加失败：" + ex.Message + "!\");");
			}
		}

		// Token: 0x060001D8 RID: 472 RVA: 0x0001EBC8 File Offset: 0x0001CDC8
		private void SyncAddAreaToOtherSystem(YunEdu.Model.BM_Areas model)
		{
			YunEdu.BLL.OAuth_Config oauth_Config = new YunEdu.BLL.OAuth_Config();
			YunEdu.Model.OAuth_Config modelByDomain = oauth_Config.GetModelByDomain(base.Request.Url.Authority.ToLower());
			if (modelByDomain != null)
			{
				YunEdu.BLL.OAuth_WebSites oauth_WebSites = new YunEdu.BLL.OAuth_WebSites();
				DataSet list = oauth_WebSites.GetList("ConfigID='" + modelByDomain.ConfigID + "' and SiteName='JCJS'");
				if (list.Tables[0].Rows.Count > 0)
				{
					YunEdu.Model.OAuth_WebSites oauth_WebSites2 = oauth_WebSites.DataTableToList(list.Tables[0])[0];
					var value = new
					{
						oauth_WebSites2.AppKey,
						oauth_WebSites2.AppSecret
					};
					string str = DESEncrypt.Encrypt(JsonConvert.SerializeObject(value), "Xue@Yun%66");
					string siteDomain = oauth_WebSites2.SiteDomain;
					if (siteDomain != "")
					{
						string url = siteDomain + (siteDomain.EndsWith("/") ? "" : "/") + "api/Area.ashx?action=add&access_token=" + str;
						Dictionary<string, object> dictionary = new Dictionary<string, object>();
						dictionary.Add("AreaName", model.AreaName);
						dictionary.Add("AreaCode", model.AreaCode);
						dictionary.Add("ColumnID", model.ColumnID.ToString());
						dictionary.Add("ColumnPath", model.ColumnPath);
						dictionary.Add("ColumnDepth", model.ColumnDepth.ToString());
						dictionary.Add("ColumnOrder", model.ColumnOrder.ToString());
						dictionary.Add("ParentID", model.ParentID.Value.ToString());
						try
						{
							CommonHttpUtility.HttpPost<string>(url, JsonConvert.SerializeObject(dictionary));
						}
						catch (Exception)
						{
						}
					}
				}
			}
		}

		// Token: 0x04000350 RID: 848
		private int _parentColumnId;

		// Token: 0x04000351 RID: 849
		private YunEdu.BLL.BM_Areas bllArea = new YunEdu.BLL.BM_Areas();

		// Token: 0x04000352 RID: 850
		private YunEdu.Model.BM_Areas modelArea = new YunEdu.Model.BM_Areas();

		// Token: 0x04000353 RID: 851
		protected HtmlForm form1;

		// Token: 0x04000354 RID: 852
		protected Label lblParentArea;

		// Token: 0x04000355 RID: 853
		protected HiddenField hidParentArea;

		// Token: 0x04000356 RID: 854
		protected TextBox txtAreaName;

		// Token: 0x04000357 RID: 855
		protected RequiredFieldValidator RequiredFieldValidator2;

		// Token: 0x04000358 RID: 856
		protected TextBox txtAreaCode;

		// Token: 0x04000359 RID: 857
		protected RequiredFieldValidator RequiredFieldValidator1;

		// Token: 0x0400035A RID: 858
		protected TextBox txtAddress;

		// Token: 0x0400035B RID: 859
		protected TextBox txtMailCode;

		// Token: 0x0400035C RID: 860
		protected TextBox txtPhone;

		// Token: 0x0400035D RID: 861
		protected TextBox txtComment;

		// Token: 0x0400035E RID: 862
		protected Button btnSubmit;

		// Token: 0x02000053 RID: 83
		private class RoleLevelEntity
		{
			// Token: 0x17000024 RID: 36
			// (get) Token: 0x060001DA RID: 474 RVA: 0x0001EDC2 File Offset: 0x0001CFC2
			// (set) Token: 0x060001DB RID: 475 RVA: 0x0001EDCA File Offset: 0x0001CFCA
			public string Name { get; set; }

			// Token: 0x17000025 RID: 37
			// (get) Token: 0x060001DC RID: 476 RVA: 0x0001EDD3 File Offset: 0x0001CFD3
			// (set) Token: 0x060001DD RID: 477 RVA: 0x0001EDDB File Offset: 0x0001CFDB
			public string Description { get; set; }

			// Token: 0x17000026 RID: 38
			// (get) Token: 0x060001DE RID: 478 RVA: 0x0001EDE4 File Offset: 0x0001CFE4
			// (set) Token: 0x060001DF RID: 479 RVA: 0x0001EDEC File Offset: 0x0001CFEC
			public int Value { get; set; }
		}
	}
}
