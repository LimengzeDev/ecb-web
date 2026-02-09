using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Data;
using System.Linq;
using System.Text;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Newtonsoft.Json;
using YunEdu.BLL;
using YunEdu.Model;

namespace XYAddress.Grade
{
	// Token: 0x02000009 RID: 9
	[ToolboxData("<{0}:Address_Grade runat=server DefaultColumnPath=1></{0}:Address_Grade>")]
	public class Address_Grade : WebControl, IPostBackEventHandler, IPostBackDataHandler, ICallbackEventHandler
	{
		// Token: 0x0600004F RID: 79 RVA: 0x000038BC File Offset: 0x00001ABC
		public Address_Grade()
		{
			this._tabs.Add("省份");
			this._tabs.Add("城市");
			this._tabs.Add("县区");
			this._tabs.Add("学校");
			this._tabs.Add("附属学校");
			this._tabs.Add("年级");
		}

		// Token: 0x17000010 RID: 16
		// (get) Token: 0x06000050 RID: 80 RVA: 0x00003958 File Offset: 0x00001B58
		protected override HtmlTextWriterTag TagKey
		{
			get
			{
				return HtmlTextWriterTag.Div;
			}
		}

		// Token: 0x17000011 RID: 17
		// (get) Token: 0x06000051 RID: 81 RVA: 0x0000396C File Offset: 0x00001B6C
		// (set) Token: 0x06000052 RID: 82 RVA: 0x000039AD File Offset: 0x00001BAD
		[Description("获取当前选定的地区id")]
		[Browsable(false)]
		public string CurrentColumnId
		{
			get
			{
				return (this.ViewState["CurrentColumnId"] == null) ? string.Empty : ((string)this.ViewState["CurrentColumnId"]);
			}
			set
			{
				this.ViewState["CurrentColumnId"] = value;
			}
		}

		// Token: 0x17000012 RID: 18
		// (get) Token: 0x06000053 RID: 83 RVA: 0x000039C4 File Offset: 0x00001BC4
		// (set) Token: 0x06000054 RID: 84 RVA: 0x00003A05 File Offset: 0x00001C05
		[Description("当前选中的地区Path")]
		[Browsable(false)]
		public string CurrentColumnPath
		{
			get
			{
				return (this.ViewState["CurrentColumnPath"] == null) ? string.Empty : ((string)this.ViewState["CurrentColumnPath"]);
			}
			set
			{
				this.ViewState["CurrentColumnPath"] = value;
			}
		}

		// Token: 0x17000013 RID: 19
		// (get) Token: 0x06000055 RID: 85 RVA: 0x00003A1C File Offset: 0x00001C1C
		// (set) Token: 0x06000056 RID: 86 RVA: 0x00003A5D File Offset: 0x00001C5D
		[Browsable(false)]
		[Description("当前年级Id")]
		public string GradeId
		{
			get
			{
				return (this.ViewState["GradeId"] == null) ? string.Empty : ((string)this.ViewState["GradeId"]);
			}
			set
			{
				this.ViewState["GradeId"] = value;
			}
		}

		// Token: 0x17000014 RID: 20
		// (get) Token: 0x06000057 RID: 87 RVA: 0x00003A74 File Offset: 0x00001C74
		// (set) Token: 0x06000058 RID: 88 RVA: 0x00003AB5 File Offset: 0x00001CB5
		[Description("控件加载时的默认地区值")]
		[Browsable(true)]
		[Category("Data")]
		[DefaultValue("1")]
		public string DefaultColumnPath
		{
			get
			{
				return (this.ViewState["DefaultColumnPath"] == null) ? string.Empty : ((string)this.ViewState["DefaultColumnPath"]);
			}
			set
			{
				this.ViewState["DefaultColumnPath"] = value;
			}
		}

		// Token: 0x17000015 RID: 21
		// (get) Token: 0x06000059 RID: 89 RVA: 0x00003ACC File Offset: 0x00001CCC
		// (set) Token: 0x0600005A RID: 90 RVA: 0x00003B0D File Offset: 0x00001D0D
		[Description("脚本回调方法，市选择改变时调用的方法名")]
		[DefaultValue("")]
		[Browsable(true)]
		[Category("Action")]
		public string CityChangeFun
		{
			get
			{
				return (this.ViewState["CityChangeFun"] == null) ? string.Empty : ((string)this.ViewState["CityChangeFun"]);
			}
			set
			{
				this.ViewState["CityChangeFun"] = value;
			}
		}

