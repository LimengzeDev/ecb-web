using System;
using System.Collections.Generic;
using System.Net;
using System.Text;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Wuqi.Webdiyer;
using XYArea.Basic;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Common.DEncrypt;
using YunEdu.Model;
using YunEdu.SSO;

namespace YunEdu.Web.Admin.jk_manage
{
	// Token: 0x020001BC RID: 444
	public class JK_Manages_list : AdminCommonJC
	{
		// Token: 0x06000CD4 RID: 3284 RVA: 0x001198FE File Offset: 0x00117AFE
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.IsPostBack)
			{
				base.PreRenderComplete += this.Page_Render;
			}
		}

		// Token: 0x06000CD5 RID: 3285 RVA: 0x0011991A File Offset: 0x00117B1A
		protected void Page_Render(object sender, EventArgs e)
		{
			this.areasBind();
			this.Bind();
			this.OnLoadComplete(e);
		}

		// Token: 0x06000CD6 RID: 3286 RVA: 0x0011992F File Offset: 0x00117B2F
		protected override void OnLoadComplete(EventArgs e)
		{
			base.InitControlAuthority(this);
			this.gvData.Columns[0].Visible = this.btnDel.Visible;
		}

		// Token: 0x06000CD7 RID: 3287 RVA: 0x0011995C File Offset: 0x00117B5C
		private string GetWhere()
		{
			base.CheckIsHistory(false);
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendFormat("(CHARINDEX('{0}|',JK_Manages.ColumnPath)>0 OR JK_Manages.ColumnID={1}) ", this.Area_Basic1.CurrentColumnPath, this.Area_Basic1.CurrentColumnId);
			if (!string.IsNullOrEmpty(this.txtKeywords.Text.Trim()))
			{
				stringBuilder.AppendFormat("and (JK_Name like'%{0}%'or JK_NO like'%{0}%'or JK_URL like'%{0}%') ", DataSecurity.FilteSQLStrAll(this.txtKeywords.Text.Trim()));
			}
			if (!string.IsNullOrEmpty(this.ddlAreas.SelectedValue))
			{
				stringBuilder.AppendFormat(" and JK_Manages.JK_AreaId='{0}' ", this.ddlAreas.SelectedValue);
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06000CD8 RID: 3288 RVA: 0x00119A04 File Offset: 0x00117C04
		private void Bind()
		{
			string where = this.GetWhere();
			this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount("JK_Manages inner join BM_Areas on BM_Areas.ColumnID = JK_Manages.ColumnId left join JK_Areas on JK_Areas.Area_ID = JK_Manages.JK_AreaId", where, null);
			this.gvData.DataSource = GetRecordByPageOrder.GetList("JK_Manages inner join BM_Areas on BM_Areas.ColumnID = JK_Manages.ColumnId left join JK_Areas on JK_Areas.Area_ID = JK_Manages.JK_AreaId", this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, "JK_Manages.*,BM_Areas.AreaName,JK_Areas.Area_Name", where, "SortId,JK_Areas.ColumnId", null);
			this.gvData.DataBind();
		}

		// Token: 0x06000CD9 RID: 3289 RVA: 0x00119A71 File Offset: 0x00117C71
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x06000CDA RID: 3290 RVA: 0x00119A79 File Offset: 0x00117C79
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x06000CDB RID: 3291 RVA: 0x00119A84 File Offset: 0x00117C84
		protected void btnDelSelect_Click(object sender, EventArgs e)
		{
			int num = 0;
			for (int i = 0; i < this.gvData.Rows.Count; i++)
			{
				CheckBox checkBox = (CheckBox)this.gvData.Rows[i].FindControl("chkItem1");
				if (checkBox.Checked)
				{
					if (new YunEdu.BLL.JK_UserAuthority().GetRecordCount("JK_ID='" + this.gvData.DataKeys[i]["JK_ID"] + "'") == 0)
					{
						new YunEdu.BLL.JK_Manages().Delete((Guid)this.gvData.DataKeys[i]["JK_ID"]);
					}
					else
					{
						num++;
					}
				}
			}
			if (num > 0)
			{
				MessageBox.Show(this, "删除失败：选中的有" + num + "条记录 有用户！请删除“用户”后，在操作");
			}
			this.Bind();
		}

		// Token: 0x06000CDC RID: 3292 RVA: 0x00119B6C File Offset: 0x00117D6C
		protected void gvData_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			if (e.Row.RowType == DataControlRowType.DataRow)
			{
				Button button = (Button)e.Row.FindControl("btnEdit");
				button.Attributes.Add("onclick", string.Concat(new object[]
				{
					"javascript:Edit('",
					button.ClientID,
					"','",
					DataBinder.Eval(e.Row.DataItem, "JK_ID"),
					"')"
				}));
			}
		}

		// Token: 0x06000CDD RID: 3293 RVA: 0x00119BF4 File Offset: 0x00117DF4
		private void areasBind()
		{
			this.ddlAreas.DataSource = new YunEdu.BLL.JK_Areas().GetList("ColumnId=" + this.Area_Basic1.CurrentColumnId);
			this.ddlAreas.DataTextField = "Area_Name";
			this.ddlAreas.DataValueField = "Area_ID";
			this.ddlAreas.DataBind();
			if (this.ddlAreas.Items.Count > 0)
			{
				this.ddlAreas.Items.Insert(0, new ListItem("==请选择监控区域==", ""));
				return;
			}
			this.ddlAreas.Items.Insert(0, new ListItem("==监控区域==", ""));
		}

		// Token: 0x06000CDE RID: 3294 RVA: 0x00119CB0 File Offset: 0x00117EB0
		protected void btnSort_Click(object sender, EventArgs e)
		{
			bool flag = false;
			for (int i = 0; i < this.gvData.Rows.Count; i++)
			{
				int sortId;
				if (!int.TryParse(((TextBox)this.gvData.Rows[i].FindControl("txtSort")).Text.Trim(), out sortId))
				{
					sortId = 99;
				}
				flag = new YunEdu.BLL.JK_Manages().Update(sortId, this.gvData.DataKeys[i]["JK_ID"].ToString());
			}
			if (flag)
			{
				MessageBox.Show(this, "保存排序成功！");
				return;
			}
			this.Bind();
			MessageBox.Show(this, "保存排序失败！");
		}

		// Token: 0x06000CDF RID: 3295 RVA: 0x00119D5C File Offset: 0x00117F5C
		protected void gvData_RowCommand(object sender, GridViewCommandEventArgs e)
		{
			if (e.CommandName == "view")
			{
				try
				{
					YunEdu.Model.JK_Manages model = new YunEdu.BLL.JK_Manages().GetModel(new Guid(e.CommandArgument.ToString()));
					IDictionary<string, string> dictionary = new Dictionary<string, string>();
					string jk_URL = model.JK_URL;
					string manageName = model.ManageName;
					string value = DESEncrypt.Decrypt(model.ManagePwd);
					CookieCollection cookieCollection = new CookieCollection();
					HttpWebResponse httpWebResponse = HttpWebResponseUtility.CreateGetHttpResponse(jk_URL, new int?(3000), null, cookieCollection);
					cookieCollection = httpWebResponse.Cookies;
					string text = httpWebResponse.Headers["Set-Cookie"];
					dictionary.Add("username", manageName);
					dictionary.Add("password", value);
					cookieCollection.Add(new Cookie("username", manageName, null, httpWebResponse.ResponseUri.Host));
					cookieCollection.Add(new Cookie("password", value, null, httpWebResponse.ResponseUri.Host));
					httpWebResponse = HttpWebResponseUtility.CreatePostHttpResponse(jk_URL, dictionary, new int?(3000), null, Encoding.UTF8, cookieCollection);
					string text2 = httpWebResponse.Headers["Set-Cookie"];
				}
				catch (Exception ex)
				{
					throw ex;
				}
			}
		}

		// Token: 0x06000CE0 RID: 3296 RVA: 0x00119E90 File Offset: 0x00118090
		protected void Area_Basic1_SchoolSelectChanged(object sender, EventArgs e)
		{
			this.areasBind();
		}

		// Token: 0x04001BD4 RID: 7124
		protected HtmlForm form1;

		// Token: 0x04001BD5 RID: 7125
		protected Panel pnlButtons;

		// Token: 0x04001BD6 RID: 7126
		protected Area_Basic Area_Basic1;

		// Token: 0x04001BD7 RID: 7127
		protected DropDownList ddlAreas;

		// Token: 0x04001BD8 RID: 7128
		protected TextBox txtKeywords;

		// Token: 0x04001BD9 RID: 7129
		protected Button btnSearch;

		// Token: 0x04001BDA RID: 7130
		protected Button btnDel;

		// Token: 0x04001BDB RID: 7131
		protected Button btnAdd;

		// Token: 0x04001BDC RID: 7132
		protected Button btnSort;

		// Token: 0x04001BDD RID: 7133
		protected GridView gvData;

		// Token: 0x04001BDE RID: 7134
		protected AspNetPager AspNetPager1;
	}
}
