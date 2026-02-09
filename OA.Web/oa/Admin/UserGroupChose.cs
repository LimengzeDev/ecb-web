using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using OA.BLL;
using YunEdu.Authority;

namespace OA.Web.oa.Admin
{
	// Token: 0x020000AA RID: 170
	public class UserGroupChose : Page
	{
		// Token: 0x06000378 RID: 888 RVA: 0x000422D4 File Offset: 0x000404D4
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.IsPostBack)
			{
				this._ColumnId = this._ac.modelAreaUser.ColumnID.ToString();
				if (base.Request.QueryString["t"] != null && base.Request.QueryString["t"].Equals("1"))
				{
					this._type = "radio";
				}
				this.GetArea();
			}
		}

		// Token: 0x06000379 RID: 889 RVA: 0x00042350 File Offset: 0x00040550
		private void GetArea()
		{
			string text = "";
			if (!base.IsPostBack)
			{
				text = this._ac.modelAreaUser.ColumnPath;
			}
			if (string.IsNullOrEmpty(text))
			{
				return;
			}
			string[] array = text.Split(new char[]
			{
				'|'
			});
			switch (array.Length)
			{
			case 1:
				this.SetAreaDropDown(this.S1, "", array[0], true);
				return;
			case 2:
				this.SetAreaDropDown(this.S1, array[1], array[0], true);
				this.SetAreaDropDown(this.S2, "", array[1], true);
				this.S1.Enabled = false;
				return;
			case 3:
				this.SetAreaDropDown(this.S1, array[1], "0", false);
				this.SetAreaDropDown(this.S2, array[2], array[1], true);
				this.SetAreaDropDown(this.S3, "", array[2], true);
				this.S1.Enabled = false;
				this.S2.Enabled = false;
				return;
			case 4:
				this.SetAreaDropDown(this.S1, array[1], "0", false);
				this.SetAreaDropDown(this.S2, array[2], "0", false);
				this.SetAreaDropDown(this.S3, array[3], array[2], true);
				this.S1.Enabled = false;
				this.S2.Enabled = false;
				this.S3.Enabled = false;
				return;
			case 5:
				this.SetAreaDropDown(this.S1, array[0], "0", false);
				this.SetAreaDropDown(this.S2, array[2], "0", false);
				this.SetAreaDropDown(this.S3, array[3], array[2], true);
				this.ddlChildSchool.Items.Insert(1, new ListItem(this.S3.SelectedItem.Text, array[3]));
				this.S1.Enabled = false;
				this.S2.Enabled = false;
				this.S3.Enabled = false;
				this.ddlChildSchool.Enabled = false;
				return;
			default:
				return;
			}
		}

		// Token: 0x0600037A RID: 890 RVA: 0x00042554 File Offset: 0x00040754
		private void SetAreaDropDown(DropDownList ddl, string columnId, string parentId = "0", bool all = false)
		{
			string strWhere = "ColumnID=" + columnId;
			if (all)
			{
				strWhere = "ParentID=" + parentId;
			}
			DataSet list = this.bllArea.GetList(strWhere);
			if (list.Tables[0].Rows.Count > 0)
			{
				ddl.DataSource = list;
				ddl.DataTextField = "AreaName";
				ddl.DataValueField = "ColumnID";
				if (columnId != "")
				{
					ddl.SelectedValue = columnId;
				}
				ddl.DataBind();
				if (columnId == "")
				{
					ddl.Items.Insert(0, new ListItem("==请选择==", ""));
				}
			}
		}

		// Token: 0x04000835 RID: 2101
		private AdminCommonJC _ac = new AdminCommonJC();

		// Token: 0x04000836 RID: 2102
		private BM_Areas bllArea = new BM_Areas();

		// Token: 0x04000837 RID: 2103
		public string _ColumnId = "1";

		// Token: 0x04000838 RID: 2104
		public string _type = "checkbox";

		// Token: 0x04000839 RID: 2105
		protected HtmlForm form1;

		// Token: 0x0400083A RID: 2106
		protected DropDownList S0;

		// Token: 0x0400083B RID: 2107
		protected DropDownList S1;

		// Token: 0x0400083C RID: 2108
		protected DropDownList S2;

		// Token: 0x0400083D RID: 2109
		protected DropDownList S3;

		// Token: 0x0400083E RID: 2110
		protected DropDownList ddlChildSchool;

		// Token: 0x0400083F RID: 2111
		protected Label lblAreaInfo;
	}
}