		// Token: 0x17000016 RID: 22
		// (get) Token: 0x0600005B RID: 91 RVA: 0x00003B24 File Offset: 0x00001D24
		// (set) Token: 0x0600005C RID: 92 RVA: 0x00003B65 File Offset: 0x00001D65
		[Description("脚本回调方法，县区选择改变时调用的方法名")]
		[Browsable(true)]
		[Category("Action")]
		[DefaultValue("")]
		public string DistrictChangeFun
		{
			get
			{
				return (this.ViewState["DistrictChangeFun"] == null) ? string.Empty : ((string)this.ViewState["DistrictChangeFun"]);
			}
			set
			{
				this.ViewState["DistrictChangeFun"] = value;
			}
		}

		// Token: 0x17000017 RID: 23
		// (get) Token: 0x0600005D RID: 93 RVA: 0x00003B7C File Offset: 0x00001D7C
		// (set) Token: 0x0600005E RID: 94 RVA: 0x00003BBD File Offset: 0x00001DBD
		[Browsable(true)]
		[Description("脚本回调方法，学校选择改变时调用的方法名")]
		[Category("Action")]
		[DefaultValue("")]
		public string SchoolChangeFun
		{
			get
			{
				return (this.ViewState["SchoolChangeFun"] == null) ? string.Empty : ((string)this.ViewState["SchoolChangeFun"]);
			}
			set
			{
				this.ViewState["SchoolChangeFun"] = value;
			}
		}

		// Token: 0x17000018 RID: 24
		// (get) Token: 0x0600005F RID: 95 RVA: 0x00003BD4 File Offset: 0x00001DD4
		// (set) Token: 0x06000060 RID: 96 RVA: 0x00003C15 File Offset: 0x00001E15
		[Browsable(true)]
		[DefaultValue("")]
		[Description("脚本回调方法，选择改变时调用的方法名")]
		[Category("Action")]
		public string SelectChangeFun
		{
			get
			{
				return (this.ViewState["SelectChangeFun"] == null) ? string.Empty : ((string)this.ViewState["SelectChangeFun"]);
			}
			set
			{
				this.ViewState["SelectChangeFun"] = value;
			}
		}

		// Token: 0x17000019 RID: 25
		// (get) Token: 0x06000061 RID: 97 RVA: 0x00003C2C File Offset: 0x00001E2C
		// (set) Token: 0x06000062 RID: 98 RVA: 0x00003C6D File Offset: 0x00001E6D
		[Browsable(false)]
		[Category("Data")]
		[Description("设置控件数据源路径,需要json格式的")]
		private string DataSourcePath
		{
			get
			{
				return (this.ViewState["DataSourcePath"] == null) ? string.Empty : ((string)this.ViewState["DataSourcePath"]);
			}
			set
			{
				this.ViewState["DataSourcePath"] = value;
			}
		}

		// Token: 0x06000063 RID: 99 RVA: 0x00003C84 File Offset: 0x00001E84
		protected override void OnLoad(EventArgs e)
		{
			base.OnLoad(e);
			this.Page.ClientScript.GetCallbackEventReference(this, "", "", "");
			this.Page.RegisterRequiresPostBack(this);
			this.Page.ClientScript.GetPostBackEventReference(new PostBackOptions(this));
		}

