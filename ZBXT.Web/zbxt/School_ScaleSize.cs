using System;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;
using ZBXT.BLL;
using ZBXT.Model;

namespace ZBXT.Web.zbxt
{
	// Token: 0x02000007 RID: 7
	public class School_ScaleSize : AdminCommonJC
	{
		// Token: 0x0600001C RID: 28 RVA: 0x00005D8C File Offset: 0x00003F8C
		protected void Page_Load(object sender, EventArgs e)
		{
			if (base.modelAreaUser.IsSchool == 0)
			{
				this.txtArea.Text = "<a onclick='Open()' href='javascript:void(0)'>" + base.modelAreaUser.AreaName + "  </a>";
				this.modelExtent = this.bllExtent.GetModel(base.modelAreaUser.ColumnID);
				if (this.modelExtent != null)
				{
					this.txtTotalPeoNum.Text = ((this.modelExtent.TotalPeoNum == null) ? "" : this.modelExtent.TotalPeoNum.ToString());
					this.txtFarmPeoNum.Text = ((this.modelExtent.FarmPeoNum == null) ? "" : this.modelExtent.FarmPeoNum.ToString());
					this.txtTownNum.Text = ((this.modelExtent.TownNum == null) ? "" : this.modelExtent.TownNum.ToString());
					this.txtVillageNum.Text = ((this.modelExtent.VillageNum == null) ? "" : this.modelExtent.VillageNum.ToString());
					this.txtperGDP.Text = ((this.modelExtent.perGDP == null) ? "" : this.modelExtent.perGDP.ToString());
					this.txtperLFR.Text = ((this.modelExtent.perLFR == null) ? "" : this.modelExtent.perLFR.ToString());
					this.txtFarmIncome.Text = ((this.modelExtent.FarmIncome == null) ? "" : this.modelExtent.FarmIncome.ToString());
					this.txtCityIncome.Text = ((this.modelExtent.CityIncome == null) ? "" : this.modelExtent.CityIncome.ToString());
					this.txtXSchool.Text = this.bllSchool.GetList("EduTypeCode in(211,228)").Tables[0].Rows.Count.ToString();
					this.txtJSchool.Text = this.bllSchool.GetList("EduTypeCode in(3,345)").Tables[0].Rows.Count.ToString();
					this.txtCSchool.Text = this.bllSchool.GetList("EduTypeCode in(31,311,321)").Tables[0].Rows.Count.ToString();
					this.txtWSchool.Text = this.bllSchool.GetList("EduTypeCode =341").Tables[0].Rows.Count.ToString();
					this.txtTSchool.Text = this.bllSchool.GetList("EduTypeCode in(511,512,513,514)").Tables[0].Rows.Count.ToString();
					this.txtDSchool.Text = this.bllSchool.GetList("EduTypeCode =218").Tables[0].Rows.Count.ToString();
					this.txtXClass.Text = this.bllExtentSchool.GetSingle("sum(ClassNum)", string.Format("ColumnPath like'{0}|%' and StageType=2", base.modelAreaUser.ColumnPath)).ToString();
					if (this.txtXClass.Text != "0")
					{
						this.txtXClass.Text = "<a onclick='Open(2)' href='javascript:void(0)'>" + this.txtXClass.Text + "  </a>";
					}
					this.txtCClass.Text = this.bllExtentSchool.GetSingle("sum(ClassNum)", string.Format("ColumnPath like'{0}|%' and StageType=3", base.modelAreaUser.ColumnPath)).ToString();
					if (this.txtCClass.Text != "0")
					{
						this.txtCClass.Text = "<a onclick='Open(3)' href='javascript:void(0)'>" + this.txtCClass.Text + "  </a>";
					}
					this.txtXStu.Text = this.bllExtentSchool.GetSingle("sum(StuNum)", string.Format("ColumnPath like'{0}|%' and StageType=2", base.modelAreaUser.ColumnPath)).ToString();
					if (this.txtXStu.Text != "0")
					{
						this.txtXStu.Text = "<a onclick='Open(2)' href='javascript:void(0)'>" + this.txtXStu.Text + "  </a>";
					}
					this.txtCStu.Text = this.bllExtentSchool.GetSingle("sum(StuNum)", string.Format("ColumnPath like'{0}|%' and StageType=3", base.modelAreaUser.ColumnPath)).ToString();
					if (this.txtCStu.Text != "0")
					{
						this.txtCStu.Text = "<a onclick='Open(3)' href='javascript:void(0)'>" + this.txtCStu.Text + "  </a>";
					}
					this.txtXTeaTotal.Text = this.bllExtentSchool.GetSingle("sum(TeaNum)", string.Format("ColumnPath like'{0}|%' and StageType=2", base.modelAreaUser.ColumnPath)).ToString();
					if (this.txtXTeaTotal.Text != "0")
					{
						this.txtXTeaTotal.Text = "<a onclick='Open(2)' href='javascript:void(0)'>" + this.txtXTeaTotal.Text + "  </a>";
					}
					this.txtCTeaTotal.Text = this.bllExtentSchool.GetSingle("sum(TeaNum)", string.Format("ColumnPath like'{0}|%' and StageType=3", base.modelAreaUser.ColumnPath)).ToString();
					if (this.txtCTeaTotal.Text != "0")
					{
						this.txtCTeaTotal.Text = "<a onclick='Open(3)' href='javascript:void(0)'>" + this.txtCTeaTotal.Text + "  </a>";
					}
					this.txtXTea.Text = this.bllExtentSchool.GetSingle("sum(TaskTeaNum)", string.Format("ColumnPath like'{0}|%' and StageType=2", base.modelAreaUser.ColumnPath)).ToString();
					if (this.txtXTea.Text != "0")
					{
						this.txtXTea.Text = "<a onclick='Open(2)' href='javascript:void(0)'>" + this.txtXTea.Text + "  </a>";
					}
					this.txtCTea.Text = this.bllExtentSchool.GetSingle("sum(TaskTeaNum)", string.Format("ColumnPath like'{0}|%' and StageType=3", base.modelAreaUser.ColumnPath)).ToString();
					if (this.txtCTea.Text != "0")
					{
						this.txtCTea.Text = "<a onclick='Open(3)' href='javascript:void(0)'>" + this.txtCTea.Text + "  </a>";
						return;
					}
				}
			}
			else
			{
				MessageBox.ResponseScript(this, "layer.msg('学校无权访问')");
			}
		}

