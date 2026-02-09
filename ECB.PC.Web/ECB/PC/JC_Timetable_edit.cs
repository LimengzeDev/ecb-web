using System;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using ECB.PC.BLL;
using ECB.PC.Model;
using YunEdu.Authority;

namespace ECB.PC.Web.ECB.PC
{
	// Token: 0x02000096 RID: 150
	public class JC_Timetable_edit : AdminCommonJC
	{
		// Token: 0x060003E4 RID: 996 RVA: 0x0004CAAC File Offset: 0x0004ACAC
		protected void Page_Load(object sender, EventArgs e)
		{
			Guid.TryParse(base.Request.QueryString["ID"], out this.id);
			bool flag = !base.IsPostBack;
			if (flag)
			{
				bool flag2 = this.id != Guid.Empty;
				if (flag2)
				{
					ECB.PC.Model.JC_ClassInfos model = new ECB.PC.BLL.JC_ClassInfos().GetModel(this.id);
					bool flag3 = model != null;
					if (flag3)
					{
						this.hidClassId.Value = this.id.ToString();
						this.lblTitle.Text = model.ClassName + "课表";
					}
				}
			}
		}

		// Token: 0x040008B0 RID: 2224
		private ECB.PC.BLL.ecb_TimeTable bllTimetable = new ECB.PC.BLL.ecb_TimeTable();

		// Token: 0x040008B1 RID: 2225
		private Guid id = Guid.Empty;

		// Token: 0x040008B2 RID: 2226
		public bool _isTeacherEdit = false;

		// Token: 0x040008B3 RID: 2227
		protected HtmlForm form1;

		// Token: 0x040008B4 RID: 2228
		protected Panel pnlTeacherTimeTable;

		// Token: 0x040008B5 RID: 2229
		protected Label lblTitle;

		// Token: 0x040008B6 RID: 2230
		protected HiddenField hidClassId;

		// Token: 0x040008B7 RID: 2231
		protected HiddenField hidPlaceId;
	}
}