		// Token: 0x06000064 RID: 100 RVA: 0x00003CE0 File Offset: 0x00001EE0
		protected override void OnPreRender(EventArgs e)
		{
			if (this.Visible)
			{
				if (this.Page.Header.FindControl("AddressCss") == null)
				{
					HtmlLink htmlLink = new HtmlLink();
					htmlLink.ID = "AddressCss";
					htmlLink.Href = this.Page.ClientScript.GetWebResourceUrl(base.GetType(), "XYAddress.css.address.css");
					htmlLink.Attributes.Add("rel", "stylesheet");
					htmlLink.Attributes.Add("type", "text/css");
					this.Page.Header.Controls.Add(htmlLink);
				}
				if (this.Enabled)
				{
					this.RegisterInternalJsFile(this, "XYAddress.js.Address_Grade.js");
					if (!string.IsNullOrEmpty(this.DataSourcePath))
					{
						this.RegisterJsFile(this, this.DataSourcePath);
					}
				}
				string currentColumnPath = (!string.IsNullOrEmpty(this.CurrentColumnPath)) ? this.CurrentColumnPath : this.DefaultColumnPath;
				this.CurrentColumnPath = currentColumnPath;
				StringBuilder stringBuilder = new StringBuilder();
				StringBuilder stringBuilder2 = new StringBuilder();
				Address_Grade.CitySelectChangedEventHandler citySelectChangedEventHandler = (Address_Grade.CitySelectChangedEventHandler)base.Events[Address_Grade.EventCitySelectChanged];
				Address_Grade.DistrictSelectChangedEventHandler districtSelectChangedEventHandler = (Address_Grade.DistrictSelectChangedEventHandler)base.Events[Address_Grade.EventDistrictSelectChanged];
				Address_Grade.SchoolSelectChangedEventHandler schoolSelectChangedEventHandler = (Address_Grade.SchoolSelectChangedEventHandler)base.Events[Address_Grade.EventSchoolSelectChanged];
				Address_Grade.SelectChangedEventHandler selectChangedEventHandler = (Address_Grade.SelectChangedEventHandler)base.Events[Address_Grade.EventSelectChanged];
				stringBuilder2.AppendFormat("defaultColumnPath:'{0}',", this.DefaultColumnPath);
				stringBuilder2.AppendFormat("currentColumnPath:'{0}',", this.CurrentColumnPath);
				stringBuilder2.AppendFormat("cityHandler:{0},", (citySelectChangedEventHandler != null).ToString().ToLower());
				stringBuilder2.AppendFormat("districtHandler:{0},", (districtSelectChangedEventHandler != null).ToString().ToLower());
				stringBuilder2.AppendFormat("schoolHandler:{0},", (schoolSelectChangedEventHandler != null).ToString().ToLower());
				stringBuilder2.AppendFormat("selectChangeHandler:{0},", (selectChangedEventHandler != null).ToString().ToLower());
				stringBuilder2.Append("callback:{");
				stringBuilder2.AppendFormat("onCityChanged:{0},", (!string.IsNullOrEmpty(this.CityChangeFun)) ? this.CityChangeFun : "null");
				stringBuilder2.AppendFormat("onDistrictChanged:{0},", (!string.IsNullOrEmpty(this.DistrictChangeFun)) ? this.DistrictChangeFun : "null");
				stringBuilder2.AppendFormat("onSchoolChanged:{0},", (!string.IsNullOrEmpty(this.SchoolChangeFun)) ? this.SchoolChangeFun : "null");
				stringBuilder2.AppendFormat("onSelectChanged:{0}", (!string.IsNullOrEmpty(this.SelectChangeFun)) ? this.SelectChangeFun : "null");
				stringBuilder2.Append("}");
				stringBuilder.AppendLine("$(function () {");
				stringBuilder.AppendFormat("$.fn.AddressGrade.init('" + this.ClientID + "',{{{0}}});", stringBuilder2.ToString());
				stringBuilder.AppendLine("});");
				this.RegisterJsScript(this, stringBuilder.ToString());
			}
		}

		// Token: 0x06000065 RID: 101 RVA: 0x00004010 File Offset: 0x00002210
		protected override void RenderContents(HtmlTextWriter writer)
		{
			if (this.Visible)
			{
				this.RenderHtmls(writer);
			}
		}

		// Token: 0x06000066 RID: 102 RVA: 0x00004038 File Offset: 0x00002238
		public bool LoadPostData(string postDataKey, NameValueCollection postCollection)
		{
			string text = postCollection[postDataKey + "_hid"];
			if (text != null && text.Trim().Length > 0)
			{
				try
				{
					if (!this.CurrentColumnPath.Equals(text))
					{
						this.CurrentColumnPath = text;
					}
				}
				catch
				{
				}
			}
			return true;
		}

		// Token: 0x06000067 RID: 103 RVA: 0x000040B0 File Offset: 0x000022B0
		public void RaisePostDataChangedEvent()
		{
		}

		// Token: 0x06000068 RID: 104 RVA: 0x000040B4 File Offset: 0x000022B4
		public void RaisePostBackEvent(string eventArgument)
		{
			int num = this.CurrentColumnPath.Split(new char[]
			{
				'|'
			}).Length;
			if (num > 1)
			{
				switch (num)
				{
				case 2:
					this.OnCitySelectChanged(new EventArgs());
					break;
				case 3:
					this.OnDistrictSelectChanged(new EventArgs());
					break;
				case 4:
				case 5:
					this.OnSchoolSelectChanged(new EventArgs());
					break;
				}
				this.OnSelectChanged(new EventArgs());
			}
		}

