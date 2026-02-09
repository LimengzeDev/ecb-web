using System;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.Authority;
using YunEdu.Common;
using ZBXT.BLL;
using ZBXT.Model;

namespace ZBXT.Web.zbxt
{
	// Token: 0x02000003 RID: 3
	public class BM_AreaInfo_show : AdminCommonJC
	{
		// Token: 0x06000008 RID: 8 RVA: 0x0000269F File Offset: 0x0000089F
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.IsPostBack)
			{
				this.InitData();
			}
		}

		// Token: 0x06000009 RID: 9 RVA: 0x000026B0 File Offset: 0x000008B0
		private void InitData()
		{
			if (base.modelAreaUser.IsSchool > 0)
			{
				MessageBox.ResponseScript(this, "layer.msg('学校用户没有访问权限')");
				return;
			}
			this.lblAreaName.Text = base.modelAreaUser.AreaName + "信息汇总";
			this.modelExtent = this.bllExtent.GetModel(base.modelAreaUser.ColumnID);
			if (this.modelExtent != null)
			{
				this.txtUnitName.Text = this.modelExtent.UnitName;
				this.txtUnitProp.Text = this.modelExtent.UnitProp;
				this.txtUnitLeader.Text = this.modelExtent.UnitLeader;
				this.txtUnitAddr.Text = this.modelExtent.UnitAddr;
				this.txtTelphone.Text = this.modelExtent.Telphone;
				this.txtWX.Text = this.modelExtent.WX;
				this.txtWebUrl.Text = this.modelExtent.WebUrl;
				this.txtTotalPeoNum.Text = ((this.modelExtent.TotalPeoNum == null) ? "" : this.modelExtent.TotalPeoNum.ToString());
				this.txtFarmPeoNum.Text = ((this.modelExtent.FarmPeoNum == null) ? "" : this.modelExtent.FarmPeoNum.ToString());
				this.txtTownNum.Text = ((this.modelExtent.TownNum == null) ? "" : this.modelExtent.TownNum.ToString());
				this.txtVillageNum.Text = ((this.modelExtent.VillageNum == null) ? "" : this.modelExtent.VillageNum.ToString());
				this.txtperGDP.Text = ((this.modelExtent.perGDP == null) ? "" : this.modelExtent.perGDP.ToString());
				this.txtperLFR.Text = ((this.modelExtent.perLFR == null) ? "" : this.modelExtent.perLFR.ToString());
				this.txtFarmIncome.Text = ((this.modelExtent.FarmIncome == null) ? "" : this.modelExtent.FarmIncome.ToString());
				this.txtCityIncome.Text = ((this.modelExtent.CityIncome == null) ? "" : this.modelExtent.CityIncome.ToString());
			}
		}

		// Token: 0x0600000A RID: 10 RVA: 0x000029C4 File Offset: 0x00000BC4
		protected override void OnLoadComplete(EventArgs e)
		{
			base.InitControlAuthority(this);
		}

		// Token: 0x0600000B RID: 11 RVA: 0x000029D0 File Offset: 0x00000BD0
		protected void btnEdit_Click(object sender, EventArgs e)
		{
			string url = string.Format("/zbxt/BM_AreaInfo_edit.aspx?ctlid=btnEdit&MenuId={0}", base.Request.QueryString["MenuId"]);
			base.Response.Redirect(url);
		}

		// Token: 0x04000016 RID: 22
		private ZBXT.BLL.BM_Areas_Extentd bllExtent = new ZBXT.BLL.BM_Areas_Extentd();

		// Token: 0x04000017 RID: 23
		private ZBXT.Model.BM_Areas_Extentd modelExtent = new ZBXT.Model.BM_Areas_Extentd();

		// Token: 0x04000018 RID: 24
		protected HtmlForm form1;

		// Token: 0x04000019 RID: 25
		protected Literal lblAreaName;

		// Token: 0x0400001A RID: 26
		protected Label txtUnitName;

		// Token: 0x0400001B RID: 27
		protected Label txtUnitProp;

		// Token: 0x0400001C RID: 28
		protected Label txtUnitLeader;

		// Token: 0x0400001D RID: 29
		protected Label txtTelphone;

		// Token: 0x0400001E RID: 30
		protected Label txtUnitAddr;

		// Token: 0x0400001F RID: 31
		protected Label txtWebUrl;

		// Token: 0x04000020 RID: 32
		protected Label txtWX;

		// Token: 0x04000021 RID: 33
		protected Label txtTotalPeoNum;

		// Token: 0x04000022 RID: 34
		protected Label txtFarmPeoNum;

		// Token: 0x04000023 RID: 35
		protected Label txtTownNum;

		// Token: 0x04000024 RID: 36
		protected Label txtVillageNum;

		// Token: 0x04000025 RID: 37
		protected Label txtperGDP;

		// Token: 0x04000026 RID: 38
		protected Label txtperLFR;

		// Token: 0x04000027 RID: 39
		protected Label txtFarmIncome;

		// Token: 0x04000028 RID: 40
		protected Label txtCityIncome;

		// Token: 0x04000029 RID: 41
		protected Button btnEdit;
	}
}
