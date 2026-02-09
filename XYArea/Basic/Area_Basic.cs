using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Data;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Newtonsoft.Json;
using YunEdu.BLL;
using YunEdu.Model;

namespace XYArea.Basic
{
	// Token: 0x02000009 RID: 9
	[ToolboxData("<{0}:Area_Basic runat=server></{0}:Area_Basic>")]
	public class Area_Basic : WebControl, IPostBackEventHandler, IPostBackDataHandler, ICallbackEventHandler
	{
		// Token: 0x0600013F RID: 319 RVA: 0x0000B564 File Offset: 0x00009764
		public Area_Basic()
		{
			this._tabs.Add("省份");
			this._tabs.Add("城市");
			this._tabs.Add("县区");
			this._tabs.Add("学校");
			this._tabs.Add("附属学校");
		}

		// Token: 0x1700005F RID: 95
		// (get) Token: 0x06000140 RID: 320 RVA: 0x0000B604 File Offset: 0x00009804
		protected override HtmlTextWriterTag TagKey
		{
			get
			{
				return HtmlTextWriterTag.Div;
			}
		}

		// Token: 0x17000060 RID: 96
		// (get) Token: 0x06000141 RID: 321 RVA: 0x0000B618 File Offset: 0x00009818
		// (set) Token: 0x06000142 RID: 322 RVA: 0x000022BA File Offset: 0x000004BA
		[Description("获取当前选定的地区id")]
		public int? CurrentColumnId
		{
			get
			{
				bool flag = this.ViewState["CurrentColumnId"] == null;
				int? result;
				if (flag)
				{
					result = null;
				}
				else
				{
					result = new int?(int.Parse(this.ViewState["CurrentColumnId"].ToString()));
				}
				return result;
			}
			set
			{
				this.ViewState["CurrentColumnId"] = value;
			}
		}

		// Token: 0x17000061 RID: 97
		// (get) Token: 0x06000143 RID: 323 RVA: 0x0000B670 File Offset: 0x00009870
		// (set) Token: 0x06000144 RID: 324 RVA: 0x0000232A File Offset: 0x0000052A
		[Description("获取当前选定的地区父级节点Id")]
		public int? CurrentParentId
		{
			get
			{
				bool flag = this.ViewState["CurrentParentId"] == null;
				int? result;
				if (flag)
				{
					result = null;
				}
				else
				{
					result = new int?(int.Parse(this.ViewState["CurrentParentId"].ToString()));
				}
				return result;
			}
			set
			{
				this.ViewState["CurrentParentId"] = value;
			}
		}

		// Token: 0x17000062 RID: 98
		// (get) Token: 0x06000145 RID: 325 RVA: 0x0000B6C8 File Offset: 0x000098C8
		// (set) Token: 0x06000146 RID: 326 RVA: 0x0000239A File Offset: 0x0000059A
		[Description("获取当前选定的地区level")]
		public int? CurrentLevel
		{
			get
			{
				bool flag = this.ViewState["CurrentLevel"] == null;
				int? result;
				if (flag)
				{
					result = null;
				}
				else
				{
					result = new int?(int.Parse(this.ViewState["CurrentLevel"].ToString()));
				}
				return result;
			}
			set
			{
				this.ViewState["CurrentLevel"] = value;
			}
		}

		// Token: 0x17000063 RID: 99
		// (get) Token: 0x06000147 RID: 327 RVA: 0x0000B720 File Offset: 0x00009920
		// (set) Token: 0x06000148 RID: 328 RVA: 0x0000B760 File Offset: 0x00009960
		[Description("当前选中的地区Path")]
		public string CurrentColumnPath
		{
			get
			{
				return (this.ViewState["CurrentColumnPath"] == null) ? string.Empty : ((string)this.ViewState["CurrentColumnPath"]);
			}
			set
			{
				this.ViewState["CurrentColumnPath"] = value;
				this.RevalueAttribute();
			}
		}

		// Token: 0x17000064 RID: 100
		// (get) Token: 0x06000149 RID: 329 RVA: 0x0000B77C File Offset: 0x0000997C
		// (set) Token: 0x0600014A RID: 330 RVA: 0x00002450 File Offset: 0x00000650
		[Description("获取当前选定的地区名称")]
		public string CurrentAreaName
		{
			get
			{
				return (this.ViewState["CurrentAreaName"] == null) ? string.Empty : ((string)this.ViewState["CurrentAreaName"]);
			}
			set
			{
				this.ViewState["CurrentAreaName"] = value;
			}
		}

		// Token: 0x17000065 RID: 101
		// (get) Token: 0x0600014B RID: 331 RVA: 0x0000B7BC File Offset: 0x000099BC
		// (set) Token: 0x0600014C RID: 332 RVA: 0x000024A8 File Offset: 0x000006A8
		public string CurrentGroupId
		{
			get
			{
				return (this.ViewState["CurrentGroupId"] == null) ? string.Empty : ((string)this.ViewState["CurrentGroupId"]);
			}
			set
			{
				this.ViewState["CurrentGroupId"] = value;
			}
		}

