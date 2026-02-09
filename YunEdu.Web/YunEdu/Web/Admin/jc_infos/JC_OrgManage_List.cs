using System;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common.DEncrypt;
using YunEdu.Model;

namespace YunEdu.Web.Admin.jc_infos
{
	// Token: 0x02000160 RID: 352
	public class JC_OrgManage_List : AdminCommonJC
	{
		// Token: 0x060009ED RID: 2541 RVA: 0x000DA4F6 File Offset: 0x000D86F6
		protected void Page_Load(object sender, EventArgs e)
		{
			this._purl = DESEncrypt.Encrypt(base.Request.Url.AbsolutePath);
			this.GetArea();
		}

		// Token: 0x060009EE RID: 2542 RVA: 0x000DA51C File Offset: 0x000D871C
		private void GetArea()
		{
			string columnPath;
			if (!base.IsPostBack)
			{
				columnPath = base.modelAreaUser.ColumnPath;
				if (base.modelAreaUser.ColumnDepth > 2)
				{
					string[] array = base.modelAreaUser.ColumnPath.Split(new char[]
					{
						'|'
					});
					this.hidCountyId.Value = array[2];
				}
			}
			else
			{
				if (string.IsNullOrEmpty(this.hidCountyId.Value))
				{
					return;
				}
				this.modelArea = this.bllArea.GetModel(int.Parse(this.hidCountyId.Value));
				if (this.modelArea == null)
				{
					return;
				}
				columnPath = this.modelArea.ColumnPath;
			}
			if (string.IsNullOrEmpty(columnPath))
			{
				return;
			}
			string[] array2 = columnPath.Split(new char[]
			{
				'|'
			});
			switch (array2.Length)
			{
			case 1:
				this.bllArea.BindAreaDropDown(this.S1, array2[0], base.IsPostBack, "", "请选择市", "", false);
				return;
			case 2:
				this.bllArea.BindAreaDropDown(this.S1, array2[0], base.IsPostBack, array2[1], "请选择市", "", false);
				this.bllArea.BindAreaDropDown(this.S2, array2[1], base.IsPostBack, "", "请选择县区", "", false);
				return;
			case 3:
				this.bllArea.BindAreaDropDown(this.S1, array2[0], base.IsPostBack, array2[1], "请选择市", "", false);
				this.bllArea.BindAreaDropDown(this.S2, array2[1], base.IsPostBack, array2[2], "请选择县区", "", false);
				this.pnlAdminTop.Visible = false;
				return;
			case 4:
				this.bllArea.BindAreaDropDown(this.S1, array2[0], base.IsPostBack, array2[1], "请选择市", "", false);
				this.bllArea.BindAreaDropDown(this.S2, array2[1], base.IsPostBack, array2[2], "请选择县区", "", false);
				return;
			case 5:
				this.bllArea.BindAreaDropDown(this.S1, array2[0], base.IsPostBack, array2[1], "请选择市", "", false);
				this.bllArea.BindAreaDropDown(this.S2, array2[1], base.IsPostBack, array2[2], "请选择县区", "", false);
				return;
			default:
				return;
			}
		}

		// Token: 0x040013CC RID: 5068
		private YunEdu.BLL.JC_Department bllDept = new YunEdu.BLL.JC_Department();

		// Token: 0x040013CD RID: 5069
		private YunEdu.Model.JC_Department modeDept = new YunEdu.Model.JC_Department();

		// Token: 0x040013CE RID: 5070
		private AdminCommon ac = new AdminCommon();

		// Token: 0x040013CF RID: 5071
		private YunEdu.BLL.BM_Areas bllArea = new YunEdu.BLL.BM_Areas();

		// Token: 0x040013D0 RID: 5072
		private YunEdu.Model.BM_Areas modelArea = new YunEdu.Model.BM_Areas();

		// Token: 0x040013D1 RID: 5073
		public string _purl = string.Empty;

		// Token: 0x040013D2 RID: 5074
		protected HtmlForm form1;

		// Token: 0x040013D3 RID: 5075
		protected Panel pnlAdminTop;

		// Token: 0x040013D4 RID: 5076
		protected DropDownList S1;

		// Token: 0x040013D5 RID: 5077
		protected DropDownList S2;

		// Token: 0x040013D6 RID: 5078
		protected HtmlAnchor colorbox;

		// Token: 0x040013D7 RID: 5079
		protected HiddenField hidCountyId;

		// Token: 0x040013D8 RID: 5080
		protected HiddenField hidOrgName;

		// Token: 0x040013D9 RID: 5081
		protected HiddenField hidDeptName;

		// Token: 0x040013DA RID: 5082
		protected HiddenField hidAddDeptSuccess;

		// Token: 0x040013DB RID: 5083
		protected HiddenField hidAddOrgSuccess;
	}
}
