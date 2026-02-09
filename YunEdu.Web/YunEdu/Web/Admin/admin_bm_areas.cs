using System;
using System.Data;
using System.Text;
using System.Web.Security;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Wuqi.Webdiyer;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.DBUtility;
using YunEdu.Model;

namespace YunEdu.Web.Admin
{
	// Token: 0x020000A7 RID: 167
	public class admin_bm_areas : AdminCommon
	{
		// Token: 0x060003F4 RID: 1012 RVA: 0x00044970 File Offset: 0x00042B70
		protected void Page_Load(object sender, EventArgs e)
		{
			this.hlDownload.Text = "";
			this.lblMessage.Text = "";
			this.btnReOrder.Visible = false;
			this.btnTransfer.Visible = false;
			this.ddlAreaId.Visible = false;
			this.ddlDepth.Visible = false;
			this.btnAddTrainManager.Visible = false;
			if (base.User.IsInRole("Visitors"))
			{
				this.btnTransfer.Visible = false;
				this.ddlAreaId.Visible = false;
			}
			if (base.User.IsInRole("Administrator") || base.User.IsInRole("admin"))
			{
				this.btnReOrder.Visible = true;
				this.ddlAreaId.Visible = true;
				this.btnTransfer.Visible = true;
				this.btnAddTrainManager.Visible = true;
			}
			if (base.modelAreaUser.ColumnDepth <= 2)
			{
				this.ddlDepth.Visible = true;
				this.btnTransfer.Visible = true;
				this.ddlAreaId.Visible = true;
			}
			if (base.modelAreaUser.ColumnDepth >= 4)
			{
				if (base.modelAreaUser.ChildNum == 0)
				{
					this.pnlAdmin.Visible = false;
					this.pnlOption.Visible = false;
					this.pnlTips.Visible = false;
				}
				this.btnMB.Visible = false;
				this.btnGB.Visible = false;
			}
			if (!this.Page.IsPostBack)
			{
				if (base.modelAreaUser.ColumnDepth <= 2)
				{
					string strWhere = string.Concat(new object[]
					{
						"columnId<>",
						base.modelAreaUser.ColumnID,
						" and (ColumnID=",
						base.modelAreaUser.ColumnID.ToString(),
						" or columnpath like '",
						base.modelAreaUser.ColumnPath,
						"|%') and IsDelete=0 and columnDepth<=3"
					});
					this.bllArea.BindColumnList(strWhere, int.Parse(base.modelAreaUser.ColumnDepth.ToString()), this.ddlAreaId, "", true, "请选择目标县区");
				}
				this.hdSchoolId.Value = base.modelAreaUser.ColumnID.ToString();
				switch (base.modelAreaUser.ColumnDepth)
				{
				case 1:
					GetRecordByPageOrder.BindColumnList("bm_areas", "columnId,areaName", "areaName", "columnId", "columndepth=2 and IsDelete=0", "columnOrder asc", this.S1, "", true, "==选择地市==");
					break;
				case 2:
					this.S1.Enabled = false;
					GetRecordByPageOrder.BindColumnList("bm_areas", "columnId,areaName", "areaName", "columnId", "columndepth=2 and IsDelete=0", "columnOrder asc", this.S1, base.modelAreaUser.ColumnID.ToString(), true, "==选择地市==");
					this.bllArea.BindColumnList("ColumnDepth=3 and parentId=" + base.modelAreaUser.ColumnID.ToString() + " and IsDelete=0 ", 2, this.S2, "", true, "请选择县区");
					break;
				case 3:
					this.S1.Enabled = false;
					this.S2.Enabled = false;
					GetRecordByPageOrder.BindColumnList("bm_areas", "columnId,areaName", "areaName", "columnId", "columndepth=2 and IsDelete=0", "columnOrder asc", this.S1, base.modelAreaUser.ParentID.ToString(), true, "==选择地市==");
					this.bllArea.BindColumnList("ColumnDepth=3 and parentId=" + base.modelAreaUser.ParentID.ToString() + " and IsDelete=0 ", 2, this.S2, base.modelAreaUser.ColumnID.ToString(), true, "请选择县区");
					this.bllArea.BindColumnList("ColumnDepth=4 and parentId=" + base.modelAreaUser.ColumnID.ToString() + " and IsDelete=0 ", 3, this.S3, "", true, "请选择学校");
					GetRecordByPageOrder.BindColumnList("bm_areas", "columnId,areaName,ColumnDepth", "areaName", "columnId", 4, "ColumnDepth", "parentId=" + base.modelAreaUser.ColumnID.ToString() + " and IsDelete=0", "areaname asc, columnOrder asc", this.S3, "", true, "==选择学校==");
					break;
				case 4:
				{
					this.S1.Enabled = false;
					this.S2.Enabled = false;
					this.S3.Enabled = false;
					YunEdu.Model.BM_Areas bm_Areas = new YunEdu.Model.BM_Areas();
					bm_Areas = this.bllArea.GetModel(int.Parse(base.modelAreaUser.ParentID.ToString()));
					if (bm_Areas != null)
					{
						GetRecordByPageOrder.BindColumnList("bm_areas", "columnId,areaName", "areaName", "columnId", "columndepth=2 and IsDelete=0", "columnOrder asc", this.S1, bm_Areas.ParentID.ToString(), true, "==选择地市==");
					}
					this.bllArea.BindColumnList("ColumnDepth=3 and parentId=" + bm_Areas.ParentID.ToString() + " and IsDelete=0 ", 2, this.S2, base.modelAreaUser.ParentID.ToString(), true, "请选择县区");
					GetRecordByPageOrder.BindColumnList("bm_areas", "columnId,areaName,ColumnDepth", "areaName", "columnId", 4, "ColumnDepth", "parentId=" + bm_Areas.ColumnID.ToString() + " and IsDelete=0", "areaname asc, columnOrder asc", this.S3, base.modelAreaUser.ColumnID.ToString(), true, "==选择学校==");
					break;
				}
				case 5:
				{
					this.S1.Enabled = false;
					this.S2.Enabled = false;
					this.S3.Enabled = false;
					string[] array = base.modelAreaUser.ColumnPath.Split(new char[]
					{
						'|'
					});
					YunEdu.Model.BM_Areas bm_Areas2 = new YunEdu.Model.BM_Areas();
					bm_Areas2 = this.bllArea.GetModel(int.Parse(array[2]));
					if (bm_Areas2 != null)
					{
						GetRecordByPageOrder.BindColumnList("bm_areas", "columnId,areaName", "areaName", "columnId", "columndepth=2 and IsDelete=0", "columnOrder asc", this.S1, bm_Areas2.ParentID.ToString(), true, "==选择地市==");
					}
					this.bllArea.BindColumnList("ColumnDepth=3 and parentId=" + bm_Areas2.ParentID.ToString() + " and IsDelete=0 ", 2, this.S2, base.modelAreaUser.ParentID.ToString(), true, "请选择县区");
					this.bllArea.BindColumnList("ColumnDepth>4 and parentId=" + base.modelAreaUser.ParentID.ToString() + " and IsDelete=0 ", 3, this.S3, base.modelAreaUser.ColumnID.ToString(), true, "请选择学校");
					break;
				}
				}
				this.BindGvSites();
				return;
			}
			if (!string.IsNullOrEmpty(this.hdSchoolId.Value))
			{
				this.modelAreaSelect = this.bllArea.GetModel(int.Parse(this.hdSchoolId.Value));
				if (this.modelAreaSelect != null)
				{
					string[] array2 = this.modelAreaSelect.ColumnPath.Split(new char[]
					{
						'|'
					});
					if (this.modelAreaSelect.ColumnDepth == 2 && !string.IsNullOrEmpty(array2[1]))
					{
						GetRecordByPageOrder.BindColumnList("bm_areas", "columnId,areaName", "areaName", "columnId", "parentId=" + array2[1] + " and IsDelete=0", "columnOrder asc", this.S2, "", true, "==选择县区==");
					}
					if (this.modelAreaSelect.ColumnDepth == 3 && !string.IsNullOrEmpty(array2[2]))
					{
						GetRecordByPageOrder.BindColumnList("bm_areas", "columnId,areaName", "areaName", "columnId", "parentId=" + array2[1] + " and IsDelete=0", "columnOrder asc", this.S2, array2[2], true, "==选择县区==");
						GetRecordByPageOrder.BindColumnList("bm_areas", "columnId,areaName", "areaName", "columnId", "parentId=" + array2[2] + " and IsDelete=0", "areaName asc, columnOrder asc", this.S3, "", true, "==选择学校==");
					}
					if (this.modelAreaSelect.ColumnDepth >= 4 && !string.IsNullOrEmpty(array2[3]))
					{
						GetRecordByPageOrder.BindColumnList("bm_areas", "columnId,areaName", "areaName", "columnId", "parentId=" + array2[1] + " and IsDelete=0", "columnOrder asc", this.S2, array2[2], true, "==选择县区==");
						GetRecordByPageOrder.BindColumnList("bm_areas", "columnId,areaName", "areaName", "columnId", "parentId=" + array2[2] + " and IsDelete=0", "areaName asc, columnOrder asc", this.S3, array2[3], true, "==选择学校==");
					}
				}
			}
			new YunEdu.Model.BM_Areas();
		}

