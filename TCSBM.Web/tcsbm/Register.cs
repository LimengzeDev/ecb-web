using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using TCSBM.BLL;
using TCSBM.Model;
using YunEdu.BLL;
using YunEdu.Common;

namespace TCSBM.Web.tcsbm
{
	// Token: 0x02000005 RID: 5
	public class Register : Page
	{
		// Token: 0x0600000E RID: 14 RVA: 0x00002E60 File Offset: 0x00001060
		protected void Page_Load(object sender, EventArgs e)
		{
			if (int.TryParse(base.Request.QueryString["columnid"], out this._ColumnId))
			{
				if (!base.IsPostBack)
				{
					DataTable dataSource = this.bllItem.GetList("ColumnId=" + this._ColumnId).Tables[0];
					this.cblItems.DataTextField = "Name";
					this.cblItems.DataValueField = "Code";
					this.cblItems.DataSource = dataSource;
					this.cblItems.DataBind();
				}
				if (this.Session["INFO"] != null)
				{
					this.lblInfo.Text = this.Session["INFO"].ToString();
				}
				DataTable dataTable = this.bllRecords.GetList(string.Format("IsEnable=1 and DATEDIFF(minute,EnrollStartTime,'{0}')>0 AND DATEDIFF(minute,'{1}',EnrollEndTime)>0", DateTime.Now, DateTime.Now.AddDays(-1.0))).Tables[0];
				if (dataTable.Rows.Count > 0)
				{
					this.lblDescript.Text = dataTable.Rows[0]["Description"].ToString();
					this.hidRecordId.Value = dataTable.Rows[0]["ID"].ToString();
					this.hidRecordName.Value = dataTable.Rows[0]["Name"].ToString();
					this.btnBD.Visible = true;
				}
				else
				{
					this.lblDescript.Text = "系统正在升级，具体开放时间，请关注南昌三中网站！";
					this.hidRecordId.Value = "";
					this.hidRecordName.Value = "";
					this.btnBD.Visible = false;
					this.ClearCookies();
				}
			}
			else
			{
				MessageBox.ResponseScript(this, "layer.msg('参数错误');");
				this.hidRecordId.Value = "";
				this.hidRecordName.Value = "";
				this.btnBD.Visible = false;
				this.ClearCookies();
			}
		}

		// Token: 0x0600000F RID: 15 RVA: 0x000030BC File Offset: 0x000012BC
		public void ClearCookies()
		{
			HttpCookie httpCookie = new HttpCookie("wizard_index2");
			httpCookie.Path = "/tcsbm";
			httpCookie.Value = "0";
			base.Response.Cookies.Add(httpCookie);
		}

