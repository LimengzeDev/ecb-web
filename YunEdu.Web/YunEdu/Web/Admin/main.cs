using System;
using System.Collections;
using System.Data;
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
	// Token: 0x020001C5 RID: 453
	public class main : AdminCommonJC
	{
		// Token: 0x06000D27 RID: 3367 RVA: 0x0011E440 File Offset: 0x0011C640
		protected void Page_Load(object sender, EventArgs e)
		{
			this._domain = DESEncrypt.Encrypt(base.Request.Url.Authority.ToLower(), "Xue@Yun%66");
			if (!this.CheckFamilyChild())
			{
				base.CheckIsHistory(false);
				string text = "";
				StringBuilder stringBuilder = new StringBuilder();
				if (base.Request.Cookies["IsEnableWelcome"].Value.ToLower() == "false")
				{
					this.ValidatePwd();
					this.ValidateUserName();
				}
				this.InitPageView();
				this.imgPhoto.ImageUrl = DESEncrypt.Decrypt(base.Request.Cookies["UserPhoto"].Value);
				this.imgPhoto.Attributes.Add("tips", string.Concat(new string[]
				{
					"&nbsp;",
					DESEncrypt.Decrypt(base.Request.Cookies["UserCName"].Value),
					"<br />【",
					DESEncrypt.Decrypt(base.Request.Cookies["RolesDescription"].Value),
					"】"
				}));
				DESEncrypt.Decrypt(base.Request.Cookies["UserName"].Value.ToString());
				this.ltl_title.Text = "智慧校园";
				if (!string.IsNullOrEmpty(base.Request.QueryString["AreaName"]))
				{
					text = DESEncrypt.Decrypt(base.Request.QueryString["AreaName"].ToString());
				}
				if (string.IsNullOrEmpty(text))
				{
					text = base.modelAreaUser.AreaName;
				}
				if (base.RoleLevel.Contains(1.ToString()) || base.RoleLevel.Contains(2.ToString()) || base.RoleLevel.Contains(3.ToString()))
				{
					this._isSchool = false;
					this.GetNoticesPop();
					this.GetNoticesCounty();
					this.ltl_title.Text = string.Format("<p>{0}</p><p>管理平台</p>", text);
					this._pageTitle = string.Format("{0}管理平台", text);
				}
				else
				{
					if (base.RoleLevel.Contains(4.ToString()) || base.RoleLevel.Contains(6.ToString()))
					{
						this.GetNoticesPop();
						this.GetNoticesSchool();
						if (this._isShowCountyNotice)
						{
							this.GetNoticesCountyBySchool();
						}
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
					this.ltl_title.Text = string.Format("<p>{0}</p><p>智慧校园</p>", text);
					this._pageTitle = string.Format("{0}智慧校园", text);
					if (this._columnId.ToString() == base.modelAreaUser.ColumnID.ToString() && !string.IsNullOrEmpty(this._areaTempName))
					{
						this.ltl_title.Text = string.Format("<p style=\"line-height:82px;padding:0;\">{0}</p>", this._areaTempName);
						this._pageTitle = this._areaTempName;
					}
				}
				string authorityStr = base.AuthorityStr;
				if (!string.IsNullOrEmpty(authorityStr))
				{
					string strWhere = string.Format(" IsSystem=1 and IsEnable=1 and charindex(convert(varchar(50),'|'+ModuleId +'|'),'{0}')>0", authorityStr);
					YunEdu.BLL.aspnet_Modules aspnet_Modules = new YunEdu.BLL.aspnet_Modules();
					DataSet listNew = aspnet_Modules.GetListNew(0, strWhere, "SortId");
					if (listNew != null && listNew.Tables.Count > 0)
					{
						DataTable dataTable = listNew.Tables[0];
						foreach (object obj in dataTable.Rows)
						{
							DataRow dataRow = (DataRow)obj;
							stringBuilder.AppendFormat("<li class=\"nav-item\"><a style=\"background:url({0}) no-repeat center 5px;background-size:60px 60px; \">{1}</a></li>\r\n", dataRow["ModuleImg"].ToString(), dataRow["ModuleName"].ToString());
						}
						this.ltlNav.Text = stringBuilder.ToString();
					}
				}
			}
		}

		// Token: 0x06000D28 RID: 3368 RVA: 0x0011E8D0 File Offset: 0x0011CAD0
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

		// Token: 0x06000D29 RID: 3369 RVA: 0x0011E97C File Offset: 0x0011CB7C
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

		// Token: 0x06000D2A RID: 3370 RVA: 0x0011EA8C File Offset: 0x0011CC8C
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

		// Token: 0x06000D2B RID: 3371 RVA: 0x0011EAF8 File Offset: 0x0011CCF8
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

		// Token: 0x06000D2C RID: 3372 RVA: 0x0011EBB0 File Offset: 0x0011CDB0
		private void ShowMsg(string title, string content, bool isLogout)
		{
			if (isLogout)
			{
				MessageBox.ResponseScript(this, string.Format("layer.open({{\r\n                    type: 0,\r\n                    title: '{0}',\r\n                    shadeClose: false,\r\n                    closeBtn: false,\r\n                    btn:['知道了'],\r\n                    yes: function(index, layero){{\r\n                            window.location.href='/admin/loginout.aspx';\r\n                    }},\r\n                    anim:5,\r\n                    shade:[1,'#458ACB'],\r\n                    offset: '80px',\r\n                    zIndex:{1},\r\n                    content: '{2}'\r\n                }});", title, DateTime.Now.ToString("yyyyMMdd"), content));
				return;
			}
			MessageBox.ResponseScript(this, string.Format("layer.open({{\r\n                    type: 0,\r\n                    title: '{0}',\r\n                    shadeClose: false,\r\n                    closeBtn: false,\r\n                    btn:'知道了',\r\n                    anim:5,\r\n                    shade:[1,'#458ACB'],\r\n                    offset: '80px',\r\n                    zIndex:{1},\r\n                    content: '{2}'\r\n                }});", title, DateTime.Now.ToString("yyyyMMdd"), content));
		}

		// Token: 0x06000D2D RID: 3373 RVA: 0x0011EC0C File Offset: 0x0011CE0C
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

		// Token: 0x06000D2E RID: 3374 RVA: 0x0011EDC4 File Offset: 0x0011CFC4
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

		// Token: 0x06000D2F RID: 3375 RVA: 0x0011F014 File Offset: 0x0011D214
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

		// Token: 0x06000D30 RID: 3376 RVA: 0x0011F1A4 File Offset: 0x0011D3A4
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

		// Token: 0x06000D31 RID: 3377 RVA: 0x0011F320 File Offset: 0x0011D520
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

		// Token: 0x06000D32 RID: 3378 RVA: 0x0011F3FC File Offset: 0x0011D5FC
		private void ValidateUserName()
		{
			YunEdu.BLL.aspnet_Membership aspnet_Membership = new YunEdu.BLL.aspnet_Membership();
			YunEdu.Model.aspnet_Membership model = aspnet_Membership.GetModel(new Guid(base.UserId));
			if (string.IsNullOrEmpty(model.AliasAccount))
			{
				this._isOpenSetUserName = "true";
			}
		}

		// Token: 0x06000D33 RID: 3379 RVA: 0x0011F43C File Offset: 0x0011D63C
		private void ValidatePwd()
		{
			YunEdu.BLL.aspnet_Membership aspnet_Membership = new YunEdu.BLL.aspnet_Membership();
			if (aspnet_Membership.ValidatePwd(new Guid(base.UserId)))
			{
				this._isNeedChangePwd = "true";
			}
		}

		// Token: 0x06000D34 RID: 3380 RVA: 0x0011F470 File Offset: 0x0011D670
		private void InitPageView()
		{
			XmlDocument xmlDocument = new XmlDocument();
			xmlDocument.Load(base.Server.MapPath("/config/site.config.xml"));
			if (xmlDocument != null)
			{
				string arg = DESEncrypt.Encrypt(base.Request.Url.Authority.ToLower(), "Xue@Yun%66");
				XmlNode xmlNode = xmlDocument.SelectSingleNode(string.Format("/config/Area[@domain='{0}']", arg));
				if (xmlNode == null)
				{
					xmlNode = xmlDocument.SelectSingleNode(string.Format("/config/Area[@configId='{0}']", "00000000-0000-0000-0000-000000000000"));
				}
				if (xmlNode != null)
				{
					this._areaTempName = xmlNode.Attributes["name"].Value;
					this._columnId = int.Parse(xmlNode.Attributes["id"].Value);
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

		// Token: 0x06000D35 RID: 3381 RVA: 0x0011F5F0 File Offset: 0x0011D7F0
		protected void btnSelectStudent_Click(object sender, EventArgs e)
		{
			HttpCookie httpCookie = new HttpCookie("StudentId");
			httpCookie.Value = DESEncrypt.Encrypt(this.ddlStudentList.SelectedValue);
			httpCookie.Expires = DateTime.Now.AddHours(20.0);
			base.Response.Cookies.Add(httpCookie);
			base.Response.Redirect(base.Request.Url.ToString());
		}

		// Token: 0x04001C53 RID: 7251
		public string _pageTitle = string.Empty;

		// Token: 0x04001C54 RID: 7252
		public string _favicon = string.Empty;

		// Token: 0x04001C55 RID: 7253
		public string _isOpenSetUserName = "false";

		// Token: 0x04001C56 RID: 7254
		public string _isNeedChangePwd = "false";

		// Token: 0x04001C57 RID: 7255
		public string _isNeedOpenNotePop = "false";

		// Token: 0x04001C58 RID: 7256
		public string _isOpenSelectChild = "false";

		// Token: 0x04001C59 RID: 7257
		public bool _isSchool = true;

		// Token: 0x04001C5A RID: 7258
		private bool _isShowCountyNotice = true;

		// Token: 0x04001C5B RID: 7259
		private string _areaTempName = "";

		// Token: 0x04001C5C RID: 7260
		private int _columnId;

		// Token: 0x04001C5D RID: 7261
		private string _domain = "AFE64E7388CD73268CBAF94F1611526B0EAE2924A00A0553";

		// Token: 0x04001C5E RID: 7262
		protected HtmlForm form1;

		// Token: 0x04001C5F RID: 7263
		protected Literal ltl_title;

		// Token: 0x04001C60 RID: 7264
		protected Literal ltlNav;

		// Token: 0x04001C61 RID: 7265
		protected Image imgPhoto;

		// Token: 0x04001C62 RID: 7266
		protected DropDownList ddlStudentList;

		// Token: 0x04001C63 RID: 7267
		protected Button btnSelectStudent;

		// Token: 0x04001C64 RID: 7268
		protected Literal ltl_msg_school;

		// Token: 0x04001C65 RID: 7269
		protected Literal ltl_msg_county;

		// Token: 0x04001C66 RID: 7270
		protected Literal ltl_msg_pop;

		// Token: 0x04001C67 RID: 7271
		protected HiddenField hid_appId;
	}
}
