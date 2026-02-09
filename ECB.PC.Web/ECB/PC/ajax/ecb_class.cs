using System;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Web;
using ECB.PC.BLL;
using ECB.PC.Model;
using JsonHelper;
using Newtonsoft.Json;
using NPOI.HSSF.UserModel;
using NPOI.SS.UserModel;
using NPOI.SS.Util;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Common.DEncrypt;
using YunEdu.Model;

namespace ECB.PC.Web.ECB.PC.ajax
{
	// Token: 0x020000A1 RID: 161
	public class ecb_class : IHttpHandler
	{
		// Token: 0x06000425 RID: 1061 RVA: 0x00054A2C File Offset: 0x00052C2C
		public void ProcessRequest(HttpContext context)
		{
			string text = context.Request.Form["type"];
			string text2 = text;
			uint num = <PrivateImplementationDetails>.ComputeStringHash(text2);
			if (num <= 1623619576U)
			{
				if (num <= 805365243U)
				{
					if (num <= 397381120U)
					{
						if (num != 263245929U)
						{
							if (num != 320613529U)
							{
								if (num == 397381120U)
								{
									if (text2 == "getPushUser")
									{
										this.getPushUser(context);
									}
								}
							}
							else if (text2 == "selectHomeworkConfig")
							{
								this.selectHomeworkConfig(context);
							}
						}
						else if (text2 == "addClassCadre")
						{
							this.addClassCadre(context);
						}
					}
					else if (num <= 476062282U)
					{
						if (num != 450430121U)
						{
							if (num == 476062282U)
							{
								if (text2 == "submitPushUser")
								{
									this.submitPushUser(context);
								}
							}
						}
						else if (text2 == "selectTeacherKQ")
						{
							this.selectTeacherKQ(context);
						}
					}
					else if (num != 507786655U)
					{
						if (num == 805365243U)
						{
							if (text2 == "selectClassSubjectRepresent")
							{
								this.selectClassSubjectRepresent(context);
							}
						}
					}
					else if (text2 == "selectSubjectKQ")
					{
						this.selectSubjectKQ(context);
					}
				}
				else if (num <= 1054782542U)
				{
					if (num <= 955098723U)
					{
						if (num != 886459247U)
						{
							if (num == 955098723U)
							{
								if (text2 == "delCadre")
								{
									this.delCadre(context);
								}
							}
						}
						else if (text2 == "addClassGroup")
						{
							this.addClassGroup(context);
						}
					}
					else if (num != 990077701U)
					{
						if (num == 1054782542U)
						{
							if (text2 == "selectClassGroup")
							{
								this.selectClassGroup(context);
							}
						}
					}
					else if (text2 == "getClassList")
					{
						this.GetClassList(context);
					}
				}
				else if (num <= 1471922964U)
				{
					if (num != 1338950210U)
					{
						if (num == 1471922964U)
						{
							if (text2 == "submitClassCadre")
							{
								this.submitClassCadre(context);
							}
						}
					}
					else if (text2 == "delCadreStudent")
					{
						this.delCadreStudent(context);
					}
				}
				else if (num != 1580932914U)
				{
					if (num == 1623619576U)
					{
						if (text2 == "delGroupStudent")
						{
							this.delGroupStudent(context);
						}
					}
				}
				else if (text2 == "submitHomeworkStudent")
				{
					this.submitHomeworkStudent(context);
				}
			}
			else if (num <= 2794197313U)
			{
				if (num <= 2307706397U)
				{
					if (num <= 2188402808U)
					{
						if (num != 1799905546U)
						{
							if (num == 2188402808U)
							{
								if (text2 == "selectTeacherKQDetail")
								{
									this.selectTeacherKQDetail(context);
								}
							}
						}
						else if (text2 == "getClassCadre")
						{
							this.getClassCadre(context);
						}
					}
					else if (num != 2269801043U)
					{
						if (num == 2307706397U)
						{
							if (text2 == "submitClassGroupStudent")
							{
								this.submitClassGroupStudent(context);
							}
						}
					}
					else if (text2 == "delHomeworkStudent")
					{
						this.delHomeworkStudent(context);
					}
				}
				else if (num <= 2581198952U)
				{
					if (num != 2330630639U)
					{
						if (num == 2581198952U)
						{
							if (text2 == "selectApiinoutKQ")
							{
								this.selectApiinoutKQ(context);
							}
						}
					}
					else if (text2 == "submitClassCadreStudent")
					{
						this.submitClassCadreStudent(context);
					}
				}
				else if (num != 2679264990U)
				{
					if (num == 2794197313U)
					{
						if (text2 == "delSubjectRepresentStudent")
						{
							this.delSubjectRepresentStudent(context);
						}
					}
				}
				else if (text2 == "selectSubjectKQDetail")
				{
					this.selectSubjectKQDetail(context);
				}
			}
			else if (num <= 3898821075U)
			{
				if (num <= 3072130077U)
				{
					if (num != 2925310038U)
					{
						if (num == 3072130077U)
						{
							if (text2 == "delPushUser")
							{
								this.delPushUser(context);
							}
						}
					}
					else if (text2 == "ExportApiInout")
					{
						this.ExportApiInout(context);
					}
				}
				else if (num != 3720892486U)
				{
					if (num == 3898821075U)
					{
						if (text2 == "Export")
						{
							this.Export(context);
						}
					}
				}
				else if (text2 == "submitClassGroup")
				{
					this.submitClassGroup(context);
				}
			}
			else if (num <= 4040396719U)
			{
				if (num != 4007314205U)
				{
					if (num == 4040396719U)
					{
						if (text2 == "saveCadreOrder")
						{
							this.saveCadreOrder(context);
						}
					}
				}
				else if (text2 == "delGroup")
				{
					this.delGroup(context);
				}
			}
			else if (num != 4057353907U)
			{
				if (num == 4106023117U)
				{
					if (text2 == "saveGroupOrder")
					{
						this.saveGroupOrder(context);
					}
				}
			}
			else if (text2 == "submitClassSubjectRepresent")
			{
				this.submitClassSubjectRepresent(context);
			}
		}

		// Token: 0x06000426 RID: 1062 RVA: 0x00055088 File Offset: 0x00053288
		private void getClassCadre(HttpContext context)
		{
			try
			{
				StringBuilder stringBuilder = new StringBuilder();
				Guid empty = Guid.Empty;
				Guid.TryParse(context.Request.Form["classId"], out empty);
				this.modelClass = this.bllClass.GetModel(empty);
				bool flag = this.modelClass != null;
				if (flag)
				{
					bool flag2 = !this.bllClassCadre.ExistsByClass(this.modelClass.ID);
					if (flag2)
					{
						DataTable dataTable = new YunEdu.BLL.Site_Dictionary().GetList("DictTypeId=94 ORDER BY DictTextOrder").Tables[0];
						foreach (object obj in dataTable.Rows)
						{
							DataRow dataRow = (DataRow)obj;
							ECB.PC.Model.ecb_ClassCadre ecb_ClassCadre = new ECB.PC.Model.ecb_ClassCadre();
							ecb_ClassCadre.CadreName = dataRow["DictText"].ToString();
							ecb_ClassCadre.Remark = "";
							ecb_ClassCadre.ClassId = this.modelClass.ID;
							ecb_ClassCadre.OrderId = Convert.ToInt32(dataRow["DictTextOrder"].ToString());
							ecb_ClassCadre.CreateDate = DateTime.Now;
							ecb_ClassCadre.CreateUserId = new Guid(this._ac.UserId);
							ecb_ClassCadre.ColumnId = Convert.ToInt32(this.modelClass.SchoolId);
							ecb_ClassCadre.ColumnPath = this.modelClass.SchoolColumnPath;
							this.bllClassCadre.Add(ecb_ClassCadre);
						}
					}
					stringBuilder.Append("<tr><th colspan='4'>" + this.modelClass.ClassName + "班干部配置</th></tr>");
					stringBuilder.Append("<tr><th style='width:40px;'>序号</th><th style='width:200px;'>职务</th><th style='width:610px;'>成员</th><th style='width:50px;'>操作</th></tr>");
					DataTable dataTable2 = this.bllClassCadre.GetList("ClassId ='" + this.modelClass.ID.ToString() + "|%'  ORDER BY OrderId").Tables[0];
					foreach (object obj2 in dataTable2.Rows)
					{
						DataRow dataRow2 = (DataRow)obj2;
						stringBuilder.Append("<tr>");
						stringBuilder.Append(string.Concat(new string[]
						{
							"<td  style='width:40px;'><input style='width: 30px;text-align: center;' type='text' value='",
							dataRow2["OrderId"].ToString(),
							"' cadreId='",
							dataRow2["ID"].ToString(),
							"' id='txtOrder",
							dataRow2["ID"].ToString(),
							"' onkeydown='return checkNumber(event);'></td>"
						}));
						stringBuilder.Append(string.Concat(new string[]
						{
							"<td   style='width:200px;'><span id='span",
							dataRow2["ID"].ToString(),
							"'>",
							dataRow2["CadreName"].ToString(),
							"</span> <input style='width: 100px; display:none;' type='text' value='",
							dataRow2["CadreName"].ToString(),
							"' cadreId='",
							dataRow2["ID"].ToString(),
							"' id='txt",
							dataRow2["ID"].ToString(),
							"'></td>"
						}));
						string text = "";
						string text2 = "";
						DataTable dataTable3 = this.bllCadreConfig.GetStudentList(string.Concat(new string[]
						{
							" CadreId='",
							dataRow2["ID"].ToString(),
							"'  AND a.ClassId='",
							this.modelClass.ID.ToString(),
							"'"
						})).Tables[0];
						foreach (object obj3 in dataTable3.Rows)
						{
							DataRow dataRow3 = (DataRow)obj3;
							text = text + dataRow3["StudentName"].ToString() + ",";
							text2 = text2 + dataRow3["StudentId"].ToString() + ",";
						}
						bool flag3 = text.Length > 0;
						if (flag3)
						{
							text = text.Substring(0, text.Length - 1);
						}
						string text3 = "";
						bool flag4 = this.modelClass.TeacherNo != this._ac.UserName;
						if (flag4)
						{
							text3 = "hide";
						}
						StringBuilder stringBuilder2 = stringBuilder;
						string[] array = new string[17];
						array[0] = "<td style='width:610px;  text-align: left; '><span  style='margin-left: 5px;'>";
						array[1] = text.Trim();
						array[2] = "</span><span class='";
						array[3] = text3;
						array[4] = "' style='cursor: pointer;color: #ff0000;margin: 0px 5px;float: right;' onclick=\"delStudent(this,'";
						int num = 5;
						Guid guid = empty;
						array[num] = guid.ToString();
						array[6] = "','";
						array[7] = dataRow2["ID"].ToString();
						array[8] = "')\">清空</span><span class='";
						array[9] = text3;
						array[10] = "'  style='cursor: pointer;color: #1d95ff; margin: 0px 5px;float: right;' studentId='";
						array[11] = text2;
						array[12] = "' onclick=\"selectStudent(this,'";
						int num2 = 13;
						guid = empty;
						array[num2] = guid.ToString();
						array[14] = "','";
						array[15] = dataRow2["ID"].ToString();
						array[16] = "')\">选择</span></td>";
						stringBuilder2.Append(string.Concat(array));
						stringBuilder.Append(string.Concat(new string[]
						{
							"<td style='width:50px;'><span class='",
							text3,
							"'  style='cursor: pointer;color: #1d95ff; margin: 0px 5px;' studentId='",
							text2,
							"' onclick=\"edit(this,'",
							dataRow2["ID"].ToString(),
							"')\">编辑</span><span class='",
							text3,
							"'  style='cursor: pointer;color: #1d95ff; margin: 0px 5px;display:none;' onclick=\"submit(this,'",
							dataRow2["ID"].ToString(),
							"')\">完成</span><span class='",
							text3,
							"'  style='cursor: pointer;color: #ff0000;  margin: 0px 5px;' onclick=\"del(this,'",
							dataRow2["ID"].ToString(),
							"')\">删除</span></td>"
						}));
						stringBuilder.Append("</tr>");
					}
				}
				string text4 = "{\"data\":\"" + stringBuilder.ToString() + "\",\"msg\":\"\",\"code\":\"\"}";
				bool flag5 = string.IsNullOrEmpty(stringBuilder.ToString());
				if (flag5)
				{
					stringBuilder.Append("<tr><th colspan='2'>暂无数据</th></tr>");
				}
				context.Response.Write(stringBuilder.ToString());
			}
			catch (Exception ex)
			{
				context.Response.Write(ex.Message);
			}
			context.Response.End();
		}

		// Token: 0x06000427 RID: 1063 RVA: 0x000557A4 File Offset: 0x000539A4
		private void submitClassCadre(HttpContext context)
		{
			try
			{
				Guid empty = Guid.Empty;
				Guid.TryParse(context.Request.Form["cadreId"], out empty);
				string text = context.Request.Form["cadreName"];
				string value = context.Request.Form["order"];
				ECB.PC.Model.ecb_ClassCadre model = this.bllClassCadre.GetModel(empty);
				bool flag = model != null && !string.IsNullOrEmpty(text);
				string str;
				if (flag)
				{
					model.CadreName = text;
					model.OrderId = Convert.ToInt32(value);
					this.bllClassCadre.Update(model);
					str = "保存成功！";
				}
				else
				{
					str = "参数有误，请稍后重试";
				}
				string s = "{\"data\":\"\",\"msg\":\"" + str + "\",\"code\":\"\"}";
				context.Response.Write(s);
			}
			catch (Exception ex)
			{
				context.Response.Write(ex.Message);
			}
			context.Response.End();
		}

		// Token: 0x06000428 RID: 1064 RVA: 0x000558BC File Offset: 0x00053ABC
		private void submitClassCadreStudent(HttpContext context)
		{
			try
			{
				Guid empty = Guid.Empty;
				Guid.TryParse(context.Request.Form["classId"], out empty);
				Guid empty2 = Guid.Empty;
				Guid.TryParse(context.Request.Form["cadreId"], out empty2);
				string text = context.Request.Form["studentId"];
				ECB.PC.Model.ecb_ClassCadre model = this.bllClassCadre.GetModel(empty2);
				bool flag = model != null && !string.IsNullOrEmpty(text);
				string str;
				if (flag)
				{
					this.bllCadreConfig.Delete(empty2, empty);
					string[] array = text.Substring(0, text.Length - 1).Split(new char[]
					{
						','
					});
					foreach (string g in array)
					{
						ECB.PC.Model.ecb_ClassCadreConfig ecb_ClassCadreConfig = new ECB.PC.Model.ecb_ClassCadreConfig();
						ecb_ClassCadreConfig.CadreId = model.ID;
						ecb_ClassCadreConfig.ClassId = empty;
						ecb_ClassCadreConfig.StudentId = new Guid(g);
						ecb_ClassCadreConfig.CreateDate = DateTime.Now;
						ecb_ClassCadreConfig.CreateUserId = new Guid(this._ac.UserId);
						ecb_ClassCadreConfig.ColumnId = model.ColumnId;
						ecb_ClassCadreConfig.ColumnPath = model.ColumnPath;
						this.bllCadreConfig.Add(ecb_ClassCadreConfig);
					}
					str = "保存成功！";
				}
				else
				{
					str = "参数有误，请稍后重试";
				}
				string s = "{\"data\":\"\",\"msg\":\"" + str + "\",\"code\":\"\"}";
				context.Response.Write(s);
			}
			catch (Exception ex)
			{
				context.Response.Write(ex.Message);
			}
			context.Response.End();
		}

