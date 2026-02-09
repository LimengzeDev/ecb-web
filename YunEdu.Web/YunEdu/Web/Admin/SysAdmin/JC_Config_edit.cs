using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Xml;
using JsonHelper;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Common.DEncrypt;
using YunEdu.Model;

namespace YunEdu.Web.Admin.SysAdmin
{
	// Token: 0x020001D1 RID: 465
	public class JC_Config_edit : AdminCommonJC
	{
		// Token: 0x06000D83 RID: 3459 RVA: 0x00124160 File Offset: 0x00122360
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
			if (base.IsPostBack)
			{
				return;
			}
			CodeTable.BindRadioButtonList(this.rbtlFaceModule, typeof(CodeTable.FaceModule));
			if (this._id != Guid.Empty)
			{
				this.ddlVersion.SelectedValue = "3.0";
				this.chkIsEnableWelcome.Visible = true;
				this.chkIsEnableWelcome.Enabled = true;
				this.ShowInfo(this._id);
				return;
			}
			this.txtRegisterCode.Text = this.GenerateRegisterCode();
		}

		// Token: 0x06000D84 RID: 3460 RVA: 0x00124298 File Offset: 0x00122498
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

		// Token: 0x06000D85 RID: 3461 RVA: 0x0012474C File Offset: 0x0012294C
		private void ShowInfo(Guid id)
		{
			this.modelConfig = this.bllConfig.GetModel(id);
			this.txtSystemName.Text = this.modelConfig.SystemName;
			this.txtDomainName.Text = DESEncrypt.Decrypt(this.modelConfig.DomainName, "Xue@Yun%66");
			this.hid_old_DomainName.Value = this.modelConfig.DomainName;
			this.txtRegisterCode.Text = this.modelConfig.RegisterCode;
			this.hidSchoolId.Value = this.modelConfig.AreaId.ToString();
			this.chkIsEnabledModifyPwd.Checked = this.modelConfig.IsEnabledModifyPwd;
			if (this.modelConfig.UseVersion == "4.0")
			{
				this.ddlVersion.SelectedValue = this.modelConfig.UseVersion;
				this.chkIsEnableWelcome.Visible = false;
				this.chkIsEnableWelcome.Enabled = false;
			}
			else
			{
				this.ddlVersion.SelectedValue = "3.0";
				this.chkIsEnableWelcome.Visible = true;
				this.chkIsEnableWelcome.Enabled = true;
			}
			this.chkIsEnableWelcome.Checked = this.modelConfig.IsEnableWelcome;
			this.lblArea.Visible = true;
			this.pnlArea.Visible = false;
			this.txtApi.Text = this.modelConfig.ApiUrl;
			this.chkIsCreateDefaultDept.Visible = false;
			this.modelArea = this.bllArea.GetModel(this.modelConfig.AreaId);
			if (this.modelArea != null)
			{
				this.lblArea.Text = this.modelArea.AreaName;
				if (this.modelArea.IsSchool > 0)
				{
					this.lblSchools.Text = this.modelArea.AreaName;
				}
				else
				{
					this.hidSchools.Value = this.modelConfig.SchoolIds;
					this.HiddenField1.Value = this.modelArea.ColumnID.ToString();
				}
			}
			if (this.modelConfig.FaceModule <= 0)
			{
				this.rbtlFaceModule.SelectedValue = 1.ToString();
				return;
			}
			this.rbtlFaceModule.SelectedValue = this.modelConfig.FaceModule.ToString();
			switch ((CodeTable.FaceModule)Enum.Parse(typeof(CodeTable.FaceModule), this.modelConfig.FaceModule.ToString()))
			{
			case CodeTable.FaceModule.Baidu:
			case CodeTable.FaceModule.Arc:
				this.txtFaceConfig.Text = this.modelConfig.BaiduFace;
				return;
			case CodeTable.FaceModule.HK:
				this.txtFaceConfig.Text = this.modelConfig.HKFace;
				return;
			default:
				return;
			}
		}

