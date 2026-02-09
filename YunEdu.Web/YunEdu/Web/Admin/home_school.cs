using System;
using System.Collections;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Script.Serialization;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Xml;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Common.DEncrypt;
using YunEdu.DBUtility;
using YunEdu.Model;

namespace YunEdu.Web.Admin
{
	// Token: 0x0200012D RID: 301
	public class home_school : AdminCommonJC
	{
		// Token: 0x06000817 RID: 2071 RVA: 0x000B3AD4 File Offset: 0x000B1CD4
		protected void Page_Load(object sender, EventArgs e)
		{
			this._domain = DESEncrypt.Encrypt(base.Request.Url.Authority.ToLower(), "Xue@Yun%66");
			if (!(base.Request.Cookies["IsEnableWelcome"].Value.ToLower() == "true"))
			{
				base.Response.Redirect("/admin/main.aspx");
				return;
			}
			if (base.RoleLevel.Contains(1.ToString()) || base.RoleLevel.Contains(2.ToString()) || base.RoleLevel.Contains(3.ToString()))
			{
				base.Response.Redirect("/admin/home.aspx");
				return;
			}
			if (!base.IsPostBack && !this.CheckFamilyChild())
			{
				this.InitPageView();
				if (base.User.Identity.IsAuthenticated)
				{
					this._UserId = base.UserId;
					this._SchoolColumnId = base.modelAreaUser.ColumnID.ToString();
					this._SchoolColumnPath = base.modelAreaUser.ColumnPath.ToString();
					this.ltl_welcome.Text = string.Concat(new string[]
					{
						"<span class=\"welcome\">欢迎您：<h1>",
						DESEncrypt.Decrypt(base.Request.Cookies["UserCName"].Value),
						"</h1>【",
						DESEncrypt.Decrypt(base.Request.Cookies["RolesDescription"].Value),
						"】&nbsp;<span class=\"config\">&nbsp;</span>&nbsp;<a class=\"modify_pwd\" onclick=\"changePassword(this);\" href=\"javascript:void(0);\">修改密码</a>&nbsp;<a href=\"loginout.aspx\" onclick=\"if(!confirm('确认要退出登录吗？')){return false;}\" style=\"color: red; font-size: 12px;\">退出登录</a></span>"
					});
					if (base.modelAreaUser == null)
					{
						this._pageTitle = "智慧校园";
						throw new Exception("信息不存在！");
					}
					string text = base.modelAreaUser.AreaName + "智慧校园";
					this.ltl_schoolname.Text = text;
					this._pageTitle = string.Format("{0}", text);
					this.DefaultBound();
					this.GetInfos();
					this.GetNoticesSchool();
					if (this._isShowCountyNotice)
					{
						this.GetNoticesCounty();
					}
					this.ValidatePwd();
					this.ValidateUserName();
					if (this._columnId.ToString() == base.modelAreaUser.ColumnID.ToString() && !string.IsNullOrEmpty(this._areaTempName))
					{
						this.ltl_schoolname.Text = this._areaTempName;
						this._pageTitle = this._areaTempName;
						return;
					}
				}
				else
				{
					this.ltl_welcome.Text = "<span class=\"welcome\">您好，<a class=\"modify_pwd\" href=\"/login.aspx\">请登录</a></span>";
				}
			}
		}

		// Token: 0x06000818 RID: 2072 RVA: 0x000B3D64 File Offset: 0x000B1F64
		private void CheckRegisterCode()
		{
			try
			{
				YunEdu.BLL.JC_Config jc_Config = new YunEdu.BLL.JC_Config();
				YunEdu.Model.JC_Config model = jc_Config.GetModel(base.modelAreaUser.ColumnID, this._domain);
				if (model != null)
				{
					this.CheckRegisterCode(model);
				}
				else
				{
					model = jc_Config.GetModel(base.modelAreaUser.ColumnPath, this._domain);
					if (model != null)
					{
						this.CheckRegisterCode(model);
					}
					else
					{
						this.ShowMsg("消息", "配置信息不存在或错误！", true);
					}
				}
			}
			catch (Exception ex)
			{
				this.ShowMsg("消息", string.Format("错误：{0}", ex.Message.Replace("\r\n", "")), true);
			}
		}

