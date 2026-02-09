using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using JsonHelper;
using Newtonsoft.Json;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Common.DEncrypt;
using YunEdu.Model;

namespace Wechat.Web.InterFace
{
	// Token: 0x0200000A RID: 10
	public class GetFamilyInfos : IHttpHandler
	{
		// Token: 0x06000025 RID: 37 RVA: 0x00004E3C File Offset: 0x0000303C
		public void ProcessRequest(HttpContext context)
		{
			context.Response.ContentType = "application/json";
			if (context.Request["UserId"] != null)
			{
				this._userId = new Guid(DESEncrypt.Decrypt(context.Request.Cookies["UserId"].Value));
				string text = context.Request["type"];
				if (!string.IsNullOrEmpty(text))
				{
					string text2 = text;
					if (text2 != null)
					{
						if (!(text2 == "GetFamilyContacts"))
						{
							if (!(text2 == "GetClassList"))
							{
								if (!(text2 == "GetGradeList"))
								{
									if (!(text2 == "GetFamilyDetail"))
									{
										if (text2 == "GetFamilylist")
										{
											context.Response.Write(this.GetFamilyList(context));
										}
									}
									else
									{
										this.GetFamilyDetail(context);
									}
								}
								else
								{
									this.GetGradeList(context);
								}
							}
							else
							{
								this.GetClassList(context);
							}
						}
						else
						{
							this.GetFamilyContacts(context);
						}
					}
				}
			}
		}

		// Token: 0x06000026 RID: 38 RVA: 0x00004F4C File Offset: 0x0000314C
		private string GetFamilyList(HttpContext context)
		{
			string where = this.GetWhere(context);
			int pageSize = 10;
			int pageIndex = int.Parse(context.Request["currentPage"]);
			DataTable value = GetRecordByPageOrder.GetList("JC_FamilyInfos a left join JC_StudentInfos b on a.StudentId=b.ID left join JC_GradeInfos d on b.GradeId=d.ID left join JC_ClassInfos c on b.ClassID=c.ID", pageSize, pageIndex, "a.UserName,a.Name,a.ID,c.ClassName,a.TelPhone,d.GradeName", where, "a.Name", null).Tables[0];
			return JsonConvert.SerializeObject(value);
		}

		// Token: 0x06000027 RID: 39 RVA: 0x00004FAC File Offset: 0x000031AC
		private string GetWhere(HttpContext context)
		{
			string text = "1=1 ";
			if (!string.IsNullOrEmpty(context.Request.Form["gradeId"]))
			{
				text = text + " and b.GradeId='" + context.Request.Form["gradeId"] + "'";
			}
			if (!string.IsNullOrEmpty(context.Request.Form["classId"]))
			{
				text = text + " and b.ClassID='" + context.Request.Form["classId"] + "'";
			}
			if (!string.IsNullOrEmpty(context.Request.Form["keyword"]))
			{
				text = text + " and a.Name like'%" + context.Request.Form["keyword"] + "%'";
			}
			return text;
		}

		// Token: 0x06000028 RID: 40 RVA: 0x00005098 File Offset: 0x00003298
		private void GetFamilyContacts(HttpContext context)
		{
			string text = DataSecurity.FilteSQLStrAll(context.Request.Form["keyword"]);
			string teacherNo = DESEncrypt.Decrypt(context.Request.Cookies["UserName"].Value);
			string item = context.Request.Form["classId"];
			string[] source = null;
			if (context.Request.Cookies["RoleLevel"] != null)
			{
				source = DESEncrypt.Decrypt(context.Request.Cookies["RoleLevel"].Value).Split(new char[]
				{
					','
				});
			}
			Dictionary<string, List<GetTeacherInfos.AddressInfo>> dictionary = new Dictionary<string, List<GetTeacherInfos.AddressInfo>>();
			YunEdu.Model.aspnet_Membership model = this.bllMembership.GetModel(this._userId);
			int columnID = model.ColumnID;
			List<string> list = new List<string>();
			if (!string.IsNullOrEmpty(text))
			{
				if (!source.Contains(4.ToString()))
				{
					DataSet teachClass = this.bllSubject.GetTeachClass(columnID, teacherNo, "");
					if (teachClass != null && teachClass.Tables.Count > 0 && teachClass.Tables[0].Rows.Count > 0)
					{
						foreach (object obj in teachClass.Tables[0].Rows)
						{
							DataRow dataRow = (DataRow)obj;
							list.Add(dataRow["ClassID"].ToString());
						}
					}
				}
			}
			else
			{
				list.Add(item);
			}
			DataSet family = this.bllFamilys.GetFamily(columnID, text, list);
			if (family != null && family.Tables.Count > 0 && family.Tables[0].Rows.Count > 0)
			{
				string[] array = new string[]
				{
					"A",
					"B",
					"C",
					"D",
					"E",
					"F",
					"G",
					"H",
					"I",
					"J",
					"K",
					"L",
					"M",
					"N",
					"O",
					"P",
					"Q",
					"R",
					"S",
					"T",
					"U",
					"V",
					"W",
					"X",
					"Y",
					"Z"
				};
				foreach (string key in array)
				{
					dictionary.Add(key, new List<GetTeacherInfos.AddressInfo>());
				}
			}
			foreach (object obj2 in family.Tables[0].Rows)
			{
				DataRow dataRow2 = (DataRow)obj2;
				string text2 = dataRow2["Name"].ToString();
				string phone = (dataRow2["TelPhone"] == DBNull.Value) ? "" : dataRow2["TelPhone"].ToString();
				string userId = dataRow2["ID"].ToString();
				string firstLetter = StringToPinyin.GetFirstLetter(text2);
				if (!string.IsNullOrEmpty(firstLetter))
				{
					if (dictionary.ContainsKey(firstLetter))
					{
						dictionary[firstLetter].Add(new GetTeacherInfos.AddressInfo
						{
							Name = text2,
							Phone = phone,
							UserId = userId
						});
					}
				}
			}
			string s = JsonConvert.SerializeObject(dictionary);
			context.Response.Write(s);
		}

