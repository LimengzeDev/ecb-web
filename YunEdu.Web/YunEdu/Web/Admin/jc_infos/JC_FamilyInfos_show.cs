using System;
using System.Data;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.BLL;
using YunEdu.Model;

namespace YunEdu.Web.Admin.jc_infos
{
	// Token: 0x0200014F RID: 335
	public class JC_FamilyInfos_show : AdminCommon
	{
		// Token: 0x06000955 RID: 2389 RVA: 0x000C93F8 File Offset: 0x000C75F8
		protected void Page_Load(object sender, EventArgs e)
		{
			if (base.IsPostBack)
			{
				return;
			}
			string text = base.Request.QueryString["id"];
			if (!string.IsNullOrEmpty(text))
			{
				this.ShowInfos(text);
				return;
			}
			throw new Exception("没有找到信息！");
		}

		// Token: 0x06000956 RID: 2390 RVA: 0x000C9440 File Offset: 0x000C7640
		private string TranslateCode(DataTable dict, string typeId, string code)
		{
			dict.DefaultView.RowFilter = string.Format("DictTypeId={0} and DictValue='{1}'", typeId, code);
			string result = string.Empty;
			if (dict.DefaultView.Count > 0)
			{
				result = dict.DefaultView.ToTable().Rows[0]["DictText"].ToString();
			}
			return result;
		}

		// Token: 0x06000957 RID: 2391 RVA: 0x000C94A0 File Offset: 0x000C76A0
		private void ShowInfos(string id)
		{
			YunEdu.BLL.Site_Dictionary site_Dictionary = new YunEdu.BLL.Site_Dictionary();
			DataTable dict = site_Dictionary.GetList("DictTypeId in (26,29,31)").Tables[0];
			YunEdu.BLL.JC_FamilyInfos jc_FamilyInfos = new YunEdu.BLL.JC_FamilyInfos();
			YunEdu.Model.JC_FamilyInfos model = jc_FamilyInfos.GetModel(new Guid(id));
			if (model == null)
			{
				throw new Exception("当前家长没有信息！");
			}
			this.lblName.Text = model.Name;
			this.lblNation.Text = this.TranslateCode(dict, "29", model.NationCode);
			this.lblRelationship.Text = this.TranslateCode(dict, "26", model.RelationCode);
			this.lblRelationshipDesc.Text = model.RelationInfo;
			this.lblWorkUnit.Text = model.WorkUnit;
			this.lblCurrentAddress.Text = model.CurrentAddress;
			this.lblRegisterPlace.Text = model.RegisterPlace;
			this.lblPhone.Text = model.TelPhone;
			this.lblIsGuard.Text = (model.IsGuardian ? "是" : "否");
			this.lblCardType.Text = this.TranslateCode(dict, "31", model.CardTypeCode);
			this.lblCardId.Text = model.IdCardNo;
			this.lblDuty.Text = model.Duty;
		}

		// Token: 0x040011BF RID: 4543
		protected HtmlForm form1;

		// Token: 0x040011C0 RID: 4544
		protected Label lblName;

		// Token: 0x040011C1 RID: 4545
		protected Label lblNation;

		// Token: 0x040011C2 RID: 4546
		protected Label lblRelationship;

		// Token: 0x040011C3 RID: 4547
		protected Label lblRelationshipDesc;

		// Token: 0x040011C4 RID: 4548
		protected Label lblWorkUnit;

		// Token: 0x040011C5 RID: 4549
		protected Label lblCurrentAddress;

		// Token: 0x040011C6 RID: 4550
		protected Label lblRegisterPlace;

		// Token: 0x040011C7 RID: 4551
		protected Label lblPhone;

		// Token: 0x040011C8 RID: 4552
		protected Label lblIsGuard;

		// Token: 0x040011C9 RID: 4553
		protected Label lblCardType;

		// Token: 0x040011CA RID: 4554
		protected Label lblCardId;

		// Token: 0x040011CB RID: 4555
		protected Label lblDuty;
	}
}
