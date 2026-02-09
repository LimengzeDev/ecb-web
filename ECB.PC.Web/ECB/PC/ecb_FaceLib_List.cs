using System;
using System.Data;
using System.IO;
using System.Text;
using System.Web;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using ECB.PC.BLL;
using Ionic.Zip;
using XYArea.Class;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Common.DEncrypt;

namespace ECB.PC.Web.ECB.PC
{
	// Token: 0x0200001D RID: 29
	public class ecb_FaceLib_List : AdminCommonJC
	{
		// Token: 0x06000099 RID: 153 RVA: 0x0000DCE0 File Offset: 0x0000BEE0
		protected void Page_Load(object sender, EventArgs e)
		{
			bool flag = !base.IsPostBack;
			if (flag)
			{
				DataTable dataTable = new JC_Config().GetList("'" + base.modelAreaUser.ColumnPath + "|' like AreaPath+'|%' and len(ApiUrl)>0").Tables[0];
				bool flag2 = dataTable.Rows.Count > 0;
				if (flag2)
				{
					this.pcServiceApiUrl = DESEncrypt.Decrypt(dataTable.Rows[0]["DomainName"].ToString(), "Xue@Yun%66");
					bool flag3 = !this.pcServiceApiUrl.Contains("http");
					if (flag3)
					{
						this.pcServiceApiUrl = "http://" + this.pcServiceApiUrl;
					}
				}
				this.Area_Class.DefaultColumnPath = base.modelAreaUser.ColumnPath;
				this.Area_Class.UserId = base.UserId;
				this.Area_Class.RoleLevel = base.RoleLevel;
				this.Area_Class.IsTermEnable = false;
				DataTable dataSource = new JC_Department().GetList("Columnpath+'|' LIKE '" + base.modelAreaUser.ColumnPath + "|%'").Tables[0];
				this.ddlDept.DataSource = dataSource;
				this.ddlDept.DataTextField = "DeptName";
				this.ddlDept.DataValueField = "ID";
				this.ddlDept.DataBind();
				this.ddlDept.Items.Insert(0, new ListItem("==请选择==", "-1"));
			}
		}

