using System;
using System.Collections;
using System.IO;
using System.Linq;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Xml;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Common.DEncrypt;
using YunEdu.Model;

namespace YunEdu.Web.Admin.SysAdmin
{
	// Token: 0x020001CC RID: 460
	public class admin_site_config_manage : AdminCommonJC
	{
		// Token: 0x06000D54 RID: 3412 RVA: 0x00120494 File Offset: 0x0011E694
		protected void Page_Load(object sender, EventArgs e)
		{
			if (base.RoleLevel.Contains(1.ToString()))
			{
				if (base.Request.QueryString["configId"] != null)
				{
					this._configId = base.Request.QueryString["configId"].ToLower();
				}
				if (base.Request.QueryString["domain"] != null)
				{
					this._domain = base.Request.QueryString["domain"];
				}
				if (base.Request.QueryString["columnId"] != null)
				{
					this.strColumnId = base.Request.QueryString["columnId"].ToString();
					this.hidSchoolId.Value = this.strColumnId;
				}
				if (string.IsNullOrEmpty(this.strColumnId))
				{
					this.GetArea();
				}
				if (!base.IsPostBack)
				{
					this.txtMid_bgcolor.Text = this._midBgcolor;
					this.txtMid_bgcolor_SelectColor.Attributes.Add("style", "background-color:" + this._midBgcolor);
					this.txtMid_login_bgcolor.Text = this._midLoginBgcolor;
					this.txtMid_login_bgcolor_SelectColor.Attributes.Add("style", "background-color:" + this._midLoginBgcolor);
					this.txtMid_login_msgcolor.Text = this._midLoginMsgColor;
					this.txtMid_login_msgcolor_SelectColor.Attributes.Add("style", "background-color:" + this._midLoginMsgColor);
					this.txtMid_login_forgetcolor.Text = this._midLoginForgetColor;
					this.txtMid_login_forgetcolor_SelectColor.Attributes.Add("style", "background-color:" + this._midLoginForgetColor);
					this.txtMid_login_textColor.Text = this._midLoginTextColor;
					this.txtMid_login_textColor_SelectColor.Attributes.Add("style", "background-color:" + this._midLoginTextColor);
					this.txtMid_login_tipColor.Text = this._midLoginTipColor;
					this.txtMid_login_tipColor_SelectColor.Attributes.Add("style", "background-color:" + this._midLoginTipColor);
					this.txtMid_login_borderBtnColor.Text = this._midLoginBorderBtnColor;
					this.txtMid_login_borderBtnColor_SelectColor.Attributes.Add("style", "background-color:" + this._midLoginBorderBtnColor);
					this.txtMid_login_btnHoverColor.Text = this._midLoginBtnHoverColor;
					this.txtMid_login_btnHoverColor_SelectColor.Attributes.Add("style", "background-color:" + this._midLoginBtnHoverColor);
					this.txtMid_login_iconColor.Text = this._midLoginIconColor;
					this.txtMid_login_iconColor_SelectColor.Attributes.Add("style", "background-color:" + this._midLoginIconColor);
					if (!string.IsNullOrEmpty(this.strColumnId))
					{
						this.modelArea = this.bllArea.GetModel(int.Parse(this.strColumnId));
						this.lblAreaName.Text = this.modelArea.AreaName;
						this.lblAreaName.Visible = true;
						this.pnlSchool.Visible = false;
						this.InitConfigInfos();
					}
					this.BindConfigsDll();
				}
				this.Session["path"] = string.Format("/config/{0}-{1}/", this.strColumnId, this._configId);
				return;
			}
			throw new Exception("只有省级以上管理员才有此权限!");
		}