		// Token: 0x06000429 RID: 1065 RVA: 0x00055AA0 File Offset: 0x00053CA0
		private void delCadre(HttpContext context)
		{
			try
			{
				string text = "-1";
				Guid empty = Guid.Empty;
				Guid.TryParse(context.Request.Form["cadreId"], out empty);
				bool flag = this.bllClassCadre.DeleteCadre(empty);
				string text2;
				if (flag)
				{
					text2 = "删除成功！";
					text = "1";
				}
				else
				{
					text2 = "删除失败！";
				}
				string s = string.Concat(new string[]
				{
					"{\"data\":\"\",\"msg\":\"",
					text2,
					"\",\"code\":\"",
					text,
					"\"}"
				});
				context.Response.Write(s);
			}
			catch (Exception ex)
			{
				context.Response.Write(ex.Message);
			}
			context.Response.End();
		}

		// Token: 0x0600042A RID: 1066 RVA: 0x00055B7C File Offset: 0x00053D7C
		private void delCadreStudent(HttpContext context)
		{
			try
			{
				string text = "-1";
				Guid empty = Guid.Empty;
				Guid.TryParse(context.Request.Form["classId"], out empty);
				Guid empty2 = Guid.Empty;
				Guid.TryParse(context.Request.Form["cadreId"], out empty2);
				bool flag = this.bllCadreConfig.Delete(empty2, empty);
				string text2;
				if (flag)
				{
					text2 = "删除成功！";
					text = "1";
				}
				else
				{
					text2 = "删除失败！";
				}
				string s = string.Concat(new string[]
				{
					"{\"data\":\"\",\"msg\":\"",
					text2,
					"\",\"code\":\"",
					text,
					"\"}"
				});
				context.Response.Write(s);
			}
			catch (Exception ex)
			{
				context.Response.Write(ex.Message);
			}
			context.Response.End();
		}

		// Token: 0x0600042B RID: 1067 RVA: 0x00055C7C File Offset: 0x00053E7C
		private void addClassCadre(HttpContext context)
		{
			try
			{
				string text = "";
				string text2 = "-1";
				string cadreName = context.Request.Form["cadreName"];
				string value = context.Request.Form["order"];
				Guid empty = Guid.Empty;
				Guid.TryParse(context.Request.Form["classId"], out empty);
				this.modelClass = this.bllClass.GetModel(empty);
				bool flag = this.modelClass != null;
				if (flag)
				{
					ECB.PC.Model.ecb_ClassCadre ecb_ClassCadre = new ECB.PC.Model.ecb_ClassCadre();
					ecb_ClassCadre.CadreName = cadreName;
					ecb_ClassCadre.ClassId = this.modelClass.ID;
					ecb_ClassCadre.OrderId = Convert.ToInt32(value);
					ecb_ClassCadre.CreateDate = DateTime.Now;
					ecb_ClassCadre.CreateUserId = new Guid(this._ac.UserId);
					ecb_ClassCadre.ColumnId = Convert.ToInt32(this.modelClass.SchoolId);
					ecb_ClassCadre.ColumnPath = this.modelClass.SchoolColumnPath;
					bool flag2 = this.bllClassCadre.Add(ecb_ClassCadre);
					if (flag2)
					{
						text = "保存成功！";
						text2 = "1";
					}
					else
					{
						text = "参数有误，请稍后重试";
					}
				}
				string s = string.Concat(new string[]
				{
					"{\"data\":\"\",\"msg\":\"",
					text,
					"\",\"code\":\"",
					text2,
					"\"}"
				});
				context.Response.Write(s);
			}
			catch (Exception ex)
			{
				context.Response.Write(ex.Message);
			}
			context.Response.End();
		}

		// Token: 0x0600042C RID: 1068 RVA: 0x00055E3C File Offset: 0x0005403C
		private void saveCadreOrder(HttpContext context)
		{
			try
			{
				string text = "";
				string text2 = "-1";
				string text3 = context.Request.Form["cadrejson"];
				bool flag = !string.IsNullOrEmpty(text3);
				if (flag)
				{
					DataTable dataTable = Json.JsonToDataTable(text3);
					bool flag2 = dataTable.Rows.Count > 0;
					if (flag2)
					{
						foreach (object obj in dataTable.Rows)
						{
							DataRow dataRow = (DataRow)obj;
							ECB.PC.Model.ecb_ClassCadre model = this.bllClassCadre.GetModel(new Guid(dataRow["cadreId"].ToString()));
							bool flag3 = model != null;
							if (flag3)
							{
								model.OrderId = Convert.ToInt32(dataRow["orderId"].ToString());
								this.bllClassCadre.Update(model);
								text = "保存成功！";
								text2 = "1";
							}
							else
							{
								text = "参数有误，请稍后重试";
							}
						}
					}
				}
				string s = string.Concat(new string[]
				{
					"{\"data\":\"\",\"msg\":\"",
					text,
					"\",\"code\":\"",
					text2,
					"\"}"
				});
				context.Response.Write(s);
			}
			catch (Exception ex)
			{
				context.Response.Write(ex.Message);
			}
			context.Response.End();
		}

		// Token: 0x0600042D RID: 1069 RVA: 0x00055FF4 File Offset: 0x000541F4
		private void selectClassGroup(HttpContext context)
		{
			try
			{
				StringBuilder stringBuilder = new StringBuilder();
				Guid empty = Guid.Empty;
				Guid.TryParse(context.Request.Form["classId"], out empty);
				this.modelClass = this.bllClass.GetModel(empty);
				bool flag = this.modelClass != null;
				if (flag)
				{
					bool flag2 = !this.bllClassGroup.ExistsByClass(this.modelClass.ID);
					if (flag2)
					{
						for (int i = 1; i <= 6; i++)
						{
							string groupName = "";
							switch (i)
							{
							case 1:
								groupName = "第一组";
								break;
							case 2:
								groupName = "第二组";
								break;
							case 3:
								groupName = "第三组";
								break;
							case 4:
								groupName = "第四组";
								break;
							case 5:
								groupName = "第五组";
								break;
							case 6:
								groupName = "第六组";
								break;
							}
							ECB.PC.Model.ecb_ClassGroup ecb_ClassGroup = new ECB.PC.Model.ecb_ClassGroup();
							ecb_ClassGroup.GroupName = groupName;
							ecb_ClassGroup.ClassId = this.modelClass.ID;
							ecb_ClassGroup.OrderId = i;
							ecb_ClassGroup.CreateDate = DateTime.Now;
							ecb_ClassGroup.CreateUserId = new Guid(this._ac.UserId);
							ecb_ClassGroup.ColumnId = Convert.ToInt32(this.modelClass.SchoolId);
							ecb_ClassGroup.ColumnPath = this.modelClass.SchoolColumnPath;
							this.bllClassGroup.Add(ecb_ClassGroup);
						}
					}
					stringBuilder.Append("<tr><th colspan='6'>" + this.modelClass.ClassName + "班级分组</th></tr>");
					stringBuilder.Append("<tr><th style='width:40px;'>序号</th><th style='width:120px;'>组名</th><th style='width:160px;'>组长</th><th style='width:530px;'>组员</th><th style='width:50px;'>操作</th></tr>");
					DataTable dataTable = this.bllClassGroup.GetList("ClassId='" + this.modelClass.ID.ToString() + "' ORDER BY OrderId").Tables[0];
					foreach (object obj in dataTable.Rows)
					{
						DataRow dataRow = (DataRow)obj;
						stringBuilder.Append("<tr>");
						stringBuilder.Append(string.Concat(new string[]
						{
							"<td   style='width:40px;'><input style='width: 30px;text-align: center;' type='text' value='",
							dataRow["OrderId"].ToString(),
							"' groupId='",
							dataRow["ID"].ToString(),
							"' id='txtOrder",
							dataRow["ID"].ToString(),
							"' onkeydown='return checkNumber(event);'></td>"
						}));
						stringBuilder.Append(string.Concat(new string[]
						{
							"<td   style='width:120px;'><span id='span",
							dataRow["ID"].ToString(),
							"'>",
							dataRow["GroupName"].ToString(),
							"</span> <input style='width: 100px; display:none;' type='text' value='",
							dataRow["GroupName"].ToString(),
							"' groupId='",
							dataRow["ID"].ToString(),
							"' id='txt",
							dataRow["ID"].ToString(),
							"'></td>"
						}));
						string text = "";
						string text2 = "";
						string text3 = "";
						string text4 = "";
						DataTable dataTable2 = this.bllClassGroupConfig.GetStudentList(string.Concat(new string[]
						{
							" GroupId='",
							dataRow["ID"].ToString(),
							"'  AND a.ClassId='",
							this.modelClass.ID.ToString(),
							"'"
						})).Tables[0];
						foreach (object obj2 in dataTable2.Rows)
						{
							DataRow dataRow2 = (DataRow)obj2;
							bool flag3 = dataRow2["Type"].ToString() == "1";
							if (flag3)
							{
								text = dataRow2["StudentName"].ToString();
								text2 = dataRow2["StudentId"].ToString();
							}
							else
							{
								text3 = text3 + dataRow2["StudentName"].ToString() + ",";
								text4 = text4 + dataRow2["StudentId"].ToString() + ",";
							}
						}
						bool flag4 = text3.Length > 0;
						if (flag4)
						{
							text3 = text3.Substring(0, text3.Length - 1);
						}
						string text5 = "";
						bool flag5 = this.modelClass.TeacherNo != this._ac.UserName;
						if (flag5)
						{
							text5 = "hide";
						}
						StringBuilder stringBuilder2 = stringBuilder;
						string[] array = new string[15];
						array[0] = "<td style='width:160px;  text-align: left; '><span style='margin-left: 5px;'>";
						array[1] = text.Trim();
						array[2] = "</span><span class='";
						array[3] = text5;
						array[4] = "' style='cursor: pointer;color: #ff0000;margin: 0px 5px;float: right;' onclick=\"delStudent(this,'";
						array[5] = dataRow["ID"].ToString();
						array[6] = "',1)\">清空</span><span class='";
						array[7] = text5;
						array[8] = "' style='cursor: pointer;color: #1d95ff; margin: 0px 5px; float: right;' studentId='";
						array[9] = text2;
						array[10] = "' onclick=\"selectStudent(this,'";
						int num = 11;
						Guid guid = empty;
						array[num] = guid.ToString();
						array[12] = "','";
						array[13] = dataRow["ID"].ToString();
						array[14] = "',1)\">选择</span></td>";
						stringBuilder2.Append(string.Concat(array));
						StringBuilder stringBuilder3 = stringBuilder;
						string[] array2 = new string[15];
						array2[0] = "<td style='width:530px;  text-align: left;'><span  style='margin-left: 5px;'>";
						array2[1] = text3.Trim();
						array2[2] = "</span><span class='";
						array2[3] = text5;
						array2[4] = "' style='cursor: pointer;color: #ff0000; margin: 0px 5px;float: right;' onclick=\"delStudent(this,'";
						array2[5] = dataRow["ID"].ToString();
						array2[6] = "',0)\">清空</span><span class='";
						array2[7] = text5;
						array2[8] = "' style='cursor: pointer;color: #1d95ff;  margin: 0px 5px; float: right;' studentId='";
						array2[9] = text4;
						array2[10] = "' onclick=\"selectStudent(this,'";
						int num2 = 11;
						guid = empty;
						array2[num2] = guid.ToString();
						array2[12] = "','";
						array2[13] = dataRow["ID"].ToString();
						array2[14] = "',0)\">选择</span></td>";
						stringBuilder3.Append(string.Concat(array2));
						stringBuilder.Append(string.Concat(new string[]
						{
							"<td style='width:50px;'><span class='",
							text5,
							"' style='cursor: pointer;color: #1d95ff; margin: 0px 5px;' studentId='",
							text4,
							"' onclick=\"edit(this,'",
							dataRow["ID"].ToString(),
							"')\">编辑</span><span class='",
							text5,
							"' style='cursor: pointer;color: #1d95ff; margin: 0px 5px;display:none;' onclick=\"submit(this,'",
							dataRow["ID"].ToString(),
							"')\">完成</span><span class='",
							text5,
							"' style='cursor: pointer;color: #ff0000;  margin: 0px 5px;' onclick=\"del(this,'",
							dataRow["ID"].ToString(),
							"')\">删除</span></td>"
						}));
						stringBuilder.Append("</tr>");
					}
				}
				string text6 = "{\"data\":\"" + stringBuilder.ToString() + "\",\"msg\":\"\",\"code\":\"\"}";
				bool flag6 = string.IsNullOrEmpty(stringBuilder.ToString());
				if (flag6)
				{
					stringBuilder.Append("<tr><th colspan='2'>暂无数据</th></tr>");
				}
				context.Response.Write(stringBuilder.ToString());
			}
			catch (Exception ex)
			{
				context.Response.Write(ex.Message);
			}
			context.Response.End();
		}

		// Token: 0x0600042E RID: 1070 RVA: 0x000567E0 File Offset: 0x000549E0
		private void submitClassGroup(HttpContext context)
		{
			try
			{
				Guid empty = Guid.Empty;
				Guid.TryParse(context.Request.Form["groupId"], out empty);
				string text = context.Request.Form["groupName"];
				string value = context.Request.Form["order"];
				ECB.PC.Model.ecb_ClassGroup model = this.bllClassGroup.GetModel(empty);
				bool flag = model != null && !string.IsNullOrEmpty(text);
				string str;
				if (flag)
				{
					model.GroupName = text;
					model.OrderId = Convert.ToInt32(value);
					this.bllClassGroup.Update(model);
					str = "保存成功！";
				}
				else
				{
					str = "参数有误，请稍后重试";
				}
				string s = "{\"data\":\"\",\"msg\":\"" + str + "\",\"code\":\"\"}";
				context.Response.Write(s);
			}
			catch (Exception ex)
			{
				context.Response.Write(ex.Message);
			}
			context.Response.End();
		}

