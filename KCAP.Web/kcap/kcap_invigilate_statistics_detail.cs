using System;
using System.Text;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Wuqi.Webdiyer;
using YunEdu.Authority;
using YunEdu.Common;

namespace KCAP.Web.kcap
{
	// Token: 0x0200000D RID: 13
	public class kcap_invigilate_statistics_detail : Page
	{
		// Token: 0x06000035 RID: 53 RVA: 0x00006D68 File Offset: 0x00004F68
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!this.ac.User.Identity.IsAuthenticated)
			{
				base.Server.Transfer("/error.aspx?id=-1");
			}
			else
			{
				if (!string.IsNullOrEmpty(base.Request.QueryString["Invigilator"]))
				{
					Guid.TryParse(base.Request.QueryString["Invigilator"], out this.Id);
				}
				if (!base.IsPostBack)
				{
					this.Bind();
				}
			}
		}

		// Token: 0x06000036 RID: 54 RVA: 0x00006DF8 File Offset: 0x00004FF8
		public void Bind()
		{
			string where = this.GetWhere();
			string text = " kcap_Invigilate a  left join kcap_exam_subject b on a.ExamSessionId = b.Id left join kcap_exam c on b.ExamId = c.Id left join aspnet_Membership d on d.UserId = a.Invigilator left join kcap_room_numbers e on a.ExamRecordId = e.Id left join kcap_rooms f on f.Id = e.RoomId left join JC_GradeInfos g on g.ID = c.GradeId ";
			string showField = " d.CName,c.ExamName,g.GradeName,f.Name,b.ExamSubject";
			string orderField = " a.CreatTime";
			this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount(text, where, null);
			this.gvInfo.DataSource = GetRecordByPageOrder.GetList(text, this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, showField, where, orderField, null);
			this.gvInfo.DataBind();
		}

		// Token: 0x06000037 RID: 55 RVA: 0x00006E6C File Offset: 0x0000506C
		public string GetWhere()
		{
			StringBuilder stringBuilder = new StringBuilder(" a.ColumnID = '" + this.ac.modelAreaUser.ColumnID + "'");
			stringBuilder.Append(" and c.TermId ='" + this.ac.ModelTermInfos(this.ac.modelAreaUser.ColumnID.ToString()).ID + "'");
			stringBuilder.Append(" and a.Invigilator ='" + this.Id + "'");
			return stringBuilder.ToString();
		}

		// Token: 0x06000038 RID: 56 RVA: 0x00006F12 File Offset: 0x00005112
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x04000070 RID: 112
		private Guid Id = Guid.Empty;

		// Token: 0x04000071 RID: 113
		private AdminCommonJC ac = new AdminCommonJC();

		// Token: 0x04000072 RID: 114
		protected HtmlForm form1;

		// Token: 0x04000073 RID: 115
		protected GridView gvInfo;

		// Token: 0x04000074 RID: 116
		protected Panel pnlPage;

		// Token: 0x04000075 RID: 117
		protected AspNetPager AspNetPager1;
	}
}
