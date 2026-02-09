using System;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Wuqi.Webdiyer;
using XYArea.Basic;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Common.DEncrypt;
using YunEdu.Model;

namespace YunEdu.Web.Admin.jc_infos
{
	// Token: 0x0200019A RID: 410
	public class JC_TeacherHonors_list : AdminCommonJC
	{
		// Token: 0x06000BBB RID: 3003 RVA: 0x0010022C File Offset: 0x000FE42C
		protected void Page_Load(object sender, EventArgs e)
		{
			this._userNo = base.Request.QueryString["userNo"];
			if (!base.IsPostBack)
			{
				this.Area_Basic.DefaultColumnPath = base.modelAreaUser.ColumnPath;
				this.ddlType.DataSource = this.bllDictionary.GetList("DictTypeId IN(SELECT DictTypeId FROM Site_DictType WHERE DictTypeNo='JSHJLB')").Tables[0];
				this.ddlType.DataTextField = "DictText";
				this.ddlType.DataValueField = "DictValue";
				this.ddlType.DataBind();
				this.ddlType.Items.Insert(0, new ListItem("==类别==", ""));
				this.ddlLeve.DataSource = this.bllDictionary.GetList("DictTypeId IN(SELECT DictTypeId FROM Site_DictType WHERE DictTypeNo='JB')").Tables[0];
				this.ddlLeve.DataTextField = "DictText";
				this.ddlLeve.DataValueField = "DictValue";
				this.ddlLeve.DataBind();
				this.ddlLeve.Items.Insert(0, new ListItem("==级别==", ""));
				this.ddlRank.DataSource = this.bllDictionary.GetList("DictTypeId IN(SELECT DictTypeId FROM Site_DictType WHERE DictTypeNo='JLDJ')").Tables[0];
				this.ddlRank.DataTextField = "DictText";
				this.ddlRank.DataValueField = "DictValue";
				this.ddlRank.DataBind();
				this.ddlRank.Items.Insert(0, new ListItem("==等级==", ""));
				this.Bind();
			}
		}

		// Token: 0x06000BBC RID: 3004 RVA: 0x001003D0 File Offset: 0x000FE5D0
		protected override void OnLoadComplete(EventArgs e)
		{
			base.InitControlAuthority(this);
			if (base.RoleLevel.Contains(6.ToString()) && base.Request.QueryString["module"] != null && base.Request.QueryString["module"].ToLower() == "teacher")
			{
				this.gvData.Columns[1].Visible = (this.gvData.Columns[2].Visible = false);
				return;
			}
			if (base.RoleLevel.Contains(4.ToString()))
			{
				this.gvData.Columns[1].Visible = false;
			}
		}

		// Token: 0x06000BBD RID: 3005 RVA: 0x00100498 File Offset: 0x000FE698
		public void Bind()
		{
			base.CheckIsHistory(false);
			this.GetWhere();
			if (base.Request.QueryString["module"] != null && base.Request.QueryString["module"].ToLower() == "teacher")
			{
				this.strWhere += string.Format(" and a.TeacherNo='{0}'", base.UserName);
			}
			if (!string.IsNullOrEmpty(this._userNo))
			{
				this.strWhere += string.Format(" and a.TeacherNo='{0}'", this._userNo);
			}
			string orderField = "a.CreateDate desc";
			if (base.modelAreaUser.ColumnDepth == 1)
			{
				orderField = "a.IsPassProvince,a.CreateDate desc";
			}
			else if (base.modelAreaUser.ColumnDepth == 2)
			{
				orderField = "a.IsPassCity,a.CreateDate desc";
			}
			else if (base.modelAreaUser.ColumnDepth == 3)
			{
				orderField = "a.IsPassCounty,a.CreateDate desc";
			}
			this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount("JC_TeacherHonors a left join UserInfos b on a.TeacherNo=b.UserNo", this.strWhere, null);
			this.gvData.DataSource = GetRecordByPageOrder.GetList("JC_TeacherHonors a left join UserInfos b on a.TeacherNo=b.UserNo", this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, "a.*,b.TName", this.strWhere, orderField, null);
			this.gvData.DataBind();
		}

		// Token: 0x06000BBE RID: 3006 RVA: 0x001005E4 File Offset: 0x000FE7E4
		public string GetSchoolName(string SchoolId)
		{
			string result = string.Empty;
			if (!string.IsNullOrEmpty(SchoolId))
			{
				YunEdu.Model.BM_Areas model = new YunEdu.BLL.BM_Areas().GetModel(int.Parse(SchoolId));
				if (model != null)
				{
					result = model.AreaName;
				}
			}
			return result;
		}

