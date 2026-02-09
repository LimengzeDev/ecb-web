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

namespace ECB.PC.Web.ECB.PC
{
	// Token: 0x02000093 RID: 147
	public class JC_TeacherHonors_list : AdminCommonJC
	{
		// Token: 0x060003B9 RID: 953 RVA: 0x00048C30 File Offset: 0x00046E30
		protected void Page_Load(object sender, EventArgs e)
		{
			this._userNo = base.Request.QueryString["userNo"];
			bool flag = !base.IsPostBack;
			if (flag)
			{
				bool flag2 = !base.RoleLevel.Contains(4.ToString());
				if (flag2)
				{
					this.btnCheck.Visible = false;
				}
				this.Area_Class1.DefaultColumnPath = base.modelAreaUser.ColumnPath;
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

		// Token: 0x060003BA RID: 954 RVA: 0x00048E18 File Offset: 0x00047018
		protected override void OnLoadComplete(EventArgs e)
		{
			base.InitControlAuthority(this);
			bool flag = base.RoleLevel.Contains(6.ToString()) && base.Request.QueryString["module"] != null && base.Request.QueryString["module"].ToLower() == "teacher";
			if (flag)
			{
				this.gvData.Columns[1].Visible = (this.gvData.Columns[2].Visible = false);
			}
			else
			{
				bool flag2 = base.RoleLevel.Contains(4.ToString());
				if (flag2)
				{
					this.gvData.Columns[1].Visible = false;
				}
			}
		}

		// Token: 0x060003BB RID: 955 RVA: 0x00048EF0 File Offset: 0x000470F0
		public void Bind()
		{
			base.CheckIsHistory(false);
			this.GetWhere();
			bool flag = base.Request.QueryString["module"] != null && base.Request.QueryString["module"].ToLower() == "teacher";
			if (flag)
			{
				this.strWhere += string.Format(" and a.TeacherNo='{0}'", base.UserName);
			}
			bool flag2 = !string.IsNullOrEmpty(this._userNo);
			if (flag2)
			{
				this.strWhere += string.Format(" and a.TeacherNo='{0}'", this._userNo);
			}
			string orderField = "a.CreateDate desc";
			bool flag3 = base.modelAreaUser.ColumnDepth == 1;
			if (flag3)
			{
				orderField = "a.IsPassProvince,a.CreateDate desc";
			}
			else
			{
				bool flag4 = base.modelAreaUser.ColumnDepth == 2;
				if (flag4)
				{
					orderField = "a.IsPassCity,a.CreateDate desc";
				}
				else
				{
					bool flag5 = base.modelAreaUser.ColumnDepth == 3;
					if (flag5)
					{
						orderField = "a.IsPassCounty,a.CreateDate desc";
					}
				}
			}
			this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount("JC_TeacherHonors a left join UserInfos b on a.TeacherNo=b.UserNo", this.strWhere, null);
			this.gvData.DataSource = GetRecordByPageOrder.GetList("JC_TeacherHonors a left join UserInfos b on a.TeacherNo=b.UserNo", this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, "a.*,b.TName", this.strWhere, orderField, null);
			this.gvData.DataBind();
		}

		// Token: 0x060003BC RID: 956 RVA: 0x00049068 File Offset: 0x00047268
		public string GetSchoolName(string SchoolId)
		{
			string result = string.Empty;
			bool flag = !string.IsNullOrEmpty(SchoolId);
			if (flag)
			{
				YunEdu.Model.BM_Areas model = new YunEdu.BLL.BM_Areas().GetModel(int.Parse(SchoolId));
				bool flag2 = model != null;
				if (flag2)
				{
					result = model.AreaName;
				}
			}
			return result;
		}

		// Token: 0x060003BD RID: 957 RVA: 0x000490B4 File Offset: 0x000472B4
		public string GetTeacherName(object obj)
		{
			YunEdu.Model.UserInfos modelByUserNo = new YunEdu.BLL.UserInfos().GetModelByUserNo(obj.ToString());
			bool flag = modelByUserNo != null;
			string result;
			if (flag)
			{
				result = modelByUserNo.TName;
			}
			else
			{
				result = string.Empty;
			}
			return result;
		}

		// Token: 0x060003BE RID: 958 RVA: 0x000490F0 File Offset: 0x000472F0
		public string GetType(object obj, string typeName)
		{
			DataTable dataTable = new YunEdu.BLL.Site_DictType().GetAllList().Tables[0];
			string result = string.Empty;
			bool flag = obj != null;
			if (flag)
			{
				dataTable.DefaultView.RowFilter = "DictTypeNo='" + typeName + "'";
				bool flag2 = dataTable.DefaultView.Count > 0;
				if (flag2)
				{
					this.ds.Clear();
					YunEdu.BLL.Site_Dictionary site_Dictionary = this.bllDictionary;
					string[] array = new string[5];
					array[0] = "DictTypeId=";
					int num = 1;
					object obj2 = dataTable.DefaultView.ToTable().Rows[0]["DictTypeId"];
					array[num] = ((obj2 != null) ? obj2.ToString() : null);
					array[2] = " AND DictValue='";
					array[3] = obj.ToString();
					array[4] = "'";
					this.ds = site_Dictionary.GetList(string.Concat(array));
					bool flag3 = this.ds.Tables[0].Rows.Count > 0;
					if (flag3)
					{
						result = this.ds.Tables[0].Rows[0]["DictText"].ToString();
					}
				}
			}
			return result;
		}

		// Token: 0x060003BF RID: 959 RVA: 0x0004922C File Offset: 0x0004742C
		public string GetIdCard(string str)
		{
			bool flag = !string.IsNullOrEmpty(str);
			string result;
			if (flag)
			{
				result = DESEncrypt.Decrypt(str);
			}
			else
			{
				result = string.Empty;
			}
			return result;
		}

		// Token: 0x060003C0 RID: 960 RVA: 0x0004925C File Offset: 0x0004745C
		private void GetWhere()
		{
			this.strWhere = "1=1";
			bool flag = !string.IsNullOrEmpty(this.txtKeywords.Text.Trim());
			if (flag)
			{
				this.strWhere += string.Format("and(a.AwardsName like '%{0}%' or a.ToAwardsUnit like '%{0}%' or b.TName like '%{0}%')", DataSecurity.FilteSQLStrAll(this.txtKeywords.Text.Trim()));
			}
			int? currentLevel = this.Area_Class1.CurrentLevel;
			int num = 4;
			bool flag2 = currentLevel.GetValueOrDefault() < num & currentLevel != null;
			if (flag2)
			{
				this.strWhere += string.Format(" and a.ColumnPath like '{0}%'", this.Area_Class1.CurrentColumnPath);
			}
			else
			{
				this.strWhere += string.Format(" and a.ColumnID={0}", this.Area_Class1.CurrentColumnId);
			}
			bool flag3 = !string.IsNullOrEmpty(this.txtStart.Text);
			if (flag3)
			{
				this.strWhere = this.strWhere + " and a.AwardsDate>='" + this.txtStart.Text + " 0:0:0'";
			}
			bool flag4 = !string.IsNullOrEmpty(this.txtEnd.Text);
			if (flag4)
			{
				this.strWhere = this.strWhere + " and a.AwardsDate<='" + this.txtEnd.Text + " 23:59:59'";
			}
			bool flag5 = !string.IsNullOrEmpty(this.ddlRank.SelectedValue);
			if (flag5)
			{
				this.strWhere = this.strWhere + " and a.RankCode='" + this.ddlRank.SelectedValue + "'";
			}
			bool flag6 = !string.IsNullOrEmpty(this.ddlLeve.SelectedValue);
			if (flag6)
			{
				this.strWhere = this.strWhere + " and a.LeveCode='" + this.ddlLeve.SelectedValue + "'";
			}
			bool flag7 = !string.IsNullOrEmpty(this.ddlType.SelectedValue);
			if (flag7)
			{
				this.strWhere = this.strWhere + " and a.TypeCode='" + this.ddlType.SelectedValue + "'";
			}
			string selectedValue = this.ddlPassStatus.SelectedValue;
			string a = selectedValue;
			if (!(a == "1"))
			{
				if (!(a == "2"))
				{
					if (!(a == "3"))
					{
						if (a == "4")
						{
							this.strWhere += " and a.IsPassProvince=1 ";
						}
					}
					else
					{
						this.strWhere += " and a.IsPassCity=1 ";
					}
				}
				else
				{
					this.strWhere += " and a.IsPassCounty=1 ";
				}
			}
			else
			{
				this.strWhere += " and a.IsPassSchool=1 ";
			}
		}

		// Token: 0x060003C1 RID: 961 RVA: 0x00049530 File Offset: 0x00047730
		protected void btnDelSelect_Click(object sender, EventArgs e)
		{
			for (int i = 0; i < this.gvData.Rows.Count; i++)
			{
				string value = ((HiddenField)this.gvData.Rows[i].FindControl("hfldId")).Value;
				CheckBox checkBox = (CheckBox)this.gvData.Rows[i].FindControl("chkItem1");
				bool @checked = checkBox.Checked;
				if (@checked)
				{
					new YunEdu.BLL.JC_AwardsAttachment().Delete(new Guid(value), "");
					new YunEdu.BLL.JC_TeacherHonors().Delete(new Guid(value));
				}
			}
			this.Bind();
		}

		// Token: 0x060003C2 RID: 962 RVA: 0x000495E8 File Offset: 0x000477E8
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.AspNetPager1.CurrentPageIndex = 1;
			this.Bind();
		}

		// Token: 0x060003C3 RID: 963 RVA: 0x00049600 File Offset: 0x00047800
		private string GetColumnPath(string ColumnId)
		{
			DataSet list = this.bllArea.GetList("ColumnID=" + ColumnId);
			bool flag = list != null && list.Tables.Count > 0 && list.Tables[0].Rows.Count > 0;
			string result;
			if (flag)
			{
				result = list.Tables[0].Rows[0]["ColumnPath"].ToString();
			}
			else
			{
				result = string.Empty;
			}
			return result;
		}

		// Token: 0x060003C4 RID: 964 RVA: 0x00049689 File Offset: 0x00047889
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x060003C5 RID: 965 RVA: 0x00049694 File Offset: 0x00047894
		protected void btnAdd_Click(object sender, EventArgs e)
		{
			bool flag = !string.IsNullOrEmpty(base.Request.QueryString["module"]);
			if (flag)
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
			}
			else
			{
				base.Response.Redirect("JC_TeacherHonors_edit.ASPX?t=" + DESEncrypt.Decrypt(base.Request.QueryString["MenuId"]) + "&CtlId=btnAdd&MenuId=" + base.Request.QueryString["MenuId"]);
			}
		}

