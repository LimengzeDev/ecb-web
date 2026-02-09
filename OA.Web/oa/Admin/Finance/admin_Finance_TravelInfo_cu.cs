using System;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using OA.BLL;
using OA.Common;
using OA.Model;
using YunEdu.Authority;

namespace OA.Web.oa.Admin.Finance
{
	// Token: 0x02000025 RID: 37
	public class admin_Finance_TravelInfo_cu : AdminCommonJC
	{
		// Token: 0x060000EB RID: 235 RVA: 0x00018E98 File Offset: 0x00017098
		protected void Page_Load(object sender, EventArgs e)
		{
			string text = base.Request.QueryString["id"];
			if (!base.IsPostBack && text != null && text != "")
			{
				int travelInfoID = Convert.ToInt32(base.Request.QueryString["id"]);
				this.ShowInfo(travelInfoID);
			}
		}

		// Token: 0x060000EC RID: 236 RVA: 0x00018EF8 File Offset: 0x000170F8
		private void ShowInfo(int TravelInfoID)
		{
			this.modelTravels = this.bllTravels.GetModel(TravelInfoID);
			this.txtTravelID.Value = this.modelTravels.TravelID.ToString();
			this.txtTravelNo.Value = this.modelTravels.TravelNo;
			this.txtTravelInfoTime.Value = this.modelTravelInfo.TravelInfoTime.ToString();
		}

		// Token: 0x060000ED RID: 237 RVA: 0x00018F70 File Offset: 0x00017170
		protected void btnSubmit_Click(object sender, EventArgs e)
		{
			string value = this.txtTravelID.Value;
			string value2 = this.txtTravelInfoPlace.Value;
			decimal value3 = decimal.Parse(this.txtTravelInfoMoney.Value);
			string value4 = this.txtTravelInfoUsedFor.Value;
			if (!this.bllTravelInfo.Exists(this.modelTravelInfo.TravelInfoID))
			{
				this.modelTravelInfo.TravelID = new int?(int.Parse(value));
				this.modelTravelInfo.TravelInfoPlace = value2;
				this.modelTravelInfo.TravelInfoTime = new DateTime?(DateTime.Parse(this.txtTravelInfoTime.Value));
				this.modelTravelInfo.TravelInfoMoney = new decimal?(value3);
				this.modelTravelInfo.TravelInfoUsedFor = value4;
				this.modelTravelInfo.CreateUser = new Guid(base.UserId);
				this.modelTravelInfo.CreateTime = new DateTime?(DateTime.Now);
				this.bllTravelInfo.Add(this.modelTravelInfo);
				MessageBox.ShowAndRedirect(this, "添加成功", "My_admin_Travel.aspx");
				return;
			}
			MessageBox.Show(this, "该报销单号已存在");
		}

		// Token: 0x0400011E RID: 286
		private OA.BLL.OA_Finance_TravelInfo bllTravelInfo = new OA.BLL.OA_Finance_TravelInfo();

		// Token: 0x0400011F RID: 287
		private OA.Model.OA_Finance_TravelInfo modelTravelInfo = new OA.Model.OA_Finance_TravelInfo();

		// Token: 0x04000120 RID: 288
		private OA.BLL.OA_Finance_Travels bllTravels = new OA.BLL.OA_Finance_Travels();

		// Token: 0x04000121 RID: 289
		private OA.Model.OA_Finance_Travels modelTravels = new OA.Model.OA_Finance_Travels();

		// Token: 0x04000122 RID: 290
		private OA.BLL.OA_UserInfo bllUserinfo = new OA.BLL.OA_UserInfo();

		// Token: 0x04000123 RID: 291
		private OA.Model.OA_UserInfo modelUserinfo = new OA.Model.OA_UserInfo();

		// Token: 0x04000124 RID: 292
		protected HtmlForm form1;

		// Token: 0x04000125 RID: 293
		protected HtmlInputText txtTravelID;

		// Token: 0x04000126 RID: 294
		protected HtmlInputText txtTravelNo;

		// Token: 0x04000127 RID: 295
		protected HtmlInputText txtTravelInfoPlace;

		// Token: 0x04000128 RID: 296
		protected HtmlInputText txtTravelInfoTime;

		// Token: 0x04000129 RID: 297
		protected HtmlInputText txtTravelInfoUsedFor;

		// Token: 0x0400012A RID: 298
		protected HtmlInputText txtTravelInfoMoney;

		// Token: 0x0400012B RID: 299
		protected Button btnSubmit;
	}
}