		// Token: 0x06000BBF RID: 3007 RVA: 0x0010061C File Offset: 0x000FE81C
		public string GetTeacherName(object obj)
		{
			YunEdu.Model.UserInfos modelByUserNo = new YunEdu.BLL.UserInfos().GetModelByUserNo(obj.ToString());
			if (modelByUserNo != null)
			{
				return modelByUserNo.TName;
			}
			return string.Empty;
		}

		// Token: 0x06000BC0 RID: 3008 RVA: 0x0010064C File Offset: 0x000FE84C
		public string GetType(object obj, string typeName)
		{
			DataTable dataTable = new YunEdu.BLL.Site_DictType().GetAllList().Tables[0];
			string result = string.Empty;
			if (obj != null)
			{
				dataTable.DefaultView.RowFilter = "DictTypeNo='" + typeName + "'";
				if (dataTable.DefaultView.Count > 0)
				{
					this.ds.Clear();
					this.ds = this.bllDictionary.GetList(string.Concat(new object[]
					{
						"DictTypeId=",
						dataTable.DefaultView.ToTable().Rows[0]["DictTypeId"],
						" AND DictValue='",
						obj.ToString(),
						"'"
					}));
					if (this.ds.Tables[0].Rows.Count > 0)
					{
						result = this.ds.Tables[0].Rows[0]["DictText"].ToString();
					}
				}
			}
			return result;
		}

		// Token: 0x06000BC1 RID: 3009 RVA: 0x0010075F File Offset: 0x000FE95F
		public string GetIdCard(string str)
		{
			if (!string.IsNullOrEmpty(str))
			{
				return DESEncrypt.Decrypt(str);
			}
			return string.Empty;
		}

		// Token: 0x06000BC2 RID: 3010 RVA: 0x00100778 File Offset: 0x000FE978
		private void GetWhere()
		{
			this.strWhere = "1=1";
			if (!string.IsNullOrEmpty(this.txtKeywords.Text.Trim()))
			{
				this.strWhere += string.Format("and(a.AwardsName like '%{0}%' or a.ToAwardsUnit like '%{0}%' or b.TName like '%{0}%')", DataSecurity.FilteSQLStrAll(this.txtKeywords.Text.Trim()));
			}
			if (this.Area_Basic.CurrentLevel < 4)
			{
				this.strWhere += string.Format(" and a.ColumnPath like '{0}%'", this.Area_Basic.CurrentColumnPath);
			}
			else
			{
				this.strWhere += string.Format(" and a.ColumnID={0}", this.Area_Basic.CurrentColumnId);
			}
			if (!string.IsNullOrEmpty(this.txtStart.Text))
			{
				this.strWhere = this.strWhere + " and a.AwardsDate>='" + this.txtStart.Text + " 0:0:0'";
			}
			if (!string.IsNullOrEmpty(this.txtEnd.Text))
			{
				this.strWhere = this.strWhere + " and a.AwardsDate<='" + this.txtEnd.Text + " 23:59:59'";
			}
			if (!string.IsNullOrEmpty(this.ddlRank.SelectedValue))
			{
				this.strWhere = this.strWhere + " and a.RankCode='" + this.ddlRank.SelectedValue + "'";
			}
			if (!string.IsNullOrEmpty(this.ddlLeve.SelectedValue))
			{
				this.strWhere = this.strWhere + " and a.LeveCode='" + this.ddlLeve.SelectedValue + "'";
			}
			if (!string.IsNullOrEmpty(this.ddlType.SelectedValue))
			{
				this.strWhere = this.strWhere + " and a.TypeCode='" + this.ddlType.SelectedValue + "'";
			}
			string selectedValue;
			if ((selectedValue = this.ddlPassStatus.SelectedValue) != null)
			{
				if (selectedValue == "1")
				{
					this.strWhere += " and a.IsPassSchool=1 ";
					return;
				}
				if (selectedValue == "2")
				{
					this.strWhere += " and a.IsPassCounty=1 ";
					return;
				}
				if (selectedValue == "3")
				{
					this.strWhere += " and a.IsPassCity=1 ";
					return;
				}
				if (!(selectedValue == "4"))
				{
					return;
				}
				this.strWhere += " and a.IsPassProvince=1 ";
			}
		}

		// Token: 0x06000BC3 RID: 3011 RVA: 0x00100A08 File Offset: 0x000FEC08
		protected void btnDelSelect_Click(object sender, EventArgs e)
		{
			for (int i = 0; i < this.gvData.Rows.Count; i++)
			{
				string value = ((HiddenField)this.gvData.Rows[i].FindControl("hfldId")).Value;
				CheckBox checkBox = (CheckBox)this.gvData.Rows[i].FindControl("chkItem1");
				if (checkBox.Checked)
				{
					new YunEdu.BLL.JC_AwardsAttachment().Delete(new Guid(value), "");
					new YunEdu.BLL.JC_TeacherHonors().Delete(new Guid(value));
				}
			}
			this.Bind();
		}