		// Token: 0x17000066 RID: 102
		// (get) Token: 0x0600014D RID: 333 RVA: 0x0000B7FC File Offset: 0x000099FC
		// (set) Token: 0x0600014E RID: 334 RVA: 0x000024FC File Offset: 0x000006FC
		public int CurrentIsSchool
		{
			get
			{
				return (this.ViewState["CurrentIsSchool"] == null) ? 0 : ((int)this.ViewState["CurrentIsSchool"]);
			}
			set
			{
				this.ViewState["CurrentIsSchool"] = value;
			}
		}

		// Token: 0x17000067 RID: 103
		// (get) Token: 0x0600014F RID: 335 RVA: 0x0000B838 File Offset: 0x00009A38
		// (set) Token: 0x06000150 RID: 336 RVA: 0x000028E4 File Offset: 0x00000AE4
		public string SchoolYear
		{
			get
			{
				return (this.ViewState["SchoolYear"] == null) ? string.Empty : ((string)this.ViewState["SchoolYear"]);
			}
			set
			{
				this.ViewState["SchoolYear"] = value;
			}
		}

		// Token: 0x17000068 RID: 104
		// (get) Token: 0x06000151 RID: 337 RVA: 0x0000B878 File Offset: 0x00009A78
		// (set) Token: 0x06000152 RID: 338 RVA: 0x00002558 File Offset: 0x00000758
		public string GroupId
		{
			get
			{
				return (this.ViewState["GroupId"] == null) ? string.Empty : ((string)this.ViewState["GroupId"]);
			}
			set
			{
				this.ViewState["GroupId"] = value;
			}
		}

		// Token: 0x17000069 RID: 105
		// (get) Token: 0x06000153 RID: 339 RVA: 0x0000B8B8 File Offset: 0x00009AB8
		// (set) Token: 0x06000154 RID: 340 RVA: 0x0000B8F8 File Offset: 0x00009AF8
		[DefaultValue("1")]
		[Description("控件加载时的默认地区值")]
		public string DefaultColumnPath
		{
			get
			{
				return (this.ViewState["DefaultColumnPath"] == null) ? "1" : ((string)this.ViewState["DefaultColumnPath"]);
			}
			set
			{
				bool flag = this.ViewState["DefaultColumnPath"] == null || (this.ViewState["DefaultColumnPath"] != null && !this.ViewState["DefaultColumnPath"].ToString().Equals(value));
				if (flag)
				{
					this.ViewState["DefaultColumnPath"] = value;
					bool flag2 = !base.DesignMode;
					if (flag2)
					{
						this.CurrentColumnPath = value;
					}
				}
			}
		}

		// Token: 0x1700006A RID: 106
		// (get) Token: 0x06000155 RID: 341 RVA: 0x0000B980 File Offset: 0x00009B80
		// (set) Token: 0x06000156 RID: 342 RVA: 0x000026D4 File Offset: 0x000008D4
		[Browsable(true)]
		[Category("Action")]
		[DefaultValue("")]
		[Description("脚本回调方法，市选择改变时调用的方法名")]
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

		// Token: 0x1700006B RID: 107
		// (get) Token: 0x06000157 RID: 343 RVA: 0x0000B9C0 File Offset: 0x00009BC0
		// (set) Token: 0x06000158 RID: 344 RVA: 0x0000272C File Offset: 0x0000092C
		[Browsable(true)]
		[Category("Action")]
		[DefaultValue("")]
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

		// Token: 0x1700006C RID: 108
		// (get) Token: 0x06000159 RID: 345 RVA: 0x0000BA00 File Offset: 0x00009C00
		// (set) Token: 0x0600015A RID: 346 RVA: 0x00002784 File Offset: 0x00000984
		[Browsable(true)]
		[Category("Action")]
		[DefaultValue("")]
		[Description("脚本回调方法，学校选择改变时调用的方法名")]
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

		// Token: 0x1700006D RID: 109
		// (get) Token: 0x0600015B RID: 347 RVA: 0x0000BA40 File Offset: 0x00009C40
		// (set) Token: 0x0600015C RID: 348 RVA: 0x000027DC File Offset: 0x000009DC
		[Browsable(true)]
		[Category("Action")]
		[DefaultValue("")]
		[Description("脚本回调方法，选择改变时调用的方法名")]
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

		// Token: 0x1700006E RID: 110
		// (get) Token: 0x0600015D RID: 349 RVA: 0x0000BA80 File Offset: 0x00009C80
		// (set) Token: 0x0600015E RID: 350 RVA: 0x0000BAC0 File Offset: 0x00009CC0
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