		// Token: 0x06000069 RID: 105 RVA: 0x00004140 File Offset: 0x00002340
		private void RenderHtmls(HtmlTextWriter writer)
		{
			string webResourceUrl = this.Page.ClientScript.GetWebResourceUrl(base.GetType(), "XYAddress.image.up_down.png");
			writer.AddAttribute("default", this.DefaultColumnPath);
			writer.AddAttribute(HtmlTextWriterAttribute.Class, "addr-select");
			writer.RenderBeginTag(HtmlTextWriterTag.Div);
			writer.AddAttribute(HtmlTextWriterAttribute.Class, "city-title");
			writer.AddAttribute(HtmlTextWriterAttribute.Tabindex, "0");
			writer.RenderBeginTag(HtmlTextWriterTag.Div);
			this.CreateTitle(writer);
			writer.RenderEndTag();
			writer.AddAttribute(HtmlTextWriterAttribute.Class, "addr-menu-button-dropdown");
			writer.AddStyleAttribute("Background", "url(" + webResourceUrl + ") -10px -25px no-repeat;");
			writer.RenderBeginTag(HtmlTextWriterTag.Div);
			writer.RenderEndTag();
			writer.AddAttribute(HtmlTextWriterAttribute.Class, "ks-overlay ks-overlay-hidden");
			writer.RenderBeginTag(HtmlTextWriterTag.Div);
			writer.AddAttribute(HtmlTextWriterAttribute.Class, "ks-overlay-content");
			writer.RenderBeginTag(HtmlTextWriterTag.Div);
			writer.AddAttribute(HtmlTextWriterAttribute.Class, "city-select-warp");
			writer.RenderBeginTag(HtmlTextWriterTag.Div);
			writer.AddAttribute(HtmlTextWriterAttribute.Class, "city-select-tab");
			writer.RenderBeginTag(HtmlTextWriterTag.Div);
			this.CreateTabs(writer);
			writer.RenderEndTag();
			writer.AddAttribute(HtmlTextWriterAttribute.Class, "city-select-content");
			writer.RenderBeginTag(HtmlTextWriterTag.Div);
			this.CreateTabContents(writer);
			writer.RenderEndTag();
			writer.RenderEndTag();
			writer.RenderEndTag();
			writer.RenderEndTag();
			writer.AddAttribute(HtmlTextWriterAttribute.Type, "hidden");
			writer.AddAttribute(HtmlTextWriterAttribute.Value, this.CurrentColumnPath);
			writer.AddAttribute(HtmlTextWriterAttribute.Id, this.ClientID + "_hid");
			writer.AddAttribute(HtmlTextWriterAttribute.Name, this.UniqueID + "_hid");
			writer.RenderBeginTag(HtmlTextWriterTag.Input);
			writer.RenderEndTag();
			writer.RenderEndTag();
		}

		// Token: 0x0600006A RID: 106 RVA: 0x00004310 File Offset: 0x00002510
		private void CreateTitle(HtmlTextWriter writer)
		{
			if (!string.IsNullOrEmpty(this.CurrentColumnPath))
			{
				string[] array = this.CurrentColumnPath.Split(new char[]
				{
					'|'
				});
				YunEdu.BLL.BM_Areas bm_Areas = new YunEdu.BLL.BM_Areas();
				for (int i = 0; i < array.Length; i++)
				{
					string value = ((i == 0) ? "" : "/") + bm_Areas.GetModel(int.Parse(array[i])).AreaName.Trim();
					writer.AddStyleAttribute(HtmlTextWriterStyle.Color, "#cfcfcf");
					writer.RenderBeginTag(HtmlTextWriterTag.Span);
					writer.Write(value);
					writer.RenderEndTag();
				}
			}
			else
			{
				writer.AddStyleAttribute(HtmlTextWriterStyle.Color, "#cfcfcf");
				writer.RenderBeginTag(HtmlTextWriterTag.Span);
				writer.Write("请选择");
				writer.RenderEndTag();
			}
		}