		// Token: 0x06000D55 RID: 3413 RVA: 0x00120804 File Offset: 0x0011EA04
		private void GetArea()
		{
			string columnPath;
			if (!base.IsPostBack)
			{
				columnPath = base.modelAreaUser.ColumnPath;
				this.hidSchoolId.Value = base.modelAreaUser.ColumnID.ToString();
			}
			else if (string.IsNullOrEmpty(this.hidSchoolId.Value))
			{
				columnPath = base.modelAreaUser.ColumnPath;
				this.hidSchoolId.Value = base.modelAreaUser.ColumnID.ToString();
			}
			else
			{
				this.modelArea = this.bllArea.GetModel(int.Parse(this.hidSchoolId.Value));
				if (this.modelArea == null)
				{
					return;
				}
				columnPath = this.modelArea.ColumnPath;
			}
			if (string.IsNullOrEmpty(columnPath))
			{
				return;
			}
			string[] array = columnPath.Split(new char[]
			{
				'|'
			});
			this.bllArea.BindAreaDropDown(this.S1, "", base.IsPostBack, "", "请选择市", "", false);
			this.bllArea.BindAreaDropDown(this.S2, "", base.IsPostBack, "", "请选择市", "", false);
			this.bllArea.BindAreaDropDown(this.S3, "", base.IsPostBack, "", "请选择市", "", false);
			this.bllArea.BindAreaDropDown(this.ddlChildSchool, "", base.IsPostBack, "", "请选择市", "", false);
			switch (array.Length)
			{
			case 1:
				this.bllArea.BindAreaDropDown(this.S1, array[0], base.IsPostBack, "", "请选择市", "", false);
				return;
			case 2:
				this.bllArea.BindAreaDropDown(this.S1, array[0], base.IsPostBack, array[1], "请选择市", "", false);
				this.bllArea.BindAreaDropDown(this.S2, array[1], base.IsPostBack, "", "请选择县区", "", false);
				return;
			case 3:
				this.bllArea.BindAreaDropDown(this.S1, array[0], base.IsPostBack, array[1], "请选择市", "", false);
				this.bllArea.BindAreaDropDown(this.S2, array[1], base.IsPostBack, array[2], "请选择县区", "", false);
				this.bllArea.BindAreaDropDown(this.S3, array[2], base.IsPostBack, "", "请选择学校", "", false);
				return;
			case 4:
				this.bllArea.BindAreaDropDown(this.S1, array[0], base.IsPostBack, array[1], "请选择市", "", false);
				this.bllArea.BindAreaDropDown(this.S2, array[1], base.IsPostBack, array[2], "请选择县区", "", false);
				this.bllArea.BindAreaDropDown(this.S3, array[2], base.IsPostBack, array[3], "请选择学校", "", false);
				if (!base.IsPostBack)
				{
					this.pnlSchool.Visible = false;
				}
				this.bllArea.BindAreaDropDown(this.ddlChildSchool, array[3], base.IsPostBack, "", "请选择学校", "", false);
				if (this.ddlChildSchool.Items.Count <= 1)
				{
					this.lblAreaName.Visible = true;
					this.lblAreaName.Text = this.S3.Items.FindByValue(array[3]).Text;
					return;
				}
				this.ddlChildSchool.Items.Insert(1, new ListItem(this.S3.SelectedItem.Text, array[3]));
				if (!string.IsNullOrEmpty(this.hidChildSchool.Value))
				{
					this.ddlChildSchool.SelectedValue = this.hidChildSchool.Value;
					return;
				}
				break;
			case 5:
				this.bllArea.BindAreaDropDown(this.S1, array[0], base.IsPostBack, array[1], "请选择市", "", false);
				this.bllArea.BindAreaDropDown(this.S2, array[1], base.IsPostBack, array[2], "请选择县区", "", false);
				this.bllArea.BindAreaDropDown(this.S3, array[2], base.IsPostBack, array[3], "请选择学校", "", false);
				this.pnlSchool.Visible = false;
				this.bllArea.BindAreaDropDown(this.ddlChildSchool, array[3], base.IsPostBack, array[4], "请选择附属学校", "", false);
				this.ddlChildSchool.Items.Insert(1, new ListItem(this.S3.SelectedItem.Text, array[3]));
				if (!base.IsPostBack)
				{
					this.pnlSchool.Visible = false;
				}
				this.lblAreaName.Visible = true;
				this.lblAreaName.Text = this.ddlChildSchool.Items.FindByValue(array[4]).Text;
				break;
			default:
				return;
			}
		}

		// Token: 0x06000D56 RID: 3414 RVA: 0x00120D11 File Offset: 0x0011EF11
		private void BindConfigsDll()
		{
		}

		// Token: 0x06000D57 RID: 3415 RVA: 0x00120D14 File Offset: 0x0011EF14
		private string GetColumnId()
		{
			string result = string.Empty;
			if (!string.IsNullOrEmpty(this.hidChildSchool.Value))
			{
				result = this.hidChildSchool.Value;
			}
			else if (!string.IsNullOrEmpty(this.hidSchoolId.Value))
			{
				result = this.hidSchoolId.Value;
			}
			return result;
		}

