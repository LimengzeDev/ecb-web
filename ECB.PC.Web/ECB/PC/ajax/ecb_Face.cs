using System;
using System.Data;
using System.IO;
using System.Net;
using System.Text;
using System.Threading;
using System.Web;
using ECB.PC.BLL;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace ECB.PC.Web.ECB.PC.ajax
{
	// Token: 0x020000A3 RID: 163
	public class ecb_Face : IHttpHandler
	{
		// Token: 0x06000451 RID: 1105 RVA: 0x0005E01C File Offset: 0x0005C21C
		public void ProcessRequest(HttpContext context)
		{
			string text = context.Request["type"];
			string a = text;
			if (!(a == "GetFaceList"))
			{
				if (!(a == "GetFaceCount"))
				{
					if (!(a == "UpdateMemShip"))
					{
						if (a == "UpdateMemShipSync")
						{
							this.UpdateMemShipSync(context);
						}
					}
					else
					{
						this.UpdateMemShip(context);
					}
				}
				else
				{
					this.GetFaceCount(context);
				}
			}
			else
			{
				this.GetFaceList(context);
			}
		}

		// Token: 0x06000452 RID: 1106 RVA: 0x0005E0A0 File Offset: 0x0005C2A0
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
			string text7 = context.Request.QueryString["userIds"];
			string text8 = "1=1";
			bool flag3 = !string.IsNullOrEmpty(text3);
			if (flag3)
			{
				text8 = text8 + " AND ClassID='" + text3 + "'";
			}
			bool flag4 = !string.IsNullOrEmpty(text4) && text4 != "-1";
			if (flag4)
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
			bool flag5 = !string.IsNullOrEmpty(text7);
			if (flag5)
			{
				text7 = text7.Replace("_", "-").ToLower();
				text8 = text8 + " AND t.UserId in ('" + text7.Replace("|", "','") + "')";
			}
			bool flag6 = !string.IsNullOrEmpty(text6) && text6 != "-1";
			if (flag6)
			{
				bool flag7 = text6 == "0";
				if (flag7)
				{
					text8 += " AND c.ID IS  NULL";
				}
				else
				{
					bool flag8 = text6 == "1";
					if (flag8)
					{
						text8 += " AND c.ID IS NOT NULL";
					}
				}
			}
			bool flag9 = !string.IsNullOrEmpty(text5);
			if (flag9)
			{
				text8 += string.Format(" and (t.IDCardNo like '%{0}%' or t.CName like '%{0}%')", DataSecurity.FilteSQLStrAll(text5));
			}
			StringBuilder stringBuilder = new StringBuilder();
			DataTable dataTable = new ecb_config().GetListByPage("t.*,c.ID student", "aspnet_Membership t  LEFT JOIN dbo.JC_StudentInfos c ON t.UserId = c.ID  LEFT JOIN dbo.JC_ClassInfos d ON d.ID = c.ClassID  ", "t.ColumnPath+'|' LIKE '" + this._ac.modelAreaUser.ColumnPath + "|%' AND t.IsFace=1 AND " + text8, "CName", Convert.ToInt32(Convert.ToInt32(value) - 1) * num + 1, Convert.ToInt32(Convert.ToInt32(value)) * num).Tables[0];
			bool flag10 = dataTable.Rows.Count > 0;
			if (flag10)
			{
				int num2 = 1;
				foreach (object obj in dataTable.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					bool flag11 = !string.IsNullOrEmpty(dataRow["student"].ToString());
					string str;
					string text9;
					if (flag11)
					{
						str = "学生";
						text9 = string.Format("/userfiles/{0}/{1}/{2}/", CodeTable.FileType.images, "BP_" + this._ac.modelAreaUser.ColumnID.ToString(), "student");
					}
					else
					{
						str = "教师";
						text9 = string.Format("/userfiles/{0}/{1}/{2}/", CodeTable.FileType.images, "BP_" + this._ac.modelAreaUser.ColumnID.ToString(), "teacher");
					}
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
					string[] array = new string[8];
					array[0] = "<td style='text-align: center;'><input type='checkbox' name='chkItem1' value='";
					array[1] = dataRow["UserId"].ToString().ToLower();
					array[2] = "' cname='";
					int num3 = 3;
					object obj2 = dataRow["CName"];
					array[num3] = ((obj2 != null) ? obj2.ToString() : null);
					array[4] = "'  imgUrl='";
					array[5] = text9;
					array[6] = dataRow["UserID"].ToString();
					array[7] = ".png'></td>";
					stringBuilder2.Append(string.Concat(array));
					stringBuilder.Append("<td style='text-align: center;'><span>" + num2.ToString() + "</span></td>");
					stringBuilder.Append("<td style='text-align: center;'><span>" + str + "</span></td>");
					StringBuilder stringBuilder3 = stringBuilder;
					string str4 = "<td><span>";
					object obj3 = dataRow["IDCardNo"];
					stringBuilder3.Append(str4 + ((obj3 != null) ? obj3.ToString() : null) + "</span></td>");
					StringBuilder stringBuilder4 = stringBuilder;
					string str5 = "<td><span>";
					object obj4 = dataRow["CName"];
					stringBuilder4.Append(str5 + ((obj4 != null) ? obj4.ToString() : null) + "</span></td>");
					stringBuilder.Append(string.Concat(new string[]
					{
						"<td style='text-align: center;'><img style='width:100px; height:100px;padding: 5px;' alt=\"",
						dataRow["CName"].ToString(),
						"\" src=\"",
						text9,
						dataRow["UserID"].ToString(),
						".png\" /></td>"
					}));
					stringBuilder.Append("<td><span>" + str2 + "</span></td>");
					stringBuilder.Append("<td><span>" + str3 + "</span></td>");
					stringBuilder.Append("<td style='width: 150px;text-align: center;'><span style='cursor: pointer;color: #1d95ff; margin: 0px 5px;' onclick=\"SaveImg('" + dataRow["UserId"].ToString().ToLower() + "')\">更新人脸库</span></td>");
					stringBuilder.Append("</tr>");
					num2++;
				}
			}
			else
			{
				stringBuilder.Append("<tr role='row'><td  colspan=\"9\">未获取到相关信息</td></tr>");
			}
			bool flag14 = context.Request.QueryString["isDel"] == "1";
			if (flag14)
			{
				try
				{
					string path = HttpContext.Current.Server.MapPath(string.Format("/userfiles/{0}/{1}/temporary/", CodeTable.FileType.images, "BP_" + this._ac.modelAreaUser.ColumnID.ToString()));
					string path2 = HttpContext.Current.Server.MapPath(string.Format("/userfiles/{0}/{1}/search/", CodeTable.FileType.images, "BP_" + this._ac.modelAreaUser.ColumnID.ToString()));
					bool flag15 = Directory.Exists(path);
					if (flag15)
					{
						DirectoryInfo directoryInfo = new DirectoryInfo(path);
						directoryInfo.Attributes = (FileAttributes)0;
						File.SetAttributes(path, FileAttributes.Normal);
						foreach (string text10 in Directory.GetFileSystemEntries(path))
						{
							bool flag16 = File.Exists(text10);
							if (flag16)
							{
								File.Delete(text10);
								Console.WriteLine(text10);
							}
						}
					}
					bool flag17 = Directory.Exists(path2);
					if (flag17)
					{
						DirectoryInfo directoryInfo2 = new DirectoryInfo(path2);
						directoryInfo2.Attributes = (FileAttributes)0;
						File.SetAttributes(path2, FileAttributes.Normal);
						foreach (string text11 in Directory.GetFileSystemEntries(path2))
						{
							bool flag18 = File.Exists(text11);
							if (flag18)
							{
								File.Delete(text11);
								Console.WriteLine(text11);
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

		// Token: 0x06000453 RID: 1107 RVA: 0x0005E914 File Offset: 0x0005CB14
		private void GetFaceCount(HttpContext context)
		{
			string text = context.Request.QueryString["classId"];
			string text2 = context.Request.QueryString["deptId"];
			string text3 = context.Request.QueryString["txtSearch"];
			string text4 = context.Request.QueryString["role"];
			string text5 = context.Request.QueryString["userIds"];
			string text6 = "1=1";
			bool flag = !string.IsNullOrEmpty(text);
			if (flag)
			{
				text6 = text6 + " AND ClassID='" + text + "'";
			}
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
			bool flag3 = !string.IsNullOrEmpty(text3);
			if (flag3)
			{
				text6 += string.Format(" and (t.IDCardNo like '%{0}%' or t.CName like '%{0}%')", DataSecurity.FilteSQLStrAll(text3));
			}
			bool flag4 = !string.IsNullOrEmpty(text5);
			if (flag4)
			{
				text5 = text5.Replace("_", "-").ToLower();
				text6 = text6 + " AND t.UserId in ('" + text5.Replace("|", "','") + "')";
			}
			bool flag5 = !string.IsNullOrEmpty(text4) && text4 != "-1";
			if (flag5)
			{
				bool flag6 = text4 == "0";
				if (flag6)
				{
					text6 += " AND c.ID IS  NULL";
				}
				else
				{
					bool flag7 = text4 == "1";
					if (flag7)
					{
						text6 += " AND c.ID IS NOT NULL";
					}
				}
			}
			int recordCount = new ecb_config().GetRecordCount("aspnet_Membership t  LEFT JOIN dbo.JC_StudentInfos c ON t.UserId = c.ID  LEFT JOIN dbo.JC_ClassInfos d ON d.ID = c.ClassID ", "t.ColumnPath+'|' LIKE '" + this._ac.modelAreaUser.ColumnPath + "|%' AND t.IsFace=1 AND " + text6);
			context.Response.Write(recordCount);
		}

		// Token: 0x06000454 RID: 1108 RVA: 0x0005EB44 File Offset: 0x0005CD44
		private void UpdateMemShip(HttpContext context)
		{
			string text = context.Request.QueryString["userId"];
			string value = context.Request.QueryString["isFace"];
			bool flag = false;
			string text2 = "";
			string text3 = "";
			bool flag2 = !string.IsNullOrEmpty(text) && !string.IsNullOrEmpty(value);
			if (flag2)
			{
				try
				{
					bool flag3 = !string.IsNullOrEmpty(context.Request.QueryString["stutas"]);
					if (flag3)
					{
						bool flag4 = context.Request.QueryString["stutas"].ToString() == "Del";
						if (flag4)
						{
							string[] array = text.Split(new char[]
							{
								'|'
							});
							for (int i = 0; i < array.Length; i++)
							{
								Guid empty = Guid.Empty;
								Guid.TryParse(array[i], out empty);
								YunEdu.Model.aspnet_Membership model = new YunEdu.BLL.aspnet_Membership().GetModel(empty);
								bool flag5 = model != null;
								if (flag5)
								{
									model.IsFace = 0;
									string text4 = new RequestHelper().RequestWithPost(context.Request.QueryString["pcServiceApiUrl"].ToString(), "groupId=" + context.Request.QueryString["groupId"].ToString() + "&userId=" + model.UserId.ToString(), "application/x-www-form-urlencoded");
									bool flag6 = new YunEdu.BLL.aspnet_Membership().Update(model);
									if (flag6)
									{
										text3 = text3 + "【" + model.CName + "】人脸数据删除成功！！<br/>";
									}
									else
									{
										text3 = text3 + "【" + model.CName + "】人脸数据删除失败！！<br/>";
									}
									flag = true;
								}
								Thread.SpinWait(120);
							}
						}
						else
						{
							YunEdu.Model.aspnet_Membership model2 = new YunEdu.BLL.aspnet_Membership().GetModel(new Guid(text));
							bool flag7 = model2 != null;
							if (flag7)
							{
								bool flag8 = context.Request.QueryString["stutas"].ToString() == "Move";
								if (flag8)
								{
									bool flag9 = new YunEdu.BLL.JC_StudentInfos().GetRecordCount("ID='" + text + "'") > 0;
									string arg;
									if (flag9)
									{
										arg = "student";
									}
									else
									{
										arg = "teacher";
									}
									string path = string.Format("/userfiles/{0}/{1}/temporary/", CodeTable.FileType.images, "BP_" + this._ac.modelAreaUser.ColumnID.ToString());
									string text5 = string.Format("/userfiles/{0}/{1}/{2}/", CodeTable.FileType.images, "BP_" + this._ac.modelAreaUser.ColumnID.ToString(), arg);
									bool flag10 = !Directory.Exists(HttpContext.Current.Server.MapPath(path));
									if (flag10)
									{
										Directory.CreateDirectory(HttpContext.Current.Server.MapPath(path));
									}
									bool flag11 = !Directory.Exists(HttpContext.Current.Server.MapPath(text5));
									if (flag11)
									{
										Directory.CreateDirectory(HttpContext.Current.Server.MapPath(text5));
									}
									string text6 = HttpContext.Current.Server.MapPath(path) + "\\" + text.ToLower() + ".png";
									string text7 = HttpContext.Current.Server.MapPath(text5) + "\\" + text.ToLower() + ".png";
									bool flag12 = File.Exists(text6);
									if (flag12)
									{
										bool flag13 = File.Exists(text7);
										if (flag13)
										{
											File.Delete(text7);
										}
										File.Move(text6, text7);
									}
									model2.Photo = text5 + text.ToLower() + ".png";
								}
								else
								{
									text3 = "参数错误！";
								}
								model2.IsFace = Convert.ToInt32(value);
								bool flag14 = new YunEdu.BLL.aspnet_Membership().Update(model2);
								if (flag14)
								{
									flag = true;
								}
							}
							else
							{
								text3 = "用户不在库，被删除！";
							}
						}
					}
				}
				catch (Exception ex)
				{
					text3 = ex.Message;
				}
			}
			else
			{
				text3 = "参数错误！！";
			}
			string s = string.Concat(new string[]
			{
				"{\"code\":",
				flag.ToString().ToLower(),
				",\"userIds\":\"",
				text2,
				"\",\"msg\":\"",
				text3,
				"\"}"
			});
			context.Response.Write(s);
		}

		// Token: 0x06000455 RID: 1109 RVA: 0x0005F008 File Offset: 0x0005D208
		private void UpdateMemShipSync(HttpContext context)
		{
			string text = context.Request.QueryString["userId"];
			string value = context.Request.QueryString["isFace"];
			bool flag = false;
			string text2 = "";
			bool flag2 = !string.IsNullOrEmpty(text) && !string.IsNullOrEmpty(value);
			if (flag2)
			{
				try
				{
					YunEdu.Model.aspnet_Membership model = new YunEdu.BLL.aspnet_Membership().GetModel(new Guid(text));
					bool flag3 = model != null;
					if (flag3)
					{
						model.IsFace = Convert.ToInt32(value);
						bool flag4 = new YunEdu.BLL.aspnet_Membership().Update(model);
						if (flag4)
						{
							flag = true;
						}
					}
					else
					{
						text2 = "不存在";
					}
				}
				catch (Exception ex)
				{
					text2 = ex.Message;
				}
			}
			else
			{
				text2 = "参数错误！！";
			}
			string s = string.Concat(new string[]
			{
				"{\"code\":",
				flag.ToString().ToLower(),
				",\"msg\":\"",
				text2,
				"\"}"
			});
			context.Response.Write(s);
		}

		// Token: 0x06000456 RID: 1110 RVA: 0x0005F128 File Offset: 0x0005D328
		public static string HttpWebRequestPost(string url, string param)
		{
			HttpWebRequest httpWebRequest = (HttpWebRequest)WebRequest.Create(url);
			Encoding utf = Encoding.UTF8;
			byte[] bytes = Encoding.ASCII.GetBytes(param);
			string text = string.Empty;
			httpWebRequest.Method = "POST";
			httpWebRequest.ContentType = "application/x-www-form-urlencoded";
			httpWebRequest.ContentLength = (long)bytes.Length;
			using (Stream requestStream = httpWebRequest.GetRequestStream())
			{
				requestStream.Write(bytes, 0, bytes.Length);
			}
			string result;
			using (HttpWebResponse httpWebResponse = (HttpWebResponse)httpWebRequest.GetResponse())
			{
				using (StreamReader streamReader = new StreamReader(httpWebResponse.GetResponseStream(), utf))
				{
					text = streamReader.ReadToEnd();
				}
				result = text;
			}
			return result;
		}

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x06000457 RID: 1111 RVA: 0x0005F218 File Offset: 0x0005D418
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0400094F RID: 2383
		private AdminCommonJC _ac = new AdminCommonJC();
	}
}
