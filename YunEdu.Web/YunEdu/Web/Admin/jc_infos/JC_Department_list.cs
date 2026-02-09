using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace YunEdu.Web.Admin.jc_infos
{
	// Token: 0x02000142 RID: 322
	public class JC_Department_list : AdminCommonJC
	{
		// Token: 0x060008E8 RID: 2280 RVA: 0x000C2E70 File Offset: 0x000C1070
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!string.IsNullOrEmpty(base.Request["type"]))
			{
				string a = base.Request["type"];
				if (a == "addTeacher")
				{
					this.AddTeacher(base.Request["teacherNo"], base.Request["deptId"]);
					return;
				}
			}
			if (!string.IsNullOrEmpty(base.Request.QueryString["MenuId"]))
			{
				this.strMenuId = base.Request.QueryString["MenuId"];
			}
			if (!base.IsPostBack)
			{
				this.GetArea();
				string strWhere = "";
				if ((base.RoleLevel.Contains(6.ToString()) || base.RoleLevel.Contains(4.ToString())) && !base.RoleLevel.Contains(1.ToString()) && !base.RoleLevel.Contains(2.ToString()) && !base.RoleLevel.Contains(3.ToString()) && !base.RoleLevel.Contains(0.ToString()))
				{
					this.btnSearch.Visible = false;
					strWhere = "ColumnId=" + this.ac.modelAreaUser.ColumnID.ToString();
				}
				this.BindGridView(strWhere);
			}
			if (this.hidSchoolId.Value.Equals("1"))
			{
				this.S2.Items.Clear();
				this.S2.Items.Insert(0, new ListItem("==请选择县区==", "0"));
				this.S3.Items.Clear();
				this.S3.Items.Insert(0, new ListItem("==请选择学校==", "0"));
				return;
			}
			this.modelArea = this.bllArea.GetModel(int.Parse(this.hidSchoolId.Value));
			if (this.modelArea == null)
			{
				return;
			}
			string str = " and IsDelete=0";
			string[] array = this.modelArea.ColumnPath.Split(new char[]
			{
				'|'
			});
			if (base.Request.Form["S2"] != null && !base.Request.Form["S2"].Equals("0"))
			{
				this.bllArea.BindColumnList("ColumnDepth=3 and parentId=" + array[1] + str, 3, this.S2, array[2], true, "=请选择县区=");
			}
			if (base.Request.Form["S3"] != null && !base.Request.Form["S3"].Equals("0"))
			{
				this.bllArea.BindColumnList("ColumnDepth>=4 and parentId=" + array[2] + str, 4, this.S3, array[3], true, "=请选择学校=");
			}
			this.S1.SelectedValue = array[1];
		}

		// Token: 0x060008E9 RID: 2281 RVA: 0x000C3187 File Offset: 0x000C1387
		protected override void OnLoadComplete(EventArgs e)
		{
			base.InitControlAuthority(this);
		}

		// Token: 0x060008EA RID: 2282 RVA: 0x000C3190 File Offset: 0x000C1390
		private void BindGridView(string strWhere)
		{
			this.GvColumns.DataSource = this.bllDept.GetList(0, strWhere, "OrderId,id");
			this.GvColumns.DataBind();
		}

		// Token: 0x060008EB RID: 2283 RVA: 0x000C31BC File Offset: 0x000C13BC
		private void GetArea()
		{
			this.hidSchoolId.Value = this.ac.modelAreaUser.ColumnID.ToString();
			switch (this.ac.modelAreaUser.ColumnDepth)
			{
			case 1:
				GetRecordByPageOrder.BindColumnList("bm_areas", "columnId,areaName", "areaName", "columnId", "columndepth=2 and IsDelete=0", "columnOrder asc", this.S1, "", true, "==选择地市==");
				return;
			case 2:
				this.S1.Enabled = false;
				GetRecordByPageOrder.BindColumnList("bm_areas", "columnId,areaName", "areaName", "columnId", "columndepth=2 and IsDelete=0", "columnOrder asc", this.S1, this.ac.modelAreaUser.ColumnID.ToString(), true, "==选择地市==");
				this.bllArea.BindColumnList("ColumnDepth=3 and parentId=" + this.ac.modelAreaUser.ColumnID.ToString() + " and IsDelete=0 ", 2, this.S2, "", true, "请选择县区");
				return;
			case 3:
				this.S1.Enabled = false;
				this.S2.Enabled = false;
				GetRecordByPageOrder.BindColumnList("bm_areas", "columnId,areaName", "areaName", "columnId", "columndepth=2 and IsDelete=0", "columnOrder asc", this.S1, this.ac.modelAreaUser.ParentID.ToString(), true, "==选择地市==");
				this.bllArea.BindColumnList("ColumnDepth=3 and parentId=" + this.ac.modelAreaUser.ParentID.ToString() + " and IsDelete=0 ", 2, this.S2, this.ac.modelAreaUser.ColumnID.ToString(), true, "请选择县区");
				this.bllArea.BindColumnList("ColumnDepth=4 and parentId=" + this.ac.modelAreaUser.ColumnID.ToString() + " and IsDelete=0 ", 3, this.S3, "", true, "请选择学校");
				GetRecordByPageOrder.BindColumnList("bm_areas", "columnId,areaName,ColumnDepth", "areaName", "columnId", 4, "ColumnDepth", "parentId=" + this.ac.modelAreaUser.ColumnID.ToString() + " and IsDelete=0", "areaname asc, columnOrder asc", this.S3, "", true, "==选择学校==");
				return;
			case 4:
			{
				this.S1.Enabled = false;
				this.S2.Enabled = false;
				this.S3.Enabled = false;
				YunEdu.Model.BM_Areas bm_Areas = new YunEdu.Model.BM_Areas();
				bm_Areas = this.bllArea.GetModel(int.Parse(this.ac.modelAreaUser.ParentID.ToString()));
				if (bm_Areas != null)
				{
					GetRecordByPageOrder.BindColumnList("bm_areas", "columnId,areaName", "areaName", "columnId", "columndepth=2 and IsDelete=0", "columnOrder asc", this.S1, bm_Areas.ParentID.ToString(), true, "==选择地市==");
				}
				this.bllArea.BindColumnList("ColumnDepth=3 and parentId=" + bm_Areas.ParentID.ToString() + " and IsDelete=0 ", 2, this.S2, this.ac.modelAreaUser.ParentID.ToString(), true, "请选择县区");
				GetRecordByPageOrder.BindColumnList("bm_areas", "columnId,areaName,ColumnDepth", "areaName", "columnId", 4, "ColumnDepth", "parentId=" + bm_Areas.ColumnID.ToString() + " and IsDelete=0", "areaname asc, columnOrder asc", this.S3, this.ac.modelAreaUser.ColumnID.ToString(), true, "==选择学校==");
				return;
			}
			case 5:
			{
				this.S1.Enabled = false;
				this.S2.Enabled = false;
				this.S3.Enabled = false;
				string[] array = this.ac.modelAreaUser.ColumnPath.Split(new char[]
				{
					'|'
				});
				YunEdu.Model.BM_Areas bm_Areas2 = new YunEdu.Model.BM_Areas();
				bm_Areas2 = this.bllArea.GetModel(int.Parse(array[2]));
				if (bm_Areas2 != null)
				{
					GetRecordByPageOrder.BindColumnList("bm_areas", "columnId,areaName", "areaName", "columnId", "columndepth=2 and IsDelete=0", "columnOrder asc", this.S1, bm_Areas2.ParentID.ToString(), true, "==选择地市==");
				}
				this.bllArea.BindColumnList("ColumnDepth=3 and parentId=" + bm_Areas2.ParentID.ToString() + " and IsDelete=0 ", 2, this.S2, this.ac.modelAreaUser.ParentID.ToString(), true, "请选择县区");
				this.bllArea.BindColumnList("ColumnDepth>4 and parentId=" + this.ac.modelAreaUser.ParentID.ToString() + " and IsDelete=0 ", 3, this.S3, this.ac.modelAreaUser.ColumnID.ToString(), true, "请选择学校");
				return;
			}
			default:
				return;
			}
		}

		// Token: 0x060008EC RID: 2284 RVA: 0x000C371C File Offset: 0x000C191C
		public string ChangClass(string deptName, int childsNum, int deptDepth)
		{
			if (childsNum == 0 && deptDepth == 1)
			{
				return string.Concat(new object[]
				{
					"<img align=\"absmiddle\" src=\"../SysAdmin/images/admin_tree_minusmiddle.gif\"/><img align=\"absmiddle\" src=\"../SysAdmin/images/admin_tree_folder.gif\"/> ",
					deptName,
					"  <font color=\"#0066FF\">(",
					childsNum,
					")</font>"
				});
			}
			if (childsNum != 0 && deptDepth == 1)
			{
				return string.Concat(new object[]
				{
					"<img align=\"absmiddle\" src=\"../SysAdmin/images/admin_tree_plusmiddle.gif\"/><img align=\"absmiddle\" src=\"../SysAdmin/images/admin_tree_folder.gif\"/> ",
					deptName,
					"  <font color=\"#0066FF\">(",
					childsNum,
					")</font>"
				});
			}
			if (deptDepth < 2)
			{
				return deptName + childsNum;
			}
			string text = null;
			for (int i = 0; i < deptDepth - 2; i++)
			{
				text += "<img align=\"absmiddle\" src=\"../SysAdmin/images/admin_tree_line.gif\"/>";
			}
			if (childsNum == 0)
			{
				return string.Concat(new object[]
				{
					"<img align=\"absmiddle\" src=\"../SysAdmin/images/admin_tree_line.gif\"/>",
					text,
					"<img align=\"absmiddle\" src=\"../SysAdmin/images/admin_tree_minusmiddle.gif\"/><img align=\"absmiddle\" src=\"../SysAdmin/images/admin_tree_folder.gif\"/>",
					deptName,
					" <font color=\"#0066FF\">(",
					childsNum,
					")</font>"
				});
			}
			return string.Concat(new object[]
			{
				"<img align=\"absmiddle\" src=\"../SysAdmin/images/admin_tree_line.gif\"/>",
				text,
				"<img align=\"absmiddle\" src=\"../SysAdmin/images/admin_tree_plusmiddle.gif\"/><img align=\"absmiddle\" src=\"../SysAdmin/images/admin_tree_folder.gif\"/>",
				deptName,
				" <font color=\"#0066FF\">(",
				childsNum,
				")</font>"
			});
		}

		// Token: 0x060008ED RID: 2285 RVA: 0x000C3860 File Offset: 0x000C1A60
		protected void btnAdd_Click(object sender, EventArgs e)
		{
			base.Response.Redirect(string.Concat(new object[]
			{
				"JC_Department_edit.aspx?ctlId=btnAdd&MenuId=",
				this.strMenuId,
				" &action=",
				CodeTable.ActionType.Add
			}));
		}

		// Token: 0x060008EE RID: 2286 RVA: 0x000C38A8 File Offset: 0x000C1AA8
		protected void GvColumns_RowCreated(object sender, GridViewRowEventArgs e)
		{
			if (e.Row.RowType == DataControlRowType.DataRow)
			{
				LinkButton linkButton = (LinkButton)e.Row.FindControl("btnDelete");
				linkButton.CommandArgument = e.Row.RowIndex.ToString();
				linkButton.Attributes.Add("onclick", "javascript:return confirm('该操作不可恢复！是否删除?');");
			}
		}

		// Token: 0x060008EF RID: 2287 RVA: 0x000C3908 File Offset: 0x000C1B08
		protected void GvColumns_RowCommand(object sender, GridViewCommandEventArgs e)
		{
			int index = Convert.ToInt32(e.CommandArgument);
			int id = int.Parse(this.GvColumns.DataKeys[index].Value.ToString());
			if (e.CommandName == "btnDelete")
			{
				if (this.bllDept.GetModel(id).ChildsNum > 0)
				{
					MessageBox.Show(this, "该部门有子部门,不能删除！");
					return;
				}
				if (this.bllDept.Delete(id))
				{
					this.BindGridView("ColumnId=" + this.hidSchoolId.Value);
					MessageBox.Show(this, "删除成功！");
					return;
				}
				MessageBox.Show(this, "删除失败！");
			}
		}

		// Token: 0x060008F0 RID: 2288 RVA: 0x000C39CC File Offset: 0x000C1BCC
		protected void GvColumns_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			if (e.Row.RowType == DataControlRowType.DataRow)
			{
				e.Row.Attributes.Add("onmouseout", "this.style.backgroundColor=\"\"");
				e.Row.Attributes.Add("onmouseover", "this.style.backgroundColor=\"#eeeeee\"");
			}
		}

		// Token: 0x060008F1 RID: 2289 RVA: 0x000C3A1B File Offset: 0x000C1C1B
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.BindGridView("ColumnId=" + this.hidSchoolId.Value);
		}

		// Token: 0x060008F2 RID: 2290 RVA: 0x000C3A38 File Offset: 0x000C1C38
		private void AddTeacher(string teacherNo, string deptId)
		{
			YunEdu.BLL.JC_Department jc_Department = new YunEdu.BLL.JC_Department();
			YunEdu.Model.JC_Department model = jc_Department.GetModel(Convert.ToInt32(deptId));
			YunEdu.BLL.JC_TeacherDept jc_TeacherDept = new YunEdu.BLL.JC_TeacherDept();
			YunEdu.Model.JC_TeacherDept jc_TeacherDept2 = new YunEdu.Model.JC_TeacherDept();
			int num = 0;
			int num2 = 0;
			if (!string.IsNullOrEmpty(teacherNo))
			{
				string[] array = teacherNo.Split(new char[]
				{
					','
				});
				foreach (string text in array)
				{
					if (jc_TeacherDept.GetRecordCount(string.Format("TeacherNo='{0}' and DeptId={1}", text, deptId)) == 0)
					{
						jc_TeacherDept2.TeacherNo = text;
						jc_TeacherDept2.DeptId = new int?(model.ID);
						jc_TeacherDept2.LastEditBy = new Guid(base.UserId);
						jc_TeacherDept2.LastEditDate = new DateTime?(DateTime.Now);
						jc_TeacherDept2.DeptPath = model.DeptPath;
						jc_TeacherDept2.SchoolColumnID = new int?(base.modelAreaUser.ColumnID);
						jc_TeacherDept2.SchoolColumnPath = base.modelAreaUser.ColumnPath;
						if (!jc_TeacherDept.Add(jc_TeacherDept2))
						{
							num++;
						}
						else
						{
							num2++;
						}
					}
				}
			}
			string s = string.Empty;
			if (num == 0 && num2 > 0)
			{
				s = "添加成功！";
			}
			base.Response.Clear();
			base.Response.Write(s);
			base.Response.End();
		}

		// Token: 0x060008F3 RID: 2291 RVA: 0x000C3B88 File Offset: 0x000C1D88
		protected void btnImport_Click(object sender, EventArgs e)
		{
			if (this.fupScore.FileName.Length == 0)
			{
				this.lblMessage.Text = "你没有选择导入的Excel文件！";
				return;
			}
			if (Path.GetExtension(this.fupScore.FileName) != ".xls" && Path.GetExtension(this.fupScore.FileName) != ".xlsx")
			{
				this.lblMessage.Text = "请选择Excel格式“*.xls,*.xlsx”的文件！";
				return;
			}
			UpLoad.UploadFileInfo fileInfo = new UpLoad().UpLoadFileTemp(this.fupScore, base.modelAreaUser.ColumnPath, base.UserName, CodeTable.FileType.files);
			this.lblMessage.Text = this.Import(fileInfo);
			this.BindGridView("ColumnId=" + this.hidSchoolId.Value);
		}

		// Token: 0x060008F4 RID: 2292 RVA: 0x000C3C54 File Offset: 0x000C1E54
		protected void btnDownload_Click(object sender, EventArgs e)
		{
			base.Response.Clear();
			base.Response.ContentType = "application/x-zip-compressed";
			base.Response.AddHeader("Content-Disposition", "attachment;filename=" + HttpUtility.UrlEncode("职能部门模板.xls", Encoding.UTF8));
			string filename = base.Server.MapPath("/Admin/jc_infos/templates/职能部门模板.xls");
			base.Response.TransmitFile(filename);
		}

		// Token: 0x060008F5 RID: 2293 RVA: 0x000C3CC4 File Offset: 0x000C1EC4
		private string Import(UpLoad.UploadFileInfo _fileInfo)
		{
			StringBuilder stringBuilder = new StringBuilder();
			int num = 0;
			DataTable excelData = DataToExcel.getExcelData(_fileInfo.AbsolutePath, out num);
			int num2 = num;
			if (num2 != 1)
			{
				if (num2 == 11)
				{
					stringBuilder.Append("<li>文件:" + _fileInfo.FileName + "没有数据!</li>");
				}
			}
			else
			{
				stringBuilder.Append("<li>文件:" + _fileInfo.FileName + "第一个表格不为Sheet1!</li>");
			}
			if (!string.IsNullOrEmpty(stringBuilder.ToString()))
			{
				return stringBuilder.ToString();
			}
			if (!excelData.Columns.Contains(this.strDeptName) || !excelData.Columns.Contains(this.strSortId) || !excelData.Columns.Contains(this.strParent) || !excelData.Columns.Contains(this.strDeptDesc) || !excelData.Columns.Contains(this.strDeptPhone))
			{
				stringBuilder.Append("<li>文件:" + _fileInfo.FileName + " 格式不正确!</li>");
				return stringBuilder.ToString();
			}
			if (num == 0)
			{
				new List<YunEdu.Model.JC_Department>();
				if (!int.TryParse(this.hidSchoolId.Value, out this.SchoolId))
				{
					return stringBuilder.ToString();
				}
				DataTable dataTable = this.bllArea.GetList("ColumnId=" + this.SchoolId).Tables[0];
				if (dataTable.Rows.Count == 0 || dataTable.Rows[0]["ColumnPath"] == null)
				{
					return stringBuilder.ToString();
				}
				this.strColumnPath = dataTable.Rows[0]["ColumnPath"].ToString();
				this.ImportData(excelData);
				stringBuilder.Append("<li>共计有:" + this.iSum + "条导入成功！</li>");
				if (excelData.Rows.Count != 0)
				{
					stringBuilder.Append("<li>共计有:" + excelData.Rows.Count + "条导入失败！</li>");
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x060008F6 RID: 2294 RVA: 0x000C3ECC File Offset: 0x000C20CC
		private void ImportData(DataTable dt)
		{
			int count = dt.Rows.Count;
			for (int i = 0; i < dt.Rows.Count; i++)
			{
				if (dt.Rows[i][this.strParent].ToString() == string.Empty)
				{
					this.modeDept.DeptName = dt.Rows[i][this.strDeptName].ToString();
					this.modeDept.DeptDesc = dt.Rows[i][this.strDeptDesc].ToString();
					this.modeDept.DeptPhone = dt.Rows[i][this.strDeptPhone].ToString();
					this.modeDept.ParentId = new int?(0);
					this.modeDept.ColumnId = new int?(this.SchoolId);
					this.modeDept.Columnpath = this.strColumnPath;
					this.modeDept.ChildsNum = new int?(0);
					if (this.bllDept.Add(this.modeDept))
					{
						this.iSum++;
						dt.Rows.RemoveAt(i);
						i--;
					}
				}
				else
				{
					DataTable dataTable = this.bllDept.GetList(string.Format("DeptName='{0}' and ColumnId={1}", dt.Rows[i][this.strParent].ToString(), this.SchoolId)).Tables[0];
					if (dataTable.Rows.Count != 0)
					{
						this.modeDept.DeptName = dt.Rows[i][this.strDeptName].ToString();
						this.modeDept.DeptDesc = dt.Rows[i][this.strDeptDesc].ToString();
						this.modeDept.DeptPhone = dt.Rows[i][this.strDeptPhone].ToString();
						this.modeDept.ParentId = new int?(Convert.ToInt32(dataTable.Rows[0]["ID"]));
						this.modeDept.ColumnId = new int?(this.SchoolId);
						this.modeDept.Columnpath = this.strColumnPath;
						if (this.bllDept.Add(this.modeDept))
						{
							this.iSum++;
							dt.Rows.RemoveAt(i);
							i--;
						}
					}
				}
			}
			if (count == dt.Rows.Count)
			{
				return;
			}
			this.ImportData(dt);
		}

		// Token: 0x060008F7 RID: 2295 RVA: 0x000C4189 File Offset: 0x000C2389
		public List<FileInfo> getFile(string path, string extName)
		{
			this.getdir(path, extName);
			return this.lst;
		}

		// Token: 0x060008F8 RID: 2296 RVA: 0x000C419C File Offset: 0x000C239C
		private void getdir(string path, string extName)
		{
			try
			{
				string[] directories = Directory.GetDirectories(path);
				DirectoryInfo directoryInfo = new DirectoryInfo(path);
				FileInfo[] files = directoryInfo.GetFiles();
				if (files.Length != 0 || directories.Length != 0)
				{
					foreach (FileInfo fileInfo in files)
					{
						if (extName.ToLower().IndexOf(fileInfo.Extension.ToLower()) >= 0)
						{
							this.lst.Add(fileInfo);
						}
					}
					foreach (string path2 in directories)
					{
						this.getdir(path2, extName);
					}
				}
			}
			catch
			{
			}
		}

		// Token: 0x040010D3 RID: 4307
		private YunEdu.BLL.JC_Department bllDept = new YunEdu.BLL.JC_Department();

		// Token: 0x040010D4 RID: 4308
		private YunEdu.Model.JC_Department modeDept = new YunEdu.Model.JC_Department();

		// Token: 0x040010D5 RID: 4309
		private YunEdu.BLL.JC_SchoolInfos bllSchool = new YunEdu.BLL.JC_SchoolInfos();

		// Token: 0x040010D6 RID: 4310
		private YunEdu.BLL.BM_Areas bllArea = new YunEdu.BLL.BM_Areas();

		// Token: 0x040010D7 RID: 4311
		private YunEdu.Model.BM_Areas modelArea = new YunEdu.Model.BM_Areas();

		// Token: 0x040010D8 RID: 4312
		private YunEdu.BLL.UserInfos bllUserInfo = new YunEdu.BLL.UserInfos();

		// Token: 0x040010D9 RID: 4313
		private YunEdu.Model.UserInfos modelUserInfo = new YunEdu.Model.UserInfos();

		// Token: 0x040010DA RID: 4314
		private AdminCommon ac = new AdminCommon();

		// Token: 0x040010DB RID: 4315
		private List<FileInfo> lst = new List<FileInfo>();

		// Token: 0x040010DC RID: 4316
		private string strDeptName = "部门名称";

		// Token: 0x040010DD RID: 4317
		private string strSortId = "部门排序号";

		// Token: 0x040010DE RID: 4318
		private string strParent = "上级部门";

		// Token: 0x040010DF RID: 4319
		private string strDeptDesc = "部门职能";

		// Token: 0x040010E0 RID: 4320
		private string strDeptPhone = "部门电话";

		// Token: 0x040010E1 RID: 4321
		private int iSum;

		// Token: 0x040010E2 RID: 4322
		private int SchoolId;

		// Token: 0x040010E3 RID: 4323
		private string strColumnPath = string.Empty;

		// Token: 0x040010E4 RID: 4324
		private string strMenuId;

		// Token: 0x040010E5 RID: 4325
		protected HtmlForm form1;

		// Token: 0x040010E6 RID: 4326
		protected HiddenField hidTName;

		// Token: 0x040010E7 RID: 4327
		protected HiddenField hidTeacherNo;

		// Token: 0x040010E8 RID: 4328
		protected HiddenField hidSelectDept;

		// Token: 0x040010E9 RID: 4329
		protected Panel PnlOrg;

		// Token: 0x040010EA RID: 4330
		protected Panel pnlAdminTop;

		// Token: 0x040010EB RID: 4331
		protected DropDownList S1;

		// Token: 0x040010EC RID: 4332
		protected DropDownList S2;

		// Token: 0x040010ED RID: 4333
		protected DropDownList S3;

		// Token: 0x040010EE RID: 4334
		protected HiddenField hidSchoolId;

		// Token: 0x040010EF RID: 4335
		protected Button btnSearch;

		// Token: 0x040010F0 RID: 4336
		protected CustomValidator CustomValidator1;

		// Token: 0x040010F1 RID: 4337
		protected GridView GvColumns;

		// Token: 0x040010F2 RID: 4338
		protected Button btnAdd;

		// Token: 0x040010F3 RID: 4339
		protected FileUpload fupScore;

		// Token: 0x040010F4 RID: 4340
		protected Button btnImport;

		// Token: 0x040010F5 RID: 4341
		protected Button btnDownload;

		// Token: 0x040010F6 RID: 4342
		protected Label lblMessage;
	}
}