		// Token: 0x0600015F RID: 351 RVA: 0x0000BAD8 File Offset: 0x00009CD8
		protected override void OnLoad(EventArgs e)
		{
			base.OnLoad(e);
			this.Page.RegisterRequiresPostBack(this);
			this.Page.ClientScript.GetPostBackEventReference(new PostBackOptions(this));
			bool visible = this.Visible;
			if (visible)
			{
				bool flag = HttpContext.Current.Items["IsRegistedBaseJs"] == null;
				if (flag)
				{
					this.Page.ClientScript.RegisterClientScriptInclude("Area_Base", this.Page.ClientScript.GetWebResourceUrl(base.GetType(), "XYArea.js.Area_Basic.js"));
					HttpContext.Current.Items["IsRegistedBaseJs"] = true;
				}
			}
		}

		// Token: 0x06000160 RID: 352 RVA: 0x0000BB88 File Offset: 0x00009D88
		protected override void OnPreRender(EventArgs e)
		{
			base.OnPreRender(e);
			bool visible = this.Visible;
			if (visible)
			{
				string currentColumnPath = (!string.IsNullOrEmpty(this.CurrentColumnPath)) ? this.CurrentColumnPath : this.DefaultColumnPath;
				this.CurrentColumnPath = currentColumnPath;
				this.GroupId = "";
				int? currentLevel = this.CurrentLevel;
				int num = 4;
				bool flag = currentLevel.GetValueOrDefault() > num & currentLevel != null;
				if (flag)
				{
					YunEdu.Model.BM_Areas model = this.bllArea.GetModel(this.CurrentParentId.Value);
					this.GroupId = model.GroupId;
				}
				else
				{
					currentLevel = this.CurrentLevel;
					num = 4;
					bool flag2 = currentLevel.GetValueOrDefault() == num & currentLevel != null;
					if (flag2)
					{
						bool flag3 = this.CurrentIsSchool == 1;
						if (flag3)
						{
							this.GroupId = this.CurrentGroupId;
						}
						else
						{
							bool flag4 = this.CurrentIsSchool == 2;
							if (flag4)
							{
								this.GroupId = this.CurrentColumnId.Value.ToString();
							}
						}
					}
				}
				StringBuilder stringBuilder = new StringBuilder();
				StringBuilder stringBuilder2 = new StringBuilder();
				Area_Basic.CitySelectChangedEventHandler citySelectChangedEventHandler = (Area_Basic.CitySelectChangedEventHandler)base.Events[Area_Basic.EventCitySelectChanged];
				Area_Basic.DistrictSelectChangedEventHandler districtSelectChangedEventHandler = (Area_Basic.DistrictSelectChangedEventHandler)base.Events[Area_Basic.EventDistrictSelectChanged];
				Area_Basic.SchoolSelectChangedEventHandler schoolSelectChangedEventHandler = (Area_Basic.SchoolSelectChangedEventHandler)base.Events[Area_Basic.EventSchoolSelectChanged];
				Area_Basic.SelectChangedEventHandler selectChangedEventHandler = (Area_Basic.SelectChangedEventHandler)base.Events[Area_Basic.EventSelectChanged];
				stringBuilder2.AppendFormat("enable:{0},", this.Enabled.ToString().ToLower());
				stringBuilder2.AppendFormat("defaultColumnPath:'{0}',", this.DefaultColumnPath);
				bool flag5 = !string.IsNullOrEmpty(this.DefaultColumnPath);
				if (flag5)
				{
					stringBuilder2.AppendFormat("defaultAreaName:'{0}',", this.bllArea.GetModel(int.Parse(this.DefaultColumnPath.Split(new char[]
					{
						'|'
					}).Last<string>())).AreaName);
				}
				stringBuilder2.AppendFormat("currentColumnPath:'{0}',", this.CurrentColumnPath);
				stringBuilder2.AppendFormat("curGroupId:'{0}',", this.GroupId);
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
				stringBuilder.AppendFormat("$.fn.Area.init('" + this.ClientID + "',{{{0}}});", stringBuilder2.ToString());
				stringBuilder.AppendLine("});");
				string key = this.ClientID + "_init";
				string script = string.Format("<script>{0}</script>", stringBuilder.ToString());
				this.Page.ClientScript.RegisterClientScriptBlock(base.GetType(), key, script);
			}
		}

		// Token: 0x06000161 RID: 353 RVA: 0x0000BF5C File Offset: 0x0000A15C
		protected override void AddAttributesToRender(HtmlTextWriter writer)
		{
			bool visible = this.Visible;
			if (visible)
			{
				bool flag = !base.DesignMode;
				if (flag)
				{
					bool flag2 = HttpContext.Current.Items["IsRegistedCss"] == null;
					if (flag2)
					{
						string value = string.Format("<link href=\"{0}\" rel=\"stylesheet\" type=\"text/css\">", this.Page.ClientScript.GetWebResourceUrl(base.GetType(), "XYArea.css.area.css"));
						writer.WriteLine(value);
						HttpContext.Current.Items["IsRegistedCss"] = true;
					}
				}
			}
			base.AddAttributesToRender(writer);
		}

