using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Web;
using Newtonsoft.Json;
using XSBD.BLL;
using XSBD.Model;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;
using YunEdu.Web.Admin.sms;

namespace XSBD.Web.xsbd.ajax
{
	// Token: 0x02000003 RID: 3
	public class register : IHttpHandler
	{
		// Token: 0x06000006 RID: 6 RVA: 0x00002920 File Offset: 0x00000B20
		public void ProcessRequest(HttpContext context)
		{
			string text = context.Request.QueryString["type"];
			string text2 = text;
			if (text2 != null)
			{
				if (!(text2 == "getinfo"))
				{
					if (!(text2 == "getadmissiontips"))
					{
						if (!(text2 == "getAllStudentInfo"))
						{
							if (!(text2 == "saveinfo"))
							{
								if (text2 == "register")
								{
									this.Confirm(context);
								}
							}
							else
							{
								this.saveinfo(context);
							}
						}
						else
						{
							this.getAllStudentInfo(context);
						}
					}
					else
					{
						this.GetAdmissionTips(context);
					}
				}
				else
				{
					this.GetStudentInfo(context);
				}
			}
		}

		// Token: 0x06000007 RID: 7 RVA: 0x000029C0 File Offset: 0x00000BC0
		private void GetStudentInfo(HttpContext context)
		{
			string text = context.Request.Form["IdCardNo"];
			register.Result result = new register.Result();
			try
			{
				if (!string.IsNullOrEmpty(text))
				{
					this.model_bd_student = this.bll_bd_student.GetModel(text);
					if (this.model_bd_student != null)
					{
						result.Code = "ok";
						result.Data = this.model_bd_student;
					}
					else
					{
						result.Code = "-2";
						result.ErrorMsg = "未获取到信息！";
					}
				}
			}
			catch (Exception ex)
			{
				result.Code = "-1";
				result.ErrorMsg = ex.Message;
			}
			context.Response.Write(JsonConvert.SerializeObject(result));
		}

		// Token: 0x06000008 RID: 8 RVA: 0x00002A94 File Offset: 0x00000C94
		private void GetAdmissionTips(HttpContext context)
		{
			register.Result result = new register.Result();
			try
			{
				Guid id = Guid.Parse(context.Request.Form["studentId"]);
				this.model_bd_student = this.bll_bd_student.GetModel(id);
				if (this.model_bd_student != null)
				{
					XSBD.Model.BD_Registration model = this.bll_bd_registration.GetModel(this.model_bd_student.RegistrationId);
					if (model != null)
					{
						result.Code = "ok";
						result.Data = model.AdmissionTips;
					}
				}
			}
			catch (Exception ex)
			{
				result.Code = "-1";
				result.ErrorMsg = ex.Message;
			}
			context.Response.Write(JsonConvert.SerializeObject(result));
		}

		// Token: 0x06000009 RID: 9 RVA: 0x00002B68 File Offset: 0x00000D68
		private void getAllStudentInfo(HttpContext context)
		{
			register.Info info = new register.Info();
			try
			{
				Guid id;
				if (Guid.TryParse(context.Request.Form["studentId"], out id))
				{
					this.model_bd_student = this.bll_bd_student.GetModel(id);
					if (this.model_bd_student != null)
					{
						XSBD.Model.BD_Registration curRegistration = this.bll_bd_registration.GetCurRegistration(this.model_bd_student.ColumnId.Value);
						if (curRegistration != null)
						{
							List<YunEdu.Model.Site_Dictionary> modelList = new YunEdu.BLL.Site_Dictionary().GetModelList("DictTypeId=40 and DictValue='" + curRegistration.GradeCode + "'");
							if (modelList.Count > 0)
							{
								info.GradeName = modelList[0].DictText;
							}
							info.Stududent = this.model_bd_student;
							info.Registration = curRegistration;
							info.dtNation = new YunEdu.BLL.Site_Dictionary().GetList(string.Format("DictTypeId=29", new object[0]), 0, "DictValue").Tables[0];
							info.dtMianMao = new YunEdu.BLL.Site_Dictionary().GetList(string.Format("DictTypeId=33", new object[0]), 0, "DictValue").Tables[0];
							info.dtParent = new YunEdu.BLL.Site_Dictionary().GetList(string.Format("DictTypeId=26", new object[0]), 0, "DictValue").Tables[0];
							info.dtFamilyInfo = this.bll_bd_Family.GetList(0, "StudentId='" + this.model_bd_student.Id.ToString() + "'", "RelationCode").Tables[0];
							info.dtScore = this.bll_bd_Score.GetList("StudentId='" + this.model_bd_student.Id.ToString() + "'").Tables[0];
							info.dtSize = new XSBD.BLL.BD_SizeDict().GetList(0, "ColumnId=" + this.model_bd_student.ColumnId, "OrderId").Tables[0];
							info.Code = "ok";
							context.Response.Write(JsonConvert.SerializeObject(info));
							return;
						}
					}
				}
			}
			catch (Exception ex)
			{
				info.Code = "-2";
				info.ErrorMsg = ex.ToString();
				context.Response.Write(JsonConvert.SerializeObject(info));
			}
			info.Code = "-1";
			info.ErrorMsg = "参数错误";
			context.Response.Write(JsonConvert.SerializeObject(info));
		}