		// Token: 0x06000819 RID: 2073 RVA: 0x000B3E10 File Offset: 0x000B2010
		private void CheckRegisterCode(YunEdu.Model.JC_Config model_config)
		{
			try
			{
				string input = DESEncrypt.Decrypt(model_config.RegisterCode, "Xue@Yun%66*taozhi");
				JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
				RegisterCode registerCode = javaScriptSerializer.Deserialize<RegisterCode>(input);
				if (registerCode.Domain.ToLower().Trim() != this._domain.ToLower().Trim())
				{
					this.ShowMsg("消息", "授权码不匹配！", true);
				}
				else if (DateTime.Now > registerCode.ExpireTime)
				{
					if (registerCode.ExpireDo == 2)
					{
						this.ShowMsg("服务过期提醒", registerCode.ExpireContent, false);
					}
					else if (registerCode.ExpireDo == 1)
					{
						this.ShowMsg("服务过期提醒", registerCode.ExpireContent, true);
					}
				}
				else if (DateTime.Now > registerCode.ExpireTime.AddDays((double)(-(double)registerCode.PromptDays)))
				{
					this.ShowMsg("服务将要到期提醒", registerCode.PromptContent, false);
				}
			}
			catch
			{
				this.ShowMsg("消息", "授权码不正确！", true);
			}
		}

		// Token: 0x0600081A RID: 2074 RVA: 0x000B3F20 File Offset: 0x000B2120
		private void CheckConfig()
		{
			YunEdu.BLL.JC_Config jc_Config = new YunEdu.BLL.JC_Config();
			YunEdu.Model.JC_Config model = jc_Config.GetModel(base.modelAreaUser.ColumnID, this._domain);
			if (model != null)
			{
				this.CheckAuthResult(model);
				return;
			}
			model = jc_Config.GetModel(base.modelAreaUser.ColumnPath, this._domain);
			if (model != null)
			{
				this.CheckAuthResult(model);
				return;
			}
			this.ShowMsg("消息", "配置信息不存在或错误！", true);
		}

		// Token: 0x0600081B RID: 2075 RVA: 0x000B3F8C File Offset: 0x000B218C
		private void CheckAuthResult(YunEdu.Model.JC_Config model_config)
		{
			try
			{
				string text = DESEncrypt.Decrypt(model_config.AuthResult, "Xue@Yun%66");
				if (!string.IsNullOrWhiteSpace(text))
				{
					JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
					AuthResult authResult = javaScriptSerializer.Deserialize<AuthResult>(text);
					if (authResult.IsExpire == 1)
					{
						if (authResult.ExpireDo == 2)
						{
							this.ShowMsg("服务过期提醒", authResult.ExpireContent, false);
						}
						else if (authResult.ExpireDo == 1)
						{
							this.ShowMsg("服务过期提醒", authResult.ExpireContent, true);
						}
					}
					else if (authResult.IsPrompt == 1)
					{
						this.ShowMsg("服务将要到期提醒", authResult.PromptContent, false);
					}
				}
			}
			catch
			{
				base.Response.Redirect("/admin/loginout.aspx");
			}
		}

		// Token: 0x0600081C RID: 2076 RVA: 0x000B4044 File Offset: 0x000B2244
		private void ShowMsg(string title, string content, bool isLogout)
		{
			if (isLogout)
			{
				MessageBox.ResponseScript(this, string.Format("layer.open({{\r\n                    type: 0,\r\n                    title: '{0}',\r\n                    shadeClose: false,\r\n                    closeBtn: false,\r\n                    btn:['知道了'],\r\n                    yes: function(index, layero){{\r\n                            window.location.href='/admin/loginout.aspx';\r\n                    }},\r\n                    anim:5,\r\n                    shade:[1,'#458ACB'],\r\n                    offset: '80px',\r\n                    zIndex:{1},\r\n                    content: '{2}'\r\n                }});", title, DateTime.Now.ToString("yyyyMMdd"), content));
				return;
			}
			MessageBox.ResponseScript(this, string.Format("layer.open({{\r\n                    type: 0,\r\n                    title: '{0}',\r\n                    shadeClose: false,\r\n                    closeBtn: false,\r\n                    btn:'知道了',\r\n                    anim:5,\r\n                    shade:[1,'#458ACB'],\r\n                    offset: '80px',\r\n                    zIndex:{1},\r\n                    content: '{2}'\r\n                }});", title, DateTime.Now.ToString("yyyyMMdd"), content));
		}

