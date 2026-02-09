using System;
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

namespace ECB.PC.Web.Admin
{
	// Token: 0x020000B2 RID: 178
	public class index : AdminCommonJC
	{
		// Token: 0x060004C3 RID: 1219 RVA: 0x0006B1C4 File Offset: 0x000693C4
		protected void Page_Load(object sender, EventArgs e)
		{
			this._domain = DESEncrypt.Encrypt(base.Request.Url.Authority.ToLower(), "Xue@Yun%66");
			bool flag = !base.IsPostBack;
			if (flag)
			{
				bool flag2 = !this.CheckFamilyChild();
				if (flag2)
				{
					this.InitPageView();
					this.BindItems();
					this.ValidatePwd();
					this.ValidateUserName();
					bool isAuthenticated = base.User.Identity.IsAuthenticated;
					if (isAuthenticated)
					{
						this._UserId = base.UserId;
						this._SchoolColumnId = base.modelAreaUser.ColumnID.ToString();
						this._SchoolColumnPath = base.modelAreaUser.ColumnPath.ToString();
						this._userPhotoURL = DESEncrypt.Decrypt(base.Request.Cookies["UserPhoto"].Value);
						this._userCName = DESEncrypt.Decrypt(base.Request.Cookies["UserCName"].Value);
						this._userRolesDescription = DESEncrypt.Decrypt(base.Request.Cookies["RolesDescription"].Value);
						bool flag3 = base.RoleLevel.Contains(1.ToString()) || base.RoleLevel.Contains(2.ToString()) || base.RoleLevel.Contains(3.ToString());
						if (flag3)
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
							bool isShowCountyNotice = this._isShowCountyNotice;
							if (isShowCountyNotice)
							{
								this.GetNoticesCountyBySchool();
							}
						}
					}
				}
			}
			this.ltl_title.Text = "智慧班牌";
			bool flag4 = !string.IsNullOrEmpty(base.Request.QueryString["AreaName"]);
			if (flag4)
			{
				this._areaName = DESEncrypt.Decrypt(base.Request.QueryString["AreaName"].ToString());
			}
			bool flag5 = string.IsNullOrEmpty(this._areaName);
			if (flag5)
			{
				this._areaName = base.modelAreaUser.AreaName;
			}
			bool flag6 = base.RoleLevel.Contains(1.ToString()) || base.RoleLevel.Contains(2.ToString()) || base.RoleLevel.Contains(3.ToString());
			if (flag6)
			{
				this.ltl_title.Text = string.Format("{0}管理平台", this._areaName);
				this._pageTitle = string.Format("{0}管理平台", this._areaName);
			}
			else
			{
				bool flag7 = base.RoleLevel.Contains(4.ToString()) || base.RoleLevel.Contains(6.ToString());
				if (flag7)
				{
					YunEdu.BLL.JC_NotePop jc_NotePop = new YunEdu.BLL.JC_NotePop();
					YunEdu.BLL.JC_NotePopRead jc_NotePopRead = new YunEdu.BLL.JC_NotePopRead();
					YunEdu.Model.JC_NotePop enabled = jc_NotePop.GetEnabled(base.modelAreaUser.ParentID.Value);
					bool flag8 = enabled != null;
					if (flag8)
					{
						string[] first = enabled.RoleLevels.Split(new char[]
						{
							','
						});
						bool flag9 = first.Intersect(base.RoleLevel).Count<string>() > 0;
						if (flag9)
						{
							bool flag10 = !jc_NotePopRead.IsReaded(new Guid(base.UserId), enabled.Id);
							if (flag10)
							{
								this._isNeedOpenNotePop = "true";
							}
						}
					}
				}
				this.ltl_title.Text = string.Format("{0}智慧班牌", this._areaName);
				this._pageTitle = string.Format("{0}智慧班牌", this._areaName);
				bool flag11 = this._columnId.ToString() == base.modelAreaUser.ColumnID.ToString();
				if (flag11)
				{
					bool flag12 = !string.IsNullOrEmpty(this._areaTempName);
					if (flag12)
					{
						this.ltl_title.Text = string.Format("<p style=\"line-height:82px;padding:0;\">{0}</p>", this._areaTempName);
						this._pageTitle = this._areaTempName;
					}
				}
			}
		}

