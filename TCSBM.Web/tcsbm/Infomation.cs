using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using TCSBM.BLL;
using TCSBM.Model;
using YunEdu.Common;

namespace TCSBM.Web.tcsbm
{
	// Token: 0x02000006 RID: 6
	public class Infomation : Page
	{
		// Token: 0x06000013 RID: 19 RVA: 0x00003D58 File Offset: 0x00001F58
		protected void Page_Load(object sender, EventArgs e)
		{
			if (HttpContext.Current.Request.Cookies["wizard_idcard"] != null && !string.IsNullOrEmpty(HttpContext.Current.Request.Cookies["wizard_idcard"].Value))
			{
				this.idcard = HttpContext.Current.Request.Cookies["wizard_idcard"].Value.Trim().ToUpper();
			}
			else if (base.IsPostBack)
			{
				MessageBox.ResponseScript(this, "layer.msg('身份证号有误!');");
			}
			if (!base.IsPostBack)
			{
				TCSBM.Model.TCSBM_StudentInfo modelByIdCardNo = this.bllStudentInfo.GetModelByIdCardNo(DataSecurity.FilteSQLStrAll(this.idcard));
				if (modelByIdCardNo != null)
				{
					this.btnSave.Visible = true;
					if (modelByIdCardNo.CheckResult)
					{
						this.btnDownLoad.Visible = true;
					}
					else
					{
						this.btnDownLoad.Visible = false;
					}
					this.InitPage(modelByIdCardNo);
				}
			}
		}

		// Token: 0x06000014 RID: 20 RVA: 0x00003E68 File Offset: 0x00002068
		public void ClearCookies()
		{
			int count = base.Request.Cookies.Count;
			for (int i = 0; i < count; i++)
			{
				string name = base.Request.Cookies[i].Name;
				HttpCookie httpCookie = new HttpCookie(name);
				httpCookie.Value = "";
				httpCookie.Expires = DateTime.Now.AddDays(-1.0);
				base.Response.Cookies.Add(httpCookie);
			}
		}

