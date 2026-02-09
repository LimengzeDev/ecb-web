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
using YunEdu.Common.DEncrypt;
using YunEdu.Model;

namespace XYArea.Term
{
	// Token: 0x02000006 RID: 6
	[ToolboxData("<{0}:Area_Term runat=server></{0}:Area_Term>")]
	public class Area_Term : WebControl, IPostBackEventHandler, IPostBackDataHandler, ICallbackEventHandler
	{
		// Token: 0x06000023 RID: 35 RVA: 0x0000216C File Offset: 0x0000036C
		public Area_Term()
		{
			this._tabs.Add("省份");
			this._tabs.Add("城市");
			this._tabs.Add("县区");
			this._tabs.Add("学校");
			this._tabs.Add("附属学校");
			this._tabs.Add("学期");
		}

		// Token: 0x17000010 RID: 16
		// (get) Token: 0x06000024 RID: 36 RVA: 0x00002250 File Offset: 0x00000450
		protected override HtmlTextWriterTag TagKey
		{
			get
			{
				return HtmlTextWriterTag.Div;
			}
		}

		// Token: 0x17000011 RID: 17
		// (get) Token: 0x06000025 RID: 37 RVA: 0x00002264 File Offset: 0x00000464
		// (set) Token: 0x06000026 RID: 38 RVA: 0x000022BA File Offset: 0x000004BA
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

		// Token: 0x17000012 RID: 18
		// (get) Token: 0x06000027 RID: 39 RVA: 0x000022D4 File Offset: 0x000004D4
		// (set) Token: 0x06000028 RID: 40 RVA: 0x0000232A File Offset: 0x0000052A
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

		// Token: 0x17000013 RID: 19
		// (get) Token: 0x06000029 RID: 41 RVA: 0x00002344 File Offset: 0x00000544
		// (set) Token: 0x0600002A RID: 42 RVA: 0x0000239A File Offset: 0x0000059A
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

		// Token: 0x17000014 RID: 20
		// (get) Token: 0x0600002B RID: 43 RVA: 0x000023B4 File Offset: 0x000005B4
		// (set) Token: 0x0600002C RID: 44 RVA: 0x000023F4 File Offset: 0x000005F4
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

		// Token: 0x17000015 RID: 21
		// (get) Token: 0x0600002D RID: 45 RVA: 0x00002410 File Offset: 0x00000610
		// (set) Token: 0x0600002E RID: 46 RVA: 0x00002450 File Offset: 0x00000650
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

		// Token: 0x17000016 RID: 22
		// (get) Token: 0x0600002F RID: 47 RVA: 0x00002468 File Offset: 0x00000668
		// (set) Token: 0x06000030 RID: 48 RVA: 0x000024A8 File Offset: 0x000006A8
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

		// Token: 0x17000017 RID: 23
		// (get) Token: 0x06000031 RID: 49 RVA: 0x000024C0 File Offset: 0x000006C0
		// (set) Token: 0x06000032 RID: 50 RVA: 0x000024FC File Offset: 0x000006FC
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

		// Token: 0x17000018 RID: 24
		// (get) Token: 0x06000033 RID: 51 RVA: 0x00002518 File Offset: 0x00000718
		// (set) Token: 0x06000034 RID: 52 RVA: 0x00002558 File Offset: 0x00000758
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

		// Token: 0x17000019 RID: 25
		// (get) Token: 0x06000035 RID: 53 RVA: 0x00002570 File Offset: 0x00000770
		// (set) Token: 0x06000036 RID: 54 RVA: 0x000025AC File Offset: 0x000007AC
		[Browsable(true)]
		[Category("Action")]
		[DefaultValue(true)]
		[Description("是否使用学期")]
		public bool IsTermEnable
		{
			get
			{
				return this.ViewState["IsTermEnable"] == null || (bool)this.ViewState["IsTermEnable"];
			}
			set
			{
				this.ViewState["IsTermEnable"] = value;
			}
		}