		// Token: 0x06000D58 RID: 3416 RVA: 0x00120D68 File Offset: 0x0011EF68
		private void InitConfigInfos()
		{
			string columnId = this.GetColumnId();
			this.aTopPicPreview.Attributes["style"] = "display:none;";
			this.aMidPicPreview.Attributes["style"] = "display:none;";
			this.aWelcomePicPreview.Attributes["style"] = "display:none;";
			XmlDocument xmlDocument = new XmlDocument();
			xmlDocument.Load(base.Server.MapPath("/config/site.config.xml"));
			XmlElement documentElement = xmlDocument.DocumentElement;
			XmlNode xmlNode = documentElement.SelectSingleNode(string.Format("/config/Area[@id='{0}'][@configId='{1}']", columnId, this._configId));
			if (xmlNode != null)
			{
				this.lblName.Text = xmlNode.Attributes["name"].Value;
				this.txtDefaultIndex.Text = DESEncrypt.Decrypt(xmlNode.Attributes["defaultIndex"].Value, "Xue@Yun%66");
				using (IEnumerator enumerator = xmlNode.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						object obj = enumerator.Current;
						XmlNode xmlNode2 = (XmlNode)obj;
						if (xmlNode2.Name == "login")
						{
							using (IEnumerator enumerator2 = xmlNode2.ChildNodes.GetEnumerator())
							{
								while (enumerator2.MoveNext())
								{
									object obj2 = enumerator2.Current;
									XmlNode xmlNode3 = (XmlNode)obj2;
									if (xmlNode3.Name == "midBgcolor")
									{
										if (!string.IsNullOrEmpty(xmlNode3.InnerText))
										{
											this.txtMid_bgcolor.Text = xmlNode3.InnerText;
											this.txtMid_bgcolor_SelectColor.Attributes.Add("style", "background-color:" + xmlNode3.InnerText);
										}
										else
										{
											this.txtMid_bgcolor.Text = this._midBgcolor;
											this.txtMid_bgcolor_SelectColor.Attributes.Add("style", "background-color:" + this._midBgcolor);
										}
									}
									if (xmlNode3.Name == "midLoginBgcolor")
									{
										if (!string.IsNullOrEmpty(xmlNode3.InnerText))
										{
											this.txtMid_login_bgcolor.Text = xmlNode3.InnerText;
											this.txtMid_login_bgcolor_SelectColor.Attributes.Add("style", "background-color:" + xmlNode3.InnerText);
										}
										else
										{
											this.txtMid_login_bgcolor.Text = this._midLoginBgcolor;
											this.txtMid_login_bgcolor_SelectColor.Attributes.Add("style", "background-color:" + this._midLoginBgcolor);
										}
									}
									if (xmlNode3.Name == "midLoginMsgColor")
									{
										if (!string.IsNullOrEmpty(xmlNode3.InnerText))
										{
											this.txtMid_login_msgcolor.Text = xmlNode3.InnerText;
											this.txtMid_login_msgcolor_SelectColor.Attributes.Add("style", "background-color:" + xmlNode3.InnerText);
										}
										else
										{
											this.txtMid_login_msgcolor.Text = this._midLoginMsgColor;
											this.txtMid_login_msgcolor_SelectColor.Attributes.Add("style", "background-color:" + this._midLoginMsgColor);
										}
									}
									if (xmlNode3.Name == "midLoginForgetColor")
									{
										if (!string.IsNullOrEmpty(xmlNode3.InnerText))
										{
											this.txtMid_login_forgetcolor.Text = xmlNode3.InnerText;
											this.txtMid_login_forgetcolor_SelectColor.Attributes.Add("style", "background-color:" + xmlNode3.InnerText);
										}
										else
										{
											this.txtMid_login_forgetcolor.Text = this._midLoginForgetColor;
											this.txtMid_login_forgetcolor_SelectColor.Attributes.Add("style", "background-color:" + this._midLoginForgetColor);
										}
									}
									if (xmlNode3.Name == "midLoginTextColor")
									{
										if (!string.IsNullOrEmpty(xmlNode3.InnerText))
										{
											this.txtMid_login_textColor.Text = xmlNode3.InnerText;
											this.txtMid_login_textColor_SelectColor.Attributes.Add("style", "background-color:" + xmlNode3.InnerText);
										}
										else
										{
											this.txtMid_login_textColor.Text = this._midLoginTextColor;
											this.txtMid_login_textColor_SelectColor.Attributes.Add("style", "background-color:" + this._midLoginTextColor);
										}
									}
									if (xmlNode3.Name == "midLoginTipColor")
									{
										if (!string.IsNullOrEmpty(xmlNode3.InnerText))
										{
											this.txtMid_login_tipColor.Text = xmlNode3.InnerText;
											this.txtMid_login_tipColor_SelectColor.Attributes.Add("style", "background-color:" + xmlNode3.InnerText);
										}
										else
										{
											this.txtMid_login_tipColor.Text = this._midLoginTipColor;
											this.txtMid_login_tipColor_SelectColor.Attributes.Add("style", "background-color:" + this._midLoginTipColor);
										}
									}
									if (xmlNode3.Name == "midLoginBorderBtnColor")
									{
										if (!string.IsNullOrEmpty(xmlNode3.InnerText))
										{
											this.txtMid_login_borderBtnColor.Text = xmlNode3.InnerText;
											this.txtMid_login_borderBtnColor_SelectColor.Attributes.Add("style", "background-color:" + xmlNode3.InnerText);
										}
										else
										{
											this.txtMid_login_borderBtnColor.Text = this._midLoginBorderBtnColor;
											this.txtMid_login_borderBtnColor_SelectColor.Attributes.Add("style", "background-color:" + this._midLoginBorderBtnColor);
										}
									}
									if (xmlNode3.Name == "midLoginBtnHoverColor")
									{
										if (!string.IsNullOrEmpty(xmlNode3.InnerText))
										{
											this.txtMid_login_btnHoverColor.Text = xmlNode3.InnerText;
											this.txtMid_login_btnHoverColor_SelectColor.Attributes.Add("style", "background-color:" + xmlNode3.InnerText);
										}
										else
										{
											this.txtMid_login_btnHoverColor.Text = this._midLoginBtnHoverColor;
											this.txtMid_login_btnHoverColor_SelectColor.Attributes.Add("style", "background-color:" + this._midLoginBtnHoverColor);
										}
									}
									if (xmlNode3.Name == "midLoginIconColor")
									{
										if (!string.IsNullOrEmpty(xmlNode3.InnerText))
										{
											this.txtMid_login_iconColor.Text = xmlNode3.InnerText;
											this.txtMid_login_iconColor_SelectColor.Attributes.Add("style", "background-color:" + xmlNode3.InnerText);
										}
										else
										{
											this.txtMid_login_iconColor.Text = this._midLoginIconColor;
											this.txtMid_login_iconColor_SelectColor.Attributes.Add("style", "background-color:" + this._midLoginIconColor);
										}
									}
									if (xmlNode3.Name == "topPic")
									{
										this.txtTopPic.Text = xmlNode3.InnerText;
										if (!string.IsNullOrEmpty(xmlNode3.InnerText) && File.Exists(base.Server.MapPath(xmlNode3.InnerText)))
										{
											this.aTopPicPreview.Attributes["style"] = "display:inline-block";
										}
									}
									if (xmlNode3.Name == "midPic")
									{
										this.txtMidPic.Text = xmlNode3.InnerText;
										if (!string.IsNullOrEmpty(xmlNode3.InnerText) && File.Exists(base.Server.MapPath(xmlNode3.InnerText)))
										{
											this.aMidPicPreview.Attributes["style"] = "display:inline-block";
										}
									}
									if (xmlNode3.Name == "bottomInfo")
									{
										this.hidBottomInfo.Value = xmlNode3.InnerText;
									}
								}
								continue;
							}
						}
						if (xmlNode2.Name == "welcome")
						{
							if (xmlNode2.ChildNodes.Count <= 0)
							{
								continue;
							}
							using (IEnumerator enumerator3 = xmlNode2.ChildNodes.GetEnumerator())
							{
								while (enumerator3.MoveNext())
								{
									object obj3 = enumerator3.Current;
									XmlNode xmlNode4 = (XmlNode)obj3;
									if (xmlNode4.Name == "logoPic")
									{
										this.txtWelcomePic.Text = xmlNode4.InnerText;
										if (!string.IsNullOrEmpty(xmlNode4.InnerText) && File.Exists(base.Server.MapPath(xmlNode4.InnerText)))
										{
											this.aWelcomePicPreview.Attributes["style"] = "display:inline-block";
										}
									}
								}
								continue;
							}
						}
						if (xmlNode2.Name == "browser" && xmlNode2.ChildNodes.Count > 0)
						{
							foreach (object obj4 in xmlNode2.ChildNodes)
							{
								XmlNode xmlNode5 = (XmlNode)obj4;
								if (xmlNode5.Name == "ico")
								{
									this.txtBrowserIco.Text = xmlNode5.InnerText;
									if (!string.IsNullOrEmpty(xmlNode5.InnerText) && File.Exists(base.Server.MapPath(xmlNode5.InnerText)))
									{
										this.imgBrowserIco.ImageUrl = xmlNode5.InnerText;
									}
								}
							}
						}
					}
					return;
				}
			}
			YunEdu.BLL.JC_Config jc_Config = new YunEdu.BLL.JC_Config();
			YunEdu.Model.JC_Config jc_Config2 = new YunEdu.Model.JC_Config();
			jc_Config2 = jc_Config.GetModel(new Guid(this._configId));
			if (jc_Config2 != null)
			{
				this.lblName.Text = jc_Config2.SystemName;
			}
			this.txtMidPic.Text = "";
			this.txtTopPic.Text = "";
			this.txtWelcomePic.Text = "";
			this.hidBottomInfo.Value = "";
		}