		// Token: 0x06000015 RID: 21 RVA: 0x00003EF8 File Offset: 0x000020F8
		protected void btnSave_Click(object sender, EventArgs e)
		{
			TCSBM.Model.TCSBM_StudentInfo modelByIdCardNo = this.bllStudentInfo.GetModelByIdCardNo(DataSecurity.FilteSQLStrAll(this.idcard));
			if (modelByIdCardNo == null)
			{
				MessageBox.ResponseScript(this, "layer.msg('身份证号有误!');");
			}
			else if (this.hidUploadFile.Value == "" || !File.Exists(base.Server.MapPath(this.hidUploadFile.Value)))
			{
				MessageBox.ResponseScript(this, "layer.msg('请上传头像!');");
			}
			else
			{
				if (this.txtIdCard.Value.Trim().ToUpper() != this.idcard)
				{
					TCSBM.Model.TCSBM_StudentInfo modelByIdCardNo2 = this.bllStudentInfo.GetModelByIdCardNo(this.txtIdCard.Value.Trim().ToUpper());
					if (modelByIdCardNo2 != null)
					{
						MessageBox.ResponseScript(this, "layer.msg('您已报名,查询页面可修改待审核的报名信息。');");
						return;
					}
				}
				modelByIdCardNo.IdCardNo = this.txtIdCard.Value.Trim().ToUpper();
				modelByIdCardNo.HomeAddress = this.txtFamilyAddr.Value;
				modelByIdCardNo.GraduateSchool = this.txtSchool.Value;
				modelByIdCardNo.StudentName = this.txtName.Value;
				modelByIdCardNo.Sex = (this.rbMan.Checked ? "1" : "2");
				modelByIdCardNo.BirthDay = new DateTime?(Convert.ToDateTime(this.txtBirth.Value));
				modelByIdCardNo.TelPhone = this.txtAddrPhone.Value;
				modelByIdCardNo.EnrolNo = this.txtNo.Value;
				modelByIdCardNo.IsChecked = false;
				string text = "";
				foreach (object obj in this.cblItems.Items)
				{
					ListItem listItem = (ListItem)obj;
					if (listItem.Selected)
					{
						text = text + "|" + listItem.Value;
					}
				}
				if (text.Length > 0)
				{
					modelByIdCardNo.EnrolItem = text + "|";
				}
				if (modelByIdCardNo.EnrolItem == null || modelByIdCardNo.EnrolItem.Length == 0)
				{
					MessageBox.ResponseScript(this, "layer.msg('请选择报考项目!');");
				}
				else
				{
					try
					{
						string extension = Path.GetExtension(this.hidUploadFile.Value);
						string text2 = string.Concat(new object[]
						{
							"\\UserFiles\\TCSBM\\",
							modelByIdCardNo.ColumnId,
							"\\",
							this.hidRecordName.Value,
							"\\photo\\"
						});
						if (this.hidUploadFile.Value.Contains("temp"))
						{
							if (!Directory.Exists(base.Server.MapPath(text2)))
							{
								Directory.CreateDirectory(base.Server.MapPath(text2));
							}
							if (File.Exists(base.Server.MapPath(text2 + modelByIdCardNo.IdCardNo + extension)))
							{
								File.Delete(base.Server.MapPath(text2 + modelByIdCardNo.IdCardNo + extension));
							}
							File.Move(base.Server.MapPath(this.hidUploadFile.Value), base.Server.MapPath(text2 + modelByIdCardNo.IdCardNo + extension));
						}
						modelByIdCardNo.Photo = text2 + modelByIdCardNo.IdCardNo + extension;
						this.hidUploadFile.Value = text2 + modelByIdCardNo.IdCardNo + extension;
					}
					catch (Exception)
					{
						MessageBox.ResponseScript(this, "layer.msg('头像上传有误,请重新上传!');");
						return;
					}
					if (this.bllStudentInfo.Update(modelByIdCardNo))
					{
						if (this.hidHonorIds.Value != "")
						{
							foreach (string input in this.hidHonorIds.Value.Split(new char[]
							{
								'|'
							}))
							{
								Guid id;
								if (Guid.TryParse(input, out id))
								{
									this.modelAward = this.bllAward.GetModel(id);
									if (this.modelAward != null)
									{
										if (this.modelAward.AwardsImg.Contains("temp") && File.Exists(base.Server.MapPath(this.modelAward.AwardsImg)))
										{
											try
											{
												string fileName = Path.GetFileName(this.modelAward.AwardsImg);
												string text2 = string.Concat(new object[]
												{
													"\\UserFiles\\TCSBM\\",
													modelByIdCardNo.ColumnId,
													"\\",
													this.hidRecordName.Value,
													"\\honor\\",
													modelByIdCardNo.IdCardNo,
													"\\"
												});
												if (!Directory.Exists(base.Server.MapPath(text2)))
												{
													Directory.CreateDirectory(base.Server.MapPath(text2));
												}
												File.Move(base.Server.MapPath(this.modelAward.AwardsImg), base.Server.MapPath(text2 + fileName));
												this.modelAward.AwardsImg = text2 + fileName;
											}
											catch (Exception)
											{
											}
										}
										this.modelAward.StudentId = modelByIdCardNo.Id;
										this.bllAward.Update(this.modelAward);
									}
								}
							}
						}
						MessageBox.ShowAndRedirect(this, "保存成功", base.Request.Url.ToString());
					}
				}
			}
		}

		// Token: 0x06000016 RID: 22 RVA: 0x0000457C File Offset: 0x0000277C
		private void InitPage(TCSBM.Model.TCSBM_StudentInfo modelStudent)
		{
			this.hidRecordId.Value = modelStudent.RecordId.ToString();
			this.hidRecordName.Value = this.bllRecords.GetModel(modelStudent.RecordId).Name;
			this.hidUploadFile.Value = modelStudent.Photo;
			this.txtAddrPhone.Value = modelStudent.TelPhone;
			this.txtBirth.Value = modelStudent.BirthDay.Value.ToString("yyyy-MM-dd");
			DataTable dataTable = this.bllAward.GetList("StudentId='" + modelStudent.Id + "'").Tables[0];
			StringBuilder stringBuilder = new StringBuilder();
			foreach (object obj in dataTable.Rows)
			{
				DataRow dataRow = (DataRow)obj;
				stringBuilder.Append("|");
				stringBuilder.Append(dataRow["Id"].ToString());
			}
			this.hidHonorIds.Value = stringBuilder.ToString();
			this.txtName.Value = modelStudent.StudentName;
			if (modelStudent.Sex == "1")
			{
				this.rbMan.Checked = true;
			}
			else
			{
				this.rbWomen.Checked = true;
			}
			this.txtNo.Value = modelStudent.EnrolNo;
			this.txtSchool.Value = modelStudent.GraduateSchool;
			this.txtFamilyAddr.Value = modelStudent.HomeAddress;
			this.txtIdCard.Value = modelStudent.IdCardNo;
			DataTable dataSource = this.bllItem.GetList("ColumnId=" + modelStudent.ColumnId).Tables[0];
			this.cblItems.DataTextField = "Name";
			this.cblItems.DataValueField = "Code";
			this.cblItems.DataSource = dataSource;
			this.cblItems.DataBind();
			foreach (string text in modelStudent.EnrolItem.Split(new char[]
			{
				'|'
			}))
			{
				if (text != "")
				{
					ListItem listItem = this.cblItems.Items.FindByValue(text);
					if (listItem != null)
					{
						listItem.Selected = true;
					}
				}
			}
		}

