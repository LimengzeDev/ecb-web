using System;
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
	// Token: 0x020000B0 RID: 176
	public class admin_teachers_stat_xueli : AdminCommonJC
	{
		// Token: 0x06000476 RID: 1142 RVA: 0x000540C8 File Offset: 0x000522C8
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

		// Token: 0x06000477 RID: 1143 RVA: 0x000543AC File Offset: 0x000525AC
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

		// Token: 0x06000478 RID: 1144 RVA: 0x00054870 File Offset: 0x00052A70
		private void BindGridview(string strWhere)
		{
			string text = CodeTable.GetDirectoryTemp(base.modelAreaUser.ColumnPath, base.UserName, CodeTable.FileType.images) + "学历统计结果" + DateTime.Now.ToString("yyyyMMddHHmmss") + ".xls";
			base.Server.MapPath(text);
			DataTable dataTable = new DataTable();
			dataTable.Columns.Add("项目");
			string text2 = "issub=0 and columnId=" + this.modelAreaSelect.ColumnID.ToString();
			dataTable.Columns.Add("未取得");
			dataTable.Columns.Add("初中");
			dataTable.Columns.Add("高中");
			dataTable.Columns.Add("中专");
			dataTable.Columns.Add("大专");
			dataTable.Columns.Add("本科");
			dataTable.Columns.Add("硕士研究生");
			dataTable.Columns.Add("博士研究生");
			dataTable.Columns.Add("小计");
			int num = 0;
			int num2 = 0;
			int num3 = 0;
			int num4 = 0;
			int num5 = 0;
			int num6 = 0;
			int num7 = 0;
			int num8 = 0;
			foreach (object obj in this.bllArea.GetList(0, text2, "columnOrder asc").Tables[0].Rows)
			{
				DataRow dataRow = (DataRow)obj;
				DataRow dataRow2 = dataTable.NewRow();
				dataRow2[0] = dataRow["areaname"].ToString();
				int count = GetRecordByPageOrder.GetCount("UserInfos", string.Concat(new string[]
				{
					" userstatus=0 and QualificationID in (0,1) and (columnId=",
					dataRow["columnId"].ToString(),
					" or columnPath like '",
					dataRow["columnPath"].ToString(),
					"|%')",
					strWhere
				}), null);
				dataRow2["未取得"] = count;
				num += count;
				int count2 = GetRecordByPageOrder.GetCount("UserInfos", string.Concat(new string[]
				{
					" userstatus=0 and QualificationID=8 and (columnId=",
					dataRow["columnId"].ToString(),
					" or columnPath like '",
					dataRow["columnPath"].ToString(),
					"|%')",
					strWhere
				}), null);
				dataRow2["初中"] = count2;
				num2 += count2;
				int count3 = GetRecordByPageOrder.GetCount("UserInfos", string.Concat(new string[]
				{
					" userstatus=0 and QualificationID=2 and (columnId=",
					dataRow["columnId"].ToString(),
					" or columnPath like '",
					dataRow["columnPath"].ToString(),
					"|%')",
					strWhere
				}), null);
				dataRow2["高中"] = count3;
				num3 += count3;
				int count4 = GetRecordByPageOrder.GetCount("UserInfos", string.Concat(new string[]
				{
					" userstatus=0 and QualificationID=3 and (columnId=",
					dataRow["columnId"].ToString(),
					" or columnPath like '",
					dataRow["columnPath"].ToString(),
					"|%')",
					strWhere
				}), null);
				dataRow2["中专"] = count4;
				num4 += count4;
				int count5 = GetRecordByPageOrder.GetCount("UserInfos", string.Concat(new string[]
				{
					" userstatus=0 and QualificationID=4 and (columnId=",
					dataRow["columnId"].ToString(),
					" or columnPath like '",
					dataRow["columnPath"].ToString(),
					"|%')",
					strWhere
				}), null);
				dataRow2["大专"] = count5;
				num5 += count5;
				int count6 = GetRecordByPageOrder.GetCount("UserInfos", string.Concat(new string[]
				{
					" userstatus=0 and QualificationID=5 and (columnId=",
					dataRow["columnId"].ToString(),
					" or columnPath like '",
					dataRow["columnPath"].ToString(),
					"|%')",
					strWhere
				}), null);
				dataRow2["本科"] = count6;
				num6 += count6;
				int count7 = GetRecordByPageOrder.GetCount("UserInfos", string.Concat(new string[]
				{
					" userstatus=0 and QualificationID=6 and (columnId=",
					dataRow["columnId"].ToString(),
					" or columnPath like '",
					dataRow["columnPath"].ToString(),
					"|%')",
					strWhere
				}), null);
				dataRow2["硕士研究生"] = count7;
				num7 += count7;
				int count8 = GetRecordByPageOrder.GetCount("UserInfos", string.Concat(new string[]
				{
					" userstatus=0 and QualificationID=7 and (columnId=",
					dataRow["columnId"].ToString(),
					" or columnPath like '",
					dataRow["columnPath"].ToString(),
					"|%')",
					strWhere
				}), null);
				dataRow2["博士研究生"] = count8;
				num8 += count8;
				dataRow2["小计"] = count + count2 + count3 + count4 + count5 + count6 + count7 + count8;
				dataTable.Rows.Add(dataRow2);
			}
			DataRow dataRow3 = dataTable.NewRow();
			this.AllSum += num + num2 + num3 + num4 + num5 + num6 + num7 + num8;
			int count9 = GetRecordByPageOrder.GetCount("UserInfos", string.Concat(new object[]
			{
				" userstatus=0 and QualificationID in(4,5,6,7) and (columnId=",
				this.modelAreaSelect.ColumnID,
				" or columnPath like '",
				this.modelAreaSelect.ColumnPath,
				"|%')",
				strWhere
			}), null);
			int count10 = GetRecordByPageOrder.GetCount("UserInfos", string.Concat(new object[]
			{
				" userstatus=0 and QualificationID in(5,6,7) and (columnId=",
				this.modelAreaSelect.ColumnID,
				" or columnPath like '",
				this.modelAreaSelect.ColumnPath,
				"|%')",
				strWhere
			}), null);
			this.Title = string.Concat(new object[]
			{
				"  其中大专及以上占比",
				Math.Round((double)count9 * 100.0 / (double)this.AllSum, 2),
				"%  本科及以上占比",
				Math.Round((double)count10 * 100.0 / (double)this.AllSum, 2),
				"% "
			});
			dataRow3[0] = "合计";
			dataRow3["未取得"] = num;
			dataRow3["初中"] = num2;
			dataRow3["高中"] = num3;
			dataRow3["中专"] = num4;
			dataRow3["大专"] = num5;
			dataRow3["本科"] = num6;
			dataRow3["硕士研究生"] = num7;
			dataRow3["博士研究生"] = num8;
			dataRow3["小计"] = this.AllSum;
			dataTable.Rows.Add(dataRow3);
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
					text = CodeTable.GetDirectoryTemp(this.modelAreaSelect.ColumnPath, base.UserName, CodeTable.FileType.files) + "学历统计结果" + DateTime.Now.ToString("yyyyMMddHHmmss") + ".xls";
				}
				dataTable = dataTable.DefaultView.ToTable();
				string rootPath = base.Server.MapPath("/");
				DataToExcel.ExportEasy(dataTable, "", text, rootPath);
				this.hlDownload.Text = "学历统计结果下载地址，请点击链接地址或点击鼠标右键后选择<目标另存为>下载";
				this.hlDownload.NavigateUrl = text;
			}
		}

		// Token: 0x06000479 RID: 1145 RVA: 0x0005525C File Offset: 0x0005345C
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.BindGridview(this.GetStrWhere());
		}

		// Token: 0x0600047A RID: 1146 RVA: 0x0005526C File Offset: 0x0005346C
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

		// Token: 0x0600047B RID: 1147 RVA: 0x00055331 File Offset: 0x00053531
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.BindGridview(this.GetStrWhere());
		}

		// Token: 0x0600047C RID: 1148 RVA: 0x0005533F File Offset: 0x0005353F
		protected void ddlHeaderXueKe_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.BindGridview(this.GetStrWhere());
		}

		// Token: 0x0600047D RID: 1149 RVA: 0x0005534D File Offset: 0x0005354D
		protected void DDLStatus_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.BindGridview(this.GetStrWhere());
		}

		// Token: 0x0600047E RID: 1150 RVA: 0x0005535B File Offset: 0x0005355B
		protected void ddlEliteTeacher_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.BindGridview(this.GetStrWhere());
		}

		// Token: 0x0600047F RID: 1151 RVA: 0x00055369 File Offset: 0x00053569
		protected void DDLSex_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.BindGridview(this.GetStrWhere());
		}

		// Token: 0x06000480 RID: 1152 RVA: 0x00055378 File Offset: 0x00053578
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

		// Token: 0x06000481 RID: 1153 RVA: 0x000553FC File Offset: 0x000535FC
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

		// Token: 0x06000482 RID: 1154 RVA: 0x000554B8 File Offset: 0x000536B8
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

		// Token: 0x06000483 RID: 1155 RVA: 0x0005559E File Offset: 0x0005379E
		protected void GridView1_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			if (e.Row.RowType == DataControlRowType.DataRow)
			{
				DataRowView dataRowView = (DataRowView)e.Row.DataItem;
			}
		}

		// Token: 0x04000900 RID: 2304
		private YunEdu.Model.BM_Areas modelAreaSelect = new YunEdu.Model.BM_Areas();

		// Token: 0x04000901 RID: 2305
		private YunEdu.BLL.BM_Areas bllArea = new YunEdu.BLL.BM_Areas();

		// Token: 0x04000902 RID: 2306
		private YunEdu.BLL.UserInfos bllUserInfo = new YunEdu.BLL.UserInfos();

		// Token: 0x04000903 RID: 2307
		private YunEdu.Model.UserInfos modelUserInfo = new YunEdu.Model.UserInfos();

		// Token: 0x04000904 RID: 2308
		private YunEdu.BLL.Other_Users bllother = new YunEdu.BLL.Other_Users();

		// Token: 0x04000905 RID: 2309
		private YunEdu.Model.Other_Users modelother = new YunEdu.Model.Other_Users();

		// Token: 0x04000906 RID: 2310
		private YunEdu.BLL.Train_Infos bllTrainInfo = new YunEdu.BLL.Train_Infos();

		// Token: 0x04000907 RID: 2311
		private YunEdu.Model.Train_Infos modelTrainInfo = new YunEdu.Model.Train_Infos();

		// Token: 0x04000908 RID: 2312
		private YunEdu.BLL.UserInfo_KaoHes bllKaoHe = new YunEdu.BLL.UserInfo_KaoHes();

		// Token: 0x04000909 RID: 2313
		private YunEdu.Model.UserInfo_KaoHes modelKaoHe = new YunEdu.Model.UserInfo_KaoHes();

		// Token: 0x0400090A RID: 2314
		private YunEdu.BLL.Train_Users bllTrainUser = new YunEdu.BLL.Train_Users();

		// Token: 0x0400090B RID: 2315
		private YunEdu.BLL.Site_Dictionary bllDictionary = new YunEdu.BLL.Site_Dictionary();

		// Token: 0x0400090C RID: 2316
		private IList<YunEdu.Model.Site_Dictionary> dicts;

		// Token: 0x0400090D RID: 2317
		private string _id = "";

		// Token: 0x0400090E RID: 2318
		private string _openWebFileServerUrl = "";

		// Token: 0x0400090F RID: 2319
		private string _areaColumnId = "0";

		// Token: 0x04000910 RID: 2320
		private string strWhere = "";

		// Token: 0x04000911 RID: 2321
		public int AllSum;

		// Token: 0x04000912 RID: 2322
		public new string Title;

		// Token: 0x04000913 RID: 2323
		protected HtmlForm form1;

		// Token: 0x04000914 RID: 2324
		protected DropDownList ddlPageSize;

		// Token: 0x04000915 RID: 2325
		protected DropDownList S1;

		// Token: 0x04000916 RID: 2326
		protected DropDownList S2;

		// Token: 0x04000917 RID: 2327
		protected DropDownList S3;

		// Token: 0x04000918 RID: 2328
		protected DropDownList ddlChildSchool;

		// Token: 0x04000919 RID: 2329
		protected HiddenField hdSchoolId;

		// Token: 0x0400091A RID: 2330
		protected DropDownList ddlTj;

		// Token: 0x0400091B RID: 2331
		protected DropDownList DDLSex;

		// Token: 0x0400091C RID: 2332
		protected DropDownList ddlXingZhi;

		// Token: 0x0400091D RID: 2333
		protected CheckBox chxIsGraphic;

		// Token: 0x0400091E RID: 2334
		protected Button btnSearch;

		// Token: 0x0400091F RID: 2335
		protected GridView GridView1;

		// Token: 0x04000920 RID: 2336
		protected HtmlGenericControl container;

		// Token: 0x04000921 RID: 2337
		protected HyperLink hlDownload;

		// Token: 0x04000922 RID: 2338
		protected Label lblMessage;
	}
}
