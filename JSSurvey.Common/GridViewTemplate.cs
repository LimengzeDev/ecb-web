using System;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace JSSurvey.Common
{
	// Token: 0x02000003 RID: 3
	public class GridViewTemplate : ITemplate
	{
		// Token: 0x14000001 RID: 1
		// (add) Token: 0x0600001A RID: 26 RVA: 0x00002E34 File Offset: 0x00001034
		// (remove) Token: 0x0600001B RID: 27 RVA: 0x00002E70 File Offset: 0x00001070
		public event GridViewTemplate.EventHandler eh;

		// Token: 0x0600001C RID: 28 RVA: 0x00002EAC File Offset: 0x000010AC
		public GridViewTemplate(DataControlRowType type, string colname)
		{
			this.templateType = type;
			this.columnName = colname;
		}

		// Token: 0x0600001D RID: 29 RVA: 0x00002EC5 File Offset: 0x000010C5
		public GridViewTemplate(DataControlRowType type, string controlID, string colname)
		{
			this.templateType = type;
			this.controlID = controlID;
			this.columnName = colname;
		}

		// Token: 0x0600001E RID: 30 RVA: 0x00002EE8 File Offset: 0x000010E8
		public void InstantiateIn(Control container)
		{
			switch (this.templateType)
			{
			case DataControlRowType.Header:
			{
				Literal literal = new Literal();
				literal.Text = this.columnName;
				container.Controls.Add(literal);
				break;
			}
			case DataControlRowType.DataRow:
			{
				Literal literal2 = new Literal();
				literal2.Text = this.columnName;
				literal2.ID = this.controlID;
				container.Controls.Add(literal2);
				break;
			}
			}
		}

		// Token: 0x04000002 RID: 2
		private DataControlRowType templateType;

		// Token: 0x04000003 RID: 3
		private string columnName;

		// Token: 0x04000004 RID: 4
		private string controlID;

		// Token: 0x02000004 RID: 4
		// (Invoke) Token: 0x06000020 RID: 32
		public delegate void EventHandler(object sender, EventArgs e);
	}
}
