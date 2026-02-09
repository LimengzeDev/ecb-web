using System;
using System.Data;
using System.Text;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using OA.BLL;
using OA.Common;
using OA.Model;
using YunEdu.Authority;

namespace OA.Web.oa.Admin
{
	// Token: 0x02000080 RID: 128
	public class Messages : AdminCommonJC
	{
		// Token: 0x060002E3 RID: 739 RVA: 0x0003A49A File Offset: 0x0003869A
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.IsPostBack)
			{
				this.DefaultDataBound();
			}
		}

		// Token: 0x060002E4 RID: 740 RVA: 0x0003A4AC File Offset: 0x000386AC
		private void DefaultDataBound()
		{
			string strWhere = "(MessageID in (select MessageID from OA_MessageRead where ReadUser='" + base.UserId + "' and IsRead=0))";
			StringBuilder stringBuilder = new StringBuilder();
			int num = 0;
			foreach (object obj in this.bllmessage.GetList(5, strWhere, "CreateTime desc").Tables[0].Rows)
			{
				DataRow dataRow = (DataRow)obj;
				try
				{
					if (num == 0)
					{
						stringBuilder.AppendFormat("<li><h2><a href=\"javascript:Openpage('/oa/Admin/admin_Messages.aspx');\">{0}</a></h2><div class=\"content\">{1}</div></li>", dataRow["MsgTitle"].ToString(), StringPlus.Left(dataRow["MsgContent"].ToString(), 100));
					}
					else
					{
						stringBuilder.Append("<li><a href=\"javascript:Openpage('/oa/Admin/admin_Messages.aspx');\">" + dataRow["MsgTitle"].ToString() + "</a></li>");
					}
					num++;
				}
				catch (Exception)
				{
				}
			}
			this.Literal1.Text = stringBuilder.ToString();
		}

		// Token: 0x04000661 RID: 1633
		private OA.BLL.OA_Messages bllmessage = new OA.BLL.OA_Messages();

		// Token: 0x04000662 RID: 1634
		private OA.Model.OA_Messages modelmessage = new OA.Model.OA_Messages();

		// Token: 0x04000663 RID: 1635
		protected HtmlForm form1;

		// Token: 0x04000664 RID: 1636
		protected Literal Literal1;
	}
}