		// Token: 0x06000D59 RID: 3417 RVA: 0x0012176C File Offset: 0x0011F96C
		protected void ddlConfigs_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.InitConfigInfos();
		}

		// Token: 0x06000D5A RID: 3418 RVA: 0x00121774 File Offset: 0x0011F974
		private bool UploadFile(FileUpload file, bool IsRequired, out string msg, out string filePath)
		{
			string str = this.GetColumnId() + "-" + this._configId;
			if (file.HasFile)
			{
				string contentType = file.PostedFile.ContentType;
				if (contentType == "image/jpeg" || contentType == "image/bmp" || contentType == "image/gif" || contentType == "image/png" || (file.ClientID == "fuBrowserIco" && contentType == "image/x-icon"))
				{
					string text = "/config/" + str + "/";
					string path = base.Server.MapPath(text);
					if (!Directory.Exists(path))
					{
						Directory.CreateDirectory(path);
					}
					string a;
					if ((a = file.ClientID.ToString()) != null)
					{
						if (!(a == "fuBrowserIco"))
						{
							if (!(a == "fuTopPic"))
							{
								if (!(a == "fuMidPic"))
								{
									if (a == "fuWelcomePic")
									{
										text += "welcome_logo.png";
									}
								}
								else
								{
									text += "login_middle.png";
								}
							}
							else
							{
								text += "login_top.png";
							}
						}
						else
						{
							text += "favicon.ico";
						}
					}
					file.PostedFile.SaveAs(base.Server.MapPath(text));
					filePath = text;
					msg = "";
					return true;
				}
				msg = "图片格式不正确！";
				filePath = "";
				return false;
			}
			else
			{
				if (IsRequired)
				{
					msg = "请选择要上传的文件！";
					filePath = "";
					return false;
				}
				msg = "";
				filePath = "";
				return true;
			}
		}

		// Token: 0x06000D5B RID: 3419 RVA: 0x00121910 File Offset: 0x0011FB10
		private bool CreateConfig(XmlDocument doc, string columnId)
		{
			XmlNode xmlNode = doc.SelectSingleNode("/config");
			if (xmlNode == null)
			{
				xmlNode = doc.CreateElement("config");
			}
			string value = this.txtDefaultIndex.Text.ToLower().Trim();
			XmlElement xmlElement = doc.CreateElement("Area");
			this.modelArea = this.bllArea.GetModel(int.Parse(columnId));
			xmlElement.SetAttribute("id", this.modelArea.ColumnID.ToString());
			xmlElement.SetAttribute("path", this.modelArea.ColumnPath.ToString());
			xmlElement.SetAttribute("name", "");
			xmlElement.SetAttribute("configId", this._configId);
			xmlElement.SetAttribute("domain", this._domain);
			xmlElement.SetAttribute("defaultIndex", value);
			XmlNode xmlNode2 = doc.CreateElement("login");
			XmlNode newChild = doc.CreateElement("midBgcolor");
			XmlNode newChild2 = doc.CreateElement("topPic");
			XmlNode newChild3 = doc.CreateElement("midPic");
			XmlNode newChild4 = doc.CreateElement("bottomInfo");
			XmlNode newChild5 = doc.CreateElement("midLoginBgcolor");
			XmlNode newChild6 = doc.CreateElement("midLoginMsgColor");
			XmlNode newChild7 = doc.CreateElement("midLoginForgetColor");
			XmlNode newChild8 = doc.CreateElement("midLoginTextColor");
			XmlNode newChild9 = doc.CreateElement("midLoginTipColor");
			XmlNode newChild10 = doc.CreateElement("midLoginBorderBtnColor");
			XmlNode newChild11 = doc.CreateElement("midLoginBtnHoverColor");
			XmlNode newChild12 = doc.CreateElement("midLoginIconColor");
			xmlNode2.AppendChild(newChild5);
			xmlNode2.AppendChild(newChild6);
			xmlNode2.AppendChild(newChild7);
			xmlNode2.AppendChild(newChild8);
			xmlNode2.AppendChild(newChild9);
			xmlNode2.AppendChild(newChild10);
			xmlNode2.AppendChild(newChild11);
			xmlNode2.AppendChild(newChild12);
			xmlNode2.AppendChild(newChild);
			xmlNode2.AppendChild(newChild2);
			xmlNode2.AppendChild(newChild3);
			xmlNode2.AppendChild(newChild4);
			XmlNode xmlNode3 = doc.CreateElement("welcome");
			XmlNode newChild13 = doc.CreateElement("logoPic");
			xmlNode3.AppendChild(newChild13);
			XmlNode xmlNode4 = doc.CreateElement("browser");
			XmlNode newChild14 = doc.CreateElement("ico");
			xmlNode4.AppendChild(newChild14);
			xmlElement.AppendChild(xmlNode2);
			xmlElement.AppendChild(xmlNode3);
			xmlElement.AppendChild(xmlNode4);
			xmlNode.AppendChild(xmlElement);
			return true;
		}

		// Token: 0x06000D5C RID: 3420 RVA: 0x00121B68 File Offset: 0x0011FD68
		protected void btnSave_Click(object sender, EventArgs e)
		{
			this.aTopPicPreview.Attributes["style"] = "display:none";
			this.aMidPicPreview.Attributes["style"] = "display:none";
			this.aWelcomePicPreview.Attributes["style"] = "display:none";
			this.txtTopPic.Text = "";
			this.txtMidPic.Text = "";
			this.txtWelcomePic.Text = "";
			this.txtBrowserIco.Text = "";
			XmlDocument xmlDocument = new XmlDocument();
			xmlDocument.Load(base.Server.MapPath("/config/site.config.xml"));
			string columnId = this.GetColumnId();
			if (xmlDocument.SelectSingleNode(string.Format("/config/Area[@id='{0}'][@configId='{1}']", columnId, this._configId)) == null)
			{
				this.CreateConfig(xmlDocument, columnId);
			}
			XmlNode xmlNode = xmlDocument.SelectSingleNode(string.Format("/config/Area[@id='{0}'][@configId='{1}']", columnId, this._configId));
			xmlNode.Attributes["name"].Value = this.lblName.Text;
			xmlNode.Attributes["defaultIndex"].Value = DESEncrypt.Encrypt(this.txtDefaultIndex.Text.Trim(), "Xue@Yun%66");
			string empty = string.Empty;
			string empty2 = string.Empty;
			string empty3 = string.Empty;
			string empty4 = string.Empty;
			XmlNode xmlNode2 = xmlDocument.SelectSingleNode(string.Format("/config/Area[@id='{0}'][@configId='{1}']/login/midLoginBgcolor", columnId, this._configId));
			if (xmlNode2 != null)
			{
				if (string.IsNullOrEmpty(this.txtMid_bgcolor.Text.Trim()))
				{
					xmlNode2.InnerText = this._midLoginBgcolor;
				}
				else
				{
					xmlNode2.InnerText = this.txtMid_login_bgcolor.Text.Trim();
				}
			}
			XmlNode xmlNode3 = xmlDocument.SelectSingleNode(string.Format("/config/Area[@id='{0}'][@configId='{1}']/login/midLoginMsgColor", columnId, this._configId));
			if (xmlNode3 != null)
			{
				if (string.IsNullOrEmpty(this.txtMid_login_msgcolor.Text.Trim()))
				{
					xmlNode3.InnerText = this._midLoginMsgColor;
				}
				else
				{
					xmlNode3.InnerText = this.txtMid_login_msgcolor.Text.Trim();
				}
			}
			XmlNode xmlNode4 = xmlDocument.SelectSingleNode(string.Format("/config/Area[@id='{0}'][@configId='{1}']/login/midLoginForgetColor", columnId, this._configId));
			if (xmlNode4 != null)
			{
				if (string.IsNullOrEmpty(this.txtMid_login_forgetcolor.Text.Trim()))
				{
					xmlNode4.InnerText = this._midLoginForgetColor;
				}
				else
				{
					xmlNode4.InnerText = this.txtMid_login_forgetcolor.Text.Trim();
				}
			}
			XmlNode xmlNode5 = xmlDocument.SelectSingleNode(string.Format("/config/Area[@id='{0}'][@configId='{1}']/login/midLoginTextColor", columnId, this._configId));
			if (xmlNode5 != null)
			{
				if (string.IsNullOrEmpty(this.txtMid_login_textColor.Text.Trim()))
				{
					xmlNode5.InnerText = this._midLoginTextColor;
				}
				else
				{
					xmlNode5.InnerText = this.txtMid_login_textColor.Text.Trim();
				}
			}
			XmlNode xmlNode6 = xmlDocument.SelectSingleNode(string.Format("/config/Area[@id='{0}'][@configId='{1}']/login/midLoginTipColor", columnId, this._configId));
			if (xmlNode6 != null)
			{
				if (string.IsNullOrEmpty(this.txtMid_login_tipColor.Text.Trim()))
				{
					xmlNode6.InnerText = this._midLoginTipColor;
				}
				else
				{
					xmlNode6.InnerText = this.txtMid_login_tipColor.Text.Trim();
				}
			}
			XmlNode xmlNode7 = xmlDocument.SelectSingleNode(string.Format("/config/Area[@id='{0}'][@configId='{1}']/login/midLoginBorderBtnColor", columnId, this._configId));
			if (xmlNode7 != null)
			{
				if (string.IsNullOrEmpty(this.txtMid_login_borderBtnColor.Text.Trim()))
				{
					xmlNode7.InnerText = this._midLoginBorderBtnColor;
				}
				else
				{
					xmlNode7.InnerText = this.txtMid_login_borderBtnColor.Text.Trim();
				}
			}
			XmlNode xmlNode8 = xmlDocument.SelectSingleNode(string.Format("/config/Area[@id='{0}'][@configId='{1}']/login/midLoginBtnHoverColor", columnId, this._configId));
			if (xmlNode8 != null)
			{
				if (string.IsNullOrEmpty(this.txtMid_login_btnHoverColor.Text.Trim()))
				{
					xmlNode8.InnerText = this._midLoginBtnHoverColor;
				}
				else
				{
					xmlNode8.InnerText = this.txtMid_login_btnHoverColor.Text.Trim();
				}
			}
			XmlNode xmlNode9 = xmlDocument.SelectSingleNode(string.Format("/config/Area[@id='{0}'][@configId='{1}']/login/midLoginIconColor", columnId, this._configId));
			if (xmlNode9 != null)
			{
				if (string.IsNullOrEmpty(this.txtMid_login_iconColor.Text.Trim()))
				{
					xmlNode9.InnerText = this._midLoginIconColor;
				}
				else
				{
					xmlNode9.InnerText = this.txtMid_login_iconColor.Text.Trim();
				}
			}
			XmlNode xmlNode10 = xmlDocument.SelectSingleNode(string.Format("/config/Area[@id='{0}'][@configId='{1}']/login/midBgcolor", columnId, this._configId));
			if (xmlNode10 != null)
			{
				if (string.IsNullOrEmpty(this.txtMid_bgcolor.Text.Trim()))
				{
					xmlNode10.InnerText = this._midBgcolor;
				}
				else
				{
					xmlNode10.InnerText = this.txtMid_bgcolor.Text.Trim();
				}
			}
			string empty5 = string.Empty;
			if (this.fuBrowserIco.HasFile)
			{
				if (!this.UploadFile(this.fuBrowserIco, false, out empty5, out empty))
				{
					MessageBox.Show(this, empty5);
					return;
				}
				XmlNode xmlNode11 = xmlDocument.SelectSingleNode(string.Format("/config/Area[@id='{0}'][@configId='{1}']/browser/ico", columnId, this._configId));
				if (xmlNode11 != null)
				{
					xmlNode11.InnerText = empty;
				}
			}
			if (this.fuTopPic.HasFile)
			{
				if (!this.UploadFile(this.fuTopPic, true, out empty5, out empty2))
				{
					MessageBox.Show(this, empty5);
					return;
				}
				XmlNode xmlNode12 = xmlDocument.SelectSingleNode(string.Format("/config/Area[@id='{0}'][@configId='{1}']/login/topPic", columnId, this._configId));
				if (xmlNode12 != null)
				{
					xmlNode12.InnerText = empty2;
				}
			}
			else
			{
				if (string.IsNullOrEmpty(base.Request.Form["txtTopPic"].ToString()))
				{
					MessageBox.Show(this, "请选择登录页顶部图片！");
					return;
				}
				if (!File.Exists(base.Server.MapPath(base.Request.Form["txtTopPic"].ToString())))
				{
					MessageBox.Show(this, "登录页顶部图片不存在！");
					return;
				}
			}
			if (this.fuMidPic.HasFile)
			{
				if (!this.UploadFile(this.fuMidPic, true, out empty5, out empty3))
				{
					MessageBox.Show(this, empty5);
					return;
				}
				XmlNode xmlNode13 = xmlDocument.SelectSingleNode(string.Format("/config/Area[@id='{0}'][@configId='{1}']/login/midPic", columnId, this._configId));
				if (xmlNode13 != null)
				{
					xmlNode13.InnerText = empty3;
				}
			}
			else
			{
				if (string.IsNullOrEmpty(base.Request.Form["txtMidPic"].ToString()))
				{
					MessageBox.Show(this, "请选择登录页中间图片！");
					return;
				}
				if (!File.Exists(base.Server.MapPath(base.Request.Form["txtMidPic"].ToString())))
				{
					MessageBox.Show(this, "登录页中间图片不存在！");
					return;
				}
			}
			if (this.fuWelcomePic.HasFile)
			{
				if (!this.UploadFile(this.fuWelcomePic, true, out empty5, out empty4))
				{
					MessageBox.Show(this, empty5);
					return;
				}
				XmlNode xmlNode14 = xmlDocument.SelectSingleNode(string.Format("/config/Area[@id='{0}'][@configId='{1}']/welcome/logoPic", columnId, this._configId));
				if (xmlNode14 != null)
				{
					xmlNode14.InnerText = empty4;
				}
			}
			else
			{
				if (string.IsNullOrEmpty(base.Request.Form["txtWelcomePic"].ToString()))
				{
					MessageBox.Show(this, "请选择数据中心引导页图片！");
					return;
				}
				if (!File.Exists(base.Server.MapPath(base.Request.Form["txtWelcomePic"].ToString())))
				{
					MessageBox.Show(this, "数据中心引导页图片不存在！");
					return;
				}
			}
			XmlNode xmlNode15 = xmlDocument.SelectSingleNode(string.Format("/config/Area[@id='{0}'][@configId='{1}']/login/bottomInfo", columnId, this._configId));
			xmlNode15.InnerText = this.hidBottomInfo.Value.ToString();
			xmlDocument.Save(base.Server.MapPath("/config/site.config.xml"));
			this.aTopPicPreview.Attributes["style"] = "display:inline-block";
			this.aMidPicPreview.Attributes["style"] = "display:inline-block";
			this.aWelcomePicPreview.Attributes["style"] = "display:inline-block";
			this.txtTopPic.Text = empty2;
			this.txtMidPic.Text = empty3;
			this.txtWelcomePic.Text = empty4;
			MessageBox.ShowAndRedirect(this, "保存成功！", "/admin/SysAdmin/JC_Config.aspx?MenuId=" + base.Request.QueryString["MenuId"]);
		}

		// Token: 0x06000D5D RID: 3421 RVA: 0x00122354 File Offset: 0x00120554
		protected void btnBack_Click(object sender, EventArgs e)
		{
			base.Response.Redirect("/admin/SysAdmin/JC_Config.aspx?MenuId=" + base.Request.QueryString["MenuId"]);
		}

		// Token: 0x04001C91 RID: 7313
		private string strColumnId = string.Empty;

		// Token: 0x04001C92 RID: 7314
		private YunEdu.Model.BM_Areas modelArea = new YunEdu.Model.BM_Areas();

		// Token: 0x04001C93 RID: 7315
		private YunEdu.BLL.BM_Areas bllArea = new YunEdu.BLL.BM_Areas();

		// Token: 0x04001C94 RID: 7316
		private string _midBgcolor = "#448ACA";

		// Token: 0x04001C95 RID: 7317
		private string _midLoginBgcolor = "#4275AD";

		// Token: 0x04001C96 RID: 7318
		private string _midLoginTextColor = "#ffffff";

		// Token: 0x04001C97 RID: 7319
		private string _midLoginTipColor = "#bbbbbb";

		// Token: 0x04001C98 RID: 7320
		private string _midLoginBorderBtnColor = "#84D3FF";

		// Token: 0x04001C99 RID: 7321
		private string _midLoginBtnHoverColor = "#ffffff";

		// Token: 0x04001C9A RID: 7322
		private string _midLoginIconColor = "#f6ffff";

		// Token: 0x04001C9B RID: 7323
		private string _midLoginForgetColor = "#ffffff";

		// Token: 0x04001C9C RID: 7324
		private string _midLoginMsgColor = "#ffd800";

		// Token: 0x04001C9D RID: 7325
		private string _domain = "";

		// Token: 0x04001C9E RID: 7326
		private string _configId = "";

		// Token: 0x04001C9F RID: 7327
		protected HtmlForm form1;

		// Token: 0x04001CA0 RID: 7328
		protected Panel pnlArea;

		// Token: 0x04001CA1 RID: 7329
		protected Panel pnlSchool;

		// Token: 0x04001CA2 RID: 7330
		protected DropDownList S1;

		// Token: 0x04001CA3 RID: 7331
		protected DropDownList S2;

		// Token: 0x04001CA4 RID: 7332
		protected DropDownList S3;

		// Token: 0x04001CA5 RID: 7333
		protected DropDownList ddlChildSchool;

		// Token: 0x04001CA6 RID: 7334
		protected Label lblAreaName;

		// Token: 0x04001CA7 RID: 7335
		protected TextBox txtDefaultIndex;

		// Token: 0x04001CA8 RID: 7336
		protected Label lblName;

		// Token: 0x04001CA9 RID: 7337
		protected TextBox txtMid_login_bgcolor;

		// Token: 0x04001CAA RID: 7338
		protected TextBox txtMid_login_bgcolor_SelectColor;

		// Token: 0x04001CAB RID: 7339
		protected TextBox txtMid_login_msgcolor;

		// Token: 0x04001CAC RID: 7340
		protected TextBox txtMid_login_msgcolor_SelectColor;

		// Token: 0x04001CAD RID: 7341
		protected TextBox txtMid_login_forgetcolor;

		// Token: 0x04001CAE RID: 7342
		protected TextBox txtMid_login_forgetcolor_SelectColor;

		// Token: 0x04001CAF RID: 7343
		protected TextBox txtMid_bgcolor;

		// Token: 0x04001CB0 RID: 7344
		protected TextBox txtMid_bgcolor_SelectColor;

		// Token: 0x04001CB1 RID: 7345
		protected TextBox txtMid_login_textColor;

		// Token: 0x04001CB2 RID: 7346
		protected TextBox txtMid_login_textColor_SelectColor;

		// Token: 0x04001CB3 RID: 7347
		protected TextBox txtBrowserIco;

		// Token: 0x04001CB4 RID: 7348
		protected FileUpload fuBrowserIco;

		// Token: 0x04001CB5 RID: 7349
		protected Image imgBrowserIco;

		// Token: 0x04001CB6 RID: 7350
		protected TextBox txtMid_login_tipColor;

		// Token: 0x04001CB7 RID: 7351
		protected TextBox txtMid_login_tipColor_SelectColor;

		// Token: 0x04001CB8 RID: 7352
		protected TextBox txtTopPic;

		// Token: 0x04001CB9 RID: 7353
		protected FileUpload fuTopPic;

		// Token: 0x04001CBA RID: 7354
		protected HtmlAnchor aTopPicPreview;

		// Token: 0x04001CBB RID: 7355
		protected TextBox txtMid_login_borderBtnColor;

		// Token: 0x04001CBC RID: 7356
		protected TextBox txtMid_login_borderBtnColor_SelectColor;

		// Token: 0x04001CBD RID: 7357
		protected TextBox txtMidPic;

		// Token: 0x04001CBE RID: 7358
		protected FileUpload fuMidPic;

		// Token: 0x04001CBF RID: 7359
		protected HtmlAnchor aMidPicPreview;

		// Token: 0x04001CC0 RID: 7360
		protected TextBox txtMid_login_btnHoverColor;

		// Token: 0x04001CC1 RID: 7361
		protected TextBox txtMid_login_btnHoverColor_SelectColor;

		// Token: 0x04001CC2 RID: 7362
		protected TextBox txtWelcomePic;

		// Token: 0x04001CC3 RID: 7363
		protected FileUpload fuWelcomePic;

		// Token: 0x04001CC4 RID: 7364
		protected HtmlAnchor aWelcomePicPreview;

		// Token: 0x04001CC5 RID: 7365
		protected TextBox txtMid_login_iconColor;

		// Token: 0x04001CC6 RID: 7366
		protected TextBox txtMid_login_iconColor_SelectColor;

		// Token: 0x04001CC7 RID: 7367
		protected HiddenField hidBottomInfo;

		// Token: 0x04001CC8 RID: 7368
		protected Button btnSave;

		// Token: 0x04001CC9 RID: 7369
		protected Button btnBack;

		// Token: 0x04001CCA RID: 7370
		protected HiddenField hidSchoolId;

		// Token: 0x04001CCB RID: 7371
		protected HiddenField hidChildSchool;
	}
}
