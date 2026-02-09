using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Common.DEncrypt;
using YunEdu.Model;

namespace YunEdu.Web.Admin
{
	// Token: 0x020000B2 RID: 178
	public class admin_teachers_stat_ytm : AdminCommonJC
	{
		// Token: 0x06000494 RID: 1172 RVA: 0x00056E28 File Offset: 0x00055028
		protected void Page_Load(object sender, EventArgs e)
		{
			if (base.Request.QueryString["Id"] != null)
			{
				this._id = base.Request.QueryString["Id"].ToString();
			}
			if (base.Request.QueryString["areaColumnId"] != null)
			{
				this._areaColumnId = base.Request.QueryString["areaColumnId"].ToString();
				this.hdSchoolId.Value = this._areaColumnId;
			}
			if (this.hdSchoolId.Value.Equals("0"))
			{
				this.hdSchoolId.Value = base.modelAreaUser.ColumnID.ToString();
			}
			if (ConfigurationManager.AppSettings["OpenWebFileServer"].ToString().Equals("1"))
			{
				this._openWebFileServerUrl = ConfigurationManager.AppSettings["OpenWebFileServerUrl"].ToString();
			}
			this.GetArea();
			if (!this.Page.IsPostBack)
			{
				this.CheckBoxList1.DataTextField = "columnName";
				this.CheckBoxList1.DataValueField = "columnName";
				this.CheckBoxList1.DataSource = GetRecordByPageOrder.GetListByVW("Train_XueDuanColumns", 0, "columnName,columnId", "childNum=0", "columnOrder asc", null).Tables[0];
				this.CheckBoxList1.DataBind();
				if (base.Request.QueryString["columnId"] != null)
				{
					YunEdu.Model.BM_Areas bm_Areas = new YunEdu.Model.BM_Areas();
					bm_Areas = this.bllArea.GetModel(int.Parse(base.Request.QueryString["columnId"].ToString()));
					if (bm_Areas != null)
					{
						if (bm_Areas.ColumnDepth >= 4)
						{
							this.S3.SelectedValue = base.Request.QueryString["columnId"].ToString();
						}
						else if (bm_Areas.ColumnDepth == 3)
						{
							this.S2.SelectedValue = base.Request.QueryString["columnId"].ToString();
							this.S1.SelectedValue = bm_Areas.ParentID.ToString();
							this.bllArea.BindColumnList("ColumnDepth=4 and parentId=" + this.S2.SelectedValue + " and IsDelete=0 ", 2, this.S3, "", true, "请选择学校");
						}
						else
						{
							this.S1.SelectedValue = base.Request.QueryString["columnId"].ToString();
							this.bllArea.BindColumnList("ColumnDepth=3 and parentId=" + this.S1.SelectedValue + " and IsDelete=0 ", 2, this.S2, "", true, "请选择县区");
						}
						this.hdSchoolId.Value = bm_Areas.ColumnID.ToString();
					}
				}
				if (base.modelAreaUser.ColumnDepth > 3)
				{
					this.ddlXingZhi.Visible = false;
					this.S1.Visible = (this.S2.Visible = (this.S3.Visible = false));
				}
			}
		}