		// Token: 0x0600042F RID: 1071 RVA: 0x000568F8 File Offset: 0x00054AF8
		private void submitClassGroupStudent(HttpContext context)
		{
			try
			{
				int type = 0;
				Guid empty = Guid.Empty;
				Guid.TryParse(context.Request.Form["classId"], out empty);
				Guid empty2 = Guid.Empty;
				Guid.TryParse(context.Request.Form["groupId"], out empty2);
				string text = context.Request.Form["studentId"];
				int.TryParse(context.Request.Form["isLeader"], out type);
				ECB.PC.Model.ecb_ClassGroup model = this.bllClassGroup.GetModel(empty2);
				bool flag = model != null && !string.IsNullOrEmpty(text);
				string str;
				if (flag)
				{
					this.bllClassGroupConfig.Delete(empty2, type);
					string[] array = text.Substring(0, text.Length - 1).Split(new char[]
					{
						','
					});
					foreach (string g in array)
					{
						ECB.PC.Model.ecb_ClassGroupConfig ecb_ClassGroupConfig = new ECB.PC.Model.ecb_ClassGroupConfig();
						ecb_ClassGroupConfig.GroupId = model.ID;
						ecb_ClassGroupConfig.ClassId = empty;
						ecb_ClassGroupConfig.StudentId = new Guid(g);
						ecb_ClassGroupConfig.Type = type;
						ecb_ClassGroupConfig.CreateDate = DateTime.Now;
						ecb_ClassGroupConfig.CreateUserId = new Guid(this._ac.UserId);
						ecb_ClassGroupConfig.ColumnId = model.ColumnId;
						ecb_ClassGroupConfig.ColumnPath = model.ColumnPath;
						this.bllClassGroupConfig.Add(ecb_ClassGroupConfig);
					}
					str = "保存成功！";
				}
				else
				{
					str = "参数有误，请稍后重试";
				}
				string s = "{\"data\":\"\",\"msg\":\"" + str + "\",\"code\":\"\"}";
				context.Response.Write(s);
			}
			catch (Exception ex)
			{
				context.Response.Write(ex.Message);
			}
			context.Response.End();
		}

		// Token: 0x06000430 RID: 1072 RVA: 0x00056B08 File Offset: 0x00054D08
		private void delGroup(HttpContext context)
		{
			try
			{
				string text = "-1";
				Guid empty = Guid.Empty;
				Guid.TryParse(context.Request.Form["groupId"], out empty);
				bool flag = this.bllClassGroup.DeleteGroup(empty);
				string text2;
				if (flag)
				{
					text2 = "删除成功！";
					text = "1";
				}
				else
				{
					text2 = "删除失败！";
				}
				string s = string.Concat(new string[]
				{
					"{\"data\":\"\",\"msg\":\"",
					text2,
					"\",\"code\":\"",
					text,
					"\"}"
				});
				context.Response.Write(s);
			}
			catch (Exception ex)
			{
				context.Response.Write(ex.Message);
			}
			context.Response.End();
		}

		// Token: 0x06000431 RID: 1073 RVA: 0x00056BE4 File Offset: 0x00054DE4
		private void delGroupStudent(HttpContext context)
		{
			try
			{
				string text = "-1";
				int type = 0;
				Guid empty = Guid.Empty;
				Guid.TryParse(context.Request.Form["groupId"], out empty);
				int.TryParse(context.Request.Form["isLeader"], out type);
				bool flag = this.bllClassGroupConfig.Delete(empty, type);
				string text2;
				if (flag)
				{
					text2 = "删除成功！";
					text = "1";
				}
				else
				{
					text2 = "删除失败！";
				}
				string s = string.Concat(new string[]
				{
					"{\"data\":\"\",\"msg\":\"",
					text2,
					"\",\"code\":\"",
					text,
					"\"}"
				});
				context.Response.Write(s);
			}
			catch (Exception ex)
			{
				context.Response.Write(ex.Message);
			}
			context.Response.End();
		}

		// Token: 0x06000432 RID: 1074 RVA: 0x00056CE0 File Offset: 0x00054EE0
		private void addClassGroup(HttpContext context)
		{
			try
			{
				string text = "";
				string text2 = "-1";
				string groupName = context.Request.Form["groupName"];
				string value = context.Request.Form["order"];
				Guid empty = Guid.Empty;
				Guid.TryParse(context.Request.Form["classId"], out empty);
				this.modelClass = this.bllClass.GetModel(empty);
				bool flag = this.modelClass != null;
				if (flag)
				{
					ECB.PC.Model.ecb_ClassGroup ecb_ClassGroup = new ECB.PC.Model.ecb_ClassGroup();
					ecb_ClassGroup.GroupName = groupName;
					ecb_ClassGroup.ClassId = this.modelClass.ID;
					ecb_ClassGroup.OrderId = Convert.ToInt32(value);
					ecb_ClassGroup.CreateDate = DateTime.Now;
					ecb_ClassGroup.CreateUserId = new Guid(this._ac.UserId);
					ecb_ClassGroup.ColumnId = Convert.ToInt32(this.modelClass.SchoolId);
					ecb_ClassGroup.ColumnPath = this.modelClass.SchoolColumnPath;
					bool flag2 = this.bllClassGroup.Add(ecb_ClassGroup);
					if (flag2)
					{
						text = "保存成功！";
						text2 = "1";
					}
					else
					{
						text = "参数有误，请稍后重试";
					}
				}
				string s = string.Concat(new string[]
				{
					"{\"data\":\"\",\"msg\":\"",
					text,
					"\",\"code\":\"",
					text2,
					"\"}"
				});
				context.Response.Write(s);
			}
			catch (Exception ex)
			{
				context.Response.Write(ex.Message);
			}
			context.Response.End();
		}

		// Token: 0x06000433 RID: 1075 RVA: 0x00056EA0 File Offset: 0x000550A0
		private void saveGroupOrder(HttpContext context)
		{
			try
			{
				string text = "";
				string text2 = "-1";
				string text3 = context.Request.Form["groupjson"];
				bool flag = !string.IsNullOrEmpty(text3);
				if (flag)
				{
					DataTable dataTable = Json.JsonToDataTable(text3);
					bool flag2 = dataTable.Rows.Count > 0;
					if (flag2)
					{
						foreach (object obj in dataTable.Rows)
						{
							DataRow dataRow = (DataRow)obj;
							ECB.PC.Model.ecb_ClassGroup model = this.bllClassGroup.GetModel(new Guid(dataRow["groupid"].ToString()));
							bool flag3 = model != null;
							if (flag3)
							{
								model.OrderId = Convert.ToInt32(dataRow["orderId"].ToString());
								this.bllClassGroup.Update(model);
								text = "保存成功！";
								text2 = "1";
							}
							else
							{
								text = "参数有误，请稍后重试";
							}
						}
					}
				}
				string s = string.Concat(new string[]
				{
					"{\"data\":\"\",\"msg\":\"",
					text,
					"\",\"code\":\"",
					text2,
					"\"}"
				});
				context.Response.Write(s);
			}
			catch (Exception ex)
			{
				context.Response.Write(ex.Message);
			}
			context.Response.End();
		}

		// Token: 0x06000434 RID: 1076 RVA: 0x00057058 File Offset: 0x00055258
		private void selectHomeworkConfig(HttpContext context)
		{
			try
			{
				StringBuilder stringBuilder = new StringBuilder();
				Guid empty = Guid.Empty;
				Guid.TryParse(context.Request.Form["classId"], out empty);
				this.modelClass = this.bllClass.GetModel(empty);
				bool flag = this.modelClass != null;
				if (flag)
				{
					stringBuilder.Append("<tr><th colspan='3'>" + this.modelClass.ClassName + "班级作业收发配置</th></tr>");
					stringBuilder.Append("<tr><th style='width:150px;'>科目</th><th style='width:450px;'>收作业</th></tr>");
					string text = "StatusCode='1'";
					text = text + " and a.ClassID='" + this.modelClass.ID.ToString() + "'";
					bool flag2 = !this._ac.RoleLevel.Contains(4.ToString());
					if (flag2)
					{
						YunEdu.Model.UserInfos modelByUserId = new YunEdu.BLL.UserInfos().GetModelByUserId(new Guid(this._ac.UserId));
						bool flag3 = modelByUserId != null;
						if (flag3)
						{
							bool flag4 = this.modelClass.TeacherNo != this._ac.UserName;
							if (flag4)
							{
								text = text + "  and a.TeacherNo='" + this._ac.UserName + "'";
							}
						}
					}
					DataTable dataTable = this.bllHomeworkConfig.GetList(" a.*,DictText  ", "JC_Subjects a join Site_Dictionary b on  b.DictTypeId=28 and a.SubjectCode=b.DictValue", text, "SubjectCode,DictText").Tables[0];
					foreach (object obj in dataTable.Rows)
					{
						DataRow dataRow = (DataRow)obj;
						stringBuilder.Append("<tr>");
						stringBuilder.Append("<td   style='width:150px;'><span>" + dataRow["DictText"].ToString() + "</span> </td>");
						string text2 = "";
						string text3 = "";
						DataTable dataTable2 = this.bllHomeworkConfig.GetStudentList(string.Concat(new string[]
						{
							" SubjectCode='",
							dataRow["SubjectCode"].ToString(),
							"'  AND a.ClassId='",
							this.modelClass.ID.ToString(),
							"'"
						})).Tables[0];
						foreach (object obj2 in dataTable2.Rows)
						{
							DataRow dataRow2 = (DataRow)obj2;
							bool flag5 = dataRow2["Type"].ToString() == "1";
							if (flag5)
							{
								text2 = text2 + dataRow2["StudentName"].ToString() + ",";
								text3 = text3 + dataRow2["UserID"].ToString() + ",";
							}
						}
						bool flag6 = text2.Length > 0;
						if (flag6)
						{
							text2 = text2.Substring(0, text2.Length - 1);
						}
						StringBuilder stringBuilder2 = stringBuilder;
						string[] array = new string[11];
						array[0] = "<td style='width:450px;  text-align: left; '><span style='margin-left: 5px;'>";
						array[1] = text2.Trim();
						array[2] = "</span><span style='cursor: pointer;color: #ff0000;margin: 0px 5px;float: right;' onclick=\"delStudent(this,'";
						array[3] = dataRow["SubjectCode"].ToString();
						array[4] = "',1)\">清空</span><span style='cursor: pointer;color: #1d95ff; margin: 0px 5px; float: right;' studentId='";
						array[5] = text3;
						array[6] = "' onclick=\"selectStudent(this,'";
						int num = 7;
						Guid guid = empty;
						array[num] = guid.ToString();
						array[8] = "','";
						array[9] = dataRow["SubjectCode"].ToString();
						array[10] = "',1)\">选择</span></td>";
						stringBuilder2.Append(string.Concat(array));
						stringBuilder.Append("</tr>");
					}
				}
				string text4 = "{\"data\":\"" + stringBuilder.ToString() + "\",\"msg\":\"\",\"code\":\"\"}";
				bool flag7 = string.IsNullOrEmpty(stringBuilder.ToString());
				if (flag7)
				{
					stringBuilder.Append("<tr><th colspan='2'>暂无数据</th></tr>");
				}
				context.Response.Write(stringBuilder.ToString());
			}
			catch (Exception ex)
			{
				context.Response.Write(ex.Message);
			}
			context.Response.End();
		}

		// Token: 0x06000435 RID: 1077 RVA: 0x000574E0 File Offset: 0x000556E0
		private void submitHomeworkStudent(HttpContext context)
		{
			try
			{
				int type = 0;
				Guid empty = Guid.Empty;
				Guid.TryParse(context.Request.Form["classId"], out empty);
				string text = context.Request.Form["subjectCode"];
				string text2 = context.Request.Form["studentId"];
				int.TryParse(context.Request.Form["homeworkType"], out type);
				this.modelClass = this.bllClass.GetModel(empty);
				bool flag = this.modelClass != null && !string.IsNullOrEmpty(text2) && !string.IsNullOrEmpty(text);
				string str;
				if (flag)
				{
					this.bllHomeworkConfig.Delete(empty, text, type);
					string[] array = text2.Substring(0, text2.Length - 1).Split(new char[]
					{
						','
					});
					foreach (string g in array)
					{
						ECB.PC.Model.JC_Homework_Config jc_Homework_Config = new ECB.PC.Model.JC_Homework_Config();
						jc_Homework_Config.GradeId = this.modelClass.GradeId;
						jc_Homework_Config.ClassId = this.modelClass.ID;
						jc_Homework_Config.UserId = new Guid(g);
						jc_Homework_Config.SubjectCode = text;
						jc_Homework_Config.Type = type;
						jc_Homework_Config.LastEditTime = DateTime.Now;
						jc_Homework_Config.LastEditor = new Guid(this._ac.UserId);
						jc_Homework_Config.ColumnId = Convert.ToInt32(this.modelClass.SchoolId);
						jc_Homework_Config.ColumnPath = this.modelClass.SchoolColumnPath;
						this.bllHomeworkConfig.Add(jc_Homework_Config);
					}
					str = "保存成功！";
				}
				else
				{
					str = "参数有误，请稍后重试";
				}
				string s = "{\"data\":\"\",\"msg\":\"" + str + "\",\"code\":\"\"}";
				context.Response.Write(s);
			}
			catch (Exception ex)
			{
				context.Response.Write(ex.Message);
			}
			context.Response.End();
		}

		// Token: 0x06000436 RID: 1078 RVA: 0x00057718 File Offset: 0x00055918
		private void delHomeworkStudent(HttpContext context)
		{
			try
			{
				string text = "-1";
				int type = 0;
				Guid empty = Guid.Empty;
				Guid.TryParse(context.Request.Form["classId"], out empty);
				string subjectCode = context.Request.Form["subjectCode"];
				int.TryParse(context.Request.Form["homeworkType"], out type);
				bool flag = this.bllHomeworkConfig.Delete(empty, subjectCode, type);
				string text2;
				if (flag)
				{
					text2 = "删除成功！";
					text = "1";
				}
				else
				{
					text2 = "删除失败！";
				}
				string s = string.Concat(new string[]
				{
					"{\"data\":\"\",\"msg\":\"",
					text2,
					"\",\"code\":\"",
					text,
					"\"}"
				});
				context.Response.Write(s);
			}
			catch (Exception ex)
			{
				context.Response.Write(ex.Message);
			}
			context.Response.End();
		}