		// Token: 0x060003F5 RID: 1013 RVA: 0x000452E8 File Offset: 0x000434E8
		private void BindGvSites()
		{
			this.GetSqlWhere();
			if (base.modelAreaUser.ColumnPath.Length > 0)
			{
				string text = "(";
				text += base.modelAreaUser.ColumnPath.Replace("|", ",");
				text += ")";
				this._strWhere = this._strWhere + " or (columnId in " + text + ")";
			}
			this.AspNetPager1.PageSize = int.Parse(this.ddlPageSize.SelectedValue);
			DataSet listByVW = GetRecordByPageOrder.GetListByVW("bm_areas", 0, "columnPath", this._strWhere, this._strOrderConditon, null);
			string text2 = "";
			if (!this.txtKeyword.Text.Trim().Equals(""))
			{
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append(base.modelAreaUser.ColumnPath + "|");
				foreach (object obj in listByVW.Tables[0].Rows)
				{
					DataRow dataRow = (DataRow)obj;
					string[] array = dataRow["columnPath"].ToString().Split(new char[]
					{
						'|'
					});
					string text3 = stringBuilder.ToString();
					foreach (string text4 in array)
					{
						if (!text4.Equals("1") && !text3.Contains("|" + text4 + "|"))
						{
							stringBuilder.Append(text4 + "|");
						}
					}
				}
				text2 = stringBuilder.ToString();
				if (text2.ToString().EndsWith("|"))
				{
					text2 = text2.Substring(0, text2.Length - 1);
				}
			}
			if (text2.Equals(""))
			{
				this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount("bm_areas", this._strWhere, null);
				this.gvAreas.DataSource = GetRecordByPageOrder.GetList("bm_areas", "columnId", this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, "*", this._strWhere, this._strOrderConditon, null);
			}
			else
			{
				this._strWhere = this._strWhere + " or (columnid in (" + text2.Replace("|", ",") + "))";
				this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount("bm_areas", this._strWhere, null);
				this.gvAreas.DataSource = GetRecordByPageOrder.GetList("bm_areas", "columnId", this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, "*", this._strWhere, this._strOrderConditon, null);
			}
			this.gvAreas.DataBind();
		}