		// Token: 0x06000010 RID: 16 RVA: 0x00003100 File Offset: 0x00001300
		protected void btnSave_Click(object sender, EventArgs e)
		{
			Guid guid;
			if (!Guid.TryParse(this.hidRecordId.Value, out guid))
			{
				this.ClearCookies();
			}
			else if (base.Request.Cookies["wizard_index2"] == null || base.Request.Cookies["wizard_index2"].Value != "1")
			{
				this.ClearCookies();
			}
			else if (!PageValidate.CheckIDCard(this.txtIdCard.Value.Trim()))
			{
				MessageBox.ResponseScript(this, "layer.msg('身份证号有误!');");
			}
			else if (this.hidUploadFile.Value == "" || !File.Exists(base.Server.MapPath(this.hidUploadFile.Value)))
			{
				MessageBox.ResponseScript(this, "layer.msg('请上传头像!');");
			}
			else
			{
				TCSBM.Model.TCSBM_StudentInfo modelByIdCardNo = this.bllStudentInfo.GetModelByIdCardNo(this.txtIdCard.Value.Trim().ToUpper());
				if (modelByIdCardNo != null)
				{
					MessageBox.ResponseScript(this, "layer.msg('您已报名,查询页面可修改待审核的报名信息。');");
				}
				else
				{
					TCSBM.Model.TCSBM_StudentInfo tcsbm_StudentInfo = new TCSBM.Model.TCSBM_StudentInfo();
					tcsbm_StudentInfo.RecordId = new Guid(this.hidRecordId.Value);
					tcsbm_StudentInfo.Id = Guid.NewGuid();
					tcsbm_StudentInfo.IdCardNo = this.txtIdCard.Value.Trim().ToUpper();
					tcsbm_StudentInfo.HomeAddress = this.txtFamilyAddr.Value;
					tcsbm_StudentInfo.GraduateSchool = this.txtSchool.Value;
					tcsbm_StudentInfo.StudentName = this.txtName.Value;
					tcsbm_StudentInfo.Sex = (this.rbMan.Checked ? "1" : "2");
					tcsbm_StudentInfo.BirthDay = new DateTime?(Convert.ToDateTime(this.txtBirth.Value));
					tcsbm_StudentInfo.TelPhone = this.txtAddrPhone.Value;
					tcsbm_StudentInfo.EnrolNo = this.txtNo.Value;
					tcsbm_StudentInfo.ColumnId = new int?(this._ColumnId);
					tcsbm_StudentInfo.ColumnPath = new BM_Areas().GetModel(this._ColumnId).ColumnPath;
					Random random = new Random();
					string text = random.Next(111111, 999999).ToString();
					tcsbm_StudentInfo.LoginPassword = text;
					if (this.hidProId.Value.Length == 0 || this.cblItems.Items.FindByText(this.hidProId.Value) == null)
					{
						MessageBox.ResponseScript(this, "layer.msg('请选择报考项目!');");
					}
					else
					{
						tcsbm_StudentInfo.EnrolItem = "|" + this.cblItems.Items.FindByText(this.hidProId.Value).Value + "|";
						try
						{
							string extension = Path.GetExtension(this.hidUploadFile.Value);
							string text2 = string.Concat(new object[]
							{
								"\\UserFiles\\TCSBM\\",
								this._ColumnId,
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
								if (File.Exists(base.Server.MapPath(text2 + tcsbm_StudentInfo.IdCardNo + extension)))
								{
									File.Delete(base.Server.MapPath(text2 + tcsbm_StudentInfo.IdCardNo + extension));
								}
								File.Move(base.Server.MapPath(this.hidUploadFile.Value), base.Server.MapPath(text2 + tcsbm_StudentInfo.IdCardNo + extension));
							}
							tcsbm_StudentInfo.Photo = text2 + tcsbm_StudentInfo.IdCardNo + extension;
							this.hidUploadFile.Value = text2 + tcsbm_StudentInfo.IdCardNo + extension;
						}
						catch (Exception)
						{
							MessageBox.ResponseScript(this, "layer.msg('头像上传有误,请重新上传!');");
							return;
						}
						if (this.bllStudentInfo.Add(tcsbm_StudentInfo))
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
														this._ColumnId,
														"\\",
														this.hidRecordName.Value,
														"\\honor\\",
														tcsbm_StudentInfo.IdCardNo,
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
											this.modelAward.StudentId = tcsbm_StudentInfo.Id;
											this.bllAward.Update(this.modelAward);
										}
									}
								}
							}
							this.Session["INFO"] = "请一定牢记您的<span class='info'>查询密码:" + text + "</span>,在报名期间内,您可以登录查询页面修改您的报名信息。通过审核后需登录查询页面下载打印准考证,以及查看是否被学校录取。";
							this.lblInfo.Text = this.Session["INFO"].ToString();
							this.Session["USERINFOID"] = tcsbm_StudentInfo.Id;
							MessageBox.ResponseScript(this, "layer.msg('保存成功!');$.cookie('wizard_index2', 2);location.href =location.href");
						}
					}
				}
			}
		}

		// Token: 0x06000011 RID: 17 RVA: 0x0000382C File Offset: 0x00001A2C
		protected void lbtnDownloadEnroll_Click(object sender, EventArgs e)
		{
			Guid empty = Guid.Empty;
			if (this.Session["USERINFOID"] != null && Guid.TryParse(this.Session["USERINFOID"].ToString(), out empty))
			{
				TCSBM.Model.TCSBM_StudentInfo model = this.bllStudentInfo.GetModel(empty);
				if (model != null)
				{
					DataTable dataTable = this.bllItem.GetList("ColumnId=" + model.ColumnId).Tables[0];
					string text = base.Server.MapPath("/UserFiles/TCSBM/temp/" + model.Id + "/");
					string xmlPath = base.Server.MapPath("~/tcsbm/templates/tcsbm.xml");
					WordMLHelper wordMLHelper = new WordMLHelper();
					wordMLHelper.CreateXmlDom(xmlPath);
					Dictionary<string, string> dictionary = new Dictionary<string, string>();
					Dictionary<string, WordMLHelper.WordPic> dictionary2 = new Dictionary<string, WordMLHelper.WordPic>();
					dictionary.Add("$name", model.StudentName);
					dictionary.Add("$sex", (model.Sex == "2") ? "女" : "男");
					dictionary.Add("$birth", model.BirthDay.Value.ToString("yyyy-MM-dd"));
					dictionary.Add("$idcard", model.IdCardNo);
					dictionary.Add("$school", model.GraduateSchool);
					dictionary.Add("$no", model.EnrolNo);
					dictionary.Add("$addr", model.HomeAddress);
					dictionary.Add("$telephone", model.TelPhone);
					string text2 = "";
					foreach (string str in model.EnrolItem.Split(new string[]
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
					DataTable dataTable2 = this.bllAward.GetList("StudentId='" + model.Id + "'").Tables[0];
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
						PicPath = base.Server.MapPath(model.Photo),
						Height = 125,
						Width = 86
					});
					if (model.Photo != "" && File.Exists(base.Server.MapPath(model.Photo)))
					{
						wordMLHelper.InsertImage(base.Server.MapPath(model.Photo), dictionary2, true, "");
					}
					else
					{
						wordMLHelper.InsertImage(model.Photo, dictionary2, false, "照片");
					}
					if (!Directory.Exists(text))
					{
						DirectoryInfo directoryInfo = new DirectoryInfo(text);
						directoryInfo.Create();
					}
					string text4 = text + model.StudentName + model.IdCardNo + ".doc";
					wordMLHelper.Save(text4);
					base.Response.AddHeader("Content-Disposition", "attachment;filename=" + base.Server.UrlEncode(model.StudentName + model.IdCardNo + ".doc"));
					base.Response.WriteFile(text4);
					base.Response.Flush();
					base.Response.End();
				}
				else
				{
					MessageBox.ResponseScript(this, "layer.msg('下载失败!');");
				}
			}
		}

		// Token: 0x04000010 RID: 16
		public int _ColumnId = 0;

		// Token: 0x04000011 RID: 17
		private TCSBM.BLL.TCSBM_Records bllRecords = new TCSBM.BLL.TCSBM_Records();

		// Token: 0x04000012 RID: 18
		private TCSBM.BLL.TCSBM_EnrolItem bllItem = new TCSBM.BLL.TCSBM_EnrolItem();

		// Token: 0x04000013 RID: 19
		private TCSBM.BLL.TCSBM_StudentInfo bllStudentInfo = new TCSBM.BLL.TCSBM_StudentInfo();

		// Token: 0x04000014 RID: 20
		private TCSBM.BLL.TCSBM_Awards bllAward = new TCSBM.BLL.TCSBM_Awards();

		// Token: 0x04000015 RID: 21
		private TCSBM.Model.TCSBM_Awards modelAward = new TCSBM.Model.TCSBM_Awards();

		// Token: 0x04000016 RID: 22
		protected HtmlForm form1;

		// Token: 0x04000017 RID: 23
		protected Literal lblDescript;

		// Token: 0x04000018 RID: 24
		protected HtmlInputButton btnBD;

		// Token: 0x04000019 RID: 25
		protected HtmlInputText txtName;

		// Token: 0x0400001A RID: 26
		protected HtmlInputRadioButton rbMan;

		// Token: 0x0400001B RID: 27
		protected HtmlInputText txtBirth;

		// Token: 0x0400001C RID: 28
		protected HtmlInputText txtNo;

		// Token: 0x0400001D RID: 29
		protected HtmlInputText txtIdCard;

		// Token: 0x0400001E RID: 30
		protected HtmlInputText txtAddrPhone;

		// Token: 0x0400001F RID: 31
		protected HtmlInputText txtSchool;

		// Token: 0x04000020 RID: 32
		protected HtmlInputText txtFamilyAddr;

		// Token: 0x04000021 RID: 33
		protected CheckBoxList cblItems;

		// Token: 0x04000022 RID: 34
		protected HiddenField hidUploadFile;

		// Token: 0x04000023 RID: 35
		protected Button btnSave;

		// Token: 0x04000024 RID: 36
		protected Literal lblInfo;

		// Token: 0x04000025 RID: 37
		protected LinkButton lbtnDownloadEnroll;

		// Token: 0x04000026 RID: 38
		protected HtmlInputButton btnEntry;

		// Token: 0x04000027 RID: 39
		protected HiddenField hidRecordName;

		// Token: 0x04000028 RID: 40
		protected HiddenField hidRecordId;

		// Token: 0x04000029 RID: 41
		protected HiddenField hidHonorIds;

		// Token: 0x0400002A RID: 42
		protected HiddenField hidProId;
	}
}
