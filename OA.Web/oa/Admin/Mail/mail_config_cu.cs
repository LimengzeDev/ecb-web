using System;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using OA.BLL;
using OA.Common;
using OA.Model;
using YunEdu.Authority;

namespace OA.Web.oa.Admin.Mail
{
	// Token: 0x02000074 RID: 116
	public class mail_config_cu : AdminCommonJC
	{
		// Token: 0x060002A6 RID: 678 RVA: 0x00035998 File Offset: 0x00033B98
		protected void Page_Load(object sender, EventArgs e)
		{
			if (base.Request.QueryString["id"] != null)
			{
				this.id = base.Request.QueryString["id"];
			}
			this.GetArea();
			if (!base.IsPostBack && !string.IsNullOrEmpty(this.id))
			{
				this.Show();
			}
		}

		// Token: 0x060002A7 RID: 679 RVA: 0x000359F8 File Offset: 0x00033BF8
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
			bool isEdit = true;
			string[] array = columnPath.Split(new char[]
			{
				'|'
			});
			this.bllArea.BindAreaDropDown(this.S1, "", base.IsPostBack, "", "请选择市", "", isEdit);
			this.bllArea.BindAreaDropDown(this.S2, "", base.IsPostBack, "", "请选择县区", "", isEdit);
			this.bllArea.BindAreaDropDown(this.S3, "", base.IsPostBack, "", "请选择学校", "", isEdit);
			this.bllArea.BindAreaDropDown(this.ddlChildSchool, "", base.IsPostBack, "", "请选择附属学校", "", isEdit);
			switch (array.Length)
			{
			case 1:
				this.bllArea.BindAreaDropDown(this.S1, array[0], base.IsPostBack, "", "请选择市", "", isEdit);
				return;
			case 2:
				this.bllArea.BindAreaDropDown(this.S1, array[0], base.IsPostBack, array[1], "请选择市", "", isEdit);
				this.bllArea.BindAreaDropDown(this.S2, array[1], base.IsPostBack, "", "请选择县区", "", isEdit);
				return;
			case 3:
				this.bllArea.BindAreaDropDown(this.S1, array[0], base.IsPostBack, array[1], "请选择市", "", isEdit);
				this.bllArea.BindAreaDropDown(this.S2, array[1], base.IsPostBack, array[2], "请选择县区", "", isEdit);
				this.bllArea.BindAreaDropDown(this.S3, array[2], base.IsPostBack, "", "请选择学校", "", isEdit);
				return;
			case 4:
				this.bllArea.BindAreaDropDown(this.S1, array[0], base.IsPostBack, array[1], "请选择市", "", isEdit);
				this.bllArea.BindAreaDropDown(this.S2, array[1], base.IsPostBack, array[2], "请选择县区", "", isEdit);
				this.bllArea.BindAreaDropDown(this.S3, array[2], base.IsPostBack, array[3], "请选择学校", "", isEdit);
				this.bllArea.BindAreaDropDown(this.ddlChildSchool, array[3], base.IsPostBack, "", "请选择学校", "", isEdit);
				if (this.ddlChildSchool.Items.Count > 1)
				{
					this.ddlChildSchool.Visible = true;
					this.ddlChildSchool.Items.Insert(1, new ListItem(this.S3.SelectedItem.Text, array[3]));
					if (!string.IsNullOrEmpty(this.hidSchoolId.Value))
					{
						this.ddlChildSchool.SelectedValue = this.hidSchoolId.Value;
						return;
					}
				}
				break;
			case 5:
				this.bllArea.BindAreaDropDown(this.S1, array[0], base.IsPostBack, array[1], "请选择市", "", isEdit);
				this.bllArea.BindAreaDropDown(this.S2, array[1], base.IsPostBack, array[2], "请选择县区", "", isEdit);
				this.bllArea.BindAreaDropDown(this.S3, array[2], base.IsPostBack, array[3], "请选择学校", "", isEdit);
				this.ddlChildSchool.Visible = true;
				this.bllArea.BindAreaDropDown(this.ddlChildSchool, array[3], base.IsPostBack, array[4], "请选择附属学校", "", isEdit);
				this.ddlChildSchool.Items.Insert(1, new ListItem(this.S3.SelectedItem.Text, array[3]));
				break;
			default:
				return;
			}
		}

