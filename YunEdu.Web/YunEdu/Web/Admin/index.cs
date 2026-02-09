using System;
using System.Collections;
using System.Data;
using System.IO;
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
using YunEdu.Model;

namespace YunEdu.Web.Admin
{
	// Token: 0x02000051 RID: 81
	public class index : AdminCommonJC
	{
		// Token: 0x060001C3 RID: 451 RVA: 0x0001C4A0 File Offset: 0x0001A6A0
		protected void Page_Load(object sender, EventArgs e)
		{
			this._domain = DESEncrypt.Encrypt(base.Request.Url.Authority.ToLower(), "Xue@Yun%66");
			if (!base.IsPostBack && !this.CheckFamilyChild())
			{
				this.InitPageView();
				this.BindItems();
				this.ValidatePwd();
				this.ValidateUserName();
				if (base.User.Identity.IsAuthenticated)
				{
					this._UserId = base.UserId;
					this._SchoolColumnId = base.modelAreaUser.ColumnID.ToString();
					this._SchoolColumnPath = base.modelAreaUser.ColumnPath.ToString();
					this._userPhotoURL = DESEncrypt.Decrypt(base.Request.Cookies["UserPhoto"].Value);
					this._userCName = DESEncrypt.Decrypt(base.Request.Cookies["UserCName"].Value);
					this._userRolesDescription = DESEncrypt.Decrypt(base.Request.Cookies["RolesDescription"].Value);
					if (base.RoleLevel.Contains(1.ToString()) || base.RoleLevel.Contains(2.ToString()) || base.RoleLevel.Contains(3.ToString()))
					{
						this._isSchool = false;
						this.GetMyFeedback();
						this.GetNoticesPop();
						this.GetNoticesCounty();
					}
					else
					{
						this.GetMyFeedback();
						this.GetNoticesPop();
						this.GetNoticesSchool();
						if (this._isShowCountyNotice)
						{
							this.GetNoticesCountyBySchool();
						}
					}
				}
			}
			this.ltl_title.Text = "智慧校园";
			if (!string.IsNullOrEmpty(base.Request.QueryString["AreaName"]))
			{
				this._areaName = DESEncrypt.Decrypt(base.Request.QueryString["AreaName"].ToString());
			}
			if (string.IsNullOrEmpty(this._areaName))
			{
				this._areaName = base.modelAreaUser.AreaName;
			}
			if (base.RoleLevel.Contains(1.ToString()) || base.RoleLevel.Contains(2.ToString()) || base.RoleLevel.Contains(3.ToString()))
			{
				this.ltl_title.Text = string.Format("{0}管理平台", this._areaName);
				this._pageTitle = string.Format("{0}管理平台", this._areaName);
				return;
			}
			if (base.RoleLevel.Contains(4.ToString()) || base.RoleLevel.Contains(6.ToString()))
			{
				YunEdu.BLL.JC_NotePop jc_NotePop = new YunEdu.BLL.JC_NotePop();
				YunEdu.BLL.JC_NotePopRead jc_NotePopRead = new YunEdu.BLL.JC_NotePopRead();
				YunEdu.Model.JC_NotePop enabled = jc_NotePop.GetEnabled(base.modelAreaUser.ParentID.Value);
				if (enabled != null)
				{
					string[] first = enabled.RoleLevels.Split(new char[]
					{
						','
					});
					if (first.Intersect(base.RoleLevel).Count<string>() > 0 && !jc_NotePopRead.IsReaded(new Guid(base.UserId), enabled.Id))
					{
						this._isNeedOpenNotePop = "true";
					}
				}
			}
			this.ltl_title.Text = string.Format("{0}智慧校园", this._areaName);
			this._pageTitle = string.Format("{0}智慧校园", this._areaName);
			if (this._columnId.ToString() == base.modelAreaUser.ColumnID.ToString() && !string.IsNullOrEmpty(this._areaTempName))
			{
				this.ltl_title.Text = string.Format("<p style=\"line-height:82px;padding:0;\">{0}</p>", this._areaTempName);
				this._pageTitle = this._areaTempName;
			}
		}

