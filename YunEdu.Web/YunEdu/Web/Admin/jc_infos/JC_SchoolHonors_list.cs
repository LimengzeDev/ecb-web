using System;
using System.Data;
using System.IO;
using System.Text;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using NPOI.HSSF.UserModel;
using NPOI.SS.UserModel;
using Wuqi.Webdiyer;
using XYArea.Basic;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Common.DEncrypt;
using YunEdu.Model;

namespace YunEdu.Web.Admin.jc_infos
{
	// Token: 0x02000169 RID: 361
	public class JC_SchoolHonors_list : AdminCommonJC
	{
		// Token: 0x06000A33 RID: 2611 RVA: 0x000DFBEA File Offset: 0x000DDDEA
		protected void Page_Load(object sender, EventArgs e)
		{
			this.Area_Basic1.DefaultColumnPath = base.modelAreaUser.ColumnPath;
			if (!base.IsPostBack)
			{
				base.PreRenderComplete += this.Page_Render;
			}
		}

		// Token: 0x06000A34 RID: 2612 RVA: 0x000DFC1C File Offset: 0x000DDE1C
		protected void Page_Render(object sender, EventArgs e)
		{
			this.Bind();
			this.DropBind();
			this.OnLoadComplete(e);
		}

		// Token: 0x06000A35 RID: 2613 RVA: 0x000DFC31 File Offset: 0x000DDE31
		protected override void OnLoadComplete(EventArgs e)
		{
			base.InitControlAuthority(this);
			this.chkAll1.Visible = this.btnDelete.Visible;
			this.chkAll1.Checked = false;
		}

		// Token: 0x06000A36 RID: 2614 RVA: 0x000DFC5C File Offset: 0x000DDE5C
		private void DropBind()
		{
			this.ddlLeve.DataSource = new YunEdu.BLL.Site_Dictionary().GetList("DictTypeId = 22");
			this.ddlLeve.DataTextField = "DictText";
			this.ddlLeve.DataValueField = "DictValue";
			this.ddlLeve.DataBind();
			this.ddlLeve.Items.Insert(0, new ListItem("==请选择级别==", ""));
		}

		// Token: 0x06000A37 RID: 2615 RVA: 0x000DFCD0 File Offset: 0x000DDED0
		public void Bind()
		{
			string where = this.GetWhere();
			this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount("JC_SchoolHonors", where, null);
			this.AspNetPager1.PageSize = 8;
			this.dlData.DataSource = GetRecordByPageOrder.GetList("JC_SchoolHonors", this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, "*", where, "AwardsDate desc,CreateDate desc", null);
			this.dlData.DataBind();
		}

		// Token: 0x06000A38 RID: 2616 RVA: 0x000DFD4C File Offset: 0x000DDF4C
		public string GetSchoolName(string SchoolId)
		{
			string result = string.Empty;
			if (!string.IsNullOrEmpty(SchoolId))
			{
				YunEdu.Model.BM_Areas model = new YunEdu.BLL.BM_Areas().GetModel(int.Parse(SchoolId));
				result = model.AreaName;
			}
			return result;
		}

		// Token: 0x06000A39 RID: 2617 RVA: 0x000DFD80 File Offset: 0x000DDF80
		public string GetImgUrl(string strId)
		{
			string result = string.Empty;
			if (!string.IsNullOrEmpty(strId))
			{
				DataSet list = new YunEdu.BLL.JC_AwardsAttachment().GetList("HonorCode='" + strId + "' order by UploadDate");
				if (list.Tables[0].Rows.Count > 0)
				{
					result = list.Tables[0].Rows[0]["FilePath"].ToString();
				}
			}
			return result;
		}

