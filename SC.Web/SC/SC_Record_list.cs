using System;
using System.Data;
using System.Linq;
using System.Text;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using SC.BLL;
using Wuqi.Webdiyer;
using XYArea.Basic;
using YunEdu.Authority;
using YunEdu.Common;

namespace SC.Web.SC
{
	// Token: 0x02000006 RID: 6
	public class SC_Record_list : AdminCommonJC
	{
		// Token: 0x06000011 RID: 17 RVA: 0x000038C0 File Offset: 0x00001AC0
		protected void Page_Load(object sender, EventArgs e)
		{
			base.CheckIsHistory(false);
			if (!base.IsPostBack)
			{
				this.Area_Basic1.DefaultColumnPath = base.modelAreaUser.ColumnPath;
				this.BindData();
				this.SetCss("");
			}
		}

		// Token: 0x06000012 RID: 18 RVA: 0x0000390C File Offset: 0x00001B0C
		private void BindData()
		{
			if (base.RoleLevel.Contains(1.ToString()) || base.RoleLevel.Contains(3.ToString()))
			{
				this.pnlForQuery.Visible = true;
				this.pnlNormal.Visible = false;
				this.BindQueryRecords();
			}
			else
			{
				this.pnlForQuery.Visible = false;
				this.pnlNormal.Visible = true;
				this.BindCityRecords();
				if (base.RoleLevel.Contains(2.ToString()))
				{
					this.liSchool.Visible = false;
					this.divSchool.Visible = false;
				}
				else if (base.RoleLevel.Contains(4.ToString()))
				{
					this.btnCityAdd.Visible = false;
					this.btnCityDel.Visible = false;
					this.liSchool.Visible = true;
					this.divSchool.Visible = true;
					this.BindSchoolRecords();
				}
			}
		}

		// Token: 0x06000013 RID: 19 RVA: 0x00003A2C File Offset: 0x00001C2C
		private void BindQueryRecords()
		{
			string text = "SC_Record a left join aspnet_Membership b on a.Creator=b.UserId left join BM_Areas c on a.ColumnId=c.ColumnId";
			string showField = "a.*,b.CName as CreatorName,c.AreaName";
			string orderField = "a.CreateTime desc";
			string queryWhere = this.GetQueryWhere();
			GetRecordByPageOrder.GetCount(text, queryWhere, null);
			DataSet list = GetRecordByPageOrder.GetList(text, this.AspNetPager3.PageSize, this.AspNetPager3.CurrentPageIndex, showField, queryWhere, orderField, null);
			this.gvQuery.DataSource = list;
			this.gvQuery.DataBind();
		}

		// Token: 0x06000014 RID: 20 RVA: 0x00003A98 File Offset: 0x00001C98
		private void BindCityRecords()
		{
			string text = "SC_Record a left join aspnet_Membership b on a.Creator=b.UserId";
			string showField = "a.*,b.CName as CreatorName";
			string orderField = "a.CreateTime desc";
			string cityRecordsWhere = this.GetCityRecordsWhere();
			GetRecordByPageOrder.GetCount(text, cityRecordsWhere, null);
			DataSet list = GetRecordByPageOrder.GetList(text, this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, showField, cityRecordsWhere, orderField, null);
			this.gvCityRecords.DataSource = list;
			this.gvCityRecords.DataBind();
		}

		// Token: 0x06000015 RID: 21 RVA: 0x00003B04 File Offset: 0x00001D04
		private void BindSchoolRecords()
		{
			string text = "SC_Record a left join aspnet_Membership b on a.Creator=b.UserId";
			string showField = "a.*,b.CName as CreatorName";
			string orderField = "a.CreateTime desc";
			string schoolRecordsWhere = this.GetSchoolRecordsWhere();
			GetRecordByPageOrder.GetCount(text, schoolRecordsWhere, null);
			DataSet list = GetRecordByPageOrder.GetList(text, this.AspNetPager2.PageSize, this.AspNetPager2.CurrentPageIndex, showField, schoolRecordsWhere, orderField, null);
			this.gvSchoolRecords.DataSource = list;
			this.gvSchoolRecords.DataBind();
		}

