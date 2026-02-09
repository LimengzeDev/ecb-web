using System;
using System.Data;
using System.Text;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Wuqi.Webdiyer;
using WXZB.BLL;
using WXZB.Model;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;

namespace WXZB.Web.wxzb.QRcode
{
	// Token: 0x02000017 RID: 23
	public class ZB_ProjectAudit_Devices : AdminCommonJC
	{
		// Token: 0x06000064 RID: 100 RVA: 0x00008040 File Offset: 0x00006240
		protected void Page_Load(object sender, EventArgs e)
		{
			base.CheckIsHistory(false);
			Guid.TryParse(base.Request.QueryString["id"], out this._projectId);
			if (!base.IsPostBack)
			{
				this.BindData(this._projectId);
			}
		}

		// Token: 0x06000065 RID: 101 RVA: 0x00008090 File Offset: 0x00006290
		private string GetWhere()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("a.ProjectId='" + this._projectId + "'");
			if (!string.IsNullOrEmpty(this.txtKeyword.Text.Trim()))
			{
				stringBuilder.AppendFormat(" and (a.DeviceName like '{0}%' or a.DeviceCode like '{0}%')", DataSecurity.FilteSQLStr(this.txtKeyword.Text.Trim()));
			}
			if (!string.IsNullOrEmpty(this.hidBrandId.Value))
			{
				stringBuilder.Append(" and e.BrandPath like '%" + this.hidBrandId.Value + "%'");
			}
			if (!string.IsNullOrEmpty(this.HiddenFieldType.Value))
			{
				stringBuilder.Append(" and d.TypePath LIKE '%" + this.HiddenFieldType.Value + "%'");
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06000066 RID: 102 RVA: 0x0000817C File Offset: 0x0000637C
		private void BindData(Guid id)
		{
			if (id != Guid.Empty)
			{
				string where = this.GetWhere();
				string text = "ZB_DeviceInfo a left join BM_Areas b on a.ColumnId=b.ColumnId left join ZB_Project c on a.ProjectId=c.Id left join ZB_TypeInfo d on a.TypeId=d.Id left join ZB_BrandInfo e on a.ModelId=e.Id";
				string showField = "a.*,b.AreaName,c.ProjectName,c.ProjectNo";
				this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount(text, where, null);
				this.gvInfo.DataSource = GetRecordByPageOrder.GetList(text, this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, showField, where, "a.ColumnId asc", null);
				this.gvInfo.DataBind();
			}
		}

		// Token: 0x06000067 RID: 103 RVA: 0x00008201 File Offset: 0x00006401
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.BindData(this._projectId);
		}

		// Token: 0x06000068 RID: 104 RVA: 0x00008214 File Offset: 0x00006414
		protected void gvInfo_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			if (e.Row.RowType == DataControlRowType.DataRow)
			{
				Label label = e.Row.FindControl("lblType") as Label;
				Label label2 = e.Row.FindControl("lblBrand") as Label;
				Label label3 = e.Row.FindControl("lblModel") as Label;
				DataRowView dataRowView = e.Row.DataItem as DataRowView;
				WXZB.Model.ZB_TypeInfo model = this.bllType.GetModel(int.Parse(dataRowView["TypeId"].ToString()));
				if (model != null)
				{
					label.Text = model.TypeName;
				}
				WXZB.Model.ZB_BrandInfo model2 = this.bllBrand.GetModel(int.Parse(dataRowView["ModelId"].ToString()));
				if (model2 != null)
				{
					label3.Text = model2.BrandName;
					WXZB.Model.ZB_BrandInfo model3 = this.bllBrand.GetModel(model2.ParentID.Value);
					label2.Text = model3.BrandName;
				}
			}
		}

		// Token: 0x06000069 RID: 105 RVA: 0x00008336 File Offset: 0x00006536
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.BindData(this._projectId);
		}

		// Token: 0x040000B6 RID: 182
		private Guid _projectId;

		// Token: 0x040000B7 RID: 183
		private BM_Areas bllArea = new BM_Areas();

		// Token: 0x040000B8 RID: 184
		private WXZB.BLL.ZB_TypeInfo bllType = new WXZB.BLL.ZB_TypeInfo();

		// Token: 0x040000B9 RID: 185
		private WXZB.BLL.ZB_BrandInfo bllBrand = new WXZB.BLL.ZB_BrandInfo();

		// Token: 0x040000BA RID: 186
		protected HtmlForm form1;

		// Token: 0x040000BB RID: 187
		protected Panel pnlSelect;

		// Token: 0x040000BC RID: 188
		protected Label Label5;

		// Token: 0x040000BD RID: 189
		protected HiddenField hidPinpaiTxt;

		// Token: 0x040000BE RID: 190
		protected HtmlInputText citySel;

		// Token: 0x040000BF RID: 191
		protected Label LabelType;

		// Token: 0x040000C0 RID: 192
		protected HiddenField hidLeiXinTxt;

		// Token: 0x040000C1 RID: 193
		protected HtmlInputText citySelType;

		// Token: 0x040000C2 RID: 194
		protected TextBox txtKeyword;

		// Token: 0x040000C3 RID: 195
		protected Button btnSearch;

		// Token: 0x040000C4 RID: 196
		protected GridView gvInfo;

		// Token: 0x040000C5 RID: 197
		protected AspNetPager AspNetPager1;

		// Token: 0x040000C6 RID: 198
		protected HiddenField hidBrandId;

		// Token: 0x040000C7 RID: 199
		protected HiddenField HiddenFieldType;

		// Token: 0x040000C8 RID: 200
		protected HiddenField hidLevel;
	}
}