		// Token: 0x06000D86 RID: 3462 RVA: 0x00124A08 File Offset: 0x00122C08
		protected void btnSubmit_Click(object sender, EventArgs e)
		{
			string s = string.Empty;
			string text = string.Empty;
			string text2 = string.Empty;
			string schoolIds = string.Empty;
			if (!string.IsNullOrEmpty(this.hidChildSchool.Value))
			{
				s = this.hidChildSchool.Value;
			}
			else if (!string.IsNullOrEmpty(this.hidSchoolId.Value))
			{
				s = this.hidSchoolId.Value;
			}
			if (!string.IsNullOrEmpty(this.hidSchools.Value))
			{
				schoolIds = this.hidSchools.Value.Substring(0, this.hidSchools.Value.Length - 1);
			}
			text = DESEncrypt.Encrypt(this.txtDomainName.Text.Trim().TrimEnd(new char[]
			{
				'/'
			}).ToLower(), "Xue@Yun%66");
			text2 = this.txtSystemName.Text.Trim();
			if (this._act == CodeTable.ActionType.Edit.ToString())
			{
				this.modelConfig = this.bllConfig.GetModel(this._id);
			}
			this.modelArea = this.bllArea.GetModel(int.Parse(s));
			this.modelConfig.AreaId = this.modelArea.ColumnID;
			this.modelConfig.AreaPath = this.modelArea.ColumnPath;
			this.modelConfig.SystemName = text2;
			this.modelConfig.DomainName = text;
			this.modelConfig.RegisterCode = this.txtRegisterCode.Text.Trim();
			this.modelConfig.IsEnabled = true;
			this.modelConfig.IsEnabledModifyPwd = this.chkIsEnabledModifyPwd.Checked;
			this.modelConfig.IsEnableWelcome = this.chkIsEnableWelcome.Checked;
			this.modelConfig.UseVersion = this.ddlVersion.SelectedValue;
			this.modelConfig.ApiUrl = this.txtApi.Text.Replace("http://", "").Replace("https://", "").Replace("/", "");
			this.modelConfig.SchoolIds = schoolIds;
			this.modelConfig.FaceModule = int.Parse(this.rbtlFaceModule.SelectedValue);
			switch (this.modelConfig.FaceModule)
			{
			case 1:
			case 3:
				this.modelConfig.BaiduFace = this.txtFaceConfig.Text.Trim();
				break;
			case 2:
				this.modelConfig.HKFace = this.txtFaceConfig.Text.Trim();
				break;
			}
			if (this._act == CodeTable.ActionType.Add.ToString())
			{
				if (this.bllConfig.GetRecordCount(string.Format(" DomainName='{0}' ", text)) > 0)
				{
					MessageBox.ResponseScript(this, "parent.layer.msg('域名已经使用，请重新输入!' );");
					return;
				}
				if (this.bllConfig.GetRecordCount(string.Format(" AreaId={0} and  DomainName='{0}' ", this.modelConfig.AreaId, text)) > 0)
				{
					MessageBox.ResponseScript(this, "parent.layer.msg('当前学校已存在配置!' );");
					return;
				}
				this.bllConfig.Add(this.modelConfig);
				if (this.chkIsCreateSystemRole.Checked)
				{
					this.CreateSysRole(this.modelArea.ColumnID, this.modelArea.ColumnDepth, this.modelArea.ColumnPath);
				}
				if (this.chkIsCreateDefaultDept.Checked)
				{
					this.CreateDefaultDepts(this.modelArea.ColumnID, this.modelArea.ColumnPath);
				}
			}
			else
			{
				if (this.bllConfig.GetRecordCount(string.Format(" DomainName='{0}' and DomainName<>'{1}' ", text, this.hid_old_DomainName.Value)) > 0)
				{
					MessageBox.ResponseScript(this, "parent.layer.msg('域名已经使用，请重新输入!' );");
					return;
				}
				if (this.bllConfig.GetRecordCount(string.Format(" AreaId={0} and  DomainName='{0}'  and DomainName<>'{1}' ", this.modelConfig.AreaId, text, this.hid_old_DomainName.Value)) > 0)
				{
					MessageBox.ResponseScript(this, "parent.layer.msg('当前学校已存在配置!' );");
					return;
				}
				this.modelConfig.ID = this._id;
				if (this.bllConfig.Update(this.modelConfig))
				{
					XmlDocument xmlDocument = new XmlDocument();
					xmlDocument.Load(base.Server.MapPath("/config/site.config.xml"));
					XmlElement documentElement = xmlDocument.DocumentElement;
					XmlNode xmlNode = documentElement.SelectSingleNode(string.Format("/config/Area[@configId='{0}']", this._id.ToString().ToLower()));
					if (xmlNode != null)
					{
						XmlElement xmlElement = (XmlElement)xmlNode;
						xmlElement.SetAttribute("domain", text);
						xmlElement.SetAttribute("name", text2);
						xmlDocument.Save(base.Server.MapPath("/config/site.config.xml"));
					}
					if (this.chkIsCreateSystemRole.Checked)
					{
						this.CreateSysRole(this.modelArea.ColumnID, this.modelArea.ColumnDepth, this.modelArea.ColumnPath);
					}
				}
			}
			if (this.modelConfig.ApiUrl.Length > 0)
			{
				try
				{
					new RequestHelper().RequestWithPost("http://" + this.modelConfig.ApiUrl + "/api/face.ashx?action=GroupAdd", "groupId=BP_" + this.modelConfig.AreaId, "application/x-www-form-urlencoded");
				}
				catch (Exception)
				{
				}
			}
			MessageBox.ResponseScript(this, "parent.layer.msg('操作成功!' );CloseBox(true);");
		}

