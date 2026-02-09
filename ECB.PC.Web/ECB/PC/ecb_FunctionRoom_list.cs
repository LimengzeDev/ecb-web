using System;
using System.Data;
using System.Text;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using ECB.PC.BLL;
using ECB.PC.Model;
using Wuqi.Webdiyer;
using YunEdu.Authority;
using YunEdu.Common;

namespace ECB.PC.Web.ECB.PC
{
	// Token: 0x02000022 RID: 34
	public class ecb_FunctionRoom_list : AdminCommonJC
	{
		// Token: 0x060000AE RID: 174 RVA: 0x0000F560 File Offset: 0x0000D760
		protected void Page_Load(object sender, EventArgs e)
		{
			bool flag = !base.IsPostBack;
			if (flag)
			{
				this.Bind();
			}
		}

		// Token: 0x060000AF RID: 175 RVA: 0x0000F584 File Offset: 0x0000D784
		public void Bind()
		{
			string where = this.GetWhere();
			string text = " ecb_FunctionRoom ";
			string showField = " * ";
			string orderField = " ID";
			this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount(text, where, null);
			DataSet list = GetRecordByPageOrder.GetList(text, this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, showField, where, orderField, null);
			this.gvInfo.DataSource = list;
			this.gvInfo.DataBind();
		}

		// Token: 0x060000B0 RID: 176 RVA: 0x0000F5FC File Offset: 0x0000D7FC
		private string GetWhere()
		{
			StringBuilder stringBuilder = new StringBuilder("ColumnId =" + base.modelAreaUser.ColumnID.ToString());
			bool flag = !string.IsNullOrEmpty(this.txtSearch.Text.Trim());
			if (flag)
			{
				stringBuilder.AppendFormat(" AND (CHARINDEX('{0}',RoomName)>0 OR CHARINDEX('{0}',RoomAddress)>0) ", DataSecurity.FilteSQLStrAll(this.txtSearch.Text.Trim()));
			}
			return stringBuilder.ToString();
		}

		// Token: 0x060000B1 RID: 177 RVA: 0x0000F676 File Offset: 0x0000D876
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x060000B2 RID: 178 RVA: 0x0000F676 File Offset: 0x0000D876
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x060000B3 RID: 179 RVA: 0x0000F680 File Offset: 0x0000D880
		protected void gvInfo_RowCommand(object sender, GridViewCommandEventArgs e)
		{
			bool flag = e.CommandName == "Del";
			if (flag)
			{
				int index = Convert.ToInt32(e.CommandArgument);
				string g = this.gvInfo.DataKeys[index][0].ToString();
				this.bllRoom.Delete(new Guid(g));
				this.Bind();
			}
		}

		// Token: 0x060000B4 RID: 180 RVA: 0x0000F6E8 File Offset: 0x0000D8E8
		protected void gvInfo_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			bool flag = e.Row.RowType == DataControlRowType.DataRow;
			if (flag)
			{
				DataRowView dataRowView = e.Row.DataItem as DataRowView;
				this.modelRoom = this.bllRoom.GetModel(new Guid(dataRowView["Id"].ToString()));
				bool flag2 = this.modelRoom != null;
				if (flag2)
				{
					LinkButton linkButton = (LinkButton)e.Row.FindControl("btnDel");
					bool flag3 = this.bllRoom.GetRecordCount(" ID IN (SELECT ClassId FROM dbo.ecb_classbrands WHERE ClassId='" + this.modelRoom.ID.ToString() + "')") <= 0;
					if (flag3)
					{
						linkButton.CommandArgument = e.Row.RowIndex.ToString();
						linkButton.Attributes.Add("onclick", "return _confirm()");
					}
					else
					{
						linkButton.Visible = false;
					}
				}
			}
		}

		// Token: 0x040001CC RID: 460
		private ECB.PC.Model.ecb_FunctionRoom modelRoom = new ECB.PC.Model.ecb_FunctionRoom();

		// Token: 0x040001CD RID: 461
		private ECB.PC.BLL.ecb_FunctionRoom bllRoom = new ECB.PC.BLL.ecb_FunctionRoom();

		// Token: 0x040001CE RID: 462
		protected HtmlForm form1;

		// Token: 0x040001CF RID: 463
		protected Panel pnlAdminMB;

		// Token: 0x040001D0 RID: 464
		protected Panel pnlMb;

		// Token: 0x040001D1 RID: 465
		protected TextBox txtSearch;

		// Token: 0x040001D2 RID: 466
		protected Button btnSearch;

		// Token: 0x040001D3 RID: 467
		protected HtmlInputButton btnAdd;

		// Token: 0x040001D4 RID: 468
		protected GridView gvInfo;

		// Token: 0x040001D5 RID: 469
		protected Panel pnlPage;

		// Token: 0x040001D6 RID: 470
		protected AspNetPager AspNetPager1;
	}
}
