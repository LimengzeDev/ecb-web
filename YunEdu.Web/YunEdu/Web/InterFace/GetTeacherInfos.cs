using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Web;
using JsonHelper;
using Newtonsoft.Json;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Common.DEncrypt;
using YunEdu.Model;

namespace YunEdu.Web.InterFace
{
	// Token: 0x02000200 RID: 512
	public class GetTeacherInfos : IHttpHandler
	{
		// Token: 0x06000EEC RID: 3820 RVA: 0x0013B4D8 File Offset: 0x001396D8
		public void ProcessRequest(HttpContext context)
		{
			context.Response.ContentType = "application/json";
			if (context.Request["UserId"] != null)
			{
				this.UserId = new Guid(DESEncrypt.Decrypt(context.Request["UserId"]));
				string key;
				if (!string.IsNullOrEmpty(context.Request["type"]) && (key = context.Request["type"]) != null)
				{
					if (<PrivateImplementationDetails>{124AE444-1146-4B00-AC3A-E07DABCFDF45}.$$method0x6000ee0-1 == null)
					{
						<PrivateImplementationDetails>{124AE444-1146-4B00-AC3A-E07DABCFDF45}.$$method0x6000ee0-1 = new Dictionary<string, int>(10)
						{
							{
								"getinfos",
								0
							},
							{
								"detailinfo",
								1
							},
							{
								"getbirthday",
								2
							},
							{
								"GetContacts",
								3
							},
							{
								"GetTeacherContacts",
								4
							},
							{
								"GetDeptList",
								5
							},
							{
								"GetDeptsByDepth",
								6
							},
							{
								"GetAddressInfos",
								7
							},
							{
								"selfinfo",
								8
							},
							{
								"getfixers",
								9
							}
						};
					}
					int num;
					if (<PrivateImplementationDetails>{124AE444-1146-4B00-AC3A-E07DABCFDF45}.$$method0x6000ee0-1.TryGetValue(key, out num))
					{
						switch (num)
						{
						case 0:
							context.Response.Write(this.GetTeacherInfo(context));
							return;
						case 1:
							context.Response.Write(this.GetDetailInfo(context));
							return;
						case 2:
							context.Response.Write(this.GetBirthDay(context));
							return;
						case 3:
							context.Response.Write(this.GetContacts(context));
							return;
						case 4:
							this.GetTeacherContacts(context);
							return;
						case 5:
							this.GetDeptList(context);
							return;
						case 6:
							this.GetDeptsByDepth(context);
							return;
						case 7:
							this.GetTeacherAddressInfo(context);
							return;
						case 8:
							context.Response.Write(this.GetTeacherSelfInfo(context));
							return;
						case 9:
							this.GetFixersInfo(context);
							break;
						default:
							return;
						}
					}
				}
			}
		}

		// Token: 0x06000EED RID: 3821 RVA: 0x0013B6B8 File Offset: 0x001398B8
		private string GetContacts(HttpContext context)
		{
			string text = "ColumnId =" + this.bllMebership.GetModel(this.UserId).ColumnID;
			if (!string.IsNullOrEmpty(context.Request["keyword"]))
			{
				text += string.Format(" and TName like '%{0}%'", context.Request["keyword"].Trim());
			}
			int num = 20;
			int pageIndex = int.Parse(context.Request["page"]);
			int count = GetRecordByPageOrder.GetCount("UserInfos a ", text, null);
			DataTable dataTable = GetRecordByPageOrder.GetList("UserInfos a ", num, pageIndex, "a.TName,a.MobilePhone", text, "a.TName", null).Tables[0];
			foreach (object obj in dataTable.Rows)
			{
				DataRow dataRow = (DataRow)obj;
				dataRow["MobilePhone"] = DESEncrypt.Decrypt((dataRow["MobilePhone"] == DBNull.Value) ? "" : dataRow["MobilePhone"].ToString());
			}
			return JsonConvert.SerializeObject(new GetTeacherInfos.ListInfos
			{
				dt = dataTable,
				totalCount = count,
				totalPages = (int)Math.Ceiling((double)count / (double)num)
			});
		}