		// Token: 0x060004C4 RID: 1220 RVA: 0x0006B600 File Offset: 0x00069800
		private void InitPageView()
		{
			XmlDocument xmlDocument = new XmlDocument();
			xmlDocument.Load(base.Server.MapPath("/config/site.config.xml"));
			bool flag = xmlDocument != null;
			if (flag)
			{
				XmlNode xmlNode = xmlDocument.SelectSingleNode(string.Format("/config/Area[@domain='{0}']", this._domain));
				bool flag2 = xmlNode == null;
				if (flag2)
				{
					xmlNode = xmlDocument.SelectSingleNode(string.Format("/config/Area[@configId='{0}']", "00000000-0000-0000-0000-000000000000"));
				}
				bool flag3 = xmlNode != null;
				if (flag3)
				{
					this._columnId = int.Parse(xmlNode.Attributes["id"].Value);
					this._columnPath = xmlNode.Attributes["path"].Value;
					string value = xmlNode.Attributes["name"].Value;
					bool flag4 = string.IsNullOrEmpty(value);
					if (flag4)
					{
						this._pageTitle = "学云教育云平台";
					}
					else
					{
						this._pageTitle = value;
					}
					bool flag5 = this._columnId.ToString() == base.modelAreaUser.ColumnID.ToString();
					if (flag5)
					{
						this._isShowCountyNotice = false;
					}
					foreach (object obj in xmlNode)
					{
						XmlNode xmlNode2 = (XmlNode)obj;
						bool flag6 = xmlNode2.Name == "browser";
						if (flag6)
						{
							foreach (object obj2 in xmlNode2.ChildNodes)
							{
								XmlNode xmlNode3 = (XmlNode)obj2;
								bool flag7 = xmlNode3.Name == "ico";
								if (flag7)
								{
									this._favicon = xmlNode3.InnerText;
								}
							}
						}
					}
				}
			}
		}