		// Token: 0x06000495 RID: 1173 RVA: 0x0005715C File Offset: 0x0005535C
		private void GetArea()
		{
			string columnPath;
			if (!base.IsPostBack)
			{
				columnPath = base.modelAreaUser.ColumnPath;
				this.hdSchoolId.Value = base.modelAreaUser.ColumnID.ToString();
				this.modelAreaSelect = this.bllArea.GetModel(int.Parse(this.hdSchoolId.Value));
			}
			else if (string.IsNullOrEmpty(this.hdSchoolId.Value))
			{
				columnPath = base.modelAreaUser.ColumnPath;
				this.hdSchoolId.Value = base.modelAreaUser.ColumnID.ToString();
				this.modelAreaSelect = this.bllArea.GetModel(int.Parse(this.hdSchoolId.Value));
			}
			else
			{
				this.modelAreaSelect = this.bllArea.GetModel(int.Parse(this.hdSchoolId.Value));
				if (this.modelAreaSelect == null)
				{
					return;
				}
				columnPath = this.modelAreaSelect.ColumnPath;
			}
			if (string.IsNullOrEmpty(columnPath))
			{
				return;
			}
			string[] array = columnPath.Split(new char[]
			{
				'|'
			});
			this.bllArea.BindAreaDropDown(this.S1, "", base.IsPostBack, "", "请选择市", "", false);
			this.bllArea.BindAreaDropDown(this.S2, "", base.IsPostBack, "", "请选择市", "", false);
			this.bllArea.BindAreaDropDown(this.S3, "", base.IsPostBack, "", "请选择市", "", false);
			this.bllArea.BindAreaDropDown(this.ddlChildSchool, "", base.IsPostBack, "", "请选择市", "", false);
			switch (array.Length)
			{
			case 1:
				this.bllArea.BindAreaDropDown(this.S1, array[0], base.IsPostBack, "", "请选择市", "", false);
				return;
			case 2:
				this.bllArea.BindAreaDropDown(this.S1, array[0], base.IsPostBack, array[1], "请选择市", "", false);
				this.bllArea.BindAreaDropDown(this.S2, array[1], base.IsPostBack, "", "请选择县区", "", false);
				return;
			case 3:
				this.bllArea.BindAreaDropDown(this.S1, array[0], base.IsPostBack, array[1], "请选择市", "", false);
				this.bllArea.BindAreaDropDown(this.S2, array[1], base.IsPostBack, array[2], "请选择县区", "", false);
				this.bllArea.BindAreaDropDown(this.S3, array[2], base.IsPostBack, "", "请选择学校", "", false);
				return;
			case 4:
				this.bllArea.BindAreaDropDown(this.S1, array[0], base.IsPostBack, array[1], "请选择市", "", false);
				this.bllArea.BindAreaDropDown(this.S2, array[1], base.IsPostBack, array[2], "请选择县区", "", false);
				this.bllArea.BindAreaDropDown(this.S3, array[2], base.IsPostBack, array[3], "请选择学校", "", false);
				this.bllArea.BindAreaDropDown(this.ddlChildSchool, array[3], base.IsPostBack, "", "请选择学校", "", false);
				if (this.ddlChildSchool.Items.Count > 1)
				{
					this.ddlChildSchool.Items.Insert(1, new ListItem(this.S3.SelectedItem.Text, array[3]));
					if (!string.IsNullOrEmpty(this.hdSchoolId.Value))
					{
						this.ddlChildSchool.SelectedValue = this.hdSchoolId.Value;
						return;
					}
				}
				break;
			case 5:
				this.bllArea.BindAreaDropDown(this.S1, array[0], base.IsPostBack, array[1], "请选择市", "", false);
				this.bllArea.BindAreaDropDown(this.S2, array[1], base.IsPostBack, array[2], "请选择县区", "", false);
				this.bllArea.BindAreaDropDown(this.S3, array[2], base.IsPostBack, array[3], "请选择学校", "", false);
				this.bllArea.BindAreaDropDown(this.ddlChildSchool, array[3], base.IsPostBack, array[4], "请选择附属学校", "", false);
				this.ddlChildSchool.Items.Insert(1, new ListItem(this.S3.SelectedItem.Text, array[3]));
				break;
			default:
				return;
			}
		}