		// Token: 0x0600000A RID: 10 RVA: 0x00002E58 File Offset: 0x00001058
		private void saveinfo(HttpContext context)
		{
			register.Result result = new register.Result();
			try
			{
				Guid guid;
				if (Guid.TryParse(context.Request.Form["StudentId"], out guid))
				{
					this.model_bd_student = this.bll_bd_student.GetModel(guid);
					if (this.model_bd_student != null)
					{
						ArrayList arrayList = new ArrayList();
						arrayList.Add(string.Format("UPDATE [BD_StudentInfo] set [BirthDay]='{0}',PoliticsCode='{1}',NationCode='{2}',ToSchoolYear='{3}',\r\n                    HomeAddress='{4}',[Phone]='{5}',HeadTeacher='{6}',PersonalDetail='{7}',Specialty='{8}',StuInClassNo='{9}',[Photo]='{10}',SummerSize='{11}',SummerNum='{12}',AutumnSize='{13}',AutumnNum='{14}',IsStay='{15}' where Id='{16}'", new object[]
						{
							Convert.ToDateTime(context.Request.Form["birthday"]),
							DataSecurity.FilteSQLStr(context.Request.Form["MianMao"]),
							DataSecurity.FilteSQLStr(context.Request.Form["Nation"]),
							DateTime.Now,
							DataSecurity.FilteSQLStr(context.Request.Form["FamilyAddr"]),
							DataSecurity.FilteSQLStr(context.Request.Form["FamilyPhone"]),
							DataSecurity.FilteSQLStr(context.Request.Form["ClassLeader"]),
							DataSecurity.FilteSQLStr(context.Request.Form["ZW"]),
							DataSecurity.FilteSQLStr(context.Request.Form["TeChang"]),
							DataSecurity.FilteSQLStr(context.Request.Form["XueHao"]),
							context.Request.Form["Pic"],
							DataSecurity.FilteSQLStr(context.Request.Form["SummerSize"]),
							DataSecurity.FilteSQLStr(context.Request.Form["SummerNum"]),
							DataSecurity.FilteSQLStr(context.Request.Form["AutumnSize"]),
							DataSecurity.FilteSQLStr(context.Request.Form["AutumnNum"]),
							context.Request.Form["IsStay"],
							guid
						}));
						arrayList.Add(string.Format("DELETE FROM [BD_SpecialSize] where [BD_Id]='{0}'", guid));
						string text = context.Request.Form["SpecialSize"];
						Dictionary<string, string> dictionary = new Dictionary<string, string>();
						foreach (string text2 in text.Split(new char[]
						{
							','
						}, StringSplitOptions.RemoveEmptyEntries))
						{
							string[] array2 = text2.Split(new char[]
							{
								':'
							}, StringSplitOptions.RemoveEmptyEntries);
							if (array2.Length == 2)
							{
								dictionary.Add(array2[0], array2[1]);
							}
						}
						if (dictionary.Count > 0 && (context.Request.Form["AutumnSize"] == "特体" || context.Request.Form["SummerSize"] == "特体"))
						{
							arrayList.Add(string.Format("INSERT INTO [BD_SpecialSize]([BD_Id],[YaoWei],[ShenGao])\r\n                                            VALUES ('{0}','{1}','{2}')", guid, this.GetDictValue(dictionary, "YaoWei"), this.GetDictValue(dictionary, "ShenGao")));
						}
						int num = 0;
						string text3 = context.Request.Form["Parent"].ToString();
						if (text3.Length > 0)
						{
							if (this.bll_bd_Family.GetRecordCount(string.Format("[StudentId]='{0}'", guid)) > 0)
							{
								arrayList.Add(string.Format("DELETE FROM [BD_FamilyInfos] where [StudentId]='{0}'", guid));
							}
							foreach (string text4 in text3.Split(new char[]
							{
								';'
							}, StringSplitOptions.RemoveEmptyEntries))
							{
								string[] array3 = text4.Split(new char[]
								{
									','
								}, StringSplitOptions.None);
								if (array3.Length == 5 && array3[0] != "" && array3[1] != "")
								{
									arrayList.Add(string.Format("INSERT INTO BD_FamilyInfos\r\n                                   ([Id],[StudentId],[ColumnId],[ColumnPath],[SchoolYear],[Name],[RelationCode],[WorkUnit],[Duty],[TelPhone])VALUES\r\n                                   ('{0}','{1}',{2},'{3}','{4}','{5}','{6}','{7}','{8}','{9}')", new object[]
									{
										Guid.NewGuid(),
										guid,
										this.model_bd_student.ColumnId,
										this.model_bd_student.ColumnPath,
										this.model_bd_student.SchoolYear,
										DataSecurity.FilteSQLStr(array3[1]),
										DataSecurity.FilteSQLStr(array3[0]),
										DataSecurity.FilteSQLStr(array3[2]),
										DataSecurity.FilteSQLStr(array3[3]),
										DataSecurity.FilteSQLStr(array3[4])
									}));
									num++;
								}
							}
						}
						int num2 = 0;
						string text5 = context.Request.Form["Score"].ToString();
						decimal num3 = 0m;
						if (text5.Length > 0)
						{
							if (this.bll_bd_Score.GetRecordCount(string.Format("[StudentId]='{0}'", guid)) > 0)
							{
								arrayList.Add(string.Format("DELETE FROM [BD_StudentScore] where [StudentId]='{0}'", guid));
							}
							foreach (string text6 in text5.Split(new char[]
							{
								','
							}, StringSplitOptions.RemoveEmptyEntries))
							{
								string[] array3 = text6.Split(new char[]
								{
									':'
								}, StringSplitOptions.None);
								if (array3.Length == 2 && array3[0] != "" && decimal.TryParse(array3[1], out num3))
								{
									arrayList.Add(string.Format("INSERT INTO [BD_StudentScore]\r\n                                ([Id],[StudentId],[ColumnId],[ColumnPath],[SchoolYear],[SubjectCode],[Score])VALUES\r\n                                ('{0}','{1}',{2},'{3}','{4}','{5}',{6})", new object[]
									{
										Guid.NewGuid(),
										guid,
										this.model_bd_student.ColumnId,
										this.model_bd_student.ColumnPath,
										this.model_bd_student.SchoolYear,
										array3[0],
										num3
									}));
									num2++;
								}
							}
						}
						if (num < 1 || num2 < 5)
						{
							result.Code = "-2";
							result.ErrorMsg = "填写出错";
							context.Response.Write(JsonConvert.SerializeObject(result));
							return;
						}
						if (this.bll_bd_student.SaveAllInfo(arrayList))
						{
							result.Code = "ok";
							context.Response.Write(JsonConvert.SerializeObject(result));
							return;
						}
						result.Code = "-3";
						result.ErrorMsg = "未知错误";
						context.Response.Write(JsonConvert.SerializeObject(result));
						return;
					}
				}
			}
			catch (Exception ex)
			{
				result.Code = "-1";
				result.ErrorMsg = "意外出错:" + ex.ToString();
				context.Response.Write(JsonConvert.SerializeObject(result));
				return;
			}
			result.Code = "-4";
			result.ErrorMsg = "参数错误!";
			context.Response.Write(JsonConvert.SerializeObject(result));
		}