		// Token: 0x06000016 RID: 22 RVA: 0x00003B70 File Offset: 0x00001D70
		private string GetQueryWhere()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendFormat("'|'+a.ColumnPath+'|' like '|{0}|%'", base.modelAreaUser.ColumnPath);
			stringBuilder.AppendFormat(" and '|'+a.ColumnPath+'|' like '|{0}|%'", this.Area_Basic1.CurrentColumnPath);
			return stringBuilder.ToString();
		}

		// Token: 0x06000017 RID: 23 RVA: 0x00003BBC File Offset: 0x00001DBC
		private string GetCityRecordsWhere()
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (base.RoleLevel.Contains(2.ToString()))
			{
				stringBuilder.AppendFormat("a.ColumnId={0}", base.modelAreaUser.ColumnID);
			}
			else if (base.RoleLevel.Contains(4.ToString()))
			{
				stringBuilder.AppendFormat("a.ColumnId={0}", base.modelAreaUser.ColumnPath.Split(new char[]
				{
					'|'
				})[1]);
			}
			else
			{
				stringBuilder.Append("1=2");
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06000018 RID: 24 RVA: 0x00003C70 File Offset: 0x00001E70
		private string GetSchoolRecordsWhere()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendFormat("a.ColumnId={0}", base.modelAreaUser.ColumnID);
			return stringBuilder.ToString();
		}

		// Token: 0x06000019 RID: 25 RVA: 0x00003CAC File Offset: 0x00001EAC
		private void SetCss(string type)
		{
			if (type != null)
			{
				if (type == "school")
				{
					this.liCity.Attributes["class"] = "";
					this.liSchool.Attributes["class"] = "layui-this";
					this.divCity.Attributes["class"] = "layui-tab-item";
					this.divSchool.Attributes["class"] = "layui-tab-item layui-show";
					return;
				}
				if (!(type == "city"))
				{
				}
			}
			this.liCity.Attributes["class"] = "layui-this";
			this.liSchool.Attributes["class"] = "";
			this.divCity.Attributes["class"] = "layui-tab-item layui-show";
			this.divSchool.Attributes["class"] = "layui-tab-item";
		}

		// Token: 0x0600001A RID: 26 RVA: 0x00003DBC File Offset: 0x00001FBC
		private void DeleteRecords(GridView gvRecords)
		{
			SC_Record sc_Record = new SC_Record();
			int num = 0;
			int num2 = 0;
			int num3 = 0;
			foreach (object obj in gvRecords.Rows)
			{
				GridViewRow gridViewRow = (GridViewRow)obj;
				CheckBox checkBox = (CheckBox)gridViewRow.FindControl("chkItem1");
				if (checkBox != null)
				{
					if (checkBox.Checked)
					{
						num2++;
						if (!sc_Record.Delete(new Guid(gvRecords.DataKeys[gridViewRow.RowIndex][0].ToString())))
						{
							num++;
						}
						else
						{
							num3++;
						}
					}
				}
			}
			if (num2 == 0)
			{
				MessageBox.Show(this, "请选择要删除的记录！");
			}
			else
			{
				string msg = string.Empty;
				if (num == 0)
				{
					msg = "成功删除" + num3.ToString() + "条！";
				}
				else
				{
					msg = string.Concat(new string[]
					{
						"成功删除",
						num3.ToString(),
						"条,",
						num.ToString(),
						"条删除失败！"
					});
				}
				MessageBox.Show(this, msg);
			}
		}

		// Token: 0x0600001B RID: 27 RVA: 0x00003F44 File Offset: 0x00002144
		protected void gvQuery_RowDataBound(object sender, GridViewRowEventArgs e)
		{
		}

