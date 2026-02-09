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

namespace YunEdu.Web.Admin.kq_manage
{
	// Token: 0x020000D7 RID: 215
	public class KQ_RemoteConfigs_list : AdminCommonJC
	{
		// Token: 0x060005EE RID: 1518 RVA: 0x000821A0 File Offset: 0x000803A0
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.RoleLevel.Contains(1.ToString()))
			{
				throw new Exception("你没有权限！");
			}
			this.GetArea();
			if (!base.IsPostBack)
			{
				this.BindData();
				return;
			}
		}

		// Token: 0x060005EF RID: 1519 RVA: 0x000821E4 File Offset: 0x000803E4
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
			if (!string.IsNullOrEmpty(text) && !text.Equals("1"))
			{
				stringBuilder.Append("a.ColumnId=" + text);
			}
			return stringBuilder.ToString();
		}

		// Token: 0x060005F0 RID: 1520 RVA: 0x00082268 File Offset: 0x00080468
		private void BindData()
		{
			string where = this.GetWhere();
			this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount("KQ_RemoteConfigs a inner join BM_Areas b on a.ColumnId=b.ColumnId inner join Site_Dictionary c on a.ConnectionType=c.DictValue and c.DictTypeId=79", where, null);
			DataSet list = GetRecordByPageOrder.GetList("KQ_RemoteConfigs a inner join BM_Areas b on a.ColumnId=b.ColumnId inner join Site_Dictionary c on a.ConnectionType=c.DictValue and c.DictTypeId=79", this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, "a.*,b.AreaName,c.DictText as ConnectTypeName", where, "ConfigID", null);
			this.gvRemoteConfigs.DataSource = list;
			this.gvRemoteConfigs.DataBind();
		}

		// Token: 0x060005F1 RID: 1521 RVA: 0x000822D8 File Offset: 0x000804D8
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
					this.pnlArea.Visible = false;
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
				this.pnlArea.Visible = false;
				this.bllArea.BindAreaDropDown(this.ddlChildSchool, array[3], base.IsPostBack, array[4], "请选择附属学校", "", false);
				this.ddlChildSchool.Items.Insert(1, new ListItem(this.S3.SelectedItem.Text, array[3]));
				if (!base.IsPostBack)
				{
					this.pnlArea.Visible = false;
				}
				break;
			default:
				return;
			}
		}

		// Token: 0x060005F2 RID: 1522 RVA: 0x00082789 File Offset: 0x00080989
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.BindData();
		}

		// Token: 0x060005F3 RID: 1523 RVA: 0x00082794 File Offset: 0x00080994
		protected void btnDel_Click(object sender, EventArgs e)
		{
			int num = 0;
			int num2 = 0;
			foreach (object obj in this.gvRemoteConfigs.Rows)
			{
				GridViewRow gridViewRow = (GridViewRow)obj;
				CheckBox checkBox = (CheckBox)gridViewRow.FindControl("chkItem1");
				if (checkBox != null && checkBox.Checked)
				{
					num2++;
					if (!this.bllRemoteConfigs.Delete(new Guid(this.gvRemoteConfigs.DataKeys[gridViewRow.RowIndex][0].ToString())))
					{
						num++;
					}
				}
			}
			if (num2 == 0)
			{
				MessageBox.Show(this, "请选择要删除的项目！");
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

		// Token: 0x060005F4 RID: 1524 RVA: 0x00082880 File Offset: 0x00080A80
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.BindData();
		}

		// Token: 0x04000BF0 RID: 3056
		private YunEdu.BLL.KQ_RemoteConfigs bllRemoteConfigs = new YunEdu.BLL.KQ_RemoteConfigs();

		// Token: 0x04000BF1 RID: 3057
		private YunEdu.BLL.BM_Areas bllArea = new YunEdu.BLL.BM_Areas();

		// Token: 0x04000BF2 RID: 3058
		private YunEdu.Model.BM_Areas modelArea = new YunEdu.Model.BM_Areas();

		// Token: 0x04000BF3 RID: 3059
		protected HtmlForm form1;

		// Token: 0x04000BF4 RID: 3060
		protected Panel PnlAdminTop;

		// Token: 0x04000BF5 RID: 3061
		protected Panel pnlArea;

		// Token: 0x04000BF6 RID: 3062
		protected DropDownList S1;

		// Token: 0x04000BF7 RID: 3063
		protected DropDownList S2;

		// Token: 0x04000BF8 RID: 3064
		protected DropDownList S3;

		// Token: 0x04000BF9 RID: 3065
		protected DropDownList ddlChildSchool;

		// Token: 0x04000BFA RID: 3066
		protected Button btnSearch;

		// Token: 0x04000BFB RID: 3067
		protected GridView gvRemoteConfigs;

		// Token: 0x04000BFC RID: 3068
		protected Panel pnlPage;

		// Token: 0x04000BFD RID: 3069
		protected AspNetPager AspNetPager1;

		// Token: 0x04000BFE RID: 3070
		protected Panel pnlButtons;

		// Token: 0x04000BFF RID: 3071
		protected Button btnDel;

		// Token: 0x04000C00 RID: 3072
		protected Button btnAdd;

		// Token: 0x04000C01 RID: 3073
		protected HiddenField hidSchoolId;

		// Token: 0x04000C02 RID: 3074
		protected HiddenField hidChildSchool;
	}
}
