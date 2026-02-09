using System;
using System.Collections;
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

namespace YunEdu.Web.InterFace
{
	// Token: 0x020000ED RID: 237
	public class GetFamilyInfos : IHttpHandler
	{
		// Token: 0x06000660 RID: 1632 RVA: 0x0008B77C File Offset: 0x0008997C
		public void ProcessRequest(HttpContext context)
		{
			context.Response.ContentType = "application/json";
			if (context.Request["UserId"] != null)
			{
				this._userId = new Guid(DESEncrypt.Decrypt(context.Request.Cookies["UserId"].Value));
				string text = context.Request["type"];
				string a;
				if (!string.IsNullOrEmpty(text) && (a = text) != null)
				{
					if (a == "GetFamilyContacts")
					{
						this.GetFamilyContacts(context);
						return;
					}
					if (a == "GetClassList")
					{
						this.GetClassList(context);
						return;
					}
					if (a == "GetGradeList")
					{
						this.GetGradeList(context);
						return;
					}
					if (a == "GetFamilyDetail")
					{
						this.GetFamilyDetail(context);
						return;
					}
					if (!(a == "GetFamilylist"))
					{
						return;
					}
					context.Response.Write(this.GetFamilyList(context));
				}
			}
		}

		// Token: 0x06000661 RID: 1633 RVA: 0x0008B86C File Offset: 0x00089A6C
		private string GetFamilyList(HttpContext context)
		{
			string where = this.GetWhere(context);
			int pageSize = 10;
			int pageIndex = int.Parse(context.Request["currentPage"]);
			DataTable value = GetRecordByPageOrder.GetList("JC_FamilyInfos a left join JC_StudentInfos b on a.StudentId=b.ID left join JC_GradeInfos d on b.GradeId=d.ID left join JC_ClassInfos c on b.ClassID=c.ID", pageSize, pageIndex, "a.UserName,a.Name,a.ID,c.ClassName,a.TelPhone,d.GradeName", where, "a.Name", null).Tables[0];
			return JsonConvert.SerializeObject(value);
		}

		// Token: 0x06000662 RID: 1634 RVA: 0x0008B8C4 File Offset: 0x00089AC4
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

		// Token: 0x06000663 RID: 1635 RVA: 0x0008B9A0 File Offset: 0x00089BA0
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
				if (source.Contains(4.ToString()))
				{
					goto IL_19D;
				}
				DataSet teachClass = this.bllSubject.GetTeachClass(columnID, teacherNo, "");
				if (teachClass == null || teachClass.Tables.Count <= 0 || teachClass.Tables[0].Rows.Count <= 0)
				{
					goto IL_19D;
				}
				using (IEnumerator enumerator = teachClass.Tables[0].Rows.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						object obj = enumerator.Current;
						DataRow dataRow = (DataRow)obj;
						list.Add(dataRow["ClassID"].ToString());
					}
					goto IL_19D;
				}
			}
			list.Add(item);
			IL_19D:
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
				if (!string.IsNullOrEmpty(firstLetter) && dictionary.ContainsKey(firstLetter))
				{
					dictionary[firstLetter].Add(new GetTeacherInfos.AddressInfo
					{
						Name = text2,
						Phone = phone,
						UserId = userId
					});
				}
			}
			string s = JsonConvert.SerializeObject(dictionary);
			context.Response.Write(s);
		}

		// Token: 0x06000664 RID: 1636 RVA: 0x0008BDEC File Offset: 0x00089FEC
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

		// Token: 0x06000665 RID: 1637 RVA: 0x0008BF20 File Offset: 0x0008A120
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

		// Token: 0x06000666 RID: 1638 RVA: 0x0008BF88 File Offset: 0x0008A188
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

		// Token: 0x06000667 RID: 1639 RVA: 0x0008C0F0 File Offset: 0x0008A2F0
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

		// Token: 0x17000040 RID: 64
		// (get) Token: 0x06000668 RID: 1640 RVA: 0x0008C217 File Offset: 0x0008A417
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x04000CC0 RID: 3264
		private Guid _userId;

		// Token: 0x04000CC1 RID: 3265
		private YunEdu.BLL.aspnet_Membership bllMembership = new YunEdu.BLL.aspnet_Membership();

		// Token: 0x04000CC2 RID: 3266
		private YunEdu.BLL.JC_FamilyInfos bllFamilys = new YunEdu.BLL.JC_FamilyInfos();

		// Token: 0x04000CC3 RID: 3267
		private YunEdu.BLL.JC_Subjects bllSubject = new YunEdu.BLL.JC_Subjects();
	}
}
