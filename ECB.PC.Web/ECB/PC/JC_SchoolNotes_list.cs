using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using ECB.PC.BLL;
using Wuqi.Webdiyer;
using XYArea.Basic;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace ECB.PC.Web.ECB.PC
{
	// Token: 0x0200008C RID: 140
	public class JC_SchoolNotes_list : AdminCommonJC
	{
		// Token: 0x06000389 RID: 905 RVA: 0x000457D4 File Offset: 0x000439D4
		protected void Page_Load(object sender, EventArgs e)
		{
			bool flag = !base.IsPostBack;
			if (flag)
			{
				this.Area_Basic.DefaultColumnPath = base.modelAreaUser.ColumnPath;
				this.InitData();
			}
		}

		// Token: 0x0600038A RID: 906 RVA: 0x00045810 File Offset: 0x00043A10
		private void InitData()
		{
			this.GetWhere();
			this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount("JC_SchoolNotes", this._strWhere, null);
			DataSet list = GetRecordByPageOrder.GetList("JC_SchoolNotes", this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, "*", this._strWhere, "NoteDate DESC ", null);
			this.gvInfo.DataSource = list;
			this.gvInfo.DataBind();
		}

		// Token: 0x0600038B RID: 907 RVA: 0x00045890 File Offset: 0x00043A90
		public string GetCName(string strUserId)
		{
			string result = string.Empty;
			bool flag = !string.IsNullOrEmpty(strUserId);
			if (flag)
			{
				Guid userId = new Guid(strUserId);
				result = this.bllUser.GetCName(userId);
			}
			return result;
		}

		// Token: 0x0600038C RID: 908 RVA: 0x000458CD File Offset: 0x00043ACD
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.InitData();
		}

		// Token: 0x0600038D RID: 909 RVA: 0x000458CD File Offset: 0x00043ACD
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.InitData();
		}

		// Token: 0x0600038E RID: 910 RVA: 0x000458D8 File Offset: 0x00043AD8
		private void GetWhere()
		{
			this._strWhere = string.Format("SchoolColumnID='{0}' and NoteType!=3 ", this.Area_Basic.CurrentColumnId);
			bool flag = !string.IsNullOrEmpty(this.txtDes.Text.Trim());
			if (flag)
			{
				this._strWhere += " and ";
				this._strWhere += string.Format("(NoteTitle like '%{0}%' or NoteContent like '%{0}%')", this.txtDes.Text);
			}
			bool flag2 = !string.IsNullOrEmpty(this.txtStartTime.Text);
			if (flag2)
			{
				this._strWhere += string.Format(" and NoteDate>='{0}'", this.txtStartTime.Text);
			}
			bool flag3 = !string.IsNullOrEmpty(this.txtEndTime.Text);
			if (flag3)
			{
				this._strWhere += string.Format(" and NoteDate<='{0}'", this.txtEndTime.Text);
			}
			bool flag4 = !string.IsNullOrEmpty(this.ddlNotesType.SelectedValue);
			if (flag4)
			{
				this._strWhere = this._strWhere + " and NoteType=" + this.ddlNotesType.SelectedValue;
			}
		}

		// Token: 0x0600038F RID: 911 RVA: 0x00045A18 File Offset: 0x00043C18
		protected void btnDel_Click(object sender, EventArgs e)
		{
			foreach (object obj in this.gvInfo.Rows)
			{
				GridViewRow gridViewRow = (GridViewRow)obj;
				CheckBox checkBox = (CheckBox)gridViewRow.FindControl("chkItem1");
				bool flag = checkBox != null;
				if (flag)
				{
					bool @checked = checkBox.Checked;
					if (@checked)
					{
						bool flag2 = this.bllSchoolNotes.GetRecordCount("ID='" + this.gvInfo.DataKeys[gridViewRow.RowIndex][0].ToString() + "'") != 0;
						if (flag2)
						{
							bool flag3 = this.bllSchoolNotes.Delete(new Guid(this.gvInfo.DataKeys[gridViewRow.RowIndex][0].ToString()));
							if (flag3)
							{
							}
						}
					}
				}
			}
			this.InitData();
		}

		// Token: 0x06000390 RID: 912 RVA: 0x00007CA4 File Offset: 0x00005EA4
		protected override void OnLoadComplete(EventArgs e)
		{
			base.InitControlAuthority(this);
		}

		// Token: 0x06000391 RID: 913 RVA: 0x00045B34 File Offset: 0x00043D34
		protected void gvInfo_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			bool flag = e.Row.RowType == DataControlRowType.DataRow;
			if (flag)
			{
				Label label = (Label)e.Row.FindControl("btnEdit");
				AttributeCollection attributes = label.Attributes;
				string key = "onclick";
				string[] array = new string[5];
				array[0] = "javascript:Edit('";
				array[1] = label.ClientID;
				array[2] = "','";
				int num = 3;
				object obj = DataBinder.Eval(e.Row.DataItem, "ID");
				array[num] = ((obj != null) ? obj.ToString() : null);
				array[4] = "')";
				attributes.Add(key, string.Concat(array));
				Label label2 = (Label)e.Row.FindControl("btnShow");
				AttributeCollection attributes2 = label2.Attributes;
				string key2 = "onclick";
				string[] array2 = new string[5];
				array2[0] = "javascript:Show('";
				array2[1] = label2.ClientID;
				array2[2] = "','";
				int num2 = 3;
				object obj2 = DataBinder.Eval(e.Row.DataItem, "ID");
				array2[num2] = ((obj2 != null) ? obj2.ToString() : null);
				array2[4] = "')";
				attributes2.Add(key2, string.Concat(array2));
			}
		}

		// Token: 0x040007EB RID: 2027
		private YunEdu.BLL.BM_Areas bllArea = new YunEdu.BLL.BM_Areas();

		// Token: 0x040007EC RID: 2028
		private YunEdu.Model.BM_Areas modeArea = new YunEdu.Model.BM_Areas();

		// Token: 0x040007ED RID: 2029
		private ECB.PC.BLL.JC_SchoolNotes bllSchoolNotes = new ECB.PC.BLL.JC_SchoolNotes();

		// Token: 0x040007EE RID: 2030
		private YunEdu.BLL.aspnet_Users bllUser = new YunEdu.BLL.aspnet_Users();

		// Token: 0x040007EF RID: 2031
		private YunEdu.BLL.JC_Message bllMsg = new YunEdu.BLL.JC_Message();

		// Token: 0x040007F0 RID: 2032
		private string _strWhere = string.Empty;

		// Token: 0x040007F1 RID: 2033
		protected HtmlForm form1;

		// Token: 0x040007F2 RID: 2034
		protected Panel pnlButtons;

		// Token: 0x040007F3 RID: 2035
		protected Button btnOpen;

		// Token: 0x040007F4 RID: 2036
		protected Button btnDel;

		// Token: 0x040007F5 RID: 2037
		protected Label btnAdd;

		// Token: 0x040007F6 RID: 2038
		protected Panel pnlSearch;

		// Token: 0x040007F7 RID: 2039
		protected Area_Basic Area_Basic;

		// Token: 0x040007F8 RID: 2040
		protected DropDownList ddlNotesType;

		// Token: 0x040007F9 RID: 2041
		protected TextBox txtStartTime;

		// Token: 0x040007FA RID: 2042
		protected TextBox txtEndTime;

		// Token: 0x040007FB RID: 2043
		protected TextBox txtDes;

		// Token: 0x040007FC RID: 2044
		protected Button btnSearch;

		// Token: 0x040007FD RID: 2045
		protected GridView gvInfo;

		// Token: 0x040007FE RID: 2046
		protected HiddenField hidSchoolId;

		// Token: 0x040007FF RID: 2047
		protected Panel pnlPage;

		// Token: 0x04000800 RID: 2048
		protected AspNetPager AspNetPager1;
	}
}