		// Token: 0x0600000B RID: 11 RVA: 0x00003670 File Offset: 0x00001870
		private string GetDictValue(Dictionary<string, string> dic, string Key)
		{
			string result;
			if (dic.ContainsKey(Key))
			{
				result = dic[Key];
			}
			else
			{
				result = "";
			}
			return result;
		}

		// Token: 0x0600000C RID: 12 RVA: 0x000036A0 File Offset: 0x000018A0
		private void Confirm(HttpContext context)
		{
			register.Result result = new register.Result();
			try
			{
				Guid id;
				if (Guid.TryParse(context.Request.Form["StudentId"], out id))
				{
					this.model_bd_student = this.bll_bd_student.GetModel(id);
					if (this.model_bd_student != null)
					{
						XSBD.Model.BD_Registration curRegistration = this.bll_bd_registration.GetCurRegistration(this.model_bd_student.ColumnId.Value);
						if (curRegistration != null)
						{
							if (new XSBD.BLL.BD_Config().GetRecordCount("IsSmsEnable=1 AND ColumnId=" + curRegistration.ColumnId) > 0)
							{
								YunEdu.Model.BM_Areas model = new YunEdu.BLL.BM_Areas().GetModel(this.model_bd_student.ColumnId.Value);
								DataTable dataTable = new DataTable();
								dataTable.Columns.Add("ColumnId", typeof(int));
								dataTable.Columns.Add("ColumnPath", typeof(string));
								dataTable.Columns.Add("SendUserId", typeof(Guid));
								dataTable.Columns.Add("SendUserName", typeof(string));
								dataTable.Columns.Add("IsGroupSend", typeof(bool));
								dataTable.Columns.Add("Description", typeof(string));
								dataTable.Columns.Add("Module", typeof(string));
								dataTable.Columns.Add("ReceiveUserId", typeof(Guid));
								dataTable.Columns.Add("ReceiverName", typeof(string));
								dataTable.Columns.Add("Phone", typeof(string));
								dataTable.Columns.Add("SendContent", typeof(string));
								DataRow dataRow = dataTable.NewRow();
								dataRow["ColumnId"] = this.model_bd_student.ColumnId;
								dataRow["ColumnPath"] = this.model_bd_student.ColumnPath;
								dataRow["SendUserId"] = model.UserId;
								dataRow["SendUserName"] = model.AreaName;
								dataRow["IsGroupSend"] = false;
								dataRow["Description"] = "报到成功短信";
								dataRow["Module"] = CodeTable.PaymentModule.SuccessRegistration;
								dataRow["ReceiveUserId"] = this.model_bd_student.Id;
								dataRow["ReceiverName"] = this.model_bd_student.StudentName;
								dataRow["Phone"] = this.model_bd_student.TelPhone;
								dataRow["SendContent"] = curRegistration.RegisteredSms;
								dataTable.Rows.Add(dataRow);
								if (sms_send.SendMessageNoValidate(model, dataTable))
								{
									this.model_bd_student.RegisteredTime = new DateTime?(DateTime.Now);
									this.model_bd_student.SendSuccessTime = new DateTime?(DateTime.Now);
									this.model_bd_student.IsRegistered = true;
									this.model_bd_student.IsSendSuccessInfo = true;
									this.bll_bd_student.Update(this.model_bd_student);
									result.Code = "ok";
									result.ErrorMsg = "报到成功!";
									context.Response.Write(JsonConvert.SerializeObject(result));
								}
								else
								{
									this.model_bd_student.RegisteredTime = new DateTime?(DateTime.Now);
									this.model_bd_student.IsRegistered = true;
									this.model_bd_student.IsSendSuccessInfo = false;
									this.bll_bd_student.Update(this.model_bd_student);
									result.Code = "-1";
									result.ErrorMsg = "报到成功!";
									context.Response.Write(JsonConvert.SerializeObject(result));
								}
							}
							else
							{
								this.model_bd_student.RegisteredTime = new DateTime?(DateTime.Now);
								this.model_bd_student.IsRegistered = true;
								this.model_bd_student.IsSendSuccessInfo = false;
								this.bll_bd_student.Update(this.model_bd_student);
								result.Code = "ok";
								result.ErrorMsg = "报到成功!";
								context.Response.Write(JsonConvert.SerializeObject(result));
							}
						}
					}
				}
			}
			catch (Exception)
			{
			}
		}

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x0600000D RID: 13 RVA: 0x00003B70 File Offset: 0x00001D70
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x04000003 RID: 3
		private XSBD.BLL.BD_StudentInfo bll_bd_student = new XSBD.BLL.BD_StudentInfo();

