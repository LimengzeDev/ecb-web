using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.IO;
using System.Text;
using System.Web;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using ECB.PC.BLL;
using XYArea.Class;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Common.DEncrypt;

namespace ECB.PC.Web.ECB.PC
{
	// Token: 0x02000062 RID: 98
	public class ecb_student_card_export : AdminCommonJC
	{
		// Token: 0x06000278 RID: 632 RVA: 0x0002E7C8 File Offset: 0x0002C9C8
		protected void Page_Load(object sender, EventArgs e)
		{
			this.Area_Class1.DefaultColumnPath = base.modelAreaUser.ColumnPath;
			this.Area_Class1.UserId = base.UserId;
			this.Area_Class1.RoleLevel = base.RoleLevel;
			this.Area_Class1.IsTermEnable = false;
			base.CheckIsHistory(this.Area_Class1.IsHistory);
		}

		// Token: 0x06000279 RID: 633 RVA: 0x0002E830 File Offset: 0x0002CA30
		protected void btnExport_Click(object sender, EventArgs e)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(" 1=1 ");
			string text = "全校";
			bool flag = !string.IsNullOrEmpty(this.Area_Class1.GradeId);
			if (flag)
			{
				text = new JC_GradeInfos().GetModel(new Guid(this.Area_Class1.GradeId)).GradeName;
				stringBuilder.AppendFormat(" and a.GradeID='{0}'", this.Area_Class1.GradeId);
			}
			bool flag2 = !string.IsNullOrEmpty(this.Area_Class1.ClassId);
			if (flag2)
			{
				text = new YunEdu.BLL.JC_ClassInfos().GetModel(new Guid(this.Area_Class1.ClassId)).ClassName;
				stringBuilder.AppendFormat(" and a.ClassID='{0}'", this.Area_Class1.ClassId);
			}
			bool flag3 = this.hidUser.Value != "0";
			if (flag3)
			{
				stringBuilder.AppendFormat(" and a.ID in ('{0}')", this.hidUser.Value.Substring(0, this.hidUser.Value.Length - 1));
			}
			DataTable dataTable = new ECB.PC.BLL.JC_ClassInfos().GetStudentList(stringBuilder.ToString()).Tables[0];
			bool flag4 = dataTable.Rows.Count > 0;
			if (flag4)
			{
				string text2 = base.Server.MapPath("/UserFiles/XSKDC/temp/");
				string text3 = base.Server.MapPath("/UserFiles/XSKDCQr/temp/");
				string xmlPath = base.Server.MapPath("template/xsk.xml");
				WordMLHelper wordMLHelper = new WordMLHelper();
				Dictionary<string, string> dictionary = new Dictionary<string, string>();
				Dictionary<string, WordMLHelper.WordPic> dictionary2 = new Dictionary<string, WordMLHelper.WordPic>();
				WordMLHelper.WordPic wordPic = new WordMLHelper.WordPic();
				wordPic.Height = 90;
				wordPic.Width = 73;
				WordMLHelper.WordPic wordPic2 = new WordMLHelper.WordPic();
				wordPic2.Height = 50;
				wordPic2.Width = 50;
				for (int i = 0; i < dataTable.Rows.Count; i++)
				{
					wordMLHelper = new WordMLHelper();
					dictionary = new Dictionary<string, string>();
					dictionary2 = new Dictionary<string, WordMLHelper.WordPic>();
					wordMLHelper.CreateXmlDom(xmlPath);
					dictionary.Add("$name", dataTable.Rows[i]["StudentName"].ToString());
					dictionary.Add("$xueduan", dataTable.Rows[i]["DictText"].ToString());
					dictionary.Add("$class", dataTable.Rows[i]["ClassName"].ToString());
					wordMLHelper.ReplaceNodeText(dictionary);
					bool flag5 = dataTable.Rows[i]["Photo"].ToString() != "" && File.Exists(base.Server.MapPath(dataTable.Rows[i]["Photo"].ToString()));
					if (flag5)
					{
						wordPic.PicPath = base.Server.MapPath(dataTable.Rows[i]["Photo"].ToString());
					}
					else
					{
						wordPic.PicPath = base.Server.MapPath("/ECB.PC/images/student_card_default.png");
					}
					dictionary2.Add("$pic", wordPic);
					string text4 = text3 + DateTime.Now.ToString("yyyyMMddHHmmssffff") + ".jpg";
					bool flag6 = !Directory.Exists(text3);
					if (flag6)
					{
						DirectoryInfo directoryInfo = new DirectoryInfo(text3);
						directoryInfo.Create();
					}
					Bitmap bitmap = new Bitmap(100, 100);
					bitmap = QRCodeHelper.CreateQRCodeWithLogo(string.Concat(new string[]
					{
						"http://",
						HttpContext.Current.Request.Url.Host,
						":",
						HttpContext.Current.Request.Url.Port.ToString(),
						"/valid.html?type=StudentLogin&userName=",
						DESEncrypt.Encrypt(dataTable.Rows[i]["UserName"].ToString(), "Xue@Yun%66"),
						"&pwd=",
						dataTable.Rows[i]["DPassword"].ToString()
					}), base.Server.MapPath("/ECB.PC/images/QRlogo.png"));
					bitmap.Save(text4);
					bitmap.Dispose();
					wordPic2.PicPath = text4;
					dictionary2.Add("$qrcode", wordPic2);
					wordMLHelper.InsertImage(wordPic.PicPath, dictionary2, true, "");
					bool flag7 = !Directory.Exists(text2);
					if (flag7)
					{
						DirectoryInfo directoryInfo2 = new DirectoryInfo(text2);
						directoryInfo2.Create();
					}
					string str = dataTable.Rows[i]["StudentName"].ToString() + DateTime.Now.ToString("yyyyMMddHHss");
					wordMLHelper.Save(text2 + str + ".doc");
				}
				string directory = CodeTable.GetDirectory(base.modelAreaUser.ColumnPath, base.UserName, CodeTable.FileType.files);
				string text5 = base.Server.MapPath(directory);
				bool flag8 = !Directory.Exists(text5);
				if (flag8)
				{
					DirectoryInfo directoryInfo3 = new DirectoryInfo(text5);
					directoryInfo3.Create();
				}
				string str2 = string.Concat(new string[]
				{
					"学生卡打印（",
					text,
					"）",
					DateTime.Now.ToString("HHmmss"),
					".zip"
				});
				ZipHelper.CreateZip(base.Server.MapPath("/UserFiles/XSKDC/"), text5 + str2);
				DirectoryInfo directoryInfo4 = new DirectoryInfo(text2);
				directoryInfo4.Delete(true);
				DirectoryInfo directoryInfo5 = new DirectoryInfo(text3);
				directoryInfo5.Delete(true);
				base.Response.Clear();
				base.Response.AddHeader("Content-Disposition", "attachment;filename=" + HttpUtility.UrlEncode("学生卡打印（" + text + "）.zip", Encoding.UTF8));
				base.Response.ContentType = "application/x-zip-compressed";
				base.Response.TransmitFile(text5 + str2);
				base.Response.End();
			}
		}

