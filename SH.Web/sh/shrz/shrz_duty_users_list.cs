using System;
using System.Text;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using SH.BLL;
using XYArea.Basic;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;

namespace SH.Web.sh.shrz
{
	// Token: 0x02000006 RID: 6
	public class shrz_duty_users_list : AdminCommonJC
	{
		// Token: 0x06000019 RID: 25 RVA: 0x00008490 File Offset: 0x00006690
		protected void Page_Load(object sender, EventArgs e)
		{
			this.Area_Basic1.DefaultColumnPath = base.modelAreaUser.ColumnPath;
			if (!base.IsPostBack)
			{
				if (this.Area_Basic1.CurrentLevel > 3)
				{
					this.Bind();
				}
			}
		}

		// Token: 0x0600001A RID: 26 RVA: 0x000084F2 File Offset: 0x000066F2
		private void Bind()
		{
			this.gvInfo.DataSource = GetRecordByPageOrder.GetModel("shrz_duty_users left join Site_Dictionary on DictTypeId=40 AND dictvalue=gradeCode", "shrz_duty_users.*,dictText", this.GetWhere().ToString(), null);
			this.gvInfo.DataBind();
		}

		// Token: 0x0600001B RID: 27 RVA: 0x00008528 File Offset: 0x00006728
		private StringBuilder GetWhere()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendFormat("(CHARINDEX('{0}|',ColumnPath)>0 OR ColumnId={1}) ", this.Area_Basic1.CurrentColumnPath, this.Area_Basic1.CurrentColumnId);
			return stringBuilder;
		}

		// Token: 0x0600001C RID: 28 RVA: 0x00008568 File Offset: 0x00006768
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x0600001D RID: 29 RVA: 0x00008574 File Offset: 0x00006774
		public string GetUsername(string userid)
		{
			string result = "";
			if (!string.IsNullOrEmpty(userid))
			{
				result = new aspnet_Users().GetCName(new Guid(userid));
			}
			return result;
		}

		// Token: 0x0600001E RID: 30 RVA: 0x000085AC File Offset: 0x000067AC
		protected void btnDel_Click(object sender, EventArgs e)
		{
			foreach (object obj in this.gvInfo.Rows)
			{
				GridViewRow gridViewRow = (GridViewRow)obj;
				CheckBox checkBox = gridViewRow.FindControl("chkItem1") as CheckBox;
				if (checkBox != null && checkBox.Checked)
				{
					Guid id = Guid.Parse(this.gvInfo.DataKeys[gridViewRow.RowIndex]["Id"].ToString());
					new shrz_duty_users().Delete(id);
				}
			}
			this.Bind();
		}

		// Token: 0x0600001F RID: 31 RVA: 0x00008680 File Offset: 0x00006880
		protected override void OnLoadComplete(EventArgs e)
		{
			base.InitControlAuthority(this);
			this.gvInfo.Columns[0].Visible = (this.btnDel.Visible = this.btnAdd.Visible);
		}

		// Token: 0x0400001C RID: 28
		protected HtmlForm form1;

		// Token: 0x0400001D RID: 29
		protected Panel pnlButtons;

		// Token: 0x0400001E RID: 30
		protected Area_Basic Area_Basic1;

		// Token: 0x0400001F RID: 31
		protected Button btnSearch;

		// Token: 0x04000020 RID: 32
		protected Button btnDel;

		// Token: 0x04000021 RID: 33
		protected Button btnAdd;

		// Token: 0x04000022 RID: 34
		protected GridView gvInfo;
	}
}