		// Token: 0x06000D87 RID: 3463 RVA: 0x00124F5C File Offset: 0x0012315C
		private void CreateSysRole(int columnId, int columnDepth, string columnPath)
		{
			YunEdu.BLL.aspnet_RolesAuthorityDefault aspnet_RolesAuthorityDefault = new YunEdu.BLL.aspnet_RolesAuthorityDefault();
			DataSet list = aspnet_RolesAuthorityDefault.GetList(0, " RoleDepth>=" + columnDepth, "RoleDepth,IsSys desc");
			DataSet list2 = this.bllArea.GetList(0, string.Concat(new object[]
			{
				"  ColumnPath+'|' like '",
				columnPath,
				"|%' and ColumnDepth>=",
				columnDepth
			}), "");
			if (list2 != null && list2.Tables[0].Rows.Count > 0 && list != null && list.Tables[0].Rows.Count > 0)
			{
				foreach (object obj in list2.Tables[0].Rows)
				{
					DataRow dataRow = (DataRow)obj;
					if ((int)dataRow["ColumnDepth"] < 4)
					{
						DataRow[] array = list.Tables[0].Select("RoleDepth=" + dataRow["ColumnDepth"].ToString());
						if (array != null && array.Length > 0)
						{
							foreach (DataRow dr_roles in array)
							{
								this.CreateRoleBatch(dataRow, dr_roles);
							}
						}
					}
					else
					{
						DataRow[] array3 = list.Tables[0].Select("RoleDepth>=" + dataRow["ColumnDepth"].ToString());
						if (array3 != null && array3.Length > 0)
						{
							foreach (DataRow dr_roles2 in array3)
							{
								this.CreateRoleBatch(dataRow, dr_roles2);
							}
						}
					}
				}
			}
		}