		// Token: 0x060003F6 RID: 1014 RVA: 0x000455F4 File Offset: 0x000437F4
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
			string strWhere = this._strWhere;
			this._strWhere = string.Concat(new string[]
			{
				strWhere,
				" and (columnId=",
				base.modelAreaUser.ColumnID.ToString(),
				" or  columnpath like '",
				base.modelAreaUser.ColumnPath,
				"|%')"
			});
			if (!this.txtKeyword.Text.Trim().Equals(""))
			{
				this._strWhere = this._strWhere + " and areaName like '%" + this.txtKeyword.Text + "%'";
			}
			if (!this.hdSchoolId.Value.Equals("0"))
			{
				this.modelArea = this.bllArea.GetModel(int.Parse(this.hdSchoolId.Value));
				if (this.modelArea != null)
				{
					string strWhere2 = this._strWhere;
					this._strWhere = string.Concat(new string[]
					{
						strWhere2,
						" and (columnId=",
						this.modelArea.ColumnID.ToString(),
						" or  columnpath like '",
						this.modelArea.ColumnPath,
						"|%')"
					});
				}
			}
			if (!this.ddlDepth.SelectedValue.Equals("0"))
			{
				this._strWhere = this._strWhere + " and columndepth<=" + this.ddlDepth.SelectedValue;
			}
		}