		// Token: 0x0600006B RID: 107 RVA: 0x000043EC File Offset: 0x000025EC
		private void CreateTabs(HtmlTextWriter writer)
		{
			string[] array = this.DefaultColumnPath.Split(new char[]
			{
				'|'
			});
			string[] array2 = this.CurrentColumnPath.Split(new char[]
			{
				'|'
			});
			int num = array2.Length;
			if (num > 4)
			{
				this._isHasChildSchool = true;
			}
			else if (num == 4)
			{
				int listCount = new YunEdu.BLL.BM_Areas().GetListCount("ParentID=" + array2.Last<string>() + " and IsSub=0");
				if (listCount > 0)
				{
					this._isHasChildSchool = true;
				}
			}
			switch (array.Length)
			{
			case 1:
				writer.AddAttribute("attr-cont", "city-city");
				writer.RenderBeginTag(HtmlTextWriterTag.A);
				writer.Write(this._tabs[1]);
				writer.RenderEndTag();
				writer.AddAttribute("attr-cont", "city-district");
				writer.RenderBeginTag(HtmlTextWriterTag.A);
				writer.Write(this._tabs[2]);
				writer.RenderEndTag();
				writer.AddAttribute("attr-cont", "city-school");
				writer.RenderBeginTag(HtmlTextWriterTag.A);
				writer.Write(this._tabs[3]);
				writer.RenderEndTag();
				if (this._isHasChildSchool)
				{
					writer.AddAttribute(HtmlTextWriterAttribute.Class, "childschool");
					writer.AddAttribute("attr-cont", "city-childschool");
					writer.RenderBeginTag(HtmlTextWriterTag.A);
					writer.Write(this._tabs[4]);
					writer.RenderEndTag();
				}
				break;
			case 2:
				writer.AddAttribute("attr-cont", "city-district");
				writer.RenderBeginTag(HtmlTextWriterTag.A);
				writer.Write(this._tabs[2]);
				writer.RenderEndTag();
				writer.AddAttribute("attr-cont", "city-school");
				writer.RenderBeginTag(HtmlTextWriterTag.A);
				writer.Write(this._tabs[3]);
				writer.RenderEndTag();
				if (this._isHasChildSchool)
				{
					writer.AddAttribute(HtmlTextWriterAttribute.Class, "childschool");
					writer.AddAttribute("attr-cont", "city-childschool");
					writer.RenderBeginTag(HtmlTextWriterTag.A);
					writer.Write(this._tabs[4]);
					writer.RenderEndTag();
				}
				break;
			case 3:
				writer.AddAttribute("attr-cont", "city-school");
				writer.RenderBeginTag(HtmlTextWriterTag.A);
				writer.Write(this._tabs[3]);
				writer.RenderEndTag();
				if (this._isHasChildSchool)
				{
					writer.AddAttribute(HtmlTextWriterAttribute.Class, "childschool");
					writer.AddAttribute("attr-cont", "city-childschool");
					writer.RenderBeginTag(HtmlTextWriterTag.A);
					writer.Write(this._tabs[4]);
					writer.RenderEndTag();
				}
				break;
			case 4:
				if (this._isHasChildSchool)
				{
					writer.AddAttribute(HtmlTextWriterAttribute.Class, "childschool");
					writer.AddAttribute("attr-cont", "city-childschool");
					writer.RenderBeginTag(HtmlTextWriterTag.A);
					writer.Write(this._tabs[4]);
					writer.RenderEndTag();
				}
				break;
			}
			writer.AddAttribute("attr-cont", "city-grades");
			writer.RenderBeginTag(HtmlTextWriterTag.A);
			writer.Write(this._tabs[5]);
			writer.RenderEndTag();
		}

		// Token: 0x0600006C RID: 108 RVA: 0x0000477C File Offset: 0x0000297C
		private void CreateTabContents(HtmlTextWriter writer)
		{
			string[] array = this.DefaultColumnPath.Split(new char[]
			{
				'|'
			});
			int num = this.CurrentColumnPath.Split(new char[]
			{
				'|'
			}).Length;
			switch (array.Length)
			{
			case 1:
				writer.AddAttribute(HtmlTextWriterAttribute.Class, "city-select city-city");
				writer.AddStyleAttribute(HtmlTextWriterStyle.Display, (num == 1) ? "" : "none");
				writer.AddAttribute("aria-level", "2");
				writer.RenderBeginTag(HtmlTextWriterTag.Div);
				writer.RenderEndTag();
				writer.AddAttribute(HtmlTextWriterAttribute.Class, "city-select city-district");
				writer.AddStyleAttribute(HtmlTextWriterStyle.Display, (num == 2) ? "" : "none");
				writer.AddAttribute("aria-level", "3");
				writer.RenderBeginTag(HtmlTextWriterTag.Div);
				writer.RenderEndTag();
				writer.AddAttribute(HtmlTextWriterAttribute.Class, "city-select city-school");
				if (!this._isHasChildSchool)
				{
					writer.AddStyleAttribute(HtmlTextWriterStyle.Display, (num >= 3) ? "" : "none");
				}
				else
				{
					writer.AddStyleAttribute(HtmlTextWriterStyle.Display, (num == 3) ? "" : "none");
				}
				writer.AddAttribute("aria-level", "4");
				writer.RenderBeginTag(HtmlTextWriterTag.Div);
				writer.RenderEndTag();
				if (this._isHasChildSchool)
				{
					writer.AddAttribute(HtmlTextWriterAttribute.Class, "city-select city-childschool");
					writer.AddStyleAttribute(HtmlTextWriterStyle.Display, (num >= 4) ? "" : "none");
					writer.AddAttribute("aria-level", "5");
					writer.RenderBeginTag(HtmlTextWriterTag.Div);
					writer.RenderEndTag();
				}
				break;
			case 2:
				writer.AddAttribute(HtmlTextWriterAttribute.Class, "city-select city-district");
				writer.AddStyleAttribute(HtmlTextWriterStyle.Display, (num == 2) ? "" : "none");
				writer.AddAttribute("aria-level", "3");
				writer.RenderBeginTag(HtmlTextWriterTag.Div);
				writer.RenderEndTag();
				writer.AddAttribute(HtmlTextWriterAttribute.Class, "city-select city-school");
				if (!this._isHasChildSchool)
				{
					writer.AddStyleAttribute(HtmlTextWriterStyle.Display, (num >= 3) ? "" : "none");
				}
				else
				{
					writer.AddStyleAttribute(HtmlTextWriterStyle.Display, (num == 3) ? "" : "none");
				}
				writer.AddAttribute("aria-level", "4");
				writer.RenderBeginTag(HtmlTextWriterTag.Div);
				writer.RenderEndTag();
				if (this._isHasChildSchool)
				{
					writer.AddAttribute(HtmlTextWriterAttribute.Class, "city-select city-childschool");
					writer.AddStyleAttribute(HtmlTextWriterStyle.Display, (num >= 4) ? "" : "none");
					writer.AddAttribute("aria-level", "5");
					writer.RenderBeginTag(HtmlTextWriterTag.Div);
					writer.RenderEndTag();
				}
				break;
			case 3:
				writer.AddAttribute(HtmlTextWriterAttribute.Class, "city-select city-school");
				if (!this._isHasChildSchool)
				{
					writer.AddStyleAttribute(HtmlTextWriterStyle.Display, (num >= 3) ? "" : "none");
				}
				else
				{
					writer.AddStyleAttribute(HtmlTextWriterStyle.Display, (num == 3) ? "" : "none");
				}
				writer.AddAttribute("aria-level", "4");
				writer.RenderBeginTag(HtmlTextWriterTag.Div);
				writer.RenderEndTag();
				if (this._isHasChildSchool)
				{
					writer.AddAttribute(HtmlTextWriterAttribute.Class, "city-select city-childschool");
					writer.AddStyleAttribute(HtmlTextWriterStyle.Display, (num >= 4) ? "" : "none");
					writer.AddAttribute("aria-level", "5");
					writer.RenderBeginTag(HtmlTextWriterTag.Div);
					writer.RenderEndTag();
				}
				break;
			case 4:
				if (this._isHasChildSchool)
				{
					writer.AddAttribute(HtmlTextWriterAttribute.Class, "city-select city-childschool");
					writer.AddStyleAttribute(HtmlTextWriterStyle.Display, "");
					writer.AddAttribute("aria-level", "5");
					writer.RenderBeginTag(HtmlTextWriterTag.Div);
					writer.RenderEndTag();
				}
				break;
			}
			writer.AddAttribute(HtmlTextWriterAttribute.Class, "city-select city-grades");
			writer.AddStyleAttribute(HtmlTextWriterStyle.Display, "");
			writer.AddAttribute("aria-level", "6");
			writer.RenderBeginTag(HtmlTextWriterTag.Div);
			writer.RenderEndTag();
		}

