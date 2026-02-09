using System;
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
	// Token: 0x0200008E RID: 142
	public class sms_config_list : AdminCommonJC
	{
		// Token: 0x06000362 RID: 866 RVA: 0x0003BFDC File Offset: 0x0003A1DC
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.RoleLevel.Contains(1.ToString()))
			{
				throw new Exception("只有省级以上管理员才有此权限!");
			}
			this.GetArea();
			if (!base.IsPostBack)
			{
				this.BindData();
				return;
			}
		}

		// Token: 0x06000363 RID: 867 RVA: 0x0003C01F File Offset: 0x0003A21F
		protected override void OnLoadComplete(EventArgs e)
		{
			base.InitControlAuthority(this);
		}

		// Token: 0x06000364 RID: 868 RVA: 0x0003C028 File Offset: 0x0003A228
		private void BindData()
		{
			string where = this.GetWhere();
			this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount("SMS_Config a", where, null);
			DataSet list = GetRecordByPageOrder.GetList("SMS_Config a left join BM_Areas b on a.ColumnId=b.ColumnID", this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, "a.*,b.AreaName", where, "b.ColumnDepth,a.ColumnId", null);
			this.gvConfigs.DataSource = list;
			this.gvConfigs.DataBind();
		}

		// Token: 0x06000365 RID: 869 RVA: 0x0003C098 File Offset: 0x0003A298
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
			return stringBuilder.ToString();
		}

		// Token: 0x06000366 RID: 870 RVA: 0x0003C140 File Offset: 0x0003A340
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

		// Token: 0x06000367 RID: 871 RVA: 0x0003C5F4 File Offset: 0x0003A7F4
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
					YunEdu.Model.SMS_Config model = this.bll_SmsConfig.GetModel(new Guid(this.gvConfigs.DataKeys[gridViewRow.RowIndex][0].ToString()));
					if (model != null && !this.bll_SmsConfig.Delete(model.Id))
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

		// Token: 0x06000368 RID: 872 RVA: 0x0003C6F8 File Offset: 0x0003A8F8
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.BindData();
		}

		// Token: 0x06000369 RID: 873 RVA: 0x0003C700 File Offset: 0x0003A900
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.BindData();
		}

		// Token: 0x040006F1 RID: 1777
		private YunEdu.Model.BM_Areas modelArea = new YunEdu.Model.BM_Areas();

		// Token: 0x040006F2 RID: 1778
		private YunEdu.BLL.BM_Areas bllArea = new YunEdu.BLL.BM_Areas();

		// Token: 0x040006F3 RID: 1779
		private YunEdu.BLL.SMS_Config bll_SmsConfig = new YunEdu.BLL.SMS_Config();

		// Token: 0x040006F4 RID: 1780
		protected HtmlForm form1;

		// Token: 0x040006F5 RID: 1781
		protected Panel pnlAdminTop;

		// Token: 0x040006F6 RID: 1782
		protected Panel pnlArea;

		// Token: 0x040006F7 RID: 1783
		protected Panel pnlSchool;

		// Token: 0x040006F8 RID: 1784
		protected DropDownList S1;

		// Token: 0x040006F9 RID: 1785
		protected DropDownList S2;

		// Token: 0x040006FA RID: 1786
		protected DropDownList S3;

		// Token: 0x040006FB RID: 1787
		protected DropDownList ddlChildSchool;

		// Token: 0x040006FC RID: 1788
		protected Button btnSearch;

		// Token: 0x040006FD RID: 1789
		protected CustomValidator CustomValidator1;

		// Token: 0x040006FE RID: 1790
		protected GridView gvConfigs;

		// Token: 0x040006FF RID: 1791
		protected Panel pnlPage;

		// Token: 0x04000700 RID: 1792
		protected AspNetPager AspNetPager1;

		// Token: 0x04000701 RID: 1793
		protected Panel pnlButtons;

		// Token: 0x04000702 RID: 1794
		protected Button btnDel;

		// Token: 0x04000703 RID: 1795
		protected HtmlInputButton btnAdd;

		// Token: 0x04000704 RID: 1796
		protected HiddenField hidSchoolId;

		// Token: 0x04000705 RID: 1797
		protected HiddenField hidChildSchool;
	}
}