		// Token: 0x06000A3A RID: 2618 RVA: 0x000DFDF8 File Offset: 0x000DDFF8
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
					this.ds = new YunEdu.BLL.Site_Dictionary().GetList(string.Concat(new object[]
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

		// Token: 0x06000A3B RID: 2619 RVA: 0x000DFF0C File Offset: 0x000DE10C
		protected void btnDelSelect_Click(object sender, EventArgs e)
		{
			for (int i = 0; i < this.dlData.Items.Count; i++)
			{
				string value = ((HiddenField)this.dlData.Items[i].FindControl("hfldId")).Value;
				CheckBox checkBox = (CheckBox)this.dlData.Items[i].FindControl("chkItem1");
				if (checkBox.Checked)
				{
					new YunEdu.BLL.JC_AwardsAttachment().Delete(new Guid(value), "");
					new YunEdu.BLL.JC_SchoolHonors().Delete(new Guid(value));
				}
			}
			this.Bind();
		}

		// Token: 0x06000A3C RID: 2620 RVA: 0x000DFFB3 File Offset: 0x000DE1B3
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x06000A3D RID: 2621 RVA: 0x000DFFBC File Offset: 0x000DE1BC
		private string GetWhere()
		{
			if (!string.IsNullOrEmpty(this.hdSchoolId.Value))
			{
				this.Area_Basic1.CurrentColumnPath = this.bllArea.GetModel(int.Parse(this.hdSchoolId.Value)).ColumnPath;
			}
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendFormat("(CHARINDEX('{0}|',ColumnPath)>0 OR ColumnID={1}) ", this.Area_Basic1.CurrentColumnPath, this.Area_Basic1.CurrentColumnId);
			if (!string.IsNullOrEmpty(this.txtKeywords.Text.Trim()))
			{
				stringBuilder.AppendFormat("and(AwardsName like '%{0}%')", DataSecurity.FilteSQLStrAll(this.txtKeywords.Text.Trim()));
			}
			if (!string.IsNullOrEmpty(this.ddlLeve.SelectedValue))
			{
				stringBuilder.AppendFormat(" and LeveCode='{0}'", this.ddlLeve.SelectedValue);
			}
			if (!string.IsNullOrEmpty(this.txtStartTime.Text))
			{
				stringBuilder.AppendFormat(" and AwardsDate>='{0}'", this.txtStartTime.Text);
			}
			if (!string.IsNullOrEmpty(this.txtEndTime.Text))
			{
				stringBuilder.AppendFormat(" and AwardsDate<='{0}'", this.txtEndTime.Text);
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06000A3E RID: 2622 RVA: 0x000E00EC File Offset: 0x000DE2EC
		private string GetColumnPath(string ColumnId)
		{
			DataSet list = this.bllArea.GetList("ColumnID=" + ColumnId);
			if (list != null && list.Tables.Count > 0 && list.Tables[0].Rows.Count > 0)
			{
				return list.Tables[0].Rows[0]["ColumnPath"].ToString();
			}
			return string.Empty;
		}

		// Token: 0x06000A3F RID: 2623 RVA: 0x000E0166 File Offset: 0x000DE366
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x06000A40 RID: 2624 RVA: 0x000E0170 File Offset: 0x000DE370
		protected void btnAdd_Click(object sender, EventArgs e)
		{
			base.Response.Redirect(string.Concat(new string[]
			{
				"JC_SchoolHonors_edit.ASPX?t=",
				DESEncrypt.Decrypt(base.Request.QueryString["MenuId"]),
				"&MenuId=",
				base.Request.QueryString["MenuId"],
				"&ctlId=",
				this.btnAdd.ClientID
			}));
		}

		// Token: 0x06000A41 RID: 2625 RVA: 0x000E01F0 File Offset: 0x000DE3F0
		public string FormatTime(object time)
		{
			if (time != null || time.ToString() != string.Empty)
			{
				DateTime dateTime = default(DateTime);
				if (DateTime.TryParse(time.ToString(), out dateTime))
				{
					return dateTime.ToString("yyyy-MM-dd");
				}
			}
			return string.Empty;
		}

		// Token: 0x06000A42 RID: 2626 RVA: 0x000E023C File Offset: 0x000DE43C
		protected void btnImport_Click(object sender, EventArgs e)
		{
			try
			{
				if (this.Area_Basic1.CurrentLevel < 4)
				{
					MessageBox.ResponseScript(this, "layer.msg('请选择学校后再导入!');");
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
					this.Bind();
				}
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}

		// Token: 0x06000A43 RID: 2627 RVA: 0x000E0338 File Offset: 0x000DE538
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
					int num = 0;
					for (int i = 0; i < dt.Rows.Count; i++)
					{
						if (!string.IsNullOrEmpty(dt.Rows[i]["荣誉名称"].ToString()))
						{
							YunEdu.Model.JC_SchoolHonors jc_SchoolHonors = new YunEdu.Model.JC_SchoolHonors();
							jc_SchoolHonors.ColumnID = this.Area_Basic1.CurrentColumnId;
							jc_SchoolHonors.ColumnPath = this.Area_Basic1.CurrentColumnPath;
							jc_SchoolHonors.CreateDate = new DateTime?(DateTime.Now);
							jc_SchoolHonors.AwardsName = dt.Rows[i]["荣誉名称"].ToString();
							jc_SchoolHonors.AwardsDesc = dt.Rows[i]["获奖概要"].ToString();
							jc_SchoolHonors.ToAwardsUnit = dt.Rows[i]["授奖单位"].ToString();
							jc_SchoolHonors.ID = Guid.NewGuid();
							string empty = string.Empty;
							DateTime dateTime;
							if (DateTime.TryParse(dt.Rows[i]["获奖日期"].ToString(), out dateTime))
							{
								jc_SchoolHonors.AwardsDate = new DateTime?(DateTime.Parse(dt.Rows[i]["获奖日期"].ToString()));
							}
							if (!string.IsNullOrEmpty(dt.Rows[i]["TypeCode"].ToString()))
							{
								jc_SchoolHonors.TypeCode = dt.Rows[i]["TypeCode"].ToString();
								if (!string.IsNullOrEmpty(dt.Rows[i]["LeveCode"].ToString()))
								{
									jc_SchoolHonors.LeveCode = dt.Rows[i]["LeveCode"].ToString();
									if (!string.IsNullOrEmpty(dt.Rows[i]["RankCode"].ToString()))
									{
										jc_SchoolHonors.RankCode = dt.Rows[i]["RankCode"].ToString();
										DataSet list = new YunEdu.BLL.JC_SchoolHonors().GetList(string.Concat(new object[]
										{
											"AwardsName='",
											dt.Rows[i]["荣誉名称"],
											"' AND AwardsDate = '",
											dt.Rows[i]["获奖日期"],
											"' AND ToAwardsUnit='",
											dt.Rows[i]["授奖单位"],
											"' "
										}));
										if (list.Tables[0].Rows.Count > 0)
										{
											stringBuilder.Append(string.Concat(new object[]
											{
												"<li  style=\"color: Black;\">导入数据，Excel第",
												i + 2,
												"行 学校荣誉：“",
												dt.Rows[i]["荣誉名称"],
												"” 数据库已存在数据！</li>"
											}));
										}
										else
										{
											new YunEdu.BLL.JC_SchoolHonors().Add(jc_SchoolHonors);
											num++;
										}
									}
									else
									{
										stringBuilder.Append("<li>导入数据，Excel第" + (i + 2) + "行 学校荣誉：获奖等级 不能为空！</li>");
									}
								}
								else
								{
									stringBuilder.Append("<li>导入数据，Excel第" + (i + 2) + "行 学校荣誉：获奖级别 不能为空！</li>");
								}
							}
							else
							{
								stringBuilder.Append("<li>导入数据，Excel第" + (i + 2) + "行 学校荣誉：获奖类别 不能为空！</li>");
							}
						}
					}
					stringBuilder.Append("<li style=\"color: Black;\">成功导入 " + num + "条 学校荣誉！</li>");
					Label label = this.lblMessage;
					label.Text += stringBuilder.ToString();
				}
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}

		// Token: 0x06000A44 RID: 2628 RVA: 0x000E0748 File Offset: 0x000DE948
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
			string text = string.Empty;
			if (dt.Columns.Contains("荣誉名称"))
			{
				flag2 = true;
			}
			if (dt.Columns.Contains("获奖类别"))
			{
				flag6 = true;
			}
			if (dt.Columns.Contains("获奖级别"))
			{
				flag7 = true;
			}
			if (dt.Columns.Contains("获奖等级"))
			{
				flag8 = true;
			}
			if (dt.Columns.Contains("获奖日期"))
			{
				flag3 = true;
			}
			if (dt.Columns.Contains("获奖概要"))
			{
				flag4 = true;
			}
			if (dt.Columns.Contains("授奖单位"))
			{
				flag5 = true;
			}
			if (!flag2)
			{
				text += "<li>“荣誉名称”标题未找到</li>";
			}
			if (!flag6)
			{
				text += "<li>“获奖类别”标题未找到</li>";
			}
			if (!flag7)
			{
				text += "<li>“获奖级别”标题未找到</li>";
			}
			if (!flag8)
			{
				text += "<li>“获奖等级”标题未找到</li>";
			}
			if (!flag3)
			{
				text += "<li>“获奖日期”标题未找到</li>";
			}
			if (!flag4)
			{
				text += "<li>“获奖概要”标题未找到</li>";
			}
			if (!flag5)
			{
				text += "<li>“授奖单位”标题未找到</li>";
			}
			if (flag2 && flag3 && flag4 && flag5)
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
				dt.Columns.Add("TypeCode", typeof(object));
				dt.Columns.Add("LeveCode", typeof(object));
				dt.Columns.Add("RankCode", typeof(object));
				DataSet list = new YunEdu.BLL.Site_Dictionary().GetList(" DictTypeId in(20,22,23) ");
				string text2 = string.Empty;
				for (int i = 0; i < dt.Rows.Count; i++)
				{
					if (string.IsNullOrEmpty(dt.Rows[i]["荣誉名称"].ToString()))
					{
						object obj = text2;
						text2 = string.Concat(new object[]
						{
							obj,
							"<li>，Excel第 ",
							i + 2,
							" 行的荣誉名称：不能为空！</li>"
						});
					}
					list.Tables[0].DefaultView.RowFilter = "DictTypeId=20 and DictText='" + dt.Rows[i]["获奖类别"] + "'";
					if (list.Tables[0].DefaultView.Count == 0)
					{
						object obj2 = text2;
						text2 = string.Concat(new object[]
						{
							obj2,
							"<li>导入数据，Excel第 ",
							i + 2,
							" 行的获奖类别：“",
							dt.Rows[i]["获奖类别"],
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
						object obj3 = text2;
						text2 = string.Concat(new object[]
						{
							obj3,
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
						object obj4 = text2;
						text2 = string.Concat(new object[]
						{
							obj4,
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
				if (text2 != string.Empty)
				{
					this.lblMessage.Text = text2;
				}
			}
			return flag;
		}

		// Token: 0x06000A45 RID: 2629 RVA: 0x000E0C9C File Offset: 0x000DEE9C
		protected void btnDownload_Click(object sender, EventArgs e)
		{
			base.Response.ContentType = "application/x-zip-compressed";
			base.Response.AddHeader("Content-Disposition", "attachment;filename=" + this.Context.Server.UrlEncode("学校荣誉模板.xls"));
			string filename = base.Server.MapPath("/Admin/jc_infos/templates/学校荣誉模板.xls");
			base.Response.TransmitFile(filename);
		}

		// Token: 0x06000A46 RID: 2630 RVA: 0x000E0D08 File Offset: 0x000DEF08
		protected void btnExport_Click(object sender, EventArgs e)
		{
			if (this.Area_Basic1.CurrentLevel < 4)
			{
				MessageBox.ResponseScript(this, "layer.msg('请选择学校!导出');");
				return;
			}
			DataTable dataTable = new YunEdu.BLL.JC_SchoolHonors().GetList("ColumnID=" + this.Area_Basic1.CurrentColumnId, "AwardsName 荣誉名称,(SELECT DictText FROM Site_Dictionary WHERE DictTypeId=20 AND DictValue=TypeCode)类别,(SELECT DictText FROM Site_Dictionary WHERE DictTypeId=22 AND DictValue=LeveCode)级别,(SELECT DictText FROM Site_Dictionary WHERE DictTypeId=23 AND DictValue=RankCode)等级,ToAwardsUnit 授奖单位,CONVERT(varchar(100),AwardsDate,23)获奖日期").Tables[0];
			HSSFWorkbook hssfworkbook = new HSSFWorkbook();
			ISheet sheet = hssfworkbook.CreateSheet("Sheet1");
			IRow row = sheet.CreateRow(0);
			ICellStyle cellStyle = hssfworkbook.CreateCellStyle();
			IFont font = hssfworkbook.CreateFont();
			font.IsBold = true;
			cellStyle.SetFont(font);
			foreach (object obj in dataTable.Columns)
			{
				DataColumn dataColumn = (DataColumn)obj;
				row.CreateCell(row.Cells.Count).SetCellValue(dataColumn.ColumnName);
				row.GetCell(row.Cells.Count - 1).CellStyle = cellStyle;
			}
			foreach (object obj2 in dataTable.Rows)
			{
				DataRow dataRow = (DataRow)obj2;
				IRow row2 = sheet.CreateRow(sheet.PhysicalNumberOfRows);
				foreach (object obj3 in dataTable.Columns)
				{
					DataColumn dataColumn2 = (DataColumn)obj3;
					row2.CreateCell(row2.Cells.Count).SetCellValue(dataRow[dataColumn2.ColumnName].ToString());
				}
			}
			sheet.SetColumnWidth(0, 12000);
			sheet.SetColumnWidth(1, 2200);
			sheet.SetColumnWidth(2, 9000);
			sheet.SetColumnWidth(3, 2200);
			sheet.SetColumnWidth(4, 4000);
			sheet.SetColumnWidth(5, 3400);
			MemoryStream memoryStream = new MemoryStream();
			hssfworkbook.Write(memoryStream);
			base.Response.AppendHeader("Content-Disposition", "attachment;filename=" + base.Server.UrlEncode(this.Area_Basic1.CurrentAreaName + "荣誉.xls"));
			base.Response.BinaryWrite(memoryStream.ToArray());
		}

		// Token: 0x04001483 RID: 5251
		private DataSet ds = new DataSet();

		// Token: 0x04001484 RID: 5252
		private AdminCommon ac = new AdminCommon();

		// Token: 0x04001485 RID: 5253
		private YunEdu.BLL.BM_Areas bllArea = new YunEdu.BLL.BM_Areas();

		// Token: 0x04001486 RID: 5254
		private YunEdu.Model.BM_Areas modelArea = new YunEdu.Model.BM_Areas();

		// Token: 0x04001487 RID: 5255
		private YunEdu.BLL.UserInfos bllUserInfos = new YunEdu.BLL.UserInfos();

		// Token: 0x04001488 RID: 5256
		protected HtmlForm form1;

		// Token: 0x04001489 RID: 5257
		protected Panel pnlAdminTop;

		// Token: 0x0400148A RID: 5258
		protected Area_Basic Area_Basic1;

		// Token: 0x0400148B RID: 5259
		protected TextBox txtAreaName;

		// Token: 0x0400148C RID: 5260
		protected DropDownList ddlLeve;

		// Token: 0x0400148D RID: 5261
		protected TextBox txtStartTime;

		// Token: 0x0400148E RID: 5262
		protected TextBox txtEndTime;

		// Token: 0x0400148F RID: 5263
		protected TextBox txtKeywords;

		// Token: 0x04001490 RID: 5264
		protected Button btnSearch;

		// Token: 0x04001491 RID: 5265
		protected Panel pnlMb;

		// Token: 0x04001492 RID: 5266
		protected Button btnDownload;

		// Token: 0x04001493 RID: 5267
		protected FileUpload fupScore;

		// Token: 0x04001494 RID: 5268
		protected Button btnImport;

		// Token: 0x04001495 RID: 5269
		protected Button btnExport;

		// Token: 0x04001496 RID: 5270
		protected DataList dlData;

		// Token: 0x04001497 RID: 5271
		protected Panel pnlPage;

		// Token: 0x04001498 RID: 5272
		protected AspNetPager AspNetPager1;

		// Token: 0x04001499 RID: 5273
		protected Panel pnlButtons;

		// Token: 0x0400149A RID: 5274
		protected CheckBox chkAll1;

		// Token: 0x0400149B RID: 5275
		protected Button btnDelete;

		// Token: 0x0400149C RID: 5276
		protected Button btnAdd;

		// Token: 0x0400149D RID: 5277
		protected Label lblMessage;

		// Token: 0x0400149E RID: 5278
		protected HiddenField hdSchoolId;
	}
}
