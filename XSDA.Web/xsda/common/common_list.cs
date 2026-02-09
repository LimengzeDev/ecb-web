using System;
using System.Text;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Wuqi.Webdiyer;
using XSDA.BLL;
using XSDA.Model;
using XYArea.Basic;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace XSDA.Web.xsda.common
{
	// Token: 0x0200001D RID: 29
	public class common_list : AdminCommonJC
	{
		// Token: 0x060000C5 RID: 197 RVA: 0x0000DEDC File Offset: 0x0000C0DC
		protected void Page_Load(object sender, EventArgs e)
		{
			this.Area_Basic1.DefaultColumnPath = base.modelAreaUser.ColumnPath;
			if (!base.IsPostBack)
			{
				GetRecordByPageOrder.BindDropDownList(this.ddlType, new XSDA.BLL.DA_ZD_CommonType().GetList("1=1 order by orderid").Tables[0], "", "TypeText", "ID", "请选择类别", "");
				if (base.modelAreaUser.ColumnDepth > 3)
				{
					this.Bind();
				}
			}
		}

		// Token: 0x060000C6 RID: 198 RVA: 0x0000DF5C File Offset: 0x0000C15C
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
			if (base.modelAreaUser.ColumnDepth <= 3)
			{
				this.btnAdd.Visible = false;
			}
		}

		// Token: 0x060000C7 RID: 199 RVA: 0x0000E024 File Offset: 0x0000C224
		private void Bind()
		{
			this.AspNetPager1.RecordCount = this.bllCommon.GetRecordCount(this.GetWhere());
			this.gvInfo.DataSource = GetRecordByPageOrder.GetList("DA_ZD_Common inner join DA_ZD_CommonType ZD_TYPE on ZD_TYPE.id=DA_ZD_Common.CommonTypeId", this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, "DA_ZD_Common.*,TypeText", this.GetWhere(), "ZD_TYPE.OrderId,DA_ZD_Common.OrderId,DA_ZD_Common.ModifyTime desc,DA_ZD_Common.CreateTime desc", null);
			this.gvInfo.DataBind();
		}

		// Token: 0x060000C8 RID: 200 RVA: 0x0000E094 File Offset: 0x0000C294
		private string GetWhere()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendFormat(" DA_ZD_Common.SchoolColumnId={0} ", this.Area_Basic1.CurrentColumnId);
			if (!string.IsNullOrEmpty(this.txtKeywords.Text.Trim()))
			{
				stringBuilder.AppendFormat(" and (ItemText like '%{0}%' or ItemValue like '%{0}%')", DataSecurity.FilteSQLStrAll(this.txtKeywords.Text.Trim()));
			}
			if (!string.IsNullOrEmpty(this.ddlType.SelectedValue))
			{
				stringBuilder.Append(" and CommonTypeId='" + this.ddlType.SelectedValue + "'");
			}
			return stringBuilder.ToString();
		}

		// Token: 0x060000C9 RID: 201 RVA: 0x0000E134 File Offset: 0x0000C334
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x060000CA RID: 202 RVA: 0x0000E13C File Offset: 0x0000C33C
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x060000CB RID: 203 RVA: 0x0000E144 File Offset: 0x0000C344
		protected void btnDel_Click(object sender, EventArgs e)
		{
			foreach (object obj in this.gvInfo.Rows)
			{
				GridViewRow gridViewRow = (GridViewRow)obj;
				CheckBox checkBox = (CheckBox)gridViewRow.FindControl("chkItem1");
				if (checkBox != null && checkBox.Checked)
				{
					this.modelCommon = this.bllCommon.GetModel(new Guid(this.gvInfo.DataKeys[gridViewRow.RowIndex][0].ToString()));
					if (this.modelCommon != null)
					{
						this.bllCommon.Delete(this.modelCommon.ID);
					}
				}
			}
			this.Bind();
		}

		// Token: 0x060000CC RID: 204 RVA: 0x0000E218 File Offset: 0x0000C418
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

		// Token: 0x060000CD RID: 205 RVA: 0x0000E250 File Offset: 0x0000C450
		public string GetTypeName(Guid typeId)
		{
			string result = string.Empty;
			if (typeId != Guid.Empty)
			{
				XSDA.Model.DA_ZD_CommonType model = new XSDA.BLL.DA_ZD_CommonType().GetModel(typeId);
				if (model != null)
				{
					result = model.TypeText;
				}
			}
			return result;
		}

		// Token: 0x060000CE RID: 206 RVA: 0x0000E288 File Offset: 0x0000C488
		protected void btnSort_Click(object sender, EventArgs e)
		{
			int value = 0;
			foreach (object obj in this.gvInfo.Rows)
			{
				GridViewRow gridViewRow = (GridViewRow)obj;
				this.modelCommon = this.bllCommon.GetModel((Guid)this.gvInfo.DataKeys[gridViewRow.RowIndex][0]);
				if (this.modelCommon != null)
				{
					TextBox textBox = (TextBox)gridViewRow.FindControl("txtOrder");
					if (int.TryParse(textBox.Text, out value))
					{
						this.modelCommon.OrderId = new int?(value);
						this.bllCommon.Update(this.modelCommon);
					}
				}
			}
			this.Bind();
		}

		// Token: 0x04000146 RID: 326
		private YunEdu.Model.BM_Areas modelBM = new YunEdu.Model.BM_Areas();

		// Token: 0x04000147 RID: 327
		private YunEdu.BLL.BM_Areas bllBM = new YunEdu.BLL.BM_Areas();

		// Token: 0x04000148 RID: 328
		private XSDA.BLL.DA_ZD_Common bllCommon = new XSDA.BLL.DA_ZD_Common();

		// Token: 0x04000149 RID: 329
		private XSDA.Model.DA_ZD_Common modelCommon = new XSDA.Model.DA_ZD_Common();

		// Token: 0x0400014A RID: 330
		protected HtmlForm form1;

		// Token: 0x0400014B RID: 331
		protected Panel PnlAdminTop;

		// Token: 0x0400014C RID: 332
		protected Area_Basic Area_Basic1;

		// Token: 0x0400014D RID: 333
		protected DropDownList ddlType;

		// Token: 0x0400014E RID: 334
		protected TextBox txtKeywords;

		// Token: 0x0400014F RID: 335
		protected Button btnSearch;

		// Token: 0x04000150 RID: 336
		protected GridView gvInfo;

		// Token: 0x04000151 RID: 337
		protected Panel pnlButtons;

		// Token: 0x04000152 RID: 338
		protected AspNetPager AspNetPager1;

		// Token: 0x04000153 RID: 339
		protected CheckBox chkAll1;

		// Token: 0x04000154 RID: 340
		protected Button btnDel;

		// Token: 0x04000155 RID: 341
		protected HtmlInputButton btnAdd;

		// Token: 0x04000156 RID: 342
		protected Button btnSort;
	}
}