		// Token: 0x060001C4 RID: 452 RVA: 0x0001C860 File Offset: 0x0001AA60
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
					this._columnId = int.Parse(xmlNode.Attributes["id"].Value);
					this._columnPath = xmlNode.Attributes["path"].Value;
					string value = xmlNode.Attributes["name"].Value;
					if (string.IsNullOrEmpty(value))
					{
						this._pageTitle = "学云教育云平台";
					}
					else
					{
						this._pageTitle = value;
					}
					if (this._columnId.ToString() == base.modelAreaUser.ColumnID.ToString())
					{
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

		// Token: 0x060001C5 RID: 453 RVA: 0x0001CA24 File Offset: 0x0001AC24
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

		// Token: 0x060001C6 RID: 454 RVA: 0x0001CAD0 File Offset: 0x0001ACD0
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

		// Token: 0x060001C7 RID: 455 RVA: 0x0001CBE0 File Offset: 0x0001ADE0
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

		// Token: 0x060001C8 RID: 456 RVA: 0x0001CC4C File Offset: 0x0001AE4C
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

		// Token: 0x060001C9 RID: 457 RVA: 0x0001CD04 File Offset: 0x0001AF04
		private void ShowMsg(string title, string content, bool isLogout)
		{
			if (isLogout)
			{
				MessageBox.ResponseScript(this, string.Format("layer.open({{\r\n                    type: 0,\r\n                    title: '{0}',\r\n                    shadeClose: false,\r\n                    closeBtn: false,\r\n                    btn:['知道了'],\r\n                    yes: function(index, layero){{\r\n                            window.location.href='/admin/loginout.aspx';\r\n                    }},\r\n                    anim:5,\r\n                    shade:[1,'#458ACB'],\r\n                    offset: '80px',\r\n                    zIndex:{1},\r\n                    content: '{2}'\r\n                }});", title, DateTime.Now.ToString("yyyyMMdd"), content));
				return;
			}
			MessageBox.ResponseScript(this, string.Format("layer.open({{\r\n                    type: 0,\r\n                    title: '{0}',\r\n                    shadeClose: false,\r\n                    closeBtn: false,\r\n                    btn:'知道了',\r\n                    anim:5,\r\n                    shade:[1,'#458ACB'],\r\n                    offset: '80px',\r\n                    zIndex:{1},\r\n                    content: '{2}'\r\n                }});", title, DateTime.Now.ToString("yyyyMMdd"), content));
		}

		// Token: 0x060001CA RID: 458 RVA: 0x0001CD60 File Offset: 0x0001AF60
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

		// Token: 0x060001CB RID: 459 RVA: 0x0001CE3C File Offset: 0x0001B03C
		private void ValidateUserName()
		{
			YunEdu.BLL.aspnet_Membership aspnet_Membership = new YunEdu.BLL.aspnet_Membership();
			YunEdu.Model.aspnet_Membership model = aspnet_Membership.GetModel(new Guid(base.UserId));
			if (string.IsNullOrEmpty(model.AliasAccount))
			{
				this._isOpenSetUserName = "true";
			}
		}

		// Token: 0x060001CC RID: 460 RVA: 0x0001CE7C File Offset: 0x0001B07C
		private void ValidatePwd()
		{
			YunEdu.BLL.aspnet_Membership aspnet_Membership = new YunEdu.BLL.aspnet_Membership();
			if (aspnet_Membership.ValidatePwd(new Guid(base.UserId)))
			{
				this._isNeedChangePwd = "true";
			}
		}

		// Token: 0x060001CD RID: 461 RVA: 0x0001CEB0 File Offset: 0x0001B0B0
		private void BindItems()
		{
			StringBuilder stringBuilder = new StringBuilder();
			StringBuilder stringBuilder2 = new StringBuilder();
			YunEdu.BLL.aspnet_RolesAuthority aspnet_RolesAuthority = new YunEdu.BLL.aspnet_RolesAuthority();
			string roleWellcomeByUser = aspnet_RolesAuthority.GetRoleWellcomeByUser(new Guid(base.UserId), base.modelAreaUser.ColumnPath, CodeTable.ModuleType.AppMenu);
			if (!string.IsNullOrEmpty(roleWellcomeByUser))
			{
				YunEdu.BLL.aspnet_UsersAuthority aspnet_UsersAuthority = new YunEdu.BLL.aspnet_UsersAuthority();
				YunEdu.BLL.aspnet_Applications aspnet_Applications = new YunEdu.BLL.aspnet_Applications();
				bool flag = false;
				DataSet list = aspnet_UsersAuthority.GetList(string.Format("  UserId='{0}' ", base.UserId));
				if (list != null && list.Tables[0].Rows.Count > 0)
				{
					flag = true;
					this._UserSchoolWelcomeAuthority = list.Tables[0].Rows[0]["AppStr"].ToString();
				}
				int columnID = base.modelAreaUser.ColumnID;
				this._strWhere = string.Format(" isnull(convert(nvarchar(36),ParentId),'')='' and  IsEnable=1 and charindex('|'+AppCode+'|', '{0}')>0 ", roleWellcomeByUser);
				DataSet treeList = aspnet_Applications.GetTreeList(this._strWhere);
				if (treeList != null && treeList.Tables[0].Rows.Count > 0)
				{
					DataRowCollection rows = treeList.Tables[0].Rows;
					if (flag)
					{
						foreach (object obj in rows)
						{
							DataRow dataRow = (DataRow)obj;
							this._AllSchoolWelcomeAuthority += string.Format("|{0}", dataRow["AppCode"].ToString());
							if (!this._UserSchoolWelcomeAuthority.Contains(dataRow["AppCode"].ToString() + "|"))
							{
								this._UserSchoolWelcomeAuthority = this._UserSchoolWelcomeAuthority + dataRow["AppCode"].ToString() + "|";
							}
						}
						string[] array = this._UserSchoolWelcomeAuthority.Split(new char[]
						{
							'|'
						});
						foreach (string text in array)
						{
							if (!string.IsNullOrWhiteSpace(text))
							{
								DataRow[] array3 = treeList.Tables[0].Select(string.Format(" AppCode='{0}'", text));
								if (array3 != null && array3.Length > 0)
								{
									DataRow dataRow2 = array3[0];
									stringBuilder.AppendFormat("<li m=\"{0}\">", dataRow2["AppCode"].ToString());
									stringBuilder.AppendFormat("<div class=\"box\" m=\"{0}\">", dataRow2["AppCode"].ToString());
									stringBuilder.AppendFormat("<div class=\"tool\"><span class=\"change\" m=\"{0}\"></span><span class=\"delete\" m=\"{0}\"></span></div>", dataRow2["AppCode"].ToString());
									if (string.IsNullOrWhiteSpace(dataRow2["AppUrl"].ToString()))
									{
										if (dataRow2["IsSystem"].ToString() == "False")
										{
											stringBuilder.AppendFormat("<a class=\"boxa\" href=\"javascript:void(0);\" s=\"#{0}\"  onclick=\"showSecondLayer(this);\"  >", dataRow2["AppCode"].ToString());
											this._strWhere = string.Format(" ParentId='{1}' and  IsEnable=1 and charindex('|'+AppCode+'|', '{0}')>0 ", roleWellcomeByUser, dataRow2["id"].ToString());
											DataRowCollection rows2 = aspnet_Applications.GetTreeList(this._strWhere).Tables[0].Rows;
											stringBuilder2.AppendFormat("<div id='{0}' class=\"SecondMenu\">", dataRow2["AppCode"].ToString());
											foreach (object obj2 in rows2)
											{
												DataRow dataRow3 = (DataRow)obj2;
												string text2 = dataRow3["AppIcon"].ToString();
												if (string.IsNullOrWhiteSpace(text2))
												{
													text2 = "/admin/images/icons/APP/default.png";
												}
												else if (!File.Exists(base.Server.MapPath(text2)))
												{
													text2 = "/admin/images/icons/APP/default.png";
												}
												stringBuilder2.AppendFormat("<a class=\"sbox\" href=\"{0}\"  target=\"_blank\"  >", (dataRow3["IsSystem"].ToString() == "False") ? "javascript:void(0);" : string.Format("manage.aspx?id={0}", DESEncrypt.Encrypt(dataRow3["id"].ToString())));
												stringBuilder2.AppendFormat("<img class=\"icon\" src=\"{0}\" />", text2);
												stringBuilder2.AppendFormat("<span class=\"text\">{0}</span>", dataRow3["name"].ToString());
												stringBuilder2.Append("</a>");
											}
											stringBuilder2.Append("</div>");
										}
										else
										{
											stringBuilder.AppendFormat("<a class=\"boxa\" href=\"{0}\"  target=\"_blank\"  >", (dataRow2["IsSystem"].ToString() == "False") ? "javascript:void(0);" : string.Format("manage.aspx?id={0}", DESEncrypt.Encrypt(dataRow2["id"].ToString())));
										}
									}
									else
									{
										stringBuilder.AppendFormat("<a class=\"boxa\" href=\"{0}\"  target=\"_blank\"  >", dataRow2["AppUrl"].ToString());
									}
									string text3 = dataRow2["AppIcon"].ToString();
									if (string.IsNullOrWhiteSpace(text3))
									{
										text3 = "/admin/images/icons/APP/default.png";
									}
									else if (!File.Exists(base.Server.MapPath(text3)))
									{
										text3 = "/admin/images/icons/APP/default.png";
									}
									stringBuilder.AppendFormat("<img class=\"icon\" src=\"{0}\" />", text3);
									stringBuilder.AppendFormat("<span class=\"text\">{0}</span>", dataRow2["name"].ToString());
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
						foreach (object obj3 in rows)
						{
							DataRow dataRow4 = (DataRow)obj3;
							this._AllSchoolWelcomeAuthority += string.Format("|{0}", dataRow4["AppCode"].ToString());
							stringBuilder.AppendFormat("<li m=\"{0}\">", dataRow4["AppCode"].ToString());
							stringBuilder.AppendFormat("<div class=\"box\" m=\"{0}\">", dataRow4["AppCode"].ToString());
							stringBuilder.AppendFormat("<div class=\"tool\"><span class=\"change\" m=\"{0}\"></span><span class=\"delete\" m=\"{0}\"></span></div>", dataRow4["AppCode"].ToString());
							if (string.IsNullOrWhiteSpace(dataRow4["AppUrl"].ToString()))
							{
								if (dataRow4["IsSystem"].ToString() == "False")
								{
									stringBuilder.AppendFormat("<a class=\"boxa\" href=\"javascript:void(0);\" s=\"#{0}\"  onclick=\"showSecondLayer(this);\"  >", dataRow4["AppCode"].ToString());
									this._strWhere = string.Format(" ParentId='{1}' and  IsEnable=1 and charindex('|'+AppCode+'|', '{0}')>0 ", roleWellcomeByUser, dataRow4["id"].ToString());
									DataRowCollection rows3 = aspnet_Applications.GetTreeList(this._strWhere).Tables[0].Rows;
									stringBuilder2.AppendFormat("<div id='{0}' class=\"SecondMenu\">", dataRow4["AppCode"].ToString());
									foreach (object obj4 in rows3)
									{
										DataRow dataRow5 = (DataRow)obj4;
										this._AllSchoolWelcomeAuthority += string.Format("|{0}", dataRow5["AppCode"].ToString());
										string text4 = dataRow5["AppIcon"].ToString();
										if (string.IsNullOrWhiteSpace(text4))
										{
											text4 = "/admin/images/icons/APP/default.png";
										}
										else if (!File.Exists(base.Server.MapPath(text4)))
										{
											text4 = "/admin/images/icons/APP/default.png";
										}
										stringBuilder2.AppendFormat("<a class=\"sbox\" href=\"{0}\"  target=\"_blank\"  >", (dataRow5["IsSystem"].ToString() == "False") ? "javascript:void(0);" : string.Format("manage.aspx?id={0}", DESEncrypt.Encrypt(dataRow5["id"].ToString())));
										stringBuilder2.AppendFormat("<img class=\"icon\" src=\"{0}\" />", text4);
										stringBuilder2.AppendFormat("<span class=\"text\">{0}</span>", dataRow5["name"].ToString());
										stringBuilder2.Append("</a>");
									}
									stringBuilder2.Append("</div>");
								}
								else
								{
									stringBuilder.AppendFormat("<a class=\"boxa\" href=\"{0}\"  target=\"_blank\"  >", (dataRow4["IsSystem"].ToString() == "False") ? "javascript:void(0);" : string.Format("manage.aspx?id={0}", DESEncrypt.Encrypt(dataRow4["id"].ToString())));
								}
							}
							else
							{
								stringBuilder.AppendFormat("<a class=\"boxa\" href=\"{0}\"  target=\"_blank\"  >", dataRow4["AppUrl"].ToString());
							}
							string text5 = dataRow4["AppIcon"].ToString();
							if (string.IsNullOrWhiteSpace(text5))
							{
								text5 = "/admin/images/icons/APP/default.png";
							}
							else if (!File.Exists(base.Server.MapPath(text5)))
							{
								text5 = "/admin/images/icons/APP/default.png";
							}
							stringBuilder.AppendFormat("<img class=\"icon\" src=\"{0}\" />", text5);
							stringBuilder.AppendFormat("<span class=\"text\">{0}</span>", dataRow4["name"].ToString());
							stringBuilder.Append("</a>");
							stringBuilder.Append("</div>");
							stringBuilder.Append("</li>");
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
			this.ltl_items.Text = stringBuilder.ToString();
			this.ltl_items_sec.Text = stringBuilder2.ToString();
		}

		// Token: 0x060001CE RID: 462 RVA: 0x0001D948 File Offset: 0x0001BB48
		private void GetNoticesPop()
		{
			StringBuilder stringBuilder = new StringBuilder();
			YunEdu.BLL.JC_NotePop jc_NotePop = new YunEdu.BLL.JC_NotePop();
			string text = string.Format(" '|{0}|'  like '|'+ColumnPath+'|%'    and   ( 1=2  ", base.modelAreaUser.ColumnPath);
			foreach (string text2 in base.RoleLevel)
			{
				if (!string.IsNullOrWhiteSpace(text2))
				{
					text += string.Format(" or charindex('|{0}|','|'+RoleLevels+'|')>0 ", text2);
				}
			}
			text += ") ";
			DataSet list = jc_NotePop.GetList(12, text, "CreateTime desc");
			stringBuilder.Append("<ul class=\"note-list\">");
			if (list != null && list.Tables[0].Rows.Count > 0)
			{
				using (IEnumerator enumerator = list.Tables[0].Rows.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						object obj = enumerator.Current;
						DataRow dataRow = (DataRow)obj;
						stringBuilder.AppendFormat("<li><span>【{2}】</span><a href=\"javascript:void(0);\" s=\"{1}\" tips=\"{3}\" onclick=\"showNotePopById(this);\"  >{0}</a></li>", new object[]
						{
							StringHelper.CutString(dataRow["title"].ToString(), 30),
							dataRow["id"],
							((DateTime)dataRow["CreateTime"]).ToString("yyyy-MM-dd"),
							dataRow["title"].ToString()
						});
					}
					goto IL_17E;
				}
			}
			stringBuilder.Append("<li>暂无消息</li>");
			IL_17E:
			stringBuilder.Append("</ul>");
			this.ltl_msg_pop.Text = stringBuilder.ToString();
		}

		// Token: 0x060001CF RID: 463 RVA: 0x0001DB00 File Offset: 0x0001BD00
		private void GetMyFeedback()
		{
			StringBuilder stringBuilder = new StringBuilder();
			YunEdu.BLL.aspnet_Feedback aspnet_Feedback = new YunEdu.BLL.aspnet_Feedback();
			string strWhere = string.Format(" UserId='{0}'  ", base.UserId);
			DataSet list = aspnet_Feedback.GetList(0, strWhere, "PostDate desc");
			stringBuilder.Append("<ul class=\"note-list\">");
			if (list != null && list.Tables[0].Rows.Count > 0)
			{
				using (IEnumerator enumerator = list.Tables[0].Rows.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						object obj = enumerator.Current;
						DataRow dataRow = (DataRow)obj;
						stringBuilder.AppendFormat("<li><a href=\"javascript:void(0);\" s=\"{2}\" onclick=\"showFeedback(this);\"  >{0} 我对“{1}”的反馈 【{3}】</a></li>", new object[]
						{
							((DateTime)dataRow["PostDate"]).ToString("yyyy-MM-dd"),
							dataRow["AppName"].ToString().Contains("系统") ? dataRow["AppName"].ToString() : (dataRow["AppName"].ToString() + "系统"),
							dataRow["id"].ToString(),
							dataRow["feedbackStatus"].ToString()
						});
					}
					goto IL_165;
				}
			}
			stringBuilder.Append("<li>暂无反馈</li>");
			IL_165:
			stringBuilder.Append("</ul>");
			this.ltl_msg_feedback.Text = stringBuilder.ToString();
		}

		// Token: 0x060001D0 RID: 464 RVA: 0x0001DCA0 File Offset: 0x0001BEA0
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
			stringBuilder.Append("<ul class=\"note-list\">");
			if (list != null && list.Tables[0].Rows.Count > 0)
			{
				using (IEnumerator enumerator = list.Tables[0].Rows.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						object obj = enumerator.Current;
						DataRow dataRow = (DataRow)obj;
						stringBuilder.AppendFormat("<li><span>【{3}】</span><a href=\"javascript:void(0);\" s=\"{1}\" IsMessage=\"true\" MessageType=\"{2}\" tips=\"{4}\" onclick=\"showNote(this);\"  >{0}</a></li>", new object[]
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
			this.ltl_msg_school.Text = stringBuilder.ToString();
		}

		// Token: 0x060001D1 RID: 465 RVA: 0x0001DEF0 File Offset: 0x0001C0F0
		private void GetNoticesCountyBySchool()
		{
			StringBuilder stringBuilder = new StringBuilder();
			YunEdu.BLL.JC_SchoolNotes jc_SchoolNotes = new YunEdu.BLL.JC_SchoolNotes();
			string strWhere = string.Format("IsEnabled=1 and SchoolColumnID={0} and SendType=2 ", base.modelAreaUser.ColumnPath.Split(new char[]
			{
				'|'
			})[2]);
			DataSet list = jc_SchoolNotes.GetList(6, strWhere, "NoteDate desc");
			stringBuilder.Append("<ul class=\"note-list\">");
			if (list != null && list.Tables[0].Rows.Count > 0)
			{
				using (IEnumerator enumerator = list.Tables[0].Rows.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						object obj = enumerator.Current;
						DataRow dataRow = (DataRow)obj;
						stringBuilder.AppendFormat("<li><span>【{3}】</span><a href=\"javascript:void(0);\" s=\"{1}\" IsMessage=\"true\" MessageType=\"{2}\" tips=\"{4}\" onclick=\"showNote(this);\"  >{0}</a></li>", new object[]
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
			this.ltl_msg_county.Text = stringBuilder.ToString();
		}

		// Token: 0x060001D2 RID: 466 RVA: 0x0001E080 File Offset: 0x0001C280
		private void GetNoticesCounty()
		{
			StringBuilder stringBuilder = new StringBuilder();
			YunEdu.BLL.JC_SchoolNotes jc_SchoolNotes = new YunEdu.BLL.JC_SchoolNotes();
			string strWhere = string.Format("IsEnabled=1 and SchoolColumnID={0} and SendType=2 ", base.modelAreaUser.ColumnID);
			DataSet list = jc_SchoolNotes.GetList(6, strWhere, "NoteDate desc");
			stringBuilder.Append("<ul class=\"note-list\">");
			if (list != null && list.Tables[0].Rows.Count > 0)
			{
				using (IEnumerator enumerator = list.Tables[0].Rows.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						object obj = enumerator.Current;
						DataRow dataRow = (DataRow)obj;
						stringBuilder.AppendFormat("<li><span>【{3}】</span><a href=\"javascript:void(0);\" s=\"{1}\" IsMessage=\"true\" MessageType=\"{2}\" tips=\"{4}\" onclick=\"showNote(this);\"  >{0}</a></li>", new object[]
						{
							StringHelper.CutString(dataRow["NoteTitle"].ToString(), 30),
							dataRow["id"],
							CodeTable.MessageType.gonggao_tongzhi,
							((DateTime)dataRow["NoteDate"]).ToString("yyyy-MM-dd"),
							dataRow["NoteTitle"].ToString()
						});
					}
					goto IL_141;
				}
			}
			stringBuilder.Append("<li>暂无内容</li>");
			IL_141:
			stringBuilder.Append("</ul>");
			this.ltl_msg_county.Text = stringBuilder.ToString();
		}

		// Token: 0x060001D3 RID: 467 RVA: 0x0001E1FC File Offset: 0x0001C3FC
		protected void btnSelectStudent_Click(object sender, EventArgs e)
		{
			HttpCookie httpCookie = new HttpCookie("StudentId");
			httpCookie.Value = DESEncrypt.Encrypt(this.ddlStudentList.SelectedValue);
			httpCookie.Expires = DateTime.Now.AddHours(20.0);
			base.Response.Cookies.Add(httpCookie);
			base.Response.Redirect(base.Request.Url.ToString());
		}

		// Token: 0x0400032D RID: 813
		public string _welcomeLogoPic = string.Empty;

		// Token: 0x0400032E RID: 814
		public string _pageTitle = string.Empty;

		// Token: 0x0400032F RID: 815
		public string _favicon = string.Empty;

		// Token: 0x04000330 RID: 816
		public string _isOpenSetUserName = "false";

		// Token: 0x04000331 RID: 817
		public string _isNeedChangePwd = "false";

		// Token: 0x04000332 RID: 818
		public string _isNeedOpenNotePop = "false";

		// Token: 0x04000333 RID: 819
		public string _isOpenSelectChild = "false";

		// Token: 0x04000334 RID: 820
		public bool _isSchool = true;

		// Token: 0x04000335 RID: 821
		private bool _isShowCountyNotice = true;

		// Token: 0x04000336 RID: 822
		private string _strWhere = "";

		// Token: 0x04000337 RID: 823
		private string _columnPath = "";

		// Token: 0x04000338 RID: 824
		private int _columnId;

		// Token: 0x04000339 RID: 825
		public string _AllSchoolWelcomeAuthority = "";

		// Token: 0x0400033A RID: 826
		public string _UserSchoolWelcomeAuthority = "";

		// Token: 0x0400033B RID: 827
		public string _UserId;

		// Token: 0x0400033C RID: 828
		public string _AppId;

		// Token: 0x0400033D RID: 829
		public string _SchoolColumnId;

		// Token: 0x0400033E RID: 830
		public string _SchoolColumnPath;

		// Token: 0x0400033F RID: 831
		public string _MessageTypes = "";

		// Token: 0x04000340 RID: 832
		private string _areaName = "";

		// Token: 0x04000341 RID: 833
		private string _areaTempName = "";

		// Token: 0x04000342 RID: 834
		public string _userPhotoURL = "/admin/images/photo_default.png";

		// Token: 0x04000343 RID: 835
		public string _userCName = "";

		// Token: 0x04000344 RID: 836
		public string _userRolesDescription = "";

		// Token: 0x04000345 RID: 837
		private string _domain = "AFE64E7388CD73268CBAF94F1611526B0EAE2924A00A0553";

		// Token: 0x04000346 RID: 838
		protected Literal ltl_title;

		// Token: 0x04000347 RID: 839
		protected Literal ltl_items;

		// Token: 0x04000348 RID: 840
		protected Literal ltl_items_sec;

		// Token: 0x04000349 RID: 841
		protected Literal ltl_msg_school;

		// Token: 0x0400034A RID: 842
		protected Literal ltl_msg_county;

		// Token: 0x0400034B RID: 843
		protected Literal ltl_msg_pop;

		// Token: 0x0400034C RID: 844
		protected Literal ltl_msg_feedback;

		// Token: 0x0400034D RID: 845
		protected HtmlForm form1;

		// Token: 0x0400034E RID: 846
		protected DropDownList ddlStudentList;

		// Token: 0x0400034F RID: 847
		protected Button btnSelectStudent;
	}
}
