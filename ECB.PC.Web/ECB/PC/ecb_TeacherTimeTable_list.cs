using System;
using System.Data;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using XYArea.Basic;
using YunEdu.Authority;
using YunEdu.BLL;

namespace ECB.PC.Web.ECB.PC
{
	// Token: 0x02000068 RID: 104
	public class ecb_TeacherTimeTable_list : AdminCommonJC
	{
		// Token: 0x06000294 RID: 660 RVA: 0x000305F0 File Offset: 0x0002E7F0
		protected void Page_Load(object sender, EventArgs e)
		{
			bool flag = !base.IsPostBack;
			if (flag)
			{
				this.Area_Basic1.DefaultColumnPath = base.modelAreaUser.ColumnPath;
				DataTable dataTable = new JC_TermInfos().GetCurrentTerm(base.modelAreaUser.ColumnID.ToString()).Tables[0];
				foreach (object obj in dataTable.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					ListItemCollection items = this.ddlTerm.Items;
					string str = "[";
					object obj2 = dataRow["SchoolYear"];
					string str2 = (obj2 != null) ? obj2.ToString() : null;
					string str3 = "]";
					object obj3 = dataRow["TermName"];
					items.Add(new ListItem(str + str2 + str3 + ((obj3 != null) ? obj3.ToString() : null), dataRow["ID"].ToString()));
				}
			}
		}

		// Token: 0x04000563 RID: 1379
		protected HtmlForm form1;

		// Token: 0x04000564 RID: 1380
		protected Panel pnlSearch;

		// Token: 0x04000565 RID: 1381
		protected Area_Basic Area_Basic1;

		// Token: 0x04000566 RID: 1382
		protected DropDownList ddlTerm;

		// Token: 0x04000567 RID: 1383
		protected HiddenField hidTermId;

		// Token: 0x04000568 RID: 1384
		protected Label Label1;

		// Token: 0x04000569 RID: 1385
		protected TextBox txtTeacherNo;

		// Token: 0x0400056A RID: 1386
		protected Label lblTitle;

		// Token: 0x0400056B RID: 1387
		protected Literal lalTotalTeaTimeTable;
	}
}