		// Token: 0x06000EEE RID: 3822 RVA: 0x0013B830 File Offset: 0x00139A30
		private void GetTeacherContacts(HttpContext context)
		{
			string text = context.Request.Form["methodType"];
			string text2 = DataSecurity.FilteSQLStrAll(context.Request.Form["keyword"]);
			Dictionary<string, List<GetTeacherInfos.AddressInfo>> dictionary = new Dictionary<string, List<GetTeacherInfos.AddressInfo>>();
			int columnID = this.bllMebership.GetModel(this.UserId).ColumnID;
			string strWhere = string.Concat(new string[]
			{
				"ColumnId =",
				columnID.ToString(),
				" and TName like '",
				text2,
				"%'"
			});
			DataSet dataSet = null;
			if (!string.IsNullOrEmpty(text))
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
				if (text.ToLower().Equals("name"))
				{
					dataSet = this.bllUserInfos.GetList(0, strWhere, "TName");
				}
				else if (text.ToLower().Equals("dept"))
				{
					string text3 = context.Request.Form["deptId"];
					if (!string.IsNullOrEmpty(text3))
					{
						if (!string.IsNullOrEmpty(text2))
						{
							dataSet = this.bllTeacherDept.GetUserInfos(columnID, text2);
						}
						else
						{
							dataSet = this.bllTeacherDept.GetUserInfos(columnID, int.Parse(text3));
						}
					}
				}
				if (dataSet != null && dataSet.Tables.Count > 0 && dataSet.Tables[0].Rows.Count > 0)
				{
					foreach (object obj in dataSet.Tables[0].Rows)
					{
						DataRow dataRow = (DataRow)obj;
						string text4 = dataRow["TName"].ToString();
						string text5 = "";
						if (dataRow["MobilePhone"] != DBNull.Value && dataRow["MobilePhone"].ToString() != "")
						{
							text5 = DESEncrypt.Decrypt(dataRow["MobilePhone"].ToString());
						}
						string userId = dataRow["UserId"].ToString();
						if (string.IsNullOrEmpty(text5) && dataRow["Telephone"] != DBNull.Value && dataRow["Telephone"].ToString() != "")
						{
							text5 = DESEncrypt.Decrypt(dataRow["Telephone"].ToString());
						}
						string firstLetter = StringToPinyin.GetFirstLetter(text4);
						if (!string.IsNullOrEmpty(firstLetter) && dictionary.ContainsKey(firstLetter))
						{
							dictionary[firstLetter].Add(new GetTeacherInfos.AddressInfo
							{
								Name = text4,
								Phone = text5,
								UserId = userId
							});
						}
					}
				}
			}
			string s = JsonConvert.SerializeObject(dictionary);
			context.Response.Write(s);
		}

		// Token: 0x06000EEF RID: 3823 RVA: 0x0013BC5C File Offset: 0x00139E5C
		private void GetDeptList(HttpContext context)
		{
			int num = 0;
			int parentId = 0;
			int.TryParse(context.Request.Form["ColumnId"], out num);
			int.TryParse(context.Request.Form["ParentId"], out parentId);
			YunEdu.BLL.JC_Department jc_Department = new YunEdu.BLL.JC_Department();
			DataSet list = jc_Department.GetList((num > 0) ? num : this._adminComoon.modelAreaUser.ColumnID, parentId);
			string s = string.Empty;
			if (list != null && list.Tables.Count > 0 && list.Tables[0].Rows.Count > 0)
			{
				s = Json.DataTableToJSON(list.Tables[0], "dt");
			}
			context.Response.Write(s);
		}

		// Token: 0x06000EF0 RID: 3824 RVA: 0x0013BD24 File Offset: 0x00139F24
		private void GetDeptsByDepth(HttpContext context)
		{
			int num = 0;
			int depth = 0;
			int.TryParse(context.Request.Form["ColumnId"], out num);
			int.TryParse(context.Request.Form["Depth"], out depth);
			YunEdu.BLL.JC_Department jc_Department = new YunEdu.BLL.JC_Department();
			DataSet listByDepth = jc_Department.GetListByDepth((num > 0) ? num : this._adminComoon.modelAreaUser.ColumnID, depth);
			string s = string.Empty;
			if (listByDepth != null && listByDepth.Tables.Count > 0 && listByDepth.Tables[0].Rows.Count > 0)
			{
				s = Json.DataTableToJSON(listByDepth.Tables[0], "dt");
			}
			context.Response.Write(s);
		}

		// Token: 0x06000EF1 RID: 3825 RVA: 0x0013BDEC File Offset: 0x00139FEC
		private string GetBirthDay(HttpContext context)
		{
			if (!string.IsNullOrEmpty(context.Request["month"]))
			{
				DataTable value = this.bllUserInfos.GetBirthDay(context.Request["month"], this._adminComoon.modelAreaUser.ColumnID.ToString()).Tables[0];
				return JsonConvert.SerializeObject(value);
			}
			return "{}";
		}