		// Token: 0x06000D88 RID: 3464 RVA: 0x00125150 File Offset: 0x00123350
		private bool CreateRoleBatch(DataRow dr_area, DataRow dr_roles)
		{
			YunEdu.Model.aspnet_RolesAuthority aspnet_RolesAuthority = new YunEdu.Model.aspnet_RolesAuthority();
			aspnet_RolesAuthority.AppId = AdminCommonJC.ApplicationId;
			aspnet_RolesAuthority.ColumnID = (int)dr_area["ColumnID"];
			aspnet_RolesAuthority.ColumnPath = dr_area["ColumnPath"].ToString();
			aspnet_RolesAuthority.ColumnDepth = (int)dr_roles["RoleDepth"];
			aspnet_RolesAuthority.AppStr = dr_roles["AppStr"].ToString();
			aspnet_RolesAuthority.ModuleStr = dr_roles["ModuleStr"].ToString();
			aspnet_RolesAuthority.ModuleStrWelcome = dr_roles["ModuleStrWelcome"].ToString();
			aspnet_RolesAuthority.ModuleStrWelcomeSchool = dr_roles["ModuleStrWelcomeSchool"].ToString();
			aspnet_RolesAuthority.LastEditBy = Guid.Parse(base.UserId);
			bool isSub = false;
			if (dr_roles["IsSys"].ToString() != "1")
			{
				isSub = true;
			}
			YunEdu.BLL.aspnet_Roles aspnet_Roles = new YunEdu.BLL.aspnet_Roles();
			return aspnet_Roles.CreateRoleBatch(aspnet_RolesAuthority, dr_roles["RoleName"].ToString(), dr_roles["Description"].ToString(), isSub);
		}

		// Token: 0x06000D89 RID: 3465 RVA: 0x00125268 File Offset: 0x00123468
		private void CreateDefaultDepts(int columnId, string columnPath)
		{
			XMLDoc xmldoc = new XMLDoc();
			xmldoc.FilePath = base.Server.MapPath("/config/System.config");
			xmldoc.OpenXML();
			string xmlNodeValue = xmldoc.GetXmlNodeValue("/system/defaultDepts");
			List<JC_Config_edit.DefaultDept> deptList = Json.JsonToObject<List<JC_Config_edit.DefaultDept>>(xmlNodeValue);
			this.CreateDepts(deptList, 0, columnId, columnPath);
		}

		// Token: 0x06000D8A RID: 3466 RVA: 0x001252B4 File Offset: 0x001234B4
		private void CreateDepts(List<JC_Config_edit.DefaultDept> deptList, int parentId, int columnId, string columnPath)
		{
			if (deptList != null && deptList.Count > 0)
			{
				YunEdu.BLL.JC_Department jc_Department = new YunEdu.BLL.JC_Department();
				foreach (JC_Config_edit.DefaultDept defaultDept in deptList)
				{
					YunEdu.Model.JC_Department jc_Department2 = new YunEdu.Model.JC_Department();
					jc_Department2.DeptName = defaultDept.deptName;
					jc_Department2.ParentId = new int?(parentId);
					jc_Department2.ColumnId = new int?(columnId);
					jc_Department2.Columnpath = columnPath;
					jc_Department2.DeptPhone = "";
					jc_Department2.DeptDesc = "";
					jc_Department2.ChildsNum = new int?(defaultDept.childs.Count);
					int parentId2 = 0;
					if (jc_Department.Add(jc_Department2, ref parentId2))
					{
						this.CreateDepts(defaultDept.childs, parentId2, columnId, columnPath);
					}
				}
			}
		}

		// Token: 0x06000D8B RID: 3467 RVA: 0x00125398 File Offset: 0x00123598
		private string GenerateRegisterCode()
		{
			return Guid.NewGuid().ToString();
		}