		// Token: 0x060003C6 RID: 966 RVA: 0x00049794 File Offset: 0x00047994
		public string FormatTime(object time)
		{
			bool flag = time != null && time.ToString() != string.Empty;
			if (flag)
			{
				DateTime dateTime = default(DateTime);
				bool flag2 = DateTime.TryParse(time.ToString(), out dateTime);
				if (flag2)
				{
					return dateTime.ToString("yyyy-MM-dd");
				}
			}
			return string.Empty;
		}

		// Token: 0x060003C7 RID: 967 RVA: 0x000497F0 File Offset: 0x000479F0
		protected void btnImport_Click(object sender, EventArgs e)
		{
			try
			{
				int? currentLevel = this.Area_Class1.CurrentLevel;
				int num = 4;
				bool flag = currentLevel.GetValueOrDefault() < num & currentLevel != null;
				if (flag)
				{
					MessageBox.Show(this, "请选择学校后再导入！");
				}
				else
				{
					bool flag2 = this.fupScore.FileName.Length == 0;
					if (flag2)
					{
						MessageBox.Show(this, "你没有选择导入的Excel文件！");
					}
					else
					{
						bool flag3 = Path.GetExtension(this.fupScore.FileName) != ".xls" && Path.GetExtension(this.fupScore.FileName) != ".xlsx";
						if (flag3)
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
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(this, "出现错误：" + ex.Message);
			}
		}

		// Token: 0x060003C8 RID: 968 RVA: 0x00049924 File Offset: 0x00047B24
		private void ImportData(DataTable dt)
		{
			try
			{
				StringBuilder stringBuilder = new StringBuilder();
				bool flag = !this.CheckExcel(dt);
				if (flag)
				{
					MessageBox.Show(this, "导入失败！");
				}
				else
				{
					this.dtRepeat = dt.Clone();
					this.dtRepeat.Clear();
					int num = 0;
					int i = 0;
					while (i < dt.Rows.Count)
					{
						YunEdu.BLL.UserInfos userInfos = new YunEdu.BLL.UserInfos();
						string str = "IsDelete=0 AND TName='";
						object obj = dt.Rows[i]["姓名"];
						DataSet list = userInfos.GetList(str + ((obj != null) ? obj.ToString() : null) + "' AND ColumnId=" + this.Area_Class1.CurrentColumnId.ToString());
						bool flag2 = list.Tables[0].Rows.Count > 0 && !string.IsNullOrEmpty(dt.Rows[i]["获奖荣誉名称"].ToString());
						if (flag2)
						{
							YunEdu.Model.JC_TeacherHonors jc_TeacherHonors = new YunEdu.Model.JC_TeacherHonors();
							jc_TeacherHonors.ID = Guid.NewGuid();
							jc_TeacherHonors.ColumnID = new int?(this.Area_Class1.CurrentColumnId.Value);
							jc_TeacherHonors.ColumnPath = new YunEdu.BLL.BM_Areas().GetModel(jc_TeacherHonors.ColumnID.Value).ColumnPath;
							jc_TeacherHonors.CreateDate = new DateTime?(DateTime.Now);
							jc_TeacherHonors.TeacherNo = dt.Rows[i]["UserNo"].ToString();
							jc_TeacherHonors.AwardsName = dt.Rows[i]["获奖荣誉名称"].ToString();
							jc_TeacherHonors.AwardsDesc = dt.Rows[i]["获奖概要"].ToString();
							jc_TeacherHonors.ToAwardsUnit = dt.Rows[i]["授奖单位"].ToString();
							bool flag3 = list.Tables[0].Rows.Count > 1;
							if (flag3)
							{
								this.dtRepeat.ImportRow(dt.Rows[i]);
								StringBuilder stringBuilder2 = stringBuilder;
								string[] array = new string[5];
								array[0] = "<li>导入的数据，Excel第 ";
								array[1] = (i + 1).ToString();
								array[2] = " 行 ";
								int num2 = 3;
								object obj2 = dt.Rows[i]["姓名"];
								array[num2] = ((obj2 != null) ? obj2.ToString() : null);
								array[4] = "”同名冲突！</li>";
								stringBuilder2.Append(string.Concat(array));
							}
							else
							{
								string empty = string.Empty;
								DateTime dateTime;
								bool flag4 = DateTime.TryParse(dt.Rows[i]["获奖日期"].ToString(), out dateTime);
								if (flag4)
								{
									jc_TeacherHonors.AwardsDate = new DateTime?(DateTime.Parse(dt.Rows[i]["获奖日期"].ToString()));
								}
								bool flag5 = !string.IsNullOrEmpty(dt.Rows[i]["TypeCode"].ToString());
								if (flag5)
								{
									jc_TeacherHonors.TypeCode = dt.Rows[i]["TypeCode"].ToString();
								}
								bool flag6 = !string.IsNullOrEmpty(dt.Rows[i]["LeveCode"].ToString());
								if (flag6)
								{
									jc_TeacherHonors.LeveCode = dt.Rows[i]["LeveCode"].ToString();
								}
								bool flag7 = !string.IsNullOrEmpty(dt.Rows[i]["RankCode"].ToString());
								if (flag7)
								{
									jc_TeacherHonors.RankCode = dt.Rows[i]["RankCode"].ToString();
								}
								YunEdu.BLL.JC_TeacherHonors jc_TeacherHonors2 = new YunEdu.BLL.JC_TeacherHonors();
								string[] array2 = new string[9];
								array2[0] = "TeacherNo='";
								int num3 = 1;
								object obj3 = dt.Rows[i]["UserNo"];
								array2[num3] = ((obj3 != null) ? obj3.ToString() : null);
								array2[2] = "' AND AwardsName='";
								int num4 = 3;
								object obj4 = dt.Rows[i]["获奖荣誉名称"];
								array2[num4] = ((obj4 != null) ? obj4.ToString() : null);
								array2[4] = "' AND AwardsDate = '";
								int num5 = 5;
								object obj5 = dt.Rows[i]["获奖日期"];
								array2[num5] = ((obj5 != null) ? obj5.ToString() : null);
								array2[6] = "' AND ToAwardsUnit='";
								int num6 = 7;
								object obj6 = dt.Rows[i]["授奖单位"];
								array2[num6] = ((obj6 != null) ? obj6.ToString() : null);
								array2[8] = "' ";
								DataSet list2 = jc_TeacherHonors2.GetList(string.Concat(array2));
								bool flag8 = list2.Tables[0].Rows.Count > 0;
								if (flag8)
								{
									StringBuilder stringBuilder3 = stringBuilder;
									string[] array3 = new string[5];
									array3[0] = "<li  style=\"color: Black;\">导入数据，Excel第";
									array3[1] = (i + 2).ToString();
									array3[2] = "行 教师获奖荣誉：“";
									int num7 = 3;
									object obj7 = dt.Rows[i]["获奖荣誉名称"];
									array3[num7] = ((obj7 != null) ? obj7.ToString() : null);
									array3[4] = "”数据库已存在数据！</li>";
									stringBuilder3.Append(string.Concat(array3));
								}
								else
								{
									new YunEdu.BLL.JC_TeacherHonors().Add(jc_TeacherHonors);
									num++;
								}
							}
						}
						IL_537:
						i++;
						continue;
						goto IL_537;
					}
					stringBuilder.Append("<li style=\"color: Black;\">成功导入 " + num.ToString() + "条 教师获奖荣誉！</li>");
					Label label = this.lblMessage;
					label.Text += stringBuilder.ToString();
					this.HandleRepeatStudentName();
				}
			}
			catch (Exception)
			{
			}
		}

		// Token: 0x060003C9 RID: 969 RVA: 0x00049EEC File Offset: 0x000480EC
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
			bool flag10 = dt.Columns.Contains("姓名");
			if (flag10)
			{
				flag2 = true;
			}
			bool flag11 = dt.Columns.Contains("获奖荣誉名称");
			if (flag11)
			{
				flag3 = true;
			}
			bool flag12 = dt.Columns.Contains("教师获奖类别");
			if (flag12)
			{
				flag7 = true;
			}
			bool flag13 = dt.Columns.Contains("获奖级别");
			if (flag13)
			{
				flag8 = true;
			}
			bool flag14 = dt.Columns.Contains("获奖等级");
			if (flag14)
			{
				flag9 = true;
			}
			bool flag15 = dt.Columns.Contains("获奖日期");
			if (flag15)
			{
				flag4 = true;
			}
			bool flag16 = dt.Columns.Contains("获奖概要");
			if (flag16)
			{
				flag5 = true;
			}
			bool flag17 = dt.Columns.Contains("授奖单位");
			if (flag17)
			{
				flag6 = true;
			}
			bool flag18 = !flag2;
			if (flag18)
			{
				text += "<li>“姓名”标题未找到</li>";
			}
			bool flag19 = !flag3;
			if (flag19)
			{
				text += "<li>“获奖荣誉名称”标题未找到</li>";
			}
			bool flag20 = !flag7;
			if (flag20)
			{
				text += "<li>“教师获奖类别”标题未找到</li>";
			}
			bool flag21 = !flag8;
			if (flag21)
			{
				text += "<li>“获奖级别”标题未找到</li>";
			}
			bool flag22 = !flag9;
			if (flag22)
			{
				text += "<li>“获奖等级”标题未找到</li>";
			}
			bool flag23 = !flag4;
			if (flag23)
			{
				text += "<li>“获奖日期”标题未找到</li>";
			}
			bool flag24 = !flag5;
			if (flag24)
			{
				text += "<li>“获奖概要”标题未找到</li>";
			}
			bool flag25 = !flag6;
			if (flag25)
			{
				text += "<li>“授奖单位”标题未找到</li>";
			}
			bool flag26 = flag2 && flag3 && flag4 && flag5 && flag6;
			if (flag26)
			{
				flag = true;
			}
			else
			{
				text += "<li>导入文件的标题内容格式不正确！</li>";
			}
			this.lblMessage.Text = text;
			bool flag27 = flag;
			if (flag27)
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
					YunEdu.BLL.UserInfos userInfos = new YunEdu.BLL.UserInfos();
					string str = "IsDelete=0 AND TName='";
					object obj = dt.Rows[i]["姓名"];
					DataSet list2 = userInfos.GetList(str + ((obj != null) ? obj.ToString() : null) + "' AND ColumnId=" + this.Area_Class1.CurrentColumnId.ToString());
					bool flag28 = list2.Tables[0].Rows.Count == 0;
					if (flag28)
					{
						string[] array = new string[6];
						array[0] = text2;
						array[1] = "<li>导入数据，Excel第 ";
						array[2] = (i + 2).ToString();
						array[3] = " 行的姓名：“";
						int num = 4;
						object obj2 = dt.Rows[i]["姓名"];
						array[num] = ((obj2 != null) ? obj2.ToString() : null);
						array[5] = "”不存在！</li>";
						text2 = string.Concat(array);
					}
					else
					{
						dt.Rows[i]["UserNo"] = list2.Tables[0].Rows[0]["UserNo"];
						bool flag29 = string.IsNullOrEmpty(dt.Rows[i]["获奖荣誉名称"].ToString());
						if (flag29)
						{
							text2 = text2 + "<li>，Excel第 " + (i + 2).ToString() + " 行的获奖荣誉名称：不能为空！</li>";
						}
						DataView defaultView = list.Tables[0].DefaultView;
						string str2 = "DictTypeId=20 and DictText='";
						object obj3 = dt.Rows[i]["教师获奖类别"];
						defaultView.RowFilter = str2 + ((obj3 != null) ? obj3.ToString() : null) + "'";
						bool flag30 = list.Tables[0].DefaultView.Count == 0;
						if (flag30)
						{
							string[] array2 = new string[6];
							array2[0] = text2;
							array2[1] = "<li>导入数据，Excel第 ";
							array2[2] = (i + 2).ToString();
							array2[3] = " 行的教师获奖类别：“";
							int num2 = 4;
							object obj4 = dt.Rows[i]["教师获奖类别"];
							array2[num2] = ((obj4 != null) ? obj4.ToString() : null);
							array2[5] = "”不存在！</li>";
							text2 = string.Concat(array2);
						}
						else
						{
							dt.Rows[i]["TypeCode"] = list.Tables[0].DefaultView.ToTable().Rows[0]["DictValue"];
						}
						DataView defaultView2 = list.Tables[0].DefaultView;
						string str3 = "DictTypeId=22 and DictText='";
						object obj5 = dt.Rows[i]["获奖级别"];
						defaultView2.RowFilter = str3 + ((obj5 != null) ? obj5.ToString() : null) + "'";
						bool flag31 = list.Tables[0].DefaultView.Count == 0;
						if (flag31)
						{
							string[] array3 = new string[6];
							array3[0] = text2;
							array3[1] = "<li>导入数据，Excel第 ";
							array3[2] = (i + 2).ToString();
							array3[3] = " 行的获奖级别：“";
							int num3 = 4;
							object obj6 = dt.Rows[i]["获奖级别"];
							array3[num3] = ((obj6 != null) ? obj6.ToString() : null);
							array3[5] = "”不存在！</li>";
							text2 = string.Concat(array3);
						}
						else
						{
							dt.Rows[i]["LeveCode"] = list.Tables[0].DefaultView.ToTable().Rows[0]["DictValue"];
						}
						DataView defaultView3 = list.Tables[0].DefaultView;
						string str4 = "DictTypeId=23 and DictText='";
						object obj7 = dt.Rows[i]["获奖等级"];
						defaultView3.RowFilter = str4 + ((obj7 != null) ? obj7.ToString() : null) + "'";
						bool flag32 = list.Tables[0].DefaultView.Count == 0;
						if (flag32)
						{
							string[] array4 = new string[6];
							array4[0] = text2;
							array4[1] = "<li>导入数据，Excel第 ";
							array4[2] = (i + 2).ToString();
							array4[3] = " 行的获奖等级：“";
							int num4 = 4;
							object obj8 = dt.Rows[i]["获奖等级"];
							array4[num4] = ((obj8 != null) ? obj8.ToString() : null);
							array4[5] = "”不存在！</li>";
							text2 = string.Concat(array4);
						}
						else
						{
							dt.Rows[i]["RankCode"] = list.Tables[0].DefaultView.ToTable().Rows[0]["DictValue"];
						}
					}
					DataRow dataRow = dt.Rows[i];
					string columnName = "UserText";
					object obj9 = dt.Rows[i]["姓名"];
					string str5 = (obj9 != null) ? obj9.ToString() : null;
					string str6 = "|";
					object obj10 = dt.Rows[i]["获奖荣誉名称"];
					dataRow[columnName] = str5 + str6 + ((obj10 != null) ? obj10.ToString() : null);
				}
				bool flag33 = text2 != string.Empty;
				if (flag33)
				{
					this.lblMessage.Text = text2;
				}
			}
			return flag;
		}