		// Token: 0x0600001C RID: 28 RVA: 0x00003F47 File Offset: 0x00002147
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.BindCityRecords();
			this.SetCss("city");
		}

		// Token: 0x0600001D RID: 29 RVA: 0x00003F5D File Offset: 0x0000215D
		protected void AspNetPager2_PageChanged(object sender, EventArgs e)
		{
			this.BindSchoolRecords();
			this.SetCss("school");
		}

		// Token: 0x0600001E RID: 30 RVA: 0x00003F73 File Offset: 0x00002173
		protected void AspNetPager3_PageChanged(object sender, EventArgs e)
		{
			this.BindQueryRecords();
		}

		// Token: 0x0600001F RID: 31 RVA: 0x00003F7D File Offset: 0x0000217D
		protected void btnQuery_Click(object sender, EventArgs e)
		{
			this.BindQueryRecords();
		}

		// Token: 0x06000020 RID: 32 RVA: 0x00003F87 File Offset: 0x00002187
		protected void btnCityQuery_Click(object sender, EventArgs e)
		{
			this.BindCityRecords();
			this.SetCss("city");
		}

		// Token: 0x06000021 RID: 33 RVA: 0x00003F9D File Offset: 0x0000219D
		protected void btnSchoolQuery_Click(object sender, EventArgs e)
		{
			this.BindSchoolRecords();
			this.SetCss("school");
		}

		// Token: 0x06000022 RID: 34 RVA: 0x00003FB3 File Offset: 0x000021B3
		protected void btnCityDel_Click(object sender, EventArgs e)
		{
			this.DeleteRecords(this.gvCityRecords);
			this.BindCityRecords();
			this.SetCss("city");
		}

		// Token: 0x06000023 RID: 35 RVA: 0x00003FD6 File Offset: 0x000021D6
		protected void btnSchoolDel_Click(object sender, EventArgs e)
		{
			this.DeleteRecords(this.gvSchoolRecords);
			this.BindSchoolRecords();
			this.SetCss("school");
		}

		// Token: 0x06000024 RID: 36 RVA: 0x00003FFC File Offset: 0x000021FC
		protected void gvCityRecords_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			if (e.Row.RowType == DataControlRowType.DataRow)
			{
				HyperLink hyperLink = e.Row.FindControl("hlkEdit") as HyperLink;
				HyperLink hyperLink2 = e.Row.FindControl("hlkCopy") as HyperLink;
				if (!base.RoleLevel.Contains(2.ToString()))
				{
					hyperLink.Visible = false;
				}
				if (!base.RoleLevel.Contains(4.ToString()))
				{
					hyperLink2.Visible = false;
				}
			}
		}

		// Token: 0x0400002C RID: 44
		protected HtmlForm form1;

		// Token: 0x0400002D RID: 45
		protected Panel pnlNormal;

		// Token: 0x0400002E RID: 46
		protected HtmlGenericControl liCity;

		// Token: 0x0400002F RID: 47
		protected HtmlGenericControl liSchool;

		// Token: 0x04000030 RID: 48
		protected HtmlGenericControl divCity;

		// Token: 0x04000031 RID: 49
		protected Button btnCityAdd;

		// Token: 0x04000032 RID: 50
		protected Button btnCityDel;

		// Token: 0x04000033 RID: 51
		protected Button btnCityQuery;

		// Token: 0x04000034 RID: 52
		protected GridView gvCityRecords;

		// Token: 0x04000035 RID: 53
		protected AspNetPager AspNetPager1;

		// Token: 0x04000036 RID: 54
		protected HtmlGenericControl divSchool;

		// Token: 0x04000037 RID: 55
		protected Button btnSchoolAdd;

		// Token: 0x04000038 RID: 56
		protected Button btnSchoolDel;

		// Token: 0x04000039 RID: 57
		protected Button btnSchoolQuery;

		// Token: 0x0400003A RID: 58
		protected GridView gvSchoolRecords;

		// Token: 0x0400003B RID: 59
		protected AspNetPager AspNetPager2;

		// Token: 0x0400003C RID: 60
		protected Panel pnlForQuery;

		// Token: 0x0400003D RID: 61
		protected Area_Basic Area_Basic1;

		// Token: 0x0400003E RID: 62
		protected Button btnQuery;

		// Token: 0x0400003F RID: 63
		protected GridView gvQuery;

		// Token: 0x04000040 RID: 64
		protected AspNetPager AspNetPager3;
	}
}