		// Token: 0x06000496 RID: 1174 RVA: 0x00057620 File Offset: 0x00055820
		private void BindGridview(string strWhere)
		{
			string text = CodeTable.GetDirectoryTemp(base.modelAreaUser.ColumnPath, base.UserName, CodeTable.FileType.images) + "音体美统计结果" + DateTime.Now.ToString("yyyyMMddHHmmss") + ".xls";
			base.Server.MapPath(text);
			DataTable dataTable = new DataTable();
			string text2 = "";
			for (int i = 0; i < this.CheckBoxList1.Items.Count; i++)
			{
				if (this.CheckBoxList1.Items[i].Selected)
				{
					text2 = text2 + this.CheckBoxList1.Items[i].Value + ",";
				}
			}
			dataTable.Columns.Add("项目");
			dataTable.Columns.Add("在职教师数");
			string text3 = "issub=0 and columnId=" + this.modelAreaSelect.ColumnID.ToString();
			new ArrayList();
			ArrayList arrayList = new ArrayList();
			ArrayList arrayList2 = new ArrayList();
			foreach (string text4 in text2.Split(new char[]
			{
				','
			}))
			{
				if (!text4.Equals(""))
				{
					dataTable.Columns.Add(text4);
					arrayList.Add(0);
					arrayList2.Add(0);
				}
			}
			dataTable.Columns.Add("小计");
			foreach (object obj in this.bllArea.GetList(0, text3, "columnOrder asc").Tables[0].Rows)
			{
				DataRow dataRow = (DataRow)obj;
				DataRow dataRow2 = dataTable.NewRow();
				dataRow2["小计"] = 0;
				dataRow2[0] = dataRow["areaname"].ToString();
				dataRow2["在职教师数"] = GetRecordByPageOrder.GetCount("UserInfos", string.Concat(new string[]
				{
					" userstatus=0  and (columnId=",
					dataRow["columnId"].ToString(),
					" or columnPath like '",
					dataRow["columnPath"].ToString(),
					"|%')",
					strWhere
				}), null);
				int num = 0;
				foreach (string text5 in text2.Split(new char[]
				{
					','
				}))
				{
					if (!text5.Equals(""))
					{
						if (text5.Equals("幼儿园"))
						{
							arrayList[num] = GetRecordByPageOrder.GetCount("UserInfos", string.Concat(new string[]
							{
								" userstatus=0 and userid in (select userid from UserInfos_Teacher where  CurrentTeachingPeriod='",
								text5,
								"') and (columnId=",
								dataRow["columnId"].ToString(),
								" or columnPath like '",
								dataRow["columnPath"].ToString(),
								"|%')",
								strWhere
							}), null);
						}
						else
						{
							arrayList[num] = GetRecordByPageOrder.GetCount("UserInfos", string.Concat(new string[]
							{
								" userstatus=0 and   TeachingSubject like '%",
								text5,
								"%' and (columnId=",
								dataRow["columnId"].ToString(),
								" or columnPath like '",
								dataRow["columnPath"].ToString(),
								"|%')",
								strWhere
							}), null);
						}
						dataRow2[text5] = arrayList[num];
						arrayList2[num] = int.Parse(arrayList2[num].ToString()) + int.Parse(arrayList[num].ToString());
						num++;
					}
				}
				int num2 = 0;
				foreach (string text6 in text2.Split(new char[]
				{
					','
				}))
				{
					if (!text6.Equals(""))
					{
						dataRow2["小计"] = int.Parse(dataRow2["小计"].ToString()) + int.Parse(arrayList[num2].ToString());
						num2++;
					}
				}
				dataTable.Rows.Add(dataRow2);
			}
			DataRow dataRow3 = dataTable.NewRow();
			int num3 = 0;
			foreach (string text7 in text2.Split(new char[]
			{
				','
			}))
			{
				if (!text7.Equals(""))
				{
					this.AllSum += int.Parse(arrayList2[num3].ToString());
					num3++;
				}
			}
			dataRow3[0] = "合计";
			int num4 = 0;
			foreach (string text8 in text2.Split(new char[]
			{
				','
			}))
			{
				if (!text8.Equals(""))
				{
					dataRow3[text8] = int.Parse(arrayList2[num4].ToString());
					num4++;
				}
			}
			dataRow3["小计"] = this.AllSum;
			dataTable.Rows.Add(dataRow3);
			if (this.chxIsGraphic.Checked)
			{
				if (dataTable.Columns.IndexOf("小计") > 0)
				{
					dataTable.Columns.Remove("小计");
				}
				if (dataTable.Columns.IndexOf("在职教师数") > 0)
				{
					dataTable.Columns.Remove("在职教师数");
				}
				if (dataTable.Rows[dataTable.Rows.Count - 1]["项目"].ToString() == "合计")
				{
					dataTable.Rows.RemoveAt(dataTable.Rows.Count - 1);
				}
				this.container.Visible = true;
				this.GridView1.Style["display"] = "none";
			}
			else
			{
				this.GridView1.Style["display"] = "table";
				this.container.Visible = false;
			}
			this.GridView1.DataSource = dataTable;
			this.GridView1.DataBind();
			if (dataTable.Rows.Count > 0)
			{
				if (!strWhere.Equals("") && this.modelAreaSelect.ColumnID != base.modelAreaUser.ColumnID)
				{
					text = CodeTable.GetDirectoryTemp(this.modelAreaSelect.ColumnPath, base.UserName, CodeTable.FileType.files) + "音体美统计结果" + DateTime.Now.ToString("yyyyMMddHHmmss") + ".xls";
				}
				dataTable = dataTable.DefaultView.ToTable();
				string rootPath = base.Server.MapPath("/");
				DataToExcel.ExportEasy(dataTable, "", text, rootPath);
				this.hlDownload.Text = "音体美统计结果下载地址，请点击链接地址或点击鼠标右键后选择<目标另存为>下载";
				this.hlDownload.NavigateUrl = text;
			}
		}