		// Token: 0x06000437 RID: 1079 RVA: 0x0005782C File Offset: 0x00055A2C
		private void selectClassSubjectRepresent(HttpContext context)
		{
			try
			{
				StringBuilder stringBuilder = new StringBuilder();
				Guid empty = Guid.Empty;
				Guid.TryParse(context.Request.Form["classId"], out empty);
				this.modelClass = this.bllClass.GetModel(empty);
				bool flag = this.modelClass != null;
				if (flag)
				{
					stringBuilder.Append("<tr><th colspan='2'>" + this.modelClass.ClassName + "班级科目课代表配置</th></tr>");
					stringBuilder.Append("<tr><th style='width:150px;'>科目</th><th style='width:550px;'>人员</th></tr>");
					string text = " StatusCode='1'";
					YunEdu.Model.UserInfos modelByUserId = new YunEdu.BLL.UserInfos().GetModelByUserId(new Guid(this._ac.UserId));
					bool flag2 = modelByUserId == null;
					if (flag2)
					{
						text = text + " and a.ClassID='" + this.modelClass.ID.ToString() + "'";
					}
					else
					{
						bool flag3 = this.modelClass.TeacherNo == modelByUserId.UserNo;
						if (flag3)
						{
							text = text + " and a.ClassID='" + this.modelClass.ID.ToString() + "'";
						}
						else
						{
							text = string.Concat(new string[]
							{
								text,
								" and a.ClassID='",
								this.modelClass.ID.ToString(),
								"' and a.TeacherNo='",
								modelByUserId.UserNo,
								"'"
							});
						}
					}
					DataTable dataTable = this.bllSubjectRepresent.GetList(" a.*,DictText  ", "JC_Subjects a join Site_Dictionary b on  b.DictTypeId=28 and a.SubjectCode=b.DictValue", text, "SubjectCode,DictText").Tables[0];
					foreach (object obj in dataTable.Rows)
					{
						DataRow dataRow = (DataRow)obj;
						stringBuilder.Append("<tr>");
						stringBuilder.Append("<td   style='width:150px;'><span>" + dataRow["DictText"].ToString() + "</span> </td>");
						string text2 = "";
						string text3 = "";
						DataTable dataTable2 = this.bllSubjectRepresent.GetStudentList(string.Concat(new string[]
						{
							" SubjectCode='",
							dataRow["SubjectCode"].ToString(),
							"'  AND a.ClassId='",
							this.modelClass.ID.ToString(),
							"'"
						})).Tables[0];
						foreach (object obj2 in dataTable2.Rows)
						{
							DataRow dataRow2 = (DataRow)obj2;
							text2 = dataRow2["StudentName"].ToString() + ",";
							text3 = dataRow2["StudentId"].ToString() + ",";
						}
						bool flag4 = text2.Length > 0;
						if (flag4)
						{
							text2 = text2.Substring(0, text2.Length - 1);
						}
						StringBuilder stringBuilder2 = stringBuilder;
						string[] array = new string[11];
						array[0] = "<td style='width:160px;  text-align: left; '><span style='margin-left: 5px;'>";
						array[1] = text2.Trim();
						array[2] = "</span><span style='cursor: pointer;color: #ff0000;margin: 0px 5px;float: right;' onclick=\"delStudent(this,'";
						array[3] = dataRow["SubjectCode"].ToString();
						array[4] = "')\">清空</span><span style='cursor: pointer;color: #1d95ff; margin: 0px 5px; float: right;' studentId='";
						array[5] = text3;
						array[6] = "' onclick=\"selectStudent(this,'";
						int num = 7;
						Guid guid = empty;
						array[num] = guid.ToString();
						array[8] = "','";
						array[9] = dataRow["SubjectCode"].ToString();
						array[10] = "')\">选择</span></td>";
						stringBuilder2.Append(string.Concat(array));
						stringBuilder.Append("</tr>");
					}
				}
				string text4 = "{\"data\":\"" + stringBuilder.ToString() + "\",\"msg\":\"\",\"code\":\"\"}";
				bool flag5 = string.IsNullOrEmpty(stringBuilder.ToString());
				if (flag5)
				{
					stringBuilder.Append("<tr><th colspan='2'>暂无数据</th></tr>");
				}
				context.Response.Write(stringBuilder.ToString());
			}
			catch (Exception ex)
			{
				context.Response.Write(ex.Message);
			}
			context.Response.End();
		}

		// Token: 0x06000438 RID: 1080 RVA: 0x00057CD0 File Offset: 0x00055ED0
		private void submitClassSubjectRepresent(HttpContext context)
		{
			try
			{
				Guid empty = Guid.Empty;
				Guid.TryParse(context.Request.Form["classId"], out empty);
				string text = context.Request.Form["subjectCode"];
				string text2 = context.Request.Form["studentId"];
				this.modelClass = this.bllClass.GetModel(empty);
				bool flag = this.modelClass != null && !string.IsNullOrEmpty(text2) && !string.IsNullOrEmpty(text);
				string str;
				if (flag)
				{
					this.bllSubjectRepresent.Delete(empty, text);
					string[] array = text2.Substring(0, text2.Length - 1).Split(new char[]
					{
						','
					});
					foreach (string g in array)
					{
						ECB.PC.Model.ecb_classSubjectRepresent ecb_classSubjectRepresent = new ECB.PC.Model.ecb_classSubjectRepresent();
						ecb_classSubjectRepresent.SubjectCode = text;
						ecb_classSubjectRepresent.ClassId = this.modelClass.ID;
						ecb_classSubjectRepresent.StudentId = new Guid(g);
						ecb_classSubjectRepresent.CreatDate = new DateTime?(DateTime.Now);
						ecb_classSubjectRepresent.CreatUserId = new Guid(this._ac.UserId);
						ecb_classSubjectRepresent.ColumnId = new int?(Convert.ToInt32(this.modelClass.SchoolId));
						ecb_classSubjectRepresent.ColumnPath = this.modelClass.SchoolColumnPath;
						this.bllSubjectRepresent.Add(ecb_classSubjectRepresent);
					}
					str = "保存成功！";
				}
				else
				{
					str = "参数有误，请稍后重试";
				}
				string s = "{\"data\":\"\",\"msg\":\"" + str + "\",\"code\":\"\"}";
				context.Response.Write(s);
			}
			catch (Exception ex)
			{
				context.Response.Write(ex.Message);
			}
			context.Response.End();
		}

		// Token: 0x06000439 RID: 1081 RVA: 0x00057ED4 File Offset: 0x000560D4
		private void delSubjectRepresentStudent(HttpContext context)
		{
			try
			{
				string text = "-1";
				Guid empty = Guid.Empty;
				Guid.TryParse(context.Request.Form["classId"], out empty);
				string subjectCode = context.Request.Form["subjectCode"];
				bool flag = this.bllSubjectRepresent.Delete(empty, subjectCode);
				string text2;
				if (flag)
				{
					text2 = "删除成功！";
					text = "1";
				}
				else
				{
					text2 = "删除失败！";
				}
				string s = string.Concat(new string[]
				{
					"{\"data\":\"\",\"msg\":\"",
					text2,
					"\",\"code\":\"",
					text,
					"\"}"
				});
				context.Response.Write(s);
			}
			catch (Exception ex)
			{
				context.Response.Write(ex.Message);
			}
			context.Response.End();
		}

		// Token: 0x0600043A RID: 1082 RVA: 0x00057FC8 File Offset: 0x000561C8
		private void getPushUser(HttpContext context)
		{
			try
			{
				StringBuilder stringBuilder = new StringBuilder();
				YunEdu.Model.JC_TermInfos curTerm = new YunEdu.BLL.JC_TermInfos().GetCurTerm(this._ac.modelAreaUser.ColumnID);
				bool flag = curTerm != null;
				if (flag)
				{
					stringBuilder.Append("<tr><th colspan='2'>考勤异常推送人员配置</th></tr>");
					stringBuilder.Append("<tr><th style='width:200px;'>年级</th><th style='width:660px;'>人员</th></tr>");
					DataTable dataTable = new YunEdu.BLL.JC_GradeInfos().GetList(0, string.Format("SchoolYear='{0}' and SchoolColumnId={1}", curTerm.SchoolYear, this._ac.modelAreaUser.ColumnID), "OrderId").Tables[0];
					foreach (object obj in dataTable.Rows)
					{
						DataRow dataRow = (DataRow)obj;
						stringBuilder.Append("<tr>");
						stringBuilder.Append("<td   style='width:200px;'><span>" + dataRow["GradeName"].ToString() + "</span> </td>");
						string text = "";
						string text2 = "";
						string text3 = "";
						DataTable dataTable2 = this.bllPushUser.GetList(string.Concat(new string[]
						{
							" GradeCode='",
							dataRow["GradeCode"].ToString(),
							"'  AND TypeId=0 AND ColumnId='",
							this._ac.modelAreaUser.ColumnID.ToString(),
							"'"
						})).Tables[0];
						bool flag2 = dataTable2.Rows.Count > 0;
						if (flag2)
						{
							DataTable dataTable3 = this.bllPushUser.GetList("UserNo,TName,u.MobilePhone,u.UserID,(SELECT TOP 1 DeptName FROM dbo.JC_Department WHERE ID IN (SELECT DeptId FROM dbo.JC_TeacherDept WHERE  TeacherNo=u.UserNo) AND ColumnID =193) DeptName", " dbo.UserInfos u ", "u.UserId IN ('" + dataTable2.Rows[0]["UserId"].ToString().Replace("|", "','") + "') ", " TName").Tables[0];
							foreach (object obj2 in dataTable3.Rows)
							{
								DataRow dataRow2 = (DataRow)obj2;
								string text4 = "";
								bool flag3 = !string.IsNullOrEmpty(dataRow2["MobilePhone"].ToString());
								if (flag3)
								{
									text4 = DESEncrypt.Decrypt(dataRow2["MobilePhone"].ToString());
								}
								text3 = string.Concat(new string[]
								{
									text3,
									dataRow2["UserNo"].ToString(),
									":",
									dataRow2["DeptName"].ToString(),
									","
								});
								text2 = string.Concat(new string[]
								{
									text2,
									"{_UserName_:_",
									dataRow2["UserNo"].ToString(),
									"_,_Name_:_",
									dataRow2["TName"].ToString(),
									"_,_Phone_:_",
									text4,
									"_,_UserId_:_",
									dataRow2["UserID"].ToString(),
									"_},"
								});
								text = text + dataRow2["TName"].ToString() + ",";
							}
							bool flag4 = text.Length > 0;
							if (flag4)
							{
								text = text.Substring(0, text.Length - 1);
							}
							stringBuilder.Append(string.Concat(new string[]
							{
								"<td style='width:660px;  text-align: left; '><span  style='margin-left: 5px;'>",
								text.Trim(),
								"</span><span style='cursor: pointer;color: #ff0000;margin: 0px 5px;float: right;' onclick=\"delStudent(this,'",
								dataRow["GradeCode"].ToString(),
								"')\">清空</span><span style='cursor: pointer;color: #1d95ff; margin: 0px 5px;float: right;' onclick=\"selectUser(this,'",
								text2,
								"','",
								text3,
								"','",
								dataRow["GradeCode"].ToString(),
								"')\">选择</span></td>"
							}));
						}
						else
						{
							stringBuilder.Append(string.Concat(new string[]
							{
								"<td style='width:660px;'> <span  style='margin-left: 5px;'>",
								text.Trim(),
								"</span><span style='cursor: pointer;color: #ff0000;margin: 0px 5px;float: right;'>清空</span><span style='cursor: pointer;color: #1d95ff; margin: 0px 5px;float: right;' onclick=\"selectUser(this,'",
								text2,
								"','",
								text3,
								"','",
								dataRow["GradeCode"].ToString(),
								"')\">选择</span></td>"
							}));
						}
						stringBuilder.Append("</tr>");
					}
					bool flag5 = string.IsNullOrEmpty(stringBuilder.ToString());
					if (flag5)
					{
						stringBuilder.Append("<tr><th colspan='2'>暂无数据</th></tr>");
					}
				}
				context.Response.Write(stringBuilder.ToString());
			}
			catch (Exception ex)
			{
				context.Response.Write(ex.Message);
			}
			context.Response.End();
		}

		// Token: 0x0600043B RID: 1083 RVA: 0x00058500 File Offset: 0x00056700
		private void submitPushUser(HttpContext context)
		{
			try
			{
				string text = context.Request.Form["gradeCode"];
				string text2 = context.Request.Form["teacherId"];
				bool flag = !string.IsNullOrEmpty(text) && !string.IsNullOrEmpty(text2);
				if (flag)
				{
					this.bllPushUser.Delete(text);
					ECB.PC.Model.ecb_PushUser ecb_PushUser = new ECB.PC.Model.ecb_PushUser();
					ecb_PushUser.UserId = text2.Substring(0, text2.Length - 1).Replace(',', '|');
					ecb_PushUser.ColumnId = this._ac.modelAreaUser.ColumnID;
					ecb_PushUser.ColumnPath = this._ac.modelAreaUser.ColumnPath;
					ecb_PushUser.TypeId = new int?(0);
					ecb_PushUser.GradeCode = text;
					this.bllPushUser.Add(ecb_PushUser);
				}
				string str = "保存成功！";
				string s = "{\"data\":\"\",\"msg\":\"" + str + "\",\"code\":\"\"}";
				context.Response.Write(s);
			}
			catch (Exception ex)
			{
				context.Response.Write(ex.Message);
			}
			context.Response.End();
		}

		// Token: 0x0600043C RID: 1084 RVA: 0x00058654 File Offset: 0x00056854
		private void delPushUser(HttpContext context)
		{
			try
			{
				string text = "-1";
				string gradeCode = context.Request.Form["gradeCode"];
				bool flag = this.bllPushUser.Delete(gradeCode);
				string text2;
				if (flag)
				{
					text2 = "删除成功！";
					text = "1";
				}
				else
				{
					text2 = "删除失败！";
				}
				string s = string.Concat(new string[]
				{
					"{\"data\":\"\",\"msg\":\"",
					text2,
					"\",\"code\":\"",
					text,
					"\"}"
				});
				context.Response.Write(s);
			}
			catch (Exception ex)
			{
				context.Response.Write(ex.Message);
			}
			context.Response.End();
		}