		// Token: 0x04000004 RID: 4
		private XSBD.BLL.BD_Registration bll_bd_registration = new XSBD.BLL.BD_Registration();

		// Token: 0x04000005 RID: 5
		private XSBD.Model.BD_StudentInfo model_bd_student = new XSBD.Model.BD_StudentInfo();

		// Token: 0x04000006 RID: 6
		private XSBD.BLL.BD_FamilyInfos bll_bd_Family = new XSBD.BLL.BD_FamilyInfos();

		// Token: 0x04000007 RID: 7
		private XSBD.BLL.BD_StudentScore bll_bd_Score = new XSBD.BLL.BD_StudentScore();

		// Token: 0x02000004 RID: 4
		private class Result
		{
			// Token: 0x17000003 RID: 3
			// (get) Token: 0x0600000F RID: 15 RVA: 0x00003BC4 File Offset: 0x00001DC4
			// (set) Token: 0x06000010 RID: 16 RVA: 0x00003BDB File Offset: 0x00001DDB
			public string Code { get; set; }

			// Token: 0x17000004 RID: 4
			// (get) Token: 0x06000011 RID: 17 RVA: 0x00003BE4 File Offset: 0x00001DE4
			// (set) Token: 0x06000012 RID: 18 RVA: 0x00003BFB File Offset: 0x00001DFB
			public string ErrorMsg { get; set; }

