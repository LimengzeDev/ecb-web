using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.BLL;

namespace YunEdu.Web.Admin.jc_infos
{
	// Token: 0x020001A9 RID: 425
	public class JC_TestSelect : Page
	{
		// Token: 0x06000C4C RID: 3148 RVA: 0x0010C530 File Offset: 0x0010A730
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.IsPostBack)
			{
				if (base.Request.QueryString["classId"] != null)
				{
					this.BindData("ClassID='" + base.Request.QueryString["classId"].ToString() + "'");
					return;
				}
				if (base.Request.QueryString["gradeId"] != null)
				{
					this.BindData("GradeID='" + base.Request.QueryString["gradeId"] + "'");
				}
			}
		}

		// Token: 0x06000C4D RID: 3149 RVA: 0x0010C5D0 File Offset: 0x0010A7D0
		private void BindData(string strWhere)
		{
			JC_Tests jc_Tests = new JC_Tests();
			DataSet distinctTestInfos = jc_Tests.GetDistinctTestInfos(strWhere);
			if (distinctTestInfos != null && distinctTestInfos.Tables.Count > 0)
			{
				if (distinctTestInfos.Tables[0].Rows.Count > 0)
				{
					distinctTestInfos.Tables[0].Rows.RemoveAt(0);
				}
				this.rptTestList.DataSource = distinctTestInfos;
				this.rptTestList.DataBind();
			}
		}

		// Token: 0x04001A32 RID: 6706
		protected HtmlForm form1;

		// Token: 0x04001A33 RID: 6707
		protected Repeater rptTestList;

		// Token: 0x04001A34 RID: 6708
		protected CheckBox chkAll1;
	}
}
