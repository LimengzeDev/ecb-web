using System;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using OA.BLL;
using OA.Common;
using OA.Model;
using YunEdu.Authority;

namespace OA.Web.oa.Admin.Goods
{
	// Token: 0x02000060 RID: 96
	public class Goods_Repair_Type_cu : AdminCommonJC
	{
		// Token: 0x06000247 RID: 583 RVA: 0x0002E958 File Offset: 0x0002CB58
		protected void Page_Load(object sender, EventArgs e)
		{
			this._style = base.Request.QueryString["style"];
			this._MenuId = base.Request.QueryString["MenuId"];
			if (!base.IsPostBack)
			{
				if (!string.IsNullOrEmpty(this._style))
				{
					this.dropStyle.SelectedValue = this._style;
				}
				this.DefaultDataBound();
			}
		}

		// Token: 0x06000248 RID: 584 RVA: 0x0002E9C8 File Offset: 0x0002CBC8
		private void DefaultDataBound()
		{
			if (!string.IsNullOrEmpty(base.Request.QueryString["id"]))
			{
				this.modelreptype = this.bllreptype.GetModel(int.Parse(base.Request.QueryString["id"]));
				this.txtNo.Value = this.modelreptype.TypeNo;
				this.txtName.Value = this.modelreptype.TypeName;
				this.dropStyle.SelectedValue = this.modelreptype.StyleID.ToString();
				this.txtSort.Value = this.modelreptype.SortID.ToString();
				return;
			}
			this.txtNo.Value = GetRecordByPageOrder.GetAutoNumber("WP", "OA_Goods_RepairType", "TypeNo");
		}

		// Token: 0x06000249 RID: 585 RVA: 0x0002EAB4 File Offset: 0x0002CCB4
		protected void btnSubmit_Click(object sender, EventArgs e)
		{
			if (!string.IsNullOrEmpty(base.Request.QueryString["id"]))
			{
				this.modelreptype = this.bllreptype.GetModel(int.Parse(base.Request.QueryString["id"]));
			}
			else
			{
				this.modelreptype = new OA.Model.OA_Goods_RepairType();
				this.modelreptype.CreateTime = new DateTime?(DateTime.Now);
				this.modelreptype.CreateUser = new Guid(base.UserId);
				this.modelreptype.ColumnID = new int?(base.modelAreaUser.ColumnID);
				this.modelreptype.ColumnPath = base.modelAreaUser.ColumnPath;
			}
			this.modelreptype.TypeNo = this.txtNo.Value;
			this.modelreptype.TypeName = this.txtName.Value;
			this.modelreptype.StyleID = new int?(int.Parse(this.dropStyle.SelectedValue));
			this.modelreptype.SortID = new int?(int.Parse(this.txtSort.Value));
			if (!string.IsNullOrEmpty(base.Request.QueryString["id"]))
			{
				this.bllreptype.Update(this.modelreptype);
			}
			else
			{
				this.bllreptype.Add(this.modelreptype);
			}
			MessageBox.ShowAndRedirect(this, "操作成功", "goods_repair_type.aspx?style=" + this._style + "&MenuId=" + this._MenuId);
		}

		// Token: 0x040004B2 RID: 1202
		private OA.BLL.OA_Goods_RepairType bllreptype = new OA.BLL.OA_Goods_RepairType();

		// Token: 0x040004B3 RID: 1203
		private OA.Model.OA_Goods_RepairType modelreptype = new OA.Model.OA_Goods_RepairType();

		// Token: 0x040004B4 RID: 1204
		private string _MenuId = string.Empty;

		// Token: 0x040004B5 RID: 1205
		private string _style = string.Empty;

		// Token: 0x040004B6 RID: 1206
		protected HtmlForm form1;

		// Token: 0x040004B7 RID: 1207
		protected HtmlInputText txtNo;

		// Token: 0x040004B8 RID: 1208
		protected HtmlInputText txtName;

		// Token: 0x040004B9 RID: 1209
		protected DropDownList dropStyle;

		// Token: 0x040004BA RID: 1210
		protected HtmlInputText txtSort;

		// Token: 0x040004BB RID: 1211
		protected Button btnSubmit;
	}
}