		// Token: 0x0600043D RID: 1085 RVA: 0x00058720 File Offset: 0x00056920
		private void selectSubjectKQ(HttpContext context)
		{
			try
			{
				string text = context.Request.Form["classId"];
				string text2 = context.Request.Form["txtbegin"];
				string text3 = context.Request.Form["txtend"];
				StringBuilder stringBuilder = new StringBuilder();
				StringBuilder stringBuilder2 = new StringBuilder();
				stringBuilder2.Append("1=1");
				ECB.PC.BLL.ecb_Event ecb_Event = new ECB.PC.BLL.ecb_Event();
				ECB.PC.Model.JC_ClassInfos jc_ClassInfos = new ECB.PC.Model.JC_ClassInfos();
				bool flag = !string.IsNullOrEmpty(text);
				if (flag)
				{
					jc_ClassInfos = new ECB.PC.BLL.JC_ClassInfos().GetModel(new Guid(text));
					stringBuilder2.Append(" and a.ClassId='" + text + "'");
				}
				int columnId = 0;
				bool flag2 = jc_ClassInfos != null;
				if (flag2)
				{
					columnId = int.Parse(jc_ClassInfos.SchoolId);
				}
				DateTime minValue = DateTime.MinValue;
				DateTime minValue2 = DateTime.MinValue;
				DateTime minValue3 = DateTime.MinValue;
				bool flag3 = !string.IsNullOrEmpty(text2) && !string.IsNullOrEmpty(text3);
				if (flag3)
				{
					bool flag4 = DateTime.TryParse(text2, out minValue2) && DateTime.TryParse(text3, out minValue3);
					if (flag4)
					{
						stringBuilder2.AppendFormat(" and a.SignTime>=cast('{0}' as DateTime) and a.SignTime<=cast('{1}' as DateTime)", minValue2.AddDays(-1.0).ToString("yyyy-MM-dd 23:59:59"), minValue3.ToString("yyyy-MM-dd 23:59:59"));
					}
				}
				stringBuilder2.Append(" and GETDATE()>cast(convert(nvarchar(20),ISNULL(a.SignTime,GETDATE()),23)+ ' ' + convert(nvarchar(100), a.StartTime, 114) as datetime)");
				stringBuilder.Append("<tr><th colspan='5'>学生上课考勤统计</th></tr>");
				stringBuilder.Append("<tr><th style='width:200px;'>节次</th>");
				stringBuilder.Append("<th style='width:200px;'>正常(人)</th>");
				stringBuilder.Append("<th style='width:200px;'>迟到(人)</th>");
				stringBuilder.Append("<th style='width:200px;'>缺勤(人)</th>");
				stringBuilder.Append("<th style='width:200px;'>请假(人)</th></tr>");
				DataTable dataTable = this.bll_KQ_Student.GetKQSubjectDetail(columnId, stringBuilder2.ToString(), "stat").Tables[0];
				bool flag5 = dataTable.Rows.Count > 0;
				if (flag5)
				{
					foreach (object obj in dataTable.Rows)
					{
						DataRow dataRow = (DataRow)obj;
						StringBuilder stringBuilder3 = stringBuilder;
						string str = "<tr><td>第";
						object obj2 = dataRow["节次"];
						stringBuilder3.Append(str + ((obj2 != null) ? obj2.ToString() : null) + "节</td>");
						bool flag6 = dataRow["正常"].ToString() == "0";
						if (flag6)
						{
							stringBuilder.Append("<td>0</td>");
						}
						else
						{
							StringBuilder stringBuilder4 = stringBuilder;
							string[] array = new string[5];
							array[0] = "<td><a href='javascript:void(0)' onclick=\"ShowStu('1',";
							int num = 1;
							object obj3 = dataRow["节次"];
							array[num] = ((obj3 != null) ? obj3.ToString() : null);
							array[2] = ")\">";
							array[3] = dataRow["正常"].ToString();
							array[4] = "</a></td>";
							stringBuilder4.Append(string.Concat(array));
						}
						bool flag7 = dataRow["迟到"].ToString() == "0";
						if (flag7)
						{
							stringBuilder.Append("<td>0</td>");
						}
						else
						{
							StringBuilder stringBuilder5 = stringBuilder;
							string[] array2 = new string[5];
							array2[0] = "<td><a href='javascript:void(0)' onclick=\"ShowStu('2',";
							int num2 = 1;
							object obj4 = dataRow["节次"];
							array2[num2] = ((obj4 != null) ? obj4.ToString() : null);
							array2[2] = ")\">";
							array2[3] = dataRow["迟到"].ToString();
							array2[4] = "</a></td>";
							stringBuilder5.Append(string.Concat(array2));
						}
						bool flag8 = dataRow["缺勤"].ToString() == "0";
						if (flag8)
						{
							stringBuilder.Append("<td>0</td>");
						}
						else
						{
							StringBuilder stringBuilder6 = stringBuilder;
							string[] array3 = new string[5];
							array3[0] = "<td><a href='javascript:void(0)' onclick=\"ShowStu('3',";
							int num3 = 1;
							object obj5 = dataRow["节次"];
							array3[num3] = ((obj5 != null) ? obj5.ToString() : null);
							array3[2] = ")\">";
							array3[3] = dataRow["缺勤"].ToString();
							array3[4] = "</a></td>";
							stringBuilder6.Append(string.Concat(array3));
						}
						bool flag9 = dataRow["请假"].ToString() == "0";
						if (flag9)
						{
							stringBuilder.Append("<td>0</td>");
						}
						else
						{
							StringBuilder stringBuilder7 = stringBuilder;
							string[] array4 = new string[5];
							array4[0] = "<td><a href='javascript:void(0)' onclick=\"ShowStu('4',";
							int num4 = 1;
							object obj6 = dataRow["节次"];
							array4[num4] = ((obj6 != null) ? obj6.ToString() : null);
							array4[2] = ")\">";
							array4[3] = dataRow["请假"].ToString();
							array4[4] = "</a></td>";
							stringBuilder7.Append(string.Concat(array4));
						}
					}
				}
				else
				{
					stringBuilder.Append("<tr><td colspan='5'>暂无数据</td></tr>");
				}
				context.Response.Write(stringBuilder.ToString());
			}
			catch (Exception ex)
			{
				context.Response.Write(ex.Message);
			}
			context.Response.End();
		}

		// Token: 0x0600043E RID: 1086 RVA: 0x00058C30 File Offset: 0x00056E30
		private void selectSubjectKQDetail(HttpContext context)
		{
			try
			{
				string text = context.Request.Form["classId"];
				string text2 = context.Request.Form["txtday"];
				string text3 = context.Request.Form["txtbegin"];
				string text4 = context.Request.Form["txtend"];
				string text5 = context.Request.Form["status"];
				string text6 = context.Request.Form["number"];
				StringBuilder stringBuilder = new StringBuilder();
				StringBuilder stringBuilder2 = new StringBuilder();
				stringBuilder2.Append("1=1");
				ECB.PC.BLL.ecb_Event ecb_Event = new ECB.PC.BLL.ecb_Event();
				ECB.PC.Model.JC_ClassInfos jc_ClassInfos = new ECB.PC.Model.JC_ClassInfos();
				bool flag = !string.IsNullOrEmpty(text);
				if (flag)
				{
					jc_ClassInfos = new ECB.PC.BLL.JC_ClassInfos().GetModel(new Guid(text));
					stringBuilder2.Append(" and a.ClassId='" + text + "'");
				}
				int columnId = 0;
				bool flag2 = jc_ClassInfos != null;
				if (flag2)
				{
					columnId = int.Parse(jc_ClassInfos.SchoolId);
				}
				DateTime minValue = DateTime.MinValue;
				DateTime minValue2 = DateTime.MinValue;
				bool flag3 = !string.IsNullOrEmpty(text3) && !string.IsNullOrEmpty(text4);
				if (flag3)
				{
					bool flag4 = DateTime.TryParse(text3, out minValue) && DateTime.TryParse(text4, out minValue2);
					if (flag4)
					{
						stringBuilder2.AppendFormat(" and SignTime>=cast('{0}' as DateTime) and SignTime<=cast('{1}' as DateTime)", minValue.AddDays(-1.0).ToString("yyyy-MM-dd 23:59:59"), minValue2.ToString("yyyy-MM-dd 23:59:59"));
					}
				}
				bool flag5 = !string.IsNullOrEmpty(text5);
				if (flag5)
				{
					stringBuilder2.Append(" and Status='" + text5 + "'");
				}
				bool flag6 = !string.IsNullOrEmpty(text6);
				if (flag6)
				{
					stringBuilder2.Append(" and a.ClassNum='" + text6 + "'");
				}
				stringBuilder2.AppendFormat(" and GETDATE()>cast(convert(nvarchar(20),ISNULL(a.SignTime,GETDATE()),23)+ ' ' + convert(nvarchar(100), a.StartTime, 114) as datetime)", new object[0]);
				DataTable dataTable = this.bll_KQ_Student.GetKQSubjectDetail(columnId, stringBuilder2.ToString(), "detal").Tables[0];
				bool flag7 = dataTable.Rows.Count > 0;
				if (flag7)
				{
					foreach (object obj in dataTable.Rows)
					{
						DataRow dataRow = (DataRow)obj;
						int num = int.Parse(dataRow["total"].ToString());
						bool flag8 = num > 1;
						if (flag8)
						{
							stringBuilder.Append(string.Concat(new string[]
							{
								"<span class='item'>",
								dataRow["CName"].ToString(),
								"<span class='number'> (",
								dataRow["total"].ToString(),
								"次)</span></span>"
							}));
						}
						else
						{
							stringBuilder.Append("<span class='item'>" + dataRow["CName"].ToString() + "</span>");
						}
					}
				}
				else
				{
					stringBuilder.Append("<span class='item noResult'>暂无数据</span>");
				}
				context.Response.Write(stringBuilder.ToString());
			}
			catch (Exception ex)
			{
				context.Response.Write(ex.Message);
			}
			context.Response.End();
		}

		// Token: 0x0600043F RID: 1087 RVA: 0x00058FDC File Offset: 0x000571DC
		private void selectTeacherKQ(HttpContext context)
		{
			try
			{
				string text = context.Request.Form["txtday"];
				string text2 = context.Request.Form["txtbegin"];
				string text3 = context.Request.Form["txtend"];
				StringBuilder stringBuilder = new StringBuilder();
				ECB.PC.BLL.ecb_Event ecb_Event = new ECB.PC.BLL.ecb_Event();
				ECB.PC.Model.JC_ClassInfos jc_ClassInfos = new ECB.PC.Model.JC_ClassInfos();
				int columnID = this._ac.modelAreaUser.ColumnID;
				DateTime minValue = DateTime.MinValue;
				string text4 = " a.ColumnId=" + columnID.ToString() + " and ClassNum!=0 ";
				DateTime minValue2 = DateTime.MinValue;
				DateTime minValue3 = DateTime.MinValue;
				bool flag = !string.IsNullOrEmpty(text2) && !string.IsNullOrEmpty(text3);
				if (flag)
				{
					bool flag2 = DateTime.TryParse(text2, out minValue2) && DateTime.TryParse(text3, out minValue3);
					if (flag2)
					{
						text4 = string.Concat(new string[]
						{
							text4,
							" and a.SignTime>=cast('",
							minValue2.AddDays(-1.0).ToString("yyyy-MM-dd 23:59:59"),
							"' as DateTime) and a.SignTime<=cast('",
							minValue3.ToString("yyyy-MM-dd 23:59:59"),
							"' as DateTime)"
						});
					}
					text4 += " and GETDATE()>cast(convert(nvarchar(20),ISNULL(a.SignTime,GETDATE()),23)+ ' ' + convert(nvarchar(100), b.StartTime, 114) as datetime)";
				}
				ECB.PC.BLL.ecb_kq_class_teacher ecb_kq_class_teacher = new ECB.PC.BLL.ecb_kq_class_teacher();
				stringBuilder.Append("<tr><th colspan='5'>教师上课考勤统计</th></tr>");
				stringBuilder.Append("<tr><th style='width:200px;'>节次</th>");
				stringBuilder.Append("<th style='width:200px;'>正常(人)</th>");
				stringBuilder.Append("<th style='width:200px;'>迟到(人)</th>");
				stringBuilder.Append("<th style='width:200px;'>缺勤(人)</th>");
				stringBuilder.Append("<th style='width:200px;'>缺勤率</th>");
				DataTable dataTable = ecb_kq_class_teacher.GetSubjectList(this._ac.modelAreaUser.ColumnID, text4).Tables[0];
				bool flag3 = dataTable.Rows.Count > 0;
				if (flag3)
				{
					foreach (object obj in dataTable.Rows)
					{
						DataRow dataRow = (DataRow)obj;
						StringBuilder stringBuilder2 = stringBuilder;
						string str = "<tr><td>第";
						object obj2 = dataRow["节次"];
						stringBuilder2.Append(str + ((obj2 != null) ? obj2.ToString() : null) + "节</td>");
						int num = int.Parse(dataRow["正常(人)"].ToString());
						bool flag4 = num == 0;
						if (flag4)
						{
							stringBuilder.Append("<td>0</td>");
						}
						else
						{
							StringBuilder stringBuilder3 = stringBuilder;
							string[] array = new string[5];
							array[0] = "<td><a href='javascript:void(0)' onclick=\"ShowTea('1',";
							int num2 = 1;
							object obj3 = dataRow["节次"];
							array[num2] = ((obj3 != null) ? obj3.ToString() : null);
							array[2] = ")\">";
							array[3] = num.ToString();
							array[4] = "</a></td>";
							stringBuilder3.Append(string.Concat(array));
						}
						int num3 = int.Parse(dataRow["迟到(人)"].ToString());
						bool flag5 = num3 == 0;
						if (flag5)
						{
							stringBuilder.Append("<td>0</td>");
						}
						else
						{
							StringBuilder stringBuilder4 = stringBuilder;
							string[] array2 = new string[5];
							array2[0] = "<td><a href='javascript:void(0)' onclick=\"ShowTea('2',";
							int num4 = 1;
							object obj4 = dataRow["节次"];
							array2[num4] = ((obj4 != null) ? obj4.ToString() : null);
							array2[2] = ")\">";
							array2[3] = num3.ToString();
							array2[4] = "</a></td>";
							stringBuilder4.Append(string.Concat(array2));
						}
						int num5 = int.Parse(dataRow["缺勤(人)"].ToString());
						bool flag6 = num5 == 0;
						if (flag6)
						{
							stringBuilder.Append("<td>0</td>");
						}
						else
						{
							StringBuilder stringBuilder5 = stringBuilder;
							string[] array3 = new string[5];
							array3[0] = "<td><a href='javascript:void(0)' onclick=\"ShowTea('3',";
							int num6 = 1;
							object obj5 = dataRow["节次"];
							array3[num6] = ((obj5 != null) ? obj5.ToString() : null);
							array3[2] = ")\">";
							array3[3] = num5.ToString();
							array3[4] = "</a></td>";
							stringBuilder5.Append(string.Concat(array3));
						}
						bool flag7 = string.IsNullOrEmpty(dataRow["缺勤率"].ToString());
						if (flag7)
						{
							stringBuilder.Append("<td>0%</td>");
						}
						else
						{
							stringBuilder.Append("<td>" + dataRow["缺勤率"].ToString() + "</td>");
						}
					}
				}
				else
				{
					stringBuilder.Append("<tr><td colspan='5'>暂无数据</td></tr>");
				}
				context.Response.Write(stringBuilder.ToString());
			}
			catch (Exception ex)
			{
				context.Response.Write(ex.Message);
			}
			context.Response.End();
		}