		// Token: 0x06000162 RID: 354 RVA: 0x0000BFF4 File Offset: 0x0000A1F4
		protected override void RenderContents(HtmlTextWriter writer)
		{
			bool visible = this.Visible;
			if (visible)
			{
				this.RenderHtmls(writer);
			}
		}

		// Token: 0x06000163 RID: 355 RVA: 0x0000C018 File Offset: 0x0000A218
		public virtual bool LoadPostData(string postDataKey, NameValueCollection postCollection)
		{
			string text = postCollection[postDataKey + "_hid"];
			bool flag = text != null && text.Trim().Length > 0;
			if (flag)
			{
				try
				{
					bool flag2 = !this.CurrentColumnPath.Equals(text);
					if (flag2)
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

		// Token: 0x06000164 RID: 356 RVA: 0x00004191 File Offset: 0x00002391
		public void RaisePostDataChangedEvent()
		{
		}

		// Token: 0x06000165 RID: 357 RVA: 0x0000C090 File Offset: 0x0000A290
		public virtual void RaisePostBackEvent(string eventArgument)
		{
			bool flag = !string.IsNullOrEmpty(eventArgument);
			if (flag)
			{
				if (!(eventArgument == "city"))
				{
					if (!(eventArgument == "district"))
					{
						if (eventArgument == "school" || eventArgument == "childschool")
						{
							this.OnSchoolSelectChanged(new EventArgs());
						}
					}
					else
					{
						this.OnDistrictSelectChanged(new EventArgs());
					}
				}
				else
				{
					this.OnCitySelectChanged(new EventArgs());
				}
				this.OnSelectChanged(new EventArgs());
			}
		}

		// Token: 0x06000166 RID: 358 RVA: 0x0000C120 File Offset: 0x0000A320
		private void RenderHtmls(HtmlTextWriter writer)
		{
			string webResourceUrl = this.Page.ClientScript.GetWebResourceUrl(base.GetType(), "XYArea.image.up_down.png");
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

		// Token: 0x06000167 RID: 359 RVA: 0x0000C2F0 File Offset: 0x0000A4F0
		private void CreateTitle(HtmlTextWriter writer)
		{
			writer.AddAttribute(HtmlTextWriterAttribute.Class, "title-list");
			writer.RenderBeginTag(HtmlTextWriterTag.Div);
			bool flag = !string.IsNullOrEmpty(this.CurrentColumnPath) && !base.DesignMode;
			if (flag)
			{
				string[] array = this.CurrentColumnPath.Split(new char[]
				{
					'|'
				});
				int num = this.DefaultColumnPath.Split(new char[]
				{
					'|'
				}).Length;
				for (int i = 0; i < array.Length; i++)
				{
					string text = string.Empty;
					bool flag2 = i + 1 >= num;
					if (flag2)
					{
						YunEdu.Model.BM_Areas model = this.bllArea.GetModel(int.Parse(array[i]));
						bool flag3 = model != null;
						if (flag3)
						{
							text = model.AreaName.Trim();
							bool flag4 = i + 1 > num;
							if (flag4)
							{
								text = "/" + text;
							}
						}
					}
					writer.AddStyleAttribute(HtmlTextWriterStyle.Color, "#cfcfcf");
					writer.RenderBeginTag(HtmlTextWriterTag.Span);
					writer.Write(text);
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
			writer.RenderEndTag();
			writer.AddAttribute(HtmlTextWriterAttribute.Class, "area-search-container");
			writer.RenderBeginTag(HtmlTextWriterTag.Div);
			writer.AddAttribute(HtmlTextWriterAttribute.Class, "area-search");
			writer.AddStyleAttribute(HtmlTextWriterStyle.Display, "none");
			writer.RenderBeginTag(HtmlTextWriterTag.Input);
			writer.RenderEndTag();
			writer.RenderEndTag();
		}

		// Token: 0x06000168 RID: 360 RVA: 0x0000C48C File Offset: 0x0000A68C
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
			bool flag = num > 4;
			if (flag)
			{
				this._isHasChildSchool = true;
			}
			else
			{
				bool flag2 = num == 4;
				if (flag2)
				{
					int listCount = new YunEdu.BLL.BM_Areas().GetListCount("ParentID=" + array2.Last<string>() + " and IsSub=0");
					bool flag3 = listCount > 0;
					if (flag3)
					{
						this._isHasChildSchool = true;
					}
				}
			}
			switch (array.Length)
			{
			case 1:
			{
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
				bool isHasChildSchool = this._isHasChildSchool;
				if (isHasChildSchool)
				{
					writer.AddAttribute(HtmlTextWriterAttribute.Class, "childschool");
					writer.AddAttribute("attr-cont", "city-childschool");
					writer.RenderBeginTag(HtmlTextWriterTag.A);
					writer.Write(this._tabs[4]);
					writer.RenderEndTag();
				}
				break;
			}
			case 2:
			{
				writer.AddAttribute("attr-cont", "city-district");
				writer.RenderBeginTag(HtmlTextWriterTag.A);
				writer.Write(this._tabs[2]);
				writer.RenderEndTag();
				writer.AddAttribute("attr-cont", "city-school");
				writer.RenderBeginTag(HtmlTextWriterTag.A);
				writer.Write(this._tabs[3]);
				writer.RenderEndTag();
				bool isHasChildSchool2 = this._isHasChildSchool;
				if (isHasChildSchool2)
				{
					writer.AddAttribute(HtmlTextWriterAttribute.Class, "childschool");
					writer.AddAttribute("attr-cont", "city-childschool");
					writer.RenderBeginTag(HtmlTextWriterTag.A);
					writer.Write(this._tabs[4]);
					writer.RenderEndTag();
				}
				break;
			}
			case 3:
			{
				writer.AddAttribute("attr-cont", "city-school");
				writer.RenderBeginTag(HtmlTextWriterTag.A);
				writer.Write(this._tabs[3]);
				writer.RenderEndTag();
				bool isHasChildSchool3 = this._isHasChildSchool;
				if (isHasChildSchool3)
				{
					writer.AddAttribute(HtmlTextWriterAttribute.Class, "childschool");
					writer.AddAttribute("attr-cont", "city-childschool");
					writer.RenderBeginTag(HtmlTextWriterTag.A);
					writer.Write(this._tabs[4]);
					writer.RenderEndTag();
				}
				break;
			}
			case 4:
			{
				bool isHasChildSchool4 = this._isHasChildSchool;
				if (isHasChildSchool4)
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
		}

		// Token: 0x06000169 RID: 361 RVA: 0x0000C7CC File Offset: 0x0000A9CC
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
			{
				writer.AddAttribute(HtmlTextWriterAttribute.Class, "city-select city-city");
				writer.AddAttribute("aria-level", "2");
				writer.RenderBeginTag(HtmlTextWriterTag.Div);
				writer.RenderEndTag();
				writer.AddAttribute(HtmlTextWriterAttribute.Class, "city-select city-district");
				writer.AddAttribute("aria-level", "3");
				writer.RenderBeginTag(HtmlTextWriterTag.Div);
				writer.RenderEndTag();
				writer.AddAttribute(HtmlTextWriterAttribute.Class, "city-select city-school");
				writer.AddAttribute("aria-level", "4");
				writer.RenderBeginTag(HtmlTextWriterTag.Div);
				writer.RenderEndTag();
				bool isHasChildSchool = this._isHasChildSchool;
				if (isHasChildSchool)
				{
					writer.AddAttribute(HtmlTextWriterAttribute.Class, "city-select city-childschool");
					writer.AddAttribute("aria-level", "5");
					writer.RenderBeginTag(HtmlTextWriterTag.Div);
					writer.RenderEndTag();
				}
				break;
			}
			case 2:
			{
				writer.AddAttribute(HtmlTextWriterAttribute.Class, "city-select city-district");
				writer.AddAttribute("aria-level", "3");
				writer.RenderBeginTag(HtmlTextWriterTag.Div);
				writer.RenderEndTag();
				writer.AddAttribute(HtmlTextWriterAttribute.Class, "city-select city-school");
				writer.AddAttribute("aria-level", "4");
				writer.RenderBeginTag(HtmlTextWriterTag.Div);
				writer.RenderEndTag();
				bool isHasChildSchool2 = this._isHasChildSchool;
				if (isHasChildSchool2)
				{
					writer.AddAttribute(HtmlTextWriterAttribute.Class, "city-select city-childschool");
					writer.AddAttribute("aria-level", "5");
					writer.RenderBeginTag(HtmlTextWriterTag.Div);
					writer.RenderEndTag();
				}
				break;
			}
			case 3:
			{
				writer.AddAttribute(HtmlTextWriterAttribute.Class, "city-select city-school");
				writer.AddAttribute("aria-level", "4");
				writer.RenderBeginTag(HtmlTextWriterTag.Div);
				writer.RenderEndTag();
				bool isHasChildSchool3 = this._isHasChildSchool;
				if (isHasChildSchool3)
				{
					writer.AddAttribute(HtmlTextWriterAttribute.Class, "city-select city-childschool");
					writer.AddAttribute("aria-level", "5");
					writer.RenderBeginTag(HtmlTextWriterTag.Div);
					writer.RenderEndTag();
				}
				break;
			}
			case 4:
			{
				bool isHasChildSchool4 = this._isHasChildSchool;
				if (isHasChildSchool4)
				{
					writer.AddAttribute(HtmlTextWriterAttribute.Class, "city-select city-childschool");
					writer.AddAttribute("aria-level", "5");
					writer.RenderBeginTag(HtmlTextWriterTag.Div);
					writer.RenderEndTag();
				}
				break;
			}
			}
		}

		// Token: 0x0600016A RID: 362 RVA: 0x0000CA54 File Offset: 0x0000AC54
		public string GetCallbackResult()
		{
			return this._result;
		}

		// Token: 0x0600016B RID: 363 RVA: 0x0000CA6C File Offset: 0x0000AC6C
		private Dictionary<string, string> PrepareRequesArgs(string args)
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			string[] array = args.Split(new char[]
			{
				'&'
			});
			for (int i = 0; i < array.Length; i++)
			{
				string[] array2 = array[i].Split(new char[]
				{
					'='
				});
				bool flag = !dictionary.ContainsKey(array2[0]);
				if (flag)
				{
					dictionary.Add(array2[0], array2[1]);
				}
			}
			return dictionary;
		}

		// Token: 0x0600016C RID: 364 RVA: 0x0000CAE4 File Offset: 0x0000ACE4
		public void RaiseCallbackEvent(string eventArgument)
		{
			Dictionary<string, string> dictionary = this.PrepareRequesArgs(eventArgument);
			bool flag = dictionary.ContainsKey("type");
			if (flag)
			{
				string text = dictionary["type"];
				string a = text;
				if (!(a == "GetArea"))
				{
					if (!(a == "GetSchool"))
					{
						if (a == "GetGroupSchool")
						{
							this.GetGroupSchool(dictionary);
						}
					}
					else
					{
						this.GetSchool(dictionary);
					}
				}
				else
				{
					this.GetArea(dictionary);
				}
			}
		}

		// Token: 0x0600016D RID: 365 RVA: 0x0000CB64 File Offset: 0x0000AD64
		private void GetArea(Dictionary<string, string> _request)
		{
			int num = 0;
			bool flag = int.TryParse(_request["ParentId"], out num);
			if (flag)
			{
				Dictionary<string, object> dictionary = new Dictionary<string, object>();
				List<AreaInfo> list = new List<AreaInfo>();
				string text = "ParentID=" + num.ToString() + " and IsDelete=0 and IsSub=0 and IsSchool=0";
				bool flag2 = num == 0;
				if (flag2)
				{
					text += " and ColumnId=1";
				}
				List<YunEdu.Model.BM_Areas> modelList = this.bllArea.GetModelList(text);
				foreach (YunEdu.Model.BM_Areas bm_Areas in modelList)
				{
					list.Add(new AreaInfo
					{
						ColumnId = bm_Areas.ColumnID,
						ColumnPath = bm_Areas.ColumnPath,
						AreaName = bm_Areas.AreaName,
						ParentId = bm_Areas.ParentID.Value,
						IsSchool = bm_Areas.IsSchool,
						GroupId = bm_Areas.GroupId
					});
				}
				dictionary.Add("id", this.ClientID);
				dictionary.Add("data", list);
				this._result = JsonConvert.SerializeObject(dictionary);
			}
		}

		// Token: 0x0600016E RID: 366 RVA: 0x0000CCC0 File Offset: 0x0000AEC0
		private void GetSchool(Dictionary<string, string> _request)
		{
			int num = 0;
			bool flag = int.TryParse(_request["ParentId"], out num);
			if (flag)
			{
				Dictionary<string, object> dictionary = new Dictionary<string, object>();
				List<AreaInfo> list = new List<AreaInfo>();
				string text = "ParentID=" + num.ToString() + " and IsDelete=0 and IsSub=0 and IsSchool>0 and ISNULL(GroupId,'')=''";
				bool flag2 = num == 0;
				if (flag2)
				{
					text += " and ColumnId=1";
				}
				List<YunEdu.Model.BM_Areas> modelList = this.bllArea.GetModelList(text);
				foreach (YunEdu.Model.BM_Areas bm_Areas in modelList)
				{
					list.Add(new AreaInfo
					{
						ColumnId = bm_Areas.ColumnID,
						ColumnPath = bm_Areas.ColumnPath,
						AreaName = bm_Areas.AreaName,
						ParentId = bm_Areas.ParentID.Value,
						IsSchool = bm_Areas.IsSchool,
						GroupId = bm_Areas.GroupId
					});
				}
				dictionary.Add("id", this.ClientID);
				dictionary.Add("data", list);
				this._result = JsonConvert.SerializeObject(dictionary);
			}
		}

		// Token: 0x0600016F RID: 367 RVA: 0x0000CE1C File Offset: 0x0000B01C
		private void GetGroupSchool(Dictionary<string, string> _request)
		{
			int num = 0;
			bool flag = int.TryParse(_request["GroupId"], out num);
			if (flag)
			{
				Dictionary<string, object> dictionary = new Dictionary<string, object>();
				List<AreaInfo> list = new List<AreaInfo>();
				string strWhere = "GroupId='" + num.ToString() + "' and IsDelete=0 and IsSub=0";
				List<YunEdu.Model.BM_Areas> modelList = this.bllArea.GetModelList(strWhere);
				foreach (YunEdu.Model.BM_Areas bm_Areas in modelList)
				{
					list.Add(new AreaInfo
					{
						ColumnId = bm_Areas.ColumnID,
						ColumnPath = bm_Areas.ColumnPath,
						AreaName = bm_Areas.AreaName,
						ParentId = bm_Areas.ParentID.Value,
						IsSchool = bm_Areas.IsSchool,
						GroupId = bm_Areas.GroupId
					});
				}
				dictionary.Add("id", this.ClientID);
				dictionary.Add("data", list);
				this._result = JsonConvert.SerializeObject(dictionary);
			}
		}

		// Token: 0x06000170 RID: 368 RVA: 0x0000CF5C File Offset: 0x0000B15C
		private void RevalueAttribute()
		{
			bool flag = !string.IsNullOrEmpty(this.CurrentColumnPath) && !base.DesignMode;
			if (flag)
			{
				this.CurrentColumnId = new int?(int.Parse(this.CurrentColumnPath.Split(new char[]
				{
					'|'
				}).Last<string>()));
				YunEdu.Model.BM_Areas model = this.bllArea.GetModel(this.CurrentColumnId.Value);
				bool flag2 = model != null;
				if (flag2)
				{
					this.CurrentParentId = model.ParentID;
					this.CurrentLevel = new int?(model.ColumnDepth);
					this.CurrentAreaName = model.AreaName;
					this.CurrentGroupId = model.GroupId;
					this.CurrentIsSchool = model.IsSchool;
					this.ResetSchoolYear();
				}
				else
				{
					this.CurrentColumnPath = this.DefaultColumnPath;
				}
			}
		}

		// Token: 0x06000171 RID: 369 RVA: 0x0000D03C File Offset: 0x0000B23C
		private void ResetSchoolYear()
		{
			bool flag = this.CurrentColumnId != null && !base.DesignMode;
			if (flag)
			{
				try
				{
					DataSet currentTerm = this.bllTerm.GetCurrentTerm(this.CurrentColumnId.ToString());
					bool flag2 = currentTerm != null && currentTerm.Tables.Count > 0 && currentTerm.Tables[0].Rows.Count > 0;
					if (flag2)
					{
						YunEdu.Model.JC_TermInfos jc_TermInfos = this.bllTerm.DataTableToList(currentTerm.Tables[0])[0];
						this.SchoolYear = jc_TermInfos.SchoolYear;
					}
				}
				catch (Exception)
				{
				}
			}
		}

		// Token: 0x14000013 RID: 19
		// (add) Token: 0x06000172 RID: 370 RVA: 0x0000D108 File Offset: 0x0000B308
		// (remove) Token: 0x06000173 RID: 371 RVA: 0x0000D11D File Offset: 0x0000B31D
		[Browsable(true)]
		[Category("Action")]
		[Description("城市选择改变事件")]
		public event Area_Basic.CitySelectChangedEventHandler CitySelectChanged
		{
			add
			{
				base.Events.AddHandler(Area_Basic.EventCitySelectChanged, value);
			}
			remove
			{
				base.Events.RemoveHandler(Area_Basic.EventCitySelectChanged, value);
			}
		}

		// Token: 0x14000014 RID: 20
		// (add) Token: 0x06000174 RID: 372 RVA: 0x0000D132 File Offset: 0x0000B332
		// (remove) Token: 0x06000175 RID: 373 RVA: 0x0000D147 File Offset: 0x0000B347
		[Browsable(true)]
		[Category("Action")]
		[Description("县区选择改变事件")]
		public event Area_Basic.DistrictSelectChangedEventHandler DistrictSelectChanged
		{
			add
			{
				base.Events.AddHandler(Area_Basic.EventDistrictSelectChanged, value);
			}
			remove
			{
				base.Events.RemoveHandler(Area_Basic.EventDistrictSelectChanged, value);
			}
		}

		// Token: 0x14000015 RID: 21
		// (add) Token: 0x06000176 RID: 374 RVA: 0x0000D15C File Offset: 0x0000B35C
		// (remove) Token: 0x06000177 RID: 375 RVA: 0x0000D171 File Offset: 0x0000B371
		[Browsable(true)]
		[Category("Action")]
		[Description("学校选择改变事件")]
		public event Area_Basic.SchoolSelectChangedEventHandler SchoolSelectChanged
		{
			add
			{
				base.Events.AddHandler(Area_Basic.EventSchoolSelectChanged, value);
			}
			remove
			{
				base.Events.RemoveHandler(Area_Basic.EventSchoolSelectChanged, value);
			}
		}

		// Token: 0x14000016 RID: 22
		// (add) Token: 0x06000178 RID: 376 RVA: 0x0000D186 File Offset: 0x0000B386
		// (remove) Token: 0x06000179 RID: 377 RVA: 0x0000D19B File Offset: 0x0000B39B
		[Browsable(true)]
		[Category("Action")]
		[Description("选择改变事件")]
		public event Area_Basic.SelectChangedEventHandler SelectChanged
		{
			add
			{
				base.Events.AddHandler(Area_Basic.EventSelectChanged, value);
			}
			remove
			{
				base.Events.RemoveHandler(Area_Basic.EventSelectChanged, value);
			}
		}

		// Token: 0x0600017A RID: 378 RVA: 0x0000D1B0 File Offset: 0x0000B3B0
		protected virtual void OnCitySelectChanged(EventArgs e)
		{
			Area_Basic.CitySelectChangedEventHandler citySelectChangedEventHandler = (Area_Basic.CitySelectChangedEventHandler)base.Events[Area_Basic.EventCitySelectChanged];
			bool flag = citySelectChangedEventHandler != null;
			if (flag)
			{
				citySelectChangedEventHandler(this, e);
			}
		}

		// Token: 0x0600017B RID: 379 RVA: 0x0000D1E8 File Offset: 0x0000B3E8
		protected virtual void OnDistrictSelectChanged(EventArgs e)
		{
			Area_Basic.DistrictSelectChangedEventHandler districtSelectChangedEventHandler = (Area_Basic.DistrictSelectChangedEventHandler)base.Events[Area_Basic.EventDistrictSelectChanged];
			bool flag = districtSelectChangedEventHandler != null;
			if (flag)
			{
				districtSelectChangedEventHandler(this, e);
			}
		}

		// Token: 0x0600017C RID: 380 RVA: 0x0000D220 File Offset: 0x0000B420
		protected virtual void OnSchoolSelectChanged(EventArgs e)
		{
			Area_Basic.SchoolSelectChangedEventHandler schoolSelectChangedEventHandler = (Area_Basic.SchoolSelectChangedEventHandler)base.Events[Area_Basic.EventSchoolSelectChanged];
			bool flag = schoolSelectChangedEventHandler != null;
			if (flag)
			{
				schoolSelectChangedEventHandler(this, e);
			}
		}

		// Token: 0x0600017D RID: 381 RVA: 0x0000D258 File Offset: 0x0000B458
		protected virtual void OnSelectChanged(EventArgs e)
		{
			Area_Basic.SelectChangedEventHandler selectChangedEventHandler = (Area_Basic.SelectChangedEventHandler)base.Events[Area_Basic.EventSelectChanged];
			bool flag = selectChangedEventHandler != null;
			if (flag)
			{
				selectChangedEventHandler(this, e);
			}
		}

		// Token: 0x0400004B RID: 75
		private YunEdu.BLL.BM_Areas bllArea = new YunEdu.BLL.BM_Areas();

		// Token: 0x0400004C RID: 76
		private YunEdu.BLL.JC_TermInfos bllTerm = new YunEdu.BLL.JC_TermInfos();

		// Token: 0x0400004D RID: 77
		private List<string> _tabs = new List<string>();

		// Token: 0x0400004E RID: 78
		private bool _isHasChildSchool = false;

		// Token: 0x0400004F RID: 79
		private string _result = string.Empty;

		// Token: 0x04000050 RID: 80
		private const string IsRegistedCss = "IsRegistedCss";

		// Token: 0x04000051 RID: 81
		private const string IsRegistedBaseJs = "IsRegistedBaseJs";

		// Token: 0x04000052 RID: 82
		protected static readonly object EventCitySelectChanged = new object();

		// Token: 0x04000053 RID: 83
		protected static readonly object EventDistrictSelectChanged = new object();

		// Token: 0x04000054 RID: 84
		protected static readonly object EventSchoolSelectChanged = new object();

		// Token: 0x04000055 RID: 85
		protected static readonly object EventSelectChanged = new object();

		// Token: 0x0200001D RID: 29
		// (Invoke) Token: 0x060001C9 RID: 457
		public delegate void CitySelectChangedEventHandler(object sender, EventArgs e);

		// Token: 0x0200001E RID: 30
		// (Invoke) Token: 0x060001CD RID: 461
		public delegate void DistrictSelectChangedEventHandler(object sender, EventArgs e);

		// Token: 0x0200001F RID: 31
		// (Invoke) Token: 0x060001D1 RID: 465
		public delegate void SchoolSelectChangedEventHandler(object sender, EventArgs e);

		// Token: 0x02000020 RID: 32
		// (Invoke) Token: 0x060001D5 RID: 469
		public delegate void SelectChangedEventHandler(object sender, EventArgs e);
	}
}
