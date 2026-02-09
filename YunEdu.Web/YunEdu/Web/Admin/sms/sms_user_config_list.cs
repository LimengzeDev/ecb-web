using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Wuqi.Webdiyer;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace YunEdu.Web.Admin.sms
{
	// Token: 0x02000098 RID: 152
	public class sms_user_config_list : AdminCommonJC
	{
		// Token: 0x060003AB RID: 939 RVA: 0x000418C4 File Offset: 0x0003FAC4
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.RoleLevel.Contains(1.ToString()))
			{
				throw new Exception("您没有权限!");
			}
			this.GetArea();
			if (!base.IsPostBack)
			{
				this.BindData();
				return;
			}
		}

		// Token: 0x060003AC RID: 940 RVA: 0x00041907 File Offset: 0x0003FB07
		protected override void OnLoadComplete(EventArgs e)
		{
			base.InitControlAuthority(this);
		}

		// Token: 0x060003AD RID: 941 RVA: 0x00041910 File Offset: 0x0003FB10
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

		// Token: 0x060003AE RID: 942 RVA: 0x00041DC4 File Offset: 0x0003FFC4
		private void BindData()
		{
			string where = this.GetWhere();
			this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount("SMS_User_Config a left join BM_Areas b on a.ColumnId=b.ColumnID", where, null);
			DataSet list = GetRecordByPageOrder.GetList("SMS_User_Config a left join BM_Areas b on a.ColumnId=b.ColumnID", this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, "a.*,b.AreaName", where, "b.ColumnDepth,a.ColumnId", null);
			this.gvConfigs.DataSource = list;
			this.gvConfigs.DataBind();
		}

		// Token: 0x060003AF RID: 943 RVA: 0x00041E34 File Offset: 0x00040034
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
					stringBuilder.Append("a.ColumnPath like '" + this.modelArea.ColumnPath + "%'");
				}
			}
			if (!string.IsNullOrEmpty(this.txtSearch.Text.Trim()))
			{
				if (stringBuilder.Length > 0)
				{
					stringBuilder.Append(" and ");
				}
				string text2 = DataSecurity.FilteSQLStr(this.txtSearch.Text.Trim());
				stringBuilder.Append(string.Concat(new string[]
				{
					" a.UserName like '",
					text2,
					"%' or a.Name like '",
					text2,
					"%'"
				}));
			}
			return stringBuilder.ToString();
		}

		// Token: 0x060003B0 RID: 944 RVA: 0x00041F4F File Offset: 0x0004014F
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.BindData();
		}

		// Token: 0x060003B1 RID: 945 RVA: 0x00041F58 File Offset: 0x00040158
		protected void btnDel_Click(object sender, EventArgs e)
		{
			int num = 0;
			int num2 = 0;
			foreach (object obj in this.gvConfigs.Rows)
			{
				GridViewRow gridViewRow = (GridViewRow)obj;
				CheckBox checkBox = (CheckBox)gridViewRow.FindControl("chkItem1");
				if (checkBox != null && checkBox.Checked)
				{
					num2++;
					YunEdu.Model.SMS_User_Config model = this.bll_user_config.GetModel(new Guid(this.gvConfigs.DataKeys[gridViewRow.RowIndex][0].ToString()));
					if (model != null && !this.bll_user_config.Delete(model.Id))
					{
						num++;
					}
				}
			}
			if (num2 == 0)
			{
				MessageBox.Show(this, "请选择要删除的记录！");
				return;
			}
			if (num == 0)
			{
				MessageBox.Show(this, "删除成功！");
			}
			else
			{
				MessageBox.Show(this, "删除失败！");
			}
			this.BindData();
		}

		// Token: 0x060003B2 RID: 946 RVA: 0x0004205C File Offset: 0x0004025C
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.BindData();
		}

		// Token: 0x060003B3 RID: 947 RVA: 0x00042064 File Offset: 0x00040264
		protected void btnBatch_Click(object sender, EventArgs e)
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
			if (!string.IsNullOrEmpty(text))
			{
				this.modelArea = this.bllArea.GetModel(int.Parse(text));
				YunEdu.Model.SMS_Config model = this.bll_config.GetModel(this.modelArea.ColumnID, this.modelArea.ColumnPath);
				if (model != null && model.MaxSendCount != null)
				{
					List<YunEdu.Model.aspnet_Membership> modelList = this.bll_membership.GetModelList("ColumnID=" + text);
					using (List<YunEdu.Model.aspnet_Membership>.Enumerator enumerator = modelList.GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							YunEdu.Model.aspnet_Membership aspnet_Membership = enumerator.Current;
							if (!string.IsNullOrEmpty(this.bll_user.GetCName(aspnet_Membership.UserId)))
							{
								YunEdu.Model.SMS_User_Config sms_User_Config = new YunEdu.Model.SMS_User_Config();
								sms_User_Config.ColumnId = this.modelArea.ColumnID;
								sms_User_Config.ColumnPath = this.modelArea.ColumnPath;
								sms_User_Config.MaxCount = model.MaxSendCount;
								sms_User_Config.CreatorUserId = new Guid(base.UserId);
								sms_User_Config.Name = this.bll_user.GetCName(aspnet_Membership.UserId);
								sms_User_Config.UserId = aspnet_Membership.UserId;
								sms_User_Config.CreateTime = new DateTime?(DateTime.Now);
								this.bll_user_config.Add(sms_User_Config);
							}
						}
						return;
					}
				}
				MessageBox.Show(this, "当前学校未配置短信模块或未设置发送次数限制！");
			}
		}

		// Token: 0x0400076E RID: 1902
		private YunEdu.Model.BM_Areas modelArea = new YunEdu.Model.BM_Areas();

		// Token: 0x0400076F RID: 1903
		private YunEdu.BLL.BM_Areas bllArea = new YunEdu.BLL.BM_Areas();

		// Token: 0x04000770 RID: 1904
		private YunEdu.BLL.SMS_User_Config bll_user_config = new YunEdu.BLL.SMS_User_Config();

		// Token: 0x04000771 RID: 1905
		private YunEdu.BLL.aspnet_Membership bll_membership = new YunEdu.BLL.aspnet_Membership();

		// Token: 0x04000772 RID: 1906
		private YunEdu.BLL.SMS_Config bll_config = new YunEdu.BLL.SMS_Config();

		// Token: 0x04000773 RID: 1907
		private YunEdu.BLL.aspnet_Users bll_user = new YunEdu.BLL.aspnet_Users();

		// Token: 0x04000774 RID: 1908
		protected HtmlForm form1;

		// Token: 0x04000775 RID: 1909
		protected Panel pnlAdminTop;

		// Token: 0x04000776 RID: 1910
		protected Panel pnlArea;

		// Token: 0x04000777 RID: 1911
		protected Panel pnlSchool;

		// Token: 0x04000778 RID: 1912
		protected DropDownList S1;

		// Token: 0x04000779 RID: 1913
		protected DropDownList S2;

		// Token: 0x0400077A RID: 1914
		protected DropDownList S3;

		// Token: 0x0400077B RID: 1915
		protected DropDownList ddlChildSchool;

		// Token: 0x0400077C RID: 1916
		protected TextBox txtSearch;

		// Token: 0x0400077D RID: 1917
		protected Button btnSearch;

		// Token: 0x0400077E RID: 1918
		protected CustomValidator CustomValidator1;

		// Token: 0x0400077F RID: 1919
		protected GridView gvConfigs;

		// Token: 0x04000780 RID: 1920
		protected Panel pnlPage;

		// Token: 0x04000781 RID: 1921
		protected AspNetPager AspNetPager1;

		// Token: 0x04000782 RID: 1922
		protected Panel pnlButtons;

		// Token: 0x04000783 RID: 1923
		protected Button btnDel;

		// Token: 0x04000784 RID: 1924
		protected HtmlInputButton btnAdd;

		// Token: 0x04000785 RID: 1925
		protected Button btnBatch;

		// Token: 0x04000786 RID: 1926
		protected HiddenField hidSchoolId;

		// Token: 0x04000787 RID: 1927
		protected HiddenField hidChildSchool;
	}
}
