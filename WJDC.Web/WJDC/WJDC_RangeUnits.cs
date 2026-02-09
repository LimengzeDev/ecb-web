using System;
using System.Data;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using WJDC.BLL;
using WJDC.Model;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;

namespace WJDC.Web.WJDC
{
	// Token: 0x02000005 RID: 5
	public class WJDC_RangeUnits : AdminCommonJC
	{
		// Token: 0x06000010 RID: 16 RVA: 0x00002F4C File Offset: 0x0000114C
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!string.IsNullOrEmpty(base.Request.QueryString["ID"]))
			{
				Guid.TryParse(base.Request.QueryString["ID"], out this.ID);
			}
			if (!base.IsPostBack)
			{
				this.BindcklSchool();
				this.Show();
			}
		}

		// Token: 0x06000011 RID: 17 RVA: 0x00002FB4 File Offset: 0x000011B4
		private void BindcklSchool()
		{
			string columnPath = base.modelAreaUser.ColumnPath;
			this.cklSchool.DataSource = GetRecordByPageOrder.GetModel("BM_Areas", "*", "ColumnPath like '" + columnPath + "%' and IsSchool=1 and IsDelete=0", null).Tables[0];
			this.cklSchool.DataTextField = "AreaName";
			this.cklSchool.DataValueField = "ColumnID";
			this.cklSchool.DataBind();
		}

		// Token: 0x06000012 RID: 18 RVA: 0x00003034 File Offset: 0x00001234
		protected void btnSubmit_Click(object sender, EventArgs e)
		{
			base.CheckIsHistory(false);
			this.bll_Wjdc_RangeUnits.DeleteBySuerveryId(this.ID);
			foreach (object obj in this.cklSchool.Items)
			{
				ListItem listItem = (ListItem)obj;
				DataTable dataTable = this.bll_Wjdc_RangeUnits.GetList(string.Concat(new object[]
				{
					"RangeColumnId='",
					listItem.Value,
					"' and SuerveryId='",
					this.ID,
					"'"
				})).Tables[0];
				if (listItem.Selected)
				{
					if (dataTable.Rows.Count == 0)
					{
						this.model_Wjdc_RangeUnits.SuerveryId = this.ID;
						DataTable dataTable2 = new BM_Areas().GetList("ColumnID='" + listItem.Value + "'").Tables[0];
						if (dataTable2.Rows.Count > 0)
						{
							this.model_Wjdc_RangeUnits.RangeColumnPath = dataTable2.Rows[0]["ColumnPath"].ToString();
							this.model_Wjdc_RangeUnits.RangeColumnId = new int?(int.Parse(listItem.Value));
							this.bll_Wjdc_RangeUnits.Add(this.model_Wjdc_RangeUnits);
						}
					}
				}
			}
			base.ClientScript.RegisterClientScriptBlock(base.GetType(), "close", "<script>alert('保存成功！');CloseBox(1);</script>");
		}

		// Token: 0x06000013 RID: 19 RVA: 0x0000321C File Offset: 0x0000141C
		private void Show()
		{
			base.CheckIsHistory(false);
			DataTable dataTable = this.bll_Wjdc_RangeUnits.GetList("SuerveryId='" + this.ID + "'").Tables[0];
			dataTable.PrimaryKey = new DataColumn[]
			{
				dataTable.Columns["RangeColumnId"]
			};
			foreach (object obj in this.cklSchool.Items)
			{
				ListItem listItem = (ListItem)obj;
				if (dataTable.Rows.Contains(listItem.Value))
				{
					listItem.Selected = true;
				}
			}
		}

		// Token: 0x04000009 RID: 9
		private new Guid ID = Guid.Empty;

		// Token: 0x0400000A RID: 10
		private WJDC.Model.WJDC_RangeUnits model_Wjdc_RangeUnits = new WJDC.Model.WJDC_RangeUnits();

		// Token: 0x0400000B RID: 11
		private WJDC.BLL.WJDC_RangeUnits bll_Wjdc_RangeUnits = new WJDC.BLL.WJDC_RangeUnits();

		// Token: 0x0400000C RID: 12
		protected HtmlForm form1;

		// Token: 0x0400000D RID: 13
		protected CheckBoxList cklSchool;

		// Token: 0x0400000E RID: 14
		protected Button btnSubmit;
	}
}
