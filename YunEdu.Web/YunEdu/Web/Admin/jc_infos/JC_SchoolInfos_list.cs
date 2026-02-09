using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Newtonsoft.Json;
using Wuqi.Webdiyer;
using XYArea.Basic;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Common.DEncrypt;
using YunEdu.DBUtility;
using YunEdu.Model;
using YunEdu.Weixin.Utilities;

namespace YunEdu.Web.Admin.jc_infos
{
	// Token: 0x0200016C RID: 364
	public class JC_SchoolInfos_list : AdminCommonJC
	{
		// Token: 0x06000A55 RID: 2645 RVA: 0x000E315C File Offset: 0x000E135C
		protected void Page_Load(object sender, EventArgs e)
		{
			this.hlDownload.Text = "";
			this.lblMessage.Text = "";
			this.btnReOrder.Visible = false;
			this.ddlDepth.Visible = false;
			if (base.RoleLevel.Contains(1.ToString()) || base.RoleLevel.Contains(0.ToString()))
			{
				this.btnReOrder.Visible = true;
			}
			if (base.modelAreaUser == null)
			{
				MessageBox.Show(this, "当前用户无权查看!");
				return;
			}
			if (base.modelAreaUser.ColumnDepth <= 2)
			{
				this.ddlDepth.Visible = true;
			}
			if (base.modelAreaUser.ColumnDepth >= 4 && base.modelAreaUser.ChildNum == 0)
			{
				this.pnlAdmin.Visible = false;
				this.pnlOption.Visible = false;
				this.btnOpen.Visible = false;
			}
			if (!this.Page.IsPostBack)
			{
				this.Area_Basic.DefaultColumnPath = base.modelAreaUser.ColumnPath;
				this.bllArea.BindColumnList("(ColumnDepth=2 or ColumnDepth=3)  and IsDelete=0 and IsSub=0", 2, this.ddlAreaId, "", true, "请选择县区");
				this.BindGvSites();
			}
		}

		// Token: 0x06000A56 RID: 2646 RVA: 0x000E32A5 File Offset: 0x000E14A5
		protected override void OnLoadComplete(EventArgs e)
		{
			base.InitControlAuthority(this);
		}

		// Token: 0x06000A57 RID: 2647 RVA: 0x000E32B0 File Offset: 0x000E14B0
		private void BindGvSites()
		{
			base.CheckIsHistory(false);
			this.GetSqlWhere();
			this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount("bm_areas", this._strWhere, null);
			this.gvAreas.DataSource = GetRecordByPageOrder.GetList("bm_areas", this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, "*", this._strWhere, this._strOrderConditon, null);
			this.gvAreas.DataBind();
		}

		// Token: 0x06000A58 RID: 2648 RVA: 0x000E3330 File Offset: 0x000E1530
		private void GetSqlWhere()
		{
			if (!this.ddlXingZhi.SelectedValue.Equals("-1"))
			{
				this._strWhere = this._strWhere + " and IsMB=" + this.ddlXingZhi.SelectedValue;
			}
			if (!this.ddlIsDeleted.SelectedValue.Equals("-1"))
			{
				this._strWhere = this._strWhere + " and IsDelete=" + this.ddlIsDeleted.SelectedValue;
			}
			if (!this.ddlIsLock.SelectedValue.Equals("-1"))
			{
				this._strWhere = this._strWhere + " and username in (select username from aspnet_users where userid in (select userid from aspnet_Membership where IsLockedOut=" + this.ddlIsLock.SelectedValue + "))";
			}
			if (!this.ddlDepth.SelectedValue.Equals("0"))
			{
				this._strWhere = this._strWhere + " and columndepth<=" + this.ddlDepth.SelectedValue;
			}
			if (!this.txtKeyword.Text.Trim().Equals(""))
			{
				this._strWhere = this._strWhere + " and ( areaName like '%" + DataSecurity.FilteSQLStrAll(this.txtKeyword.Text.Trim()) + "%'";
				this._strWhere = this._strWhere + " OR ColumnId=" + base.modelAreaUser.ColumnID.ToString() + ") ";
			}
			if (this.Area_Basic.CurrentColumnId != null)
			{
				this.modelArea = this.bllArea.GetModel(this.Area_Basic.CurrentColumnId.Value);
				if (this.modelArea != null)
				{
					string strWhere = this._strWhere;
					this._strWhere = string.Concat(new string[]
					{
						strWhere,
						" and ( columnpath+'|' like '",
						this.modelArea.ColumnPath,
						"|%' OR '",
						this.modelArea.ColumnPath,
						"'+'|' like ColumnPath+'|%' ) "
					});
				}
			}
			this._strWhere = this._strWhere + " and columnpath+'|' like '" + base.modelAreaUser.ColumnPath + "|%'";
		}