		// Token: 0x06000BC4 RID: 3012 RVA: 0x00100AAF File Offset: 0x000FECAF
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.AspNetPager1.CurrentPageIndex = 1;
			this.Bind();
		}

		// Token: 0x06000BC5 RID: 3013 RVA: 0x00100AC4 File Offset: 0x000FECC4
		private string GetColumnPath(string ColumnId)
		{
			DataSet list = this.bllArea.GetList("ColumnID=" + ColumnId);
			if (list != null && list.Tables.Count > 0 && list.Tables[0].Rows.Count > 0)
			{
				return list.Tables[0].Rows[0]["ColumnPath"].ToString();
			}
			return string.Empty;
		}

		// Token: 0x06000BC6 RID: 3014 RVA: 0x00100B3E File Offset: 0x000FED3E
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x06000BC7 RID: 3015 RVA: 0x00100B48 File Offset: 0x000FED48
		protected void btnAdd_Click(object sender, EventArgs e)
		{
			if (!string.IsNullOrEmpty(base.Request.QueryString["module"]))
			{
				base.Response.Redirect(string.Concat(new string[]
				{
					"JC_TeacherHonors_edit.ASPX?t=",
					DESEncrypt.Decrypt(base.Request.QueryString["MenuId"]),
					"&CtlId=btnAdd&MenuId=",
					base.Request.QueryString["MenuId"],
					"&module=",
					base.Request.QueryString["module"]
				}));
				return;
			}
			base.Response.Redirect("JC_TeacherHonors_edit.ASPX?t=" + DESEncrypt.Decrypt(base.Request.QueryString["MenuId"]) + "&CtlId=btnAdd&MenuId=" + base.Request.QueryString["MenuId"]);
		}

		// Token: 0x06000BC8 RID: 3016 RVA: 0x00100C38 File Offset: 0x000FEE38
		public string FormatTime(object time)
		{
			if (time != null && time.ToString() != string.Empty)
			{
				DateTime dateTime = default(DateTime);
				if (DateTime.TryParse(time.ToString(), out dateTime))
				{
					return dateTime.ToString("yyyy-MM-dd");
				}
			}
			return string.Empty;
		}