		// Token: 0x06000017 RID: 23 RVA: 0x00004860 File Offset: 0x00002A60
		protected void btnDownLoad_Click(object sender, EventArgs e)
		{
			TCSBM.Model.TCSBM_StudentInfo modelByIdCardNo = this.bllStudentInfo.GetModelByIdCardNo(DataSecurity.FilteSQLStrAll(this.idcard));
			string text = base.Server.MapPath("/") + "/UserFiles/tcsbm/temp/";
			if (modelByIdCardNo != null)
			{
				DataTable dataTable = this.bllItem.GetList("ColumnId=" + modelByIdCardNo.ColumnId).Tables[0];
				string xmlPath = base.Server.MapPath("~/tcsbm/templates/zkz.xml");
				WordMLHelper wordMLHelper = new WordMLHelper();
				wordMLHelper.CreateXmlDom(xmlPath);
				Dictionary<string, string> dictionary = new Dictionary<string, string>();
				Dictionary<string, WordMLHelper.WordPic> dictionary2 = new Dictionary<string, WordMLHelper.WordPic>();
				dictionary.Add("$name", modelByIdCardNo.StudentName);
				dictionary.Add("$sex", (modelByIdCardNo.Sex == "2") ? "女" : "男");
				dictionary.Add("$school", modelByIdCardNo.GraduateSchool);
				dictionary.Add("$no", modelByIdCardNo.PermitNo);
				string text2 = "";
				foreach (string str in modelByIdCardNo.EnrolItem.Split(new string[]
				{
					"|"
				}, StringSplitOptions.RemoveEmptyEntries))
				{
					DataRow[] array2 = dataTable.Select("Code='" + str + "'");
					if (array2.Length > 0)
					{
						text2 = text2 + array2[0]["Name"].ToString() + ",";
					}
				}
				if (text2.Length > 0)
				{
					text2 = text2.Substring(0, text2.Length - 1);
				}
				dictionary.Add("$type", text2);
				DataTable dataTable2 = this.bllRecords.GetList("IsEnable=1 and ColumnId=" + modelByIdCardNo.ColumnId).Tables[0];
				if (dataTable2.Rows.Count > 0)
				{
					TCSBM.Model.TCSBM_Records tcsbm_Records = this.bllRecords.DataRowToModel(dataTable2.Rows[0]);
					string text3 = "(上午考试)";
					if (tcsbm_Records.TestDate.Value.Hour > 11)
					{
						text3 = "(下午考试)";
					}
					dictionary.Add("$time", string.Concat(new object[]
					{
						tcsbm_Records.TestDate.Value.Year,
						"年",
						tcsbm_Records.TestDate.Value.Month,
						"月",
						tcsbm_Records.TestDate.Value.Day,
						"日",
						tcsbm_Records.TestDate.Value.ToString("HH:mm"),
						text3
					}));
					dictionary.Add("$place", tcsbm_Records.TestPlace);
					dictionary.Add("$info", tcsbm_Records.PermitDesc);
					wordMLHelper.ReplaceNodeText(dictionary);
					dictionary2.Add("$pic", new WordMLHelper.WordPic
					{
						PicPath = base.Server.MapPath(modelByIdCardNo.Photo),
						Height = 125,
						Width = 86
					});
					if (modelByIdCardNo.Photo != "" && File.Exists(base.Server.MapPath(modelByIdCardNo.Photo)))
					{
						wordMLHelper.InsertImage(base.Server.MapPath(modelByIdCardNo.Photo), dictionary2, true, "");
					}
					else
					{
						wordMLHelper.InsertImage(modelByIdCardNo.Photo, dictionary2, false, "照片");
					}
					if (!Directory.Exists(text))
					{
						DirectoryInfo directoryInfo = new DirectoryInfo(text);
						directoryInfo.Create();
					}
					string str2 = modelByIdCardNo.StudentName + DateTime.Now.ToString("yyyyMMddHHss");
					wordMLHelper.Save(text + str2 + ".doc");
					FileInfo fileInfo = new FileInfo(text + str2 + ".doc");
					base.Response.Clear();
					base.Response.ClearContent();
					base.Response.ClearHeaders();
					base.Response.AddHeader("Content-Disposition", "attachment;filename=" + HttpUtility.UrlEncode("准考证(" + modelByIdCardNo.StudentName + ").doc", Encoding.UTF8));
					base.Response.AddHeader("Content-Length", fileInfo.Length.ToString());
					base.Response.AddHeader("Content-Transfer-Encoding", "binary");
					base.Response.ContentType = "application/octet-stream";
					base.Response.ContentEncoding = Encoding.GetEncoding("gb2312");
					base.Response.WriteFile(text + str2 + ".doc");
					base.Response.Flush();
					base.Response.End();
				}
			}
		}

