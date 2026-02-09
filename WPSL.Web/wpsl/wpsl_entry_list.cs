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
	// Token: 0x0200001A RID: 26
	public class wpsl_entry_list : AdminCommonJC
	{
		// Token: 0x060000C6 RID: 198 RVA: 0x00013260 File Offset: 0x00011460
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.IsPostBack)
			{
				this.TypeBind(0);
				this.BrandBind(0);
				this.InitBind();
			}
		}

		// Token: 0x060000C7 RID: 199 RVA: 0x00013294 File Offset: 0x00011494
		private void InitBind()
		{
			string strWhere = this.GetWhere().ToString();
			this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount("wpsl_entry INNER JOIN wpsl_entry_detail ON wpsl_entry.EntryNo=wpsl_entry_detail.EntryNo", strWhere, null);
			this.gvData.DataSource = GetRecordByPageOrder.GetList("wpsl_entry INNER JOIN wpsl_entry_detail ON wpsl_entry.EntryNo=wpsl_entry_detail.EntryNo", this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, "wpsl_entry.EntryNo,EntryUser,EntryTime,SerialNo,Price,Num", strWhere, "EntryTime DESC", null);
			this.gvData.DataBind();
		}

		// Token: 0x060000C8 RID: 200 RVA: 0x0001330C File Offset: 0x0001150C
		private StringBuilder GetWhere()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("wpsl_entry.ColumnId=" + base.modelAreaUser.ColumnID);
			if (!string.IsNullOrEmpty(this.txtStart.Text.Trim()))
			{
				DateTime minValue = DateTime.MinValue;
				if (DateTime.TryParse(this.txtStart.Text.Trim(), out minValue))
				{
					stringBuilder.Append(" and EntryTime>='" + minValue + "'");
				}
			}
			if (!string.IsNullOrEmpty(this.txtEnd.Text.Trim()))
			{
				DateTime minValue2 = DateTime.MinValue;
				if (DateTime.TryParse(this.txtEnd.Text.Trim(), out minValue2))
				{
					stringBuilder.Append(" and EntryTime<='" + minValue2.AddDays(1.0).AddMilliseconds(-1.0) + "'");
				}
			}
			if (!string.IsNullOrEmpty(this.ddlType.SelectedValue))
			{
				stringBuilder.Append(" and SerialNo IN(SELECT SerialNo FROM wpsl_goods WHERE SerialNo=wpsl_entry_detail.SerialNo AND TypeId=" + this.ddlType.SelectedValue + ")");
			}
			if (!string.IsNullOrEmpty(this.ddlBrand.SelectedValue))
			{
				stringBuilder.Append(" and SerialNo IN(SELECT SerialNo FROM wpsl_goods WHERE SerialNo=wpsl_entry_detail.SerialNo AND BrandId=" + this.ddlBrand.SelectedValue + ")");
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
								stringBuilder.AppendFormat(" and SerialNo IN(SELECT SerialNo FROM wpsl_goods WHERE SerialNo=wpsl_entry_detail.SerialNo AND CHARINDEX('{0}',Name)>0)", DataSecurity.FilteSQLStrAll(this.txtKeywords.Text.Trim()));
							}
						}
						else
						{
							stringBuilder.AppendFormat(" and CHARINDEX('{0}',SerialNo)>0", DataSecurity.FilteSQLStrAll(this.txtKeywords.Text.Trim()));
						}
					}
					else
					{
						stringBuilder.AppendFormat(" and CHARINDEX('{0}',wpsl_entry.EntryNo)>0", DataSecurity.FilteSQLStrAll(this.txtKeywords.Text.Trim()));
					}
				}
			}
			return stringBuilder;
		}

		// Token: 0x060000C9 RID: 201 RVA: 0x00013568 File Offset: 0x00011768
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

		// Token: 0x060000CA RID: 202 RVA: 0x000137A0 File Offset: 0x000119A0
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

		// Token: 0x060000CB RID: 203 RVA: 0x000139D8 File Offset: 0x00011BD8
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.InitBind();
		}

		// Token: 0x060000CC RID: 204 RVA: 0x000139E2 File Offset: 0x00011BE2
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.InitBind();
		}

		// Token: 0x060000CD RID: 205 RVA: 0x000139EC File Offset: 0x00011BEC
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
				YunEdu.Model.aspnet_Membership model4 = this.bllMembership.GetModel(new Guid(dataRowView["EntryUser"].ToString()));
				if (model4 != null)
				{
					e.Row.Cells[e.Row.Cells.Count - 2].Text = model4.CName;
				}
			}
		}

		// Token: 0x040000EB RID: 235
		private WPSL.BLL.wpsl_goods bllGoods = new WPSL.BLL.wpsl_goods();

		// Token: 0x040000EC RID: 236
		private YunEdu.BLL.aspnet_Membership bllMembership = new YunEdu.BLL.aspnet_Membership();

		// Token: 0x040000ED RID: 237
		protected HtmlForm form1;

		// Token: 0x040000EE RID: 238
		protected Panel pnlButtons;

		// Token: 0x040000EF RID: 239
		protected TextBox txtStart;

		// Token: 0x040000F0 RID: 240
		protected TextBox txtEnd;

		// Token: 0x040000F1 RID: 241
		protected DropDownList ddlType;

		// Token: 0x040000F2 RID: 242
		protected DropDownList ddlBrand;

		// Token: 0x040000F3 RID: 243
		protected DropDownList ddlSelect;

		// Token: 0x040000F4 RID: 244
		protected TextBox txtKeywords;

		// Token: 0x040000F5 RID: 245
		protected Button btnSearch;

		// Token: 0x040000F6 RID: 246
		protected GridView gvData;

		// Token: 0x040000F7 RID: 247
		protected AspNetPager AspNetPager1;
	}
}
