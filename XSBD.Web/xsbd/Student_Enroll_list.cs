using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Text;
using System.Web;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Wuqi.Webdiyer;
using XSBD.BLL;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace XSBD.Web.xsbd
{
	// Token: 0x02000010 RID: 16
	public class Student_Enroll_list : AdminCommonJC
	{
		// Token: 0x06000082 RID: 130 RVA: 0x0000B1DC File Offset: 0x000093DC
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!string.IsNullOrEmpty(base.Request.QueryString["RegistrationId"]))
			{
				Guid.TryParse(base.Request.QueryString["RegistrationId"], out this.RegistrationId);
			}
			if (!base.IsPostBack)
			{
				this.Bind();
			}
		}

		// Token: 0x06000083 RID: 131 RVA: 0x0000B23C File Offset: 0x0000943C
		public void Bind()
		{
			base.CheckIsHistory(false);
			this.AspNetPager1.PageSize = Convert.ToInt32(this.ddlCount.SelectedValue);
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("BD_StudentInfo");
			StringBuilder stringBuilder2 = new StringBuilder();
			stringBuilder2.Append(" *");
			string where = this.GetWhere();
			this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount(stringBuilder.ToString(), where, null);
			this.gvInfo.DataSource = GetRecordByPageOrder.GetList(stringBuilder.ToString(), this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, stringBuilder2.ToString(), where, "RegisteredTime DESC,RegisterNo", null);
			this.gvInfo.DataBind();
		}

		// Token: 0x06000084 RID: 132 RVA: 0x0000B2F8 File Offset: 0x000094F8
		protected string GetWhere()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(" 1=1 ");
			if (this.RegistrationId != Guid.Empty)
			{
				stringBuilder.Append(" and RegistrationId='" + this.RegistrationId + "'");
			}
			if (this.txtRegisterNo.Text.Trim() != "")
			{
				stringBuilder.AppendFormat(" and charindex('{0}',RegisterNo)>0 ", DataSecurity.FilteSQLStrAll(this.txtRegisterNo.Text.Trim()));
			}
			if (this.txtName.Text.Trim() != "")
			{
				stringBuilder.AppendFormat(" and charindex('{0}',StudentName)>0 ", DataSecurity.FilteSQLStrAll(this.txtName.Text.Trim()));
			}
			if (this.txtGraduateSchool.Text.Trim() != "")
			{
				stringBuilder.AppendFormat(" and charindex('{0}',GraduateSchool)>0 ", DataSecurity.FilteSQLStrAll(this.txtGraduateSchool.Text.Trim()));
			}
			if (this.ddlsex.Text.Trim() != "-1")
			{
				stringBuilder.AppendFormat(" and Sex='{0}' ", DataSecurity.FilteSQLStrAll(this.ddlsex.SelectedValue.Trim()));
			}
			if (this.txtAdmissionTicket.Text.Trim() != "")
			{
				stringBuilder.AppendFormat(" and charindex('{0}',AdmissionTicket)>0 ", DataSecurity.FilteSQLStrAll(this.txtAdmissionTicket.Text.Trim()));
			}
			if (this.txtStudentCode.Text.Trim() != "")
			{
				stringBuilder.AppendFormat(" and charindex('{0}',StudentCode)>0 ", DataSecurity.FilteSQLStrAll(this.txtStudentCode.Text.Trim()));
			}
			if (this.txtIdCardNo.Text.Trim() != "")
			{
				stringBuilder.AppendFormat(" and charindex('{0}',IdCardNo)>0 ", DataSecurity.FilteSQLStrAll(this.txtIdCardNo.Text.Trim()));
			}
			if (this.ddlIsRegistered.Text.Trim() != "-1")
			{
				stringBuilder.AppendFormat(" and IsRegistered='{0}' ", DataSecurity.FilteSQLStrAll(this.ddlIsRegistered.SelectedValue.Trim()));
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06000085 RID: 133 RVA: 0x0000B57C File Offset: 0x0000977C
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x06000086 RID: 134 RVA: 0x0000B586 File Offset: 0x00009786
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x06000087 RID: 135 RVA: 0x0000B590 File Offset: 0x00009790
		protected void btnDel_Click(object sender, EventArgs e)
		{
			base.CheckIsHistory(false);
			foreach (object obj in this.gvInfo.Rows)
			{
				GridViewRow gridViewRow = (GridViewRow)obj;
				CheckBox checkBox = (CheckBox)gridViewRow.FindControl("chkItem1");
				if (checkBox != null && checkBox.Checked)
				{
					this.bll_BD_StudentInfo.Delete(new Guid(this.gvInfo.DataKeys[gridViewRow.RowIndex][0].ToString()));
				}
			}
			this.Bind();
		}

		// Token: 0x06000088 RID: 136 RVA: 0x0000B660 File Offset: 0x00009860
		protected void ddlCount_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x06000089 RID: 137 RVA: 0x0000B66C File Offset: 0x0000986C
		protected void btnExport_Click(object sender, EventArgs e)
		{
			DataSet dataSet = this.bll_BD_StudentInfo.ExeclOut(this.GetWhere());
			if (dataSet != null && dataSet.Tables.Count > 0)
			{
				string text = CodeTable.GetDirectoryTemp(base.modelAreaUser.ColumnPath, base.UserName, CodeTable.FileType.files) + "学生报到表.xls";
				DataToExcel.ExportEasy(dataSet.Tables[0], "", text, base.Server.MapPath("/"));
				base.Response.Clear();
				base.Response.ContentType = "application/x-zip-compressed";
				base.Response.AddHeader("Content-Disposition", "attachment;filename=" + HttpUtility.UrlEncode("学生报到表.xls", Encoding.UTF8));
				string filename = base.Server.MapPath(text);
				base.Response.TransmitFile(filename);
			}
		}

		// Token: 0x0600008A RID: 138 RVA: 0x0000B758 File Offset: 0x00009958
		protected void Export_Word_Click(object sender, EventArgs e)
		{
			int num = 0;
			StringBuilder stringBuilder = new StringBuilder();
			foreach (object obj in this.gvInfo.Rows)
			{
				GridViewRow gridViewRow = (GridViewRow)obj;
				CheckBox checkBox = (CheckBox)gridViewRow.FindControl("chkItem1");
				if (checkBox != null)
				{
					if (checkBox.Checked)
					{
						num++;
						stringBuilder.Append("'" + this.gvInfo.DataKeys[gridViewRow.RowIndex][0].ToString() + "',");
					}
				}
			}
			if (stringBuilder.Length == 0)
			{
				MessageBox.Show(this, "请选择导出的学生");
			}
			else
			{
				string str = stringBuilder.ToString().Substring(0, stringBuilder.Length - 1);
				DataTable dataTable = this.bll_BD_StudentInfo.GetList("ID in (" + str + ")").Tables[0];
				string text = base.Server.MapPath("/") + "/xsbd/temp/" + DateTime.Now.ToString("MMddHHmmssss") + "/";
				foreach (object obj2 in dataTable.Rows)
				{
					DataRow dataRow = (DataRow)obj2;
					string xmlPath = base.Server.MapPath("~/xsbd/templates/xsbd.xml");
					WordMLHelper wordMLHelper = new WordMLHelper();
					wordMLHelper.CreateXmlDom(xmlPath);
					DataTable dtDict = new YunEdu.BLL.Site_Dictionary().GetList("DictTypeID  in ('29','33','26')").Tables[0];
					Dictionary<string, string> dictionary = new Dictionary<string, string>();
					Dictionary<string, WordMLHelper.WordPic> dictionary2 = new Dictionary<string, WordMLHelper.WordPic>();
					dictionary.Add("$year", DateTime.Now.Year.ToString());
					dictionary.Add("$month", DateTime.Now.Month.ToString());
					dictionary.Add("$day", DateTime.Now.Day.ToString());
					dictionary.Add("$name", dataRow["StudentName"].ToString());
					dictionary.Add("$sex", (dataRow["Sex"].ToString() == "1") ? "男" : "女");
					DateTime dateTime;
					if (DateTime.TryParse(dataRow["BirthDay"].ToString(), out dateTime))
					{
						dictionary.Add("$birth", dateTime.ToString("yyyy-MM-dd"));
					}
					else
					{
						dictionary.Add("$birth", "");
					}
					dictionary.Add("$politicscode", this.GetDictText(dtDict, "33", dataRow["PoliticsCode"].ToString()));
					dictionary.Add("$idcard", dataRow["IdCardNo"].ToString());
					dictionary.Add("$schoolno", dataRow["SchoolNo"].ToString());
					dictionary.Add("$classno", dataRow["ClassNo"].ToString());
					if (dataRow["gradeId"].ToString() == "" || dataRow["gradeId"].ToString() == Guid.Empty.ToString())
					{
						dictionary.Add("$grade", "");
					}
					else
					{
						YunEdu.Model.JC_GradeInfos model = new YunEdu.BLL.JC_GradeInfos().GetModel(new Guid(dataRow["gradeId"].ToString()));
						if (model != null)
						{
							dictionary.Add("$grade", model.GradeName);
						}
						else
						{
							dictionary.Add("$grade", "");
						}
					}
					dictionary.Add("$nation", this.GetDictText(dtDict, "29", dataRow["NationCode"].ToString()));
					dictionary.Add("$xueji", dataRow["StudentCode"].ToString());
					DateTime dateTime2;
					if (DateTime.TryParse(dataRow["ToSchoolYear"].ToString(), out dateTime2))
					{
						dictionary.Add("$toschoolyear", dateTime2.Year.ToString() + "年");
					}
					else
					{
						dictionary.Add("$toschoolyear", "");
					}
					dictionary.Add("$familyaddr", dataRow["HomeAddress"].ToString());
					dictionary.Add("$telephoto", dataRow["Phone"].ToString());
					dictionary.Add("$graduateschool", dataRow["GraduateSchool"].ToString());
					dictionary.Add("$headteacher", dataRow["HeadTeacher"].ToString());
					dictionary.Add("$registerno", dataRow["RegisterNo"].ToString());
					dictionary.Add("$personaldetail", dataRow["PersonalDetail"].ToString());
					dictionary.Add("$specialty", dataRow["Specialty"].ToString());
					dictionary.Add("$size", dataRow["SummerSize"].ToString());
					dictionary.Add("$isstay", (dataRow["IsStay"].ToString().ToLower() == "true") ? "是" : "否");
					BD_FamilyInfos bd_FamilyInfos = new BD_FamilyInfos();
					DataTable dataTable2 = bd_FamilyInfos.GetList(string.Format("StudentId='{0}'", dataRow["Id"])).Tables[0];
					for (int i = 1; i < 4; i++)
					{
						if (dataTable2.Rows.Count >= i)
						{
							dictionary.Add("$CH" + i.ToString(), this.GetDictText(dtDict, "26", dataTable2.Rows[i - 1]["RelationCode"].ToString()));
							dictionary.Add("$PName" + i.ToString(), dataTable2.Rows[i - 1]["Name"].ToString());
							dictionary.Add("$PDanWei" + i.ToString(), dataTable2.Rows[i - 1]["WorkUnit"].ToString());
							dictionary.Add("$PZhiWu" + i.ToString(), dataTable2.Rows[i - 1]["Duty"].ToString());
							dictionary.Add("$Phone" + i.ToString(), dataTable2.Rows[i - 1]["TelPhone"].ToString());
						}
						else
						{
							dictionary.Add("$CH" + i.ToString(), "");
							dictionary.Add("$PName" + i.ToString(), "");
							dictionary.Add("$PDanWei" + i.ToString(), "");
							dictionary.Add("$PZhiWu" + i.ToString(), "");
							dictionary.Add("$Phone" + i.ToString(), "");
						}
					}
					BD_StudentScore bd_StudentScore = new BD_StudentScore();
					DataTable dtScore = bd_StudentScore.GetList(string.Format("StudentId='{0}'", dataRow["Id"])).Tables[0];
					dictionary.Add("$yuwen", this.GetScore(dtScore, "1"));
					dictionary.Add("$shuxue", this.GetScore(dtScore, "2"));
					dictionary.Add("$yingyu", this.GetScore(dtScore, "3"));
					dictionary.Add("$wuli", this.GetScore(dtScore, "4"));
					dictionary.Add("$huaxue", this.GetScore(dtScore, "5"));
					dictionary.Add("$qita", this.GetScore(dtScore, "99"));
					dictionary.Add("$totle", dataRow["CastResult"].ToString());
					wordMLHelper.ReplaceNodeText(dictionary);
					dictionary2.Add("$p", new WordMLHelper.WordPic
					{
						PicPath = base.Server.MapPath(dataRow["Photo"].ToString()),
						Height = 156,
						Width = 114
					});
					if (dataRow["Photo"].ToString() != "" && File.Exists(base.Server.MapPath(dataRow["Photo"].ToString())))
					{
						wordMLHelper.InsertImage(base.Server.MapPath(dataRow["Photo"].ToString()), dictionary2, true, "");
					}
					else
					{
						wordMLHelper.InsertImage(dataRow["Photo"].ToString(), dictionary2, false, "照片");
					}
					if (!Directory.Exists(text))
					{
						DirectoryInfo directoryInfo = new DirectoryInfo(text);
						directoryInfo.Create();
					}
					wordMLHelper.Save(text + dataRow["StudentName"].ToString() + dataRow["IdCardNo"].ToString() + ".doc");
				}
				string text2 = base.Server.MapPath("/") + CodeTable.GetDirectory(base.modelAreaUser.ColumnPath, base.UserName, CodeTable.FileType.files);
				if (!Directory.Exists(text2))
				{
					DirectoryInfo directoryInfo = new DirectoryInfo(text2);
					directoryInfo.Create();
				}
				string str2 = "学生基本信息" + DateTime.Now.ToString("HHmmss") + ".zip";
				XSBD.BLL.ZipHelper.CreateZip(text, text2 + str2);
				DirectoryInfo directoryInfo2 = new DirectoryInfo(text);
				directoryInfo2.Delete(true);
				base.Response.Clear();
				base.Response.ContentType = "application/x-zip-compressed";
				base.Response.AddHeader("Content-Disposition", "attachment;filename=" + HttpUtility.UrlEncode("学生基本信息.zip", Encoding.UTF8));
				base.Response.TransmitFile(text2 + str2);
			}
		}

		// Token: 0x0600008B RID: 139 RVA: 0x0000C32C File Offset: 0x0000A52C
		private string GetDictText(DataTable dtDict, string TypeId, string Value)
		{
			if (!string.IsNullOrEmpty(Value))
			{
				DataRow[] array = dtDict.Select(string.Format("DictValue='{1}' and DictTypeId='{0}'", TypeId, Value));
				if (array.Length > 0)
				{
					return array[0]["DictText"].ToString();
				}
			}
			return "";
		}

		// Token: 0x0600008C RID: 140 RVA: 0x0000C388 File Offset: 0x0000A588
		private string GetScore(DataTable dtScore, string Codes)
		{
			if (!string.IsNullOrEmpty(Codes))
			{
				DataRow[] array = dtScore.Select(string.Format("SubjectCode='{0}'", Codes));
				if (array.Length > 0)
				{
					return array[0]["Score"].ToString();
				}
			}
			return "";
		}

		// Token: 0x0600008D RID: 141 RVA: 0x0000C3E0 File Offset: 0x0000A5E0
		private void DownLoadFile(string customerFileName, string filePath, string fileType)
		{
			FileInfo fileInfo = new FileInfo(filePath);
			if (fileInfo.Exists)
			{
				byte[] buffer = new byte[102400L];
				base.Response.Clear();
				FileStream fileStream = File.OpenRead(filePath);
				long num = fileStream.Length;
				if (fileType.Trim() != "")
				{
					base.Response.ContentType = fileType;
				}
				else
				{
					base.Response.ContentType = "application/octet-stream";
				}
				base.Response.AddHeader("Content-Disposition", "attachment; filename=" + HttpUtility.UrlEncode(customerFileName));
				while (num > 0L && base.Response.IsClientConnected)
				{
					int num2 = fileStream.Read(buffer, 0, Convert.ToInt32(102400L));
					base.Response.OutputStream.Write(buffer, 0, num2);
					base.Response.Flush();
					num -= (long)num2;
				}
				base.Response.Close();
			}
		}

		// Token: 0x0600008E RID: 142 RVA: 0x0000C4F4 File Offset: 0x0000A6F4
		protected void Export_Size_Click(object sender, EventArgs e)
		{
			DataTable dataTable = this.bll_BD_StudentInfo.ExeclSize(base.modelAreaUser.ColumnID);
			for (int i = 0; i < dataTable.Columns.Count; i++)
			{
				if (dataTable.Columns[i].ColumnName.Contains("RowNum"))
				{
					dataTable.Columns.Remove(dataTable.Columns[i]);
				}
			}
			DataRow dataRow = dataTable.NewRow();
			dataRow["夏装尺码"] = "未填写人数";
			dataRow["秋装尺码"] = "未填写人数";
			dataRow["夏装数量"] = this.bll_BD_StudentInfo.GetRecordCount("isnull(SummerSize,'')='' and RegistrationId IN(SELECT id FROM BD_Registration WHERE ColumnId=" + base.modelAreaUser.ColumnID + " AND IsEnable=1)");
			dataRow["秋装数量"] = this.bll_BD_StudentInfo.GetRecordCount("isnull(AutumnSize,'')='' and RegistrationId IN(SELECT id FROM BD_Registration WHERE ColumnId=" + base.modelAreaUser.ColumnID + " AND IsEnable=1)");
			dataTable.Rows.Add(dataRow);
			if (dataTable != null)
			{
				string text = CodeTable.GetDirectoryTemp(base.modelAreaUser.ColumnPath, base.UserName, CodeTable.FileType.files) + "校服统计表.xls";
				DataToExcel.ExportEasy(dataTable, "", text, base.Server.MapPath("/"));
				base.Response.Clear();
				base.Response.ContentType = "application/x-zip-compressed";
				base.Response.AddHeader("Content-Disposition", "attachment;filename=" + HttpUtility.UrlEncode("校服统计表.xls", Encoding.UTF8));
				string filename = base.Server.MapPath(text);
				base.Response.TransmitFile(filename);
			}
		}

		// Token: 0x040000C0 RID: 192
		private BD_StudentInfo bll_BD_StudentInfo = new BD_StudentInfo();

		// Token: 0x040000C1 RID: 193
		public Guid RegistrationId = Guid.Empty;

		// Token: 0x040000C2 RID: 194
		protected HtmlForm form1;

		// Token: 0x040000C3 RID: 195
		protected Panel pnlButtons;

		// Token: 0x040000C4 RID: 196
		protected Button btnOpen;

		// Token: 0x040000C5 RID: 197
		protected HtmlInputButton btnAdd_Student;

		// Token: 0x040000C6 RID: 198
		protected Button btnDel;

		// Token: 0x040000C7 RID: 199
		protected Button btnExport;

		// Token: 0x040000C8 RID: 200
		protected Button Export_Word;

		// Token: 0x040000C9 RID: 201
		protected Button btnSizeNum;

		// Token: 0x040000CA RID: 202
		protected Panel PnlJSearch;

		// Token: 0x040000CB RID: 203
		protected DropDownList ddlCount;

		// Token: 0x040000CC RID: 204
		protected DropDownList ddlsex;

		// Token: 0x040000CD RID: 205
		protected DropDownList ddlIsRegistered;

		// Token: 0x040000CE RID: 206
		protected TextBox txtName;

		// Token: 0x040000CF RID: 207
		protected TextBox txtRegisterNo;

		// Token: 0x040000D0 RID: 208
		protected TextBox txtAdmissionTicket;

		// Token: 0x040000D1 RID: 209
		protected TextBox txtStudentCode;

		// Token: 0x040000D2 RID: 210
		protected TextBox txtIdCardNo;

		// Token: 0x040000D3 RID: 211
		protected TextBox txtGraduateSchool;

		// Token: 0x040000D4 RID: 212
		protected Button btnSearch;

		// Token: 0x040000D5 RID: 213
		protected GridView gvInfo;

		// Token: 0x040000D6 RID: 214
		protected AspNetPager AspNetPager1;
	}
}