		// Token: 0x06000029 RID: 41 RVA: 0x0000554C File Offset: 0x0000374C
		private void GetFamilyDetail(HttpContext context)
		{
			string g = context.Request.Form["id"];
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			YunEdu.Model.JC_FamilyInfos model = this.bllFamilys.GetModel(new Guid(g));
			if (model != null)
			{
				YunEdu.BLL.Site_Dictionary site_Dictionary = new YunEdu.BLL.Site_Dictionary();
				DataTable dict = site_Dictionary.GetList("DictTypeId in (29,26,31)").Tables[0];
				dictionary.Add("Name", model.Name);
				dictionary.Add("Nation", this.TranslateCode(dict, "29", model.NationCode));
				dictionary.Add("WorkUnit", model.WorkUnit);
				dictionary.Add("TelPhone", model.TelPhone);
				dictionary.Add("Relation", this.TranslateCode(dict, "26", model.RelationCode));
				dictionary.Add("CardType", this.TranslateCode(dict, "31", model.CardTypeCode));
				dictionary.Add("IdCardNo", model.IdCardNo);
				dictionary.Add("Duty", model.Duty);
				dictionary.Add("CurrentAddress", model.CurrentAddress);
			}
			string s = JsonConvert.SerializeObject(dictionary);
			context.Response.Write(s);
		}

		// Token: 0x0600002A RID: 42 RVA: 0x00005694 File Offset: 0x00003894
		private string TranslateCode(DataTable dict, string typeId, object code)
		{
			string result = string.Empty;
			if (code != null)
			{
				dict.DefaultView.RowFilter = string.Format("DictTypeId={0} and DictValue='{1}'", typeId, code.ToString());
				if (dict.DefaultView.Count > 0)
				{
					result = dict.DefaultView.ToTable().Rows[0]["DictText"].ToString();
				}
			}
			return result;
		}

		// Token: 0x0600002B RID: 43 RVA: 0x00005714 File Offset: 0x00003914
		private void GetGradeList(HttpContext context)
		{
			string[] source = null;
			if (context.Request.Cookies["RoleLevel"] != null)
			{
				source = DESEncrypt.Decrypt(context.Request.Cookies["RoleLevel"].Value).Split(new char[]
				{
					','
				});
			}
			YunEdu.Model.aspnet_Membership model = this.bllMembership.GetModel(this._userId);
			int columnID = model.ColumnID;
			string teacherNo = DESEncrypt.Decrypt(context.Request.Cookies["UserName"].Value);
			DataSet dataSet = null;
			if (!source.Contains(4.ToString()))
			{
				dataSet = this.bllSubject.GetTeachGrade(columnID, teacherNo);
			}
			else
			{
				YunEdu.BLL.JC_TermInfos jc_TermInfos = new YunEdu.BLL.JC_TermInfos();
				YunEdu.BLL.JC_GradeInfos jc_GradeInfos = new YunEdu.BLL.JC_GradeInfos();
				DataSet currentTerm = jc_TermInfos.GetCurrentTerm(columnID.ToString());
				if (currentTerm != null && currentTerm.Tables.Count > 0 && currentTerm.Tables[0].Rows.Count > 0)
				{
					dataSet = jc_GradeInfos.GetGradeBySchoolYear(columnID.ToString(), currentTerm.Tables[0].Rows[0]["SchoolYear"].ToString());
				}
			}
			string s = Json.DataTableToJSON(dataSet.Tables[0], "dt");
			context.Response.Write(s);
		}

		// Token: 0x0600002C RID: 44 RVA: 0x0000589C File Offset: 0x00003A9C
		private void GetClassList(HttpContext context)
		{
			string[] source = null;
			if (context.Request.Cookies["RoleLevel"] != null)
			{
				source = DESEncrypt.Decrypt(context.Request.Cookies["RoleLevel"].Value).Split(new char[]
				{
					','
				});
			}
			YunEdu.Model.aspnet_Membership model = this.bllMembership.GetModel(this._userId);
			int columnID = model.ColumnID;
			string str = context.Request.Form["gradeId"];
			string teacherNo = DESEncrypt.Decrypt(context.Request.Cookies["UserName"].Value);
			DataSet dataSet;
			if (!source.Contains(4.ToString()))
			{
				dataSet = this.bllSubject.GetTeachClass(columnID, teacherNo, "");
			}
			else
			{
				YunEdu.BLL.JC_ClassInfos jc_ClassInfos = new YunEdu.BLL.JC_ClassInfos();
				dataSet = jc_ClassInfos.GetList("GradeId='" + str + "'", "ID,ClassName", "OrderId");
			}
			string s = Json.DataTableToJSON(dataSet.Tables[0], "dt");
			context.Response.Write(s);
		}

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x0600002D RID: 45 RVA: 0x000059D4 File Offset: 0x00003BD4
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x04000024 RID: 36
		private Guid _userId;

		// Token: 0x04000025 RID: 37
		private YunEdu.BLL.aspnet_Membership bllMembership = new YunEdu.BLL.aspnet_Membership();

		// Token: 0x04000026 RID: 38
		private YunEdu.BLL.JC_FamilyInfos bllFamilys = new YunEdu.BLL.JC_FamilyInfos();

		// Token: 0x04000027 RID: 39
		private YunEdu.BLL.JC_Subjects bllSubject = new YunEdu.BLL.JC_Subjects();
	}
}