		// Token: 0x06000440 RID: 1088 RVA: 0x00059488 File Offset: 0x00057688
		private void selectTeacherKQDetail(HttpContext context)
		{
			try
			{
				string text = context.Request.Form["txtday"];
				string text2 = context.Request.Form["txtbegin"];
				string text3 = context.Request.Form["txtend"];
				string text4 = context.Request.Form["status"];
				string text5 = context.Request.Form["number"];
				StringBuilder stringBuilder = new StringBuilder();
				StringBuilder stringBuilder2 = new StringBuilder();
				ECB.PC.BLL.ecb_Event ecb_Event = new ECB.PC.BLL.ecb_Event();
				int columnID = this._ac.modelAreaUser.ColumnID;
				stringBuilder2.Append(" a.ColumnId=" + columnID.ToString());
				DateTime minValue = DateTime.MinValue;
				DateTime minValue2 = DateTime.MinValue;
				bool flag = !string.IsNullOrEmpty(text2) && !string.IsNullOrEmpty(text3);
				if (flag)
				{
					bool flag2 = DateTime.TryParse(text2, out minValue) && DateTime.TryParse(text3, out minValue2);
					if (flag2)
					{
						stringBuilder2.AppendFormat(" and SignTime>=cast('{0}' as DateTime) and SignTime<=cast('{1}' as DateTime)", minValue.AddDays(-1.0).ToString("yyyy-MM-dd 23:59:59"), minValue2.ToString("yyyy-MM-dd 23:59:59"));
					}
				}
				bool flag3 = !string.IsNullOrEmpty(text4);
				if (flag3)
				{
					stringBuilder2.Append(" and Status='" + text4 + "'");
				}
				bool flag4 = !string.IsNullOrEmpty(text5);
				if (flag4)
				{
					stringBuilder2.Append(" and ClassNum='" + text5 + "'");
				}
				stringBuilder2.AppendFormat(" and GETDATE()>cast(convert(nvarchar(20),ISNULL(a.SignTime,GETDATE()),23)+ ' ' + convert(nvarchar(100), b.StartTime, 114) as datetime)", new object[0]);
				ECB.PC.BLL.ecb_kq_class_teacher ecb_kq_class_teacher = new ECB.PC.BLL.ecb_kq_class_teacher();
				DataTable dataTable = ecb_kq_class_teacher.GetKQSubjectDetail(columnID, stringBuilder2.ToString()).Tables[0];
				bool flag5 = dataTable.Rows.Count > 0;
				if (flag5)
				{
					foreach (object obj in dataTable.Rows)
					{
						DataRow dataRow = (DataRow)obj;
						int num = int.Parse(dataRow["total"].ToString());
						bool flag6 = num > 1;
						if (flag6)
						{
							stringBuilder.Append(string.Concat(new string[]
							{
								"<span class='item'>",
								dataRow["CName"].ToString(),
								"<span class='number'> (",
								dataRow["total"].ToString(),
								"次)</span></span>"
							}));
						}
						else
						{
							stringBuilder.Append("<span class='item'>" + dataRow["CName"].ToString() + "</span>");
						}
					}
				}
				else
				{
					stringBuilder.Append("<span class='item noResult'>暂无数据</span>");
				}
				context.Response.Write(stringBuilder.ToString());
			}
			catch (Exception ex)
			{
				context.Response.Write(ex.Message);
			}
			context.Response.End();
		}

		// Token: 0x06000441 RID: 1089 RVA: 0x000597D8 File Offset: 0x000579D8
		private void Export(HttpContext context)
		{
			string s = "0";
			try
			{
				string text = "";
				string text2 = "";
				int columnID = this._ac.modelAreaUser.ColumnID;
				string text3 = context.Request.Form["gradeId"];
				string a = context.Request.Form["ddlType"];
				string value = context.Request.Form["txtbegin"];
				string value2 = context.Request.Form["txtend"];
				DateTime dateTime = Convert.ToDateTime(value);
				DateTime dateTime2 = Convert.ToDateTime(value2);
				YunEdu.Model.JC_GradeInfos jc_GradeInfos = new YunEdu.Model.JC_GradeInfos();
				bool flag = dateTime == dateTime2;
				string text4;
				if (flag)
				{
					text4 = dateTime.ToString("yyyy-MM-dd");
				}
				else
				{
					text4 = dateTime.ToString("yyyy-MM-dd") + "至" + dateTime2.ToString("yyyy-MM-dd");
				}
				bool flag2 = a == "1";
				DataTable dataTable;
				string text5;
				if (flag2)
				{
					text = " a.ColumnId=" + columnID.ToString() + " and a.ClassNum!=0 ";
					text = string.Concat(new string[]
					{
						text,
						" and a.SignTime>=cast('",
						dateTime.AddDays(-1.0).ToString("yyyy-MM-dd 23:59:59"),
						"' as DateTime) and a.SignTime<=cast('",
						dateTime2.ToString("yyyy-MM-dd 23:59:59"),
						"' as DateTime)"
					});
					text += " and GETDATE()>cast(convert(nvarchar(20),ISNULL(a.SignTime,GETDATE()),23)+ ' ' + convert(nvarchar(100), b.StartTime, 114) as datetime)";
					dataTable = this.bll_KQ_Teacher.GetSubjectList(columnID, text).Tables[0];
					text2 = CodeTable.GetDirectoryTemp(this._ac.modelAreaUser.ColumnPath, this._ac.UserName, CodeTable.FileType.files) + text4 + "教师课堂考勤统计.xls";
					text5 = "教师课堂考勤统计";
				}
				else
				{
					Guid empty = Guid.Empty;
					bool flag3 = !string.IsNullOrEmpty(text3);
					if (flag3)
					{
						Guid.TryParse(text3, out empty);
					}
					jc_GradeInfos = new YunEdu.BLL.JC_GradeInfos().GetModel(empty);
					bool flag4 = jc_GradeInfos == null;
					if (flag4)
					{
						s = "0";
						return;
					}
					bool flag5 = !this._ac.RoleLevel.Contains(4.ToString());
					if (flag5)
					{
						text = string.Concat(new string[]
						{
							" (t.ClassId in (select ClassId from JC_Subjects where TeacherNo='",
							this._ac.UserName,
							"' and StatusCode=2) or c.TeacherNo='",
							this._ac.UserName,
							"' )"
						});
					}
					dataTable = this.bll_KQ_Student.ExecelOut(columnID, dateTime, dateTime2, empty, text).Tables[0];
					text2 = CodeTable.GetDirectoryTemp(this._ac.modelAreaUser.ColumnPath, this._ac.UserName, CodeTable.FileType.files) + text4 + jc_GradeInfos.GradeName + "学生课堂考勤统计.xls";
					text5 = "学生课堂考勤统计";
				}
				bool flag6 = dataTable != null && dataTable.Rows.Count > 0;
				if (flag6)
				{
					HSSFWorkbook hssfworkbook = new HSSFWorkbook();
					IDataFormat dataFormat = hssfworkbook.CreateDataFormat();
					HSSFCellStyle hssfcellStyle = (HSSFCellStyle)hssfworkbook.CreateCellStyle();
					hssfcellStyle.BorderBottom = BorderStyle.THIN;
					hssfcellStyle.BorderLeft = BorderStyle.THIN;
					hssfcellStyle.BorderRight = BorderStyle.THIN;
					hssfcellStyle.BorderTop = BorderStyle.THIN;
					hssfcellStyle.VerticalAlignment = VerticalAlignment.CENTER;
					hssfcellStyle.Alignment = HorizontalAlignment.CENTER;
					hssfcellStyle.WrapText = true;
					hssfcellStyle.DataFormat = dataFormat.GetFormat("@");
					HSSFFont hssffont = (HSSFFont)hssfworkbook.CreateFont();
					hssffont.FontHeight = 200.0;
					hssfcellStyle.SetFont(hssffont);
					HSSFSheet hssfsheet = (HSSFSheet)hssfworkbook.CreateSheet(text5);
					int count = dataTable.Columns.Count;
					for (int i = 0; i < count; i++)
					{
						hssfsheet.SetColumnWidth(i, 6400);
					}
					HSSFRow hssfrow = (HSSFRow)hssfsheet.CreateRow(0);
					for (int j = 0; j < count; j++)
					{
						HSSFCell hssfcell = (HSSFCell)hssfrow.CreateCell(j);
					}
					hssfrow.Height = 700;
					hssfsheet.AddMergedRegion(new CellRangeAddress(0, 0, 0, count - 1));
					HSSFCellStyle hssfcellStyle2 = (HSSFCellStyle)hssfworkbook.CreateCellStyle();
					hssfcellStyle2.VerticalAlignment = VerticalAlignment.CENTER;
					hssfcellStyle2.Alignment = HorizontalAlignment.CENTER;
					HSSFFont hssffont2 = (HSSFFont)hssfworkbook.CreateFont();
					hssffont2.FontHeight = 360.0;
					hssfcellStyle2.SetFont(hssffont2);
					hssfrow.GetCell(0).CellStyle = hssfcellStyle2;
					bool flag7 = a == "1";
					if (flag7)
					{
						hssfrow.GetCell(0).SetCellValue(text4 + "教师课堂考勤统计");
						HSSFRow hssfrow2 = (HSSFRow)hssfsheet.CreateRow(1);
						hssfrow2.Height = 630;
						for (int k = 0; k < count; k++)
						{
							HSSFCell hssfcell2 = (HSSFCell)hssfrow2.CreateCell(k);
							hssfcell2.SetCellValue(dataTable.Columns[k].ColumnName);
							hssfcell2.CellStyle = hssfcellStyle;
						}
						for (int l = 0; l < dataTable.Rows.Count; l++)
						{
							DataRow dataRow = dataTable.Rows[l];
							string columnName = "节次";
							string str = "第";
							object obj = dataTable.Rows[l]["节次"];
							dataRow[columnName] = str + ((obj != null) ? obj.ToString() : null) + "节";
							DataRow dataRow2 = dataTable.Rows[l];
							HSSFRow hssfrow3 = (HSSFRow)hssfsheet.CreateRow(l + 2);
							hssfrow3.Height = 360;
							this.CreateCellCustom(hssfrow3, hssfcellStyle, count);
							for (int m = 0; m < count; m++)
							{
								hssfrow3.GetCell(m).SetCellValue(dataRow2[m].ToString());
							}
						}
						DataTable dataTable2 = this.bll_KQ_Teacher.GetTeaDetail(columnID, text + " and Status<>1 ").Tables[0];
						bool flag8 = dataTable2.Rows.Count > 0;
						if (flag8)
						{
							HSSFSheet hssfsheet2 = (HSSFSheet)hssfworkbook.CreateSheet("教师个人课堂考勤异常统计");
							int count2 = dataTable2.Columns.Count;
							for (int n = 0; n < count2; n++)
							{
								hssfsheet2.SetColumnWidth(n, 6400);
							}
							HSSFRow hssfrow4 = (HSSFRow)hssfsheet2.CreateRow(0);
							for (int num = 0; num < count2; num++)
							{
								HSSFCell hssfcell3 = (HSSFCell)hssfrow4.CreateCell(num);
							}
							hssfrow4.Height = 700;
							hssfsheet2.AddMergedRegion(new CellRangeAddress(0, 0, 0, count2 - 1));
							hssfrow4.GetCell(0).CellStyle = hssfcellStyle2;
							hssfrow4.GetCell(0).SetCellValue(text4 + jc_GradeInfos.GradeName + "教师课堂考勤");
							HSSFRow hssfrow5 = (HSSFRow)hssfsheet2.CreateRow(1);
							hssfrow5.Height = 630;
							for (int num2 = 0; num2 < count2; num2++)
							{
								HSSFCell hssfcell4 = (HSSFCell)hssfrow5.CreateCell(num2);
								hssfcell4.SetCellValue(dataTable2.Columns[num2].ColumnName);
								hssfcell4.CellStyle = hssfcellStyle;
							}
							for (int num3 = 0; num3 < dataTable2.Rows.Count; num3++)
							{
								DataRow dataRow3 = dataTable2.Rows[num3];
								HSSFRow hssfrow6 = (HSSFRow)hssfsheet2.CreateRow(num3 + 2);
								hssfrow6.Height = 360;
								this.CreateCellCustom(hssfrow6, hssfcellStyle, count2);
								for (int num4 = 0; num4 < count2; num4++)
								{
									bool flag9 = num4 > 1;
									if (flag9)
									{
										hssfrow6.GetCell(num4).SetCellValue((double)int.Parse(dataRow3[num4].ToString()));
									}
									else
									{
										hssfrow6.GetCell(num4).SetCellValue(dataRow3[num4].ToString());
									}
								}
							}
							hssfsheet2.SetColumnHidden(0, true);
						}
						DataTable dataTable3 = this.bll_KQ_Teacher.GetClassTeaDetail(columnID, text).Tables[0];
						bool flag10 = dataTable3.Rows.Count > 0;
						if (flag10)
						{
							HSSFSheet hssfsheet3 = (HSSFSheet)hssfworkbook.CreateSheet("班级课堂考勤异常统计");
							int count3 = dataTable3.Columns.Count;
							for (int num5 = 0; num5 < count3; num5++)
							{
								hssfsheet3.SetColumnWidth(num5, 6400);
							}
							HSSFRow hssfrow7 = (HSSFRow)hssfsheet3.CreateRow(0);
							for (int num6 = 0; num6 < count3; num6++)
							{
								HSSFCell hssfcell5 = (HSSFCell)hssfrow7.CreateCell(num6);
							}
							hssfrow7.Height = 700;
							hssfsheet3.AddMergedRegion(new CellRangeAddress(0, 0, 0, count3 - 1));
							hssfrow7.GetCell(0).CellStyle = hssfcellStyle2;
							hssfrow7.GetCell(0).SetCellValue(text4 + "班级课堂考勤");
							HSSFRow hssfrow8 = (HSSFRow)hssfsheet3.CreateRow(1);
							hssfrow8.Height = 630;
							for (int num7 = 0; num7 < count3; num7++)
							{
								HSSFCell hssfcell6 = (HSSFCell)hssfrow8.CreateCell(num7);
								hssfcell6.SetCellValue(dataTable3.Columns[num7].ColumnName);
								hssfcell6.CellStyle = hssfcellStyle;
							}
							for (int num8 = 0; num8 < dataTable3.Rows.Count; num8++)
							{
								DataRow dataRow4 = dataTable3.Rows[num8];
								HSSFRow hssfrow9 = (HSSFRow)hssfsheet3.CreateRow(num8 + 2);
								hssfrow9.Height = 360;
								this.CreateCellCustom(hssfrow9, hssfcellStyle, count3);
								for (int num9 = 0; num9 < count3; num9++)
								{
									bool flag11 = num9 > 1;
									if (flag11)
									{
										hssfrow9.GetCell(num9).SetCellValue(dataRow4[num9].ToString());
									}
									else
									{
										hssfrow9.GetCell(num9).SetCellValue(dataRow4[num9].ToString());
									}
								}
							}
							hssfsheet3.SetColumnHidden(0, true);
						}
					}
					else
					{
						hssfrow.GetCell(0).SetCellValue(text4 + jc_GradeInfos.GradeName + "学生课堂考勤统计");
						string a2 = "";
						int num10 = 0;
						for (int num11 = 0; num11 < dataTable.Rows.Count; num11++)
						{
							string text6 = dataTable.Rows[num11]["ClassId"].ToString();
							bool flag12 = a2 == "" || a2 != text6;
							if (flag12)
							{
								HSSFRow hssfrow10 = (HSSFRow)hssfsheet.CreateRow(num10 + 1);
								hssfrow10.Height = 700;
								HSSFRow hssfrow11 = (HSSFRow)hssfsheet.CreateRow(num10 + 2);
								hssfrow11.Height = 630;
								for (int num12 = 0; num12 < count; num12++)
								{
									HSSFCell hssfcell7 = (HSSFCell)hssfrow10.CreateCell(num12);
									HSSFCell hssfcell8 = (HSSFCell)hssfrow11.CreateCell(num12);
									hssfcell8.SetCellValue(dataTable.Columns[num12].ColumnName);
									hssfcell8.CellStyle = hssfcellStyle;
								}
								hssfrow10.GetCell(0).SetCellValue(dataTable.Rows[num11]["ClassName"].ToString() + "上课考勤统计");
								hssfsheet.AddMergedRegion(new CellRangeAddress(num10 + 1, num10 + 1, 0, count - 1));
								hssfrow10.GetCell(0).CellStyle = hssfcellStyle2;
								num10 += 2;
							}
							DataRow dataRow5 = dataTable.Rows[num11];
							HSSFRow hssfrow12 = (HSSFRow)hssfsheet.CreateRow(num10 + 1);
							hssfrow12.Height = 360;
							this.CreateCellCustom(hssfrow12, hssfcellStyle, count);
							for (int num13 = 0; num13 < count; num13++)
							{
								bool flag13 = num13 > 2;
								if (flag13)
								{
									hssfrow12.GetCell(num13).SetCellValue((double)int.Parse(dataRow5[num13].ToString()));
								}
								else
								{
									hssfrow12.GetCell(num13).SetCellValue(dataRow5[num13].ToString());
								}
							}
							num10++;
							a2 = text6;
						}
						hssfsheet.SetColumnHidden(0, true);
						hssfsheet.SetColumnHidden(1, true);
					}
					string text7 = context.Server.MapPath("/");
					foreach (string text8 in text2.Split(new char[]
					{
						'/'
					}))
					{
						bool flag14 = !text8.Equals("") && !text8.Contains(".") && !text8.Contains(":");
						if (flag14)
						{
							text7 = text7 + "\\" + text8;
							bool flag15 = !Directory.Exists(text7.Replace("\\\\", "\\"));
							if (flag15)
							{
								Directory.CreateDirectory(text7);
							}
						}
					}
					using (new MemoryStream())
					{
						using (FileStream fileStream = new FileStream((context.Server.MapPath("/") + text2.Replace("/", "\\")).Replace("\\\\", "\\"), FileMode.Create, FileAccess.Write))
						{
							hssfworkbook.Write(fileStream);
						}
					}
					s = text2;
				}
				else
				{
					s = "1";
				}
			}
			catch (Exception)
			{
				s = "0";
			}
			context.Response.Write(s);
		}