		// Token: 0x040000D9 RID: 217
		private ZBXT.BLL.BM_Areas_Extentd bllExtent = new ZBXT.BLL.BM_Areas_Extentd();

		// Token: 0x040000DA RID: 218
		private ZBXT.Model.BM_Areas_Extentd modelExtent = new ZBXT.Model.BM_Areas_Extentd();

		// Token: 0x040000DB RID: 219
		private ZBXT.BLL.JC_SchoolInfos_Extend bllExtentSchool = new ZBXT.BLL.JC_SchoolInfos_Extend();

		// Token: 0x040000DC RID: 220
		private YunEdu.BLL.JC_SchoolInfos bllSchool = new YunEdu.BLL.JC_SchoolInfos();

		// Token: 0x040000DD RID: 221
		private YunEdu.Model.JC_SchoolInfos modelSchool = new YunEdu.Model.JC_SchoolInfos();

		// Token: 0x040000DE RID: 222
		protected HtmlForm form1;

		// Token: 0x040000DF RID: 223
		protected Literal txtArea;

		// Token: 0x040000E0 RID: 224
		protected Literal txtTotalPeoNum;

		// Token: 0x040000E1 RID: 225
		protected Literal txtFarmPeoNum;

		// Token: 0x040000E2 RID: 226
		protected Literal txtTownNum;

		// Token: 0x040000E3 RID: 227
		protected Literal txtVillageNum;

		// Token: 0x040000E4 RID: 228
		protected Literal txtperGDP;

		// Token: 0x040000E5 RID: 229
		protected Literal txtperLFR;

		// Token: 0x040000E6 RID: 230
		protected Literal txtFarmIncome;

		// Token: 0x040000E7 RID: 231
		protected Literal txtCityIncome;

		// Token: 0x040000E8 RID: 232
		protected Literal txtXSchool;

		// Token: 0x040000E9 RID: 233
		protected Literal txtJSchool;

		// Token: 0x040000EA RID: 234
		protected Literal txtCSchool;

		// Token: 0x040000EB RID: 235
		protected Literal txtWSchool;

		// Token: 0x040000EC RID: 236
		protected Literal txtTSchool;

		// Token: 0x040000ED RID: 237
		protected Literal txtDSchool;

		// Token: 0x040000EE RID: 238
		protected Literal txtXClass;

		// Token: 0x040000EF RID: 239
		protected Literal txtCClass;

		// Token: 0x040000F0 RID: 240
		protected Literal txtXStu;

		// Token: 0x040000F1 RID: 241
		protected Literal txtCStu;

		// Token: 0x040000F2 RID: 242
		protected Literal txtXTeaTotal;

		// Token: 0x040000F3 RID: 243
		protected Literal txtXTea;

		// Token: 0x040000F4 RID: 244
		protected Literal txtCTeaTotal;

		// Token: 0x040000F5 RID: 245
		protected Literal txtCTea;
	}
}