		// Token: 0x0600081D RID: 2077 RVA: 0x000B40A0 File Offset: 0x000B22A0
		private void InitPageView()
		{
			XmlDocument xmlDocument = new XmlDocument();
			xmlDocument.Load(base.Server.MapPath("/config/site.config.xml"));
			if (xmlDocument != null)
			{
				XmlNode xmlNode = xmlDocument.SelectSingleNode(string.Format("/config/Area[@domain='{0}']", this._domain));
				if (xmlNode == null)
				{
					xmlNode = xmlDocument.SelectSingleNode(string.Format("/config/Area[@configId='{0}']", "00000000-0000-0000-0000-000000000000"));
				}
				if (xmlNode != null)
				{
					this._areaTempName = xmlNode.Attributes["name"].Value;
					this._columnId = int.Parse(xmlNode.Attributes["id"].Value);
					if (this._columnId.ToString() == base.modelAreaUser.ColumnID.ToString())
					{
						this._ShowCountyNotice = "display:none;";
						this._isShowCountyNotice = false;
					}
					foreach (object obj in xmlNode)
					{
						XmlNode xmlNode2 = (XmlNode)obj;
						if (xmlNode2.Name == "browser")
						{
							foreach (object obj2 in xmlNode2.ChildNodes)
							{
								XmlNode xmlNode3 = (XmlNode)obj2;
								if (xmlNode3.Name == "ico")
								{
									this._favicon = xmlNode3.InnerText;
								}
							}
						}
					}
				}
			}
		}

		// Token: 0x0600081E RID: 2078 RVA: 0x000B423C File Offset: 0x000B243C
		private bool CheckFamilyChild()
		{
			bool result = false;
			if (base.RoleLevel.Contains(8.ToString()) && (base.Request.Cookies["StudentId"] == null || string.IsNullOrWhiteSpace(base.Request.Cookies["StudentId"].Value)))
			{
				YunEdu.BLL.JC_StudentFamily jc_StudentFamily = new YunEdu.BLL.JC_StudentFamily();
				DataSet childs = jc_StudentFamily.GetChilds(new Guid(base.UserId));
				if (childs != null && childs.Tables[0].Rows.Count > 1)
				{
					result = true;
					this._isOpenSelectChild = "true";
					this.ddlStudentList.DataSource = childs;
					this.ddlStudentList.DataTextField = "StudentName";
					this.ddlStudentList.DataValueField = "StudentId";
					this.ddlStudentList.DataBind();
				}
			}
			return result;
		}

		// Token: 0x0600081F RID: 2079 RVA: 0x000B4318 File Offset: 0x000B2518
		private void ValidateUserName()
		{
			YunEdu.BLL.aspnet_Membership aspnet_Membership = new YunEdu.BLL.aspnet_Membership();
			YunEdu.Model.aspnet_Membership model = aspnet_Membership.GetModel(new Guid(base.UserId));
			if (string.IsNullOrEmpty(model.AliasAccount))
			{
				this._isOpenSetUserName = "true";
			}
		}

		// Token: 0x06000820 RID: 2080 RVA: 0x000B4358 File Offset: 0x000B2558
		private void ValidatePwd()
		{
			YunEdu.BLL.aspnet_Membership aspnet_Membership = new YunEdu.BLL.aspnet_Membership();
			if (aspnet_Membership.ValidatePwd(new Guid(base.UserId)))
			{
				this._isNeedChangePwd = "true";
			}
		}