		// Token: 0x06000442 RID: 1090 RVA: 0x0005A688 File Offset: 0x00058888
		private void CreateCellCustom(HSSFRow dr, HSSFCellStyle cellStyle, int num)
		{
			for (int i = 0; i < num; i++)
			{
				HSSFCell hssfcell = (HSSFCell)dr.CreateCell(i);
				hssfcell.SetCellType(CellType.STRING);
				hssfcell.CellStyle = cellStyle;
			}
		}

		// Token: 0x06000443 RID: 1091 RVA: 0x0005A6C8 File Offset: 0x000588C8
		private void selectApiinoutKQ(HttpContext context)
		{
			try
			{
				string text = context.Request.Form["classId"];
				string s = context.Request.Form["txtbegin"];
				string s2 = context.Request.Form["txtend"];
				StringBuilder stringBuilder = new StringBuilder();
				DateTime now = DateTime.Now;
				DateTime now2 = DateTime.Now;
				ECB.PC.BLL.ecb_Event ecb_Event = new ECB.PC.BLL.ecb_Event();
				ECB.PC.Model.JC_ClassInfos jc_ClassInfos = new ECB.PC.Model.JC_ClassInfos();
				bool flag = !string.IsNullOrEmpty(text);
				if (flag)
				{
					DateTime.TryParse(s, out now);
					DateTime.TryParse(s2, out now2);
					jc_ClassInfos = new ECB.PC.BLL.JC_ClassInfos().GetModel(new Guid(text));
					bool flag2 = jc_ClassInfos != null;
					if (flag2)
					{
						stringBuilder.Append("<tr><th colspan='5'>到校考勤统计</th></tr>");
						stringBuilder.Append("<tr><th style='width:200px;'>考勤类型</th>");
						stringBuilder.Append("<th style='width:200px;'>正常</th>");
						stringBuilder.Append("<th style='width:200px;'>迟到</th>");
						stringBuilder.Append("<th style='width:200px;'>缺勤</th>");
						stringBuilder.Append("<th style='width:200px;'>请假</th></tr>");
						YunEdu.Model.JC_TermInfos curTerm = new YunEdu.BLL.JC_TermInfos().GetCurTerm(Convert.ToInt32(jc_ClassInfos.SchoolId));
						bool flag3 = curTerm != null;
						if (flag3)
						{
							ECB.PC.Model.ecb_Event replaceSubject = ecb_Event.GetReplaceSubject(Convert.ToInt32(jc_ClassInfos.SchoolId), DateTime.Now);
							bool flag4 = replaceSubject != null && replaceSubject.EndDate != null;
							int num;
							if (flag4)
							{
								num = Convert.ToInt32(replaceSubject.EndDate.Value.DayOfWeek.ToString("d"));
							}
							else
							{
								num = Convert.ToInt32(DateTime.Now.DayOfWeek.ToString("d"));
							}
							string stuWorkTime = "";
							DataTable dataTable = new ECB.PC.BLL.ecb_config().GetList("ColumnId=" + jc_ClassInfos.SchoolId).Tables[0];
							bool flag5 = dataTable.Rows.Count > 0;
							if (flag5)
							{
								bool flag6 = !string.IsNullOrEmpty(dataTable.Rows[0]["StuWorkTime"].ToString());
								if (flag6)
								{
									stuWorkTime = dataTable.Rows[0]["StuWorkTime"].ToString();
								}
								bool flag7 = dataTable.Rows[0]["IsArriveSchoolAttendance_stu"].ToString() == "1";
								if (flag7)
								{
									DataTable dataTable2 = new ECB.PC.BLL.api_kq_inout().GetClassDayList(text, now, now2, num, curTerm.ID, stuWorkTime).Tables[0];
									bool flag8 = dataTable2.Rows.Count > 0;
									if (flag8)
									{
										stringBuilder.Append("<tr><td>上午到校</td>");
										stringBuilder.Append("<td>" + dataTable2.Select("ArriveMorning='4'").Length.ToString() + "</td>");
										stringBuilder.Append("<td>" + dataTable2.Select("ArriveMorning='2'").Length.ToString() + "</td>");
										stringBuilder.Append("<td>" + dataTable2.Select("ArriveMorning='1'").Length.ToString() + "</td>");
										stringBuilder.Append("<td>" + dataTable2.Select("ArriveMorning='3'").Length.ToString() + "</td>");
										stringBuilder.Append("</tr>");
										stringBuilder.Append("<tr><td>上午离校</td>");
										stringBuilder.Append("<td>" + dataTable2.Select("OutMorning='4'").Length.ToString() + "</td>");
										stringBuilder.Append("<td>" + dataTable2.Select("OutMorning='2'").Length.ToString() + "</td>");
										stringBuilder.Append("<td>" + dataTable2.Select("OutMorning='1'").Length.ToString() + "</td>");
										stringBuilder.Append("<td>" + dataTable2.Select("OutMorning='3'").Length.ToString() + "</td>");
										stringBuilder.Append("</tr>");
										stringBuilder.Append("<tr><td>下午到校</td>");
										stringBuilder.Append("<td>" + dataTable2.Select("ArriveAfternoon='4'").Length.ToString() + "</td>");
										stringBuilder.Append("<td>" + dataTable2.Select("ArriveAfternoon='2'").Length.ToString() + "</td>");
										stringBuilder.Append("<td>" + dataTable2.Select("ArriveAfternoon='1'").Length.ToString() + "</td>");
										stringBuilder.Append("<td>" + dataTable2.Select("ArriveAfternoon='3'").Length.ToString() + "</td>");
										stringBuilder.Append("</tr>");
										stringBuilder.Append("<tr><td>下午离校</td>");
										stringBuilder.Append("<td>" + dataTable2.Select("OutAfternoon='4'").Length.ToString() + "</td>");
										stringBuilder.Append("<td>" + dataTable2.Select("OutAfternoon='2'").Length.ToString() + "</td>");
										stringBuilder.Append("<td>" + dataTable2.Select("OutAfternoon='1'").Length.ToString() + "</td>");
										stringBuilder.Append("<td>" + dataTable2.Select("OutAfternoon='3'").Length.ToString() + "</td>");
										stringBuilder.Append("</tr>");
									}
								}
								else
								{
									DataTable dataTable3 = new ECB.PC.BLL.ecb_kq_class_student().getClassAttend_ToDay(now, now2, new Guid(text), curTerm.ID, num, stuWorkTime, Guid.Empty).Tables[0];
									bool flag9 = dataTable3.Rows.Count > 0;
									if (flag9)
									{
										stringBuilder.Append("<tr><td>到校考勤</td>");
										stringBuilder.Append("<td>" + this.isNull(dataTable3.Compute("sum(_count)", "InClassStatus=4").ToString()).ToString() + "</td>");
										stringBuilder.Append("<td>" + this.isNull(dataTable3.Compute("sum(_count)", "InClassStatus=2").ToString()).ToString() + "</td>");
										stringBuilder.Append("<td>" + this.isNull(dataTable3.Compute("sum(_count)", "InClassStatus=1").ToString()).ToString() + "</td>");
										stringBuilder.Append("<td>" + this.isNull(dataTable3.Compute("sum(_count)", "InClassStatus=3").ToString()).ToString() + "</td>");
										stringBuilder.Append("</tr>");
										stringBuilder.Append("</tr>");
									}
								}
							}
						}
					}
				}
				context.Response.Write(stringBuilder.ToString());
			}
			catch (Exception ex)
			{
				context.Response.Write(ex.Message);
			}
			context.Response.End();
		}