		// Token: 0x060003CA RID: 970 RVA: 0x0004A6E8 File Offset: 0x000488E8
		private void HandleRepeatStudentName()
		{
			this.ViewState["dtRepeat"] = this.dtRepeat;
			bool flag = this.dtRepeat.Rows.Count == 0;
			if (flag)
			{
				this.pnlRepeat.Visible = false;
				this.PnlList1.Visible = true;
				this.Bind();
			}
			else
			{
				string text = string.Empty;
				for (int i = 0; i < this.dtRepeat.Rows.Count; i++)
				{
					text = text + "'" + this.dtRepeat.Rows[i]["姓名"].ToString() + "',";
				}
				bool flag2 = text.Length > 0;
				if (flag2)
				{
					text = text.Remove(text.LastIndexOf(","), 1);
					this.gvRepeat.DataSource = GetRecordByPageOrder.GetModel("UserInfos", "UserNo,TName,Sex,IdCard,TeachingSubject", "TName in (" + text + ") order by TName", null);
					this.gvRepeat.DataBind();
				}
				this.pnlRepeat.Visible = true;
				this.PnlList1.Visible = false;
			}
		}

		// Token: 0x060003CB RID: 971 RVA: 0x0004A81C File Offset: 0x00048A1C
		protected void gvRepeat_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			bool flag = e.Row.RowType == DataControlRowType.DataRow;
			if (flag)
			{
				DropDownList dropDownList = (DropDownList)e.Row.FindControl("dropRepeat");
				bool flag2 = dropDownList != null;
				if (flag2)
				{
					DataRowView dataRowView = (DataRowView)e.Row.DataItem;
					DataView defaultView = this.dtRepeat.DefaultView;
					string str = "姓名='";
					object obj = dataRowView["TName"];
					defaultView.RowFilter = str + ((obj != null) ? obj.ToString() : null) + "'";
					dropDownList.DataSource = this.dtRepeat.DefaultView;
					dropDownList.DataTextField = "UserText";
					dropDownList.DataValueField = "UserText";
					dropDownList.DataBind();
					bool flag3 = this.dtRepeat.DefaultView.Count == 1;
					if (flag3)
					{
						dropDownList.Items.Insert(0, new ListItem("===请选择===", ""));
					}
					dropDownList.SelectedIndex = (((e.Row.RowIndex + 1) % 2 == 0) ? 0 : 1);
				}
			}
		}

		// Token: 0x060003CC RID: 972 RVA: 0x0004A930 File Offset: 0x00048B30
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
						bool flag = this.dtRepeat.Rows[i]["UserText"].ToString() == dropDownList.SelectedValue;
						if (flag)
						{
							bool flag2 = false;
							YunEdu.BLL.UserInfos userInfos = new YunEdu.BLL.UserInfos();
							string str = "IsDelete=0 AND TName='";
							object obj2 = this.dtRepeat.Rows[i]["姓名"];
							DataSet list = userInfos.GetList(str + ((obj2 != null) ? obj2.ToString() : null) + "' AND ColumnId=" + this.Area_Class1.CurrentColumnId.ToString());
							bool flag3 = list.Tables[0].Rows.Count > 0;
							if (flag3)
							{
								YunEdu.Model.JC_TeacherHonors jc_TeacherHonors = new YunEdu.Model.JC_TeacherHonors();
								jc_TeacherHonors.ID = Guid.NewGuid();
								jc_TeacherHonors.ColumnID = new int?(this.Area_Class1.CurrentColumnId.Value);
								jc_TeacherHonors.ColumnPath = new YunEdu.BLL.BM_Areas().GetModel(jc_TeacherHonors.ColumnID.Value).ColumnPath;
								jc_TeacherHonors.CreateDate = new DateTime?(DateTime.Now);
								jc_TeacherHonors.TeacherNo = this.dtRepeat.Rows[i]["UserNo"].ToString();
								jc_TeacherHonors.AwardsName = this.dtRepeat.Rows[i]["获奖荣誉名称"].ToString();
								jc_TeacherHonors.AwardsDesc = this.dtRepeat.Rows[i]["获奖概要"].ToString();
								jc_TeacherHonors.ToAwardsUnit = this.dtRepeat.Rows[i]["授奖单位"].ToString();
								string empty = string.Empty;
								DateTime dateTime;
								bool flag4 = DateTime.TryParse(this.dtRepeat.Rows[i]["获奖日期"].ToString(), out dateTime);
								if (flag4)
								{
									jc_TeacherHonors.AwardsDate = new DateTime?(DateTime.Parse(this.dtRepeat.Rows[i]["获奖日期"].ToString()));
								}
								bool flag5 = !string.IsNullOrEmpty(this.dtRepeat.Rows[i]["TypeCode"].ToString());
								if (flag5)
								{
									jc_TeacherHonors.TypeCode = this.dtRepeat.Rows[i]["TypeCode"].ToString();
								}
								bool flag6 = !string.IsNullOrEmpty(this.dtRepeat.Rows[i]["LeveCode"].ToString());
								if (flag6)
								{
									jc_TeacherHonors.LeveCode = this.dtRepeat.Rows[i]["LeveCode"].ToString();
								}
								bool flag7 = !string.IsNullOrEmpty(this.dtRepeat.Rows[i]["RankCode"].ToString());
								if (flag7)
								{
									jc_TeacherHonors.RankCode = this.dtRepeat.Rows[i]["RankCode"].ToString();
								}
								YunEdu.BLL.JC_TeacherHonors jc_TeacherHonors2 = new YunEdu.BLL.JC_TeacherHonors();
								string[] array = new string[9];
								array[0] = "TeacherNo='";
								int num = 1;
								object obj3 = this.dtRepeat.Rows[i]["UserNo"];
								array[num] = ((obj3 != null) ? obj3.ToString() : null);
								array[2] = "' AND AwardsName='";
								int num2 = 3;
								object obj4 = this.dtRepeat.Rows[i]["获奖荣誉名称"];
								array[num2] = ((obj4 != null) ? obj4.ToString() : null);
								array[4] = "' AND AwardsDate = '";
								int num3 = 5;
								object obj5 = this.dtRepeat.Rows[i]["获奖日期"];
								array[num3] = ((obj5 != null) ? obj5.ToString() : null);
								array[6] = "' AND ToAwardsUnit='";
								int num4 = 7;
								object obj6 = this.dtRepeat.Rows[i]["授奖单位"];
								array[num4] = ((obj6 != null) ? obj6.ToString() : null);
								array[8] = "' ";
								DataSet list2 = jc_TeacherHonors2.GetList(string.Concat(array));
								bool flag8 = list2.Tables[0].Rows.Count > 0;
								if (flag8)
								{
									string[] array2 = new string[6];
									array2[0] = text;
									array2[1] = "<li  style=\"color: Black;\">导入数据，Excel第";
									array2[2] = (i + 2).ToString();
									array2[3] = "行 教师获奖荣誉：“";
									int num5 = 4;
									object obj7 = this.dtRepeat.Rows[i]["获奖荣誉名称"];
									array2[num5] = ((obj7 != null) ? obj7.ToString() : null);
									array2[5] = "”数据库已存在数据！</li>";
									text = string.Concat(array2);
								}
								else
								{
									flag2 = new YunEdu.BLL.JC_TeacherHonors().Add(jc_TeacherHonors);
								}
								bool flag9 = flag2;
								if (flag9)
								{
									string str2 = text;
									string str3 = "<li style=\"color: Black;\">成功导入 ";
									object obj8 = this.dtRepeat.Rows[i]["StudentNoText"];
									text = str2 + str3 + ((obj8 != null) ? obj8.ToString() : null) + " 教师获奖荣誉！</li>";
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
			catch (Exception)
			{
			}
		}

		// Token: 0x060003CD RID: 973 RVA: 0x0004AF9C File Offset: 0x0004919C
		protected void btnDownload_Click(object sender, EventArgs e)
		{
			base.Response.ContentType = "application/x-zip-compressed";
			base.Response.AddHeader("Content-Disposition", "attachment;filename=" + this.Context.Server.UrlEncode("教师获奖荣誉模板.xls"));
			string filename = base.Server.MapPath("/Admin/jc_infos/templates/教师获奖荣誉模板.xls");
			base.Response.TransmitFile(filename);
		}

		// Token: 0x060003CE RID: 974 RVA: 0x0004B00C File Offset: 0x0004920C
		protected void btnCheck_Click(object sender, EventArgs e)
		{
			int num = 0;
			int num2 = 0;
			string empty = string.Empty;
			for (int i = 0; i < this.gvData.Rows.Count; i++)
			{
				string value = ((HiddenField)this.gvData.Rows[i].FindControl("hfldId")).Value;
				CheckBox checkBox = (CheckBox)this.gvData.Rows[i].FindControl("chkItem1");
				bool @checked = checkBox.Checked;
				if (@checked)
				{
					YunEdu.Model.JC_TeacherHonors model = new YunEdu.BLL.JC_TeacherHonors().GetModel(new Guid(value));
					bool flag = model != null;
					if (flag)
					{
						bool flag2 = base.RoleLevel.Contains(4.ToString());
						if (flag2)
						{
							model.IsPassSchool = true;
							model.SchoolPassTime = new DateTime?(DateTime.Now);
						}
						bool flag3 = base.RoleLevel.Contains(4.ToString()) && new YunEdu.BLL.JC_TeacherHonors().Update(model);
						if (flag3)
						{
							bool flag4 = num2 == 0;
							if (flag4)
							{
								num++;
								num2 = 0;
							}
						}
					}
				}
			}
			this.lblMessage.Text = "审核成功" + num.ToString() + "条";
			this.Bind();
		}

		// Token: 0x04000866 RID: 2150
		private DataSet ds = new DataSet();

		// Token: 0x04000867 RID: 2151
		private string strWhere = string.Empty;

		// Token: 0x04000868 RID: 2152
		private DataTable dtRepeat = null;

		// Token: 0x04000869 RID: 2153
		private YunEdu.BLL.BM_Areas bllArea = new YunEdu.BLL.BM_Areas();

		// Token: 0x0400086A RID: 2154
		private YunEdu.Model.BM_Areas modelArea = new YunEdu.Model.BM_Areas();

		// Token: 0x0400086B RID: 2155
		private YunEdu.BLL.UserInfos bllUserInfos = new YunEdu.BLL.UserInfos();

		// Token: 0x0400086C RID: 2156
		private YunEdu.BLL.Site_Dictionary bllDictionary = new YunEdu.BLL.Site_Dictionary();

		// Token: 0x0400086D RID: 2157
		private new string _userNo = string.Empty;

		// Token: 0x0400086E RID: 2158
		protected HtmlForm form1;

		// Token: 0x0400086F RID: 2159
		protected Panel PnlList1;

		// Token: 0x04000870 RID: 2160
		protected Panel pnlAdminTop;

		// Token: 0x04000871 RID: 2161
		protected Area_Basic Area_Class1;

		// Token: 0x04000872 RID: 2162
		protected TextBox txtStart;

		// Token: 0x04000873 RID: 2163
		protected TextBox txtEnd;

		// Token: 0x04000874 RID: 2164
		protected DropDownList ddlLeve;

		// Token: 0x04000875 RID: 2165
		protected DropDownList ddlType;

		// Token: 0x04000876 RID: 2166
		protected DropDownList ddlRank;

		// Token: 0x04000877 RID: 2167
		protected DropDownList ddlPassStatus;

		// Token: 0x04000878 RID: 2168
		protected TextBox txtKeywords;

		// Token: 0x04000879 RID: 2169
		protected Button btnSearch;

		// Token: 0x0400087A RID: 2170
		protected Panel pnlAdminMB;

		// Token: 0x0400087B RID: 2171
		protected Panel pnlMb;

		// Token: 0x0400087C RID: 2172
		protected Button btnOpen;

		// Token: 0x0400087D RID: 2173
		protected Button btnDelete;

		// Token: 0x0400087E RID: 2174
		protected Button btnAdd;

		// Token: 0x0400087F RID: 2175
		protected Button btnCheck;

		// Token: 0x04000880 RID: 2176
		protected Panel pnlImport;

		// Token: 0x04000881 RID: 2177
		protected Button btnDownload;

		// Token: 0x04000882 RID: 2178
		protected FileUpload fupScore;

		// Token: 0x04000883 RID: 2179
		protected Button btnImport;

		// Token: 0x04000884 RID: 2180
		protected HtmlInputButton btnZhiDao;

		// Token: 0x04000885 RID: 2181
		protected GridView gvData;

		// Token: 0x04000886 RID: 2182
		protected Panel pnlPage;

		// Token: 0x04000887 RID: 2183
		protected AspNetPager AspNetPager1;

		// Token: 0x04000888 RID: 2184
		protected Panel pnlRepeat;

		// Token: 0x04000889 RID: 2185
		protected GridView gvRepeat;

		// Token: 0x0400088A RID: 2186
		protected Button btnSubmit;

		// Token: 0x0400088B RID: 2187
		protected Label lblMessage;
	}
}