		// Token: 0x06000821 RID: 2081 RVA: 0x000B438C File Offset: 0x000B258C
		private void DefaultBound()
		{
			StringBuilder stringBuilder = new StringBuilder();
			new StringBuilder();
			YunEdu.BLL.aspnet_RolesAuthority aspnet_RolesAuthority = new YunEdu.BLL.aspnet_RolesAuthority();
			string roleWellcomeByUser = aspnet_RolesAuthority.GetRoleWellcomeByUser(new Guid(base.UserId), base.modelAreaUser.ColumnPath, CodeTable.ModuleType.WelcomeSchoolMenu);
			if (!string.IsNullOrEmpty(roleWellcomeByUser))
			{
				YunEdu.BLL.aspnet_UsersAuthority aspnet_UsersAuthority = new YunEdu.BLL.aspnet_UsersAuthority();
				YunEdu.BLL.aspnet_Welcome aspnet_Welcome = new YunEdu.BLL.aspnet_Welcome();
				bool flag = false;
				DataSet list = aspnet_UsersAuthority.GetList(string.Format("  UserId='{0}' ", base.UserId));
				if (list != null && list.Tables[0].Rows.Count > 0 && !string.IsNullOrWhiteSpace(list.Tables[0].Rows[0]["WelcomeSchoolMenu"].ToString()))
				{
					flag = true;
					this._UserSchoolWelcomeAuthority = list.Tables[0].Rows[0]["WelcomeSchoolMenu"].ToString();
				}
				int num = 3;
				int num2 = base.modelAreaUser.ColumnID;
				if (num2 > 0 && !aspnet_Welcome.ExistsWelcome(num, num2))
				{
					num2 = 0;
				}
				this._strWhere = string.Format("   ModuleType={1} and IsShow=1 and columnId={2} and charindex(convert(varchar(50),'|'+ModuleId +'|'),'{0}')>0 and ParentModuleId>0 ", roleWellcomeByUser, num, num2);
				DataSet moduleTree = aspnet_Welcome.GetModuleTree(this._strWhere, 0);
				if (moduleTree != null && moduleTree.Tables[0].Rows.Count > 0)
				{
					DataRowCollection rows = moduleTree.Tables[0].Rows;
					if (flag)
					{
						foreach (object obj in rows)
						{
							DataRow dataRow = (DataRow)obj;
							this._AllSchoolWelcomeAuthority += string.Format("|{0}", dataRow["Id"].ToString());
						}
						string[] array = this._UserSchoolWelcomeAuthority.Split(new char[]
						{
							'|'
						});
						foreach (string text in array)
						{
							if (!string.IsNullOrWhiteSpace(text))
							{
								DataRow[] array3 = moduleTree.Tables[0].Select(string.Format(" ID='{0}'", text));
								if (array3 != null && array3.Length > 0)
								{
									DataRow dataRow2 = array3[0];
									stringBuilder.AppendFormat("<li m=\"{0}\">", dataRow2["Id"].ToString());
									stringBuilder.AppendFormat("<div class=\"box\" m=\"{0}\">", dataRow2["Id"].ToString());
									stringBuilder.AppendFormat("<div class=\"tool\"><span class=\"change\" m=\"{0}\"></span><span class=\"delete\" m=\"{0}\"></span></div>", dataRow2["Id"].ToString());
									if (dataRow2["IsButton"].ToString().ToLower() == "true" && !string.IsNullOrWhiteSpace(dataRow2["ButtonID"].ToString()))
									{
										stringBuilder.AppendFormat("<span class=\"msg-num\" show=\"false\"></span>", new object[0]);
										this._MessageTypes = this._MessageTypes + "|" + dataRow2["ButtonID"].ToString();
									}
									stringBuilder.AppendFormat("<a class=\"boxa\" href=\"{0}\" IsMessage=\"{2}\" MessageType=\"{3}\" target=\"_blank\"  style=\"background-color:{1};\">", new object[]
									{
										(dataRow2["ModuleUrl"].ToString().Trim() == "") ? "javascript:void(0);" : dataRow2["ModuleUrl"].ToString().Trim(),
										dataRow2["ModuleColor"].ToString(),
										dataRow2["IsButton"].ToString().ToLower(),
										dataRow2["ButtonID"].ToString()
									});
									stringBuilder.AppendFormat("<span class=\"text\">{0}</span>", dataRow2["ModuleName"].ToString());
									stringBuilder.AppendFormat("<img class=\"icon\" src=\"{0}\" />", dataRow2["ModuleImg"].ToString());
									stringBuilder.Append("</a>");
									stringBuilder.Append("</div>");
									stringBuilder.Append("</li>");
								}
								else
								{
									this._UserSchoolWelcomeAuthority = this._UserSchoolWelcomeAuthority.Replace("|" + text + "|", "|");
								}
							}
						}
					}
					else
					{
						foreach (object obj2 in rows)
						{
							DataRow dataRow3 = (DataRow)obj2;
							this._AllSchoolWelcomeAuthority += string.Format("|{0}", dataRow3["Id"].ToString());
							if (rows.IndexOf(dataRow3) < 20)
							{
								this._UserSchoolWelcomeAuthority += string.Format("|{0}", dataRow3["Id"].ToString());
								stringBuilder.AppendFormat("<li m=\"{0}\">", dataRow3["Id"].ToString());
								stringBuilder.AppendFormat("<div class=\"box\" m=\"{0}\">", dataRow3["Id"].ToString());
								stringBuilder.AppendFormat("<div class=\"tool\"><span class=\"change\" m=\"{0}\"></span><span class=\"delete\" m=\"{0}\"></span></div>", dataRow3["Id"].ToString());
								if (dataRow3["IsButton"].ToString().ToLower() == "true" && !string.IsNullOrWhiteSpace(dataRow3["ButtonID"].ToString()))
								{
									stringBuilder.AppendFormat("<span class=\"msg-num\" show=\"false\"></span>", new object[0]);
									this._MessageTypes = this._MessageTypes + "|" + dataRow3["ButtonID"].ToString();
								}
								stringBuilder.AppendFormat("<a class=\"boxa\" href=\"{0}\" IsMessage=\"{2}\" MessageType=\"{3}\" target=\"_blank\"  style=\"background-color:{1};\">", new object[]
								{
									(dataRow3["ModuleUrl"].ToString().Trim() == "") ? "javascript:void(0);" : dataRow3["ModuleUrl"].ToString().Trim(),
									dataRow3["ModuleColor"].ToString(),
									dataRow3["IsButton"].ToString().ToLower(),
									dataRow3["ButtonID"].ToString()
								});
								stringBuilder.AppendFormat("<span class=\"text\">{0}</span>", dataRow3["ModuleName"].ToString());
								stringBuilder.AppendFormat("<img class=\"icon\" src=\"{0}\" />", dataRow3["ModuleImg"].ToString());
								stringBuilder.Append("</a>");
								stringBuilder.Append("</div>");
								stringBuilder.Append("</li>");
								if (dataRow3["IsButton"].ToString().ToLower() == "true" && !string.IsNullOrWhiteSpace(dataRow3["ButtonID"].ToString()))
								{
									this._MessageTypes = this._MessageTypes + "|" + dataRow3["ButtonID"].ToString();
								}
							}
						}
					}
					if (!string.IsNullOrWhiteSpace(this._AllSchoolWelcomeAuthority))
					{
						this._AllSchoolWelcomeAuthority += "|";
					}
					if (!flag && !string.IsNullOrWhiteSpace(this._UserSchoolWelcomeAuthority))
					{
						this._UserSchoolWelcomeAuthority += "|";
					}
					if (!string.IsNullOrWhiteSpace(this._MessageTypes))
					{
						this._MessageTypes += "|";
					}
					this._AllSchoolWelcomeAuthority = this._AllSchoolWelcomeAuthority.Replace("||", "|");
					this._UserSchoolWelcomeAuthority = this._UserSchoolWelcomeAuthority.Replace("||", "|");
				}
			}
			else
			{
				this.msgList.Visible = false;
			}
			this.Literal1.Text = stringBuilder.ToString();
		}

