using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Web.UI;
using YunEdu.Common;
using YunEdu.Common.DEncrypt;
using YunEdu.Model;

namespace DataToExcel
{
	// Token: 0x020000D9 RID: 217
	public class DataToExcel : Page
	{
		// Token: 0x060005F9 RID: 1529 RVA: 0x00082DD0 File Offset: 0x00080FD0
		public void DataToWord(DataTable dt, string modelPath, string modelPath1, string docPath, IList<Site_Dictionary> dictlist)
		{
			WordMLHelper wordMLHelper = new WordMLHelper();
			wordMLHelper.CreateXmlDom(modelPath1);
			ArrayList arrayList = new ArrayList();
			int count = dt.Rows.Count;
			this.dicts = dictlist;
			int num = 0;
			foreach (object obj in dt.Rows)
			{
				DataRow dataRow = (DataRow)obj;
				num++;
				Dictionary<string, string> dictionary = new Dictionary<string, string>();
				new Dictionary<string, DataTable>();
				Dictionary<string, WordMLHelper.WordPic> dictionary2 = new Dictionary<string, WordMLHelper.WordPic>();
				WordMLHelper wordMLHelper2 = new WordMLHelper();
				wordMLHelper2.CreateXmlDom(modelPath);
				dictionary.Clear();
				dictionary.Add("TName", dataRow["TName"].ToString());
				dictionary.Add("CengYongMing", dataRow["CengYongMing"].ToString());
				dictionary.Add("Sex", dataRow["Sex"].ToString());
				dictionary.Add("Birthday", dataRow["Birthday"].ToString());
				dictionary.Add("NativeID", dataRow["NativeID"].ToString());
				dictionary.Add("IsPassCounty", (dataRow["IsPassCounty"].ToString() == "True") ? "是" : "否");
				dictionary.Add("NameQuanPin", dataRow["NameQuanPin"].ToString());
				dictionary.Add("PoliticalID", this.GetDict(2, dataRow["PoliticalID"].ToString()));
				dictionary.Add("IdCard", DESEncrypt.Decrypt(dataRow["IdCard"].ToString()));
				dictionary.Add("UserNo", dataRow["UserNo"].ToString());
				dictionary.Add("WorkingTime", this.EditorDateTime(dataRow["WorkingTime"].ToString()));
				dictionary.Add("IsGetZGZ", (dataRow["IsGetZGZ"].ToString() == "True") ? "是" : "否");
				dictionary.Add("GetZGZTime", this.EditorDateTime(dataRow["GetZGZTime"].ToString()));
				dictionary.Add("ZGZNo", dataRow["ZGZNo"].ToString());
				dictionary.Add("Telephone", DESEncrypt.Decrypt(dataRow["Telephone"].ToString()));
				dictionary.Add("LastMajorName", dataRow["LastMajorName"].ToString());
				dictionary.Add("MajorName", dataRow["MajorName"].ToString());
				dictionary.Add("MobilePhone", DESEncrypt.Decrypt(dataRow["MobilePhone"].ToString()));
				dictionary.Add("GraduateTime", this.EditorDateTime(dataRow["GraduateTime"].ToString()));
				dictionary.Add("QualificationID", this.GetDict(4, dataRow["QualificationID"].ToString()));
				dictionary.Add("StudyDegreeID", this.GetDict(11, dataRow["StudyDegreeID"].ToString()));
				dictionary.Add("StudyQualificationID", this.GetDict(10, dataRow["StudyQualificationID"].ToString()));
				dictionary.Add("DegreeID", this.GetDict(7, dataRow["DegreeID"].ToString()));
				dictionary.Add("JobTitleID", this.GetDict(9, dataRow["JobTitleID"].ToString()));
				dictionary.Add("UserTypeID", dataRow["UserTypeID"].ToString());
				dictionary.Add("CurrentTeachingPeriod", dataRow["CurrentTeachingPeriod"].ToString());
				dictionary.Add("IsHeadteacher", (dataRow["IsHeadteacher"].ToString() == "True") ? "是" : "否");
				dictionary.Add("MainTeachingSubject", dataRow["MainTeachingSubject"].ToString());
				dictionary.Add("TeachingSubject", dataRow["TeachingSubject"].ToString());
				dictionary.Add("IsSuperTeacher", (dataRow["IsSuperTeacher"].ToString() == "True") ? "是" : "否");
				string[] array = dataRow["SubjectHeader"].ToString().Split(new char[]
				{
					','
				});
				string text = "";
				foreach (string text2 in array)
				{
					if (text2 != "" && text2 != null)
					{
						text = text + this.GetDict(12, text2) + " ";
					}
				}
				dictionary.Add("SubjectHeader", text);
				string[] array3 = dataRow["EliteTeacher"].ToString().Split(new char[]
				{
					','
				});
				string text3 = "";
				foreach (string text4 in array3)
				{
					if (text4 != "" && text4 != null)
					{
						text3 = text3 + this.GetDict(13, text4) + " ";
					}
				}
				dictionary.Add("EliteTeacher", text3);
				dictionary.Add("GPNCTeacher", (dataRow["GPNCTeacher"].ToString() == "True") ? "是" : "否");
				dictionary.Add("MBZZTeacher", (dataRow["MBZZTeacher"].ToString() == "True") ? "是" : "否");
				dictionary.Add("TGTeacher", (dataRow["TGTeacher"].ToString() == "True") ? "是" : "否");
				dictionary.Add("PinJobTtileId", this.GetDict(9, dataRow["PinJobTtileId"].ToString()));
				dictionary.Add("JobTitleTime", this.EditorDateTime(dataRow["JobTitleTime"].ToString()));
				dictionary.Add("PinJobTitleTime", this.EditorDateTime(dataRow["PinJobTitleTime"].ToString()));
				dictionary.Add("LastGraduateSchool", dataRow["LastGraduateSchool"].ToString());
				dictionary.Add("LastGraduateTime", this.EditorDateTime(dataRow["LastGraduateTime"].ToString()));
				dictionary.Add("SchoolPassTime", this.EditorDateTime(dataRow["SchoolPassTime"].ToString()));
				dictionary.Add("NationalID", this.GetDict(1, dataRow["NationalID"].ToString()));
				dictionary.Add("SchoolPassBy", dataRow["SchoolAdminTName"].ToString());
				dictionary.Add("CountyPassBy", dataRow["CountryAdminTName"].ToString());
				dictionary.Add("GraduateSchool", dataRow["GraduateSchool"].ToString());
				dictionary.Add("CountyPassTime", this.EditorDateTime(dataRow["CountyPassTime"].ToString()));
				dictionary.Add("CityPassBy", dataRow["CityAdminTName"].ToString());
				dictionary.Add("CitylPassTime", this.EditorDateTime(dataRow["CitylPassTime"].ToString()));
				dictionary.Add("ProvincePassBy", dataRow["ProvinceAdminTName"].ToString());
				dictionary.Add("ProvincePassTime", this.EditorDateTime(dataRow["ProvincePassTime"].ToString()));
				dictionary.Add("IsPassSchool", (dataRow["IsPassSchool"].ToString() == "True") ? "是" : "否");
				dictionary.Add("SchoolPassComments", dataRow["SchoolPassComments"].ToString());
				dictionary.Add("CountyPassComments", dataRow["CountyPassComments"].ToString());
				dictionary.Add("IsPassCity", (dataRow["IsPassCity"].ToString() == "True") ? "是" : "否");
				dictionary.Add("CityPassComments", dataRow["CityPassComments"].ToString());
				dictionary.Add("IsPassProvince", (dataRow["IsPassProvince"].ToString() == "True") ? "是" : "否");
				dictionary.Add("ProvincePassComments", dataRow["ProvincePassComments"].ToString());
				dictionary.Add("JobEmployTime", this.EditorDateTime(dataRow["JobEmployTime"].ToString()));
				dictionary.Add("UserTypeName", dataRow["UserTypeName"].ToString());
				dictionary.Add("FirstDegreeID", this.GetDict(4, dataRow["FirstDegreeID"].ToString()));
				dictionary.Add("ZGZType", this.GetDict(14, dataRow["ZGZType"].ToString()));
				dictionary.Add("Email", DESEncrypt.Decrypt(dataRow["Email"].ToString()));
				string text5 = base.Server.MapPath(dataRow["UserPhoto"].ToString());
				WordMLHelper.WordPic wordPic = new WordMLHelper.WordPic();
				wordPic.Height = 154;
				wordPic.Width = 114;
				wordPic.PicPath = text5;
				dictionary2.Clear();
				dictionary2.Add("UserPhoto", wordPic);
				if (File.Exists(text5))
				{
					wordMLHelper2.InsertImage(text5, dictionary2, true, "", num);
				}
				else
				{
					wordMLHelper2.InsertImage(text5, dictionary2, false, "照片", num);
				}
				wordMLHelper2.ReplaceNodeText(dictionary);
				arrayList.Add(wordMLHelper2.GetDocSection());
			}
			wordMLHelper.MerginDoc(arrayList);
			wordMLHelper.Save(docPath);
		}

		// Token: 0x060005FA RID: 1530 RVA: 0x000838AC File Offset: 0x00081AAC
		private string EditorDateTime(string dt)
		{
			return (DateTime.Parse(dt).ToString("yyyy-MM-dd") == "1753-01-01") ? "" : DateTime.Parse(dt).ToString("yyyy-MM-dd");
		}

		// Token: 0x060005FB RID: 1531 RVA: 0x000838F4 File Offset: 0x00081AF4
		private string GetDict(int typeid, string value)
		{
			foreach (Site_Dictionary site_Dictionary in this.dicts)
			{
				if (site_Dictionary.DictTypeId == typeid && site_Dictionary.DictValue == value)
				{
					return site_Dictionary.DictText;
				}
			}
			return "";
		}

		// Token: 0x04000C11 RID: 3089
		private IList<Site_Dictionary> dicts;
	}
}
