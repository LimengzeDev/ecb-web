using System;
using System.Data;
using System.Text;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Wuqi.Webdiyer;
using XYArea.Basic;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;
using ZBXT.BLL;

namespace ZBXT.Web.zbxt
{
	// Token: 0x02000008 RID: 8
	public class School_ScaleSize_list : Page
	{
		// Token: 0x0600001E RID: 30 RVA: 0x0000652A File Offset: 0x0000472A
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.IsPostBack)
			{
				this.Area_Basic.DefaultColumnPath = this.ac.modelAreaUser.ColumnPath;
				this.InitDDl();
				this.InitData();
			}
		}

		// Token: 0x0600001F RID: 31 RVA: 0x0000655C File Offset: 0x0000475C
		private void InitDDl()
		{
			DataTable dt = this.bllDict.GetList("DictTypeId =32").Tables[0];
			GetRecordByPageOrder.BindDropDownList(this.ddlEduTypeCode, dt, 32, "请选择", "");
			if (base.Request.QueryString["stage"] != null)
			{
				ListItem listItem = this.ddlSchoolStage.Items.FindByValue(base.Request.QueryString["stage"]);
				if (listItem != null)
				{
					listItem.Selected = true;
				}
			}
		}

		// Token: 0x06000020 RID: 32 RVA: 0x000065E4 File Offset: 0x000047E4
		private void InitData()
		{
			try
			{
				string where = this.GetWhere();
				this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount("JC_SchoolInfos_Extend a LEFT JOIN JC_SchoolInfos b ON a.ColumnId=b.ColumnID\r\n                LEFT JOIN BM_Areas c ON a.ColumnId=c.ColumnID", where, null);
				this.gvData.DataSource = GetRecordByPageOrder.GetList("JC_SchoolInfos_Extend a LEFT JOIN JC_SchoolInfos b ON a.ColumnId=b.ColumnID\r\n                LEFT JOIN BM_Areas c ON a.ColumnId=c.ColumnID \r\n                LEFT JOIN Site_Dictionary d ON b.EduTypeCode=d.DictValue AND d.DictTypeId=32\r\n                LEFT JOIN (SELECT SUM(e.StageType) [ORDER],e.ColumnId\r\n                FROM JC_SchoolInfos_Extend e GROUP BY e.ColumnId)f ON a.ColumnId=f.ColumnId", this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, "c.AreaName,b.EduTypeCode,c.StageTypeCode,d.DictText EduTypeName,a.*", where, "f.[ORDER] ,a.StageType", null);
				this.gvData.DataBind();
			}
			catch (Exception ex)
			{
				MessageBox.Show(this, ex.Message);
			}
		}

		// Token: 0x06000021 RID: 33 RVA: 0x00006674 File Offset: 0x00004874
		private string GetWhere()
		{
			StringBuilder stringBuilder = new StringBuilder(string.Concat(new string[]
			{
				"(a.ColumnPath like '",
				this.Area_Basic.CurrentColumnPath,
				"|%' or a.ColumnPath='",
				this.Area_Basic.CurrentColumnPath,
				"') "
			}));
			if (this.ddlEduTypeCode.SelectedValue != "")
			{
				stringBuilder.Append(" and EduTypeCode = '" + this.ddlEduTypeCode.SelectedValue + "'");
			}
			if (this.ddlSchoolStage.SelectedValue != "")
			{
				stringBuilder.Append(" and StageType=" + this.ddlSchoolStage.SelectedValue);
			}
			if (this.txtSchoolName.Text != "")
			{
				stringBuilder.Append(" and AreaName like '%" + this.ddlEduTypeCode.SelectedValue + "%'");
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06000022 RID: 34 RVA: 0x00006774 File Offset: 0x00004974
		protected void gvData_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			if (e.Row.RowType == DataControlRowType.DataRow)
			{
				DataRowView dataRowView = (DataRowView)e.Row.DataItem;
				Label label = (Label)e.Row.FindControl("lblSchool");
				Label label2 = (Label)e.Row.FindControl("lblStage");
				Label label3 = (Label)e.Row.FindControl("lblArea");
				DataTable dataTable = this.bllDict.GetList("DictTypeId =92").Tables[0];
				if (this.bllSchool.GetRecordCount("ColumnId=" + dataRowView["ColumnId"]) > 1)
				{
					if (dataRowView["StageType"].ToString() == "2")
					{
						label.Text += "小学部";
					}
					else if (dataRowView["StageType"].ToString() == "3")
					{
						label.Text += "初中部";
					}
				}
				string text = "";
				foreach (string str in label2.Text.Split(new char[]
				{
					'|'
				}))
				{
					DataRow[] array2 = dataTable.Select("DictValue=" + str);
					if (array2.Length > 0)
					{
						text = text + " " + array2[0]["DictText"].ToString();
					}
				}
				label2.Text = text;
				string[] array3 = dataRowView["ColumnPath"].ToString().Split(new char[]
				{
					'|'
				});
				for (int j = array3.Length - 2; j > -1; j--)
				{
					int columnID;
					if (int.TryParse(array3[j], out columnID))
					{
						this.modelArea = this.bllArea.GetModel(columnID);
						if (this.modelArea.IsSchool == 0)
						{
							label3.Text = this.modelArea.AreaName;
							return;
						}
					}
				}
			}
		}

		// Token: 0x06000023 RID: 35 RVA: 0x0000698A File Offset: 0x00004B8A
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.InitData();
		}

		// Token: 0x06000024 RID: 36 RVA: 0x00006992 File Offset: 0x00004B92
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.InitData();
		}

		// Token: 0x040000F6 RID: 246
		private AdminCommonJC ac = new AdminCommonJC();

		// Token: 0x040000F7 RID: 247
		private JC_SchoolInfos_Extend bllSchool = new JC_SchoolInfos_Extend();

		// Token: 0x040000F8 RID: 248
		private YunEdu.BLL.Site_Dictionary bllDict = new YunEdu.BLL.Site_Dictionary();

		// Token: 0x040000F9 RID: 249
		private YunEdu.BLL.BM_Areas bllArea = new YunEdu.BLL.BM_Areas();

		// Token: 0x040000FA RID: 250
		private YunEdu.Model.BM_Areas modelArea = new YunEdu.Model.BM_Areas();

		// Token: 0x040000FB RID: 251
		protected HtmlForm form1;

		// Token: 0x040000FC RID: 252
		protected Panel pnlButtons;

		// Token: 0x040000FD RID: 253
		protected Area_Basic Area_Basic;

		// Token: 0x040000FE RID: 254
		protected DropDownList ddlEduTypeCode;

		// Token: 0x040000FF RID: 255
		protected DropDownList ddlSchoolStage;

		// Token: 0x04000100 RID: 256
		protected TextBox txtSchoolName;

		// Token: 0x04000101 RID: 257
		protected Button btnSearch;

		// Token: 0x04000102 RID: 258
		protected GridView gvData;

		// Token: 0x04000103 RID: 259
		protected Panel pnlPage;

		// Token: 0x04000104 RID: 260
		protected AspNetPager AspNetPager1;
	}
}