		// Token: 0x06000018 RID: 24 RVA: 0x00004DE0 File Offset: 0x00002FE0
		protected void btnDownLoad1_Click(object sender, EventArgs e)
		{
			TCSBM.Model.TCSBM_StudentInfo modelByIdCardNo = this.bllStudentInfo.GetModelByIdCardNo(DataSecurity.FilteSQLStrAll(this.idcard));
			if (modelByIdCardNo != null)
			{
				DataTable dataTable = this.bllItem.GetList("ColumnId=" + modelByIdCardNo.ColumnId).Tables[0];
				string text = base.Server.MapPath("/UserFiles/TCSBM/temp/" + modelByIdCardNo.Id + "/");
				string xmlPath = base.Server.MapPath("~/tcsbm/templates/tcsbm.xml");
				WordMLHelper wordMLHelper = new WordMLHelper();
				wordMLHelper.CreateXmlDom(xmlPath);
				Dictionary<string, string> dictionary = new Dictionary<string, string>();
				Dictionary<string, WordMLHelper.WordPic> dictionary2 = new Dictionary<string, WordMLHelper.WordPic>();
				dictionary.Add("$name", modelByIdCardNo.StudentName);
				dictionary.Add("$sex", (modelByIdCardNo.Sex == "2") ? "女" : "男");
				dictionary.Add("$birth", modelByIdCardNo.BirthDay.Value.ToString("yyyy-MM-dd"));
				dictionary.Add("$idcard", modelByIdCardNo.IdCardNo);
				dictionary.Add("$school", modelByIdCardNo.GraduateSchool);
				dictionary.Add("$no", modelByIdCardNo.EnrolNo);
				dictionary.Add("$addr", modelByIdCardNo.HomeAddress);
				dictionary.Add("$telephone", modelByIdCardNo.TelPhone);
				string text2 = "";
				foreach (string str in modelByIdCardNo.EnrolItem.Split(new string[]
				{
					"|"
				}, StringSplitOptions.RemoveEmptyEntries))
				{
					DataRow[] array2 = dataTable.Select("Code='" + str + "'");
					if (array2.Length > 0)
					{
						text2 = text2 + array2[0]["Name"].ToString() + ",";
					}
				}
				if (text2.Length > 0)
				{
					text2 = text2.Substring(0, text2.Length - 1);
				}
				dictionary.Add("$item", text2);
				string text3 = "";
				DataTable dataTable2 = this.bllAward.GetList("StudentId='" + modelByIdCardNo.Id + "'").Tables[0];
				for (int j = 0; j < dataTable2.Rows.Count; j++)
				{
					object obj = text3;
					text3 = string.Concat(new object[]
					{
						obj,
						j + 1,
						". ",
						dataTable2.Rows[j]["AwardsDesc"].ToString(),
						" \n"
					});
				}
				dictionary.Add("$honor", text3);
				string value = "";
				dictionary.Add("$score", value);
				wordMLHelper.ReplaceNodeText(dictionary);
				dictionary2.Add("$pic", new WordMLHelper.WordPic
				{
					PicPath = base.Server.MapPath(modelByIdCardNo.Photo),
					Height = 125,
					Width = 86
				});
				if (modelByIdCardNo.Photo != "" && File.Exists(base.Server.MapPath(modelByIdCardNo.Photo)))
				{
					wordMLHelper.InsertImage(base.Server.MapPath(modelByIdCardNo.Photo), dictionary2, true, "");
				}
				else
				{
					wordMLHelper.InsertImage(modelByIdCardNo.Photo, dictionary2, false, "照片");
				}
				if (!Directory.Exists(text))
				{
					DirectoryInfo directoryInfo = new DirectoryInfo(text);
					directoryInfo.Create();
				}
				string text4 = text + modelByIdCardNo.StudentName + modelByIdCardNo.IdCardNo + ".doc";
				wordMLHelper.Save(text4);
				base.Response.AddHeader("Content-Disposition", "attachment;filename=" + base.Server.UrlEncode(modelByIdCardNo.StudentName + modelByIdCardNo.IdCardNo + ".doc"));
				base.Response.WriteFile(text4);
				base.Response.Flush();
				base.Response.End();
			}
			else
			{
				MessageBox.ResponseScript(this, "layer.msg('下载失败!');");
			}
		}

