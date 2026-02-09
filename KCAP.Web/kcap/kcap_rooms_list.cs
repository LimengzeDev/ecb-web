using System;
using System.Data;
using System.Text;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using KCAP.BLL;
using KCAP.Model;
using Wuqi.Webdiyer;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace KCAP.Web.kcap
{
	// Token: 0x02000010 RID: 16
	public class kcap_rooms_list : AdminCommonJC
	{
		// Token: 0x06000042 RID: 66 RVA: 0x00007714 File Offset: 0x00005914
		protected void Page_Load(object sender, EventArgs e)
		{
			if (base.modelAreaUser.IsSchool)
			{
				if (!base.IsPostBack)
				{
					this.Bind();
				}
				return;
			}
			throw new Exception("非学校用户！");
		}

		// Token: 0x06000043 RID: 67 RVA: 0x00007758 File Offset: 0x00005958
		public void Bind()
		{
			string where = this.GetWhere();
			string text = "kcap_rooms ";
			string showField = " *";
			string orderField = " Sort";
			this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount(text, where, null);
			this.gvInfo.DataSource = GetRecordByPageOrder.GetList(text, this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, showField, where, orderField, null);
			this.gvInfo.DataBind();
		}

		// Token: 0x06000044 RID: 68 RVA: 0x000077CC File Offset: 0x000059CC
		public string GetWhere()
		{
			StringBuilder stringBuilder = new StringBuilder("ColumnID = '" + base.modelAreaUser.ColumnID + "'");
			return stringBuilder.ToString();
		}

		// Token: 0x06000045 RID: 69 RVA: 0x0000780C File Offset: 0x00005A0C
		protected void btnDel_Click(object sender, EventArgs e)
		{
			foreach (object obj in this.gvInfo.Rows)
			{
				GridViewRow gridViewRow = (GridViewRow)obj;
				CheckBox checkBox = (CheckBox)gridViewRow.FindControl("chkItem1");
				if (checkBox != null && checkBox.Checked)
				{
					Guid guid = new Guid(this.gvInfo.DataKeys[gridViewRow.RowIndex][0].ToString());
					this.bll_kcap_rooms.Delete(guid);
					if (this.bll_roomsmber.ExistsByRoomId(guid))
					{
						this.bll_roomsmber.DeleteByRoomId(guid);
					}
				}
			}
			this.Bind();
		}

		// Token: 0x06000046 RID: 70 RVA: 0x00007908 File Offset: 0x00005B08
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x06000047 RID: 71 RVA: 0x00007912 File Offset: 0x00005B12
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x06000048 RID: 72 RVA: 0x0000791C File Offset: 0x00005B1C
		protected void gvInfo_RowCommand(object sender, GridViewRowEventArgs e)
		{
			if (e.Row.RowType == DataControlRowType.DataRow)
			{
				HyperLink hyperLink = (HyperLink)e.Row.FindControl("btnEdit");
				Label label = (Label)e.Row.FindControl("lblSchoolName");
				DataRowView dataRowView = e.Row.DataItem as DataRowView;
				this.model_kcap_rooms = this.bll_kcap_rooms.GetModel(new Guid(dataRowView["Id"].ToString()));
				if (this.model_kcap_rooms != null)
				{
					label.Text = base.modelAreaUser.AreaName;
				}
			}
		}

		// Token: 0x0400008A RID: 138
		private KCAP.Model.kcap_rooms model_kcap_rooms = new KCAP.Model.kcap_rooms();

		// Token: 0x0400008B RID: 139
		private KCAP.BLL.kcap_rooms bll_kcap_rooms = new KCAP.BLL.kcap_rooms();

		// Token: 0x0400008C RID: 140
		private YunEdu.Model.JC_SchoolInfos model_school = new YunEdu.Model.JC_SchoolInfos();

		// Token: 0x0400008D RID: 141
		private YunEdu.BLL.JC_SchoolInfos bll_school = new YunEdu.BLL.JC_SchoolInfos();

		// Token: 0x0400008E RID: 142
		private KCAP.Model.kcap_room_numbers model_roomsmber = new KCAP.Model.kcap_room_numbers();

		// Token: 0x0400008F RID: 143
		private KCAP.BLL.kcap_room_numbers bll_roomsmber = new KCAP.BLL.kcap_room_numbers();

		// Token: 0x04000090 RID: 144
		protected HtmlForm form1;

		// Token: 0x04000091 RID: 145
		protected Panel pnlSearch;

		// Token: 0x04000092 RID: 146
		protected Button btnSearch;

		// Token: 0x04000093 RID: 147
		protected Button btnAdd;

		// Token: 0x04000094 RID: 148
		protected Button btnDel;

		// Token: 0x04000095 RID: 149
		protected GridView gvInfo;

		// Token: 0x04000096 RID: 150
		protected Panel pnlPage;

		// Token: 0x04000097 RID: 151
		protected AspNetPager AspNetPager1;
	}
}
