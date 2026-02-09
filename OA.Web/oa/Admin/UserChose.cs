using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using OA.BLL;
using YunEdu.Authority;

namespace OA.Web.oa.Admin
{
	// Token: 0x020000A9 RID: 169
	public class UserChose : Page
	{
		// Token: 0x06000374 RID: 884 RVA: 0x00041F6C File Offset: 0x0004016C
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.IsPostBack)
			{
				this._ColumnId = this._ac.modelAreaUser.ColumnID.ToString();
				if (base.Request.QueryString["t"].Equals("1"))
				{
					this._type = "radio";
				}
				this.GetArea();
			}
		}

		// Token: 0x06000375 RID: 885 RVA: 0x00041FD4 File Offset: 0x000401D4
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
				this.SetAreaDropDown(this.S1, array[1], "0", false);
				this.SetAreaDropDown(this.S2, array[2], "0", false);
				this.SetAreaDropDown(this.S3, array[3], "0", false);
				this.SetAreaDropDown(this.ddlChildSchool, array[4], "0", false);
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

		// Token: 0x06000376 RID: 886 RVA: 0x000421F0 File Offset: 0x000403F0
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

		// Token: 0x04000828 RID: 2088
		private AdminCommonJC _ac = new AdminCommonJC();

		// Token: 0x04000829 RID: 2089
		private BM_Areas bllArea = new BM_Areas();

		// Token: 0x0400082A RID: 2090
		public string _ColumnId = "1";

		// Token: 0x0400082B RID: 2091
		public string _type = "checkbox";

		// Token: 0x0400082C RID: 2092
		protected HtmlForm form1;

		// Token: 0x0400082D RID: 2093
		protected DropDownList S0;

		// Token: 0x0400082E RID: 2094
		protected DropDownList S1;

		// Token: 0x0400082F RID: 2095
		protected DropDownList S2;

		// Token: 0x04000830 RID: 2096
		protected DropDownList S3;

		// Token: 0x04000831 RID: 2097
		protected DropDownList ddlChildSchool;

		// Token: 0x04000832 RID: 2098
		protected Label lblAreaInfo;

		// Token: 0x04000833 RID: 2099
		protected TextBox txtSearch;

		// Token: 0x04000834 RID: 2100
		protected HtmlGenericControl uerDeptName;
	}
}
