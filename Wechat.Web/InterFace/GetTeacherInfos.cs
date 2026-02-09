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

namespace Wechat.Web.InterFace
{
	// Token: 0x0200002F RID: 47
	public class GetTeacherInfos : IHttpHandler
	{
		// Token: 0x060000FB RID: 251 RVA: 0x000162FC File Offset: 0x000144FC
		public void ProcessRequest(HttpContext context)
		{
			context.Response.ContentType = "application/json";
			if (context.User.Identity.IsAuthenticated)
			{
				this.UserId = new Guid(this._adminComoon.UserId);
				if (!string.IsNullOrEmpty(context.Request["type"]))
				{
					string text = context.Request["type"];
					switch (text)
					{
					case "getinfos":
						context.Response.Write(this.GetTeacherInfo(context));
						break;
					case "getlist":
						context.Response.Write(this.GetTeacherList(context));
						break;
					case "detailinfo":
						context.Response.Write(this.GetDetailInfo(context));
						break;
					case "getbirthday":
						context.Response.Write(this.GetBirthDay(context));
						break;
					case "GetContacts":
						context.Response.Write(this.GetContacts(context));
						break;
					case "GetTeacherContacts":
						this.GetTeacherContacts(context);
						break;
					case "GetDeptList":
						this.GetDeptList(context);
						break;
					case "GetDeptsByDepth":
						this.GetDeptsByDepth(context);
						break;
					case "GetAddressInfos":
						this.GetTeacherAddressInfo(context);
						break;
					case "selfinfo":
						context.Response.Write(this.GetTeacherSelfInfo(context));
						break;
					case "getfixers":
						this.GetFixersInfo(context);
						break;
					}
				}
			}
		}