		// Token: 0x0600027A RID: 634 RVA: 0x0002EE80 File Offset: 0x0002D080
		protected void btnExport_Multi_Click(object sender, EventArgs e)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(" 1=1 ");
			string text = "全校";
			bool flag = !string.IsNullOrEmpty(this.Area_Class1.GradeId);
			if (flag)
			{
				text = new JC_GradeInfos().GetModel(new Guid(this.Area_Class1.GradeId)).GradeName;
				stringBuilder.AppendFormat(" and a.GradeID='{0}'", this.Area_Class1.GradeId);
			}
			bool flag2 = !string.IsNullOrEmpty(this.Area_Class1.ClassId);
			if (flag2)
			{
				text = new YunEdu.BLL.JC_ClassInfos().GetModel(new Guid(this.Area_Class1.ClassId)).ClassName;
				stringBuilder.AppendFormat(" and a.ClassID='{0}'", this.Area_Class1.ClassId);
			}
			bool flag3 = this.hidUser.Value != "0";
			if (flag3)
			{
				string arg = "'" + this.hidUser.Value.Substring(0, this.hidUser.Value.Length - 1).Replace(",", "','") + "'";
				stringBuilder.AppendFormat(" and a.ID in ({0})", arg);
			}
			DataTable dataTable = new ECB.PC.BLL.JC_ClassInfos().GetStudentList(stringBuilder.ToString()).Tables[0];
			bool flag4 = dataTable.Rows.Count > 0;
			if (flag4)
			{
				string text2 = base.Server.MapPath("/UserFiles/XSKDC/temp/");
				string text3 = base.Server.MapPath("/UserFiles/XSKDCQr/temp/");
				string xmlPath = base.Server.MapPath("template/xsk_multi.xml");
				WordMLHelper wordMLHelper = new WordMLHelper();
				Dictionary<string, string> dictionary = new Dictionary<string, string>();
				Dictionary<string, WordMLHelper.WordPic> dictionary2 = new Dictionary<string, WordMLHelper.WordPic>();
				for (int i = 0; i < ((dataTable.Rows.Count % 9 == 0) ? (dataTable.Rows.Count / 9) : (Convert.ToInt32(dataTable.Rows.Count / 9) + 1)); i++)
				{
					wordMLHelper = new WordMLHelper();
					wordMLHelper.CreateXmlDom(xmlPath);
					dictionary = new Dictionary<string, string>();
					dictionary2 = new Dictionary<string, WordMLHelper.WordPic>();
					string text4 = "";
					for (int j = i * 9; j < 9 * (i + 1); j++)
					{
						bool flag5 = j >= dataTable.Rows.Count;
						if (flag5)
						{
							dictionary.Add("$name" + (j % 9 + 1).ToString(), "");
							dictionary.Add("$xueduan" + (j % 9 + 1).ToString(), "");
							dictionary.Add("$class" + (j % 9 + 1).ToString(), "");
							dictionary.Add("$pic" + (j % 9 + 1).ToString(), "");
							dictionary.Add("$qrcode" + (j % 9 + 1).ToString(), "");
							wordMLHelper.ReplaceNodeText(dictionary);
						}
						else
						{
							WordMLHelper.WordPic wordPic = new WordMLHelper.WordPic();
							wordPic.Height = 90;
							wordPic.Width = 73;
							WordMLHelper.WordPic wordPic2 = new WordMLHelper.WordPic();
							wordPic2.Height = 50;
							wordPic2.Width = 50;
							dictionary.Add("$name" + (j % 9 + 1).ToString(), dataTable.Rows[j]["StudentName"].ToString());
							dictionary.Add("$xueduan" + (j % 9 + 1).ToString(), dataTable.Rows[j]["DictText"].ToString());
							dictionary.Add("$class" + (j % 9 + 1).ToString(), dataTable.Rows[j]["ClassName"].ToString());
							wordMLHelper.ReplaceNodeText(dictionary);
							bool flag6 = dataTable.Rows[i]["Photo"].ToString() != "" && File.Exists(base.Server.MapPath(dataTable.Rows[j]["Photo"].ToString()));
							if (flag6)
							{
								wordPic.PicPath = base.Server.MapPath(dataTable.Rows[j]["Photo"].ToString());
							}
							else
							{
								wordPic.PicPath = base.Server.MapPath("/ECB.PC/images/student_card_default.png");
							}
							string text5 = text3 + dataTable.Rows[j]["StudentName"].ToString() + dataTable.Rows[j]["UserName"].ToString() + ".jpg";
							bool flag7 = !Directory.Exists(text3);
							if (flag7)
							{
								DirectoryInfo directoryInfo = new DirectoryInfo(text3);
								directoryInfo.Create();
							}
							Bitmap bitmap = new Bitmap(100, 100);
							bitmap = QRCodeHelper.CreateQRCodeWithLogo(string.Concat(new string[]
							{
								"http://",
								HttpContext.Current.Request.Url.Host,
								":",
								HttpContext.Current.Request.Url.Port.ToString(),
								"/valid.html?type=StudentLogin&userName=",
								DESEncrypt.Encrypt(dataTable.Rows[j]["UserName"].ToString(), "Xue@Yun%66"),
								"&pwd=",
								dataTable.Rows[j]["DPassword"].ToString()
							}), base.Server.MapPath("/ECB.PC/images/QRlogo.png"));
							bitmap.Save(text5);
							bitmap.Dispose();
							wordPic2.PicPath = text5;
							dictionary2.Add("$pic" + (j % 9 + 1).ToString(), wordPic);
							dictionary2.Add("$qrcode" + (j % 9 + 1).ToString(), wordPic2);
							text4 = text4 + "、" + dataTable.Rows[j]["StudentName"].ToString();
						}
					}
					wordMLHelper.InsertImage("", dictionary2, true, "");
					bool flag8 = !Directory.Exists(text2);
					if (flag8)
					{
						DirectoryInfo directoryInfo2 = new DirectoryInfo(text2);
						directoryInfo2.Create();
					}
					text4 = text4.Substring(1) + DateTime.Now.ToString("yyyyMMddHHss");
					wordMLHelper.Save(text2 + text4 + ".doc");
				}
				string directory = CodeTable.GetDirectory(base.modelAreaUser.ColumnPath, base.UserName, CodeTable.FileType.files);
				string text6 = base.Server.MapPath(directory);
				bool flag9 = !Directory.Exists(text6);
				if (flag9)
				{
					DirectoryInfo directoryInfo3 = new DirectoryInfo(text6);
					directoryInfo3.Create();
				}
				string str = string.Concat(new string[]
				{
					"学生卡打印（",
					text,
					"）",
					DateTime.Now.ToString("HHmmss"),
					".zip"
				});
				ZipHelper.CreateZip(base.Server.MapPath("/UserFiles/XSKDC/"), text6 + str);
				DirectoryInfo directoryInfo4 = new DirectoryInfo(text2);
				directoryInfo4.Delete(true);
				DirectoryInfo directoryInfo5 = new DirectoryInfo(text3);
				directoryInfo5.Delete(true);
				base.Response.Clear();
				base.Response.AddHeader("Content-Disposition", "attachment;filename=" + HttpUtility.UrlEncode("学生卡打印（" + text + "）.zip", Encoding.UTF8));
				base.Response.ContentType = "application/x-zip-compressed";
				base.Response.TransmitFile(text6 + str);
				base.Response.End();
			}
		}

		// Token: 0x0400053C RID: 1340
		protected HtmlForm form1;

		// Token: 0x0400053D RID: 1341
		protected Panel pnlButtons;

		// Token: 0x0400053E RID: 1342
		protected Area_Class Area_Class1;

		// Token: 0x0400053F RID: 1343
		protected TextBox txtUser;

		// Token: 0x04000540 RID: 1344
		protected HiddenField hidUser;

		// Token: 0x04000541 RID: 1345
		protected Button btnExport;

		// Token: 0x04000542 RID: 1346
		protected Button btnExport_Multi;
	}
}
