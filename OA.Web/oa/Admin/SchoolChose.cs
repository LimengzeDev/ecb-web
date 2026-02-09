using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using OA.BLL;
using YunEdu.Authority;

namespace OA.Web.oa.Admin
{
	// Token: 0x0200009E RID: 158
	public class SchoolChose : Page
	{
		// Token: 0x06000347 RID: 839 RVA: 0x00040853 File Offset: 0x0003EA53
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.IsPostBack)
			{
				this.GetArea();
			}
		}

		// Token: 0x06000348 RID: 840 RVA: 0x00040864 File Offset: 0x0003EA64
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
				return;
			case 3:
				this.SetAreaDropDown(this.S1, array[1], "0", false);
				this.SetAreaDropDown(this.S2, array[2], array[1], true);
				return;
			case 4:
				this.SetAreaDropDown(this.S1, array[1], "0", false);
				this.SetAreaDropDown(this.S2, array[2], "0", false);
				return;
			case 5:
				this.SetAreaDropDown(this.S1, array[0], "0", false);
				this.SetAreaDropDown(this.S2, array[2], "0", false);
				return;
			default:
				return;
			}
		}

		// Token: 0x06000349 RID: 841 RVA: 0x0004098C File Offset: 0x0003EB8C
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

		// Token: 0x040007D8 RID: 2008
		private BM_Areas bllArea = new BM_Areas();

		// Token: 0x040007D9 RID: 2009
		private AdminCommonJC _ac = new AdminCommonJC();

		// Token: 0x040007DA RID: 2010
		protected HtmlForm form1;

		// Token: 0x040007DB RID: 2011
		protected DropDownList S0;

		// Token: 0x040007DC RID: 2012
		protected DropDownList S1;

		// Token: 0x040007DD RID: 2013
		protected DropDownList S2;

		// Token: 0x040007DE RID: 2014
		protected Label lblAreaInfo;
	}
}