		// Token: 0x060003F7 RID: 1015 RVA: 0x00045828 File Offset: 0x00043A28
		protected void btnDel_Click(object sender, EventArgs e)
		{
			YunEdu.BLL.aspnet_Users aspnet_Users = new YunEdu.BLL.aspnet_Users();
			int num = 0;
			StringBuilder stringBuilder = new StringBuilder();
			this.lblMessage.Text = "";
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
						}
					}
				}
			}
			if (num == 0)
			{
				Type type = base.GetType();
				base.ClientScript.RegisterStartupScript(type, "No choose Error", "<script language=JavaScript>alert('请选择要操作的项目!');</script>");
			}
			this.lblMessage.Text = stringBuilder.ToString();
			this.BindGvSites();
		}

		// Token: 0x1700002C RID: 44
		// (get) Token: 0x060003F8 RID: 1016 RVA: 0x00045A74 File Offset: 0x00043C74
		private new string UserId
		{
			get
			{
				MembershipUser user = Membership.GetUser();
				if (user != null)
				{
					return user.ProviderUserKey.ToString();
				}
				return "00000000-0000-0000-0000-000000000000";
			}
		}

		// Token: 0x060003F9 RID: 1017 RVA: 0x00045A9B File Offset: 0x00043C9B
		protected void btnAdd_Click(object sender, EventArgs e)
		{
			base.Response.Redirect("teacher_infos/admin_bm_areas_edit.aspx?type=add");
		}

		// Token: 0x060003FA RID: 1018 RVA: 0x00045AB0 File Offset: 0x00043CB0
		protected void gvAreas_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			if (e.Row.RowType == DataControlRowType.DataRow)
			{
				DataRowView dataRowView = (DataRowView)e.Row.DataItem;
				HyperLink hyperLink = (HyperLink)e.Row.FindControl("HyperLink6");
				HyperLink hyperLink2 = (HyperLink)e.Row.FindControl("lnkSubSite");
				HyperLink hyperLink3 = (HyperLink)e.Row.FindControl("lnkJiGou");
				HyperLink hyperLink4 = (HyperLink)e.Row.FindControl("hlSiteTitle");
				HyperLink hyperLink5 = (HyperLink)e.Row.FindControl("hlAttrib");
				HyperLink hyperLink6 = (HyperLink)e.Row.FindControl("hlTeacher");
				Literal literal = (Literal)e.Row.FindControl("ltlIndent");
				CheckBox checkBox = (CheckBox)e.Row.FindControl("chkSiteId");
				CheckBox checkBox2 = (CheckBox)e.Row.FindControl("chkItem1");
				Label label = (Label)e.Row.FindControl("lblBMCount");
				Label label2 = (Label)e.Row.FindControl("lblLock");
				Label label3 = (Label)e.Row.FindControl("lblPwd");
				TextBox textBox = (TextBox)e.Row.FindControl("txtCusTomOrderId");
				if (GetRecordByPageOrder.GetCount("aspnet_Membership", "IsLockedOut=1 and userid in (select userid from aspnet_users where username='" + dataRowView["UserName"].ToString() + "')", DbHelperSQL.CommonConnection) == 1)
				{
					label2.Text = "锁定";
				}
				else
				{
					label2.Text = "";
				}
				hyperLink3.Visible = false;
				if (int.Parse(dataRowView["ColumnDepth"].ToString()) <= 3 && base.modelAreaUser.ColumnDepth <= int.Parse(dataRowView["ColumnDepth"].ToString()))
				{
					hyperLink3.Visible = true;
				}
				checkBox2.Visible = false;
				textBox.Visible = false;
				if (int.Parse(dataRowView["ColumnDepth"].ToString()) <= base.modelAreaUser.ColumnDepth)
				{
					label3.Text = "******";
					checkBox2.Visible = false;
					hyperLink6.Visible = false;
					textBox.Visible = false;
					hyperLink5.Visible = false;
					if (int.Parse(dataRowView["ColumnDepth"].ToString()) >= base.modelAreaUser.ColumnDepth)
					{
						hyperLink2.Visible = true;
						hyperLink6.Visible = true;
					}
					else
					{
						hyperLink2.Visible = false;
					}
				}
				else if (int.Parse(dataRowView["ColumnDepth"].ToString()) > base.modelAreaUser.ColumnDepth && int.Parse(dataRowView["ColumnDepth"].ToString()) >= 4)
				{
					checkBox2.Visible = true;
					textBox.Visible = true;
				}
				else if (base.User.IsInRole("Admin"))
				{
					checkBox2.Visible = true;
				}
				if (dataRowView["ColumnDepth"].ToString().ToLower().Equals("2"))
				{
					literal.Text = "&nbsp;&nbsp;<img src=\"images/facebook.png\" align=\"absmiddle\" style=\"padding:2px;height:16px;width:16px;\" />";
					hyperLink2.Text = "添加县区";
				}
				else if (dataRowView["ColumnDepth"].ToString().ToLower().Equals("1"))
				{
					literal.Text = "<img src=\"images/home.png\" align=\"absmiddle\" style=\"padding:2px;\" />";
					hyperLink2.Text = "添加地市";
					hyperLink2.Visible = false;
				}
				else if (dataRowView["ColumnDepth"].ToString().ToLower().Equals("3"))
				{
					literal.Text = "&nbsp;&nbsp;&nbsp;&nbsp;<img src=\"images/twitter.png\" align=\"absmiddle\" style=\"padding:2px;height:16px;width:16px;\" />";
					hyperLink2.Text = "添加学校";
				}
				else if (dataRowView["ColumnDepth"].ToString().ToLower().Equals("4"))
				{
					literal.Text = "&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<img src=\"images/docs.png\" align=\"absmiddle\" style=\"padding:2px;\" />";
					hyperLink2.Visible = false;
				}
				else if (dataRowView["ColumnDepth"].ToString().ToLower().Equals("5"))
				{
					literal.Text = "&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<img src=\"images/docs.png\" align=\"absmiddle\" style=\"padding:2px;\" />";
					hyperLink2.Visible = false;
				}
				e.Row.Attributes.Add("onmouseout", "this.style.backgroundColor=\"\"");
				e.Row.Attributes.Add("onmouseover", "this.style.backgroundColor=\"#eeeeee\"");
			}
		}

		// Token: 0x060003FB RID: 1019 RVA: 0x00045EF0 File Offset: 0x000440F0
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

		// Token: 0x060003FC RID: 1020 RVA: 0x00046030 File Offset: 0x00044230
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
							if (this.modelArea.ColumnDepth >= 4)
							{
								this.modelArea.ParentID = new int?(int.Parse(this.ddlAreaId.SelectedValue));
								this.modelArea.ColumnOrderId = -1;
								this.bllArea.UpdateColumn(this.modelArea);
								this.modelArea = this.bllArea.GetModel(this.modelArea.ColumnID);
								if (this.modelArea != null)
								{
									GetRecordByPageOrder.ExeSql("update UserInfos set columnPath='" + this.modelArea.ColumnPath + "' where columnId=" + this.modelArea.ColumnID.ToString(), null);
									GetRecordByPageOrder.ExeSql("update Train_Users set columnPath='" + this.modelArea.ColumnPath + "' where columnId=" + this.modelArea.ColumnID.ToString(), null);
								}
							}
							else
							{
								MessageBox.Show(this.Page, "请选择要转移的学校，不能选择县区！");
							}
						}
					}
				}
				this.BindGvSites();
				return;
			}
			MessageBox.Show(this.Page, "请选择目标县区！");
		}

		// Token: 0x060003FD RID: 1021 RVA: 0x00046228 File Offset: 0x00044428
		protected void btnMove_Click(object sender, EventArgs e)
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
						this.modelArea.ColumnOrderId = int.Parse(this.ddlToAreaId.SelectedValue);
						this.bllArea.UpdateColumn(this.modelArea);
						this.modelArea = this.bllArea.GetModel(this.modelArea.ColumnID);
					}
				}
			}
			this.BindGvSites();
		}

		// Token: 0x060003FE RID: 1022 RVA: 0x00046340 File Offset: 0x00044540
		protected void btnReOrder_Click(object sender, EventArgs e)
		{
			this.j = 0;
			this.ShowNodes(0);
			this.BindGvSites();
		}

		// Token: 0x060003FF RID: 1023 RVA: 0x00046358 File Offset: 0x00044558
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

		// Token: 0x06000400 RID: 1024 RVA: 0x0004641C File Offset: 0x0004461C
		protected void btnGB_Click(object sender, EventArgs e)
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
						this.modelArea.IsMB = false;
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

		// Token: 0x06000401 RID: 1025 RVA: 0x00046518 File Offset: 0x00044718
		protected void btnMB_Click(object sender, EventArgs e)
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
						this.modelArea.IsMB = true;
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

		// Token: 0x06000402 RID: 1026 RVA: 0x00046614 File Offset: 0x00044814
		protected void btnUnlock_Click(object sender, EventArgs e)
		{
			int num = 0;
			foreach (object obj in this.gvAreas.Rows)
			{
				GridViewRow gridViewRow = (GridViewRow)obj;
				CheckBox checkBox = (CheckBox)gridViewRow.FindControl("chkItem1");
				if (checkBox != null && checkBox.Checked)
				{
					num++;
					MembershipUser user = Membership.GetUser(new Guid(this.gvAreas.DataKeys[gridViewRow.RowIndex][3].ToString()));
					if (user != null)
					{
						user.UnlockUser();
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

		// Token: 0x06000403 RID: 1027 RVA: 0x000466EC File Offset: 0x000448EC
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.BindGvSites();
		}

		// Token: 0x06000404 RID: 1028 RVA: 0x000466F4 File Offset: 0x000448F4
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.BindGvSites();
		}

		// Token: 0x06000405 RID: 1029 RVA: 0x000466FC File Offset: 0x000448FC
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

		// Token: 0x06000406 RID: 1030 RVA: 0x00046838 File Offset: 0x00044A38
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

		// Token: 0x06000407 RID: 1031 RVA: 0x0004692C File Offset: 0x00044B2C
		protected void btnExport_Click(object sender, EventArgs e)
		{
			this.GetSqlWhere();
			this._strWhere = this._strWhere + " and  columnId<>" + base.modelAreaUser.ColumnID.ToString();
			DataSet listByVW = GetRecordByPageOrder.GetListByVW("bm_areas", 0, "areaName as 单位,username as 用户,AreaPwd as 密码,columnCount as 教师数", this._strWhere, this._strOrderConditon, null);
			DataTable dataTable = listByVW.Tables[0];
			if (dataTable.Rows.Count > 0)
			{
				string text = CodeTable.GetDirectoryTemp(this.modelAreaSelect.ColumnPath, base.UserName, CodeTable.FileType.files) + "/单位信息表" + DateTime.Now.ToString("yyyyMMddHHmmss") + ".xls";
				string rootPath = base.Server.MapPath("/");
				DataToExcel.ExportEasy(dataTable, "", text, rootPath);
				this.hlDownload.Text = "单位信息表下载地址，请点击链接地址或点击鼠标右键后选择<目标另存为>下载！";
				this.hlDownload.NavigateUrl = text;
				MessageBox.Show(this, "单位信息表生成成功，请点击按钮下的链接地址下载！");
				return;
			}
			MessageBox.Show(this, "没有单位信息！");
		}

		// Token: 0x06000408 RID: 1032 RVA: 0x00046A30 File Offset: 0x00044C30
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

		// Token: 0x06000409 RID: 1033 RVA: 0x00046B2C File Offset: 0x00044D2C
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

		// Token: 0x0600040A RID: 1034 RVA: 0x00046C28 File Offset: 0x00044E28
		protected void btnAddTrainManager_Click(object sender, EventArgs e)
		{
			this.lblMessage.Text = "";
			Random random = new Random();
			StringBuilder stringBuilder = new StringBuilder();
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
						if (this.modelArea.ColumnDepth <= 3)
						{
							MembershipUser user = Membership.GetUser("t" + this.modelArea.UserName);
							if (user != null)
							{
								stringBuilder.Append("<li style=\"color:red;\">" + user.UserName + "已经存在！</li>");
							}
							else
							{
								string text = random.Next(111111, 999999).ToString();
								MembershipUser membershipUser = Membership.CreateUser("t" + this.modelArea.UserName, text);
								Guid guid = new Guid(membershipUser.ProviderUserKey.ToString());
								Roles.AddUserToRole("t" + this.modelArea.UserName, "Visitors");
								if (GetRecordByPageOrder.GetCount("Other_Users", "UserNo='t" + this.modelArea.UserName + "'", null) == 0)
								{
									GetRecordByPageOrder.ExeSql(string.Concat(new object[]
									{
										"insert into Other_Users (userid,userno,username,userpwd,ColumnParh,ColumnDepth) values('",
										guid.ToString(),
										"','t",
										this.modelArea.UserName,
										"','",
										this.modelArea.AreaName,
										"','",
										text,
										"','",
										this.modelArea.ColumnPath,
										"',",
										this.modelArea.ColumnDepth,
										")"
									}), null);
								}
								stringBuilder.Append("<li style=\"color:red;\">t" + this.modelArea.UserName + "创建成功！</li>");
							}
						}
						else
						{
							MessageBox.Show(this.Page, "请选择要添加的县区级上的辖区！");
						}
					}
				}
			}
			this.BindGvSites();
		}

		// Token: 0x040007EB RID: 2027
		private YunEdu.BLL.BM_Areas bllArea = new YunEdu.BLL.BM_Areas();

		// Token: 0x040007EC RID: 2028
		private YunEdu.Model.BM_Areas modelArea = new YunEdu.Model.BM_Areas();

		// Token: 0x040007ED RID: 2029
		private YunEdu.BLL.UserInfos bllUserInfo = new YunEdu.BLL.UserInfos();

		// Token: 0x040007EE RID: 2030
		private YunEdu.Model.UserInfos modelUserInfo = new YunEdu.Model.UserInfos();

		// Token: 0x040007EF RID: 2031
		private YunEdu.Model.BM_Areas modelAreaSelect = new YunEdu.Model.BM_Areas();

		// Token: 0x040007F0 RID: 2032
		private string _strWhere = " 1=1 ";

		// Token: 0x040007F1 RID: 2033
		private string _strOrderConditon = "customOrderId asc,ColumnOrder asc";

		// Token: 0x040007F2 RID: 2034
		public int _pagesize = 20;

		// Token: 0x040007F3 RID: 2035
		public int _currentPageIndex = 1;

		// Token: 0x040007F4 RID: 2036
		private int j;

		// Token: 0x040007F5 RID: 2037
		protected HtmlForm form1;

		// Token: 0x040007F6 RID: 2038
		protected Panel pnlTips;

		// Token: 0x040007F7 RID: 2039
		protected Panel pnlOption;

		// Token: 0x040007F8 RID: 2040
		protected DropDownList S1;

		// Token: 0x040007F9 RID: 2041
		protected DropDownList S2;

		// Token: 0x040007FA RID: 2042
		protected DropDownList S3;

		// Token: 0x040007FB RID: 2043
		protected HiddenField hdSchoolId;

		// Token: 0x040007FC RID: 2044
		protected DropDownList ddlXingZhi;

		// Token: 0x040007FD RID: 2045
		protected DropDownList ddlIsLock;

		// Token: 0x040007FE RID: 2046
		protected DropDownList ddlIsDeleted;

		// Token: 0x040007FF RID: 2047
		protected DropDownList ddlDepth;

		// Token: 0x04000800 RID: 2048
		protected DropDownList ddlPageSize;

		// Token: 0x04000801 RID: 2049
		protected TextBox txtKeyword;

		// Token: 0x04000802 RID: 2050
		protected Button btnSearch;

		// Token: 0x04000803 RID: 2051
		protected GridView gvAreas;

		// Token: 0x04000804 RID: 2052
		protected Panel pnlAdmin;

		// Token: 0x04000805 RID: 2053
		protected AspNetPager AspNetPager1;

		// Token: 0x04000806 RID: 2054
		protected Button btnDel;

		// Token: 0x04000807 RID: 2055
		protected Button btnTransfer;

		// Token: 0x04000808 RID: 2056
		protected DropDownList ddlAreaId;

		// Token: 0x04000809 RID: 2057
		protected Button btnUnlock;

		// Token: 0x0400080A RID: 2058
		protected Button btnGB;

		// Token: 0x0400080B RID: 2059
		protected Button btnMB;

		// Token: 0x0400080C RID: 2060
		protected Button btnIsDelete;

		// Token: 0x0400080D RID: 2061
		protected Button btnIsDeleteNo;

		// Token: 0x0400080E RID: 2062
		protected Button btnMove;

		// Token: 0x0400080F RID: 2063
		protected DropDownList ddlToAreaId;

		// Token: 0x04000810 RID: 2064
		protected Button btnReOrder;

		// Token: 0x04000811 RID: 2065
		protected Button btnReCount;

		// Token: 0x04000812 RID: 2066
		protected Button btnCustomOrder;

		// Token: 0x04000813 RID: 2067
		protected Button btnExport;

		// Token: 0x04000814 RID: 2068
		protected Button btnAddTrainManager;

		// Token: 0x04000815 RID: 2069
		protected Label lblMessage;

		// Token: 0x04000816 RID: 2070
		protected HyperLink hlDownload;
	}
}
