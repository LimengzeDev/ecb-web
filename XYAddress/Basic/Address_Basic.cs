using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Newtonsoft.Json;
using YunEdu.BLL;
using YunEdu.Model;

namespace XYAddress.Basic
{
	// Token: 0x02000003 RID: 3
	[ToolboxData("<{0}:Address_Basic runat=server DefaultColumnPath=1></{0}:Address_Basic>")]
	public class Address_Basic : WebControl, IPostBackEventHandler, IPostBackDataHandler, ICallbackEventHandler
	{
		// Token: 0x0600000A RID: 10 RVA: 0x000020E4 File Offset: 0x000002E4
		public Address_Basic()
		{
			this._tabs.Add("省份");
			this._tabs.Add("城市");
			this._tabs.Add("县区");
			this._tabs.Add("学校");
			this._tabs.Add("附属学校");
		}

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x0600000B RID: 11 RVA: 0x0000216C File Offset: 0x0000036C
		protected override HtmlTextWriterTag TagKey
		{
			get
			{
				return HtmlTextWriterTag.Div;
			}
		}

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x0600000C RID: 12 RVA: 0x00002180 File Offset: 0x00000380
		// (set) Token: 0x0600000D RID: 13 RVA: 0x000021C1 File Offset: 0x000003C1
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

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x0600000E RID: 14 RVA: 0x000021D8 File Offset: 0x000003D8
		// (set) Token: 0x0600000F RID: 15 RVA: 0x0000221C File Offset: 0x0000041C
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
				this.CurrentColumnId = value.Split(new char[]
				{
					'|'
				}).Last<string>();
			}
		}

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x06000010 RID: 16 RVA: 0x0000225C File Offset: 0x0000045C
		// (set) Token: 0x06000011 RID: 17 RVA: 0x0000229D File Offset: 0x0000049D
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

		// Token: 0x17000009 RID: 9
		// (get) Token: 0x06000012 RID: 18 RVA: 0x000022B4 File Offset: 0x000004B4
		// (set) Token: 0x06000013 RID: 19 RVA: 0x000022F5 File Offset: 0x000004F5
		[Description("脚本回调方法，市选择改变时调用的方法名")]
		[Browsable(true)]
		[Category("Action")]
		[DefaultValue("")]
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

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x06000014 RID: 20 RVA: 0x0000230C File Offset: 0x0000050C
		// (set) Token: 0x06000015 RID: 21 RVA: 0x0000234D File Offset: 0x0000054D
		[Browsable(true)]
		[DefaultValue("")]
		[Category("Action")]
		[Description("脚本回调方法，县区选择改变时调用的方法名")]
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

		// Token: 0x1700000B RID: 11
		// (get) Token: 0x06000016 RID: 22 RVA: 0x00002364 File Offset: 0x00000564
		// (set) Token: 0x06000017 RID: 23 RVA: 0x000023A5 File Offset: 0x000005A5
		[Description("脚本回调方法，学校选择改变时调用的方法名")]
		[Browsable(true)]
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

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x06000018 RID: 24 RVA: 0x000023BC File Offset: 0x000005BC
		// (set) Token: 0x06000019 RID: 25 RVA: 0x000023FD File Offset: 0x000005FD
		[DefaultValue("")]
		[Category("Action")]
		[Description("脚本回调方法，选择改变时调用的方法名")]
		[Browsable(true)]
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

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x0600001A RID: 26 RVA: 0x00002414 File Offset: 0x00000614
		// (set) Token: 0x0600001B RID: 27 RVA: 0x00002455 File Offset: 0x00000655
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

		// Token: 0x0600001C RID: 28 RVA: 0x0000246C File Offset: 0x0000066C
		protected override void OnLoad(EventArgs e)
		{
			base.OnLoad(e);
			this.Page.ClientScript.GetCallbackEventReference(this, "", "", "");
			this.Page.RegisterRequiresPostBack(this);
			this.Page.ClientScript.GetPostBackEventReference(new PostBackOptions(this));
		}

		// Token: 0x0600001D RID: 29 RVA: 0x000024C8 File Offset: 0x000006C8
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
					this.RegisterInternalJsFile(this, "XYAddress.js.Address_Basic.js");
					if (!string.IsNullOrEmpty(this.DataSourcePath))
					{
						this.RegisterJsFile(this, this.DataSourcePath);
					}
				}
				string currentColumnPath = (!string.IsNullOrEmpty(this.CurrentColumnPath)) ? this.CurrentColumnPath : this.DefaultColumnPath;
				this.CurrentColumnPath = currentColumnPath;
				StringBuilder stringBuilder = new StringBuilder();
				StringBuilder stringBuilder2 = new StringBuilder();
				Address_Basic.CitySelectChangedEventHandler citySelectChangedEventHandler = (Address_Basic.CitySelectChangedEventHandler)base.Events[Address_Basic.EventCitySelectChanged];
				Address_Basic.DistrictSelectChangedEventHandler districtSelectChangedEventHandler = (Address_Basic.DistrictSelectChangedEventHandler)base.Events[Address_Basic.EventDistrictSelectChanged];
				Address_Basic.SchoolSelectChangedEventHandler schoolSelectChangedEventHandler = (Address_Basic.SchoolSelectChangedEventHandler)base.Events[Address_Basic.EventSchoolSelectChanged];
				Address_Basic.SelectChangedEventHandler selectChangedEventHandler = (Address_Basic.SelectChangedEventHandler)base.Events[Address_Basic.EventSelectChanged];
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
				stringBuilder.AppendFormat("$.fn.Address.init('" + this.ClientID + "',{{{0}}});", stringBuilder2.ToString());
				stringBuilder.AppendLine("});");
				this.RegisterJsScript(this, stringBuilder.ToString());
			}
		}

		// Token: 0x0600001E RID: 30 RVA: 0x000027F8 File Offset: 0x000009F8
		protected override void RenderContents(HtmlTextWriter writer)
		{
			if (this.Visible)
			{
				this.RenderHtmls(writer);
			}
		}

		// Token: 0x0600001F RID: 31 RVA: 0x00002820 File Offset: 0x00000A20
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

		// Token: 0x06000020 RID: 32 RVA: 0x00002898 File Offset: 0x00000A98
		public void RaisePostDataChangedEvent()
		{
		}

		// Token: 0x06000021 RID: 33 RVA: 0x0000289C File Offset: 0x00000A9C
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

		// Token: 0x06000022 RID: 34 RVA: 0x00002928 File Offset: 0x00000B28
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

		// Token: 0x06000023 RID: 35 RVA: 0x00002AF8 File Offset: 0x00000CF8
		private void CreateTitle(HtmlTextWriter writer)
		{
			writer.AddAttribute(HtmlTextWriterAttribute.Class, "title-list");
			writer.RenderBeginTag(HtmlTextWriterTag.Div);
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
				writer.AddStyleAttribute(HtmlTextWriterStyle.Color, "#cfcfcf");
				writer.RenderBeginTag(HtmlTextWriterTag.Input);
				writer.RenderEndTag();
			}
			writer.RenderEndTag();
			writer.AddAttribute(HtmlTextWriterAttribute.Class, "area-search");
			writer.RenderBeginTag(HtmlTextWriterTag.Input);
			writer.RenderEndTag();
			writer.AddAttribute(HtmlTextWriterAttribute.Class, "clr");
			writer.RenderBeginTag(HtmlTextWriterTag.P);
			writer.RenderEndTag();
		}

		// Token: 0x06000024 RID: 36 RVA: 0x00002C4C File Offset: 0x00000E4C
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
		}

		// Token: 0x06000025 RID: 37 RVA: 0x00002FA8 File Offset: 0x000011A8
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
		}

		// Token: 0x06000026 RID: 38 RVA: 0x000033B8 File Offset: 0x000015B8
		internal void RegisterInternalJsFile(Control control, string fileName)
		{
			string strLink = "<script src='" + this.Page.ClientScript.GetWebResourceUrl(base.GetType(), fileName) + "' type='text/javascript'></script>";
			Address_Basic.Register(control, strLink);
		}

		// Token: 0x06000027 RID: 39 RVA: 0x000033F8 File Offset: 0x000015F8
		internal void RegisterJsFile(Control control, string filePath)
		{
			string strLink = "<script src='" + filePath + "' type='text/javascript'></script>";
			Address_Basic.Register(control, strLink);
		}

		// Token: 0x06000028 RID: 40 RVA: 0x00003420 File Offset: 0x00001620
		internal void RegisterJsScript(Control control, string js)
		{
			string strLink = "<script>" + js + "</script>";
			Address_Basic.Register(control, strLink);
		}

		// Token: 0x06000029 RID: 41 RVA: 0x00003448 File Offset: 0x00001648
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

		// Token: 0x0600002A RID: 42 RVA: 0x000034EC File Offset: 0x000016EC
		public string GetCallbackResult()
		{
			return this._result;
		}

		// Token: 0x0600002B RID: 43 RVA: 0x00003504 File Offset: 0x00001704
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
				if (array2.Length == 2 && array2[0].ToLower().Equals("parentid"))
				{
					this.GetData(array2[1]);
				}
			}
		}

		// Token: 0x0600002C RID: 44 RVA: 0x00003584 File Offset: 0x00001784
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

		// Token: 0x14000001 RID: 1
		// (add) Token: 0x0600002D RID: 45 RVA: 0x000036C4 File Offset: 0x000018C4
		// (remove) Token: 0x0600002E RID: 46 RVA: 0x000036D9 File Offset: 0x000018D9
		[Browsable(true)]
		[Category("Action")]
		[Description("城市选择改变事件")]
		public event Address_Basic.CitySelectChangedEventHandler CitySelectChanged
		{
			add
			{
				base.Events.AddHandler(Address_Basic.EventCitySelectChanged, value);
			}
			remove
			{
				base.Events.RemoveHandler(Address_Basic.EventCitySelectChanged, value);
			}
		}

		// Token: 0x14000002 RID: 2
		// (add) Token: 0x0600002F RID: 47 RVA: 0x000036EE File Offset: 0x000018EE
		// (remove) Token: 0x06000030 RID: 48 RVA: 0x00003703 File Offset: 0x00001903
		[Browsable(true)]
		[Description("县区选择改变事件")]
		[Category("Action")]
		public event Address_Basic.DistrictSelectChangedEventHandler DistrictSelectChanged
		{
			add
			{
				base.Events.AddHandler(Address_Basic.EventDistrictSelectChanged, value);
			}
			remove
			{
				base.Events.RemoveHandler(Address_Basic.EventDistrictSelectChanged, value);
			}
		}

		// Token: 0x14000003 RID: 3
		// (add) Token: 0x06000031 RID: 49 RVA: 0x00003718 File Offset: 0x00001918
		// (remove) Token: 0x06000032 RID: 50 RVA: 0x0000372D File Offset: 0x0000192D
		[Description("学校选择改变事件")]
		[Browsable(true)]
		[Category("Action")]
		public event Address_Basic.SchoolSelectChangedEventHandler SchoolSelectChanged
		{
			add
			{
				base.Events.AddHandler(Address_Basic.EventSchoolSelectChanged, value);
			}
			remove
			{
				base.Events.RemoveHandler(Address_Basic.EventSchoolSelectChanged, value);
			}
		}

		// Token: 0x14000004 RID: 4
		// (add) Token: 0x06000033 RID: 51 RVA: 0x00003742 File Offset: 0x00001942
		// (remove) Token: 0x06000034 RID: 52 RVA: 0x00003757 File Offset: 0x00001957
		[Description("选择改变事件")]
		[Category("Action")]
		[Browsable(true)]
		public event Address_Basic.SelectChangedEventHandler SelectChanged
		{
			add
			{
				base.Events.AddHandler(Address_Basic.EventSelectChanged, value);
			}
			remove
			{
				base.Events.RemoveHandler(Address_Basic.EventSelectChanged, value);
			}
		}

		// Token: 0x06000035 RID: 53 RVA: 0x0000376C File Offset: 0x0000196C
		protected virtual void OnCitySelectChanged(EventArgs e)
		{
			Address_Basic.CitySelectChangedEventHandler citySelectChangedEventHandler = (Address_Basic.CitySelectChangedEventHandler)base.Events[Address_Basic.EventCitySelectChanged];
			if (citySelectChangedEventHandler != null)
			{
				citySelectChangedEventHandler(this, e);
			}
		}

		// Token: 0x06000036 RID: 54 RVA: 0x000037A4 File Offset: 0x000019A4
		protected virtual void OnDistrictSelectChanged(EventArgs e)
		{
			Address_Basic.DistrictSelectChangedEventHandler districtSelectChangedEventHandler = (Address_Basic.DistrictSelectChangedEventHandler)base.Events[Address_Basic.EventDistrictSelectChanged];
			if (districtSelectChangedEventHandler != null)
			{
				districtSelectChangedEventHandler(this, e);
			}
		}

		// Token: 0x06000037 RID: 55 RVA: 0x000037DC File Offset: 0x000019DC
		protected virtual void OnSchoolSelectChanged(EventArgs e)
		{
			Address_Basic.SchoolSelectChangedEventHandler schoolSelectChangedEventHandler = (Address_Basic.SchoolSelectChangedEventHandler)base.Events[Address_Basic.EventSchoolSelectChanged];
			if (schoolSelectChangedEventHandler != null)
			{
				schoolSelectChangedEventHandler(this, e);
			}
		}

		// Token: 0x06000038 RID: 56 RVA: 0x00003814 File Offset: 0x00001A14
		protected virtual void OnSelectChanged(EventArgs e)
		{
			Address_Basic.SelectChangedEventHandler selectChangedEventHandler = (Address_Basic.SelectChangedEventHandler)base.Events[Address_Basic.EventSelectChanged];
			if (selectChangedEventHandler != null)
			{
				selectChangedEventHandler(this, e);
			}
		}

		// Token: 0x04000006 RID: 6
		private List<string> _tabs = new List<string>();

		// Token: 0x04000007 RID: 7
		private bool _isHasChildSchool = false;

		// Token: 0x04000008 RID: 8
		private string _result = string.Empty;

		// Token: 0x04000009 RID: 9
		private static readonly object EventCitySelectChanged = new object();

		// Token: 0x0400000A RID: 10
		private static readonly object EventDistrictSelectChanged = new object();

		// Token: 0x0400000B RID: 11
		private static readonly object EventSchoolSelectChanged = new object();

		// Token: 0x0400000C RID: 12
		private static readonly object EventSelectChanged = new object();

		// Token: 0x02000004 RID: 4
		// (Invoke) Token: 0x0600003B RID: 59
		public delegate void CitySelectChangedEventHandler(object sender, EventArgs e);

		// Token: 0x02000005 RID: 5
		// (Invoke) Token: 0x0600003F RID: 63
		public delegate void DistrictSelectChangedEventHandler(object sender, EventArgs e);

		// Token: 0x02000006 RID: 6
		// (Invoke) Token: 0x06000043 RID: 67
		public delegate void SchoolSelectChangedEventHandler(object sender, EventArgs e);

		// Token: 0x02000007 RID: 7
		// (Invoke) Token: 0x06000047 RID: 71
		public delegate void SelectChangedEventHandler(object sender, EventArgs e);
	}
}
