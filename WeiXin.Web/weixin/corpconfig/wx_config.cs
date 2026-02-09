using System;
using System.Data;
using System.Linq;
using System.Text;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using WeiXin.BLL;
using WeiXin.Model;
using Wuqi.Webdiyer;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace WeiXin.Web.weixin.corpconfig
{
	// Token: 0x02000019 RID: 25
	public class wx_config : AdminCommonJC
	{
		// Token: 0x0600007F RID: 127 RVA: 0x00007164 File Offset: 0x00005364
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

		// Token: 0x06000080 RID: 128 RVA: 0x000071A8 File Offset: 0x000053A8
		private void BindData()
		{
			string where = this.GetWhere();
			this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount("wx_config a", where, null);
			DataSet list = GetRecordByPageOrder.GetList("wx_config a left join BM_Areas b on a.ColumnId=b.ColumnID", this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, "a.*,b.AreaName", where, "b.ColumnDepth,a.ColumnId", null);
			this.gvConfigs.DataSource = list;
			this.gvConfigs.DataBind();
		}

		// Token: 0x06000081 RID: 129 RVA: 0x00007218 File Offset: 0x00005418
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

		// Token: 0x06000082 RID: 130 RVA: 0x000072C0 File Offset: 0x000054C0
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

		// Token: 0x06000083 RID: 131 RVA: 0x00007774 File Offset: 0x00005974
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
					WeiXin.Model.wx_config model = this.bllWxConfig.GetModel(new Guid(this.gvConfigs.DataKeys[gridViewRow.RowIndex][0].ToString()));
					if (model != null && !this.bllWxConfig.Delete(model.ConfigId))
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

		// Token: 0x06000084 RID: 132 RVA: 0x00007880 File Offset: 0x00005A80
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.BindData();
		}

		// Token: 0x06000085 RID: 133 RVA: 0x00007888 File Offset: 0x00005A88
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.BindData();
		}

		// Token: 0x040000C6 RID: 198
		private YunEdu.Model.BM_Areas modelArea = new YunEdu.Model.BM_Areas();

		// Token: 0x040000C7 RID: 199
		private YunEdu.BLL.BM_Areas bllArea = new YunEdu.BLL.BM_Areas();

		// Token: 0x040000C8 RID: 200
		private WeiXin.BLL.wx_config bllWxConfig = new WeiXin.BLL.wx_config();

		// Token: 0x040000C9 RID: 201
		protected HtmlForm form1;

		// Token: 0x040000CA RID: 202
		protected Panel pnlAdminTop;

		// Token: 0x040000CB RID: 203
		protected Panel pnlArea;

		// Token: 0x040000CC RID: 204
		protected Panel pnlSchool;

		// Token: 0x040000CD RID: 205
		protected DropDownList S1;

		// Token: 0x040000CE RID: 206
		protected DropDownList S2;

		// Token: 0x040000CF RID: 207
		protected DropDownList S3;

		// Token: 0x040000D0 RID: 208
		protected DropDownList ddlChildSchool;

		// Token: 0x040000D1 RID: 209
		protected Button btnSearch;

		// Token: 0x040000D2 RID: 210
		protected CustomValidator CustomValidator1;

		// Token: 0x040000D3 RID: 211
		protected GridView gvConfigs;

		// Token: 0x040000D4 RID: 212
		protected Panel pnlPage;

		// Token: 0x040000D5 RID: 213
		protected AspNetPager AspNetPager1;

		// Token: 0x040000D6 RID: 214
		protected Panel pnlButtons;

		// Token: 0x040000D7 RID: 215
		protected Button btnDel;

		// Token: 0x040000D8 RID: 216
		protected HtmlInputButton btnAdd;

		// Token: 0x040000D9 RID: 217
		protected HiddenField hidSchoolId;

		// Token: 0x040000DA RID: 218
		protected HiddenField hidChildSchool;
	}
}