		// Token: 0x0400002B RID: 43
		private TCSBM.BLL.TCSBM_Records bllRecords = new TCSBM.BLL.TCSBM_Records();

		// Token: 0x0400002C RID: 44
		private TCSBM.BLL.TCSBM_EnrolItem bllItem = new TCSBM.BLL.TCSBM_EnrolItem();

		// Token: 0x0400002D RID: 45
		private TCSBM.BLL.TCSBM_StudentInfo bllStudentInfo = new TCSBM.BLL.TCSBM_StudentInfo();

		// Token: 0x0400002E RID: 46
		private TCSBM.BLL.TCSBM_Awards bllAward = new TCSBM.BLL.TCSBM_Awards();

		// Token: 0x0400002F RID: 47
		private TCSBM.Model.TCSBM_Awards modelAward = new TCSBM.Model.TCSBM_Awards();

		// Token: 0x04000030 RID: 48
		private string idcard = "";

		// Token: 0x04000031 RID: 49
		protected HtmlForm form1;

		// Token: 0x04000032 RID: 50
		protected HtmlInputText txtUserName;

		// Token: 0x04000033 RID: 51
		protected HtmlInputPassword txtPwd;

		// Token: 0x04000034 RID: 52
		protected Button btnDownLoad1;

		// Token: 0x04000035 RID: 53
		protected Button btnDownLoad;

		// Token: 0x04000036 RID: 54
		protected HtmlInputText txtName;

		// Token: 0x04000037 RID: 55
		protected HtmlInputRadioButton rbMan;

		// Token: 0x04000038 RID: 56
		protected HtmlInputRadioButton rbWomen;

		// Token: 0x04000039 RID: 57
		protected HtmlInputText txtBirth;

		// Token: 0x0400003A RID: 58
		protected HtmlInputText txtNo;

		// Token: 0x0400003B RID: 59
		protected HtmlInputText txtIdCard;

		// Token: 0x0400003C RID: 60
		protected HtmlInputText txtAddrPhone;

		// Token: 0x0400003D RID: 61
		protected HtmlInputText txtSchool;

		// Token: 0x0400003E RID: 62
		protected HtmlInputText txtFamilyAddr;

		// Token: 0x0400003F RID: 63
		protected CheckBoxList cblItems;

		// Token: 0x04000040 RID: 64
		protected HiddenField hidUploadFile;

		// Token: 0x04000041 RID: 65
		protected Button btnSave;

		// Token: 0x04000042 RID: 66
		protected HiddenField hidRecordName;

		// Token: 0x04000043 RID: 67
		protected HiddenField hidRecordId;

		// Token: 0x04000044 RID: 68
		protected HiddenField hidHonorIds;
	}
}