		// Token: 0x0600006D RID: 109 RVA: 0x00004BC8 File Offset: 0x00002DC8
		internal void RegisterInternalJsFile(Control control, string fileName)
		{
			string strLink = "<script src='" + this.Page.ClientScript.GetWebResourceUrl(base.GetType(), fileName) + "' type='text/javascript'></script>";
			Address_Grade.Register(control, strLink);
		}

		// Token: 0x0600006E RID: 110 RVA: 0x00004C08 File Offset: 0x00002E08
		internal void RegisterJsFile(Control control, string filePath)
		{
			string strLink = "<script src='" + filePath + "' type='text/javascript'></script>";
			Address_Grade.Register(control, strLink);
		}

		// Token: 0x0600006F RID: 111 RVA: 0x00004C30 File Offset: 0x00002E30
		internal void RegisterJsScript(Control control, string js)
		{
			string strLink = "<script>" + js + "</script>";
			Address_Grade.Register(control, strLink);
		}

		// Token: 0x06000070 RID: 112 RVA: 0x00004C58 File Offset: 0x00002E58
		private static void Register(Control control, string strLink)
		{
			bool flag = false;
			for (int i = 0; i < control.Page.Header.Controls.Count; i++)
			{
				LiteralControl literalControl = control.Page.Header.Controls[i] as LiteralControl;
				if (literalControl != null)
				{
					if (literalControl.Text == strLink)
					{
						flag = true;
						break;
					}
				}
			}
			if (!flag)
			{
				LiteralControl child = new LiteralControl(strLink);
				control.Page.Header.Controls.Add(child);
			}
		}

		// Token: 0x06000071 RID: 113 RVA: 0x00004CFC File Offset: 0x00002EFC
		public string GetCallbackResult()
		{
			return this._result;
		}

		// Token: 0x06000072 RID: 114 RVA: 0x00004D14 File Offset: 0x00002F14
		public void RaiseCallbackEvent(string eventArgument)
		{
			string[] array = eventArgument.Split(new char[]
			{
				'&'
			});
			for (int i = 0; i < array.Length; i++)
			{
				string[] array2 = array[i].Split(new char[]
				{
					'='
				});
				if (array2.Length == 2)
				{
					if (array2[0].ToLower().Equals("parentid"))
					{
						this.GetData(array2[1]);
					}
					else if (array2[0].ToLower().Equals("gradeParentId"))
					{
					}
				}
			}
		}