		// Token: 0x06000A59 RID: 2649 RVA: 0x000E3560 File Offset: 0x000E1760
		private void SyncDeleteAreaToOtherSystem(List<int> idList)
		{
			YunEdu.BLL.OAuth_Config oauth_Config = new YunEdu.BLL.OAuth_Config();
			YunEdu.Model.OAuth_Config modelByDomain = oauth_Config.GetModelByDomain(base.Request.Url.Authority.ToLower());
			if (modelByDomain != null)
			{
				YunEdu.BLL.OAuth_WebSites oauth_WebSites = new YunEdu.BLL.OAuth_WebSites();
				DataSet list = oauth_WebSites.GetList("ConfigID='" + modelByDomain.ConfigID + "' and SiteName='JCJS'");
				if (list.Tables[0].Rows.Count > 0)
				{
					YunEdu.Model.OAuth_WebSites oauth_WebSites2 = oauth_WebSites.DataTableToList(list.Tables[0])[0];
					var value = new
					{
						oauth_WebSites2.AppKey,
						oauth_WebSites2.AppSecret
					};
					string text = DESEncrypt.Encrypt(JsonConvert.SerializeObject(value), "Xue@Yun%66");
					string siteDomain = oauth_WebSites2.SiteDomain;
					if (siteDomain != "")
					{
						string url = string.Concat(new string[]
						{
							siteDomain,
							siteDomain.EndsWith("/") ? "" : "/",
							"api/Area.ashx?action=delete&ColumnID=",
							string.Join<int>(",", idList),
							"&access_token=",
							text
						});
						try
						{
							CommonHttpUtility.HttpGet<string>(url, "");
						}
						catch (Exception)
						{
						}
					}
				}
			}
		}

		// Token: 0x06000A5A RID: 2650 RVA: 0x000E36B0 File Offset: 0x000E18B0
		protected void btnDel_Click(object sender, EventArgs e)
		{
			YunEdu.BLL.aspnet_Users aspnet_Users = new YunEdu.BLL.aspnet_Users();
			int num = 0;
			StringBuilder stringBuilder = new StringBuilder();
			this.lblMessage.Text = "";
			List<int> list = new List<int>();
			foreach (object obj in this.gvAreas.Rows)
			{
				GridViewRow gridViewRow = (GridViewRow)obj;
				CheckBox checkBox = (CheckBox)gridViewRow.FindControl("chkItem1");
				if (checkBox != null && checkBox.Checked)
				{
					num++;
					this.modelArea = this.bllArea.GetModel(int.Parse(this.gvAreas.DataKeys[gridViewRow.RowIndex][1].ToString()));
					if (this.modelArea != null)
					{
						int count = GetRecordByPageOrder.GetCount("UserInfos", string.Concat(new string[]
						{
							"(columnId=",
							this.modelArea.ColumnID.ToString(),
							" or columnPath like '",
							this.modelArea.ColumnPath,
							"|%')"
						}), null);
						if (count > 0)
						{
							stringBuilder.Append(string.Concat(new string[]
							{
								"<li>【",
								this.modelArea.AreaName,
								"】存在",
								count.ToString(),
								"条教师信息,不能清除!请转移或删除后再删除</li>"
							}));
						}
						else
						{
							this.bllArea.Delete(int.Parse(this.gvAreas.DataKeys[gridViewRow.RowIndex][1].ToString()));
							aspnet_Users.Delete(AdminCommonJC.ApplicationName, this.modelArea.UserId);
							stringBuilder.Append("<li>成功删除【" + this.modelArea.AreaName + "】！</li>");
							list.Add(this.modelArea.ColumnID);
							YunEdu.Model.BM_Areas model = this.bllArea.GetModel(this.modelArea.ParentID.Value);
							if (model != null)
							{
								model.ChildNum = new int?(this.bllArea.GetListCount("ParentID=" + this.modelArea.ParentID));
								this.bllArea.Update(model);
							}
							if (this.modelArea.ColumnID == this.Area_Basic.CurrentColumnId.Value)
							{
								this.Area_Basic.CurrentColumnPath = base.modelAreaUser.ColumnPath;
							}
						}
					}
				}
			}
			if (num == 0)
			{
				Type type = base.GetType();
				base.ClientScript.RegisterStartupScript(type, "No choose Error", "<script language=JavaScript>alert('请选择要操作的项目!');</script>");
			}
			int count2 = list.Count;
			this.lblMessage.Text = stringBuilder.ToString();
			this.BindGvSites();
		}

