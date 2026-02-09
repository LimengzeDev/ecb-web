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
	// Token: 0x0200001E RID: 30
	public class ecb_FaceLog_List : AdminCommonJC
	{
		// Token: 0x0600009C RID: 156 RVA: 0x0000E5BC File Offset: 0x0000C7BC
		protected void Page_Load(object sender, EventArgs e)
		{
			bool flag = !base.IsPostBack;
			if (flag)
			{
				this.InitData();
			}
		}

		// Token: 0x0600009D RID: 157 RVA: 0x0000E5E0 File Offset: 0x0000C7E0
		private void InitData()
		{
			string where = this.GetWhere();
			string text = "face_logs";
			string showField = "*";
			string orderField = " CreateDate desc";
			this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount(text, where, null);
			this.gvData.DataSource = GetRecordByPageOrder.GetList(text, this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, showField, where, orderField, null);
			this.gvData.DataBind();
		}

		// Token: 0x0600009E RID: 158 RVA: 0x0000E654 File Offset: 0x0000C854
		private string GetWhere()
		{
			StringBuilder stringBuilder = new StringBuilder("1=1");
			DateTime minValue = DateTime.MinValue;
			bool flag = DateTime.TryParse(this.txtStart.Text, out minValue);
			if (flag)
			{
				stringBuilder.AppendFormat(" and CreateDate>='{0}'", minValue);
			}
			bool flag2 = DateTime.TryParse(this.txtEnd.Text, out minValue);
			if (flag2)
			{
				stringBuilder.AppendFormat(" and CreateDate < '" + minValue.AddDays(1.0).ToString() + "' ", new object[0]);
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0600009F RID: 159 RVA: 0x0000E6F6 File Offset: 0x0000C8F6
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.InitData();
		}

		// Token: 0x060000A0 RID: 160 RVA: 0x0000E700 File Offset: 0x0000C900
		protected void btnDelSelect_Click(object sender, EventArgs e)
		{
			foreach (object obj in this.gvData.Rows)
			{
				GridViewRow gridViewRow = (GridViewRow)obj;
				CheckBox checkBox = (CheckBox)gridViewRow.FindControl("chkItem1");
				bool flag = checkBox != null;
				if (flag)
				{
					bool @checked = checkBox.Checked;
					if (@checked)
					{
						new ECB.PC.BLL.face_logs().Delete(new Guid(this.gvData.DataKeys[gridViewRow.RowIndex][0].ToString()));
					}
				}
			}
			this.InitData();
		}

		// Token: 0x060000A1 RID: 161 RVA: 0x0000E6F6 File Offset: 0x0000C8F6
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.InitData();
		}

		// Token: 0x060000A2 RID: 162 RVA: 0x0000E7C0 File Offset: 0x0000C9C0
		protected void gvData_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			bool flag = e.Row.RowType == DataControlRowType.DataRow;
			if (flag)
			{
				DataRowView dataRowView = (DataRowView)e.Row.DataItem;
				ECB.PC.Model.face_logs model = new ECB.PC.BLL.face_logs().GetModel(Guid.Parse(dataRowView["Id"].ToString()));
				bool flag2 = model != null && !string.IsNullOrEmpty(model.CreateDate.ToString());
				if (flag2)
				{
					Label label = (Label)e.Row.FindControl("lblCreateDate");
					label.Text = model.CreateDate.Value.ToString("yyyy-MM-dd hh:mm:ss");
				}
			}
		}

		// Token: 0x040001A0 RID: 416
		protected HtmlForm form1;

		// Token: 0x040001A1 RID: 417
		protected Panel pnlAdminMB;

		// Token: 0x040001A2 RID: 418
		protected Panel pnlMb;

		// Token: 0x040001A3 RID: 419
		protected TextBox txtStart;

		// Token: 0x040001A4 RID: 420
		protected TextBox txtEnd;

		// Token: 0x040001A5 RID: 421
		protected Button btnSearch;

		// Token: 0x040001A6 RID: 422
		protected Button btnDelete;

		// Token: 0x040001A7 RID: 423
		protected GridView gvData;

		// Token: 0x040001A8 RID: 424
		protected Panel pnlPage;

		// Token: 0x040001A9 RID: 425
		protected AspNetPager AspNetPager1;
	}
}