		// Token: 0x06000073 RID: 115 RVA: 0x00004DBC File Offset: 0x00002FBC
		private void GetData(string parentId)
		{
			int num = 0;
			if (int.TryParse(parentId, out num))
			{
				Dictionary<string, object> dictionary = new Dictionary<string, object>();
				List<AddressInfo> list = new List<AddressInfo>();
				YunEdu.BLL.BM_Areas bm_Areas = new YunEdu.BLL.BM_Areas();
				string text = "ParentID=" + num.ToString() + " and IsSub=0";
				if (num == 0)
				{
					text += " and ColumnId=1";
				}
				List<YunEdu.Model.BM_Areas> modelList = bm_Areas.GetModelList(text);
				foreach (YunEdu.Model.BM_Areas bm_Areas2 in modelList)
				{
					list.Add(new AddressInfo
					{
						ColumnId = bm_Areas2.ColumnID,
						ColumnPath = bm_Areas2.ColumnPath,
						AreaName = bm_Areas2.AreaName,
						ParentId = bm_Areas2.ParentID.Value
					});
				}
				dictionary.Add("id", this.ClientID);
				dictionary.Add("data", list);
				this._result = JsonConvert.SerializeObject(dictionary);
			}
		}

		// Token: 0x06000074 RID: 116 RVA: 0x00004EFC File Offset: 0x000030FC
		private void GetGrade(string columnId)
		{
			int num = 0;
			if (int.TryParse(columnId, out num))
			{
				DataSet gradeBySchoolId = new YunEdu.BLL.JC_GradeInfos().GetGradeBySchoolId(columnId);
			}
		}

		// Token: 0x14000005 RID: 5
		// (add) Token: 0x06000075 RID: 117 RVA: 0x00004F29 File Offset: 0x00003129
		// (remove) Token: 0x06000076 RID: 118 RVA: 0x00004F3E File Offset: 0x0000313E
		[Browsable(true)]
		[Category("Action")]
		[Description("城市选择改变事件")]
		public event Address_Grade.CitySelectChangedEventHandler CitySelectChanged
		{
			add
			{
				base.Events.AddHandler(Address_Grade.EventCitySelectChanged, value);
			}
			remove
			{
				base.Events.RemoveHandler(Address_Grade.EventCitySelectChanged, value);
			}
		}

		// Token: 0x14000006 RID: 6
		// (add) Token: 0x06000077 RID: 119 RVA: 0x00004F53 File Offset: 0x00003153
		// (remove) Token: 0x06000078 RID: 120 RVA: 0x00004F68 File Offset: 0x00003168
		[Browsable(true)]
		[Category("Action")]
		[Description("县区选择改变事件")]
		public event Address_Grade.DistrictSelectChangedEventHandler DistrictSelectChanged
		{
			add
			{
				base.Events.AddHandler(Address_Grade.EventDistrictSelectChanged, value);
			}
			remove
			{
				base.Events.RemoveHandler(Address_Grade.EventDistrictSelectChanged, value);
			}
		}

		// Token: 0x14000007 RID: 7
		// (add) Token: 0x06000079 RID: 121 RVA: 0x00004F7D File Offset: 0x0000317D
		// (remove) Token: 0x0600007A RID: 122 RVA: 0x00004F92 File Offset: 0x00003192
		[Description("学校选择改变事件")]
		[Category("Action")]
		[Browsable(true)]
		public event Address_Grade.SchoolSelectChangedEventHandler SchoolSelectChanged
		{
			add
			{
				base.Events.AddHandler(Address_Grade.EventSchoolSelectChanged, value);
			}
			remove
			{
				base.Events.RemoveHandler(Address_Grade.EventSchoolSelectChanged, value);
			}
		}

		// Token: 0x14000008 RID: 8
		// (add) Token: 0x0600007B RID: 123 RVA: 0x00004FA7 File Offset: 0x000031A7
		// (remove) Token: 0x0600007C RID: 124 RVA: 0x00004FBC File Offset: 0x000031BC
		[Description("选择改变事件")]
		[Browsable(true)]
		[Category("Action")]
		public event Address_Grade.SelectChangedEventHandler SelectChanged
		{
			add
			{
				base.Events.AddHandler(Address_Grade.EventSelectChanged, value);
			}
			remove
			{
				base.Events.RemoveHandler(Address_Grade.EventSelectChanged, value);
			}
		}

