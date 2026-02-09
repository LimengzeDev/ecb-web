using System;
using System.Data;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Model;

namespace ECB.PC.Web.ECB.PC
{
	// Token: 0x02000080 RID: 128
	public class JC_FamilyInfos_show : AdminCommonJC
	{
		// Token: 0x06000342 RID: 834 RVA: 0x0003ED68 File Offset: 0x0003CF68
		protected void Page_Load(object sender, EventArgs e)
		{
			bool flag = !base.IsPostBack;
			if (flag)
			{
				string text = base.Request.QueryString["id"];
				bool flag2 = !string.IsNullOrEmpty(text);
				if (!flag2)
				{
					throw new Exception("没有找到信息！");
				}
				this.ShowInfos(text);
			}
		}

		// Token: 0x06000343 RID: 835 RVA: 0x0003EDC0 File Offset: 0x0003CFC0
		private string TranslateCode(DataTable dict, string typeId, string code)
		{
			dict.DefaultView.RowFilter = string.Format("DictTypeId={0} and DictValue='{1}'", typeId, code);
			string result = string.Empty;
			bool flag = dict.DefaultView.Count > 0;
			if (flag)
			{
				result = dict.DefaultView.ToTable().Rows[0]["DictText"].ToString();
			}
			return result;
		}

		// Token: 0x06000344 RID: 836 RVA: 0x0003EE2C File Offset: 0x0003D02C
		private void ShowInfos(string id)
		{
			YunEdu.BLL.Site_Dictionary site_Dictionary = new YunEdu.BLL.Site_Dictionary();
			DataTable dict = site_Dictionary.GetList("DictTypeId in (26,29,31)").Tables[0];
			YunEdu.BLL.JC_FamilyInfos jc_FamilyInfos = new YunEdu.BLL.JC_FamilyInfos();
			YunEdu.Model.JC_FamilyInfos model = jc_FamilyInfos.GetModel(new Guid(id));
			bool flag = model == null;
			if (flag)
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

		// Token: 0x040006E7 RID: 1767
		protected HtmlForm form1;

		// Token: 0x040006E8 RID: 1768
		protected Label lblName;

		// Token: 0x040006E9 RID: 1769
		protected Label lblNation;

		// Token: 0x040006EA RID: 1770
		protected Label lblRelationship;

		// Token: 0x040006EB RID: 1771
		protected Label lblRelationshipDesc;

		// Token: 0x040006EC RID: 1772
		protected Label lblWorkUnit;

		// Token: 0x040006ED RID: 1773
		protected Label lblCurrentAddress;

		// Token: 0x040006EE RID: 1774
		protected Label lblRegisterPlace;

		// Token: 0x040006EF RID: 1775
		protected Label lblPhone;

		// Token: 0x040006F0 RID: 1776
		protected Label lblIsGuard;

		// Token: 0x040006F1 RID: 1777
		protected Label lblCardType;

		// Token: 0x040006F2 RID: 1778
		protected Label lblCardId;

		// Token: 0x040006F3 RID: 1779
		protected Label lblDuty;
	}
}