		// Token: 0x06000A5B RID: 2651 RVA: 0x000E39C0 File Offset: 0x000E1BC0
		protected void btnAdd_Click(object sender, EventArgs e)
		{
			base.Response.Redirect("/Admin/teacher_infos/admin_bm_areas_edit.aspx?type=add");
		}

		// Token: 0x06000A5C RID: 2652 RVA: 0x000E39D4 File Offset: 0x000E1BD4
		protected void gvAreas_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			if (e.Row.RowType == DataControlRowType.DataRow)
			{
				DataRowView dataRowView = (DataRowView)e.Row.DataItem;
				HyperLink hyperLink = (HyperLink)e.Row.FindControl("HyperLinkAutoLogin");
				HyperLink hyperLink2 = (HyperLink)e.Row.FindControl("hlAddBM_Area");
				HyperLink hyperLink3 = (HyperLink)e.Row.FindControl("HyperLink6");
				HyperLink hyperLink4 = (HyperLink)e.Row.FindControl("hlAddSchool");
				HyperLink hyperLink5 = (HyperLink)e.Row.FindControl("hlSiteTitle");
				HyperLink hyperLink6 = (HyperLink)e.Row.FindControl("hlAreaInfo");
				Literal literal = (Literal)e.Row.FindControl("ltlIndent");
				CheckBox checkBox = (CheckBox)e.Row.FindControl("chkSiteId");
				CheckBox checkBox2 = (CheckBox)e.Row.FindControl("chkItem1");
				Label label = (Label)e.Row.FindControl("lblBMCount");
				Label label2 = (Label)e.Row.FindControl("lblLock");
				TextBox textBox = (TextBox)e.Row.FindControl("txtCusTomOrderId");
				if (GetRecordByPageOrder.GetCount("aspnet_Membership", "IsLockedOut=1 and userid in (select userid from aspnet_users where username='" + dataRowView["UserName"].ToString() + "')", DbHelperSQL.CommonConnection) == 1)
				{
					label2.Text = "锁定";
				}
				else
				{
					label2.Text = "";
				}
				checkBox2.Visible = false;
				hyperLink4.Visible = false;
				textBox.Visible = false;
				if (int.Parse(dataRowView["ColumnDepth"].ToString()) <= base.modelAreaUser.ColumnDepth)
				{
					checkBox2.Visible = false;
					textBox.Visible = false;
				}
				else if (int.Parse(dataRowView["ColumnDepth"].ToString()) > base.modelAreaUser.ColumnDepth)
				{
					checkBox2.Visible = true;
					if (int.Parse(dataRowView["ColumnDepth"].ToString()) >= 3)
					{
						hyperLink4.Visible = true;
					}
				}
				else if (int.Parse(dataRowView["ColumnDepth"].ToString()) > base.modelAreaUser.ColumnDepth && int.Parse(dataRowView["ColumnDepth"].ToString()) >= 4 && bool.Parse(dataRowView["IsSchool"].ToString()))
				{
					textBox.Visible = true;
				}
				else if (base.RoleLevel.Contains(0.ToString()))
				{
					checkBox2.Visible = true;
				}
				if (int.Parse(dataRowView["ColumnDepth"].ToString()) <= 3)
				{
					hyperLink6.Visible = false;
					hyperLink2.Visible = true;
				}
				if (dataRowView["ColumnDepth"].ToString().ToLower().Equals("2"))
				{
					literal.Text = "&nbsp;&nbsp;<img src=\"/admin/images/facebook.png\" align=\"absmiddle\" style=\"padding:2px;height:16px;width:16px;\" />";
					return;
				}
				if (dataRowView["ColumnDepth"].ToString().ToLower().Equals("1"))
				{
					literal.Text = "<img src=\"/admin/images/home.png\" align=\"absmiddle\" style=\"padding:2px;\" />";
					return;
				}
				if (dataRowView["ColumnDepth"].ToString().ToLower().Equals("3"))
				{
					literal.Text = "&nbsp;&nbsp;&nbsp;&nbsp;<img src=\"/admin/images/twitter.png\" align=\"absmiddle\" style=\"padding:2px;height:16px;width:16px;\" />";
					return;
				}
				if (dataRowView["ColumnDepth"].ToString().ToLower().Equals("4"))
				{
					literal.Text = "&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<img src=\"/admin/images/docs.png\" align=\"absmiddle\" style=\"padding:2px;\" />";
					return;
				}
				if (dataRowView["ColumnDepth"].ToString().ToLower().Equals("5"))
				{
					literal.Text = "&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<img src=\"/admin/images/docs.png\" align=\"absmiddle\" style=\"padding:2px;\" />";
				}
			}
		}