		// Token: 0x06000EF2 RID: 3826 RVA: 0x0013BE5C File Offset: 0x0013A05C
		private string GetTeacherInfo(HttpContext context)
		{
			string where = this.GetWhere(context);
			int num = 5;
			int pageIndex = int.Parse(context.Request["currentPage"]);
			int count = GetRecordByPageOrder.GetCount("UserInfos a ", where, null);
			DataTable dataTable = GetRecordByPageOrder.GetList("UserInfos a left join BM_Areas b on a.ColumnId=b.ColumnID", num, pageIndex, "a.*,b.AreaName", where, "a.TName", null).Tables[0];
			if (dataTable != null && dataTable.Rows.Count > 0)
			{
				foreach (object obj in dataTable.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					if (dataRow["MobilePhone"] != null && !string.IsNullOrEmpty(dataRow["MobilePhone"].ToString()))
					{
						dataRow["MobilePhone"] = DESEncrypt.Decrypt(dataRow["MobilePhone"].ToString());
					}
				}
			}
			return JsonConvert.SerializeObject(new GetTeacherInfos.ListInfos
			{
				dt = dataTable,
				totalCount = count,
				totalPages = (int)Math.Ceiling((double)count / (double)num)
			});
		}

		// Token: 0x06000EF3 RID: 3827 RVA: 0x0013BF9C File Offset: 0x0013A19C
		private void GetFixersInfo(HttpContext context)
		{
			string text = this.GetWhere(context);
			string roleName = "oaMaintenance";
			YunEdu.BLL.aspnet_Applications aspnet_Applications = new YunEdu.BLL.aspnet_Applications();
			YunEdu.BLL.aspnet_Users aspnet_Users = new YunEdu.BLL.aspnet_Users();
			Guid applicationId = aspnet_Applications.GetApplicationId("OA");
			int columnId = this._adminComoon.modelAreaUser.ColumnID;
			if (!string.IsNullOrEmpty(context.Request["columnpath"]))
			{
				columnId = int.Parse(context.Request["columnpath"].Split(new char[]
				{
					'|'
				}).Last<string>());
			}
			DataSet list = aspnet_Users.GetList(applicationId, columnId, roleName);
			string text2 = "";
			DataTable dataTable = null;
			foreach (object obj in list.Tables[0].Rows)
			{
				DataRow dataRow = (DataRow)obj;
				object obj2 = text2;
				text2 = string.Concat(new object[]
				{
					obj2,
					"'",
					dataRow["UserId"],
					"',"
				});
			}
			if (!string.IsNullOrEmpty(text2))
			{
				text2 = text2.Substring(0, text2.LastIndexOf(','));
				text = text + " and a.UserId in (" + text2 + ")";
				dataTable = this.bllUserInfos.GetListCustom(text).Tables[0];
				if (dataTable != null && dataTable.Rows.Count > 0)
				{
					foreach (object obj3 in dataTable.Rows)
					{
						DataRow dataRow2 = (DataRow)obj3;
						if (dataRow2["MobilePhone"] != null && !string.IsNullOrEmpty(dataRow2["MobilePhone"].ToString()))
						{
							dataRow2["MobilePhone"] = DESEncrypt.Decrypt(dataRow2["MobilePhone"].ToString());
						}
					}
				}
			}
			GetTeacherInfos.ListInfos listInfos = new GetTeacherInfos.ListInfos();
			listInfos.dt = dataTable;
			context.Response.Write(JsonConvert.SerializeObject(listInfos));
		}

		// Token: 0x06000EF4 RID: 3828 RVA: 0x0013C1F0 File Offset: 0x0013A3F0
		private string GetWhere(HttpContext context)
		{
			string text = "1=1 ";
			if (!string.IsNullOrEmpty(context.Request["columnpath"]))
			{
				text += string.Format("and (a.ColumnPath='{0}' or a.ColumnPath like '{0}|%')", context.Request["columnpath"]);
			}
			if (!string.IsNullOrEmpty(context.Request["keyword"]))
			{
				text += string.Format("and (a.TName like '%{0}%' or a.UserNo = '{0}')", context.Request["keyword"]);
			}
			if (!string.IsNullOrEmpty(context.Request["dept"]) && context.Request["dept"].ToString() != "0")
			{
				text += string.Format("and (a.UserNo in (SELECT TeacherNo FROM JC_TeacherDept WHERE DeptID={0} ))", context.Request["dept"]);
			}
			if (!string.IsNullOrEmpty(context.Request["xueke"]))
			{
				text = text + " and a.TeachingSubject='" + context.Request["xueke"] + "'";
			}
			else if (!string.IsNullOrEmpty(context.Request["xueduan"]))
			{
				text = text + " and a.TeachingSubject like '" + context.Request["xueduan"] + "%'";
			}
			return text;
		}

