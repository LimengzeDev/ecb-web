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
	// Token: 0x02000011 RID: 17
	public class ZB_Assign_Devices_list : AdminCommonJC
	{
		// Token: 0x06000042 RID: 66 RVA: 0x00006F74 File Offset: 0x00005174
		protected void Page_Load(object sender, EventArgs e)
		{
			base.CheckIsHistory(false);
			Guid.TryParse(base.Request.QueryString["id"], out this._assignRecordId);
			if (!base.IsPostBack)
			{
				this.BindData(this._assignRecordId);
			}
		}

		// Token: 0x06000043 RID: 67 RVA: 0x00006FC4 File Offset: 0x000051C4
		private string GetWhere()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("a.AllocationId='" + this._assignRecordId + "'");
			if (!string.IsNullOrEmpty(this.txtBegin.Text.Trim()))
			{
				stringBuilder.Append(" and CreateTime>=CONVERT(datetime, '" + DateTime.Parse(this.txtBegin.Text.Trim()).ToString("yyyy-MM-dd 00:00:00") + "',120)");
			}
			if (!string.IsNullOrEmpty(this.txtEnd.Text.Trim()))
			{
				stringBuilder.Append(" and CreateTime<=CONVERT(datetime, '" + DateTime.Parse(this.txtEnd.Text.Trim()).ToString("yyyy-MM-dd 23:59:59") + "',120)");
			}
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

		// Token: 0x06000044 RID: 68 RVA: 0x00007154 File Offset: 0x00005354
		private void BindData(Guid id)
		{
			if (id != Guid.Empty)
			{
				string where = this.GetWhere();
				string text = "ZB_DeviceInfo a left join BM_Areas b on a.ColumnId=b.ColumnId left join ZB_Project c on a.ProjectId=c.Id left join ZB_TypeInfo d on a.TypeId=d.Id left join ZB_BrandInfo e on a.ModelId=e.Id left join ZB_Assign_Record f on a.AllocationId=f.Id";
				string showField = "a.*,b.AreaName,c.ProjectName,c.ProjectNo,f.CreateTime AssignRecordTime";
				this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount(text, where, null);
				this.gvInfo.DataSource = GetRecordByPageOrder.GetList(text, this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, showField, where, "a.ColumnId asc", null);
				this.gvInfo.DataBind();
			}
		}

		// Token: 0x06000045 RID: 69 RVA: 0x000071D9 File Offset: 0x000053D9
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.BindData(this._assignRecordId);
		}

		// Token: 0x06000046 RID: 70 RVA: 0x000071EC File Offset: 0x000053EC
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

		// Token: 0x06000047 RID: 71 RVA: 0x0000730E File Offset: 0x0000550E
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.BindData(this._assignRecordId);
		}

		// Token: 0x04000076 RID: 118
		private Guid _assignRecordId;

		// Token: 0x04000077 RID: 119
		private BM_Areas bllArea = new BM_Areas();

		// Token: 0x04000078 RID: 120
		private WXZB.BLL.ZB_TypeInfo bllType = new WXZB.BLL.ZB_TypeInfo();

		// Token: 0x04000079 RID: 121
		private WXZB.BLL.ZB_BrandInfo bllBrand = new WXZB.BLL.ZB_BrandInfo();

		// Token: 0x0400007A RID: 122
		protected HtmlForm form1;

		// Token: 0x0400007B RID: 123
		protected Panel pnlSelect;

		// Token: 0x0400007C RID: 124
		protected Label Label5;

		// Token: 0x0400007D RID: 125
		protected HiddenField hidPinpaiTxt;

		// Token: 0x0400007E RID: 126
		protected HtmlInputText citySel;

		// Token: 0x0400007F RID: 127
		protected Label LabelType;

		// Token: 0x04000080 RID: 128
		protected HiddenField hidLeiXinTxt;

		// Token: 0x04000081 RID: 129
		protected HtmlInputText citySelType;

		// Token: 0x04000082 RID: 130
		protected TextBox txtBegin;

		// Token: 0x04000083 RID: 131
		protected TextBox txtEnd;

		// Token: 0x04000084 RID: 132
		protected TextBox txtKeyword;

		// Token: 0x04000085 RID: 133
		protected Button btnSearch;

		// Token: 0x04000086 RID: 134
		protected GridView gvInfo;

		// Token: 0x04000087 RID: 135
		protected AspNetPager AspNetPager1;

		// Token: 0x04000088 RID: 136
		protected HiddenField hidBrandId;

		// Token: 0x04000089 RID: 137
		protected HiddenField HiddenFieldType;

		// Token: 0x0400008A RID: 138
		protected HiddenField hidLevel;
	}
}
