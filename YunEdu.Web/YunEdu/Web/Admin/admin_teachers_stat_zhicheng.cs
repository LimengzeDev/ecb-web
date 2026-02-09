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
	// Token: 0x020000B3 RID: 179
	public class admin_teachers_stat_zhicheng : AdminCommonJC
	{
		// Token: 0x060004A3 RID: 1187 RVA: 0x00058208 File Offset: 0x00056408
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
				this.BindGridview(this.GetStrWhere());
			}
		}

		// Token: 0x060004A4 RID: 1188 RVA: 0x000584EC File Offset: 0x000566EC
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

		// Token: 0x060004A5 RID: 1189 RVA: 0x000589B0 File Offset: 0x00056BB0
		private void BindGridview(string strWhere)
		{
			string text = CodeTable.GetDirectoryTemp(base.modelAreaUser.ColumnPath, base.UserName, CodeTable.FileType.images) + "职称统计结果" + DateTime.Now.ToString("yyyyMMddHHmmss") + ".xls";
			base.Server.MapPath(text);
			DataTable dataTable = new DataTable();
			string text2 = "";
			dataTable.Columns.Add("项目");
			text2 = "issub=0 and columnId=" + this.modelAreaSelect.ColumnID.ToString();
			new ArrayList();
			ArrayList arrayList = new ArrayList();
			ArrayList arrayList2 = new ArrayList();
			foreach (object obj in GetRecordByPageOrder.GetListByVW("Site_Dictionary", 0, "dictText,DictValue", "dicttypeId=9", "dictvalue asc", null).Tables[0].Rows)
			{
				DataRow dataRow = (DataRow)obj;
				dataTable.Columns.Add(dataRow["dictText"].ToString());
				arrayList.Add(0);
				arrayList2.Add(0);
			}
			dataTable.Columns.Add("小计");
			foreach (object obj2 in this.bllArea.GetList(0, text2, "columnOrder asc").Tables[0].Rows)
			{
				DataRow dataRow2 = (DataRow)obj2;
				DataRow dataRow3 = dataTable.NewRow();
				dataRow3["小计"] = 0;
				dataRow3[0] = dataRow2["areaname"].ToString();
				int num = 0;
				foreach (object obj3 in GetRecordByPageOrder.GetListByVW("Site_Dictionary", 0, "dictText,DictValue", "dicttypeId=9", "dictvalue asc", null).Tables[0].Rows)
				{
					DataRow dataRow4 = (DataRow)obj3;
					arrayList[num] = GetRecordByPageOrder.GetCount("UserInfos", string.Concat(new string[]
					{
						" userstatus=0 and userid in (select userid from UserInfos_Teacher where  pinjobttileId=",
						dataRow4["dictvalue"].ToString(),
						") and (columnId=",
						dataRow2["columnId"].ToString(),
						" or columnPath like '",
						dataRow2["columnPath"].ToString(),
						"|%')",
						strWhere
					}), null);
					dataRow3[dataRow4["dictText"].ToString()] = arrayList[num];
					arrayList2[num] = int.Parse(arrayList2[num].ToString()) + int.Parse(arrayList[num].ToString());
					num++;
				}
				int num2 = 0;
				foreach (object obj4 in GetRecordByPageOrder.GetListByVW("Site_Dictionary", 0, "dictText,DictValue", "dicttypeId=9", "dictvalue asc", null).Tables[0].Rows)
				{
					DataRow dataRow5 = (DataRow)obj4;
					dataRow3["小计"] = int.Parse(dataRow3["小计"].ToString()) + int.Parse(arrayList[num2].ToString());
					num2++;
				}
				dataTable.Rows.Add(dataRow3);
			}
			DataRow dataRow6 = dataTable.NewRow();
			int num3 = 0;
			foreach (object obj5 in GetRecordByPageOrder.GetListByVW("Site_Dictionary", 0, "dictText,DictValue", "dicttypeId=9", "dictvalue asc", null).Tables[0].Rows)
			{
				DataRow dataRow7 = (DataRow)obj5;
				this.AllSum += int.Parse(arrayList2[num3].ToString());
				num3++;
			}
			dataRow6[0] = "合计";
			int num4 = 0;
			foreach (object obj6 in GetRecordByPageOrder.GetListByVW("Site_Dictionary", 0, "dictText,DictValue", "dicttypeId=9", "dictvalue asc", null).Tables[0].Rows)
			{
				DataRow dataRow8 = (DataRow)obj6;
				dataRow6[dataRow8["dictText"].ToString()] = int.Parse(arrayList2[num4].ToString());
				num4++;
			}
			dataRow6["小计"] = this.AllSum;
			int count = GetRecordByPageOrder.GetCount("UserInfos", string.Concat(new object[]
			{
				" userstatus=0 and userid in (select userid from UserInfos_Teacher where  pinjobttileId in(1,5,6,9,13,17,21,25,26,18)) and (columnId=",
				this.modelAreaSelect.ColumnID,
				" or columnPath like '",
				this.modelAreaSelect.ColumnPath,
				"|%')",
				strWhere
			}), null);
			this.Title = "  中级及以上职称占比" + Math.Round((double)count * 100.0 / (double)this.AllSum, 2) + "%";
			dataTable.Rows.Add(dataRow6);
			if (this.chxIsGraphic.Checked)
			{
				if (dataTable.Columns.IndexOf("小计") > 0)
				{
					dataTable.Columns.Remove("小计");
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
					text = CodeTable.GetDirectoryTemp(this.modelAreaSelect.ColumnPath, base.UserName, CodeTable.FileType.files) + "职称统计结果" + DateTime.Now.ToString("yyyyMMddHHmmss") + ".xls";
				}
				dataTable = dataTable.DefaultView.ToTable();
				string rootPath = base.Server.MapPath("/");
				DataToExcel.ExportEasy(dataTable, "", text, rootPath);
				this.hlDownload.Text = "职称统计结果下载地址，请点击链接地址或点击鼠标右键后选择<目标另存为>下载";
				this.hlDownload.NavigateUrl = text;
			}
		}

		// Token: 0x060004A6 RID: 1190 RVA: 0x000591B8 File Offset: 0x000573B8
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.BindGridview(this.GetStrWhere());
		}

		// Token: 0x060004A7 RID: 1191 RVA: 0x000591C8 File Offset: 0x000573C8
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

		// Token: 0x060004A8 RID: 1192 RVA: 0x0005928D File Offset: 0x0005748D
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.BindGridview(this.GetStrWhere());
		}

		// Token: 0x060004A9 RID: 1193 RVA: 0x0005929B File Offset: 0x0005749B
		protected void ddlHeaderXueKe_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.BindGridview(this.GetStrWhere());
		}

		// Token: 0x060004AA RID: 1194 RVA: 0x000592A9 File Offset: 0x000574A9
		protected void DDLStatus_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.BindGridview(this.GetStrWhere());
		}

		// Token: 0x060004AB RID: 1195 RVA: 0x000592B7 File Offset: 0x000574B7
		protected void ddlEliteTeacher_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.BindGridview(this.GetStrWhere());
		}

		// Token: 0x060004AC RID: 1196 RVA: 0x000592C5 File Offset: 0x000574C5
		protected void DDLSex_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.BindGridview(this.GetStrWhere());
		}

		// Token: 0x060004AD RID: 1197 RVA: 0x000592D4 File Offset: 0x000574D4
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

		// Token: 0x060004AE RID: 1198 RVA: 0x00059358 File Offset: 0x00057558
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

		// Token: 0x060004AF RID: 1199 RVA: 0x00059414 File Offset: 0x00057614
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

		// Token: 0x060004B0 RID: 1200 RVA: 0x000594FA File Offset: 0x000576FA
		protected void GridView1_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			if (e.Row.RowType == DataControlRowType.DataRow)
			{
				DataRowView dataRowView = (DataRowView)e.Row.DataItem;
			}
		}

		// Token: 0x0400096A RID: 2410
		private YunEdu.Model.BM_Areas modelAreaSelect = new YunEdu.Model.BM_Areas();

		// Token: 0x0400096B RID: 2411
		private YunEdu.BLL.BM_Areas bllArea = new YunEdu.BLL.BM_Areas();

		// Token: 0x0400096C RID: 2412
		private YunEdu.BLL.UserInfos bllUserInfo = new YunEdu.BLL.UserInfos();

		// Token: 0x0400096D RID: 2413
		private YunEdu.Model.UserInfos modelUserInfo = new YunEdu.Model.UserInfos();

		// Token: 0x0400096E RID: 2414
		private YunEdu.BLL.Other_Users bllother = new YunEdu.BLL.Other_Users();

		// Token: 0x0400096F RID: 2415
		private YunEdu.Model.Other_Users modelother = new YunEdu.Model.Other_Users();

		// Token: 0x04000970 RID: 2416
		private YunEdu.BLL.Train_Infos bllTrainInfo = new YunEdu.BLL.Train_Infos();

		// Token: 0x04000971 RID: 2417
		private YunEdu.Model.Train_Infos modelTrainInfo = new YunEdu.Model.Train_Infos();

		// Token: 0x04000972 RID: 2418
		private YunEdu.BLL.UserInfo_KaoHes bllKaoHe = new YunEdu.BLL.UserInfo_KaoHes();

		// Token: 0x04000973 RID: 2419
		private YunEdu.Model.UserInfo_KaoHes modelKaoHe = new YunEdu.Model.UserInfo_KaoHes();

		// Token: 0x04000974 RID: 2420
		private YunEdu.BLL.Train_Users bllTrainUser = new YunEdu.BLL.Train_Users();

		// Token: 0x04000975 RID: 2421
		private YunEdu.BLL.Site_Dictionary bllDictionary = new YunEdu.BLL.Site_Dictionary();

		// Token: 0x04000976 RID: 2422
		private IList<YunEdu.Model.Site_Dictionary> dicts;

		// Token: 0x04000977 RID: 2423
		private string _id = "";

		// Token: 0x04000978 RID: 2424
		private string _openWebFileServerUrl = "";

		// Token: 0x04000979 RID: 2425
		private string _areaColumnId = "0";

		// Token: 0x0400097A RID: 2426
		private string strWhere = "";

		// Token: 0x0400097B RID: 2427
		public int AllSum;

		// Token: 0x0400097C RID: 2428
		public new string Title;

		// Token: 0x0400097D RID: 2429
		protected HtmlForm form1;

		// Token: 0x0400097E RID: 2430
		protected DropDownList ddlPageSize;

		// Token: 0x0400097F RID: 2431
		protected DropDownList S1;

		// Token: 0x04000980 RID: 2432
		protected DropDownList S2;

		// Token: 0x04000981 RID: 2433
		protected DropDownList S3;

		// Token: 0x04000982 RID: 2434
		protected DropDownList ddlChildSchool;

		// Token: 0x04000983 RID: 2435
		protected HiddenField hdSchoolId;

		// Token: 0x04000984 RID: 2436
		protected DropDownList ddlTj;

		// Token: 0x04000985 RID: 2437
		protected DropDownList DDLSex;

		// Token: 0x04000986 RID: 2438
		protected DropDownList ddlXingZhi;

		// Token: 0x04000987 RID: 2439
		protected CheckBox chxIsGraphic;

		// Token: 0x04000988 RID: 2440
		protected Button btnSearch;

		// Token: 0x04000989 RID: 2441
		protected GridView GridView1;

		// Token: 0x0400098A RID: 2442
		protected HtmlGenericControl container;

		// Token: 0x0400098B RID: 2443
		protected HyperLink hlDownload;

		// Token: 0x0400098C RID: 2444
		protected Label lblMessage;
	}
}