		// Token: 0x14000009 RID: 9
		// (add) Token: 0x0600007D RID: 125 RVA: 0x00004FD1 File Offset: 0x000031D1
		// (remove) Token: 0x0600007E RID: 126 RVA: 0x00004FE6 File Offset: 0x000031E6
		[Description("年级选择改变事件")]
		[Browsable(true)]
		[Category("Action")]
		public event Address_Grade.GradeSelectChangedEventHandler GradeSelectChanged
		{
			add
			{
				base.Events.AddHandler(Address_Grade.EventGradeSelectChanged, value);
			}
			remove
			{
				base.Events.RemoveHandler(Address_Grade.EventGradeSelectChanged, value);
			}
		}

		// Token: 0x0600007F RID: 127 RVA: 0x00004FFC File Offset: 0x000031FC
		protected virtual void OnCitySelectChanged(EventArgs e)
		{
			Address_Grade.CitySelectChangedEventHandler citySelectChangedEventHandler = (Address_Grade.CitySelectChangedEventHandler)base.Events[Address_Grade.EventCitySelectChanged];
			if (citySelectChangedEventHandler != null)
			{
				citySelectChangedEventHandler(this, e);
			}
		}

		// Token: 0x06000080 RID: 128 RVA: 0x00005034 File Offset: 0x00003234
		protected virtual void OnDistrictSelectChanged(EventArgs e)
		{
			Address_Grade.DistrictSelectChangedEventHandler districtSelectChangedEventHandler = (Address_Grade.DistrictSelectChangedEventHandler)base.Events[Address_Grade.EventDistrictSelectChanged];
			if (districtSelectChangedEventHandler != null)
			{
				districtSelectChangedEventHandler(this, e);
			}
		}

		// Token: 0x06000081 RID: 129 RVA: 0x0000506C File Offset: 0x0000326C
		protected virtual void OnSchoolSelectChanged(EventArgs e)
		{
			Address_Grade.SchoolSelectChangedEventHandler schoolSelectChangedEventHandler = (Address_Grade.SchoolSelectChangedEventHandler)base.Events[Address_Grade.EventSchoolSelectChanged];
			if (schoolSelectChangedEventHandler != null)
			{
				schoolSelectChangedEventHandler(this, e);
			}
		}

		// Token: 0x06000082 RID: 130 RVA: 0x000050A4 File Offset: 0x000032A4
		protected virtual void OnSelectChanged(EventArgs e)
		{
			Address_Grade.SelectChangedEventHandler selectChangedEventHandler = (Address_Grade.SelectChangedEventHandler)base.Events[Address_Grade.EventSelectChanged];
			if (selectChangedEventHandler != null)
			{
				selectChangedEventHandler(this, e);
			}
		}

		// Token: 0x06000083 RID: 131 RVA: 0x000050DC File Offset: 0x000032DC
		protected virtual void OnGradeSelectChanged(EventArgs e)
		{
			Address_Grade.GradeSelectChangedEventHandler gradeSelectChangedEventHandler = (Address_Grade.GradeSelectChangedEventHandler)base.Events[Address_Grade.EventGradeSelectChanged];
			if (gradeSelectChangedEventHandler != null)
			{
				gradeSelectChangedEventHandler(this, e);
			}
		}

		// Token: 0x0400000F RID: 15
		private List<string> _tabs = new List<string>();

		// Token: 0x04000010 RID: 16
		private bool _isHasChildSchool = false;

		// Token: 0x04000011 RID: 17
		private string _result = string.Empty;

		// Token: 0x04000012 RID: 18
		private static readonly object EventCitySelectChanged = new object();

		// Token: 0x04000013 RID: 19
		private static readonly object EventDistrictSelectChanged = new object();

		// Token: 0x04000014 RID: 20
		private static readonly object EventSchoolSelectChanged = new object();

		// Token: 0x04000015 RID: 21
		private static readonly object EventSelectChanged = new object();

		// Token: 0x04000016 RID: 22
		private static readonly object EventGradeSelectChanged = new object();

		// Token: 0x0200000A RID: 10
		// (Invoke) Token: 0x06000086 RID: 134
		public delegate void CitySelectChangedEventHandler(object sender, EventArgs e);

		// Token: 0x0200000B RID: 11
		// (Invoke) Token: 0x0600008A RID: 138
		public delegate void DistrictSelectChangedEventHandler(object sender, EventArgs e);

		// Token: 0x0200000C RID: 12
		// (Invoke) Token: 0x0600008E RID: 142
		public delegate void SchoolSelectChangedEventHandler(object sender, EventArgs e);

		// Token: 0x0200000D RID: 13
		// (Invoke) Token: 0x06000092 RID: 146
		public delegate void SelectChangedEventHandler(object sender, EventArgs e);

		// Token: 0x0200000E RID: 14
		// (Invoke) Token: 0x06000096 RID: 150
		public delegate void GradeSelectChangedEventHandler(object sender, EventArgs e);
	}
}