		// Token: 0x06000D8C RID: 3468 RVA: 0x001253B8 File Offset: 0x001235B8
		protected void ddlVersion_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (this.ddlVersion.SelectedValue == "4.0")
			{
				this.chkIsEnableWelcome.Visible = false;
				this.chkIsEnableWelcome.Enabled = false;
				return;
			}
			this.chkIsEnableWelcome.Visible = true;
			this.chkIsEnableWelcome.Enabled = true;
		}

		// Token: 0x04001D17 RID: 7447
		private YunEdu.BLL.BM_Areas bllArea = new YunEdu.BLL.BM_Areas();

		// Token: 0x04001D18 RID: 7448
		private YunEdu.Model.BM_Areas modelArea = new YunEdu.Model.BM_Areas();

		// Token: 0x04001D19 RID: 7449
		private YunEdu.BLL.JC_Config bllConfig = new YunEdu.BLL.JC_Config();

		// Token: 0x04001D1A RID: 7450
		private YunEdu.Model.JC_Config modelConfig = new YunEdu.Model.JC_Config();

		// Token: 0x04001D1B RID: 7451
		private string _act = CodeTable.ActionType.Add.ToString();

		// Token: 0x04001D1C RID: 7452
		private Guid _id;

		// Token: 0x04001D1D RID: 7453
		protected HtmlForm form1;

		// Token: 0x04001D1E RID: 7454
		protected Panel pnlArea;

		// Token: 0x04001D1F RID: 7455
		protected Panel pnlSchool;

		// Token: 0x04001D20 RID: 7456
		protected DropDownList S1;

		// Token: 0x04001D21 RID: 7457
		protected DropDownList S2;

		// Token: 0x04001D22 RID: 7458
		protected DropDownList S3;

		// Token: 0x04001D23 RID: 7459
		protected DropDownList ddlChildSchool;

		// Token: 0x04001D24 RID: 7460
		protected Label lblArea;

		// Token: 0x04001D25 RID: 7461
		protected TextBox txtSystemName;

		// Token: 0x04001D26 RID: 7462
		protected RequiredFieldValidator RequiredFieldValidator4;

		// Token: 0x04001D27 RID: 7463
		protected TextBox txtDomainName;

		// Token: 0x04001D28 RID: 7464
		protected RequiredFieldValidator RequiredFieldValidator3;

		// Token: 0x04001D29 RID: 7465
		protected TextBox txtApi;

		// Token: 0x04001D2A RID: 7466
		protected TextBox txtRegisterCode;

		// Token: 0x04001D2B RID: 7467
		protected RequiredFieldValidator RequiredFieldValidator2;

		// Token: 0x04001D2C RID: 7468
		protected Label lblSchools;

		// Token: 0x04001D2D RID: 7469
		protected HiddenField hidSchools;

		// Token: 0x04001D2E RID: 7470
		protected CheckBox chkIsEnabledModifyPwd;

		// Token: 0x04001D2F RID: 7471
		protected CheckBox chkIsCreateSystemRole;

		// Token: 0x04001D30 RID: 7472
		protected CheckBox chkIsCreateDefaultDept;

		// Token: 0x04001D31 RID: 7473
		protected RadioButtonList rbtlFaceModule;

		// Token: 0x04001D32 RID: 7474
		protected TextBox txtFaceConfig;

		// Token: 0x04001D33 RID: 7475
		protected DropDownList ddlVersion;

		// Token: 0x04001D34 RID: 7476
		protected CheckBox chkIsEnableWelcome;

		// Token: 0x04001D35 RID: 7477
		protected HiddenField HiddenField1;

		// Token: 0x04001D36 RID: 7478
		protected Button btnSubmit;

		// Token: 0x04001D37 RID: 7479
		protected HiddenField hidSchoolId;

		// Token: 0x04001D38 RID: 7480
		protected HiddenField hidChildSchool;

		// Token: 0x04001D39 RID: 7481
		protected HiddenField hid_old_DomainName;

		// Token: 0x020001D2 RID: 466
		private class DefaultDept
		{
			// Token: 0x1700006B RID: 107
			// (get) Token: 0x06000D8E RID: 3470 RVA: 0x00125460 File Offset: 0x00123660
			// (set) Token: 0x06000D8F RID: 3471 RVA: 0x00125468 File Offset: 0x00123668
			public string deptId { get; set; }

			// Token: 0x1700006C RID: 108
			// (get) Token: 0x06000D90 RID: 3472 RVA: 0x00125471 File Offset: 0x00123671
			// (set) Token: 0x06000D91 RID: 3473 RVA: 0x00125479 File Offset: 0x00123679
			public string deptName { get; set; }

			// Token: 0x1700006D RID: 109
			// (get) Token: 0x06000D92 RID: 3474 RVA: 0x00125482 File Offset: 0x00123682
			// (set) Token: 0x06000D93 RID: 3475 RVA: 0x0012548A File Offset: 0x0012368A
			public string parentId { get; set; }

			// Token: 0x04001D3A RID: 7482
			public List<JC_Config_edit.DefaultDept> childs = new List<JC_Config_edit.DefaultDept>();
		}
	}
}