		// Token: 0x06000497 RID: 1175 RVA: 0x00057DE0 File Offset: 0x00055FE0
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.BindGridview(this.GetStrWhere());
		}

		// Token: 0x06000498 RID: 1176 RVA: 0x00057DF0 File Offset: 0x00055FF0
		private string GetStrWhere()
		{
			if (this.DDLSex.SelectedValue != "-1")
			{
				this.strWhere = this.strWhere + " and Sex = '" + this.DDLSex.SelectedValue + "'";
			}
			if (this.ddlTj.SelectedValue != "-1")
			{
				this.strWhere = this.strWhere + " and IsPassSchool=1 and userid in (select userid from userinfos_teacher where IsSuperTeacher=" + this.ddlTj.SelectedValue + ")";
			}
			if (this.ddlXingZhi.SelectedValue != "-1")
			{
				this.strWhere = this.strWhere + " and IsMinBan=" + this.ddlXingZhi.SelectedValue;
			}
			return this.strWhere;
		}

		// Token: 0x06000499 RID: 1177 RVA: 0x00057EB5 File Offset: 0x000560B5
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.BindGridview(this.GetStrWhere());
		}

		// Token: 0x0600049A RID: 1178 RVA: 0x00057EC3 File Offset: 0x000560C3
		protected void ddlHeaderXueKe_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.BindGridview(this.GetStrWhere());
		}

		// Token: 0x0600049B RID: 1179 RVA: 0x00057ED1 File Offset: 0x000560D1
		protected void DDLStatus_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.BindGridview(this.GetStrWhere());
		}

		// Token: 0x0600049C RID: 1180 RVA: 0x00057EDF File Offset: 0x000560DF
		protected void ddlEliteTeacher_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.BindGridview(this.GetStrWhere());
		}

		// Token: 0x0600049D RID: 1181 RVA: 0x00057EED File Offset: 0x000560ED
		protected void DDLSex_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.BindGridview(this.GetStrWhere());
		}

		// Token: 0x0600049E RID: 1182 RVA: 0x00057EFC File Offset: 0x000560FC
		protected void GridView1_RowEditing(object sender, GridViewEditEventArgs e)
		{
			base.Response.Redirect(string.Concat(new string[]
			{
				"admin_UserInfo_show.aspx?id=",
				this.GridView1.DataKeys[e.NewEditIndex].Value.ToString(),
				"&returnurl=",
				base.Request.Url.ToString(),
				"&strwhere=",
				DESEncrypt.Encrypt(this.GetStrWhere())
			}));
		}

		// Token: 0x0600049F RID: 1183 RVA: 0x00057F80 File Offset: 0x00056180
		private string GetUserRole()
		{
			string result = "";
			if (base.User.IsInRole("Visitors"))
			{
				result = "Visitors";
			}
			if (base.User.IsInRole("Teacher"))
			{
				result = "Teacher";
			}
			if (base.User.IsInRole("SchoolAdmin"))
			{
				result = "SchoolAdmin";
			}
			if (base.User.IsInRole("CountyAdmin"))
			{
				result = "CountyAdmin";
			}
			if (base.User.IsInRole("CityAdmin"))
			{
				result = "CityAdmin";
			}
			if (base.User.IsInRole("ProvinceAdmin"))
			{
				result = "ProvinceAdmin";
			}
			if (base.User.IsInRole("Administrator"))
			{
				result = "Administrator";
			}
			return result;
		}

		// Token: 0x060004A0 RID: 1184 RVA: 0x0005803C File Offset: 0x0005623C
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
				}
				return false;
			}
			return !role.Equals("Teacher");
		}

		// Token: 0x060004A1 RID: 1185 RVA: 0x00058122 File Offset: 0x00056322
		protected void GridView1_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			if (e.Row.RowType == DataControlRowType.DataRow)
			{
				DataRowView dataRowView = (DataRowView)e.Row.DataItem;
			}
		}

		// Token: 0x04000947 RID: 2375
		private YunEdu.Model.BM_Areas modelAreaSelect = new YunEdu.Model.BM_Areas();

		// Token: 0x04000948 RID: 2376
		private YunEdu.BLL.BM_Areas bllArea = new YunEdu.BLL.BM_Areas();

		// Token: 0x04000949 RID: 2377
		private YunEdu.BLL.UserInfos bllUserInfo = new YunEdu.BLL.UserInfos();

		// Token: 0x0400094A RID: 2378
		private YunEdu.Model.UserInfos modelUserInfo = new YunEdu.Model.UserInfos();

		// Token: 0x0400094B RID: 2379
		private YunEdu.BLL.Other_Users bllother = new YunEdu.BLL.Other_Users();

		// Token: 0x0400094C RID: 2380
		private YunEdu.Model.Other_Users modelother = new YunEdu.Model.Other_Users();

		// Token: 0x0400094D RID: 2381
		private YunEdu.BLL.Train_Infos bllTrainInfo = new YunEdu.BLL.Train_Infos();

		// Token: 0x0400094E RID: 2382
		private YunEdu.Model.Train_Infos modelTrainInfo = new YunEdu.Model.Train_Infos();

		// Token: 0x0400094F RID: 2383
		private YunEdu.BLL.UserInfo_KaoHes bllKaoHe = new YunEdu.BLL.UserInfo_KaoHes();

		// Token: 0x04000950 RID: 2384
		private YunEdu.Model.UserInfo_KaoHes modelKaoHe = new YunEdu.Model.UserInfo_KaoHes();

		// Token: 0x04000951 RID: 2385
		private YunEdu.BLL.Train_Users bllTrainUser = new YunEdu.BLL.Train_Users();

		// Token: 0x04000952 RID: 2386
		private YunEdu.BLL.Site_Dictionary bllDictionary = new YunEdu.BLL.Site_Dictionary();

		// Token: 0x04000953 RID: 2387
		private IList<YunEdu.Model.Site_Dictionary> dicts;

		// Token: 0x04000954 RID: 2388
		private string _id = "";

		// Token: 0x04000955 RID: 2389
		private string _openWebFileServerUrl = "";

		// Token: 0x04000956 RID: 2390
		private string _areaColumnId = "0";

		// Token: 0x04000957 RID: 2391
		private string strWhere = "";

		// Token: 0x04000958 RID: 2392
		public int AllSum;

		// Token: 0x04000959 RID: 2393
		protected HtmlForm form1;

		// Token: 0x0400095A RID: 2394
		protected DropDownList ddlPageSize;

		// Token: 0x0400095B RID: 2395
		protected DropDownList S1;

		// Token: 0x0400095C RID: 2396
		protected DropDownList S2;

		// Token: 0x0400095D RID: 2397
		protected DropDownList S3;

		// Token: 0x0400095E RID: 2398
		protected DropDownList ddlChildSchool;

		// Token: 0x0400095F RID: 2399
		protected HiddenField hdSchoolId;

		// Token: 0x04000960 RID: 2400
		protected DropDownList ddlTj;

		// Token: 0x04000961 RID: 2401
		protected DropDownList DDLSex;

		// Token: 0x04000962 RID: 2402
		protected DropDownList ddlXingZhi;

		// Token: 0x04000963 RID: 2403
		protected CheckBoxList CheckBoxList1;

		// Token: 0x04000964 RID: 2404
		protected CheckBox chxIsGraphic;

		// Token: 0x04000965 RID: 2405
		protected Button btnSearch;

		// Token: 0x04000966 RID: 2406
		protected GridView GridView1;

		// Token: 0x04000967 RID: 2407
		protected HtmlGenericControl container;

		// Token: 0x04000968 RID: 2408
		protected HyperLink hlDownload;

		// Token: 0x04000969 RID: 2409
		protected Label lblMessage;
	}
}
