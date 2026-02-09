using System;
using System.Text;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using OA.BLL;
using OA.Common;
using OA.Model;
using YunEdu.Authority;

namespace OA.Web.oa.Admin.Finance
{
	// Token: 0x02000024 RID: 36
	public class admin_Finance_TravelInfo : AdminCommonJC
	{
		// Token: 0x060000E8 RID: 232 RVA: 0x00018D31 File Offset: 0x00016F31
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.IsPostBack)
			{
				this.DefaultDataBound();
			}
		}

		// Token: 0x060000E9 RID: 233 RVA: 0x00018D44 File Offset: 0x00016F44
		private void DefaultDataBound()
		{
			string text = base.Request.QueryString["id"];
			if (!string.IsNullOrEmpty(text))
			{
				this.modelTravels = this.bllTravels.GetModel(int.Parse(text));
				if (this.modelTravels != null)
				{
					string cname = new OA.BLL.aspnet_Users().GetCName(this.modelTravels.UserID);
					this.Literal1.Text = this.modelTravels.TravelName;
					this.Literal2.Text = cname;
					this.Literal4.Text = this.modelTravels.CreateTime.Value.ToShortDateString();
					this.Literal3.Text = this.modelTravels.TravelNo;
				}
				this.bllMessageRead.ReadMessage(CodeTable.MessageType.bao_xiao, text, new Guid(base.UserId));
			}
		}

		// Token: 0x04000110 RID: 272
		private OA.BLL.OA_Finance_Travels bllTravels = new OA.BLL.OA_Finance_Travels();

		// Token: 0x04000111 RID: 273
		private OA.Model.OA_Finance_Travels modelTravels = new OA.Model.OA_Finance_Travels();

		// Token: 0x04000112 RID: 274
		private OA.BLL.OA_UserInfo bllUserinfo = new OA.BLL.OA_UserInfo();

		// Token: 0x04000113 RID: 275
		private OA.Model.OA_UserInfo modelUserinfo = new OA.Model.OA_UserInfo();

		// Token: 0x04000114 RID: 276
		private OA.BLL.OA_Finance_TravelInfo bllTravelInfo = new OA.BLL.OA_Finance_TravelInfo();

		// Token: 0x04000115 RID: 277
		private OA.Model.OA_Finance_TravelInfo modelTravelInfo = new OA.Model.OA_Finance_TravelInfo();

		// Token: 0x04000116 RID: 278
		private OA.BLL.JC_MessageRead bllMessageRead = new OA.BLL.JC_MessageRead();

		// Token: 0x04000117 RID: 279
		private OA.Model.JC_MessageRead modelMessageRead = new OA.Model.JC_MessageRead();

		// Token: 0x04000118 RID: 280
		private StringBuilder sb = new StringBuilder();

		// Token: 0x04000119 RID: 281
		protected HtmlForm form1;

		// Token: 0x0400011A RID: 282
		protected Literal Literal1;

		// Token: 0x0400011B RID: 283
		protected Literal Literal2;

		// Token: 0x0400011C RID: 284
		protected Literal Literal4;

		// Token: 0x0400011D RID: 285
		protected Literal Literal3;
	}
}
