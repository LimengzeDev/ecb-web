using System;
using System.Text;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Wuqi.Webdiyer;
using XYArea.Basic;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;

namespace YunEdu.Web.Admin.jk_manage
{
	// Token: 0x020001BA RID: 442
	public class JK_Areas_list : AdminCommonJC
	{
		// Token: 0x06000CC3 RID: 3267 RVA: 0x00119244 File Offset: 0x00117444
		protected void Page_Load(object sender, EventArgs e)
		{
			this.Area_Basic1.DefaultColumnPath = base.modelAreaUser.ColumnPath;
			if (!base.IsPostBack)
			{
				base.PreRenderComplete += this.Page_Render;
			}
		}

		// Token: 0x06000CC4 RID: 3268 RVA: 0x00119276 File Offset: 0x00117476
		protected void Page_Render(object sender, EventArgs e)
		{
			this.Bind();
			this.OnLoadComplete(e);
		}

		// Token: 0x06000CC5 RID: 3269 RVA: 0x00119285 File Offset: 0x00117485
		protected override void OnLoadComplete(EventArgs e)
		{
			base.InitControlAuthority(this);
			this.gvAreas.Columns[0].Visible = this.btnDel.Visible;
		}

		// Token: 0x06000CC6 RID: 3270 RVA: 0x001192B0 File Offset: 0x001174B0
		private string GetWhere()
		{
			base.CheckIsHistory(false);
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendFormat("(CHARINDEX('{0}|',JK_Areas.ColumnPath)>0 OR JK_Areas.ColumnID={1}) ", this.Area_Basic1.CurrentColumnPath, this.Area_Basic1.CurrentColumnId);
			if (!string.IsNullOrEmpty(this.txtKeywords.Text.Trim()))
			{
				stringBuilder.AppendFormat(" and Area_Name like'%{0}%'", DataSecurity.FilteSQLStrAll(this.txtKeywords.Text.Trim()));
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06000CC7 RID: 3271 RVA: 0x00119330 File Offset: 0x00117530
		private void Bind()
		{
			string where = this.GetWhere();
			this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount("JK_Areas inner join BM_Areas on BM_Areas.ColumnID = JK_Areas.ColumnId", where, null);
			this.gvAreas.DataSource = GetRecordByPageOrder.GetList("JK_Areas inner join BM_Areas on BM_Areas.ColumnID = JK_Areas.ColumnId", this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, "JK_Areas.*,BM_Areas.AreaName", where, "Area_Name", null);
			this.gvAreas.DataBind();
		}

		// Token: 0x06000CC8 RID: 3272 RVA: 0x0011939D File Offset: 0x0011759D
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x06000CC9 RID: 3273 RVA: 0x001193A5 File Offset: 0x001175A5
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x06000CCA RID: 3274 RVA: 0x001193B0 File Offset: 0x001175B0
		protected void btnDelSelect_Click(object sender, EventArgs e)
		{
			int num = 0;
			for (int i = 0; i < this.gvAreas.Rows.Count; i++)
			{
				CheckBox checkBox = (CheckBox)this.gvAreas.Rows[i].FindControl("chkItem1");
				if (checkBox.Checked)
				{
					if (new JK_Manages().GetRecordCount("JK_AreaId='" + this.gvAreas.DataKeys[i]["Area_ID"] + "'") == 0)
					{
						new JK_Areas().Delete((Guid)this.gvAreas.DataKeys[i]["Area_ID"]);
					}
					else
					{
						num++;
					}
				}
			}
			if (num > 0)
			{
				MessageBox.Show(this, "删除失败：选中的有" + num + "条记录 存在监控！请删除“监控”后，在操作");
			}
			this.Bind();
		}

		// Token: 0x06000CCB RID: 3275 RVA: 0x00119498 File Offset: 0x00117698
		protected void gvAreas_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			if (e.Row.RowType == DataControlRowType.DataRow)
			{
				Button button = (Button)e.Row.FindControl("btnEdit");
				button.Attributes.Add("onclick", string.Concat(new object[]
				{
					"javascript:Edit('",
					button.ClientID,
					"','",
					DataBinder.Eval(e.Row.DataItem, "Area_ID"),
					"')"
				}));
			}
		}

		// Token: 0x04001BB8 RID: 7096
		protected HtmlForm form1;

		// Token: 0x04001BB9 RID: 7097
		protected Panel pnlButtons;

		// Token: 0x04001BBA RID: 7098
		protected Area_Basic Area_Basic1;

		// Token: 0x04001BBB RID: 7099
		protected TextBox txtKeywords;

		// Token: 0x04001BBC RID: 7100
		protected Button btnSearch;

		// Token: 0x04001BBD RID: 7101
		protected Button btnDel;

		// Token: 0x04001BBE RID: 7102
		protected Button btnAdd;

		// Token: 0x04001BBF RID: 7103
		protected GridView gvAreas;

		// Token: 0x04001BC0 RID: 7104
		protected AspNetPager AspNetPager1;
	}
}