			// Token: 0x17000005 RID: 5
			// (get) Token: 0x06000013 RID: 19 RVA: 0x00003C04 File Offset: 0x00001E04
			// (set) Token: 0x06000014 RID: 20 RVA: 0x00003C1B File Offset: 0x00001E1B
			public object Data { get; set; }
		}

		// Token: 0x02000005 RID: 5
		private class Info
		{
			// Token: 0x17000006 RID: 6
			// (get) Token: 0x06000016 RID: 22 RVA: 0x00003C2C File Offset: 0x00001E2C
			// (set) Token: 0x06000017 RID: 23 RVA: 0x00003C43 File Offset: 0x00001E43
			public XSBD.Model.BD_StudentInfo Stududent { get; set; }

			// Token: 0x17000007 RID: 7
			// (get) Token: 0x06000018 RID: 24 RVA: 0x00003C4C File Offset: 0x00001E4C
			// (set) Token: 0x06000019 RID: 25 RVA: 0x00003C63 File Offset: 0x00001E63
			public XSBD.Model.BD_Registration Registration { get; set; }

			// Token: 0x17000008 RID: 8
			// (get) Token: 0x0600001A RID: 26 RVA: 0x00003C6C File Offset: 0x00001E6C
			// (set) Token: 0x0600001B RID: 27 RVA: 0x00003C83 File Offset: 0x00001E83
			public DataTable dtNation { get; set; }

			// Token: 0x17000009 RID: 9
			// (get) Token: 0x0600001C RID: 28 RVA: 0x00003C8C File Offset: 0x00001E8C
			// (set) Token: 0x0600001D RID: 29 RVA: 0x00003CA3 File Offset: 0x00001EA3
			public DataTable dtMianMao { get; set; }

			// Token: 0x1700000A RID: 10
			// (get) Token: 0x0600001E RID: 30 RVA: 0x00003CAC File Offset: 0x00001EAC
			// (set) Token: 0x0600001F RID: 31 RVA: 0x00003CC3 File Offset: 0x00001EC3
			public DataTable dtSize { get; set; }

			// Token: 0x1700000B RID: 11
			// (get) Token: 0x06000020 RID: 32 RVA: 0x00003CCC File Offset: 0x00001ECC
			// (set) Token: 0x06000021 RID: 33 RVA: 0x00003CE3 File Offset: 0x00001EE3
			public DataTable dtParent { get; set; }

			// Token: 0x1700000C RID: 12
			// (get) Token: 0x06000022 RID: 34 RVA: 0x00003CEC File Offset: 0x00001EEC
			// (set) Token: 0x06000023 RID: 35 RVA: 0x00003D03 File Offset: 0x00001F03
			public DataTable dtFamilyInfo { get; set; }

			// Token: 0x1700000D RID: 13
			// (get) Token: 0x06000024 RID: 36 RVA: 0x00003D0C File Offset: 0x00001F0C
			// (set) Token: 0x06000025 RID: 37 RVA: 0x00003D23 File Offset: 0x00001F23
			public DataTable dtScore { get; set; }

			// Token: 0x1700000E RID: 14
			// (get) Token: 0x06000026 RID: 38 RVA: 0x00003D2C File Offset: 0x00001F2C
			// (set) Token: 0x06000027 RID: 39 RVA: 0x00003D43 File Offset: 0x00001F43
			public string GradeName { get; set; }

			// Token: 0x1700000F RID: 15
			// (get) Token: 0x06000028 RID: 40 RVA: 0x00003D4C File Offset: 0x00001F4C
			// (set) Token: 0x06000029 RID: 41 RVA: 0x00003D63 File Offset: 0x00001F63
			public string Code { get; set; }

			// Token: 0x17000010 RID: 16
			// (get) Token: 0x0600002A RID: 42 RVA: 0x00003D6C File Offset: 0x00001F6C
			// (set) Token: 0x0600002B RID: 43 RVA: 0x00003D83 File Offset: 0x00001F83
			public string ErrorMsg { get; set; }
		}
	}
}