		// Token: 0x0600009A RID: 154 RVA: 0x0000DE74 File Offset: 0x0000C074
		protected void btnDown_Click(object sender, EventArgs e)
		{
			string classId = this.Area_Class.ClassId;
			string selectedValue = this.ddlDept.SelectedValue;
			string text = this.txtSearch.Text;
			string selectedValue2 = this.ddlRole.SelectedValue;
			string selectedValue3 = this.ddlUploadStatus.SelectedValue;
			string tabName = "";
			string text2 = "1=1";
			bool flag = !string.IsNullOrEmpty(selectedValue2) && selectedValue2 != "-1";
			if (flag)
			{
				string fileName = "";
				bool flag2 = selectedValue2 == "0";
				if (flag2)
				{
					tabName = " UserInfos a left join aspnet_Membership t on a.UserID=t.UserId LEFT JOIN  face_lib b on a.UserId=b.UserId";
					fileName = "t.UserID,t.ColumnID,t.CName,t.IDCardNo,b.PicPath";
					bool flag3 = !string.IsNullOrEmpty(selectedValue) && selectedValue != "-1";
					if (flag3)
					{
						text2 = string.Concat(new string[]
						{
							text2,
							"and t.UserName in (select TeacherNo from  JC_TeacherDept   where DeptId='",
							selectedValue,
							"' and SchoolColumnID='",
							base.modelAreaUser.ColumnID.ToString(),
							"') "
						});
					}
				}
				else
				{
					bool flag4 = selectedValue2 == "1";
					if (flag4)
					{
						tabName = " JC_StudentInfos a left join aspnet_Membership t on a.Id=t.UserId LEFT JOIN  face_lib b on a.Id=b.UserId";
						fileName = "t.UserID,t.ColumnID,t.CName,t.IDCardNo,b.PicPath,a.StudentCode";
						bool flag5 = !string.IsNullOrEmpty(classId);
						if (flag5)
						{
							text2 = text2 + "AND ClassID='" + classId + "'";
						}
					}
				}
				bool flag6 = !string.IsNullOrEmpty(text);
				if (flag6)
				{
					text2 += string.Format(" and (t.IDCardNo like '%{0}%' or t.CName like '%{0}%')", DataSecurity.FilteSQLStrAll(text));
				}
				bool flag7 = !string.IsNullOrEmpty(selectedValue3);
				if (flag7)
				{
					bool flag8 = selectedValue3 == "-1";
					if (flag8)
					{
						text2 += " and b.status is null";
					}
					else
					{
						text2 = text2 + " and b.status=" + selectedValue3;
					}
				}
				DataTable dataTable = new ecb_config().GetListByPage(fileName, tabName, "t.ColumnPath+'|' LIKE '" + base.modelAreaUser.ColumnPath + "|%' and b.UserId is not null AND " + text2, "b.LastEditDate desc,t.CName", -1, -1).Tables[0];
				bool flag9 = dataTable.Rows.Count > 0;
				if (flag9)
				{
					string path = string.Format("/userfiles/{0}/{1}/temporary/{2}/", CodeTable.FileType.images, base.modelAreaUser.ColumnID, DateTime.Now.ToString("HHmmss"));
					bool flag10 = !Directory.Exists(HttpContext.Current.Server.MapPath(path));
					if (flag10)
					{
						Directory.CreateDirectory(HttpContext.Current.Server.MapPath(path));
					}
					foreach (object obj in dataTable.Rows)
					{
						DataRow dataRow = (DataRow)obj;
						int num = dataRow["PicPath"].ToString().IndexOf("/userfiles");
						int num2 = dataRow["PicPath"].ToString().IndexOf("?dte");
						bool flag11 = dataRow["PicPath"].ToString().IndexOf("?dte") < 0;
						if (flag11)
						{
							num2 = dataRow["PicPath"].ToString().Length;
						}
						string text3 = HttpContext.Current.Server.MapPath(dataRow["PicPath"].ToString().Substring(num, num2 - num));
						bool flag12 = selectedValue2 == "1";
						if (flag12)
						{
							string text4 = string.Concat(new string[]
							{
								HttpContext.Current.Server.MapPath(path),
								"\\",
								dataRow["CName"].ToString(),
								" ",
								dataRow["StudentCode"].ToString(),
								".png"
							});
							bool flag13 = File.Exists(text3);
							if (flag13)
							{
								int num3 = 1;
								while (File.Exists(text4))
								{
									text4 = string.Concat(new string[]
									{
										HttpContext.Current.Server.MapPath(path),
										"\\",
										dataRow["CName"].ToString(),
										" ",
										dataRow["StudentCode"].ToString(),
										num3.ToString(),
										".png"
									});
									num3++;
								}
								File.Copy(text3, text4);
							}
						}
						else
						{
							bool flag14 = selectedValue2 == "0";
							if (flag14)
							{
								string text4 = string.Concat(new string[]
								{
									HttpContext.Current.Server.MapPath(path),
									"\\",
									dataRow["CName"].ToString(),
									" ",
									dataRow["IDCardNo"].ToString(),
									".png"
								});
								bool flag15 = File.Exists(text3);
								if (flag15)
								{
									int num4 = 1;
									while (File.Exists(text4))
									{
										text4 = string.Concat(new string[]
										{
											HttpContext.Current.Server.MapPath(path),
											"\\",
											dataRow["CName"].ToString(),
											" ",
											dataRow["IDCardNo"].ToString(),
											num4.ToString(),
											".png"
										});
										num4++;
									}
									File.Copy(text3, text4);
								}
							}
						}
					}
					string directory = CodeTable.GetDirectory(base.modelAreaUser.ColumnPath, base.UserName, CodeTable.FileType.images);
					string text5 = base.Server.MapPath(directory);
					bool flag16 = !Directory.Exists(text5);
					if (flag16)
					{
						DirectoryInfo directoryInfo = new DirectoryInfo(text5);
						directoryInfo.Create();
					}
					string str = "人脸导出" + DateTime.Now.ToString("HHmmss") + ".zip";
					using (ZipFile zipFile = new ZipFile(Encoding.GetEncoding("GBK")))
					{
						zipFile.AddDirectory(base.Server.MapPath(path));
						zipFile.Save(text5 + str);
					}
					DirectoryInfo directoryInfo2 = new DirectoryInfo(base.Server.MapPath(path));
					directoryInfo2.Delete(true);
					base.Response.Clear();
					base.Response.AddHeader("Content-Disposition", "attachment;filename=" + HttpUtility.UrlEncode("人脸导出.zip", Encoding.UTF8));
					base.Response.ContentType = "application/octet-stream";
					base.Response.TransmitFile(text5 + str);
					base.Response.End();
					DirectoryInfo directoryInfo3 = new DirectoryInfo(base.Server.MapPath(directory));
					directoryInfo3.Delete(true);
				}
			}
		}

		// Token: 0x04000192 RID: 402
		public string pcServiceApiUrl = "";

		// Token: 0x04000193 RID: 403
		protected HtmlForm form1;

		// Token: 0x04000194 RID: 404
		protected Panel pnlButtons;

		// Token: 0x04000195 RID: 405
		protected Area_Class Area_Class;

		// Token: 0x04000196 RID: 406
		protected HiddenField hidClassId;

		// Token: 0x04000197 RID: 407
		protected DropDownList ddlDept;

		// Token: 0x04000198 RID: 408
		protected DropDownList ddlRole;

		// Token: 0x04000199 RID: 409
		protected DropDownList ddlUploadStatus;

		// Token: 0x0400019A RID: 410
		protected TextBox txtSearch;

		// Token: 0x0400019B RID: 411
		protected Panel pnlSaveImg;

		// Token: 0x0400019C RID: 412
		protected HiddenField hidImgList;

		// Token: 0x0400019D RID: 413
		protected HiddenField hidNameList;

		// Token: 0x0400019E RID: 414
		protected Label lblmsg;

		// Token: 0x0400019F RID: 415
		protected HiddenField hidUserId;
	}
}
