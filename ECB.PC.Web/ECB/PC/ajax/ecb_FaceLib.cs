using System;
using System.Data;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Web;
using ECB.PC.BLL;
using ECB.PC.Model;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace ECB.PC.Web.ECB.PC.ajax
{
	// Token: 0x020000A2 RID: 162
	public class ecb_FaceLib : IHttpHandler
	{
		// Token: 0x06000449 RID: 1097 RVA: 0x0005C4CC File Offset: 0x0005A6CC
		public void ProcessRequest(HttpContext context)
		{
			string text = context.Request["type"];
			string a = text;
			if (!(a == "GetFaceList"))
			{
				if (!(a == "GetDeviceFaceList"))
				{
					if (!(a == "GetFaceCount"))
					{
						if (a == "UpdateFaceLib")
						{
							this.UpdateFaceLib(context);
						}
					}
					else
					{
						this.GetFaceCount(context);
					}
				}
				else
				{
					this.GetDeviceFaceList(context);
				}
			}
			else
			{
				this.GetFaceList(context);
			}
		}

		// Token: 0x0600044A RID: 1098 RVA: 0x0005C550 File Offset: 0x0005A750
		private void GetFaceList(HttpContext context)
		{
			int num = 10;
			int value = 1;
			string text = context.Request.QueryString["pageSize"];
			string text2 = context.Request.QueryString["pageCurr"];
			bool flag = !string.IsNullOrEmpty(text) && text != "0";
			if (flag)
			{
				int.TryParse(text, out num);
			}
			bool flag2 = !string.IsNullOrEmpty(text2) && text2 != "0";
			if (flag2)
			{
				int.TryParse(text2, out value);
			}
			string text3 = context.Request.QueryString["classId"];
			string text4 = context.Request.QueryString["deptId"];
			string text5 = context.Request.QueryString["txtSearch"];
			string text6 = context.Request.QueryString["role"];
			string text7 = context.Request.QueryString["uploadStatus"];
			string tabName = "";
			string fileName = "";
			string text8 = "1=1";
			StringBuilder stringBuilder = new StringBuilder();
			bool flag3 = !string.IsNullOrEmpty(text6) && text6 != "-1";
			if (flag3)
			{
				string str = "";
				bool flag4 = text6 == "0";
				if (flag4)
				{
					tabName = " UserInfos a left join aspnet_Membership t on a.UserID=t.UserId LEFT JOIN  face_lib b on a.UserId=b.UserId";
					fileName = "t.UserID,t.ColumnID,t.CName,t.IDCardNo,case when b.status is null then '未上传'  else '已上传' end faceStatus,b.PicPath,b.LastEditDate";
					bool flag5 = !string.IsNullOrEmpty(text4) && text4 != "-1";
					if (flag5)
					{
						text8 = string.Concat(new string[]
						{
							text8,
							" and t.UserName in (select TeacherNo from  JC_TeacherDept   where DeptId='",
							text4,
							"' and SchoolColumnID='",
							this._ac.modelAreaUser.ColumnID.ToString(),
							"') "
						});
					}
					str = "教师";
				}
				else
				{
					bool flag6 = text6 == "1";
					if (flag6)
					{
						tabName = " JC_StudentInfos a left join aspnet_Membership t on a.Id=t.UserId LEFT JOIN  face_lib b on a.Id=b.UserId left join JC_GradeInfos g on a.GradeID=g.ID left join JC_ClassInfos c on a.ClassID=c.ID";
						fileName = "t.UserID,t.ColumnID,t.CName,t.IDCardNo,case when b.status is null then '未上传'  else '已上传' end faceStatus,b.PicPath,b.LastEditDate,GradeName,ClassName";
						bool flag7 = !string.IsNullOrEmpty(text3);
						if (flag7)
						{
							text8 = text8 + " AND a.ClassID='" + text3 + "'";
						}
						str = "学生";
					}
				}
				bool flag8 = !string.IsNullOrEmpty(text5);
				if (flag8)
				{
					text8 += string.Format(" and (t.IDCardNo like '%{0}%' or t.CName like '%{0}%')", DataSecurity.FilteSQLStrAll(text5));
				}
				bool flag9 = !string.IsNullOrEmpty(text7);
				if (flag9)
				{
					bool flag10 = text7 == "-1";
					if (flag10)
					{
						text8 += " and b.status is null";
					}
					else
					{
						text8 += " and b.status is not null";
					}
				}
				DataTable dataTable = new ECB.PC.BLL.ecb_config().GetListByPage(fileName, tabName, "t.ColumnPath+'|' LIKE '" + this._ac.modelAreaUser.ColumnPath + "|%' AND " + text8, "b.LastEditDate desc,t.CName", Convert.ToInt32(Convert.ToInt32(value) - 1) * num + 1, Convert.ToInt32(Convert.ToInt32(value)) * num).Tables[0];
				bool flag11 = dataTable.Rows.Count > 0;
				if (flag11)
				{
					int num2 = 1;
					foreach (object obj in dataTable.Rows)
					{
						DataRow dataRow = (DataRow)obj;
						string text9 = dataRow["PicPath"].ToString();
						string str2 = "";
						YunEdu.Model.UserInfos modelByUserId = new YunEdu.BLL.UserInfos().GetModelByUserId(new Guid(dataRow["UserID"].ToString()));
						bool flag12 = modelByUserId != null;
						if (flag12)
						{
							str2 = modelByUserId.Sex;
						}
						string str3 = "";
						YunEdu.Model.BM_Areas model = new YunEdu.BLL.BM_Areas().GetModel(Convert.ToInt32(dataRow["ColumnID"].ToString()));
						bool flag13 = model != null;
						if (flag13)
						{
							str3 = model.AreaName;
						}
						stringBuilder.Append("<tr role='row'>");
						StringBuilder stringBuilder2 = stringBuilder;
						string[] array = new string[7];
						array[0] = "<td class='td1'><input type='checkbox' name='chkItem1' value='";
						array[1] = dataRow["UserId"].ToString().ToLower();
						array[2] = "' cname='";
						int num3 = 3;
						object obj2 = dataRow["CName"];
						array[num3] = ((obj2 != null) ? obj2.ToString() : null);
						array[4] = "'  imgUrl='";
						array[5] = text9;
						array[6] = "'></td>";
						stringBuilder2.Append(string.Concat(array));
						stringBuilder.Append("<td class='td1'><span>" + num2.ToString() + "</span></td>");
						stringBuilder.Append("<td class='td1'><span>" + str + "</span></td>");
						StringBuilder stringBuilder3 = stringBuilder;
						string str4 = "<td><span>";
						object obj3 = dataRow["IDCardNo"];
						stringBuilder3.Append(str4 + ((obj3 != null) ? obj3.ToString() : null) + "</span></td>");
						StringBuilder stringBuilder4 = stringBuilder;
						string str5 = "<td><span>";
						object obj4 = dataRow["CName"];
						stringBuilder4.Append(str5 + ((obj4 != null) ? obj4.ToString() : null) + "</span></td>");
						stringBuilder.Append("<td class='td1'><span>" + str2 + "</span></td>");
						stringBuilder.Append("<td><span>" + str3 + "</span></td>");
						bool flag14 = text6 == "1";
						if (flag14)
						{
							StringBuilder stringBuilder5 = stringBuilder;
							string str6 = "<td><span>";
							object obj5 = dataRow["GradeName"];
							stringBuilder5.Append(str6 + ((obj5 != null) ? obj5.ToString() : null) + "</span></td>");
							StringBuilder stringBuilder6 = stringBuilder;
							string str7 = "<td><span>";
							object obj6 = dataRow["ClassName"];
							stringBuilder6.Append(str7 + ((obj6 != null) ? obj6.ToString() : null) + "</span></td>");
						}
						stringBuilder.Append("<td class='td1' style='width:10%'><span>" + dataRow["faceStatus"].ToString() + "</span></td>");
						StringBuilder stringBuilder7 = stringBuilder;
						string[] array2 = new string[7];
						array2[0] = "<td style='text-align: center;'><span class='link' onclick=\"SaveImg('";
						array2[1] = dataRow["UserId"].ToString().ToLower();
						array2[2] = "')\">更新人脸库</span><span class='link' onclick=\"ShowImg('";
						array2[3] = text9;
						array2[4] = "','";
						int num4 = 5;
						object obj7 = dataRow["CName"];
						array2[num4] = ((obj7 != null) ? obj7.ToString() : null);
						array2[6] = "')\">查看人脸图片</span></td>";
						stringBuilder7.Append(string.Concat(array2));
						stringBuilder.Append("</tr>");
						num2++;
					}
				}
				else
				{
					bool flag15 = text6 == "1";
					if (flag15)
					{
						stringBuilder.Append("<tr role='row'><td  colspan=\"11\">未获取到相关信息</td></tr>");
					}
					else
					{
						stringBuilder.Append("<tr role='row'><td  colspan=\"9\">未获取到相关信息</td></tr>");
					}
				}
			}
			bool flag16 = context.Request.QueryString["isDel"] == "1";
			if (flag16)
			{
				try
				{
					string path = HttpContext.Current.Server.MapPath(string.Format("/userfiles/{0}/{1}/temporary/", CodeTable.FileType.images, "BP_" + this._ac.modelAreaUser.ColumnID.ToString()));
					bool flag17 = Directory.Exists(path);
					if (flag17)
					{
						DirectoryInfo directoryInfo = new DirectoryInfo(path);
						directoryInfo.Attributes = (FileAttributes)0;
						File.SetAttributes(path, FileAttributes.Normal);
						foreach (string text10 in Directory.GetFileSystemEntries(path))
						{
							bool flag18 = File.Exists(text10);
							if (flag18)
							{
								File.Delete(text10);
								Console.WriteLine(text10);
							}
						}
					}
				}
				catch (Exception ex)
				{
					Console.WriteLine(ex.Message.ToString());
				}
			}
			context.Response.Write(stringBuilder.ToString());
		}

		// Token: 0x0600044B RID: 1099 RVA: 0x0005CD1C File Offset: 0x0005AF1C
		private void GetDeviceFaceList(HttpContext context)
		{
			int num = 10;
			int value = 1;
			string text = context.Request.QueryString["pageSize"];
			string text2 = context.Request.QueryString["pageCurr"];
			bool flag = !string.IsNullOrEmpty(text) && text != "0";
			if (flag)
			{
				int.TryParse(text, out num);
			}
			bool flag2 = !string.IsNullOrEmpty(text2) && text2 != "0";
			if (flag2)
			{
				int.TryParse(text2, out value);
			}
			string str = DataSecurity.FilteSQLStrAll(context.Request.QueryString["deviceId"]);
			string text3 = context.Request.QueryString["classId"];
			string text4 = context.Request.QueryString["deptId"];
			string text5 = context.Request.QueryString["txtSearch"];
			string text6 = context.Request.QueryString["role"];
			string text7 = context.Request.QueryString["uploadStatus"];
			string tabName = "";
			string fileName = "";
			string text8 = "1=1";
			StringBuilder stringBuilder = new StringBuilder();
			bool flag3 = !string.IsNullOrEmpty(text6) && text6 != "-1";
			if (flag3)
			{
				string str2 = "";
				bool flag4 = text6 == "0";
				if (flag4)
				{
					tabName = " UserInfos a left join aspnet_Membership t on a.UserID=t.UserId LEFT JOIN  face_lib b on a.UserId=b.UserId";
					fileName = "t.UserID,t.ColumnID,t.CName,t.IDCardNo,case when b.status is null then '未上传'  else '已上传' end faceStatus,b.PicPath,b.LastEditDate,case when exists (select * from (select top 1 * from tbl_fkcmd_trans where [user_id]=t.AutoId and device_id='" + str + "' order by time_stamp desc) cmd where cmd.cmd_code='SET_USER_INFO' and cmd.return_code='OK') then '已下发' else '未下发' end IssuedStatus";
					bool flag5 = !string.IsNullOrEmpty(text4) && text4 != "-1";
					if (flag5)
					{
						text8 = string.Concat(new string[]
						{
							text8,
							" and t.UserName in (select TeacherNo from  JC_TeacherDept   where DeptId='",
							text4,
							"' and SchoolColumnID='",
							this._ac.modelAreaUser.ColumnID.ToString(),
							"') "
						});
					}
					str2 = "教师";
				}
				else
				{
					bool flag6 = text6 == "1";
					if (flag6)
					{
						tabName = " JC_StudentInfos a left join aspnet_Membership t on a.Id=t.UserId LEFT JOIN  face_lib b on a.Id=b.UserId left join JC_GradeInfos g on a.GradeID=g.ID left join JC_ClassInfos c on a.ClassID=c.ID";
						fileName = "t.UserID,t.ColumnID,t.CName,t.IDCardNo,case when b.status is null then '未上传'  else '已上传' end faceStatus,b.PicPath,b.LastEditDate,GradeName,ClassName,case when exists (select * from (select top 1 * from tbl_fkcmd_trans where [user_id]=t.AutoId and device_id='" + str + "' order by time_stamp desc) cmd where cmd.cmd_code='SET_USER_INFO' and cmd.return_code='OK') then '已下发' else '未下发' end IssuedStatus";
						bool flag7 = !string.IsNullOrEmpty(text3);
						if (flag7)
						{
							text8 = text8 + " AND a.ClassID='" + text3 + "'";
						}
						str2 = "学生";
					}
				}
				bool flag8 = !string.IsNullOrEmpty(text5);
				if (flag8)
				{
					text8 += string.Format(" and (t.IDCardNo like '%{0}%' or t.CName like '%{0}%')", DataSecurity.FilteSQLStrAll(text5));
				}
				bool flag9 = !string.IsNullOrEmpty(text7);
				if (flag9)
				{
					bool flag10 = text7 == "-1";
					if (flag10)
					{
						text8 += " and b.status is null";
					}
					else
					{
						text8 += " and b.status is not null";
					}
				}
				DataTable dataTable = new ECB.PC.BLL.ecb_config().GetListByPage(fileName, tabName, "t.ColumnPath+'|' LIKE '" + this._ac.modelAreaUser.ColumnPath + "|%' AND " + text8, "b.LastEditDate desc,t.CName", Convert.ToInt32(Convert.ToInt32(value) - 1) * num + 1, Convert.ToInt32(Convert.ToInt32(value)) * num).Tables[0];
				bool flag11 = dataTable.Rows.Count > 0;
				if (flag11)
				{
					int num2 = 1;
					foreach (object obj in dataTable.Rows)
					{
						DataRow dataRow = (DataRow)obj;
						string text9 = dataRow["PicPath"].ToString();
						string str3 = "";
						YunEdu.Model.UserInfos modelByUserId = new YunEdu.BLL.UserInfos().GetModelByUserId(new Guid(dataRow["UserID"].ToString()));
						bool flag12 = modelByUserId != null;
						if (flag12)
						{
							str3 = modelByUserId.Sex;
						}
						string str4 = "";
						YunEdu.Model.BM_Areas model = new YunEdu.BLL.BM_Areas().GetModel(Convert.ToInt32(dataRow["ColumnID"].ToString()));
						bool flag13 = model != null;
						if (flag13)
						{
							str4 = model.AreaName;
						}
						stringBuilder.Append("<tr role='row'>");
						StringBuilder stringBuilder2 = stringBuilder;
						string[] array = new string[7];
						array[0] = "<td class='td1'><input type='checkbox' name='chkItem1' value='";
						array[1] = dataRow["UserId"].ToString().ToLower();
						array[2] = "' cname='";
						int num3 = 3;
						object obj2 = dataRow["CName"];
						array[num3] = ((obj2 != null) ? obj2.ToString() : null);
						array[4] = "'  imgUrl='";
						array[5] = text9;
						array[6] = "'></td>";
						stringBuilder2.Append(string.Concat(array));
						stringBuilder.Append("<td class='td1'><span>" + num2.ToString() + "</span></td>");
						stringBuilder.Append("<td class='td1'><span>" + str2 + "</span></td>");
						StringBuilder stringBuilder3 = stringBuilder;
						string str5 = "<td><span>";
						object obj3 = dataRow["IDCardNo"];
						stringBuilder3.Append(str5 + ((obj3 != null) ? obj3.ToString() : null) + "</span></td>");
						StringBuilder stringBuilder4 = stringBuilder;
						string str6 = "<td><span>";
						object obj4 = dataRow["CName"];
						stringBuilder4.Append(str6 + ((obj4 != null) ? obj4.ToString() : null) + "</span></td>");
						stringBuilder.Append("<td class='td1'><span>" + str3 + "</span></td>");
						stringBuilder.Append("<td><span>" + str4 + "</span></td>");
						bool flag14 = text6 == "1";
						if (flag14)
						{
							StringBuilder stringBuilder5 = stringBuilder;
							string str7 = "<td><span>";
							object obj5 = dataRow["GradeName"];
							stringBuilder5.Append(str7 + ((obj5 != null) ? obj5.ToString() : null) + "</span></td>");
							StringBuilder stringBuilder6 = stringBuilder;
							string str8 = "<td><span>";
							object obj6 = dataRow["ClassName"];
							stringBuilder6.Append(str8 + ((obj6 != null) ? obj6.ToString() : null) + "</span></td>");
						}
						stringBuilder.Append("<td class='td1' style='width:10%'><span>" + dataRow["faceStatus"].ToString() + "</span></td>");
						stringBuilder.Append("<td class='td1' style='width:10%'><span>" + dataRow["IssuedStatus"].ToString() + "</span></td>");
						StringBuilder stringBuilder7 = stringBuilder;
						string[] array2 = new string[7];
						array2[0] = "<td style='text-align: center;'><span class='link' onclick=\"SaveImg('";
						array2[1] = dataRow["UserId"].ToString().ToLower();
						array2[2] = "')\">更新人脸库</span><span class='link' onclick=\"ShowImg('";
						array2[3] = text9;
						array2[4] = "','";
						int num4 = 5;
						object obj7 = dataRow["CName"];
						array2[num4] = ((obj7 != null) ? obj7.ToString() : null);
						array2[6] = "')\">查看人脸图片</span></td>";
						stringBuilder7.Append(string.Concat(array2));
						stringBuilder.Append("</tr>");
						num2++;
					}
				}
				else
				{
					bool flag15 = text6 == "1";
					if (flag15)
					{
						stringBuilder.Append("<tr role='row'><td  colspan=\"11\">未获取到相关信息</td></tr>");
					}
					else
					{
						stringBuilder.Append("<tr role='row'><td  colspan=\"9\">未获取到相关信息</td></tr>");
					}
				}
			}
			bool flag16 = context.Request.QueryString["isDel"] == "1";
			if (flag16)
			{
				try
				{
					string path = HttpContext.Current.Server.MapPath(string.Format("/userfiles/{0}/{1}/temporary/", CodeTable.FileType.images, "BP_" + this._ac.modelAreaUser.ColumnID.ToString()));
					bool flag17 = Directory.Exists(path);
					if (flag17)
					{
						DirectoryInfo directoryInfo = new DirectoryInfo(path);
						directoryInfo.Attributes = (FileAttributes)0;
						File.SetAttributes(path, FileAttributes.Normal);
						foreach (string text10 in Directory.GetFileSystemEntries(path))
						{
							bool flag18 = File.Exists(text10);
							if (flag18)
							{
								File.Delete(text10);
								Console.WriteLine(text10);
							}
						}
					}
				}
				catch (Exception ex)
				{
					Console.WriteLine(ex.Message.ToString());
				}
			}
			context.Response.Write(stringBuilder.ToString());
		}

		// Token: 0x0600044C RID: 1100 RVA: 0x0005D544 File Offset: 0x0005B744
		private void GetFaceCount(HttpContext context)
		{
			string text = context.Request.QueryString["classId"];
			string text2 = context.Request.QueryString["deptId"];
			string text3 = context.Request.QueryString["txtSearch"];
			string a = context.Request.QueryString["role"];
			string text4 = context.Request.QueryString["userIds"];
			string text5 = context.Request.QueryString["uploadStatus"];
			string text6 = "1=1";
			string tabName = "";
			bool flag = a == "0";
			if (flag)
			{
				tabName = " UserInfos a left join aspnet_Membership t on a.UserID=t.UserId LEFT JOIN  face_lib b on a.UserId=b.UserId";
				bool flag2 = !string.IsNullOrEmpty(text2) && text2 != "-1";
				if (flag2)
				{
					text6 = string.Concat(new string[]
					{
						text6,
						" and t.UserName in (select TeacherNo from  JC_TeacherDept   where DeptId='",
						text2,
						"' and SchoolColumnID='",
						this._ac.modelAreaUser.ColumnID.ToString(),
						"') "
					});
				}
			}
			else
			{
				bool flag3 = a == "1";
				if (flag3)
				{
					tabName = " JC_StudentInfos a left join aspnet_Membership t on a.Id=t.UserId LEFT JOIN  face_lib b on a.Id=b.UserId";
					bool flag4 = !string.IsNullOrEmpty(text);
					if (flag4)
					{
						text6 = text6 + " AND ClassID='" + text + "'";
					}
				}
			}
			bool flag5 = !string.IsNullOrEmpty(text3);
			if (flag5)
			{
				text6 += string.Format(" and (t.IDCardNo like '%{0}%' or t.CName like '%{0}%')", DataSecurity.FilteSQLStrAll(text3));
			}
			bool flag6 = !string.IsNullOrEmpty(text5);
			if (flag6)
			{
				bool flag7 = text5 == "-1";
				if (flag7)
				{
					text6 += " and b.status is null";
				}
				else
				{
					text6 = text6 + " and b.status=" + text5;
				}
			}
			int recordCount = new ECB.PC.BLL.ecb_config().GetRecordCount(tabName, "t.ColumnPath+'|' LIKE '" + this._ac.modelAreaUser.ColumnPath + "|%' AND " + text6);
			context.Response.Write(recordCount);
		}

		// Token: 0x0600044D RID: 1101 RVA: 0x0005D760 File Offset: 0x0005B960
		private void UpdateFaceLib(HttpContext context)
		{
			string text = context.Request.Form["ImgList"];
			string text2 = context.Request.Form["userId"];
			string str = context.Request.Form["pcServiceApiUrl"];
			string text3 = context.Request.Form["action"];
			long timeStamp = this.GetTimeStamp();
			bool flag = false;
			string text4 = "";
			string text5 = "";
			bool flag2 = !string.IsNullOrEmpty(context.Request.Form["stutas"]);
			if (flag2)
			{
				try
				{
					bool flag3 = context.Request.Form["stutas"].ToString() == "Del";
					if (flag3)
					{
						string[] array = text2.Split(new char[]
						{
							'|'
						});
						for (int i = 0; i < array.Length; i++)
						{
							Guid empty = Guid.Empty;
							Guid.TryParse(array[i], out empty);
							YunEdu.Model.aspnet_Membership model = new YunEdu.BLL.aspnet_Membership().GetModel(empty);
							bool flag4 = model != null;
							if (flag4)
							{
								this.model_face_lib = this.bll_face_lib.GetModel(empty);
								bool flag5 = this.model_face_lib != null;
								if (flag5)
								{
									bool flag6 = this.model_face_lib.PicPath.Contains("http");
									if (flag6)
									{
										Uri uri = new Uri(this.model_face_lib.PicPath);
										this.model_face_lib.PicPath = uri.AbsolutePath;
									}
									string path = HttpContext.Current.Server.MapPath(this.model_face_lib.PicPath);
									bool flag7 = File.Exists(path);
									if (flag7)
									{
										File.Delete(path);
									}
									bool flag8 = this.bll_face_lib.Delete(this.model_face_lib.UserId);
									if (flag8)
									{
										new ECB.PC.BLL.face_delete_log().Add(this.model_face_lib.ColumnId.Value, this.model_face_lib.UserId, model.CName, 3);
										flag = true;
										text5 = text5 + "【" + model.CName + "】人脸数据删除成功！！<br/>";
									}
								}
								else
								{
									text5 = text5 + "【" + model.CName + "】不存在人脸数据！！<br/>";
								}
							}
							Thread.SpinWait(120);
						}
					}
					else
					{
						string[] array2 = text.Split(new char[]
						{
							'|'
						});
						string[] array3 = array2;
						int j = 0;
						while (j < array3.Length)
						{
							string input = array3[j];
							string picPath = "";
							string photo = "";
							string text6 = Regex.Split(input, "//", RegexOptions.IgnoreCase)[1].Split(new char[]
							{
								'.'
							})[0];
							bool flag9 = !string.IsNullOrEmpty(text3) && text3 == "add";
							if (flag9)
							{
								text2 = text6;
							}
							bool flag10 = !string.IsNullOrEmpty(text2);
							if (flag10)
							{
								YunEdu.Model.aspnet_Membership model2 = new YunEdu.BLL.aspnet_Membership().GetModel(new Guid(text2));
								bool flag11 = model2 != null;
								if (flag11)
								{
									bool flag12 = !string.IsNullOrEmpty(text3);
									if (flag12)
									{
										int recordCount = this.bll_face_lib.GetRecordCount("userId='" + text2 + "'");
										bool flag13 = text3 == "add" && recordCount > 0;
										if (!flag13)
										{
											bool flag14 = context.Request.Form["stutas"].ToString() == "Move";
											if (flag14)
											{
												bool flag15 = new YunEdu.BLL.JC_StudentInfos().GetRecordCount("ID='" + text2 + "'") > 0;
												string status;
												if (flag15)
												{
													status = "student";
												}
												else
												{
													status = "teacher";
												}
												string imgPath = this.bll_face_lib.GetImgPath(this._ac.modelAreaUser.ColumnID.ToString(), "", "");
												string imgPath2 = this.bll_face_lib.GetImgPath(this._ac.modelAreaUser.ColumnID.ToString(), status, "off");
												bool flag16 = !Directory.Exists(HttpContext.Current.Server.MapPath(imgPath));
												if (flag16)
												{
													Directory.CreateDirectory(HttpContext.Current.Server.MapPath(imgPath));
												}
												bool flag17 = !Directory.Exists(HttpContext.Current.Server.MapPath(imgPath2));
												if (flag17)
												{
													Directory.CreateDirectory(HttpContext.Current.Server.MapPath(imgPath2));
												}
												string text7 = HttpContext.Current.Server.MapPath(imgPath) + "\\" + text2.ToLower() + ".png";
												string text8 = HttpContext.Current.Server.MapPath(imgPath2) + "\\" + text2.ToLower() + ".png";
												bool flag18 = File.Exists(text7);
												if (flag18)
												{
													bool flag19 = File.Exists(text8);
													if (flag19)
													{
														File.Delete(text8);
													}
													File.Move(text7, text8);
												}
												text7 = HttpContext.Current.Server.MapPath(imgPath) + "\\thumb_" + text2.ToLower() + ".png";
												text8 = HttpContext.Current.Server.MapPath(imgPath2) + "\\thumb_" + text2.ToLower() + ".png";
												bool flag20 = File.Exists(text7);
												if (flag20)
												{
													bool flag21 = File.Exists(text8);
													if (flag21)
													{
														File.Delete(text8);
													}
													File.Move(text7, text8);
												}
												picPath = str + imgPath2 + text2.ToLower() + ".png";
												photo = imgPath2 + "thumb_" + text2.ToLower() + ".png";
											}
											else
											{
												text5 = "参数错误！";
											}
											model2.Photo = photo;
											bool flag22 = new YunEdu.BLL.aspnet_Membership().Update(model2);
											if (flag22)
											{
												bool flag23 = text3 == "update" && recordCount > 0;
												if (flag23)
												{
													this.model_face_lib = this.bll_face_lib.GetModel(new Guid(text2));
													this.model_face_lib.PicPath = picPath;
													this.model_face_lib.LastEditDate = new DateTime?(DateTime.Now);
													this.model_face_lib.timestamp = new long?(timeStamp);
													this.model_face_lib.status = new int?(0);
													bool flag24 = this.bll_face_lib.Update(this.model_face_lib);
													if (flag24)
													{
														flag = true;
														text5 = "上传成功！";
													}
												}
												else
												{
													this.model_face_lib = new ECB.PC.Model.face_lib();
													this.model_face_lib.UserId = new Guid(text2);
													this.model_face_lib.ColumnId = new int?(this._ac.modelAreaUser.ColumnID);
													this.model_face_lib.ColumnPath = this._ac.modelAreaUser.ColumnPath;
													this.model_face_lib.PicPath = picPath;
													this.model_face_lib.CreateDate = new DateTime?(DateTime.Now);
													this.model_face_lib.LastEditDate = new DateTime?(DateTime.Now);
													this.model_face_lib.timestamp = new long?(timeStamp);
													this.model_face_lib.status = new int?(0);
													bool flag25 = this.bll_face_lib.Add(this.model_face_lib);
													if (flag25)
													{
														flag = true;
														text5 = "上传成功！";
													}
												}
											}
										}
									}
								}
								else
								{
									text5 = "用户不在库，被删除！";
								}
							}
							IL_78C:
							j++;
							continue;
							goto IL_78C;
						}
					}
				}
				catch (Exception ex)
				{
					text5 = ex.Message;
				}
			}
			else
			{
				text5 = "参数错误！！";
			}
			string s = string.Concat(new string[]
			{
				"{\"code\":",
				flag.ToString().ToLower(),
				",\"userIds\":\"",
				text4,
				"\",\"msg\":\"",
				text5,
				"\"}"
			});
			context.Response.Write(s);
		}

		// Token: 0x0600044E RID: 1102 RVA: 0x0005DF9C File Offset: 0x0005C19C
		public long GetTimeStamp()
		{
			DateTime d = TimeZone.CurrentTimeZone.ToLocalTime(new DateTime(1970, 1, 1));
			return (long)(DateTime.Now - d).TotalSeconds;
		}

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x0600044F RID: 1103 RVA: 0x0005DFDC File Offset: 0x0005C1DC
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0400094C RID: 2380
		private AdminCommonJC _ac = new AdminCommonJC();

		// Token: 0x0400094D RID: 2381
		private ECB.PC.Model.face_lib model_face_lib = new ECB.PC.Model.face_lib();

		// Token: 0x0400094E RID: 2382
		private ECB.PC.BLL.face_lib bll_face_lib = new ECB.PC.BLL.face_lib();
	}
}