		// Token: 0x06000822 RID: 2082 RVA: 0x000B4BAC File Offset: 0x000B2DAC
		private void GetNoticesSchool()
		{
			StringBuilder stringBuilder = new StringBuilder();
			YunEdu.BLL.JC_SchoolNotes jc_SchoolNotes = new YunEdu.BLL.JC_SchoolNotes();
			string text = "1=1 ";
			if (base.modelAreaUser.ColumnPath.Split(new char[]
			{
				'|'
			}).Length > 3)
			{
				text += string.Format("and ((SchoolColumnID={0} and sendtype=1) or (SchoolColumnID={1} and sendtype=2))", base.modelAreaUser.ColumnID, base.modelAreaUser.ColumnPath.Split(new char[]
				{
					'|'
				})[2]);
			}
			else
			{
				text = text + "and sendtype=1 and SchoolColumnID=" + base.modelAreaUser.ColumnID;
			}
			if (base.RoleLevel.Contains(7.ToString()))
			{
				text += " and charindex('3',SendArea)>0";
			}
			else if (base.RoleLevel.Contains(8.ToString()))
			{
				text += " and charindex('2',SendArea)>0";
			}
			else if (base.modelAreaUser.ColumnDepth > 3)
			{
				text += " and charindex('1',SendArea)>0";
			}
			DataSet list = jc_SchoolNotes.GetList(6, text, "NoteDate desc");
			stringBuilder.Append("<ul>");
			if (list != null && list.Tables[0].Rows.Count > 0)
			{
				using (IEnumerator enumerator = list.Tables[0].Rows.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						object obj = enumerator.Current;
						DataRow dataRow = (DataRow)obj;
						stringBuilder.AppendFormat("<li><span>{3}</span><a href=\"javascript:void(0);\" s=\"{1}\" IsMessage=\"true\" MessageType=\"{2}\" tips=\"{4}\" onclick=\"showDialog(this);\"  >{0}</a></li>", new object[]
						{
							StringHelper.CutString(dataRow["NoteTitle"].ToString(), 30),
							dataRow["id"],
							CodeTable.MessageType.gonggao_tongzhi,
							((DateTime)dataRow["NoteDate"]).ToString("yyyy-MM-dd"),
							dataRow["NoteTitle"].ToString()
						});
					}
					goto IL_216;
				}
			}
			stringBuilder.Append("<li>暂无内容</li>");
			IL_216:
			stringBuilder.Append("</ul>");
			this.ltl_Notice_School.Text = stringBuilder.ToString();
		}

