using System;
using System.Data;
using System.Linq;
using System.Text;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using OA.BLL;
using OA.Model;
using Wuqi.Webdiyer;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.DBUtility;
using YunEdu.Model;

namespace OA.Web.oa.Admin.UserGroup
{
	// Token: 0x020000AD RID: 173
	public class UserGroup_list : AdminCommonJC
	{
		// Token: 0x0600038D RID: 909 RVA: 0x000437B8 File Offset: 0x000419B8
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.IsPostBack)
			{
				this.BindData();
			}
		}

		// Token: 0x0600038E RID: 910 RVA: 0x000437C8 File Offset: 0x000419C8
		protected override void OnLoadComplete(EventArgs e)
		{
			base.OnLoadComplete(e);
			base.InitControlAuthority(this);
		}

		// Token: 0x0600038F RID: 911 RVA: 0x000437D8 File Offset: 0x000419D8
		private string GetWhere()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendFormat(" (a.ColumnID={0} and Creator='{1}' or IsDefault=1)", base.modelAreaUser.ColumnID, base.UserId, Guid.Empty);
			if (!string.IsNullOrEmpty(this.txtSearch.Text.Trim()))
			{
				stringBuilder.AppendFormat(" and a.GroupName like '{0}%'", DataSecurity.FilteSQLStr(this.txtSearch.Text.Trim()));
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06000390 RID: 912 RVA: 0x00043858 File Offset: 0x00041A58
		private void BindData()
		{
			string where = this.GetWhere();
			this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount("UserGroup a", where, DbHelperSQL.CommonConnection);
			DataSet list = GetRecordByPageOrder.GetList("UserGroup a", this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, "a.*", where, "a.IsSystem desc,a.IsDefault desc,a.OrderId", DbHelperSQL.CommonConnection);
			if (base.RoleLevel.Contains(1.ToString()) || base.RoleLevel.Contains(2.ToString()) || base.RoleLevel.Contains(3.ToString()))
			{
				this.gvGroups.Columns[1].Visible = true;
			}
			else
			{
				this.gvGroups.Columns[1].Visible = false;
			}
			this.gvGroups.DataSource = list;
			this.gvGroups.DataBind();
		}

		// Token: 0x06000391 RID: 913 RVA: 0x00043942 File Offset: 0x00041B42
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.BindData();
		}

		// Token: 0x06000392 RID: 914 RVA: 0x0004394A File Offset: 0x00041B4A
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.BindData();
		}

		// Token: 0x06000393 RID: 915 RVA: 0x00043954 File Offset: 0x00041B54
		protected void btnDel_Click(object sender, EventArgs e)
		{
			int num = 0;
			int num2 = 0;
			this.bll_application.GetApplicationId("/");
			foreach (object obj in this.gvGroups.Rows)
			{
				GridViewRow gridViewRow = (GridViewRow)obj;
				CheckBox checkBox = (CheckBox)gridViewRow.FindControl("chkItem1");
				if (checkBox != null && checkBox.Checked)
				{
					num2++;
					OA.Model.UserGroup model = this.bll_group.GetModel(new Guid(this.gvGroups.DataKeys[gridViewRow.RowIndex][0].ToString()));
					if (model != null)
					{
						DataSet listByGroupId = this.bll_userGroup_detail.GetListByGroupId(model.Id);
						if (listByGroupId != null && listByGroupId.Tables.Count > 0 && listByGroupId.Tables[0].Rows.Count > 0)
						{
							foreach (object obj2 in listByGroupId.Tables[0].Rows)
							{
								DataRow dataRow = (DataRow)obj2;
								new Guid(dataRow["UserId"].ToString());
								OA.Model.UserGroup_detail model2 = this.bll_userGroup_detail.GetModel(new Guid(dataRow["Id"].ToString()));
								if (model2 != null)
								{
									if (model.IsDefault)
									{
										DataTable dataTable = this.bll_userGroup_detail.GetList(" UserId='" + model2.UserId + "'").Tables[0];
										int num3 = 0;
										if (dataTable.Rows.Count > 0)
										{
											for (int i = 0; i < dataTable.Rows.Count; i++)
											{
												string strWhere = string.Format(" Id='{0}' and IsSystem=1", dataTable.Rows[i]["GroupId"].ToString());
												DataTable dataTable2 = this.bll_group.GetList(strWhere).Tables[0];
												if (dataTable2.Rows.Count > 0)
												{
													num3++;
												}
											}
										}
										if (num3 < 2)
										{
											string roleName = "";
											if (model.RoleLevel.Value == 3)
											{
												roleName = "xianshouwen";
											}
											if (model.RoleLevel.Value == 4)
											{
												roleName = "xiaoshouwen";
											}
											YunEdu.Model.aspnet_Roles model3 = this.bll_roles.GetModel(roleName, model2.ColumnID.Value);
											if (model3 != null && this.bll_usersInRoles.Exists(model2.UserId, model3.RoleName, model2.ColumnID.Value))
											{
												this.bll_usersInRoles.Delete(model2.UserId, model3.RoleId, model2.ColumnID.Value);
											}
										}
									}
									if (!this.bll_userGroup_detail.Delete(model2.Id))
									{
										num++;
									}
								}
							}
						}
						if (!this.bll_group.Delete(model.Id))
						{
							num++;
						}
					}
				}
			}
			if (num2 == 0)
			{
				MessageBox.Show(this, "请选择要删除的记录！");
				return;
			}
			if (num == 0)
			{
				MessageBox.Show(this, "删除成功！");
			}
			else
			{
				MessageBox.Show(this, "删除失败！");
			}
			this.BindData();
		}

		// Token: 0x06000394 RID: 916 RVA: 0x00043D3C File Offset: 0x00041F3C
		protected void btnInitGroup_Click(object sender, EventArgs e)
		{
			decimal d = decimal.Parse(base.RoleLevel.Min<string>());
			if (d == 3m)
			{
				int num = 0;
				string empty = string.Empty;
				OA.Model.UserGroup userGroup = new OA.Model.UserGroup();
				string[] array = new string[]
				{
					"全县学校",
					"直属学校",
					"小学",
					"初级中学",
					"九年一贯制",
					"完全中学",
					"高级中学",
					"职业学校",
					"幼儿园",
					"局机关",
					"局股室负责人"
				};
				string[] array2 = new string[]
				{
					"",
					"",
					"211",
					"311",
					"3",
					"341",
					"342",
					"321",
					"111"
				};
				int[] array3 = new int[]
				{
					1,
					2,
					3,
					4,
					5,
					6,
					7,
					8,
					9,
					10,
					11
				};
				string s = base.modelAreaUser.ColumnID.ToString();
				this.modelArea = this.bllArea.GetModel(int.Parse(s));
				for (int i = 0; i < array.Length; i++)
				{
					userGroup = new OA.Model.UserGroup();
					userGroup.ColumnID = new int?(this.modelArea.ColumnID);
					userGroup.ColumnPath = this.modelArea.ColumnPath;
					userGroup.GroupName = array[i];
					userGroup.Creator = Guid.Empty;
					userGroup.IsDefault = true;
					userGroup.IsSystem = true;
					userGroup.EduTypeCode = "";
					userGroup.OrderId = new int?(array3[i]);
					switch (i)
					{
					case 9:
					case 10:
						userGroup.RoleLevel = new int?(3);
						break;
					default:
						userGroup.RoleLevel = new int?(4);
						userGroup.EduTypeCode = array2[i];
						break;
					}
					string strWhere = string.Format(" ColumnID={0} and GroupName='{1}' and RoleLevel='{2}' and Creator='{3}' and EduTypeCode='{4}' and IsDefault='{5}'", new object[]
					{
						userGroup.ColumnID,
						userGroup.GroupName,
						userGroup.RoleLevel,
						userGroup.Creator,
						userGroup.EduTypeCode,
						userGroup.IsDefault
					});
					DataTable dataTable = this.bll_group.GetList(-1, strWhere, "Id").Tables[0];
					if (dataTable.Rows.Count == 0)
					{
						num++;
						this.bll_group.Add(userGroup);
					}
				}
				if (num > 0)
				{
					MessageBox.ResponseScript(this, "refresh(\"添加成功！\")");
					return;
				}
				MessageBox.ResponseScript(this, "refresh(\"已经存在12个默认分组！\")");
			}
		}

		// Token: 0x06000395 RID: 917 RVA: 0x0004400C File Offset: 0x0004220C
		protected void gvGroups_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			if (e.Row.RowType == DataControlRowType.DataRow)
			{
				DataRowView dataRowView = e.Row.DataItem as DataRowView;
				Label label = e.Row.FindControl("lblAreaName") as Label;
				Label label2 = e.Row.FindControl("lblGroupType") as Label;
				if ((base.RoleLevel.Contains(1.ToString()) || base.RoleLevel.Contains(2.ToString()) || base.RoleLevel.Contains(3.ToString())) && dataRowView != null && dataRowView["ColumnID"] != null && !string.IsNullOrEmpty(dataRowView["ColumnID"].ToString()))
				{
					label.Text = this.bllArea.GetModel(int.Parse(dataRowView["ColumnID"].ToString())).AreaName;
				}
				if (dataRowView != null && dataRowView["ColumnID"] != null && !string.IsNullOrEmpty(dataRowView["ColumnID"].ToString()))
				{
					DataTable dataTable = new YunEdu.BLL.Site_Dictionary().GetList(" DictTypeId=32 and DictValue='" + dataRowView["EduTypeCode"].ToString() + "' ").Tables[0];
					if (dataTable.Rows.Count > 0)
					{
						label2.Text = dataTable.Rows[0]["DictText"].ToString();
					}
				}
				if (dataRowView != null && dataRowView["OrderId"].ToString() != "" && (int)dataRowView["OrderId"] >= 1 && (int)dataRowView["OrderId"] <= 11)
				{
					HyperLink hyperLink = e.Row.FindControl("hlEdit") as HyperLink;
					hyperLink.Visible = false;
				}
				if (dataRowView != null && dataRowView["Creator"].ToString() != base.UserId)
				{
					HyperLink hyperLink2 = e.Row.FindControl("hlEdit") as HyperLink;
					hyperLink2.Visible = false;
				}
			}
		}

		// Token: 0x0400086B RID: 2155
		private YunEdu.Model.BM_Areas modelArea = new YunEdu.Model.BM_Areas();

		// Token: 0x0400086C RID: 2156
		private YunEdu.BLL.BM_Areas bllArea = new YunEdu.BLL.BM_Areas();

		// Token: 0x0400086D RID: 2157
		private OA.BLL.aspnet_Membership bll_membership = new OA.BLL.aspnet_Membership();

		// Token: 0x0400086E RID: 2158
		private OA.BLL.UserGroup bll_group = new OA.BLL.UserGroup();

		// Token: 0x0400086F RID: 2159
		private OA.BLL.UserGroup_detail bll_userGroup_detail = new OA.BLL.UserGroup_detail();

		// Token: 0x04000870 RID: 2160
		private OA.BLL.aspnet_Applications bll_application = new OA.BLL.aspnet_Applications();

		// Token: 0x04000871 RID: 2161
		private YunEdu.BLL.aspnet_UsersInRoles bll_usersInRoles = new YunEdu.BLL.aspnet_UsersInRoles();

		// Token: 0x04000872 RID: 2162
		private YunEdu.BLL.aspnet_Roles bll_roles = new YunEdu.BLL.aspnet_Roles();

		// Token: 0x04000873 RID: 2163
		private YunEdu.BLL.JC_SchoolInfos bll_School = new YunEdu.BLL.JC_SchoolInfos();

		// Token: 0x04000874 RID: 2164
		protected HtmlForm form1;

		// Token: 0x04000875 RID: 2165
		protected Panel pnlAdminTop;

		// Token: 0x04000876 RID: 2166
		protected TextBox txtSearch;

		// Token: 0x04000877 RID: 2167
		protected Button btnSearch;

		// Token: 0x04000878 RID: 2168
		protected GridView gvGroups;

		// Token: 0x04000879 RID: 2169
		protected Panel pnlPage;

		// Token: 0x0400087A RID: 2170
		protected AspNetPager AspNetPager1;

		// Token: 0x0400087B RID: 2171
		protected Panel pnlButtons;

		// Token: 0x0400087C RID: 2172
		protected Button btnDel;

		// Token: 0x0400087D RID: 2173
		protected HtmlInputButton btnAdd;

		// Token: 0x0400087E RID: 2174
		protected Button btnInitGroup;
	}
}
