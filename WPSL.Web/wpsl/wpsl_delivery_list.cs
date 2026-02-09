using System;
using System.Data;
using System.Text;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using WPSL.BLL;
using WPSL.Model;
using Wuqi.Webdiyer;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace WPSL.Web.wpsl
{
	// Token: 0x02000019 RID: 25
	public class wpsl_delivery_list : AdminCommonJC
	{
		// Token: 0x060000BD RID: 189 RVA: 0x00012830 File Offset: 0x00010A30
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.IsPostBack)
			{
				this.TypeBind(0);
				this.BrandBind(0);
				this.InitBind();
			}
		}

		// Token: 0x060000BE RID: 190 RVA: 0x00012864 File Offset: 0x00010A64
		private void InitBind()
		{
			string strWhere = this.GetWhere().ToString();
			this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount("wpsl_delivery INNER JOIN wpsl_delivery_detail ON wpsl_delivery.DeliveryNo=wpsl_delivery_detail.DeliveryNo", strWhere, null);
			this.gvData.DataSource = GetRecordByPageOrder.GetList("wpsl_delivery INNER JOIN wpsl_delivery_detail ON wpsl_delivery.DeliveryNo=wpsl_delivery_detail.DeliveryNo", this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, "ApplyNo,Deliverer,DeliverTime,SerialNo,Num", strWhere, "DeliverTime DESC", null);
			this.gvData.DataBind();
		}

		// Token: 0x060000BF RID: 191 RVA: 0x000128DC File Offset: 0x00010ADC
		private StringBuilder GetWhere()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("wpsl_delivery.ColumnId=" + base.modelAreaUser.ColumnID);
			if (!string.IsNullOrEmpty(this.txtStart.Text.Trim()))
			{
				DateTime minValue = DateTime.MinValue;
				if (DateTime.TryParse(this.txtStart.Text.Trim(), out minValue))
				{
					stringBuilder.Append(" and DeliverTime>='" + minValue + "'");
				}
			}
			if (!string.IsNullOrEmpty(this.txtEnd.Text.Trim()))
			{
				DateTime minValue2 = DateTime.MinValue;
				if (DateTime.TryParse(this.txtEnd.Text.Trim(), out minValue2))
				{
					stringBuilder.Append(" and DeliverTime<='" + minValue2.AddDays(1.0).AddMilliseconds(-1.0) + "'");
				}
			}
			if (!string.IsNullOrEmpty(this.ddlType.SelectedValue))
			{
				stringBuilder.Append(" and SerialNo IN(SELECT SerialNo FROM wpsl_goods WHERE SerialNo=wpsl_delivery_detail.SerialNo AND TypeId=" + this.ddlType.SelectedValue + ")");
			}
			if (!string.IsNullOrEmpty(this.ddlBrand.SelectedValue))
			{
				stringBuilder.Append(" and SerialNo IN(SELECT SerialNo FROM wpsl_goods WHERE SerialNo=wpsl_delivery_detail.SerialNo AND BrandId=" + this.ddlBrand.SelectedValue + ")");
			}
			if (!string.IsNullOrEmpty(this.txtKeywords.Text.Trim()))
			{
				string selectedValue = this.ddlSelect.SelectedValue;
				if (selectedValue != null)
				{
					if (!(selectedValue == "1"))
					{
						if (!(selectedValue == "2"))
						{
							if (selectedValue == "3")
							{
								stringBuilder.AppendFormat(" and SerialNo IN(SELECT SerialNo FROM wpsl_goods WHERE SerialNo=wpsl_delivery_detail.SerialNo AND CHARINDEX('{0}',Name)>0)", DataSecurity.FilteSQLStrAll(this.txtKeywords.Text.Trim()));
							}
						}
						else
						{
							stringBuilder.AppendFormat(" and CHARINDEX('{0}',SerialNo)>0", DataSecurity.FilteSQLStrAll(this.txtKeywords.Text.Trim()));
						}
					}
					else
					{
						stringBuilder.AppendFormat(" and CHARINDEX('{0}',ApplyNo)>0", DataSecurity.FilteSQLStrAll(this.txtKeywords.Text.Trim()));
					}
				}
			}
			return stringBuilder;
		}

		// Token: 0x060000C0 RID: 192 RVA: 0x00012B38 File Offset: 0x00010D38
		private void TypeBind(int id = 0)
		{
			if (this.ddlType.Items.Count == 0)
			{
				this.ddlType.Items.Add(new ListItem("==请选择类型==", ""));
			}
			DataTable dataTable = new WPSL.BLL.wpsl_goods_type().GetList(0, string.Concat(new object[]
			{
				"ColumnId=",
				base.modelAreaUser.ColumnID,
				" AND ParentId=",
				id
			}), "SortId").Tables[0];
			foreach (object obj in dataTable.Rows)
			{
				DataRow dataRow = (DataRow)obj;
				int num = int.Parse(dataRow["TypeDepth"].ToString());
				string text = dataRow["TypeName"].ToString();
				if (text.Length > 12)
				{
					text = text.Substring(0, 12) + "…";
				}
				if (num > 1)
				{
					string str = "";
					for (int i = 2; i < num; i++)
					{
						str += "&nbsp;&nbsp;";
					}
					if (dataTable.Rows.Count - dataTable.Rows.IndexOf(dataRow) == 1)
					{
						text = str + "┖" + text;
					}
					else
					{
						text = str + "┠" + text;
					}
				}
				this.ddlType.Items.Add(new ListItem(base.Server.HtmlDecode(text), dataRow["Id"].ToString()));
				this.TypeBind(int.Parse(dataRow["id"].ToString()));
			}
		}

		// Token: 0x060000C1 RID: 193 RVA: 0x00012D70 File Offset: 0x00010F70
		private void BrandBind(int id = 0)
		{
			if (this.ddlBrand.Items.Count == 0)
			{
				this.ddlBrand.Items.Add(new ListItem("==请选择品牌==", ""));
			}
			DataTable dataTable = new WPSL.BLL.wpsl_goods_brand().GetList(0, string.Concat(new object[]
			{
				"ColumnId=",
				base.modelAreaUser.ColumnID,
				" AND ParentId=",
				id
			}), "SortId").Tables[0];
			foreach (object obj in dataTable.Rows)
			{
				DataRow dataRow = (DataRow)obj;
				int num = int.Parse(dataRow["BrandDepth"].ToString());
				string text = dataRow["BrandName"].ToString();
				if (text.Length > 12)
				{
					text = text.Substring(0, 12) + "…";
				}
				if (num > 1)
				{
					string str = "";
					for (int i = 2; i < num; i++)
					{
						str += "&nbsp;&nbsp;";
					}
					if (dataTable.Rows.Count - dataTable.Rows.IndexOf(dataRow) == 1)
					{
						text = str + "┖" + text;
					}
					else
					{
						text = str + "┠" + text;
					}
				}
				this.ddlBrand.Items.Add(new ListItem(base.Server.HtmlDecode(text), dataRow["Id"].ToString()));
				this.BrandBind(int.Parse(dataRow["id"].ToString()));
			}
		}

		// Token: 0x060000C2 RID: 194 RVA: 0x00012FA8 File Offset: 0x000111A8
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.InitBind();
		}

		// Token: 0x060000C3 RID: 195 RVA: 0x00012FB2 File Offset: 0x000111B2
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.InitBind();
		}

		// Token: 0x060000C4 RID: 196 RVA: 0x00012FBC File Offset: 0x000111BC
		protected void gvData_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			if (e.Row.RowType == DataControlRowType.DataRow)
			{
				DataRowView dataRowView = e.Row.DataItem as DataRowView;
				WPSL.Model.wpsl_goods model = this.bllGoods.GetModel(dataRowView["SerialNo"].ToString());
				if (model != null)
				{
					e.Row.Cells[2].Text = string.Concat(new string[]
					{
						"<span class=\"goods\" title=\"",
						model.Name,
						"\">",
						model.Name,
						"</span>"
					});
					e.Row.Cells[5].Text = model.Unit;
					WPSL.Model.wpsl_goods_type model2 = new WPSL.BLL.wpsl_goods_type().GetModel(model.TypeId.Value);
					if (model2 != null)
					{
						e.Row.Cells[3].Text = string.Concat(new string[]
						{
							"<span class=\"goods_type\" title=\"",
							model2.TypeName,
							"\">",
							model2.TypeName,
							"</span>"
						});
					}
					WPSL.Model.wpsl_goods_brand model3 = new WPSL.BLL.wpsl_goods_brand().GetModel((model.BrandId == null) ? 0 : model.BrandId.Value);
					if (model3 != null)
					{
						e.Row.Cells[4].Text = model3.BrandName;
					}
				}
				YunEdu.Model.aspnet_Membership model4 = this.bllMembership.GetModel(new Guid(dataRowView["Deliverer"].ToString()));
				if (model4 != null)
				{
					e.Row.Cells[e.Row.Cells.Count - 2].Text = model4.CName;
				}
				WPSL.Model.wpsl_apply model5 = new WPSL.BLL.wpsl_apply().GetModel(dataRowView["ApplyNo"].ToString());
				if (model5 != null)
				{
					model4 = this.bllMembership.GetModel(model5.Applier);
					if (model4 != null)
					{
						e.Row.Cells[e.Row.Cells.Count - 3].Text = model4.CName;
					}
				}
			}
		}

		// Token: 0x040000DE RID: 222
		private WPSL.BLL.wpsl_goods bllGoods = new WPSL.BLL.wpsl_goods();

		// Token: 0x040000DF RID: 223
		private YunEdu.BLL.aspnet_Membership bllMembership = new YunEdu.BLL.aspnet_Membership();

		// Token: 0x040000E0 RID: 224
		protected HtmlForm form1;

		// Token: 0x040000E1 RID: 225
		protected Panel pnlButtons;

		// Token: 0x040000E2 RID: 226
		protected TextBox txtStart;

		// Token: 0x040000E3 RID: 227
		protected TextBox txtEnd;

		// Token: 0x040000E4 RID: 228
		protected DropDownList ddlType;

		// Token: 0x040000E5 RID: 229
		protected DropDownList ddlBrand;

		// Token: 0x040000E6 RID: 230
		protected DropDownList ddlSelect;

		// Token: 0x040000E7 RID: 231
		protected TextBox txtKeywords;

		// Token: 0x040000E8 RID: 232
		protected Button btnSearch;

		// Token: 0x040000E9 RID: 233
		protected GridView gvData;

		// Token: 0x040000EA RID: 234
		protected AspNetPager AspNetPager1;
	}
}