		// Token: 0x06000EF5 RID: 3829 RVA: 0x0013C340 File Offset: 0x0013A540
		private string GetDetailInfo(HttpContext context)
		{
			StringBuilder stringBuilder = new StringBuilder();
			YunEdu.BLL.Site_Dictionary site_Dictionary = new YunEdu.BLL.Site_Dictionary();
			DataTable dict = site_Dictionary.GetList("DictTypeId in (2,4,9)").Tables[0];
			string text = context.Request["id"];
			string[] source = null;
			if (context.Request.Cookies["RoleLevel"] != null)
			{
				source = DESEncrypt.Decrypt(context.Request.Cookies["RoleLevel"].Value).Split(new char[]
				{
					','
				});
			}
			try
			{
				if (string.IsNullOrEmpty(text) && source.Contains(6.ToString()))
				{
					text = DESEncrypt.Decrypt(context.Request.Cookies["UserId"].Value);
				}
				YunEdu.Model.UserInfos_Teacher model = this.bllUserTeacher.GetModel(new Guid(text));
				this.modelUserInfos = this.bllUserInfos.GetModelByUserId(new Guid(text));
				stringBuilder.Append("{");
				if (this.modelUserInfos != null)
				{
					stringBuilder.Append(string.Concat(new string[]
					{
						"\"姓名\":\"",
						this.modelUserInfos.TName,
						"\",\"性别\":\"",
						this.modelUserInfos.Sex,
						"\",\"出生年月\":\"",
						this.modelUserInfos.Birthday,
						"\",\"政治面貌\":\"",
						this.TranslateCode(dict, "2", this.modelUserInfos.PoliticalID),
						"\",\"籍贯\":\"",
						this.modelUserInfos.NativeID,
						"\",\"第一学历\":\"",
						this.TranslateCode(dict, "4", this.modelUserInfos.FirstDegreeID),
						"\",\"（评）教师职称\":\"",
						this.TranslateCode(dict, "9", model.PinJobTtileId),
						"\",\"学校行政职务\":\"",
						this.modelUserInfos.UserTypeName,
						"\",\"当前任教学段\":\"",
						model.CurrentTeachingPeriod,
						"\",\"当前任教学科\":\"",
						this.modelUserInfos.TeachingSubject,
						"\""
					}));
				}
				stringBuilder.Append("}");
			}
			catch (Exception ex)
			{
				return ex.Message;
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06000EF6 RID: 3830 RVA: 0x0013C5D4 File Offset: 0x0013A7D4
		private string GetTeacherSelfInfo(HttpContext context)
		{
			string text = DESEncrypt.Decrypt(context.Request.Cookies["UserId"].Value);
			if (string.IsNullOrEmpty(text))
			{
				return "{}";
			}
			StringBuilder stringBuilder = new StringBuilder();
			YunEdu.BLL.Site_Dictionary site_Dictionary = new YunEdu.BLL.Site_Dictionary();
			DataTable dict = site_Dictionary.GetList("DictTypeId in (2,4,9)").Tables[0];
			string[] source = null;
			if (context.Request.Cookies["RoleLevel"] != null)
			{
				source = DESEncrypt.Decrypt(context.Request.Cookies["RoleLevel"].Value).Split(new char[]
				{
					','
				});
			}
			try
			{
				stringBuilder.Append("{");
				if (source.Contains(6.ToString()))
				{
					YunEdu.Model.UserInfos_Teacher model = this.bllUserTeacher.GetModel(new Guid(text));
					this.modelUserInfos = this.bllUserInfos.GetModelByUserId(new Guid(text));
					if (this.modelUserInfos != null)
					{
						stringBuilder.Append(string.Concat(new string[]
						{
							"\"姓名\":\"",
							this.modelUserInfos.TName,
							"\",\"性别\":\"",
							this.modelUserInfos.Sex,
							"\",\"出生年月\":\"",
							this.modelUserInfos.Birthday,
							"\",\"政治面貌\":\"",
							this.TranslateCode(dict, "2", this.modelUserInfos.PoliticalID),
							"\",\"籍贯\":\"",
							this.modelUserInfos.NativeID,
							"\",\"第一学历\":\"",
							this.TranslateCode(dict, "4", this.modelUserInfos.FirstDegreeID),
							"\",\"（评）教师职称\":\"",
							this.TranslateCode(dict, "9", model.PinJobTtileId),
							"\",\"学校行政职务\":\"",
							this.modelUserInfos.UserTypeName,
							"\",\"当前任教学段\":\"",
							model.CurrentTeachingPeriod,
							"\",\"当前任教学科\":\"",
							this.modelUserInfos.TeachingSubject,
							"\""
						}));
					}
				}
				else
				{
					stringBuilder.Append("\"管理员\":\"" + new YunEdu.BLL.aspnet_Users().GetCName(new Guid(text)) + "\"");
				}
				stringBuilder.Append("}");
			}
			catch (Exception ex)
			{
				return ex.Message;
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06000EF7 RID: 3831 RVA: 0x0013C888 File Offset: 0x0013AA88
		private void GetTeacherAddressInfo(HttpContext context)
		{
			StringBuilder stringBuilder = new StringBuilder();
			StringBuilder stringBuilder2 = new StringBuilder();
			StringBuilder stringBuilder3 = new StringBuilder();
			StringBuilder stringBuilder4 = new StringBuilder();
			string text = context.Request.Form["id"];
			if (!string.IsNullOrEmpty(text))
			{
				YunEdu.Model.UserInfos_Teacher model = this.bllUserTeacher.GetModel(new Guid(text));
				this.modelUserInfos = this.bllUserInfos.GetModelByUserId(new Guid(text));
				DataSet teacherDepts = this.bllTeacherDept.GetTeacherDepts(this.modelUserInfos.UserNo);
				if (teacherDepts != null && teacherDepts.Tables.Count > 0 && teacherDepts.Tables[0].Rows.Count > 0)
				{
					foreach (object obj in teacherDepts.Tables[0].Rows)
					{
						DataRow dataRow = (DataRow)obj;
						stringBuilder2.Append(dataRow["DeptName"].ToString() + ",");
					}
				}
				if (stringBuilder2.Length > 0)
				{
					stringBuilder2.Remove(stringBuilder2.Length - 1, 1);
				}
				YunEdu.BLL.BM_Areas bm_Areas = new YunEdu.BLL.BM_Areas();
				YunEdu.Model.BM_Areas model2 = bm_Areas.GetModel(this.modelUserInfos.ColumnId);
				new YunEdu.BLL.JC_GradeLeader();
				string str = string.IsNullOrEmpty(this.modelUserInfos.MobilePhone) ? "" : DESEncrypt.Decrypt(this.modelUserInfos.MobilePhone);
				string str2 = "";
				try
				{
					str2 = DESEncrypt.Decrypt(this.modelUserInfos.Email);
				}
				catch (Exception)
				{
					str2 = this.modelUserInfos.Email;
				}
				YunEdu.BLL.JC_Subjects jc_Subjects = new YunEdu.BLL.JC_Subjects();
				DataSet teachGrade = jc_Subjects.GetTeachGrade(this.modelUserInfos.ColumnId, this.modelUserInfos.UserNo);
				if (teachGrade != null && teachGrade.Tables.Count > 0 && teachGrade.Tables[0].Rows.Count > 0)
				{
					foreach (object obj2 in teachGrade.Tables[0].Rows)
					{
						DataRow dataRow2 = (DataRow)obj2;
						stringBuilder3.Append(dataRow2["GradeName"].ToString() + ",");
					}
					if (stringBuilder3.Length > 0)
					{
						stringBuilder3.Remove(stringBuilder3.Length - 1, 1);
					}
				}
				DataSet teachClass = jc_Subjects.GetTeachClass(this.modelUserInfos.ColumnId, this.modelUserInfos.UserNo, "");
				if (teachClass != null && teachClass.Tables.Count > 0 && teachClass.Tables[0].Rows.Count > 0)
				{
					foreach (object obj3 in teachClass.Tables[0].Rows)
					{
						DataRow dataRow3 = (DataRow)obj3;
						stringBuilder4.Append(dataRow3["ClassName"].ToString() + ",");
					}
					if (stringBuilder4.Length > 0)
					{
						stringBuilder4.Remove(stringBuilder4.Length - 1, 1);
					}
				}
				stringBuilder.Append("{\"name\":\"" + this.modelUserInfos.TName);
				stringBuilder.Append("\",\"dept\":\"" + stringBuilder2.ToString());
				stringBuilder.Append("\",\"AreaName\":\"" + model2.AreaName);
				stringBuilder.Append("\",\"MobilePhone\":\"" + str);
				stringBuilder.Append("\",\"Email\":\"" + str2);
				stringBuilder.Append("\",\"UserType\":\"" + this.modelUserInfos.UserTypeName);
				stringBuilder.Append("\",\"Period\":\"" + model.CurrentTeachingPeriod);
				stringBuilder.Append("\",\"grade\":\"" + stringBuilder3.ToString());
				stringBuilder.Append("\",\"class\":\"" + stringBuilder4.ToString());
				if (!string.IsNullOrEmpty(this.modelUserInfos.UserPhoto) && File.Exists(context.Server.MapPath("/") + this.modelUserInfos.UserPhoto))
				{
					stringBuilder.Append("\",\"photo\":\"" + this.modelUserInfos.UserPhoto);
				}
				stringBuilder.Append("\",\"Subject\":\"" + this.modelUserInfos.TeachingSubject + "\"}");
			}
			context.Response.Write(stringBuilder.ToString());
		}

		// Token: 0x06000EF8 RID: 3832 RVA: 0x0013CD90 File Offset: 0x0013AF90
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

		// Token: 0x170000A2 RID: 162
		// (get) Token: 0x06000EF9 RID: 3833 RVA: 0x0013CDF7 File Offset: 0x0013AFF7
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x04001F47 RID: 8007
		private YunEdu.BLL.UserInfos bllUserInfos = new YunEdu.BLL.UserInfos();

		// Token: 0x04001F48 RID: 8008
		private YunEdu.Model.UserInfos modelUserInfos = new YunEdu.Model.UserInfos();

		// Token: 0x04001F49 RID: 8009
		private YunEdu.BLL.UserInfos_Teacher bllUserTeacher = new YunEdu.BLL.UserInfos_Teacher();

		// Token: 0x04001F4A RID: 8010
		private YunEdu.BLL.Site_Dictionary bllDictionary = new YunEdu.BLL.Site_Dictionary();

		// Token: 0x04001F4B RID: 8011
		private AdminCommonJC _adminComoon = new AdminCommonJC();

		// Token: 0x04001F4C RID: 8012
		private YunEdu.BLL.aspnet_Membership bllMebership = new YunEdu.BLL.aspnet_Membership();

		// Token: 0x04001F4D RID: 8013
		private YunEdu.BLL.JC_TeacherDept bllTeacherDept = new YunEdu.BLL.JC_TeacherDept();

		// Token: 0x04001F4E RID: 8014
		private Guid UserId = Guid.NewGuid();

		// Token: 0x02000201 RID: 513
		public class AddressInfo
		{
			// Token: 0x170000A3 RID: 163
			// (get) Token: 0x06000EFB RID: 3835 RVA: 0x0013CE67 File Offset: 0x0013B067
			// (set) Token: 0x06000EFC RID: 3836 RVA: 0x0013CE6F File Offset: 0x0013B06F
			public string Name { get; set; }

			// Token: 0x170000A4 RID: 164
			// (get) Token: 0x06000EFD RID: 3837 RVA: 0x0013CE78 File Offset: 0x0013B078
			// (set) Token: 0x06000EFE RID: 3838 RVA: 0x0013CE80 File Offset: 0x0013B080
			public string Phone { get; set; }

			// Token: 0x170000A5 RID: 165
			// (get) Token: 0x06000EFF RID: 3839 RVA: 0x0013CE89 File Offset: 0x0013B089
			// (set) Token: 0x06000F00 RID: 3840 RVA: 0x0013CE91 File Offset: 0x0013B091
			public string UserId { get; set; }
		}

		// Token: 0x02000202 RID: 514
		private class ListInfos
		{
			// Token: 0x04001F52 RID: 8018
			public DataTable dt;

			// Token: 0x04001F53 RID: 8019
			public int totalPages;

			// Token: 0x04001F54 RID: 8020
			public int totalCount;
		}
	}
}