		// Token: 0x06000823 RID: 2083 RVA: 0x000B4DFC File Offset: 0x000B2FFC
		private void GetNoticesCounty()
		{
			StringBuilder stringBuilder = new StringBuilder();
			YunEdu.BLL.JC_SchoolNotes jc_SchoolNotes = new YunEdu.BLL.JC_SchoolNotes();
			string strWhere = string.Format("IsEnabled=1 and SchoolColumnID={0} and SendType=2 ", base.modelAreaUser.ColumnPath.Split(new char[]
			{
				'|'
			})[2]);
			DataSet list = jc_SchoolNotes.GetList(6, strWhere, "NoteDate desc");
			stringBuilder.Append("<ul>");
			if (list != null && list.Tables[0].Rows.Count > 0)
			{
				using (IEnumerator enumerator = list.Tables[0].Rows.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						object obj = enumerator.Current;
						DataRow dataRow = (DataRow)obj;
						stringBuilder.AppendFormat("<li><span>{3}</span><a href=\"javascript:void(0);\" s=\"{1}\" IsMessage=\"true\" MessageType=\"{2}\" tips=\"{4}\" onclick=\"showDialog(this);\"  >{0}</a></li>", new object[]
						{
							StringHelper.CutString(dataRow["NoteTitle"].ToString(), 30),
							dataRow["id"],
							CodeTable.MessageType.gonggao_tongzhi,
							((DateTime)dataRow["NoteDate"]).ToString("yyyy-MM-dd"),
							dataRow["NoteTitle"].ToString()
						});
					}
					goto IL_153;
				}
			}
			stringBuilder.Append("<li>暂无内容</li>");
			IL_153:
			stringBuilder.Append("</ul>");
			this.ltl_Notice_County.Text = stringBuilder.ToString();
		}

		// Token: 0x06000824 RID: 2084 RVA: 0x000B4F8C File Offset: 0x000B318C
		private void GetInfos()
		{
			this._UserCName = DESEncrypt.Decrypt(base.Request.Cookies["UserCName"].Value);
			this._Photo = DESEncrypt.Decrypt(base.Request.Cookies["UserPhoto"].Value);
			if (base.RoleLevel.Contains(8.ToString()) || base.RoleLevel.Contains(7.ToString()))
			{
				string sqlstring = "select a.StudentName,a.Photo,c.GradeName,d.ClassName\r\n                                from JC_StudentInfos a \r\n                                left join JC_GradeInfos c on a.GradeID=c.ID\r\n                                left join JC_ClassInfos d on a.ClassID=d.ID\r\n                                where a.ID=@UserId ";
				Guid studentId = new Guid(base.UserId);
				if (!object.Equals(base.StudentId, Guid.Empty))
				{
					studentId = base.StudentId;
				}
				SqlParameter[] array = new SqlParameter[]
				{
					new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16)
				};
				array[0].Value = studentId;
				DataSet dataSet = DbHelperSQL.Query(sqlstring, array, null);
				if (dataSet != null && dataSet.Tables[0].Rows.Count > 0)
				{
					DataRow dataRow = dataSet.Tables[0].Rows[0];
					this._UserCName = dataRow["StudentName"].ToString();
					this._Attribute1 = string.Format("年级：{0}", dataRow["GradeName"].ToString());
					this._Attribute2 = string.Format("班级：{0}", dataRow["ClassName"].ToString());
					return;
				}
				this._UserCName = "未知";
				this._Attribute1 = string.Format("年级：{0}", "未知");
				this._Attribute2 = string.Format("班级：{0}", "未知");
				return;
			}
			else
			{
				string sqlstring2 = "select a.UserPhoto,a.TeachingSubject,c.DictText\r\n                                from UserInfos a\r\n                                left JOIN UserInfos_Teacher b on a.UserID=b.UserID\r\n                                left join Site_Dictionary c on b.PinJobTtileId=c.DictValue and c.DictTypeId=9\r\n                                where a.UserID=@UserId";
				SqlParameter[] array2 = new SqlParameter[]
				{
					new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16)
				};
				array2[0].Value = new Guid(base.UserId);
				DataSet dataSet2 = DbHelperSQL.Query(sqlstring2, array2, null);
				if (dataSet2 != null && dataSet2.Tables[0].Rows.Count > 0)
				{
					DataRow dataRow2 = dataSet2.Tables[0].Rows[0];
					this._Attribute1 = string.Format("学科：{0}", dataRow2["TeachingSubject"].ToString());
					this._Attribute2 = string.Format("职称：{0}", dataRow2["DictText"].ToString());
					return;
				}
				this._Attribute1 = string.Format("学科：{0}", "未知");
				this._Attribute2 = string.Format("职称：{0}", "未知");
				return;
			}
		}

		// Token: 0x06000825 RID: 2085 RVA: 0x000B5238 File Offset: 0x000B3438
		protected void btnSelectStudent_Click(object sender, EventArgs e)
		{
			HttpCookie httpCookie = new HttpCookie("StudentId");
			httpCookie.Value = DESEncrypt.Encrypt(this.ddlStudentList.SelectedValue);
			httpCookie.Expires = DateTime.Now.AddHours(20.0);
			base.Response.Cookies.Add(httpCookie);
			base.Response.Redirect(base.Request.Url.ToString());
		}

		// Token: 0x04000F4D RID: 3917
		public string _pageTitle = string.Empty;

		// Token: 0x04000F4E RID: 3918
		public string _favicon = string.Empty;

		// Token: 0x04000F4F RID: 3919
		public string _isOpenSetUserName = "false";

		// Token: 0x04000F50 RID: 3920
		public string _isNeedChangePwd = "false";

		// Token: 0x04000F51 RID: 3921
		public string _isOpenSelectChild = "false";

		// Token: 0x04000F52 RID: 3922
		private string _areaTempName = "";

		// Token: 0x04000F53 RID: 3923
		private int _columnId;

		// Token: 0x04000F54 RID: 3924
		public string _AllSchoolWelcomeAuthority = "";

		// Token: 0x04000F55 RID: 3925
		public string _UserSchoolWelcomeAuthority = "";

		// Token: 0x04000F56 RID: 3926
		public string _UserCName = "";

		// Token: 0x04000F57 RID: 3927
		public string _Attribute1 = "";

		// Token: 0x04000F58 RID: 3928
		public string _Attribute2 = "";

		// Token: 0x04000F59 RID: 3929
		public string _Photo = "";

		// Token: 0x04000F5A RID: 3930
		public string _ShowCountyNotice = "display:;";

		// Token: 0x04000F5B RID: 3931
		public string _UserId;

		// Token: 0x04000F5C RID: 3932
		public string _SchoolColumnId;

		// Token: 0x04000F5D RID: 3933
		public string _SchoolColumnPath;

		// Token: 0x04000F5E RID: 3934
		public string _MessageTypes = "";

		// Token: 0x04000F5F RID: 3935
		private bool _isShowCountyNotice = true;

		// Token: 0x04000F60 RID: 3936
		private string _strWhere = "";

		// Token: 0x04000F61 RID: 3937
		private string _domain = "AFE64E7388CD73268CBAF94F1611526B0EAE2924A00A0553";

		// Token: 0x04000F62 RID: 3938
		protected Literal ltl_schoolname;

		// Token: 0x04000F63 RID: 3939
		protected Literal ltl_welcome;

		// Token: 0x04000F64 RID: 3940
		protected HtmlGenericControl msgList;

		// Token: 0x04000F65 RID: 3941
		protected Literal Literal1;

		// Token: 0x04000F66 RID: 3942
		protected Literal ltl_Notice_School;

		// Token: 0x04000F67 RID: 3943
		protected Literal ltl_Notice_County;

		// Token: 0x04000F68 RID: 3944
		protected HtmlForm form1;

		// Token: 0x04000F69 RID: 3945
		protected DropDownList ddlStudentList;

		// Token: 0x04000F6A RID: 3946
		protected Button btnSelectStudent;
	}
}