		// Token: 0x06000BC9 RID: 3017 RVA: 0x00100C84 File Offset: 0x000FEE84
		protected void btnImport_Click(object sender, EventArgs e)
		{
			try
			{
				if (this.Area_Basic.CurrentLevel < 4)
				{
					MessageBox.Show(this, "请选择学校后再导入！");
				}
				else if (this.fupScore.FileName.Length == 0)
				{
					MessageBox.Show(this, "你没有选择导入的Excel文件！");
				}
				else if (Path.GetExtension(this.fupScore.FileName) != ".xls" && Path.GetExtension(this.fupScore.FileName) != ".xlsx")
				{
					MessageBox.Show(this, "请选择Excel格式“*.xls”的文件！");
				}
				else
				{
					UpLoad upLoad = new UpLoad();
					UpLoad.UploadFileInfo uploadFileInfo = upLoad.UpLoadFileTemp(this.fupScore, base.modelAreaUser.ColumnPath, base.UserName, CodeTable.FileType.files);
					DataTable excelData = DataToExcel.GetExcelData(uploadFileInfo.AbsolutePath);
					this.ImportData(excelData);
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(this, "出现错误：" + ex.Message);
			}
		}

		// Token: 0x06000BCA RID: 3018 RVA: 0x00100D8C File Offset: 0x000FEF8C
		private void ImportData(DataTable dt)
		{
			try
			{
				StringBuilder stringBuilder = new StringBuilder();
				if (!this.CheckExcel(dt))
				{
					MessageBox.Show(this, "导入失败！");
				}
				else
				{
					this.dtRepeat = dt.Clone();
					this.dtRepeat.Clear();
					int num = 0;
					for (int i = 0; i < dt.Rows.Count; i++)
					{
						DataSet list = new YunEdu.BLL.UserInfos().GetList(string.Concat(new object[]
						{
							"IsDelete=0 AND TName='",
							dt.Rows[i]["姓名"],
							"' AND ColumnId=",
							this.Area_Basic.CurrentColumnId
						}));
						if (list.Tables[0].Rows.Count > 0 && !string.IsNullOrEmpty(dt.Rows[i]["获奖荣誉名称"].ToString()))
						{
							YunEdu.Model.JC_TeacherHonors jc_TeacherHonors = new YunEdu.Model.JC_TeacherHonors();
							jc_TeacherHonors.ID = Guid.NewGuid();
							jc_TeacherHonors.ColumnID = new int?(this.Area_Basic.CurrentColumnId.Value);
							jc_TeacherHonors.ColumnPath = new YunEdu.BLL.BM_Areas().GetModel(jc_TeacherHonors.ColumnID.Value).ColumnPath;
							jc_TeacherHonors.CreateDate = new DateTime?(DateTime.Now);
							jc_TeacherHonors.TeacherNo = dt.Rows[i]["UserNo"].ToString();
							jc_TeacherHonors.AwardsName = dt.Rows[i]["获奖荣誉名称"].ToString();
							jc_TeacherHonors.AwardsDesc = dt.Rows[i]["获奖概要"].ToString();
							jc_TeacherHonors.ToAwardsUnit = dt.Rows[i]["授奖单位"].ToString();
							if (list.Tables[0].Rows.Count > 1)
							{
								this.dtRepeat.ImportRow(dt.Rows[i]);
								stringBuilder.Append(string.Concat(new object[]
								{
									"<li>导入的数据，Excel第 ",
									i + 1,
									" 行 ",
									dt.Rows[i]["姓名"],
									"”同名冲突！</li>"
								}));
							}
							else
							{
								string empty = string.Empty;
								DateTime dateTime;
								if (DateTime.TryParse(dt.Rows[i]["获奖日期"].ToString(), out dateTime))
								{
									jc_TeacherHonors.AwardsDate = new DateTime?(DateTime.Parse(dt.Rows[i]["获奖日期"].ToString()));
								}
								if (!string.IsNullOrEmpty(dt.Rows[i]["TypeCode"].ToString()))
								{
									jc_TeacherHonors.TypeCode = dt.Rows[i]["TypeCode"].ToString();
								}
								if (!string.IsNullOrEmpty(dt.Rows[i]["LeveCode"].ToString()))
								{
									jc_TeacherHonors.LeveCode = dt.Rows[i]["LeveCode"].ToString();
								}
								if (!string.IsNullOrEmpty(dt.Rows[i]["RankCode"].ToString()))
								{
									jc_TeacherHonors.RankCode = dt.Rows[i]["RankCode"].ToString();
								}
								DataSet list2 = new YunEdu.BLL.JC_TeacherHonors().GetList(string.Concat(new object[]
								{
									"TeacherNo='",
									dt.Rows[i]["UserNo"],
									"' AND AwardsName='",
									dt.Rows[i]["获奖荣誉名称"],
									"' AND AwardsDate = '",
									dt.Rows[i]["获奖日期"],
									"' AND ToAwardsUnit='",
									dt.Rows[i]["授奖单位"],
									"' "
								}));
								if (list2.Tables[0].Rows.Count > 0)
								{
									stringBuilder.Append(string.Concat(new object[]
									{
										"<li  style=\"color: Black;\">导入数据，Excel第",
										i + 2,
										"行 教师获奖荣誉：“",
										dt.Rows[i]["获奖荣誉名称"],
										"”数据库已存在数据！</li>"
									}));
								}
								else
								{
									new YunEdu.BLL.JC_TeacherHonors().Add(jc_TeacherHonors);
									num++;
								}
							}
						}
					}
					stringBuilder.Append("<li style=\"color: Black;\">成功导入 " + num + "条 教师获奖荣誉！</li>");
					Label label = this.lblMessage;
					label.Text += stringBuilder.ToString();
					this.HandleRepeatStudentName();
				}
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}

		// Token: 0x06000BCB RID: 3019 RVA: 0x001012C0 File Offset: 0x000FF4C0
		private bool CheckExcel(DataTable dt)
		{
			bool flag = false;
			bool flag2 = false;
			bool flag3 = false;
			bool flag4 = false;
			bool flag5 = false;
			bool flag6 = false;
			bool flag7 = false;
			bool flag8 = false;
			bool flag9 = false;
			string text = string.Empty;
			if (dt.Columns.Contains("姓名"))
			{
				flag2 = true;
			}
			if (dt.Columns.Contains("获奖荣誉名称"))
			{
				flag3 = true;
			}
			if (dt.Columns.Contains("教师获奖类别"))
			{
				flag7 = true;
			}
			if (dt.Columns.Contains("获奖级别"))
			{
				flag8 = true;
			}
			if (dt.Columns.Contains("获奖等级"))
			{
				flag9 = true;
			}
			if (dt.Columns.Contains("获奖日期"))
			{
				flag4 = true;
			}
			if (dt.Columns.Contains("获奖概要"))
			{
				flag5 = true;
			}
			if (dt.Columns.Contains("授奖单位"))
			{
				flag6 = true;
			}
			if (!flag2)
			{
				text += "<li>“姓名”标题未找到</li>";
			}
			if (!flag3)
			{
				text += "<li>“获奖荣誉名称”标题未找到</li>";
			}
			if (!flag7)
			{
				text += "<li>“教师获奖类别”标题未找到</li>";
			}
			if (!flag8)
			{
				text += "<li>“获奖级别”标题未找到</li>";
			}
			if (!flag9)
			{
				text += "<li>“获奖等级”标题未找到</li>";
			}
			if (!flag4)
			{
				text += "<li>“获奖日期”标题未找到</li>";
			}
			if (!flag5)
			{
				text += "<li>“获奖概要”标题未找到</li>";
			}
			if (!flag6)
			{
				text += "<li>“授奖单位”标题未找到</li>";
			}
			if (flag2 && flag3 && flag4 && flag5 && flag6)
			{
				flag = true;
			}
			else
			{
				text += "<li>导入文件的标题内容格式不正确！</li>";
			}
			this.lblMessage.Text = text;
			if (flag)
			{
				dt.Columns.Add("UserNo", typeof(object));
				dt.Columns.Add("UserText", typeof(string));
				dt.Columns.Add("TypeCode", typeof(object));
				dt.Columns.Add("LeveCode", typeof(object));
				dt.Columns.Add("RankCode", typeof(object));
				DataSet list = new YunEdu.BLL.Site_Dictionary().GetList(" DictTypeId in(20,22,23) ");
				string text2 = string.Empty;
				for (int i = 0; i < dt.Rows.Count; i++)
				{
					DataSet list2 = new YunEdu.BLL.UserInfos().GetList(string.Concat(new object[]
					{
						"IsDelete=0 AND TName='",
						dt.Rows[i]["姓名"],
						"' AND ColumnId=",
						this.Area_Basic.CurrentColumnId
					}));
					if (list2.Tables[0].Rows.Count == 0)
					{
						object obj = text2;
						text2 = string.Concat(new object[]
						{
							obj,
							"<li>导入数据，Excel第 ",
							i + 2,
							" 行的姓名：“",
							dt.Rows[i]["姓名"],
							"”不存在！</li>"
						});
					}
					else
					{
						dt.Rows[i]["UserNo"] = list2.Tables[0].Rows[0]["UserNo"];
						if (string.IsNullOrEmpty(dt.Rows[i]["获奖荣誉名称"].ToString()))
						{
							object obj2 = text2;
							text2 = string.Concat(new object[]
							{
								obj2,
								"<li>，Excel第 ",
								i + 2,
								" 行的获奖荣誉名称：不能为空！</li>"
							});
						}
						list.Tables[0].DefaultView.RowFilter = "DictTypeId=20 and DictText='" + dt.Rows[i]["教师获奖类别"] + "'";
						if (list.Tables[0].DefaultView.Count == 0)
						{
							object obj3 = text2;
							text2 = string.Concat(new object[]
							{
								obj3,
								"<li>导入数据，Excel第 ",
								i + 2,
								" 行的教师获奖类别：“",
								dt.Rows[i]["教师获奖类别"],
								"”不存在！</li>"
							});
						}
						else
						{
							dt.Rows[i]["TypeCode"] = list.Tables[0].DefaultView.ToTable().Rows[0]["DictValue"];
						}
						list.Tables[0].DefaultView.RowFilter = "DictTypeId=22 and DictText='" + dt.Rows[i]["获奖级别"] + "'";
						if (list.Tables[0].DefaultView.Count == 0)
						{
							object obj4 = text2;
							text2 = string.Concat(new object[]
							{
								obj4,
								"<li>导入数据，Excel第 ",
								i + 2,
								" 行的获奖级别：“",
								dt.Rows[i]["获奖级别"],
								"”不存在！</li>"
							});
						}
						else
						{
							dt.Rows[i]["LeveCode"] = list.Tables[0].DefaultView.ToTable().Rows[0]["DictValue"];
						}
						list.Tables[0].DefaultView.RowFilter = "DictTypeId=23 and DictText='" + dt.Rows[i]["获奖等级"] + "'";
						if (list.Tables[0].DefaultView.Count == 0)
						{
							object obj5 = text2;
							text2 = string.Concat(new object[]
							{
								obj5,
								"<li>导入数据，Excel第 ",
								i + 2,
								" 行的获奖等级：“",
								dt.Rows[i]["获奖等级"],
								"”不存在！</li>"
							});
						}
						else
						{
							dt.Rows[i]["RankCode"] = list.Tables[0].DefaultView.ToTable().Rows[0]["DictValue"];
						}
					}
					dt.Rows[i]["UserText"] = dt.Rows[i]["姓名"] + "|" + dt.Rows[i]["获奖荣誉名称"];
				}
				if (text2 != string.Empty)
				{
					this.lblMessage.Text = text2;
				}
			}
			return flag;
		}

		// Token: 0x06000BCC RID: 3020 RVA: 0x001019D8 File Offset: 0x000FFBD8
		private void HandleRepeatStudentName()
		{
			this.ViewState["dtRepeat"] = this.dtRepeat;
			if (this.dtRepeat.Rows.Count == 0)
			{
				this.pnlRepeat.Visible = false;
				this.PnlList1.Visible = true;
				this.Bind();
				return;
			}
			string text = string.Empty;
			for (int i = 0; i < this.dtRepeat.Rows.Count; i++)
			{
				text = text + "'" + this.dtRepeat.Rows[i]["姓名"].ToString() + "',";
			}
			if (text.Length > 0)
			{
				text = text.Remove(text.LastIndexOf(","), 1);
				this.gvRepeat.DataSource = GetRecordByPageOrder.GetModel("UserInfos", "UserNo,TName,Sex,IdCard,TeachingSubject", "TName in (" + text + ") order by TName", null);
				this.gvRepeat.DataBind();
			}
			this.pnlRepeat.Visible = true;
			this.PnlList1.Visible = false;
		}

		// Token: 0x06000BCD RID: 3021 RVA: 0x00101AE8 File Offset: 0x000FFCE8
		protected void gvRepeat_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			if (e.Row.RowType == DataControlRowType.DataRow)
			{
				DropDownList dropDownList = (DropDownList)e.Row.FindControl("dropRepeat");
				if (dropDownList != null)
				{
					DataRowView dataRowView = (DataRowView)e.Row.DataItem;
					this.dtRepeat.DefaultView.RowFilter = "姓名='" + dataRowView["TName"] + "'";
					dropDownList.DataSource = this.dtRepeat.DefaultView;
					dropDownList.DataTextField = "UserText";
					dropDownList.DataValueField = "UserText";
					dropDownList.DataBind();
					if (this.dtRepeat.DefaultView.Count == 1)
					{
						dropDownList.Items.Insert(0, new ListItem("===请选择===", ""));
					}
					dropDownList.SelectedIndex = (((e.Row.RowIndex + 1) % 2 == 0) ? 0 : 1);
				}
			}
		}

		// Token: 0x06000BCE RID: 3022 RVA: 0x00101BD4 File Offset: 0x000FFDD4
		protected void btnSubmit_Click(object sender, EventArgs e)
		{
			try
			{
				this.dtRepeat = (this.ViewState["dtRepeat"] as DataTable);
				string text = string.Empty;
				foreach (object obj in this.gvRepeat.Rows)
				{
					GridViewRow gridViewRow = (GridViewRow)obj;
					DropDownList dropDownList = this.gvRepeat.Rows[gridViewRow.RowIndex].FindControl("dropRepeat") as DropDownList;
					Guid guid = (Guid)this.gvRepeat.DataKeys[gridViewRow.RowIndex][0];
					for (int i = 0; i < this.dtRepeat.Rows.Count; i++)
					{
						if (this.dtRepeat.Rows[i]["UserText"].ToString() == dropDownList.SelectedValue)
						{
							bool flag = false;
							DataSet list = new YunEdu.BLL.UserInfos().GetList(string.Concat(new object[]
							{
								"IsDelete=0 AND TName='",
								this.dtRepeat.Rows[i]["姓名"],
								"' AND ColumnId=",
								this.Area_Basic.CurrentColumnId
							}));
							if (list.Tables[0].Rows.Count > 0)
							{
								YunEdu.Model.JC_TeacherHonors jc_TeacherHonors = new YunEdu.Model.JC_TeacherHonors();
								jc_TeacherHonors.ID = Guid.NewGuid();
								jc_TeacherHonors.ColumnID = new int?(this.Area_Basic.CurrentColumnId.Value);
								jc_TeacherHonors.ColumnPath = new YunEdu.BLL.BM_Areas().GetModel(jc_TeacherHonors.ColumnID.Value).ColumnPath;
								jc_TeacherHonors.CreateDate = new DateTime?(DateTime.Now);
								jc_TeacherHonors.TeacherNo = this.dtRepeat.Rows[i]["UserNo"].ToString();
								jc_TeacherHonors.AwardsName = this.dtRepeat.Rows[i]["获奖荣誉名称"].ToString();
								jc_TeacherHonors.AwardsDesc = this.dtRepeat.Rows[i]["获奖概要"].ToString();
								jc_TeacherHonors.ToAwardsUnit = this.dtRepeat.Rows[i]["授奖单位"].ToString();
								string empty = string.Empty;
								DateTime dateTime;
								if (DateTime.TryParse(this.dtRepeat.Rows[i]["获奖日期"].ToString(), out dateTime))
								{
									jc_TeacherHonors.AwardsDate = new DateTime?(DateTime.Parse(this.dtRepeat.Rows[i]["获奖日期"].ToString()));
								}
								if (!string.IsNullOrEmpty(this.dtRepeat.Rows[i]["TypeCode"].ToString()))
								{
									jc_TeacherHonors.TypeCode = this.dtRepeat.Rows[i]["TypeCode"].ToString();
								}
								if (!string.IsNullOrEmpty(this.dtRepeat.Rows[i]["LeveCode"].ToString()))
								{
									jc_TeacherHonors.LeveCode = this.dtRepeat.Rows[i]["LeveCode"].ToString();
								}
								if (!string.IsNullOrEmpty(this.dtRepeat.Rows[i]["RankCode"].ToString()))
								{
									jc_TeacherHonors.RankCode = this.dtRepeat.Rows[i]["RankCode"].ToString();
								}
								DataSet list2 = new YunEdu.BLL.JC_TeacherHonors().GetList(string.Concat(new object[]
								{
									"TeacherNo='",
									this.dtRepeat.Rows[i]["UserNo"],
									"' AND AwardsName='",
									this.dtRepeat.Rows[i]["获奖荣誉名称"],
									"' AND AwardsDate = '",
									this.dtRepeat.Rows[i]["获奖日期"],
									"' AND ToAwardsUnit='",
									this.dtRepeat.Rows[i]["授奖单位"],
									"' "
								}));
								if (list2.Tables[0].Rows.Count > 0)
								{
									object obj2 = text;
									text = string.Concat(new object[]
									{
										obj2,
										"<li  style=\"color: Black;\">导入数据，Excel第",
										i + 2,
										"行 教师获奖荣誉：“",
										this.dtRepeat.Rows[i]["获奖荣誉名称"],
										"”数据库已存在数据！</li>"
									});
								}
								else
								{
									flag = new YunEdu.BLL.JC_TeacherHonors().Add(jc_TeacherHonors);
								}
								if (flag)
								{
									object obj3 = text;
									text = string.Concat(new object[]
									{
										obj3,
										"<li style=\"color: Black;\">成功导入 ",
										this.dtRepeat.Rows[i]["StudentNoText"],
										" 教师获奖荣誉！</li>"
									});
								}
								this.dtRepeat.Rows[i].Delete();
							}
						}
					}
				}
				Label label = this.lblMessage;
				label.Text += text;
				this.HandleRepeatStudentName();
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}

		// Token: 0x06000BCF RID: 3023 RVA: 0x001021BC File Offset: 0x001003BC
		protected void btnDownload_Click(object sender, EventArgs e)
		{
			base.Response.ContentType = "application/x-zip-compressed";
			base.Response.AddHeader("Content-Disposition", "attachment;filename=" + this.Context.Server.UrlEncode("教师获奖荣誉模板.xls"));
			string filename = base.Server.MapPath("/Admin/jc_infos/templates/教师获奖荣誉模板.xls");
			base.Response.TransmitFile(filename);
		}

		// Token: 0x06000BD0 RID: 3024 RVA: 0x00102228 File Offset: 0x00100428
		protected void btnCheck_Click(object sender, EventArgs e)
		{
			int num = 0;
			int num2 = 0;
			string empty = string.Empty;
			for (int i = 0; i < this.gvData.Rows.Count; i++)
			{
				string value = ((HiddenField)this.gvData.Rows[i].FindControl("hfldId")).Value;
				CheckBox checkBox = (CheckBox)this.gvData.Rows[i].FindControl("chkItem1");
				if (checkBox.Checked)
				{
					YunEdu.Model.JC_TeacherHonors model = new YunEdu.BLL.JC_TeacherHonors().GetModel(new Guid(value));
					if (model != null)
					{
						if (base.RoleLevel.Contains(4.ToString()))
						{
							model.IsPassSchool = true;
							model.SchoolPassTime = new DateTime?(DateTime.Now);
						}
						else if (base.RoleLevel.Contains(3.ToString()))
						{
							if (model.IsPassSchool)
							{
								model.IsPassCounty = true;
								model.CountyPassTime = new DateTime?(DateTime.Now);
							}
							else
							{
								num2 = 1;
							}
						}
						else if (base.RoleLevel.Contains(2.ToString()))
						{
							if (model.IsPassCounty)
							{
								model.IsPassCity = true;
								model.CitylPassTime = new DateTime?(DateTime.Now);
							}
							else
							{
								num2 = 1;
							}
						}
						else if (base.RoleLevel.Contains(1.ToString()))
						{
							if (model.IsPassCity)
							{
								model.IsPassProvince = true;
								model.ProvincePassTime = new DateTime?(DateTime.Now);
							}
							else
							{
								num2 = 1;
							}
						}
						if ((base.RoleLevel.Contains(4.ToString()) || base.RoleLevel.Contains(3.ToString()) || base.RoleLevel.Contains(2.ToString()) || base.RoleLevel.Contains(1.ToString())) && new YunEdu.BLL.JC_TeacherHonors().Update(model) && num2 == 0)
						{
							num++;
							num2 = 0;
						}
					}
				}
			}
			this.lblMessage.Text = "审核成功" + num + "条";
			this.Bind();
		}

		// Token: 0x040018DC RID: 6364
		private DataSet ds = new DataSet();

		// Token: 0x040018DD RID: 6365
		private AdminCommon ac = new AdminCommon();

		// Token: 0x040018DE RID: 6366
		private string strWhere = string.Empty;

		// Token: 0x040018DF RID: 6367
		private DataTable dtRepeat;

		// Token: 0x040018E0 RID: 6368
		private YunEdu.BLL.BM_Areas bllArea = new YunEdu.BLL.BM_Areas();

		// Token: 0x040018E1 RID: 6369
		private YunEdu.Model.BM_Areas modelArea = new YunEdu.Model.BM_Areas();

		// Token: 0x040018E2 RID: 6370
		private YunEdu.BLL.UserInfos bllUserInfos = new YunEdu.BLL.UserInfos();

		// Token: 0x040018E3 RID: 6371
		private YunEdu.BLL.Site_Dictionary bllDictionary = new YunEdu.BLL.Site_Dictionary();

		// Token: 0x040018E4 RID: 6372
		private new string _userNo = string.Empty;

		// Token: 0x040018E5 RID: 6373
		protected HtmlForm form1;

		// Token: 0x040018E6 RID: 6374
		protected Panel PnlList1;

		// Token: 0x040018E7 RID: 6375
		protected Panel pnlAdminTop;

		// Token: 0x040018E8 RID: 6376
		protected Area_Basic Area_Basic;

		// Token: 0x040018E9 RID: 6377
		protected TextBox txtAreaName;

		// Token: 0x040018EA RID: 6378
		protected TextBox txtStart;

		// Token: 0x040018EB RID: 6379
		protected TextBox txtEnd;

		// Token: 0x040018EC RID: 6380
		protected DropDownList ddlLeve;

		// Token: 0x040018ED RID: 6381
		protected DropDownList ddlType;

		// Token: 0x040018EE RID: 6382
		protected DropDownList ddlRank;

		// Token: 0x040018EF RID: 6383
		protected DropDownList ddlPassStatus;

		// Token: 0x040018F0 RID: 6384
		protected TextBox txtKeywords;

		// Token: 0x040018F1 RID: 6385
		protected Button btnSearch;

		// Token: 0x040018F2 RID: 6386
		protected Panel pnlAdminMB;

		// Token: 0x040018F3 RID: 6387
		protected Panel pnlMb;

		// Token: 0x040018F4 RID: 6388
		protected Button btnOpen;

		// Token: 0x040018F5 RID: 6389
		protected Button btnDelete;

		// Token: 0x040018F6 RID: 6390
		protected Button btnAdd;

		// Token: 0x040018F7 RID: 6391
		protected Button btnCheck;

		// Token: 0x040018F8 RID: 6392
		protected Panel pnlImport;

		// Token: 0x040018F9 RID: 6393
		protected Button btnDownload;

		// Token: 0x040018FA RID: 6394
		protected FileUpload fupScore;

		// Token: 0x040018FB RID: 6395
		protected Button btnImport;

		// Token: 0x040018FC RID: 6396
		protected HtmlInputButton btnZhiDao;

		// Token: 0x040018FD RID: 6397
		protected GridView gvData;

		// Token: 0x040018FE RID: 6398
		protected Panel pnlPage;

		// Token: 0x040018FF RID: 6399
		protected AspNetPager AspNetPager1;

		// Token: 0x04001900 RID: 6400
		protected Panel pnlRepeat;

		// Token: 0x04001901 RID: 6401
		protected GridView gvRepeat;

		// Token: 0x04001902 RID: 6402
		protected Button btnSubmit;

		// Token: 0x04001903 RID: 6403
		protected Label lblMessage;
	}
}