		// Token: 0x060004C5 RID: 1221 RVA: 0x0006B804 File Offset: 0x00069A04
		private void CheckRegisterCode()
		{
			try
			{
				YunEdu.BLL.JC_Config jc_Config = new YunEdu.BLL.JC_Config();
				YunEdu.Model.JC_Config model = jc_Config.GetModel(base.modelAreaUser.ColumnID, this._domain);
				bool flag = model != null;
				if (flag)
				{
					this.CheckRegisterCode(model);
				}
				else
				{
					model = jc_Config.GetModel(base.modelAreaUser.ColumnPath, this._domain);
					bool flag2 = model != null;
					if (flag2)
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

		// Token: 0x060004C6 RID: 1222 RVA: 0x0006B8CC File Offset: 0x00069ACC
		private void CheckRegisterCode(YunEdu.Model.JC_Config model_config)
		{
			try
			{
				string input = DESEncrypt.Decrypt(model_config.RegisterCode, "Xue@Yun%66*taozhi");
				JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
				RegisterCode registerCode = javaScriptSerializer.Deserialize<RegisterCode>(input);
				bool flag = registerCode.Domain.ToLower().Trim() != this._domain.ToLower().Trim();
				if (flag)
				{
					this.ShowMsg("消息", "授权码不匹配！", true);
				}
				else
				{
					bool flag2 = DateTime.Now > registerCode.ExpireTime;
					if (flag2)
					{
						bool flag3 = registerCode.ExpireDo == 2;
						if (flag3)
						{
							this.ShowMsg("服务过期提醒", registerCode.ExpireContent, false);
						}
						else
						{
							bool flag4 = registerCode.ExpireDo == 1;
							if (flag4)
							{
								this.ShowMsg("服务过期提醒", registerCode.ExpireContent, true);
							}
						}
					}
					else
					{
						bool flag5 = DateTime.Now > registerCode.ExpireTime.AddDays((double)(-(double)registerCode.PromptDays));
						if (flag5)
						{
							this.ShowMsg("服务将要到期提醒", registerCode.PromptContent, false);
						}
					}
				}
			}
			catch
			{
				this.ShowMsg("消息", "授权码不正确！", true);
			}
		}

		// Token: 0x060004C7 RID: 1223 RVA: 0x0006BA14 File Offset: 0x00069C14
		private void CheckConfig()
		{
			YunEdu.BLL.JC_Config jc_Config = new YunEdu.BLL.JC_Config();
			YunEdu.Model.JC_Config model = jc_Config.GetModel(base.modelAreaUser.ColumnID, this._domain);
			bool flag = model != null;
			if (flag)
			{
				this.CheckAuthResult(model);
			}
			else
			{
				model = jc_Config.GetModel(base.modelAreaUser.ColumnPath, this._domain);
				bool flag2 = model != null;
				if (flag2)
				{
					this.CheckAuthResult(model);
				}
				else
				{
					this.ShowMsg("消息", "配置信息不存在或错误！", true);
				}
			}
		}

		// Token: 0x060004C8 RID: 1224 RVA: 0x0006BA98 File Offset: 0x00069C98
		private void CheckAuthResult(YunEdu.Model.JC_Config model_config)
		{
			try
			{
				string text = DESEncrypt.Decrypt(model_config.AuthResult, "Xue@Yun%66");
				bool flag = !string.IsNullOrWhiteSpace(text);
				if (flag)
				{
					JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
					AuthResult authResult = javaScriptSerializer.Deserialize<AuthResult>(text);
					bool flag2 = authResult.IsExpire == 1;
					if (flag2)
					{
						bool flag3 = authResult.ExpireDo == 2;
						if (flag3)
						{
							this.ShowMsg("服务过期提醒", authResult.ExpireContent, false);
						}
						else
						{
							bool flag4 = authResult.ExpireDo == 1;
							if (flag4)
							{
								this.ShowMsg("服务过期提醒", authResult.ExpireContent, true);
							}
						}
					}
					else
					{
						bool flag5 = authResult.IsPrompt == 1;
						if (flag5)
						{
							this.ShowMsg("服务将要到期提醒", authResult.PromptContent, false);
						}
					}
				}
			}
			catch
			{
				base.Response.Redirect("/admin/loginout.aspx");
			}
		}

		// Token: 0x060004C9 RID: 1225 RVA: 0x0006BB84 File Offset: 0x00069D84
		private void ShowMsg(string title, string content, bool isLogout)
		{
			if (isLogout)
			{
				MessageBox.ResponseScript(this, string.Format("layer.open({{\r\n                    type: 0,\r\n                    title: '{0}',\r\n                    shadeClose: false,\r\n                    closeBtn: false,\r\n                    btn:['知道了'],\r\n                    yes: function(index, layero){{\r\n                            window.location.href='/admin/loginout.aspx';\r\n                    }},\r\n                    anim:5,\r\n                    shade:[1,'#458ACB'],\r\n                    offset: '80px',\r\n                    zIndex:{1},\r\n                    content: '{2}'\r\n                }});", title, DateTime.Now.ToString("yyyyMMdd"), content));
			}
			else
			{
				MessageBox.ResponseScript(this, string.Format("layer.open({{\r\n                    type: 0,\r\n                    title: '{0}',\r\n                    shadeClose: false,\r\n                    closeBtn: false,\r\n                    btn:'知道了',\r\n                    anim:5,\r\n                    shade:[1,'#458ACB'],\r\n                    offset: '80px',\r\n                    zIndex:{1},\r\n                    content: '{2}'\r\n                }});", title, DateTime.Now.ToString("yyyyMMdd"), content));
			}
		}

		// Token: 0x060004CA RID: 1226 RVA: 0x0006BBE8 File Offset: 0x00069DE8
		private bool CheckFamilyChild()
		{
			bool result = false;
			bool flag = base.RoleLevel.Contains(8.ToString());
			if (flag)
			{
				bool flag2 = base.Request.Cookies["StudentId"] == null || string.IsNullOrWhiteSpace(base.Request.Cookies["StudentId"].Value);
				if (flag2)
				{
					YunEdu.BLL.JC_StudentFamily jc_StudentFamily = new YunEdu.BLL.JC_StudentFamily();
					DataSet childs = jc_StudentFamily.GetChilds(new Guid(base.UserId));
					bool flag3 = childs != null && childs.Tables[0].Rows.Count > 1;
					if (flag3)
					{
						result = true;
						this._isOpenSelectChild = "true";
						this.ddlStudentList.DataSource = childs;
						this.ddlStudentList.DataTextField = "StudentName";
						this.ddlStudentList.DataValueField = "StudentId";
						this.ddlStudentList.DataBind();
					}
				}
			}
			return result;
		}

		// Token: 0x060004CB RID: 1227 RVA: 0x0006BCEC File Offset: 0x00069EEC
		private void ValidateUserName()
		{
			YunEdu.BLL.aspnet_Membership aspnet_Membership = new YunEdu.BLL.aspnet_Membership();
			YunEdu.Model.aspnet_Membership model = aspnet_Membership.GetModel(new Guid(base.UserId));
			bool flag = string.IsNullOrEmpty(model.AliasAccount);
			if (flag)
			{
				this._isOpenSetUserName = "true";
			}
		}

		// Token: 0x060004CC RID: 1228 RVA: 0x0006BD30 File Offset: 0x00069F30
		private void ValidatePwd()
		{
			YunEdu.BLL.aspnet_Membership aspnet_Membership = new YunEdu.BLL.aspnet_Membership();
			bool flag = aspnet_Membership.ValidatePwd(new Guid(base.UserId));
			if (flag)
			{
				this._isNeedChangePwd = "true";
			}
		}

		// Token: 0x060004CD RID: 1229 RVA: 0x0006BD68 File Offset: 0x00069F68
		private void BindItems()
		{
			StringBuilder stringBuilder = new StringBuilder();
			StringBuilder stringBuilder2 = new StringBuilder();
			YunEdu.BLL.aspnet_RolesAuthority aspnet_RolesAuthority = new YunEdu.BLL.aspnet_RolesAuthority();
			string roleWellcomeByUser = aspnet_RolesAuthority.GetRoleWellcomeByUser(new Guid(base.UserId), base.modelAreaUser.ColumnPath, CodeTable.ModuleType.AppMenu);
			bool flag = !string.IsNullOrEmpty(roleWellcomeByUser);
			if (flag)
			{
				YunEdu.BLL.aspnet_UsersAuthority aspnet_UsersAuthority = new YunEdu.BLL.aspnet_UsersAuthority();
				YunEdu.BLL.aspnet_Applications aspnet_Applications = new YunEdu.BLL.aspnet_Applications();
				bool flag2 = false;
				DataSet list = aspnet_UsersAuthority.GetList(string.Format("  UserId='{0}' ", base.UserId));
				bool flag3 = list != null && list.Tables[0].Rows.Count > 0;
				if (flag3)
				{
					flag2 = true;
					this._UserSchoolWelcomeAuthority = list.Tables[0].Rows[0]["AppStr"].ToString();
				}
				int columnID = base.modelAreaUser.ColumnID;
				this._strWhere = string.Format(" isnull(convert(nvarchar(36),ParentId),'')='' and  IsEnable=1 and charindex('|'+AppCode+'|', '{0}')>0 ", roleWellcomeByUser);
				DataSet treeList = aspnet_Applications.GetTreeList(this._strWhere);
				bool flag4 = treeList != null && treeList.Tables[0].Rows.Count > 0;
				if (flag4)
				{
					DataRowCollection rows = treeList.Tables[0].Rows;
					bool flag5 = flag2;
					if (flag5)
					{
						foreach (object obj in rows)
						{
							DataRow dataRow = (DataRow)obj;
							this._AllSchoolWelcomeAuthority += string.Format("|{0}", dataRow["AppCode"].ToString());
							bool flag6 = !this._UserSchoolWelcomeAuthority.Contains(dataRow["AppCode"].ToString() + "|");
							if (flag6)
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
							bool flag7 = !string.IsNullOrWhiteSpace(text);
							if (flag7)
							{
								DataRow[] array3 = treeList.Tables[0].Select(string.Format(" AppCode='{0}'", text));
								bool flag8 = array3 != null && array3.Length != 0;
								if (flag8)
								{
									DataRow dataRow2 = array3[0];
									stringBuilder.AppendFormat("<li m=\"{0}\">", dataRow2["AppCode"].ToString());
									stringBuilder.AppendFormat("<div class=\"box\" m=\"{0}\">", dataRow2["AppCode"].ToString());
									stringBuilder.AppendFormat("<div class=\"tool\"><span class=\"change\" m=\"{0}\"></span><span class=\"delete\" m=\"{0}\"></span></div>", dataRow2["AppCode"].ToString());
									bool flag9 = string.IsNullOrWhiteSpace(dataRow2["AppUrl"].ToString());
									if (flag9)
									{
										bool flag10 = dataRow2["IsSystem"].ToString() == "False";
										if (flag10)
										{
											stringBuilder.AppendFormat("<a class=\"boxa\" href=\"javascript:void(0);\" s=\"#{0}\"  onclick=\"showSecondLayer(this);\"  >", dataRow2["AppCode"].ToString());
											this._strWhere = string.Format(" ParentId='{1}' and  IsEnable=1 and charindex('|'+AppCode+'|', '{0}')>0 ", roleWellcomeByUser, dataRow2["id"].ToString());
											DataRowCollection rows2 = aspnet_Applications.GetTreeList(this._strWhere).Tables[0].Rows;
											stringBuilder2.AppendFormat("<div id='{0}' class=\"SecondMenu\">", dataRow2["AppCode"].ToString());
											foreach (object obj2 in rows2)
											{
												DataRow dataRow3 = (DataRow)obj2;
												string text2 = dataRow3["AppIcon"].ToString();
												bool flag11 = string.IsNullOrWhiteSpace(text2);
												if (flag11)
												{
													text2 = "/admin/images/icons/APP/default.png";
												}
												else
												{
													bool flag12 = !File.Exists(base.Server.MapPath(text2));
													if (flag12)
													{
														text2 = "/admin/images/icons/APP/default.png";
													}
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
									bool flag13 = string.IsNullOrWhiteSpace(text3);
									if (flag13)
									{
										text3 = "/admin/images/icons/APP/default.png";
									}
									else
									{
										bool flag14 = !File.Exists(base.Server.MapPath(text3));
										if (flag14)
										{
											text3 = "/admin/images/icons/APP/default.png";
										}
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
							bool flag15 = string.IsNullOrWhiteSpace(dataRow4["AppUrl"].ToString());
							if (flag15)
							{
								bool flag16 = dataRow4["IsSystem"].ToString() == "False";
								if (flag16)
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
										bool flag17 = string.IsNullOrWhiteSpace(text4);
										if (flag17)
										{
											text4 = "/admin/images/icons/APP/default.png";
										}
										else
										{
											bool flag18 = !File.Exists(base.Server.MapPath(text4));
											if (flag18)
											{
												text4 = "/admin/images/icons/APP/default.png";
											}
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
							bool flag19 = string.IsNullOrWhiteSpace(text5);
							if (flag19)
							{
								text5 = "/admin/images/icons/APP/default.png";
							}
							else
							{
								bool flag20 = !File.Exists(base.Server.MapPath(text5));
								if (flag20)
								{
									text5 = "/admin/images/icons/APP/default.png";
								}
							}
							stringBuilder.AppendFormat("<img class=\"icon\" src=\"{0}\" />", text5);
							stringBuilder.AppendFormat("<span class=\"text\">{0}</span>", dataRow4["name"].ToString());
							stringBuilder.Append("</a>");
							stringBuilder.Append("</div>");
							stringBuilder.Append("</li>");
						}
					}
					bool flag21 = !string.IsNullOrWhiteSpace(this._AllSchoolWelcomeAuthority);
					if (flag21)
					{
						this._AllSchoolWelcomeAuthority += "|";
					}
					bool flag22 = !flag2;
					if (flag22)
					{
						bool flag23 = !string.IsNullOrWhiteSpace(this._UserSchoolWelcomeAuthority);
						if (flag23)
						{
							this._UserSchoolWelcomeAuthority += "|";
						}
					}
					bool flag24 = !string.IsNullOrWhiteSpace(this._MessageTypes);
					if (flag24)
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

		// Token: 0x060004CE RID: 1230 RVA: 0x0006C8D4 File Offset: 0x0006AAD4
		private void GetNoticesPop()
		{
			StringBuilder stringBuilder = new StringBuilder();
			YunEdu.BLL.JC_NotePop jc_NotePop = new YunEdu.BLL.JC_NotePop();
			string text = string.Format(" '|{0}|'  like '|'+ColumnPath+'|%'    and   ( 1=2  ", base.modelAreaUser.ColumnPath);
			foreach (string text2 in base.RoleLevel)
			{
				bool flag = !string.IsNullOrWhiteSpace(text2);
				if (flag)
				{
					text += string.Format(" or charindex('|{0}|','|'+RoleLevels+'|')>0 ", text2);
				}
			}
			text += ") ";
			DataSet list = jc_NotePop.GetList(12, text, "CreateTime desc");
			stringBuilder.Append("<ul class=\"note-list\">");
			bool flag2 = list != null && list.Tables[0].Rows.Count > 0;
			if (flag2)
			{
				foreach (object obj in list.Tables[0].Rows)
				{
					DataRow dataRow = (DataRow)obj;
					stringBuilder.AppendFormat("<li><span>【{2}】</span><a href=\"javascript:void(0);\" s=\"{1}\" tips=\"{3}\" onclick=\"showNotePopById(this);\"  >{0}</a></li>", new object[]
					{
						StringHelper.CutString(dataRow["title"].ToString(), 30),
						dataRow["id"],
						((DateTime)dataRow["CreateTime"]).ToString("yyyy-MM-dd"),
						dataRow["title"].ToString()
					});
				}
			}
			else
			{
				stringBuilder.Append("<li>暂无消息</li>");
			}
			stringBuilder.Append("</ul>");
			this.ltl_msg_pop.Text = stringBuilder.ToString();
		}

		// Token: 0x060004CF RID: 1231 RVA: 0x0006CAA0 File Offset: 0x0006ACA0
		private void GetMyFeedback()
		{
			StringBuilder stringBuilder = new StringBuilder();
			YunEdu.BLL.aspnet_Feedback aspnet_Feedback = new YunEdu.BLL.aspnet_Feedback();
			string strWhere = string.Format(" UserId='{0}'  ", base.UserId);
			DataSet list = aspnet_Feedback.GetList(0, strWhere, "PostDate desc");
			stringBuilder.Append("<ul class=\"note-list\">");
			bool flag = list != null && list.Tables[0].Rows.Count > 0;
			if (flag)
			{
				foreach (object obj in list.Tables[0].Rows)
				{
					DataRow dataRow = (DataRow)obj;
					stringBuilder.AppendFormat("<li><a href=\"javascript:void(0);\" s=\"{2}\" onclick=\"showFeedback(this);\"  >{0} 我对“{1}”的反馈 【{3}】</a></li>", new object[]
					{
						((DateTime)dataRow["PostDate"]).ToString("yyyy-MM-dd"),
						dataRow["AppName"].ToString().Contains("系统") ? dataRow["AppName"].ToString() : (dataRow["AppName"].ToString() + "系统"),
						dataRow["id"].ToString(),
						dataRow["feedbackStatus"].ToString()
					});
				}
			}
			else
			{
				stringBuilder.Append("<li>暂无反馈</li>");
			}
			stringBuilder.Append("</ul>");
			this.ltl_msg_feedback.Text = stringBuilder.ToString();
		}

		// Token: 0x060004D0 RID: 1232 RVA: 0x0006CC4C File Offset: 0x0006AE4C
		private void GetNoticesSchool()
		{
			StringBuilder stringBuilder = new StringBuilder();
			YunEdu.BLL.JC_SchoolNotes jc_SchoolNotes = new YunEdu.BLL.JC_SchoolNotes();
			string text = "1=1 ";
			bool flag = base.modelAreaUser.ColumnPath.Split(new char[]
			{
				'|'
			}).Length > 3;
			if (flag)
			{
				text += string.Format("and ((SchoolColumnID={0} and sendtype=1) or (SchoolColumnID={1} and sendtype=2))", base.modelAreaUser.ColumnID, base.modelAreaUser.ColumnPath.Split(new char[]
				{
					'|'
				})[2]);
			}
			else
			{
				text = text + "and sendtype=1 and SchoolColumnID=" + base.modelAreaUser.ColumnID.ToString();
			}
			bool flag2 = base.RoleLevel.Contains(7.ToString());
			if (flag2)
			{
				text += " and charindex('3',SendArea)>0";
			}
			else
			{
				bool flag3 = base.RoleLevel.Contains(8.ToString());
				if (flag3)
				{
					text += " and charindex('2',SendArea)>0";
				}
				else
				{
					bool flag4 = base.modelAreaUser.ColumnDepth > 3;
					if (flag4)
					{
						text += " and charindex('1',SendArea)>0";
					}
				}
			}
			DataSet list = jc_SchoolNotes.GetList(6, text, "NoteDate desc");
			stringBuilder.Append("<ul class=\"note-list\">");
			bool flag5 = list != null && list.Tables[0].Rows.Count > 0;
			if (flag5)
			{
				foreach (object obj in list.Tables[0].Rows)
				{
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
			}
			else
			{
				stringBuilder.Append("<li>暂无内容</li>");
			}
			stringBuilder.Append("</ul>");
			this.ltl_msg_school.Text = stringBuilder.ToString();
		}

		// Token: 0x060004D1 RID: 1233 RVA: 0x0006CEC0 File Offset: 0x0006B0C0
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
			bool flag = list != null && list.Tables[0].Rows.Count > 0;
			if (flag)
			{
				foreach (object obj in list.Tables[0].Rows)
				{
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
			}
			else
			{
				stringBuilder.Append("<li>暂无内容</li>");
			}
			stringBuilder.Append("</ul>");
			this.ltl_msg_county.Text = stringBuilder.ToString();
		}

		// Token: 0x060004D2 RID: 1234 RVA: 0x0006D054 File Offset: 0x0006B254
		private void GetNoticesCounty()
		{
			StringBuilder stringBuilder = new StringBuilder();
			YunEdu.BLL.JC_SchoolNotes jc_SchoolNotes = new YunEdu.BLL.JC_SchoolNotes();
			string strWhere = string.Format("IsEnabled=1 and SchoolColumnID={0} and SendType=2 ", base.modelAreaUser.ColumnID);
			DataSet list = jc_SchoolNotes.GetList(6, strWhere, "NoteDate desc");
			stringBuilder.Append("<ul class=\"note-list\">");
			bool flag = list != null && list.Tables[0].Rows.Count > 0;
			if (flag)
			{
				foreach (object obj in list.Tables[0].Rows)
				{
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
			}
			else
			{
				stringBuilder.Append("<li>暂无内容</li>");
			}
			stringBuilder.Append("</ul>");
			this.ltl_msg_county.Text = stringBuilder.ToString();
		}

		// Token: 0x060004D3 RID: 1235 RVA: 0x0006D1D8 File Offset: 0x0006B3D8
		protected void btnSelectStudent_Click(object sender, EventArgs e)
		{
			HttpCookie httpCookie = new HttpCookie("StudentId");
			httpCookie.Value = DESEncrypt.Encrypt(this.ddlStudentList.SelectedValue);
			httpCookie.Expires = DateTime.Now.AddHours(20.0);
			base.Response.Cookies.Add(httpCookie);
			base.Response.Redirect(base.Request.Url.ToString());
		}

		// Token: 0x0400097F RID: 2431
		public string _welcomeLogoPic = string.Empty;

		// Token: 0x04000980 RID: 2432
		public string _pageTitle = string.Empty;

		// Token: 0x04000981 RID: 2433
		public string _favicon = string.Empty;

		// Token: 0x04000982 RID: 2434
		public string _isOpenSetUserName = "false";

		// Token: 0x04000983 RID: 2435
		public string _isNeedChangePwd = "false";

		// Token: 0x04000984 RID: 2436
		public string _isNeedOpenNotePop = "false";

		// Token: 0x04000985 RID: 2437
		public string _isOpenSelectChild = "false";

		// Token: 0x04000986 RID: 2438
		public bool _isSchool = true;

		// Token: 0x04000987 RID: 2439
		private bool _isShowCountyNotice = true;

		// Token: 0x04000988 RID: 2440
		private string _strWhere = "";

		// Token: 0x04000989 RID: 2441
		private string _columnPath = "";

		// Token: 0x0400098A RID: 2442
		private int _columnId = 0;

		// Token: 0x0400098B RID: 2443
		public string _AllSchoolWelcomeAuthority = "";

		// Token: 0x0400098C RID: 2444
		public string _UserSchoolWelcomeAuthority = "";

		// Token: 0x0400098D RID: 2445
		public string _UserId;

		// Token: 0x0400098E RID: 2446
		public string _AppId;

		// Token: 0x0400098F RID: 2447
		public string _SchoolColumnId;

		// Token: 0x04000990 RID: 2448
		public string _SchoolColumnPath;

		// Token: 0x04000991 RID: 2449
		public string _MessageTypes = "";

		// Token: 0x04000992 RID: 2450
		private string _areaName = "";

		// Token: 0x04000993 RID: 2451
		private string _areaTempName = "";

		// Token: 0x04000994 RID: 2452
		public string _userPhotoURL = "/admin/images/photo_default.png";

		// Token: 0x04000995 RID: 2453
		public string _userCName = "";

		// Token: 0x04000996 RID: 2454
		public string _userRolesDescription = "";

		// Token: 0x04000997 RID: 2455
		private string _domain = "AFE64E7388CD73268CBAF94F1611526B0EAE2924A00A0553";

		// Token: 0x04000998 RID: 2456
		protected Literal ltl_title;

		// Token: 0x04000999 RID: 2457
		protected Literal ltl_items;

		// Token: 0x0400099A RID: 2458
		protected Literal ltl_items_sec;

		// Token: 0x0400099B RID: 2459
		protected Literal ltl_msg_school;

		// Token: 0x0400099C RID: 2460
		protected Literal ltl_msg_county;

		// Token: 0x0400099D RID: 2461
		protected Literal ltl_msg_pop;

		// Token: 0x0400099E RID: 2462
		protected Literal ltl_msg_feedback;

		// Token: 0x0400099F RID: 2463
		protected HtmlForm form1;

		// Token: 0x040009A0 RID: 2464
		protected DropDownList ddlStudentList;

		// Token: 0x040009A1 RID: 2465
		protected Button btnSelectStudent;
	}
}