		// Token: 0x06000444 RID: 1092 RVA: 0x0005AE74 File Offset: 0x00059074
		private void ExportApiInout(HttpContext context)
		{
			string s = "0";
			try
			{
				string text = "";
				string text2 = context.Request.Form["gradeId"];
				Guid empty = Guid.Empty;
				string s2 = context.Request.Form["txtbegin"];
				string s3 = context.Request.Form["txtend"];
				DateTime now = DateTime.Now;
				DateTime now2 = DateTime.Now;
				DateTime.TryParse(s2, out now);
				DateTime.TryParse(s3, out now2);
				bool flag = !string.IsNullOrEmpty(text2) && Guid.TryParse(text2, out empty);
				if (flag)
				{
					YunEdu.Model.JC_GradeInfos model = new YunEdu.BLL.JC_GradeInfos().GetModel(empty);
					bool flag2 = model != null;
					if (flag2)
					{
						int value = model.SchoolColumnId.Value;
						ECB.PC.Model.ecb_Event replaceSubject = new ECB.PC.BLL.ecb_Event().GetReplaceSubject(value, DateTime.Now);
						bool flag3 = replaceSubject != null && replaceSubject.EndDate != null;
						int num;
						if (flag3)
						{
							num = Convert.ToInt32(replaceSubject.EndDate.Value.DayOfWeek.ToString("d"));
						}
						else
						{
							num = Convert.ToInt32(DateTime.Now.DayOfWeek.ToString("d"));
						}
						bool flag4 = num == 0;
						if (flag4)
						{
							num = 7;
						}
						bool flag5 = !this._ac.RoleLevel.Contains(4.ToString());
						string strWhere;
						if (flag5)
						{
							strWhere = string.Concat(new string[]
							{
								" ID in (select ClassId from JC_Subjects where TeacherNo='",
								this._ac.UserName,
								"' and StatusCode=2) or TeacherNo='",
								this._ac.UserName,
								"'  order by OrderId"
							});
						}
						else
						{
							strWhere = " GradeId = '" + model.ID.ToString() + "' order by OrderId";
						}
						DataTable dataTable = new ECB.PC.BLL.JC_ClassInfos().GetList(strWhere).Tables[0];
						text = CodeTable.GetDirectoryTemp(this._ac.modelAreaUser.ColumnPath, this._ac.UserName, CodeTable.FileType.files) + model.GradeName + "学生到校考勤统计.xls";
						string text3 = model.GradeName + "学生到校考勤统计.xls";
						string stuWorkTime = "08:00";
						DataTable dataTable2 = new DataTable();
						DataTable dataTable3 = new DataTable();
						DataTable dataTable4 = new ECB.PC.BLL.ecb_config().GetList("ColumnId=" + model.SchoolColumnId.ToString()).Tables[0];
						bool flag6 = dataTable4.Rows.Count > 0;
						if (flag6)
						{
							bool flag7 = !string.IsNullOrEmpty(dataTable4.Rows[0]["StuWorkTime"].ToString());
							if (flag7)
							{
								stuWorkTime = dataTable4.Rows[0]["StuWorkTime"].ToString();
							}
							bool flag8 = dataTable4.Rows[0]["IsArriveSchoolAttendance_stu"].ToString() == "1";
							if (flag8)
							{
								dataTable2 = new ECB.PC.BLL.api_kq_inout().GetGradeDayList(model.ID.ToString(), now, now2, num, model.TermID, stuWorkTime).Tables[0];
							}
							else
							{
								dataTable3 = new ECB.PC.BLL.ecb_kq_class_student().getClassAttend_ToDay(now, now2, Guid.Empty, model.TermID, num, stuWorkTime, model.ID).Tables[0];
							}
						}
						bool flag9 = dataTable != null && dataTable.Rows.Count > 0;
						if (flag9)
						{
							HSSFWorkbook hssfworkbook = new HSSFWorkbook();
							IDataFormat dataFormat = hssfworkbook.CreateDataFormat();
							HSSFCellStyle hssfcellStyle = (HSSFCellStyle)hssfworkbook.CreateCellStyle();
							hssfcellStyle.BorderBottom = BorderStyle.THIN;
							hssfcellStyle.BorderLeft = BorderStyle.THIN;
							hssfcellStyle.BorderRight = BorderStyle.THIN;
							hssfcellStyle.BorderTop = BorderStyle.THIN;
							hssfcellStyle.VerticalAlignment = VerticalAlignment.CENTER;
							hssfcellStyle.Alignment = HorizontalAlignment.CENTER;
							hssfcellStyle.WrapText = true;
							hssfcellStyle.DataFormat = dataFormat.GetFormat("@");
							HSSFFont hssffont = (HSSFFont)hssfworkbook.CreateFont();
							hssffont.FontHeight = 200.0;
							hssfcellStyle.SetFont(hssffont);
							HSSFSheet hssfsheet = (HSSFSheet)hssfworkbook.CreateSheet("Sheet1");
							int num2 = 7;
							for (int i = 0; i < num2; i++)
							{
								hssfsheet.SetColumnWidth(i, 6400);
							}
							HSSFRow hssfrow = (HSSFRow)hssfsheet.CreateRow(0);
							for (int j = 0; j < num2; j++)
							{
								HSSFCell hssfcell = (HSSFCell)hssfrow.CreateCell(j);
							}
							hssfrow.Height = 700;
							hssfsheet.AddMergedRegion(new CellRangeAddress(0, 0, 0, num2 - 1));
							HSSFCellStyle hssfcellStyle2 = (HSSFCellStyle)hssfworkbook.CreateCellStyle();
							hssfcellStyle2.VerticalAlignment = VerticalAlignment.CENTER;
							hssfcellStyle2.Alignment = HorizontalAlignment.CENTER;
							HSSFFont hssffont2 = (HSSFFont)hssfworkbook.CreateFont();
							hssffont2.FontHeight = 360.0;
							hssfcellStyle2.SetFont(hssffont2);
							hssfrow.GetCell(0).CellStyle = hssfcellStyle2;
							hssfrow.GetCell(0).SetCellValue(string.Concat(new string[]
							{
								now.ToString("yyyy年MM月dd日"),
								"-",
								now2.ToString("yyyy年MM月dd日"),
								model.GradeName,
								"学生到校考勤统计"
							}));
							int num3 = 0;
							HSSFRow hssfrow2 = (HSSFRow)hssfsheet.CreateRow(num3 + 1);
							hssfrow2.Height = 630;
							HSSFCell hssfcell2 = (HSSFCell)hssfrow2.CreateCell(0);
							hssfcell2.SetCellValue("班级名称");
							hssfcell2.CellStyle = hssfcellStyle;
							HSSFCell hssfcell3 = (HSSFCell)hssfrow2.CreateCell(1);
							hssfcell3.SetCellValue("考勤类型");
							hssfcell3.CellStyle = hssfcellStyle;
							HSSFCell hssfcell4 = (HSSFCell)hssfrow2.CreateCell(2);
							hssfcell4.SetCellValue("正常");
							hssfcell4.CellStyle = hssfcellStyle;
							HSSFCell hssfcell5 = (HSSFCell)hssfrow2.CreateCell(3);
							hssfcell5.SetCellValue("迟到");
							hssfcell5.CellStyle = hssfcellStyle;
							HSSFCell hssfcell6 = (HSSFCell)hssfrow2.CreateCell(4);
							hssfcell6.SetCellValue("缺勤");
							hssfcell6.CellStyle = hssfcellStyle;
							HSSFCell hssfcell7 = (HSSFCell)hssfrow2.CreateCell(5);
							hssfcell7.SetCellValue("请假");
							hssfcell7.CellStyle = hssfcellStyle;
							HSSFCell hssfcell8 = (HSSFCell)hssfrow2.CreateCell(6);
							hssfcell8.SetCellValue("全勤率");
							hssfcell8.CellStyle = hssfcellStyle;
							num3++;
							for (int k = 0; k < dataTable.Rows.Count; k++)
							{
								bool flag10 = dataTable2 != null && dataTable2.Rows.Count > 0;
								if (flag10)
								{
									DataRow dataRow = dataTable.Rows[k];
									HSSFRow hssfrow3 = (HSSFRow)hssfsheet.CreateRow(num3 + 1);
									hssfrow3.Height = 360;
									this.CreateCellCustom(hssfrow3, hssfcellStyle, num2);
									hssfrow3.GetCell(0).SetCellValue(dataTable.Rows[k]["ClassName"].ToString());
									hssfrow3.GetCell(1).SetCellValue("上午到校");
									hssfrow3.GetCell(2).SetCellValue((double)dataTable2.Select("ArriveMorning='4' AND ClassID='" + dataTable.Rows[k]["ID"].ToString() + "'").Length);
									hssfrow3.GetCell(3).SetCellValue((double)dataTable2.Select("ArriveMorning='2' AND ClassID='" + dataTable.Rows[k]["ID"].ToString() + "'").Length);
									hssfrow3.GetCell(4).SetCellValue((double)dataTable2.Select("ArriveMorning='1' AND ClassID='" + dataTable.Rows[k]["ID"].ToString() + "'").Length);
									hssfrow3.GetCell(5).SetCellValue((double)dataTable2.Select("ArriveMorning='3' AND ClassID='" + dataTable.Rows[k]["ID"].ToString() + "'").Length);
									hssfrow3.GetCell(6).SetCellValue((100m - Math.Round(dataTable2.Select("ArriveMorning='1' AND ClassID='" + dataTable.Rows[k]["ID"].ToString() + "'").Length / dataTable2.Select(" ClassID='" + dataTable.Rows[k]["ID"].ToString() + "'").Length * 100m, 2)).ToString() + "%");
									num3++;
									HSSFRow hssfrow4 = (HSSFRow)hssfsheet.CreateRow(num3 + 1);
									hssfrow4.Height = 360;
									this.CreateCellCustom(hssfrow4, hssfcellStyle, num2);
									hssfrow4.GetCell(0).SetCellValue(dataTable.Rows[k]["ClassName"].ToString());
									hssfrow4.GetCell(1).SetCellValue("上午离校");
									hssfrow4.GetCell(2).SetCellValue((double)dataTable2.Select("OutMorning='4' AND ClassID='" + dataTable.Rows[k]["ID"].ToString() + "'").Length);
									hssfrow4.GetCell(3).SetCellValue((double)dataTable2.Select("OutMorning='2' AND ClassID='" + dataTable.Rows[k]["ID"].ToString() + "'").Length);
									hssfrow4.GetCell(4).SetCellValue((double)dataTable2.Select("OutMorning='1' AND ClassID='" + dataTable.Rows[k]["ID"].ToString() + "'").Length);
									hssfrow4.GetCell(5).SetCellValue((double)dataTable2.Select("OutMorning='3' AND ClassID='" + dataTable.Rows[k]["ID"].ToString() + "'").Length);
									hssfrow3.GetCell(6).SetCellValue((100m - Math.Round(dataTable2.Select("OutMorning='1' AND ClassID='" + dataTable.Rows[k]["ID"].ToString() + "'").Length / dataTable2.Select(" ClassID='" + dataTable.Rows[k]["ID"].ToString() + "'").Length, 2) * 100m).ToString() + "%");
									num3++;
									HSSFRow hssfrow5 = (HSSFRow)hssfsheet.CreateRow(num3 + 1);
									hssfrow5.Height = 360;
									this.CreateCellCustom(hssfrow5, hssfcellStyle, num2);
									hssfrow5.GetCell(0).SetCellValue(dataTable.Rows[k]["ClassName"].ToString());
									hssfrow5.GetCell(1).SetCellValue("下午到校");
									hssfrow5.GetCell(2).SetCellValue((double)dataTable2.Select("ArriveAfternoon='4' AND ClassID='" + dataTable.Rows[k]["ID"].ToString() + "'").Length);
									hssfrow5.GetCell(3).SetCellValue((double)dataTable2.Select("ArriveAfternoon='2' AND ClassID='" + dataTable.Rows[k]["ID"].ToString() + "'").Length);
									hssfrow5.GetCell(4).SetCellValue((double)dataTable2.Select("ArriveAfternoon='1' AND ClassID='" + dataTable.Rows[k]["ID"].ToString() + "'").Length);
									hssfrow5.GetCell(5).SetCellValue((double)dataTable2.Select("ArriveAfternoon='3' AND ClassID='" + dataTable.Rows[k]["ID"].ToString() + "'").Length);
									hssfrow3.GetCell(6).SetCellValue((100m - Math.Round(dataTable2.Select("ArriveAfternoon='1' AND ClassID='" + dataTable.Rows[k]["ID"].ToString() + "'").Length / dataTable2.Select(" ClassID='" + dataTable.Rows[k]["ID"].ToString() + "'").Length, 2) * 100m).ToString() + "%");
									num3++;
									HSSFRow hssfrow6 = (HSSFRow)hssfsheet.CreateRow(num3 + 1);
									hssfrow6.Height = 360;
									this.CreateCellCustom(hssfrow6, hssfcellStyle, num2);
									hssfrow6.GetCell(0).SetCellValue(dataTable.Rows[k]["ClassName"].ToString());
									hssfrow6.GetCell(1).SetCellValue("下午离校");
									hssfrow6.GetCell(2).SetCellValue((double)dataTable2.Select("ArriveAfternoon='4' AND ClassID='" + dataTable.Rows[k]["ID"].ToString() + "'").Length);
									hssfrow6.GetCell(3).SetCellValue((double)dataTable2.Select("ArriveAfternoon='2' AND ClassID='" + dataTable.Rows[k]["ID"].ToString() + "'").Length);
									hssfrow6.GetCell(4).SetCellValue((double)dataTable2.Select("ArriveAfternoon='1' AND ClassID='" + dataTable.Rows[k]["ID"].ToString() + "'").Length);
									hssfrow6.GetCell(5).SetCellValue((double)dataTable2.Select("ArriveAfternoon='3' AND ClassID='" + dataTable.Rows[k]["ID"].ToString() + "'").Length);
									hssfrow3.GetCell(6).SetCellValue(((100m - Math.Round(dataTable2.Select("ArriveAfternoon='1' AND ClassID='" + dataTable.Rows[k]["ID"].ToString() + "'").Length / dataTable2.Select(" ClassID='" + dataTable.Rows[k]["ID"].ToString() + "'").Length, 2)) * 100m).ToString() + "%");
									num3++;
								}
								else
								{
									bool flag11 = dataTable3 != null && dataTable3.Rows.Count > 0;
									if (flag11)
									{
										DataRow dataRow2 = dataTable.Rows[k];
										HSSFRow hssfrow7 = (HSSFRow)hssfsheet.CreateRow(num3 + 1);
										hssfrow7.Height = 360;
										this.CreateCellCustom(hssfrow7, hssfcellStyle, num2);
										hssfrow7.GetCell(0).SetCellValue(dataTable.Rows[k]["ClassName"].ToString());
										hssfrow7.GetCell(1).SetCellValue("到校考勤");
										hssfrow7.GetCell(2).SetCellValue((double)this.isNull(dataTable3.Compute("sum(_count)", "InClassStatus=4 AND ClassID='" + dataTable.Rows[k]["ID"].ToString() + "'").ToString()));
										hssfrow7.GetCell(3).SetCellValue((double)this.isNull(dataTable3.Compute("sum(_count)", "InClassStatus=2 AND ClassID='" + dataTable.Rows[k]["ID"].ToString() + "'").ToString()));
										hssfrow7.GetCell(4).SetCellValue((double)this.isNull(dataTable3.Compute("sum(_count)", "InClassStatus=1 AND ClassID='" + dataTable.Rows[k]["ID"].ToString() + "'").ToString()));
										hssfrow7.GetCell(5).SetCellValue((double)this.isNull(dataTable3.Compute("sum(_count)", "InClassStatus=3 AND ClassID='" + dataTable.Rows[k]["ID"].ToString() + "'").ToString()));
										bool flag12 = this.isNull(dataTable3.Compute("sum(_count)", "InClassStatus=1 AND ClassID='" + dataTable.Rows[k]["ID"].ToString() + "'").ToString()) == 0;
										if (flag12)
										{
											hssfrow7.GetCell(6).SetCellValue("100%");
										}
										else
										{
											hssfrow7.GetCell(6).SetCellValue((100m - Math.Round(this.isNull(dataTable3.Compute("sum(_count)", "InClassStatus=1 AND ClassID='" + dataTable.Rows[k]["ID"].ToString() + "'").ToString()) / this.isNull(dataTable3.Compute("sum(_count)", "ClassID='" + dataTable.Rows[k]["ID"].ToString() + "'").ToString()) * 100m, 2)).ToString() + "%");
										}
										num3++;
									}
								}
							}
							string text4 = context.Server.MapPath("/");
							foreach (string text5 in text.Split(new char[]
							{
								'/'
							}))
							{
								bool flag13 = !text5.Equals("") && !text5.Contains(".") && !text5.Contains(":");
								if (flag13)
								{
									text4 = text4 + "\\" + text5;
									bool flag14 = !Directory.Exists(text4.Replace("\\\\", "\\"));
									if (flag14)
									{
										Directory.CreateDirectory(text4);
									}
								}
							}
							using (new MemoryStream())
							{
								using (FileStream fileStream = new FileStream((context.Server.MapPath("/") + text.Replace("/", "\\")).Replace("\\\\", "\\"), FileMode.Create, FileAccess.Write))
								{
									hssfworkbook.Write(fileStream);
								}
							}
							s = text;
						}
						else
						{
							s = "1";
						}
					}
				}
			}
			catch (Exception)
			{
				s = "0";
			}
			context.Response.Write(s);
		}

		// Token: 0x06000445 RID: 1093 RVA: 0x0005C360 File Offset: 0x0005A560
		public int isNull(string value)
		{
			int result = 0;
			bool flag = !string.IsNullOrEmpty(value);
			if (flag)
			{
				result = Convert.ToInt32(value);
			}
			return result;
		}

		// Token: 0x06000446 RID: 1094 RVA: 0x0005C38C File Offset: 0x0005A58C
		private void GetClassList(HttpContext context)
		{
			bool flag = !string.IsNullOrEmpty(context.Request.Form["gradeId"]);
			if (flag)
			{
				Guid guid = new Guid(context.Request.Form["gradeId"]);
				ECB.PC.BLL.JC_ClassInfos jc_ClassInfos = new ECB.PC.BLL.JC_ClassInfos();
				DataSet listForJson = jc_ClassInfos.GetListForJson("GradeId='" + guid.ToString() + "'");
				context.Response.Write(JsonConvert.SerializeObject(listForJson.Tables[0]));
			}
		}

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x06000447 RID: 1095 RVA: 0x0005C420 File Offset: 0x0005A620
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x04000940 RID: 2368
		private ECB.PC.BLL.ecb_ClassCadre bllClassCadre = new ECB.PC.BLL.ecb_ClassCadre();

		// Token: 0x04000941 RID: 2369
		private ECB.PC.BLL.ecb_ClassCadreConfig bllCadreConfig = new ECB.PC.BLL.ecb_ClassCadreConfig();

		// Token: 0x04000942 RID: 2370
		private ECB.PC.BLL.ecb_ClassGroup bllClassGroup = new ECB.PC.BLL.ecb_ClassGroup();

		// Token: 0x04000943 RID: 2371
		private ECB.PC.BLL.ecb_ClassGroupConfig bllClassGroupConfig = new ECB.PC.BLL.ecb_ClassGroupConfig();

		// Token: 0x04000944 RID: 2372
		private ECB.PC.BLL.JC_Homework_Config bllHomeworkConfig = new ECB.PC.BLL.JC_Homework_Config();

		// Token: 0x04000945 RID: 2373
		private ECB.PC.BLL.ecb_classSubjectRepresent bllSubjectRepresent = new ECB.PC.BLL.ecb_classSubjectRepresent();

		// Token: 0x04000946 RID: 2374
		private ECB.PC.BLL.ecb_PushUser bllPushUser = new ECB.PC.BLL.ecb_PushUser();

		// Token: 0x04000947 RID: 2375
		private ECB.PC.BLL.ecb_kq_class_student bll_KQ_Student = new ECB.PC.BLL.ecb_kq_class_student();

		// Token: 0x04000948 RID: 2376
		private ECB.PC.BLL.ecb_kq_class_teacher bll_KQ_Teacher = new ECB.PC.BLL.ecb_kq_class_teacher();

		// Token: 0x04000949 RID: 2377
		private YunEdu.Model.JC_ClassInfos modelClass = new YunEdu.Model.JC_ClassInfos();

		// Token: 0x0400094A RID: 2378
		private YunEdu.BLL.JC_ClassInfos bllClass = new YunEdu.BLL.JC_ClassInfos();

		// Token: 0x0400094B RID: 2379
		private AdminCommonJC _ac = new AdminCommonJC();
	}
}