		// Token: 0x060000FC RID: 252 RVA: 0x00016528 File Offset: 0x00014728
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
				dataRow["MobilePhone"] = ((dataRow["MobilePhone"] == DBNull.Value) ? "" : DESEncrypt.Decrypt(dataRow["MobilePhone"].ToString()));
			}
			return JsonConvert.SerializeObject(new GetTeacherInfos.ListInfos
			{
				dt = dataTable,
				totalCount = count,
				totalPages = (int)Math.Ceiling((double)count / (double)num)
			});
		}

		// Token: 0x060000FD RID: 253 RVA: 0x000166C0 File Offset: 0x000148C0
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
						string phone = "";
						if (dataRow["MobilePhone"] != DBNull.Value && dataRow["MobilePhone"].ToString() != "")
						{
							phone = DESEncrypt.Decrypt(dataRow["MobilePhone"].ToString());
						}
						string userId = dataRow["UserId"].ToString();
						string firstLetter = StringToPinyin.GetFirstLetter(text4);
						if (!string.IsNullOrEmpty(firstLetter))
						{
							if (dictionary.ContainsKey(firstLetter))
							{
								dictionary[firstLetter].Add(new GetTeacherInfos.AddressInfo
								{
									Name = text4,
									Phone = phone,
									UserId = userId
								});
							}
						}
					}
				}
			}
			string s = JsonConvert.SerializeObject(dictionary);
			context.Response.Write(s);
		}

		// Token: 0x060000FE RID: 254 RVA: 0x00016B04 File Offset: 0x00014D04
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

		// Token: 0x060000FF RID: 255 RVA: 0x00016BDC File Offset: 0x00014DDC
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

		// Token: 0x06000100 RID: 256 RVA: 0x00016CB4 File Offset: 0x00014EB4
		private string GetBirthDay(HttpContext context)
		{
			string result;
			if (!string.IsNullOrEmpty(context.Request["month"]))
			{
				DataTable value = this.bllUserInfos.GetBirthDay(context.Request["month"], this._adminComoon.modelAreaUser.ColumnID.ToString()).Tables[0];
				result = JsonConvert.SerializeObject(value);
			}
			else
			{
				result = "{}";
			}
			return result;
		}

		// Token: 0x06000101 RID: 257 RVA: 0x00016D30 File Offset: 0x00014F30
		private string GetTeacherInfo(HttpContext context)
		{
			string text = this.GetWhere(context);
			if (!string.IsNullOrEmpty(context.Request["StyleID"]))
			{
				if (context.Request["StyleID"].ToString() == "1")
				{
					object obj = text;
					text = string.Concat(new object[]
					{
						obj,
						" and a.UserId in (select UserId from OA_Goods_UserConfig where  Type ='",
						12,
						"')"
					});
				}
				else
				{
					object obj = text;
					text = string.Concat(new object[]
					{
						obj,
						" and a.UserId in (select UserId from OA_Goods_UserConfig where  Type ='",
						22,
						"')"
					});
				}
			}
			int num = 5;
			int pageIndex = int.Parse(context.Request["currentPage"]);
			int count = GetRecordByPageOrder.GetCount("UserInfos a ", text, null);
			DataTable dataTable = GetRecordByPageOrder.GetList("UserInfos a left join BM_Areas b on a.ColumnId=b.ColumnID", num, pageIndex, "a.*,b.AreaName", text, "a.TName", null).Tables[0];
			if (dataTable != null && dataTable.Rows.Count > 0)
			{
				foreach (object obj2 in dataTable.Rows)
				{
					DataRow dataRow = (DataRow)obj2;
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

		// Token: 0x06000102 RID: 258 RVA: 0x00016F58 File Offset: 0x00015158
		private string GetTeacherList(HttpContext context)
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

		// Token: 0x06000103 RID: 259 RVA: 0x000170C8 File Offset: 0x000152C8
		private void GetFixersInfo(HttpContext context)
		{
			string text = this.GetWhere(context);
			YunEdu.BLL.aspnet_Applications aspnet_Applications = new YunEdu.BLL.aspnet_Applications();
			YunEdu.BLL.aspnet_Users aspnet_Users = new YunEdu.BLL.aspnet_Users();
			Guid applicationId = aspnet_Applications.GetApplicationId("OA");
			int num = this._adminComoon.modelAreaUser.ColumnID;
			if (!string.IsNullOrEmpty(context.Request["columnpath"]))
			{
				num = int.Parse(context.Request["columnpath"].Split(new char[]
				{
					'|'
				}).Last<string>());
			}
			DataTable dataTable = null;
			if (!string.IsNullOrEmpty(context.Request["StyleID"]))
			{
				if (context.Request["StyleID"].ToString() == "1")
				{
					object obj = text;
					text = string.Concat(new object[]
					{
						obj,
						" and a.UserId in (select UserId from OA_Goods_UserConfig where  Type ='",
						11,
						"')"
					});
				}
				else
				{
					object obj = text;
					text = string.Concat(new object[]
					{
						obj,
						" and a.UserId in (select UserId from OA_Goods_UserConfig where  Type ='",
						21,
						"')"
					});
				}
			}
			dataTable = this.bllUserInfos.GetListCustom(text).Tables[0];
			if (dataTable != null && dataTable.Rows.Count > 0)
			{
				foreach (object obj2 in dataTable.Rows)
				{
					DataRow dataRow = (DataRow)obj2;
					if (dataRow["MobilePhone"] != null && !string.IsNullOrEmpty(dataRow["MobilePhone"].ToString()))
					{
						dataRow["MobilePhone"] = DESEncrypt.Decrypt(dataRow["MobilePhone"].ToString());
					}
				}
			}
			GetTeacherInfos.ListInfos listInfos = new GetTeacherInfos.ListInfos();
			listInfos.dt = dataTable;
			context.Response.Write(JsonConvert.SerializeObject(listInfos));
		}

		// Token: 0x06000104 RID: 260 RVA: 0x00017328 File Offset: 0x00015528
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
				YunEdu.BLL.JC_Department jc_Department = new YunEdu.BLL.JC_Department();
				YunEdu.Model.JC_Department model = jc_Department.GetModel(int.Parse(context.Request.Form["dept"]));
				text += string.Format("and (a.UserNo in (SELECT TeacherNo FROM JC_TeacherDept WHERE DeptPath+'|' like '" + model.DeptPath + "|%' ))", new object[0]);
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

		// Token: 0x06000105 RID: 261 RVA: 0x000174D0 File Offset: 0x000156D0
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

		// Token: 0x06000106 RID: 262 RVA: 0x0001778C File Offset: 0x0001598C
		private string GetTeacherSelfInfo(HttpContext context)
		{
			string text = DESEncrypt.Decrypt(context.Request.Cookies["UserId"].Value);
			string result;
			if (string.IsNullOrEmpty(text))
			{
				result = "{}";
			}
			else
			{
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
				result = stringBuilder.ToString();
			}
			return result;
		}

		// Token: 0x06000107 RID: 263 RVA: 0x00017A74 File Offset: 0x00015C74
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
				YunEdu.BLL.JC_GradeLeader jc_GradeLeader = new YunEdu.BLL.JC_GradeLeader();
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
						DataRow dataRow2 = (DataRow)obj3;
						stringBuilder4.Append(dataRow2["ClassName"].ToString() + ",");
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
				if (!string.IsNullOrEmpty(this.modelUserInfos.UserPhoto))
				{
					if (File.Exists(context.Server.MapPath("/") + this.modelUserInfos.UserPhoto))
					{
						stringBuilder.Append("\",\"photo\":\"" + this.modelUserInfos.UserPhoto);
					}
				}
				stringBuilder.Append("\",\"Subject\":\"" + this.modelUserInfos.TeachingSubject + "\"}");
			}
			context.Response.Write(stringBuilder.ToString());
		}

		// Token: 0x06000108 RID: 264 RVA: 0x00018004 File Offset: 0x00016204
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

		// Token: 0x1700002B RID: 43
		// (get) Token: 0x06000109 RID: 265 RVA: 0x00018084 File Offset: 0x00016284
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x040000D3 RID: 211
		private YunEdu.BLL.UserInfos bllUserInfos = new YunEdu.BLL.UserInfos();

		// Token: 0x040000D4 RID: 212
		private YunEdu.Model.UserInfos modelUserInfos = new YunEdu.Model.UserInfos();

		// Token: 0x040000D5 RID: 213
		private YunEdu.BLL.UserInfos_Teacher bllUserTeacher = new YunEdu.BLL.UserInfos_Teacher();

		// Token: 0x040000D6 RID: 214
		private YunEdu.BLL.Site_Dictionary bllDictionary = new YunEdu.BLL.Site_Dictionary();

		// Token: 0x040000D7 RID: 215
		private AdminCommonJC _adminComoon = new AdminCommonJC();

		// Token: 0x040000D8 RID: 216
		private YunEdu.BLL.aspnet_Membership bllMebership = new YunEdu.BLL.aspnet_Membership();

		// Token: 0x040000D9 RID: 217
		private YunEdu.BLL.JC_TeacherDept bllTeacherDept = new YunEdu.BLL.JC_TeacherDept();

		// Token: 0x040000DA RID: 218
		private Guid UserId = Guid.NewGuid();

		// Token: 0x02000030 RID: 48
		public class AddressInfo
		{
			// Token: 0x1700002C RID: 44
			// (get) Token: 0x0600010B RID: 267 RVA: 0x00018104 File Offset: 0x00016304
			// (set) Token: 0x0600010C RID: 268 RVA: 0x0001811B File Offset: 0x0001631B
			public string Name { get; set; }

			// Token: 0x1700002D RID: 45
			// (get) Token: 0x0600010D RID: 269 RVA: 0x00018124 File Offset: 0x00016324
			// (set) Token: 0x0600010E RID: 270 RVA: 0x0001813B File Offset: 0x0001633B
			public string Phone { get; set; }

			// Token: 0x1700002E RID: 46
			// (get) Token: 0x0600010F RID: 271 RVA: 0x00018144 File Offset: 0x00016344
			// (set) Token: 0x06000110 RID: 272 RVA: 0x0001815B File Offset: 0x0001635B
			public string UserId { get; set; }
		}

		// Token: 0x02000031 RID: 49
		private class ListInfos
		{
			// Token: 0x040000DE RID: 222
			public DataTable dt;

			// Token: 0x040000DF RID: 223
			public int totalPages;

			// Token: 0x040000E0 RID: 224
			public int totalCount;
		}
	}
}