		// Token: 0x1700001A RID: 26
		// (get) Token: 0x06000037 RID: 55 RVA: 0x000025C8 File Offset: 0x000007C8
		// (set) Token: 0x06000038 RID: 56 RVA: 0x00002608 File Offset: 0x00000808
		[Browsable(false)]
		[Category("Data")]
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
						this.SetDefaultTermInfo();
					}
				}
			}
		}

		// Token: 0x1700001B RID: 27
		// (get) Token: 0x06000039 RID: 57 RVA: 0x00002694 File Offset: 0x00000894
		// (set) Token: 0x0600003A RID: 58 RVA: 0x000026D4 File Offset: 0x000008D4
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

		// Token: 0x1700001C RID: 28
		// (get) Token: 0x0600003B RID: 59 RVA: 0x000026EC File Offset: 0x000008EC
		// (set) Token: 0x0600003C RID: 60 RVA: 0x0000272C File Offset: 0x0000092C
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

		// Token: 0x1700001D RID: 29
		// (get) Token: 0x0600003D RID: 61 RVA: 0x00002744 File Offset: 0x00000944
		// (set) Token: 0x0600003E RID: 62 RVA: 0x00002784 File Offset: 0x00000984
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

		// Token: 0x1700001E RID: 30
		// (get) Token: 0x0600003F RID: 63 RVA: 0x0000279C File Offset: 0x0000099C
		// (set) Token: 0x06000040 RID: 64 RVA: 0x000027DC File Offset: 0x000009DC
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

		// Token: 0x1700001F RID: 31
		// (get) Token: 0x06000041 RID: 65 RVA: 0x000027F4 File Offset: 0x000009F4
		// (set) Token: 0x06000042 RID: 66 RVA: 0x00002834 File Offset: 0x00000A34
		[Browsable(true)]
		[Category("Action")]
		[DefaultValue("")]
		[Description("脚本回调方法，学期改变时调用的方法名")]
		public string TermChangeFun
		{
			get
			{
				return (this.ViewState["TermChangeFun"] == null) ? string.Empty : ((string)this.ViewState["TermChangeFun"]);
			}
			set
			{
				this.ViewState["TermChangeFun"] = value;
			}
		}

		// Token: 0x17000020 RID: 32
		// (get) Token: 0x06000043 RID: 67 RVA: 0x0000284C File Offset: 0x00000A4C
		// (set) Token: 0x06000044 RID: 68 RVA: 0x0000288C File Offset: 0x00000A8C
		[Browsable(true)]
		[Category("Action")]
		[DefaultValue("")]
		[Description("脚本回调方法，年级选择改变时调用的方法名")]
		public string GradeChangeFun
		{
			get
			{
				return (this.ViewState["GradeChangeFun"] == null) ? string.Empty : ((string)this.ViewState["GradeChangeFun"]);
			}
			set
			{
				this.ViewState["GradeChangeFun"] = value;
			}
		}

		// Token: 0x17000021 RID: 33
		// (get) Token: 0x06000045 RID: 69 RVA: 0x000028A4 File Offset: 0x00000AA4
		// (set) Token: 0x06000046 RID: 70 RVA: 0x000028E4 File Offset: 0x00000AE4
		[Browsable(false)]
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

		// Token: 0x17000022 RID: 34
		// (get) Token: 0x06000047 RID: 71 RVA: 0x000028FC File Offset: 0x00000AFC
		// (set) Token: 0x06000048 RID: 72 RVA: 0x00002938 File Offset: 0x00000B38
		[Browsable(false)]
		[Category("Data")]
		[DefaultValue(false)]
		[Description("是否选择的学期为当前学期")]
		public bool IsCurrentTerm
		{
			get
			{
				return this.ViewState["IsCurrentTerm"] != null && (bool)this.ViewState["IsCurrentTerm"];
			}
			set
			{
				this.ViewState["IsCurrentTerm"] = value;
			}
		}

		// Token: 0x17000023 RID: 35
		// (get) Token: 0x06000049 RID: 73 RVA: 0x00002954 File Offset: 0x00000B54
		// (set) Token: 0x0600004A RID: 74 RVA: 0x00002990 File Offset: 0x00000B90
		[Browsable(false)]
		[Category("Data")]
		[DefaultValue("false")]
		[Description("是否历史查询")]
		public bool IsHistory
		{
			get
			{
				return this.ViewState["IsHistory"] != null && (bool)this.ViewState["IsHistory"];
			}
			set
			{
				this.ViewState["IsHistory"] = value;
			}
		}

		// Token: 0x17000024 RID: 36
		// (get) Token: 0x0600004B RID: 75 RVA: 0x000029AC File Offset: 0x00000BAC
		// (set) Token: 0x0600004C RID: 76 RVA: 0x000029EC File Offset: 0x00000BEC
		[Browsable(false)]
		[Category("Data")]
		[Description("选中学期Id")]
		public string TermId
		{
			get
			{
				return (this.ViewState["TermId"] == null) ? string.Empty : ((string)this.ViewState["TermId"]);
			}
			set
			{
				this.ViewState["TermId"] = value;
				this.SetCurTermInfo(value);
			}
		}

		// Token: 0x17000025 RID: 37
		// (get) Token: 0x0600004D RID: 77 RVA: 0x00002A0C File Offset: 0x00000C0C
		// (set) Token: 0x0600004E RID: 78 RVA: 0x00002A4C File Offset: 0x00000C4C
		[Browsable(false)]
		[Category("Data")]
		[Description("选中学期学年")]
		public string SelectedSchoolYear
		{
			get
			{
				return (this.ViewState["SelectedSchoolYear"] == null) ? string.Empty : ((string)this.ViewState["SelectedSchoolYear"]);
			}
			set
			{
				this.ViewState["SelectedSchoolYear"] = value;
			}
		}

		// Token: 0x17000026 RID: 38
		// (get) Token: 0x0600004F RID: 79 RVA: 0x00002A64 File Offset: 0x00000C64
		// (set) Token: 0x06000050 RID: 80 RVA: 0x00002AA4 File Offset: 0x00000CA4
		[Browsable(false)]
		public string UserId
		{
			get
			{
				return (this.ViewState["UserId"] == null) ? string.Empty : ((string)this.ViewState["UserId"]);
			}
			set
			{
				this.ViewState["UserId"] = value;
			}
		}

		// Token: 0x17000027 RID: 39
		// (get) Token: 0x06000051 RID: 81 RVA: 0x00002ABC File Offset: 0x00000CBC
		// (set) Token: 0x06000052 RID: 82 RVA: 0x00002AFC File Offset: 0x00000CFC
		[Browsable(false)]
		public string UserName
		{
			get
			{
				return (this.ViewState["UserName"] == null) ? string.Empty : ((string)this.ViewState["UserName"]);
			}
			set
			{
				this.ViewState["UserName"] = value;
			}
		}

		// Token: 0x17000028 RID: 40
		// (get) Token: 0x06000053 RID: 83 RVA: 0x00002B14 File Offset: 0x00000D14
		// (set) Token: 0x06000054 RID: 84 RVA: 0x00002B55 File Offset: 0x00000D55
		[Browsable(false)]
		public string[] RoleLevel
		{
			get
			{
				return (this.ViewState["RoleLevel"] == null) ? new string[0] : ((string[])this.ViewState["RoleLevel"]);
			}
			set
			{
				this.ViewState["RoleLevel"] = value;
			}
		}

		// Token: 0x06000055 RID: 85 RVA: 0x00002B6C File Offset: 0x00000D6C
		protected override void OnLoad(EventArgs e)
		{
			base.OnLoad(e);
			this.Page.RegisterRequiresPostBack(this);
			this.Page.ClientScript.GetPostBackEventReference(new PostBackOptions(this));
			bool visible = this.Visible;
			if (visible)
			{
				bool flag = HttpContext.Current.Items["IsRegistedTermJs"] == null;
				if (flag)
				{
					this.Page.ClientScript.RegisterClientScriptInclude("Area_Term", this.Page.ClientScript.GetWebResourceUrl(base.GetType(), "XYArea.js.Area_Term.js"));
					HttpContext.Current.Items["IsRegistedTermJs"] = true;
				}
			}
		}

		// Token: 0x06000056 RID: 86 RVA: 0x00002C1C File Offset: 0x00000E1C
		protected override void OnPreRender(EventArgs e)
		{
			base.OnPreRender(e);
			bool visible = this.Visible;
			if (visible)
			{
				this.CheckIsHistory(false);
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
				Area_Term.CitySelectChangedEventHandler citySelectChangedEventHandler = (Area_Term.CitySelectChangedEventHandler)base.Events[Area_Term.EventCitySelectChanged];
				Area_Term.DistrictSelectChangedEventHandler districtSelectChangedEventHandler = (Area_Term.DistrictSelectChangedEventHandler)base.Events[Area_Term.EventDistrictSelectChanged];
				Area_Term.SchoolSelectChangedEventHandler schoolSelectChangedEventHandler = (Area_Term.SchoolSelectChangedEventHandler)base.Events[Area_Term.EventSchoolSelectChanged];
				Area_Term.SelectChangedEventHandler selectChangedEventHandler = (Area_Term.SelectChangedEventHandler)base.Events[Area_Term.EventSelectChanged];
				Area_Term.TermSelectChangedEventHandler termSelectChangedEventHandler = (Area_Term.TermSelectChangedEventHandler)base.Events[Area_Term.EventTermSelectChanged];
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
				bool isTermEnable = this.IsTermEnable;
				if (isTermEnable)
				{
					stringBuilder2.AppendFormat("curTermId:'{0}',", this.TermId + "|" + this.IsCurrentTerm.ToString());
					stringBuilder2.AppendFormat("isHistory:{0},", this.IsHistory.ToString().ToLower());
					stringBuilder2.AppendFormat("SelectedSchoolYear:'{0}',", this.SelectedSchoolYear);
					stringBuilder2.AppendFormat("termHandler:{0},", (termSelectChangedEventHandler != null).ToString().ToLower());
					stringBuilder2.AppendFormat("isTermEnable:{0},", this.IsTermEnable.ToString().ToLower());
				}
				stringBuilder2.AppendFormat("cityHandler:{0},", (citySelectChangedEventHandler != null).ToString().ToLower());
				stringBuilder2.AppendFormat("districtHandler:{0},", (districtSelectChangedEventHandler != null).ToString().ToLower());
				stringBuilder2.AppendFormat("schoolHandler:{0},", (schoolSelectChangedEventHandler != null).ToString().ToLower());
				stringBuilder2.AppendFormat("selectChangeHandler:{0},", (selectChangedEventHandler != null).ToString().ToLower());
				stringBuilder2.Append("callback:{");
				stringBuilder2.AppendFormat("onCityChanged:{0},", (!string.IsNullOrEmpty(this.CityChangeFun)) ? this.CityChangeFun : "null");
				stringBuilder2.AppendFormat("onDistrictChanged:{0},", (!string.IsNullOrEmpty(this.DistrictChangeFun)) ? this.DistrictChangeFun : "null");
				stringBuilder2.AppendFormat("onSchoolChanged:{0},", (!string.IsNullOrEmpty(this.SchoolChangeFun)) ? this.SchoolChangeFun : "null");
				stringBuilder2.AppendFormat("onSelectChanged:{0},", (!string.IsNullOrEmpty(this.SelectChangeFun)) ? this.SelectChangeFun : "null");
				bool isTermEnable2 = this.IsTermEnable;
				if (isTermEnable2)
				{
					stringBuilder2.AppendFormat("onTermChanged:{0},", (!string.IsNullOrEmpty(this.TermChangeFun)) ? this.TermChangeFun : "null");
				}
				stringBuilder2.AppendFormat("onGradeChanged:{0}", (!string.IsNullOrEmpty(this.GradeChangeFun)) ? this.GradeChangeFun : "null");
				stringBuilder2.Append("}");
				stringBuilder.AppendLine("$(function () {");
				stringBuilder.AppendFormat("$.fn.Term.init('" + this.ClientID + "',{{{0}}});", stringBuilder2.ToString());
				stringBuilder.AppendLine("});");
				string key = this.ClientID + "_init";
				string script = string.Format("<script>{0}</script>", stringBuilder.ToString());
				this.Page.ClientScript.RegisterClientScriptBlock(base.GetType(), key, script);
				this.CheckIsHistory(this.IsHistory);
			}
		}

		// Token: 0x06000057 RID: 87 RVA: 0x00003124 File Offset: 0x00001324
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

		// Token: 0x06000058 RID: 88 RVA: 0x000031BC File Offset: 0x000013BC
		protected override void RenderContents(HtmlTextWriter writer)
		{
			bool visible = this.Visible;
			if (visible)
			{
				this.CheckIsHistory(false);
				this.RenderHtmls(writer);
				this.CheckIsHistory(this.IsHistory);
			}
		}

		// Token: 0x06000059 RID: 89 RVA: 0x000031F4 File Offset: 0x000013F4
		private void RenderHtmls(HtmlTextWriter writer)
		{
			string webResourceUrl = this.Page.ClientScript.GetWebResourceUrl(base.GetType(), "XYArea.image.up_down.png");
			writer.AddAttribute("default", this.DefaultColumnPath);
			writer.AddAttribute(HtmlTextWriterAttribute.Class, "addr-select addr-select-term");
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
			writer.AddAttribute(HtmlTextWriterAttribute.Id, this.ClientID + "_Areahid");
			writer.AddAttribute(HtmlTextWriterAttribute.Name, this.UniqueID + "_Areahid");
			writer.RenderBeginTag(HtmlTextWriterTag.Input);
			writer.RenderEndTag();
			bool isTermEnable = this.IsTermEnable;
			if (isTermEnable)
			{
				writer.AddAttribute(HtmlTextWriterAttribute.Type, "hidden");
				writer.AddAttribute(HtmlTextWriterAttribute.Value, this.TermId + "|" + this.IsCurrentTerm.ToString());
				writer.AddAttribute(HtmlTextWriterAttribute.Id, this.ClientID + "_Termhid");
				writer.AddAttribute(HtmlTextWriterAttribute.Name, this.UniqueID + "_Termhid");
				writer.RenderBeginTag(HtmlTextWriterTag.Input);
				writer.RenderEndTag();
				writer.AddAttribute(HtmlTextWriterAttribute.Type, "hidden");
				writer.AddAttribute(HtmlTextWriterAttribute.Value, this.SelectedSchoolYear);
				writer.AddAttribute(HtmlTextWriterAttribute.Id, this.ClientID + "_SchoolYearhid");
				writer.AddAttribute(HtmlTextWriterAttribute.Name, this.UniqueID + "_SchoolYearhid");
				writer.RenderBeginTag(HtmlTextWriterTag.Input);
				writer.RenderEndTag();
			}
			writer.RenderEndTag();
		}

		// Token: 0x0600005A RID: 90 RVA: 0x000034A8 File Offset: 0x000016A8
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
				bool isTermEnable = this.IsTermEnable;
				if (isTermEnable)
				{
					bool flag5 = !string.IsNullOrEmpty(this.TermId);
					if (flag5)
					{
						YunEdu.Model.JC_TermInfos model2 = this.bllTerm.GetModel(new Guid(this.TermId));
						bool flag6 = model2 != null && model2.SchoolColumnPath.Equals(this.CurrentColumnPath);
						if (flag6)
						{
							writer.AddStyleAttribute(HtmlTextWriterStyle.Color, "#cfcfcf");
							writer.RenderBeginTag(HtmlTextWriterTag.Span);
							writer.Write("/[" + model2.SchoolYear + "]" + model2.TermName);
							writer.RenderEndTag();
						}
					}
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

		// Token: 0x0600005B RID: 91 RVA: 0x000036E4 File Offset: 0x000018E4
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
				writer.AddAttribute("attr-level", "2");
				writer.RenderBeginTag(HtmlTextWriterTag.A);
				writer.Write(this._tabs[1]);
				writer.RenderEndTag();
				writer.AddAttribute("attr-cont", "city-district");
				writer.AddAttribute("attr-level", "3");
				writer.RenderBeginTag(HtmlTextWriterTag.A);
				writer.Write(this._tabs[2]);
				writer.RenderEndTag();
				writer.AddAttribute("attr-cont", "city-school");
				writer.AddAttribute("attr-level", "4");
				writer.RenderBeginTag(HtmlTextWriterTag.A);
				writer.Write(this._tabs[3]);
				writer.RenderEndTag();
				bool isHasChildSchool = this._isHasChildSchool;
				if (isHasChildSchool)
				{
					writer.AddAttribute(HtmlTextWriterAttribute.Class, "childschool");
					writer.AddAttribute("attr-cont", "city-childschool");
					writer.AddAttribute("attr-level", "5");
					writer.RenderBeginTag(HtmlTextWriterTag.A);
					writer.Write(this._tabs[4]);
					writer.RenderEndTag();
				}
				break;
			}
			case 2:
			{
				writer.AddAttribute("attr-cont", "city-district");
				writer.AddAttribute("attr-level", "3");
				writer.RenderBeginTag(HtmlTextWriterTag.A);
				writer.Write(this._tabs[2]);
				writer.RenderEndTag();
				writer.AddAttribute("attr-cont", "city-school");
				writer.AddAttribute("attr-level", "4");
				writer.RenderBeginTag(HtmlTextWriterTag.A);
				writer.Write(this._tabs[3]);
				writer.RenderEndTag();
				bool isHasChildSchool2 = this._isHasChildSchool;
				if (isHasChildSchool2)
				{
					writer.AddAttribute(HtmlTextWriterAttribute.Class, "childschool");
					writer.AddAttribute("attr-cont", "city-childschool");
					writer.AddAttribute("attr-level", "5");
					writer.RenderBeginTag(HtmlTextWriterTag.A);
					writer.Write(this._tabs[4]);
					writer.RenderEndTag();
				}
				break;
			}
			case 3:
			{
				writer.AddAttribute("attr-cont", "city-school");
				writer.AddAttribute("attr-level", "4");
				writer.RenderBeginTag(HtmlTextWriterTag.A);
				writer.Write(this._tabs[3]);
				writer.RenderEndTag();
				bool isHasChildSchool3 = this._isHasChildSchool;
				if (isHasChildSchool3)
				{
					writer.AddAttribute(HtmlTextWriterAttribute.Class, "childschool");
					writer.AddAttribute("attr-cont", "city-childschool");
					writer.AddAttribute("attr-level", "5");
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
					writer.AddAttribute("attr-level", "5");
					writer.RenderBeginTag(HtmlTextWriterTag.A);
					writer.Write(this._tabs[4]);
					writer.RenderEndTag();
				}
				break;
			}
			}
			bool isTermEnable = this.IsTermEnable;
			if (isTermEnable)
			{
				writer.AddAttribute("attr-cont", "city-term");
				writer.AddAttribute("attr-level", "6");
				writer.RenderBeginTag(HtmlTextWriterTag.A);
				writer.Write(this._tabs[5]);
				writer.RenderEndTag();
			}
		}

		// Token: 0x0600005C RID: 92 RVA: 0x00003B20 File Offset: 0x00001D20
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
			bool isTermEnable = this.IsTermEnable;
			if (isTermEnable)
			{
				writer.AddAttribute(HtmlTextWriterAttribute.Class, "city-select city-term");
				writer.AddAttribute("aria-level", "6");
				writer.RenderBeginTag(HtmlTextWriterTag.Div);
				writer.RenderEndTag();
			}
		}

		// Token: 0x0600005D RID: 93 RVA: 0x00003DE4 File Offset: 0x00001FE4
		public string GetCallbackResult()
		{
			return this._result;
		}

		// Token: 0x0600005E RID: 94 RVA: 0x00003DFC File Offset: 0x00001FFC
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

		// Token: 0x0600005F RID: 95 RVA: 0x00003E74 File Offset: 0x00002074
		public void RaiseCallbackEvent(string eventArgument)
		{
			Dictionary<string, string> dictionary = this.PrepareRequesArgs(eventArgument);
			this.CheckIsHistory(false);
			bool flag = dictionary.ContainsKey("type");
			if (flag)
			{
				string text = dictionary["type"];
				string a = text;
				if (!(a == "GetArea"))
				{
					if (!(a == "GetSchool"))
					{
						if (!(a == "GetGroupSchool"))
						{
							if (a == "GetTerms")
							{
								this.GetTerm(dictionary);
							}
						}
						else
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
			this.CheckIsHistory(this.IsHistory);
		}

		// Token: 0x06000060 RID: 96 RVA: 0x00003F20 File Offset: 0x00002120
		public void RaisePostBackEvent(string eventArgument)
		{
			bool flag = !string.IsNullOrEmpty(eventArgument);
			if (flag)
			{
				bool flag2 = true;
				if (!(eventArgument == "city"))
				{
					if (!(eventArgument == "district"))
					{
						if (!(eventArgument == "school") && !(eventArgument == "childschool"))
						{
							if (eventArgument == "term")
							{
								bool isTermEnable = this.IsTermEnable;
								if (isTermEnable)
								{
									this.OnTermSelectChanged(new EventArgs());
								}
								flag2 = false;
							}
						}
						else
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
				bool flag3 = flag2;
				if (flag3)
				{
					this.OnSelectChanged(new EventArgs());
				}
			}
		}

		// Token: 0x06000061 RID: 97 RVA: 0x00003FE8 File Offset: 0x000021E8
		public virtual bool LoadPostData(string postDataKey, NameValueCollection postCollection)
		{
			this._isPostProcess = true;
			string text = postCollection[postDataKey + "_Areahid"];
			string text2 = postCollection[postDataKey + "_Termhid"];
			string selectedSchoolYear = postCollection[postDataKey + "_SchoolYearhid"];
			string text3 = postCollection[postDataKey + "_Gradehid"];
			bool flag = !string.IsNullOrEmpty(text) && text.Length > 0;
			if (flag)
			{
				bool flag2 = !this.CurrentColumnPath.Equals(text);
				if (flag2)
				{
					this.CurrentColumnPath = text;
				}
			}
			bool isTermEnable = this.IsTermEnable;
			if (isTermEnable)
			{
				bool flag3 = !string.IsNullOrEmpty(text2);
				if (flag3)
				{
					string[] array = text2.Split(new char[]
					{
						'|'
					});
					this.TermId = array[0];
					this.SelectedSchoolYear = selectedSchoolYear;
					this.IsCurrentTerm = (array[1] == "1" || array[1].ToLower() == "true");
					bool flag4 = !string.IsNullOrEmpty(this.TermId);
					if (flag4)
					{
						bool flag5 = !string.IsNullOrEmpty(this.SelectedSchoolYear) && this.SelectedSchoolYear == this.SchoolYear;
						if (flag5)
						{
							this.IsHistory = false;
						}
						else
						{
							this.IsHistory = true;
						}
					}
					else
					{
						this.IsHistory = false;
					}
				}
				else
				{
					this.TermId = "";
					this.SelectedSchoolYear = "";
					this.IsCurrentTerm = true;
					this.IsHistory = false;
				}
			}
			this._isPostProcess = false;
			return true;
		}

		// Token: 0x06000062 RID: 98 RVA: 0x00004191 File Offset: 0x00002391
		public void RaisePostDataChangedEvent()
		{
		}

		// Token: 0x06000063 RID: 99 RVA: 0x00004194 File Offset: 0x00002394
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

		// Token: 0x06000064 RID: 100 RVA: 0x000042F0 File Offset: 0x000024F0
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

		// Token: 0x06000065 RID: 101 RVA: 0x0000444C File Offset: 0x0000264C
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

		// Token: 0x06000066 RID: 102 RVA: 0x0000458C File Offset: 0x0000278C
		private void GetTerm(Dictionary<string, string> _request)
		{
			int schoolColumnId = 0;
			bool flag = int.TryParse(_request["ColumnId"], out schoolColumnId);
			if (flag)
			{
				Dictionary<string, object> dictionary = new Dictionary<string, object>();
				List<TermInfo> list = new List<TermInfo>();
				DataSet termList = this.bllTerm.GetTermList(schoolColumnId);
				bool flag2 = termList != null && termList.Tables.Count > 0 && termList.Tables[0].Rows.Count > 0;
				if (flag2)
				{
					foreach (object obj in termList.Tables[0].Rows)
					{
						DataRow dataRow = (DataRow)obj;
						list.Add(new TermInfo
						{
							Id = dataRow["ID"].ToString() + "|" + dataRow["IsCurrentTerm"].ToString(),
							Name = dataRow["FullTermName"].ToString(),
							SchoolYear = dataRow["SchoolYear"].ToString(),
							IsCurrent = bool.Parse(dataRow["IsCurrentTerm"].ToString())
						});
					}
				}
				dictionary.Add("id", this.ClientID);
				dictionary.Add("data", list);
				this._result = JsonConvert.SerializeObject(dictionary);
			}
		}

		// Token: 0x06000067 RID: 103 RVA: 0x00004730 File Offset: 0x00002930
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
					this.SetTermInfo();
				}
				else
				{
					this.CurrentColumnPath = this.DefaultColumnPath;
				}
			}
		}

		// Token: 0x06000068 RID: 104 RVA: 0x00004810 File Offset: 0x00002A10
		private void SetDefaultTermInfo()
		{
			bool flag = this.CurrentColumnId != null && !base.DesignMode;
			if (flag)
			{
				try
				{
					YunEdu.Model.JC_TermInfos curTerm = this.bllTerm.GetCurTerm(this.CurrentColumnId.Value);
					bool flag2 = curTerm != null;
					if (flag2)
					{
						this.SchoolYear = curTerm.SchoolYear;
						this.TermId = curTerm.ID.ToString();
						this.SelectedSchoolYear = curTerm.SchoolYear;
					}
				}
				catch (Exception)
				{
				}
				finally
				{
					this.IsHistory = false;
					this.IsCurrentTerm = true;
				}
			}
		}

		// Token: 0x06000069 RID: 105 RVA: 0x000048D4 File Offset: 0x00002AD4
		private void SetTermInfo()
		{
			bool flag = this.CurrentColumnId != null && !base.DesignMode;
			if (flag)
			{
				try
				{
					YunEdu.Model.JC_TermInfos curTerm = this.bllTerm.GetCurTerm(this.CurrentColumnId.Value);
					bool flag2 = curTerm != null;
					if (flag2)
					{
						this.SchoolYear = curTerm.SchoolYear;
						bool flag3 = !this.IsTermEnable;
						if (flag3)
						{
							this.TermId = curTerm.ID.ToString();
							this.SelectedSchoolYear = curTerm.SchoolYear;
							this.IsCurrentTerm = true;
							this.IsHistory = false;
						}
					}
					else
					{
						this.IsHistory = false;
						this.IsCurrentTerm = true;
					}
				}
				catch (Exception)
				{
					this.IsHistory = false;
					this.IsCurrentTerm = true;
				}
			}
		}

		// Token: 0x0600006A RID: 106 RVA: 0x000049C0 File Offset: 0x00002BC0
		private void SetCurTermInfo(string termId)
		{
			bool flag = !this._isPostProcess && !base.DesignMode;
			if (flag)
			{
				bool flag2 = !string.IsNullOrEmpty(termId) && this.CurrentColumnId != null;
				if (flag2)
				{
					try
					{
						YunEdu.Model.JC_TermInfos curTerm = this.bllTerm.GetCurTerm(this.CurrentColumnId.Value);
						YunEdu.Model.JC_TermInfos model = this.bllTerm.GetModel(new Guid(termId));
						bool flag3 = model != null && curTerm != null;
						if (flag3)
						{
							bool flag4 = model.SchoolColumnId.Equals(curTerm.SchoolColumnId);
							if (flag4)
							{
								this.IsCurrentTerm = model.IsCurrentTerm;
								this.SelectedSchoolYear = model.SchoolYear;
								this.IsHistory = !model.SchoolYear.Equals(curTerm.SchoolYear);
							}
							else
							{
								this.TermId = "";
							}
						}
						else
						{
							this.TermId = "";
						}
					}
					catch (Exception)
					{
						this.TermId = "";
					}
				}
				else
				{
					this.IsHistory = false;
					this.IsCurrentTerm = true;
				}
			}
		}

		// Token: 0x0600006B RID: 107 RVA: 0x00004AFC File Offset: 0x00002CFC
		public void CheckIsHistory(bool isHistory)
		{
			HttpCookie httpCookie = HttpContext.Current.Request.Cookies["69FE6FED7CB5B1C3D69EE7A725EB43EF"];
			bool flag = httpCookie == null;
			if (flag)
			{
				httpCookie = new HttpCookie("69FE6FED7CB5B1C3D69EE7A725EB43EF");
			}
			httpCookie.Value = DESEncrypt.Encrypt(isHistory.ToString().ToLower(), "Xue@Yun%66");
			HttpContext.Current.Response.Cookies.Add(httpCookie);
		}

		// Token: 0x14000001 RID: 1
		// (add) Token: 0x0600006C RID: 108 RVA: 0x00004B6C File Offset: 0x00002D6C
		// (remove) Token: 0x0600006D RID: 109 RVA: 0x00004B81 File Offset: 0x00002D81
		[Browsable(true)]
		[Category("Action")]
		[Description("城市选择改变事件")]
		public event Area_Term.CitySelectChangedEventHandler CitySelectChanged
		{
			add
			{
				base.Events.AddHandler(Area_Term.EventCitySelectChanged, value);
			}
			remove
			{
				base.Events.RemoveHandler(Area_Term.EventCitySelectChanged, value);
			}
		}

		// Token: 0x14000002 RID: 2
		// (add) Token: 0x0600006E RID: 110 RVA: 0x00004B96 File Offset: 0x00002D96
		// (remove) Token: 0x0600006F RID: 111 RVA: 0x00004BAB File Offset: 0x00002DAB
		[Browsable(true)]
		[Category("Action")]
		[Description("县区选择改变事件")]
		public event Area_Term.DistrictSelectChangedEventHandler DistrictSelectChanged
		{
			add
			{
				base.Events.AddHandler(Area_Term.EventDistrictSelectChanged, value);
			}
			remove
			{
				base.Events.RemoveHandler(Area_Term.EventDistrictSelectChanged, value);
			}
		}

		// Token: 0x14000003 RID: 3
		// (add) Token: 0x06000070 RID: 112 RVA: 0x00004BC0 File Offset: 0x00002DC0
		// (remove) Token: 0x06000071 RID: 113 RVA: 0x00004BD5 File Offset: 0x00002DD5
		[Browsable(true)]
		[Category("Action")]
		[Description("学校选择改变事件")]
		public event Area_Term.SchoolSelectChangedEventHandler SchoolSelectChanged
		{
			add
			{
				base.Events.AddHandler(Area_Term.EventSchoolSelectChanged, value);
			}
			remove
			{
				base.Events.RemoveHandler(Area_Term.EventSchoolSelectChanged, value);
			}
		}

		// Token: 0x14000004 RID: 4
		// (add) Token: 0x06000072 RID: 114 RVA: 0x00004BEA File Offset: 0x00002DEA
		// (remove) Token: 0x06000073 RID: 115 RVA: 0x00004BFF File Offset: 0x00002DFF
		[Browsable(true)]
		[Category("Action")]
		[Description("选择改变事件")]
		public event Area_Term.SelectChangedEventHandler SelectChanged
		{
			add
			{
				base.Events.AddHandler(Area_Term.EventSelectChanged, value);
			}
			remove
			{
				base.Events.RemoveHandler(Area_Term.EventSelectChanged, value);
			}
		}

		// Token: 0x14000005 RID: 5
		// (add) Token: 0x06000074 RID: 116 RVA: 0x00004C14 File Offset: 0x00002E14
		// (remove) Token: 0x06000075 RID: 117 RVA: 0x00004C29 File Offset: 0x00002E29
		[Browsable(true)]
		[Category("Action")]
		[Description("年级选择改变事件")]
		public event Area_Term.TermSelectChangedEventHandler TermSelectChanged
		{
			add
			{
				base.Events.AddHandler(Area_Term.EventTermSelectChanged, value);
			}
			remove
			{
				base.Events.RemoveHandler(Area_Term.EventTermSelectChanged, value);
			}
		}

		// Token: 0x06000076 RID: 118 RVA: 0x00004C40 File Offset: 0x00002E40
		protected virtual void OnCitySelectChanged(EventArgs e)
		{
			Area_Term.CitySelectChangedEventHandler citySelectChangedEventHandler = (Area_Term.CitySelectChangedEventHandler)base.Events[Area_Term.EventCitySelectChanged];
			bool flag = citySelectChangedEventHandler != null;
			if (flag)
			{
				citySelectChangedEventHandler(this, e);
			}
		}

		// Token: 0x06000077 RID: 119 RVA: 0x00004C78 File Offset: 0x00002E78
		protected virtual void OnDistrictSelectChanged(EventArgs e)
		{
			Area_Term.DistrictSelectChangedEventHandler districtSelectChangedEventHandler = (Area_Term.DistrictSelectChangedEventHandler)base.Events[Area_Term.EventDistrictSelectChanged];
			bool flag = districtSelectChangedEventHandler != null;
			if (flag)
			{
				districtSelectChangedEventHandler(this, e);
			}
		}

		// Token: 0x06000078 RID: 120 RVA: 0x00004CB0 File Offset: 0x00002EB0
		protected virtual void OnSchoolSelectChanged(EventArgs e)
		{
			Area_Term.SchoolSelectChangedEventHandler schoolSelectChangedEventHandler = (Area_Term.SchoolSelectChangedEventHandler)base.Events[Area_Term.EventSchoolSelectChanged];
			bool flag = schoolSelectChangedEventHandler != null;
			if (flag)
			{
				schoolSelectChangedEventHandler(this, e);
			}
		}

		// Token: 0x06000079 RID: 121 RVA: 0x00004CE8 File Offset: 0x00002EE8
		protected virtual void OnSelectChanged(EventArgs e)
		{
			Area_Term.SelectChangedEventHandler selectChangedEventHandler = (Area_Term.SelectChangedEventHandler)base.Events[Area_Term.EventSelectChanged];
			bool flag = selectChangedEventHandler != null;
			if (flag)
			{
				selectChangedEventHandler(this, e);
			}
		}

		// Token: 0x0600007A RID: 122 RVA: 0x00004D20 File Offset: 0x00002F20
		protected virtual void OnTermSelectChanged(EventArgs e)
		{
			Area_Term.TermSelectChangedEventHandler termSelectChangedEventHandler = (Area_Term.TermSelectChangedEventHandler)base.Events[Area_Term.EventTermSelectChanged];
			bool flag = termSelectChangedEventHandler != null;
			if (flag)
			{
				termSelectChangedEventHandler(this, e);
			}
		}

		// Token: 0x04000011 RID: 17
		private YunEdu.BLL.BM_Areas bllArea = new YunEdu.BLL.BM_Areas();

		// Token: 0x04000012 RID: 18
		private YunEdu.BLL.JC_GradeInfos bllGrade = new YunEdu.BLL.JC_GradeInfos();

		// Token: 0x04000013 RID: 19
		private YunEdu.BLL.JC_Subjects bllSubjects = new YunEdu.BLL.JC_Subjects();

		// Token: 0x04000014 RID: 20
		private YunEdu.BLL.JC_FamilyInfos bllFamily = new YunEdu.BLL.JC_FamilyInfos();

		// Token: 0x04000015 RID: 21
		private YunEdu.BLL.JC_StudentInfos bllStudent = new YunEdu.BLL.JC_StudentInfos();

		// Token: 0x04000016 RID: 22
		private YunEdu.BLL.JC_TermInfos bllTerm = new YunEdu.BLL.JC_TermInfos();

		// Token: 0x04000017 RID: 23
		private List<string> _tabs = new List<string>();

		// Token: 0x04000018 RID: 24
		private bool _isHasChildSchool = false;

		// Token: 0x04000019 RID: 25
		private string _result = string.Empty;

		// Token: 0x0400001A RID: 26
		private const string IsRegistedCss = "IsRegistedCss";

		// Token: 0x0400001B RID: 27
		private const string IsRegistedGradeJs = "IsRegistedTermJs";

		// Token: 0x0400001C RID: 28
		private bool _isPostProcess = false;

		// Token: 0x0400001D RID: 29
		protected static readonly object EventCitySelectChanged = new object();

		// Token: 0x0400001E RID: 30
		protected static readonly object EventDistrictSelectChanged = new object();

		// Token: 0x0400001F RID: 31
		protected static readonly object EventSchoolSelectChanged = new object();

		// Token: 0x04000020 RID: 32
		protected static readonly object EventSelectChanged = new object();

		// Token: 0x04000021 RID: 33
		private static readonly object EventTermSelectChanged = new object();

		// Token: 0x04000022 RID: 34
		protected static readonly object EventGradeSelectChanged = new object();

		// Token: 0x0200000B RID: 11
		// (Invoke) Token: 0x06000181 RID: 385
		public delegate void CitySelectChangedEventHandler(object sender, EventArgs e);

		// Token: 0x0200000C RID: 12
		// (Invoke) Token: 0x06000185 RID: 389
		public delegate void DistrictSelectChangedEventHandler(object sender, EventArgs e);

		// Token: 0x0200000D RID: 13
		// (Invoke) Token: 0x06000189 RID: 393
		public delegate void SchoolSelectChangedEventHandler(object sender, EventArgs e);

		// Token: 0x0200000E RID: 14
		// (Invoke) Token: 0x0600018D RID: 397
		public delegate void SelectChangedEventHandler(object sender, EventArgs e);

		// Token: 0x0200000F RID: 15
		// (Invoke) Token: 0x06000191 RID: 401
		public delegate void TermSelectChangedEventHandler(object sender, EventArgs e);
	}
}