		// Token: 0x06000A5D RID: 2653 RVA: 0x000E3D7C File Offset: 0x000E1F7C
		public bool CheckLabelDisplay(string role, string depth)
		{
			if (role.Equals("SchoolAdmin"))
			{
				if (depth != null)
				{
					if (depth == "1")
					{
						return false;
					}
					if (depth == "2")
					{
						return false;
					}
					if (depth == "3")
					{
						return false;
					}
					if (depth == "4")
					{
						return true;
					}
					if (depth == "5")
					{
						return true;
					}
				}
				return false;
			}
			if (role.Equals("CountyAdmin"))
			{
				if (depth != null)
				{
					if (depth == "1")
					{
						return false;
					}
					if (depth == "2")
					{
						return false;
					}
					if (depth == "3")
					{
						return true;
					}
					if (depth == "4")
					{
						return true;
					}
					if (depth == "5")
					{
						return true;
					}
				}
				return false;
			}
			if (role.Equals("CityAdmin"))
			{
				if (depth != null)
				{
					if (depth == "1")
					{
						return false;
					}
					if (depth == "2")
					{
						return true;
					}
					if (depth == "3")
					{
						return true;
					}
					if (depth == "4")
					{
						return true;
					}
					if (depth == "5")
					{
						return true;
					}
				}
				return false;
			}
			return !role.Equals("Teacher");
		}

		// Token: 0x06000A5E RID: 2654 RVA: 0x000E3EBC File Offset: 0x000E20BC
		protected void btnReOrder_Click(object sender, EventArgs e)
		{
			this.j = 0;
			this.ShowNodes(0);
			this.BindGvSites();
		}

		// Token: 0x06000A5F RID: 2655 RVA: 0x000E3ED4 File Offset: 0x000E20D4
		private void ShowNodes(int pid)
		{
			DataTable dataTable = this.bllArea.GetList(0, "ParentId=" + pid.ToString(), "columnorder asc,columnId asc").Tables[0];
			for (int i = 0; i < dataTable.Rows.Count; i++)
			{
				this.j++;
				GetRecordByPageOrder.ExeSql("update BM_Areas set ColumnOrder=" + this.j.ToString() + " where columnId=" + dataTable.Rows[i]["ColumnId"].ToString(), null);
				this.ShowNodes(Convert.ToInt32(dataTable.Rows[i]["ColumnId"].ToString()));
			}
		}

