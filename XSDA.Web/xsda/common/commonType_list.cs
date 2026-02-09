using System;
using System.Linq;
using System.Text;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Wuqi.Webdiyer;
using XSDA.BLL;
using XSDA.Model;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace XSDA.Web.xsda.common
{
	// Token: 0x0200001B RID: 27
	public class commonType_list : AdminCommonJC
	{
		// Token: 0x060000B7 RID: 183 RVA: 0x0000D55C File Offset: 0x0000B75C
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.IsPostBack)
			{
				if (!base.RoleLevel.Contains(1.ToString()))
				{
					throw new Exception("您没有权限 , 当前页面需要省级管理员权限");
				}
				this.Bind();
			}
		}

		// Token: 0x060000B8 RID: 184 RVA: 0x0000D598 File Offset: 0x0000B798
		protected override void OnLoadComplete(EventArgs e)
		{
			base.InitControlAuthority(this);
			this.chkAll1.Checked = false;
			this.gvInfo.Columns[0].Visible = (this.chkAll1.Visible = this.btnDel.Visible);
			if (base.modelAreaUser.ColumnDepth > 3)
			{
				this.gvInfo.Columns[1].Visible = false;
			}
			if (this.gvInfo.Rows.Count == 0)
			{
				this.chkAll1.Visible = (this.btnDel.Visible = (this.btnSort.Visible = false));
			}
		}

		// Token: 0x060000B9 RID: 185 RVA: 0x0000D648 File Offset: 0x0000B848
		private void Bind()
		{
			this.AspNetPager1.RecordCount = this.bllCommonType.GetRecordCount(this.GetWhere());
			this.gvInfo.DataSource = GetRecordByPageOrder.GetList("DA_ZD_CommonType", this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, "*", this.GetWhere(), "OrderId,ModifyTime desc,CreateTime desc", null);
			this.gvInfo.DataBind();
		}

		// Token: 0x060000BA RID: 186 RVA: 0x0000D6B8 File Offset: 0x0000B8B8
		private string GetWhere()
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (!string.IsNullOrEmpty(this.txtKeywords.Text.Trim()))
			{
				stringBuilder.AppendFormat(" TypeText like '%{0}%' or TypeValue like '%{0}%'", DataSecurity.FilteSQLStrAll(this.txtKeywords.Text.Trim()));
			}
			return stringBuilder.ToString();
		}

		// Token: 0x060000BB RID: 187 RVA: 0x0000D709 File Offset: 0x0000B909
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x060000BC RID: 188 RVA: 0x0000D711 File Offset: 0x0000B911
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x060000BD RID: 189 RVA: 0x0000D71C File Offset: 0x0000B91C
		protected void btnDel_Click(object sender, EventArgs e)
		{
			foreach (object obj in this.gvInfo.Rows)
			{
				GridViewRow gridViewRow = (GridViewRow)obj;
				CheckBox checkBox = (CheckBox)gridViewRow.FindControl("chkItem1");
				if (checkBox != null && checkBox.Checked)
				{
					this.modelCommonType = this.bllCommonType.GetModel(new Guid(this.gvInfo.DataKeys[gridViewRow.RowIndex][0].ToString()));
					if (this.modelCommonType != null)
					{
						this.bllCommonType.Delete(this.modelCommonType.ID);
					}
				}
			}
			this.Bind();
		}

		// Token: 0x060000BE RID: 190 RVA: 0x0000D7F0 File Offset: 0x0000B9F0
		public string GetSchoolName(string strSchoolId)
		{
			string result = string.Empty;
			if (!string.IsNullOrEmpty(strSchoolId))
			{
				YunEdu.Model.BM_Areas model = new YunEdu.BLL.BM_Areas().GetModel(int.Parse(strSchoolId));
				if (model != null)
				{
					result = model.AreaName;
				}
			}
			return result;
		}

		// Token: 0x060000BF RID: 191 RVA: 0x0000D828 File Offset: 0x0000BA28
		protected void btnSort_Click(object sender, EventArgs e)
		{
			int value = 0;
			foreach (object obj in this.gvInfo.Rows)
			{
				GridViewRow gridViewRow = (GridViewRow)obj;
				this.modelCommonType = this.bllCommonType.GetModel((Guid)this.gvInfo.DataKeys[gridViewRow.RowIndex][0]);
				if (this.modelCommonType != null)
				{
					TextBox textBox = (TextBox)gridViewRow.FindControl("txtOrder");
					if (int.TryParse(textBox.Text, out value))
					{
						this.modelCommonType.OrderId = new int?(value);
						this.bllCommonType.Update(this.modelCommonType);
					}
				}
			}
			this.Bind();
		}

		// Token: 0x04000128 RID: 296
		private YunEdu.Model.BM_Areas modelBM = new YunEdu.Model.BM_Areas();

		// Token: 0x04000129 RID: 297
		private YunEdu.BLL.BM_Areas bllBM = new YunEdu.BLL.BM_Areas();

		// Token: 0x0400012A RID: 298
		private XSDA.BLL.DA_ZD_CommonType bllCommonType = new XSDA.BLL.DA_ZD_CommonType();

		// Token: 0x0400012B RID: 299
		private XSDA.Model.DA_ZD_CommonType modelCommonType = new XSDA.Model.DA_ZD_CommonType();

		// Token: 0x0400012C RID: 300
		protected HtmlForm form1;

		// Token: 0x0400012D RID: 301
		protected Panel PnlAdminTop;

		// Token: 0x0400012E RID: 302
		protected TextBox txtKeywords;

		// Token: 0x0400012F RID: 303
		protected Button btnSearch;

		// Token: 0x04000130 RID: 304
		protected GridView gvInfo;

		// Token: 0x04000131 RID: 305
		protected Panel pnlButtons;

		// Token: 0x04000132 RID: 306
		protected AspNetPager AspNetPager1;

		// Token: 0x04000133 RID: 307
		protected CheckBox chkAll1;

		// Token: 0x04000134 RID: 308
		protected Button btnDel;

		// Token: 0x04000135 RID: 309
		protected HtmlInputButton btnAdd;

		// Token: 0x04000136 RID: 310
		protected Button btnSort;
	}
}
