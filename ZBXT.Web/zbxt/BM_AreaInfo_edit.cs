using System;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.Authority;
using YunEdu.Common;
using ZBXT.BLL;
using ZBXT.Model;

namespace ZBXT.Web.zbxt
{
	// Token: 0x02000002 RID: 2
	public class BM_AreaInfo_edit : AdminCommonJC
	{
		// Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00000250
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.IsPostBack)
			{
				this.InitData();
			}
		}

		// Token: 0x06000002 RID: 2 RVA: 0x00002060 File Offset: 0x00000260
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

		// Token: 0x06000003 RID: 3 RVA: 0x00002374 File Offset: 0x00000574
		protected void btnSave_Click(object sender, EventArgs e)
		{
			string url = string.Format("/zbxt/BM_AreaInfo_show.aspx?MenuId={0}", base.Request.QueryString["MenuId"]);
			this.modelExtent = this.bllExtent.GetModel(base.modelAreaUser.ColumnID);
			if (this.modelExtent == null)
			{
				this.modelExtent = new ZBXT.Model.BM_Areas_Extentd();
				this.modelExtent.ColumnId = base.modelAreaUser.ColumnID;
				this.modelExtent.ColumnPath = base.modelAreaUser.ColumnPath;
			}
			this.modelExtent.UnitName = this.txtUnitName.Text;
			this.modelExtent.UnitProp = this.txtUnitProp.Text;
			this.modelExtent.UnitLeader = this.txtUnitLeader.Text;
			this.modelExtent.UnitAddr = this.txtUnitAddr.Text;
			this.modelExtent.Telphone = this.txtTelphone.Text;
			this.modelExtent.WX = this.txtWX.Text;
			this.modelExtent.WebUrl = this.txtWebUrl.Text;
			this.modelExtent.TotalPeoNum = new decimal?(this.ValidateNum(this.txtTotalPeoNum.Text, 1));
			this.modelExtent.FarmPeoNum = new decimal?(this.ValidateNum(this.txtFarmPeoNum.Text, 1));
			this.modelExtent.TownNum = new int?(this.ValidateNum(this.txtTownNum.Text));
			this.modelExtent.VillageNum = new int?(this.ValidateNum(this.txtVillageNum.Text));
			this.modelExtent.perGDP = new decimal?(this.ValidateNum(this.txtperGDP.Text, 1));
			this.modelExtent.perLFR = new decimal?(this.ValidateNum(this.txtperLFR.Text, 1));
			this.modelExtent.FarmIncome = new decimal?(this.ValidateNum(this.txtFarmIncome.Text, 1));
			this.modelExtent.CityIncome = new decimal?(this.ValidateNum(this.txtCityIncome.Text, 1));
			if (this.bllExtent.GetModel(base.modelAreaUser.ColumnID) != null)
			{
				if (this.bllExtent.Update(this.modelExtent))
				{
					MessageBox.ShowAndRedirect(this, "操作成功", url);
					return;
				}
			}
			else if (this.bllExtent.Add(this.modelExtent))
			{
				MessageBox.ShowAndRedirect(this, "操作成功", url);
			}
		}

		// Token: 0x06000004 RID: 4 RVA: 0x000025FC File Offset: 0x000007FC
		private int ValidateNum(string num)
		{
			int result;
			if (!string.IsNullOrEmpty(num) && int.TryParse(num, out result))
			{
				return result;
			}
			return 0;
		}

		// Token: 0x06000005 RID: 5 RVA: 0x00002620 File Offset: 0x00000820
		private decimal ValidateNum(string num, int type)
		{
			decimal result;
			if (!string.IsNullOrEmpty(num) && decimal.TryParse(num, out result))
			{
				return result;
			}
			return 0m;
		}

		// Token: 0x06000006 RID: 6 RVA: 0x00002648 File Offset: 0x00000848
		protected void btnBack_Click(object sender, EventArgs e)
		{
			string url = string.Format("/zbxt/BM_AreaInfo_show.aspx?MenuId={0}", base.Request.QueryString["MenuId"]);
			base.Response.Redirect(url);
		}

		// Token: 0x04000001 RID: 1
		private ZBXT.BLL.BM_Areas_Extentd bllExtent = new ZBXT.BLL.BM_Areas_Extentd();

		// Token: 0x04000002 RID: 2
		private ZBXT.Model.BM_Areas_Extentd modelExtent = new ZBXT.Model.BM_Areas_Extentd();

		// Token: 0x04000003 RID: 3
		protected HtmlForm form1;

		// Token: 0x04000004 RID: 4
		protected Literal lblAreaName;

		// Token: 0x04000005 RID: 5
		protected TextBox txtUnitName;

		// Token: 0x04000006 RID: 6
		protected TextBox txtUnitProp;

		// Token: 0x04000007 RID: 7
		protected TextBox txtUnitLeader;

		// Token: 0x04000008 RID: 8
		protected TextBox txtTelphone;

		// Token: 0x04000009 RID: 9
		protected TextBox txtUnitAddr;

		// Token: 0x0400000A RID: 10
		protected TextBox txtWebUrl;

		// Token: 0x0400000B RID: 11
		protected TextBox txtWX;

		// Token: 0x0400000C RID: 12
		protected TextBox txtTotalPeoNum;

		// Token: 0x0400000D RID: 13
		protected TextBox txtFarmPeoNum;

		// Token: 0x0400000E RID: 14
		protected TextBox txtTownNum;

		// Token: 0x0400000F RID: 15
		protected TextBox txtVillageNum;

		// Token: 0x04000010 RID: 16
		protected TextBox txtperGDP;

		// Token: 0x04000011 RID: 17
		protected TextBox txtperLFR;

		// Token: 0x04000012 RID: 18
		protected TextBox txtFarmIncome;

		// Token: 0x04000013 RID: 19
		protected TextBox txtCityIncome;

		// Token: 0x04000014 RID: 20
		protected Button btnSave;

		// Token: 0x04000015 RID: 21
		protected Button btnBack;
	}
}