		// Token: 0x060002A8 RID: 680 RVA: 0x00035E90 File Offset: 0x00034090
		private void Show()
		{
			OA.Model.OA_MailConfig model = new OA.BLL.OA_MailConfig().GetModel(new Guid(this.id));
			new OA.BLL.BM_Areas().GetModel(model.ColumnID.Value);
			this.txtFileSize.Text = model.FileSize.ToString();
			this.txtMailSize.Text = model.MailSize.ToString();
			this.txtType.Text = model.FileType;
			this.hidSchoolId.Value = model.ColumnID.ToString();
			this.modelArea = this.bllArea.GetModel(Convert.ToInt32(model.ColumnID));
			string str = " and IsDelete=0";
			string[] array = this.modelArea.ColumnPath.Split(new char[]
			{
				'|'
			});
			this.bllArea.BindColumnList("ColumnDepth=3 and parentId=" + array[1] + str, 2, this.S2, this.bllArea.GetModel(base.modelAreaUser.ColumnID).ParentID.ToString(), true, "请选择县区");
			this.bllArea.BindColumnList("ColumnDepth>=4 and parentId=" + array[2] + str, 3, this.S3, base.modelAreaUser.ColumnID.ToString(), true, "请选择学校");
			this.S1.SelectedValue = array[1];
			this.S2.SelectedValue = array[2];
			this.S3.SelectedValue = array[3];
			if (this.modelArea.ColumnDepth > 4)
			{
				this.bllArea.BindColumnList("ColumnDepth=5 and parentId=" + array[3] + str, 5, this.ddlChildSchool, array[4], true, "==请选择附属学校==");
				this.ddlChildSchool.SelectedValue = model.ColumnID.ToString();
				this.ddlChildSchool.Visible = true;
			}
		}

		// Token: 0x060002A9 RID: 681 RVA: 0x000360B4 File Offset: 0x000342B4
		protected void btnSubmit_Click(object sender, EventArgs e)
		{
			OA.Model.OA_MailConfig oa_MailConfig = new OA.Model.OA_MailConfig();
			oa_MailConfig.FileType = this.txtType.Text.Trim();
			oa_MailConfig.FileSize = new decimal?(int.Parse(this.txtFileSize.Text));
			oa_MailConfig.MailSize = new decimal?(int.Parse(this.txtMailSize.Text));
			if (!string.IsNullOrEmpty(this.hidSchoolId.Value))
			{
				oa_MailConfig.ColumnID = new int?(int.Parse(this.hidSchoolId.Value));
				OA.Model.BM_Areas model = new OA.BLL.BM_Areas().GetModel(oa_MailConfig.ColumnID.Value);
				oa_MailConfig.ColumnPath = ((model != null) ? model.ColumnPath : string.Empty);
			}
			if (!string.IsNullOrEmpty(this.id))
			{
				oa_MailConfig.ID = new Guid(this.id);
				new OA.BLL.OA_MailConfig().Update(oa_MailConfig);
				return;
			}
			if (new OA.BLL.OA_MailConfig().GetRecordCount("ColumnID='" + oa_MailConfig.ColumnID + "'") > 0)
			{
				MessageBox.Show(this, "新增失败！学校已存在数据！", "提示", "error");
				return;
			}
			new OA.BLL.OA_MailConfig().Add(oa_MailConfig);
		}

		// Token: 0x040005D6 RID: 1494
		private string id = string.Empty;

		// Token: 0x040005D7 RID: 1495
		private OA.Model.BM_Areas modelArea = new OA.Model.BM_Areas();

		// Token: 0x040005D8 RID: 1496
		private OA.BLL.BM_Areas bllArea = new OA.BLL.BM_Areas();

		// Token: 0x040005D9 RID: 1497
		protected HtmlForm form1;

		// Token: 0x040005DA RID: 1498
		protected DropDownList S1;

		// Token: 0x040005DB RID: 1499
		protected DropDownList S2;

		// Token: 0x040005DC RID: 1500
		protected DropDownList S3;

		// Token: 0x040005DD RID: 1501
		protected DropDownList ddlChildSchool;

		// Token: 0x040005DE RID: 1502
		protected HiddenField hidSchoolId;

		// Token: 0x040005DF RID: 1503
		protected TextBox txtType;

		// Token: 0x040005E0 RID: 1504
		protected TextBox txtFileSize;

		// Token: 0x040005E1 RID: 1505
		protected TextBox txtMailSize;

		// Token: 0x040005E2 RID: 1506
		protected CustomValidator CustomValidator1;

		// Token: 0x040005E3 RID: 1507
		protected Button btnSubmit;
	}
}
