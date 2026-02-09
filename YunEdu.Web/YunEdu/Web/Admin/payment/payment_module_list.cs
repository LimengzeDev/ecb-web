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

namespace YunEdu.Web.Admin.payment
{
	// Token: 0x0200008B RID: 139
	public class payment_module_list : AdminCommonJC
	{
		// Token: 0x06000349 RID: 841 RVA: 0x0003AA5C File Offset: 0x00038C5C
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

		// Token: 0x0600034A RID: 842 RVA: 0x0003AA9F File Offset: 0x00038C9F
		protected override void OnLoadComplete(EventArgs e)
		{
			base.InitControlAuthority(this);
		}

		// Token: 0x0600034B RID: 843 RVA: 0x0003AAA8 File Offset: 0x00038CA8
		private void BindData()
		{
			string where = this.GetWhere();
			this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount("Payment_Module a", where, null);
			DataSet list = GetRecordByPageOrder.GetList("Payment_Module a left join BM_Areas b on a.ColumnId=b.ColumnID", this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, "a.*,b.AreaName", where, "ModuleCode", null);
			this.gvConfigs.DataSource = list;
			this.gvConfigs.DataBind();
		}

		// Token: 0x0600034C RID: 844 RVA: 0x0003AB18 File Offset: 0x00038D18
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

		// Token: 0x0600034D RID: 845 RVA: 0x0003ABC0 File Offset: 0x00038DC0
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

		// Token: 0x0600034E RID: 846 RVA: 0x0003B074 File Offset: 0x00039274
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
					YunEdu.Model.Payment_Module model = this.bll_payment.GetModel(new Guid(this.gvConfigs.DataKeys[gridViewRow.RowIndex][0].ToString()));
					if (model != null && !this.bll_payment.Delete(model.Id))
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
			this.BindData();
		}

		// Token: 0x0600034F RID: 847 RVA: 0x0003B180 File Offset: 0x00039380
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.BindData();
		}

		// Token: 0x06000350 RID: 848 RVA: 0x0003B188 File Offset: 0x00039388
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.BindData();
		}

		// Token: 0x040006BC RID: 1724
		private YunEdu.Model.BM_Areas modelArea = new YunEdu.Model.BM_Areas();

		// Token: 0x040006BD RID: 1725
		private YunEdu.BLL.BM_Areas bllArea = new YunEdu.BLL.BM_Areas();

		// Token: 0x040006BE RID: 1726
		private YunEdu.BLL.Payment_Module bll_payment = new YunEdu.BLL.Payment_Module();

		// Token: 0x040006BF RID: 1727
		protected HtmlForm form1;

		// Token: 0x040006C0 RID: 1728
		protected Panel pnlAdminTop;

		// Token: 0x040006C1 RID: 1729
		protected Panel pnlArea;

		// Token: 0x040006C2 RID: 1730
		protected Panel pnlSchool;

		// Token: 0x040006C3 RID: 1731
		protected DropDownList S1;

		// Token: 0x040006C4 RID: 1732
		protected DropDownList S2;

		// Token: 0x040006C5 RID: 1733
		protected DropDownList S3;

		// Token: 0x040006C6 RID: 1734
		protected DropDownList ddlChildSchool;

		// Token: 0x040006C7 RID: 1735
		protected Button btnSearch;

		// Token: 0x040006C8 RID: 1736
		protected GridView gvConfigs;

		// Token: 0x040006C9 RID: 1737
		protected Panel pnlPage;

		// Token: 0x040006CA RID: 1738
		protected AspNetPager AspNetPager1;

		// Token: 0x040006CB RID: 1739
		protected Panel pnlButtons;

		// Token: 0x040006CC RID: 1740
		protected Button btnDel;

		// Token: 0x040006CD RID: 1741
		protected HtmlInputButton btnAdd;

		// Token: 0x040006CE RID: 1742
		protected HiddenField hidSchoolId;

		// Token: 0x040006CF RID: 1743
		protected HiddenField hidChildSchool;
	}
}