		// Token: 0x06000A60 RID: 2656 RVA: 0x000E3F98 File Offset: 0x000E2198
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.BindGvSites();
		}

		// Token: 0x06000A61 RID: 2657 RVA: 0x000E3FA0 File Offset: 0x000E21A0
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.BindGvSites();
		}

		// Token: 0x06000A62 RID: 2658 RVA: 0x000E3FA8 File Offset: 0x000E21A8
		protected void btnReCount_Click(object sender, EventArgs e)
		{
			int num = 0;
			this.GetSqlWhere();
			foreach (object obj in GetRecordByPageOrder.GetListByVW("bm_areas", 0, "columnId,columnPath", this._strWhere, "columnOrder asc", null).Tables[0].Rows)
			{
				DataRow dataRow = (DataRow)obj;
				if (GetRecordByPageOrder.ExeSql("update bm_areas set columnCount=" + GetRecordByPageOrder.GetCount("UserInfos", string.Concat(new string[]
				{
					"(columnid=",
					dataRow["ColumnID"].ToString(),
					" or columnpath like '",
					dataRow["ColumnPath"].ToString(),
					"|%' )"
				}), null).ToString() + " where columnId=" + dataRow["columnId"].ToString(), null) > 0)
				{
					num++;
				}
			}
			this.lblMessage.Text = "共计更新记录:" + num.ToString() + "条!";
			this.BindGvSites();
		}

		// Token: 0x06000A63 RID: 2659 RVA: 0x000E40E4 File Offset: 0x000E22E4
		protected void btnCustomOrder_Click(object sender, EventArgs e)
		{
			int num = 0;
			foreach (object obj in this.gvAreas.Rows)
			{
				GridViewRow gridViewRow = (GridViewRow)obj;
				CheckBox checkBox = (CheckBox)gridViewRow.FindControl("chkItem1");
				if (checkBox != null && checkBox.Checked)
				{
					num++;
					TextBox textBox = (TextBox)gridViewRow.FindControl("txtCusTomOrderId");
					GetRecordByPageOrder.ExeSql("update bm_areas set CusTomOrderId=" + textBox.Text.Trim() + " where columnId=" + this.gvAreas.DataKeys[gridViewRow.RowIndex][1].ToString(), null);
				}
			}
			if (num == 0)
			{
				MessageBox.Show(this.Page, "请选择目标学校！");
				return;
			}
			this.BindGvSites();
		}

		// Token: 0x06000A64 RID: 2660 RVA: 0x000E41D8 File Offset: 0x000E23D8
		protected void btnTransfer_Click(object sender, EventArgs e)
		{
			if (!this.ddlAreaId.SelectedValue.Equals("0"))
			{
				int num = 0;
				foreach (object obj in this.gvAreas.Rows)
				{
					GridViewRow gridViewRow = (GridViewRow)obj;
					CheckBox checkBox = (CheckBox)gridViewRow.FindControl("chkItem1");
					if (checkBox != null && checkBox.Checked)
					{
						num++;
						this.modelArea = this.bllArea.GetModel(int.Parse(this.gvAreas.DataKeys[gridViewRow.RowIndex][1].ToString()));
						if (this.modelArea != null)
						{
							if (this.modelArea.ColumnDepth == 3)
							{
								this.modelArea.ParentID = new int?(int.Parse(this.ddlAreaId.SelectedValue));
								this.modelArea.ColumnOrderId = -1;
								this.bllArea.UpdateColumn(this.modelArea);
							}
							else
							{
								MessageBox.Show(this.Page, "请选择要转移的县区！");
							}
						}
					}
				}
				this.BindGvSites();
				return;
			}
			MessageBox.Show(this.Page, "请选择目标县区！");
		}

		// Token: 0x06000A65 RID: 2661 RVA: 0x000E4330 File Offset: 0x000E2530
		protected void btnIsDelete_Click(object sender, EventArgs e)
		{
			int num = 0;
			foreach (object obj in this.gvAreas.Rows)
			{
				GridViewRow gridViewRow = (GridViewRow)obj;
				CheckBox checkBox = (CheckBox)gridViewRow.FindControl("chkItem1");
				if (checkBox != null && checkBox.Checked)
				{
					num++;
					this.modelArea = this.bllArea.GetModel(int.Parse(this.gvAreas.DataKeys[gridViewRow.RowIndex][1].ToString()));
					if (this.modelArea != null)
					{
						this.modelArea.IsDelete = true;
						this.bllArea.Update(this.modelArea);
					}
				}
			}
			if (num == 0)
			{
				MessageBox.Show(this.Page, "请选择目标学校！");
				return;
			}
			this.BindGvSites();
		}

		// Token: 0x06000A66 RID: 2662 RVA: 0x000E442C File Offset: 0x000E262C
		protected void btnIsDeleteNo_Click(object sender, EventArgs e)
		{
			int num = 0;
			foreach (object obj in this.gvAreas.Rows)
			{
				GridViewRow gridViewRow = (GridViewRow)obj;
				CheckBox checkBox = (CheckBox)gridViewRow.FindControl("chkItem1");
				if (checkBox != null && checkBox.Checked)
				{
					num++;
					this.modelArea = this.bllArea.GetModel(int.Parse(this.gvAreas.DataKeys[gridViewRow.RowIndex][1].ToString()));
					if (this.modelArea != null)
					{
						this.modelArea.IsDelete = false;
						this.bllArea.Update(this.modelArea);
					}
				}
			}
			if (num == 0)
			{
				MessageBox.Show(this.Page, "请选择目标学校！");
				return;
			}
			this.BindGvSites();
		}

		// Token: 0x0400150A RID: 5386
		private YunEdu.BLL.BM_Areas bllArea = new YunEdu.BLL.BM_Areas();

		// Token: 0x0400150B RID: 5387
		private YunEdu.Model.BM_Areas modelArea = new YunEdu.Model.BM_Areas();

		// Token: 0x0400150C RID: 5388
		private YunEdu.BLL.UserInfos bllUserInfo = new YunEdu.BLL.UserInfos();

		// Token: 0x0400150D RID: 5389
		private YunEdu.Model.UserInfos modelUserInfo = new YunEdu.Model.UserInfos();

		// Token: 0x0400150E RID: 5390
		private YunEdu.Model.BM_Areas modeArea = new YunEdu.Model.BM_Areas();

		// Token: 0x0400150F RID: 5391
		private string _strWhere = " issub=0 ";

		// Token: 0x04001510 RID: 5392
		private string _strOrderConditon = "customOrderId asc,ColumnOrder asc";

		// Token: 0x04001511 RID: 5393
		public int _pagesize = 20;

		// Token: 0x04001512 RID: 5394
		public int _currentPageIndex = 1;

		// Token: 0x04001513 RID: 5395
		private int j;

		// Token: 0x04001514 RID: 5396
		protected HtmlForm form1;

		// Token: 0x04001515 RID: 5397
		protected HtmlInputButton btnOpen;

		// Token: 0x04001516 RID: 5398
		protected Panel pnlAdmin;

		// Token: 0x04001517 RID: 5399
		protected Button btnDel;

		// Token: 0x04001518 RID: 5400
		protected Panel plTransfer;

		// Token: 0x04001519 RID: 5401
		protected Button btnTransfer;

		// Token: 0x0400151A RID: 5402
		protected DropDownList ddlAreaId;

		// Token: 0x0400151B RID: 5403
		protected Button btnIsDelete;

		// Token: 0x0400151C RID: 5404
		protected Button btnIsDeleteNo;

		// Token: 0x0400151D RID: 5405
		protected Button btnReOrder;

		// Token: 0x0400151E RID: 5406
		protected Button btnReCount;

		// Token: 0x0400151F RID: 5407
		protected Button btnCustomOrder;

		// Token: 0x04001520 RID: 5408
		protected Panel pnlOption;

		// Token: 0x04001521 RID: 5409
		protected Area_Basic Area_Basic;

		// Token: 0x04001522 RID: 5410
		protected DropDownList ddlXingZhi;

		// Token: 0x04001523 RID: 5411
		protected DropDownList ddlIsLock;

		// Token: 0x04001524 RID: 5412
		protected DropDownList ddlIsDeleted;

		// Token: 0x04001525 RID: 5413
		protected DropDownList ddlDepth;

		// Token: 0x04001526 RID: 5414
		protected TextBox txtKeyword;

		// Token: 0x04001527 RID: 5415
		protected Button btnSearch;

		// Token: 0x04001528 RID: 5416
		protected GridView gvAreas;

		// Token: 0x04001529 RID: 5417
		protected AspNetPager AspNetPager1;

		// Token: 0x0400152A RID: 5418
		protected Label lblMessage;

		// Token: 0x0400152B RID: 5419
		protected HyperLink hlDownload;
	}
}
