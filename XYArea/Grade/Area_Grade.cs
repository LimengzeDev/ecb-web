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
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common.DEncrypt;
using YunEdu.Model;

namespace XYArea.Grade
{
	// Token: 0x02000007 RID: 7
	[ToolboxData("<{0}:Area_Grade runat=server></{0}:Area_Grade>")]
	public class Area_Grade : WebControl, IPostBackEventHandler, IPostBackDataHandler, ICallbackEventHandler
	{
		// Token: 0x0600007C RID: 124 RVA: 0x00004D94 File Offset: 0x00002F94
		public Area_Grade()
		{
			this._tabs.Add("省份");
			this._tabs.Add("城市");
			this._tabs.Add("县区");
			this._tabs.Add("学校");
			this._tabs.Add("附属学校");
			this._tabs.Add("学期");
			this._tabs.Add("年级");
		}

		// Token: 0x17000029 RID: 41
		// (get) Token: 0x0600007D RID: 125 RVA: 0x00004E94 File Offset: 0x00003094
		protected override HtmlTextWriterTag TagKey
		{
			get
			{
				return HtmlTextWriterTag.Div;
			}
		}

		// Token: 0x1700002A RID: 42
		// (get) Token: 0x0600007E RID: 126 RVA: 0x00004EA8 File Offset: 0x000030A8
		// (set) Token: 0x0600007F RID: 127 RVA: 0x000022BA File Offset: 0x000004BA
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

		// Token: 0x1700002B RID: 43
		// (get) Token: 0x06000080 RID: 128 RVA: 0x00004F00 File Offset: 0x00003100
		// (set) Token: 0x06000081 RID: 129 RVA: 0x0000232A File Offset: 0x0000052A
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

		// Token: 0x1700002C RID: 44
		// (get) Token: 0x06000082 RID: 130 RVA: 0x00004F58 File Offset: 0x00003158
		// (set) Token: 0x06000083 RID: 131 RVA: 0x0000239A File Offset: 0x0000059A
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

		// Token: 0x1700002D RID: 45
		// (get) Token: 0x06000084 RID: 132 RVA: 0x00004FB0 File Offset: 0x000031B0
		// (set) Token: 0x06000085 RID: 133 RVA: 0x00004FF0 File Offset: 0x000031F0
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

		// Token: 0x1700002E RID: 46
		// (get) Token: 0x06000086 RID: 134 RVA: 0x0000500C File Offset: 0x0000320C
		// (set) Token: 0x06000087 RID: 135 RVA: 0x00002450 File Offset: 0x00000650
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

		// Token: 0x1700002F RID: 47
		// (get) Token: 0x06000088 RID: 136 RVA: 0x0000504C File Offset: 0x0000324C
		// (set) Token: 0x06000089 RID: 137 RVA: 0x000024A8 File Offset: 0x000006A8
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

		// Token: 0x17000030 RID: 48
		// (get) Token: 0x0600008A RID: 138 RVA: 0x0000508C File Offset: 0x0000328C
		// (set) Token: 0x0600008B RID: 139 RVA: 0x000024FC File Offset: 0x000006FC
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

		// Token: 0x17000031 RID: 49
		// (get) Token: 0x0600008C RID: 140 RVA: 0x000050C8 File Offset: 0x000032C8
		// (set) Token: 0x0600008D RID: 141 RVA: 0x00002558 File Offset: 0x00000758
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

		// Token: 0x17000032 RID: 50
		// (get) Token: 0x0600008E RID: 142 RVA: 0x00005108 File Offset: 0x00003308
		// (set) Token: 0x0600008F RID: 143 RVA: 0x000025AC File Offset: 0x000007AC
		[Browsable(true)]
		[Category("Action")]
		[DefaultValue("false")]
		[Description("是否使用学期")]
		public bool IsTermEnable
		{
			get
			{
				return this.ViewState["IsTermEnable"] != null && (bool)this.ViewState["IsTermEnable"];
			}
			set
			{
				this.ViewState["IsTermEnable"] = value;
			}
		}

		// Token: 0x17000033 RID: 51
		// (get) Token: 0x06000090 RID: 144 RVA: 0x00005144 File Offset: 0x00003344
		// (set) Token: 0x06000091 RID: 145 RVA: 0x00005184 File Offset: 0x00003384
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

		// Token: 0x17000034 RID: 52
		// (get) Token: 0x06000092 RID: 146 RVA: 0x00005210 File Offset: 0x00003410
		// (set) Token: 0x06000093 RID: 147 RVA: 0x000026D4 File Offset: 0x000008D4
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

		// Token: 0x17000035 RID: 53
		// (get) Token: 0x06000094 RID: 148 RVA: 0x00005250 File Offset: 0x00003450
		// (set) Token: 0x06000095 RID: 149 RVA: 0x0000272C File Offset: 0x0000092C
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

		// Token: 0x17000036 RID: 54
		// (get) Token: 0x06000096 RID: 150 RVA: 0x00005290 File Offset: 0x00003490
		// (set) Token: 0x06000097 RID: 151 RVA: 0x00002784 File Offset: 0x00000984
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

		// Token: 0x17000037 RID: 55
		// (get) Token: 0x06000098 RID: 152 RVA: 0x000052D0 File Offset: 0x000034D0
		// (set) Token: 0x06000099 RID: 153 RVA: 0x000027DC File Offset: 0x000009DC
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

		// Token: 0x17000038 RID: 56
		// (get) Token: 0x0600009A RID: 154 RVA: 0x00005310 File Offset: 0x00003510
		// (set) Token: 0x0600009B RID: 155 RVA: 0x00002834 File Offset: 0x00000A34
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

		// Token: 0x17000039 RID: 57
		// (get) Token: 0x0600009C RID: 156 RVA: 0x00005350 File Offset: 0x00003550
		// (set) Token: 0x0600009D RID: 157 RVA: 0x0000288C File Offset: 0x00000A8C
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

		// Token: 0x1700003A RID: 58
		// (get) Token: 0x0600009E RID: 158 RVA: 0x00005390 File Offset: 0x00003590
		// (set) Token: 0x0600009F RID: 159 RVA: 0x000028E4 File Offset: 0x00000AE4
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

		// Token: 0x1700003B RID: 59
		// (get) Token: 0x060000A0 RID: 160 RVA: 0x000053D0 File Offset: 0x000035D0
		// (set) Token: 0x060000A1 RID: 161 RVA: 0x00002938 File Offset: 0x00000B38
		[Browsable(false)]
		[Category("Data")]
		[DefaultValue("false")]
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

		// Token: 0x1700003C RID: 60
		// (get) Token: 0x060000A2 RID: 162 RVA: 0x0000540C File Offset: 0x0000360C
		// (set) Token: 0x060000A3 RID: 163 RVA: 0x00002990 File Offset: 0x00000B90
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

		// Token: 0x1700003D RID: 61
		// (get) Token: 0x060000A4 RID: 164 RVA: 0x00005448 File Offset: 0x00003648
		// (set) Token: 0x060000A5 RID: 165 RVA: 0x00005488 File Offset: 0x00003688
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

		// Token: 0x1700003E RID: 62
		// (get) Token: 0x060000A6 RID: 166 RVA: 0x000054A8 File Offset: 0x000036A8
		// (set) Token: 0x060000A7 RID: 167 RVA: 0x00002A4C File Offset: 0x00000C4C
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

		// Token: 0x1700003F RID: 63
		// (get) Token: 0x060000A8 RID: 168 RVA: 0x000054E8 File Offset: 0x000036E8
		// (set) Token: 0x060000A9 RID: 169 RVA: 0x00005528 File Offset: 0x00003728
		[Browsable(false)]
		[Category("Data")]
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

		// Token: 0x17000040 RID: 64
		// (get) Token: 0x060000AA RID: 170 RVA: 0x00005540 File Offset: 0x00003740
		// (set) Token: 0x060000AB RID: 171 RVA: 0x00002AA4 File Offset: 0x00000CA4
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

		// Token: 0x17000041 RID: 65
		// (get) Token: 0x060000AC RID: 172 RVA: 0x00005580 File Offset: 0x00003780
		// (set) Token: 0x060000AD RID: 173 RVA: 0x00002AFC File Offset: 0x00000CFC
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

		// Token: 0x17000042 RID: 66
		// (get) Token: 0x060000AE RID: 174 RVA: 0x000055C0 File Offset: 0x000037C0
		// (set) Token: 0x060000AF RID: 175 RVA: 0x00002B55 File Offset: 0x00000D55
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

		// Token: 0x060000B0 RID: 176 RVA: 0x00005604 File Offset: 0x00003804
		protected override void OnLoad(EventArgs e)
		{
			base.OnLoad(e);
			this.Page.RegisterRequiresPostBack(this);
			this.Page.ClientScript.GetPostBackEventReference(new PostBackOptions(this));
			bool visible = this.Visible;
			if (visible)
			{
				bool flag = HttpContext.Current.Items["IsRegistedGradeJs"] == null;
				if (flag)
				{
					this.Page.ClientScript.RegisterClientScriptInclude("Area_Grade", this.Page.ClientScript.GetWebResourceUrl(base.GetType(), "XYArea.js.Area_Grade.js"));
					HttpContext.Current.Items["IsRegistedGradeJs"] = true;
				}
			}
		}

		// Token: 0x060000B1 RID: 177 RVA: 0x000056B4 File Offset: 0x000038B4
		protected override void OnPreRender(EventArgs e)
		{
			base.OnPreRender(e);
			bool visible = this.Visible;
			if (visible)
			{
				this.CheckIsHistory(false);
				this.SetCurGradeId();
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
				Area_Grade.CitySelectChangedEventHandler citySelectChangedEventHandler = (Area_Grade.CitySelectChangedEventHandler)base.Events[Area_Grade.EventCitySelectChanged];
				Area_Grade.DistrictSelectChangedEventHandler districtSelectChangedEventHandler = (Area_Grade.DistrictSelectChangedEventHandler)base.Events[Area_Grade.EventDistrictSelectChanged];
				Area_Grade.SchoolSelectChangedEventHandler schoolSelectChangedEventHandler = (Area_Grade.SchoolSelectChangedEventHandler)base.Events[Area_Grade.EventSchoolSelectChanged];
				Area_Grade.SelectChangedEventHandler selectChangedEventHandler = (Area_Grade.SelectChangedEventHandler)base.Events[Area_Grade.EventSelectChanged];
				Area_Grade.TermSelectChangedEventHandler termSelectChangedEventHandler = (Area_Grade.TermSelectChangedEventHandler)base.Events[Area_Grade.EventTermSelectChanged];
				Area_Grade.GradeSelectChangedEventHandler gradeSelectChangedEventHandler = (Area_Grade.GradeSelectChangedEventHandler)base.Events[Area_Grade.EventGradeSelectChanged];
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
				stringBuilder2.AppendFormat("curGradeId:'{0}',", this.GradeId);
				stringBuilder2.AppendFormat("cityHandler:{0},", (citySelectChangedEventHandler != null).ToString().ToLower());
				stringBuilder2.AppendFormat("districtHandler:{0},", (districtSelectChangedEventHandler != null).ToString().ToLower());
				stringBuilder2.AppendFormat("schoolHandler:{0},", (schoolSelectChangedEventHandler != null).ToString().ToLower());
				stringBuilder2.AppendFormat("selectChangeHandler:{0},", (selectChangedEventHandler != null).ToString().ToLower());
				stringBuilder2.AppendFormat("gradeHandler:{0},", (gradeSelectChangedEventHandler != null).ToString().ToLower());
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
				stringBuilder.AppendFormat("$.fn.Grade.init('" + this.ClientID + "',{{{0}}});", stringBuilder2.ToString());
				stringBuilder.AppendLine("});");
				string key = this.ClientID + "_init";
				string script = string.Format("<script>{0}</script>", stringBuilder.ToString());
				this.Page.ClientScript.RegisterClientScriptBlock(base.GetType(), key, script);
				this.CheckIsHistory(this.IsHistory);
			}
		}

		// Token: 0x060000B2 RID: 178 RVA: 0x00005C08 File Offset: 0x00003E08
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

		// Token: 0x060000B3 RID: 179 RVA: 0x00005CA0 File Offset: 0x00003EA0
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

		// Token: 0x060000B4 RID: 180 RVA: 0x00005CD8 File Offset: 0x00003ED8
		private void RenderHtmls(HtmlTextWriter writer)
		{
			string webResourceUrl = this.Page.ClientScript.GetWebResourceUrl(base.GetType(), "XYArea.image.up_down.png");
			writer.AddAttribute("default", this.DefaultColumnPath);
			writer.AddAttribute(HtmlTextWriterAttribute.Class, "addr-select addr-select-grade");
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
			writer.AddAttribute(HtmlTextWriterAttribute.Type, "hidden");
			writer.AddAttribute(HtmlTextWriterAttribute.Value, this.GradeId);
			writer.AddAttribute(HtmlTextWriterAttribute.Id, this.ClientID + "_Gradehid");
			writer.AddAttribute(HtmlTextWriterAttribute.Name, this.UniqueID + "_Gradehid");
			writer.RenderBeginTag(HtmlTextWriterTag.Input);
			writer.RenderEndTag();
			writer.RenderEndTag();
		}

		// Token: 0x060000B5 RID: 181 RVA: 0x00005FEC File Offset: 0x000041EC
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
				bool flag7 = !string.IsNullOrEmpty(this.GradeId);
				if (flag7)
				{
					YunEdu.Model.JC_GradeInfos model3 = this.bllGrade.GetModel(new Guid(this.GradeId));
					bool flag8 = model3 != null && model3.SchoolColumnPath.Equals(this.CurrentColumnPath);
					if (flag8)
					{
						writer.AddStyleAttribute(HtmlTextWriterStyle.Color, "#cfcfcf");
						writer.RenderBeginTag(HtmlTextWriterTag.Span);
						writer.Write("/" + model3.GradeName);
						writer.RenderEndTag();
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

		// Token: 0x060000B6 RID: 182 RVA: 0x000062AC File Offset: 0x000044AC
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
			writer.AddAttribute("attr-cont", "city-grade");
			writer.AddAttribute("attr-level", "7");
			writer.RenderBeginTag(HtmlTextWriterTag.A);
			writer.Write(this._tabs[6]);
			writer.RenderEndTag();
		}

		// Token: 0x060000B7 RID: 183 RVA: 0x0000672C File Offset: 0x0000492C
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
			writer.AddAttribute(HtmlTextWriterAttribute.Class, "city-select city-grade");
			writer.AddAttribute("aria-level", "7");
			writer.RenderBeginTag(HtmlTextWriterTag.Div);
			writer.RenderEndTag();
		}

		// Token: 0x060000B8 RID: 184 RVA: 0x00006A20 File Offset: 0x00004C20
		public string GetCallbackResult()
		{
			return this._result;
		}

		// Token: 0x060000B9 RID: 185 RVA: 0x00006A38 File Offset: 0x00004C38
		public void RaiseCallbackEvent(string eventArgument)
		{
			this.CheckIsHistory(false);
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
				bool flag = array2.Length == 2;
				if (flag)
				{
					bool flag2 = array2[0].ToLower().Equals("parentid");
					if (flag2)
					{
						this.GetData(array2[1]);
					}
					else
					{
						bool flag3 = array2[0].ToLower().Equals("termparentid");
						if (flag3)
						{
							bool isTermEnable = this.IsTermEnable;
							if (isTermEnable)
							{
								this.GetTerm(array2[1]);
							}
						}
						else
						{
							bool flag4 = array2[0].ToLower().Equals("gradeparentid");
							if (flag4)
							{
								this.GetGrade(array2[1]);
							}
						}
					}
				}
			}
			this.CheckIsHistory(this.IsHistory);
		}

		// Token: 0x060000BA RID: 186 RVA: 0x00006B2C File Offset: 0x00004D2C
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
							if (!(eventArgument == "term"))
							{
								if (eventArgument == "grade")
								{
									this.OnGradeSelectChanged(new EventArgs());
									flag2 = false;
								}
							}
							else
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

		// Token: 0x060000BB RID: 187 RVA: 0x00006C14 File Offset: 0x00004E14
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
			bool flag6 = !this.GradeId.Equals(text3);
			if (flag6)
			{
				this.GradeId = text3;
			}
			this._isPostProcess = false;
			return true;
		}

		// Token: 0x060000BC RID: 188 RVA: 0x00004191 File Offset: 0x00002391
		public void RaisePostDataChangedEvent()
		{
		}

		// Token: 0x060000BD RID: 189 RVA: 0x00006DDC File Offset: 0x00004FDC
		protected void GetData(string parentId)
		{
			int num = 0;
			bool flag = int.TryParse(parentId, out num);
			if (flag)
			{
				Dictionary<string, object> dictionary = new Dictionary<string, object>();
				List<AreaInfo> list = new List<AreaInfo>();
				string text = "ParentID=" + num.ToString() + " and IsSub=0";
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
						ParentId = bm_Areas.ParentID.Value
					});
				}
				dictionary.Add("id", this.ClientID);
				dictionary.Add("data", list);
				this._result = JsonConvert.SerializeObject(dictionary);
			}
		}

		// Token: 0x060000BE RID: 190 RVA: 0x00006F0C File Offset: 0x0000510C
		private void GetTerm(string columnId)
		{
			int schoolColumnId = 0;
			bool flag = int.TryParse(columnId, out schoolColumnId);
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

		// Token: 0x060000BF RID: 191 RVA: 0x000070A4 File Offset: 0x000052A4
		private void GetGrade(string parentId)
		{
			bool flag = !this.IsTermEnable;
			YunEdu.Model.JC_TermInfos jc_TermInfos;
			if (flag)
			{
				int schoolColumnId;
				bool flag2 = !int.TryParse(parentId, out schoolColumnId);
				if (flag2)
				{
					return;
				}
				jc_TermInfos = this.bllTerm.GetCurTerm(schoolColumnId);
			}
			else
			{
				string[] array = parentId.Split(new char[]
				{
					'|'
				});
				Guid id;
				bool flag3 = !Guid.TryParse(array[0], out id);
				if (flag3)
				{
					return;
				}
				jc_TermInfos = this.bllTerm.GetModel(id);
			}
			bool flag4 = jc_TermInfos != null;
			if (flag4)
			{
				Dictionary<string, object> dictionary = new Dictionary<string, object>();
				List<GradeInfo> list = new List<GradeInfo>();
				DataSet dataSet = null;
				bool flag5 = this.RoleLevel != null && this.RoleLevel.Length != 0 && !string.IsNullOrEmpty(this.UserId);
				if (flag5)
				{
					bool flag6 = this.RoleLevel.Contains(1.ToString()) || this.RoleLevel.Contains(2.ToString()) || this.RoleLevel.Contains(3.ToString()) || this.RoleLevel.Contains(4.ToString());
					if (flag6)
					{
						dataSet = this.bllGrade.GetGradeBySchoolYear(jc_TermInfos.SchoolColumnId.ToString(), jc_TermInfos.SchoolYear);
					}
					else
					{
						bool flag7 = this.RoleLevel.Contains(6.ToString());
						if (flag7)
						{
							dataSet = this.bllSubjects.GetTeachGrade(jc_TermInfos.SchoolColumnId, this.UserName, jc_TermInfos.SchoolYear);
						}
						else
						{
							bool flag8 = this.RoleLevel.Contains(8.ToString());
							if (flag8)
							{
								bool flag9 = this._ac.StudentId != Guid.Empty;
								if (flag9)
								{
									YunEdu.Model.JC_StudentInfos model = this.bllStudent.GetModel(this._ac.StudentId);
									bool flag10 = model != null;
									if (flag10)
									{
										YunEdu.Model.JC_GradeInfos model2 = this.bllGrade.GetModel(model.GradeID);
										bool flag11 = model2 != null;
										if (flag11)
										{
											list.Add(new GradeInfo
											{
												Id = model2.ID.ToString(),
												Name = model2.GradeName
											});
										}
									}
								}
							}
							else
							{
								bool flag12 = this.RoleLevel.Contains(7.ToString());
								if (flag12)
								{
									YunEdu.Model.JC_StudentInfos model3 = this.bllStudent.GetModel(new Guid(this.UserId));
									YunEdu.Model.JC_GradeInfos model4 = this.bllGrade.GetModel(model3.GradeID);
									list.Add(new GradeInfo
									{
										Id = model4.ID.ToString(),
										Name = model4.GradeName
									});
								}
							}
						}
					}
				}
				else
				{
					dataSet = this.bllGrade.GetGradeBySchoolYear(jc_TermInfos.SchoolColumnId.ToString(), jc_TermInfos.SchoolYear);
				}
				bool flag13 = dataSet != null && dataSet.Tables.Count > 0 && dataSet.Tables[0].Rows.Count > 0;
				if (flag13)
				{
					foreach (object obj in dataSet.Tables[0].Rows)
					{
						DataRow dataRow = (DataRow)obj;
						list.Add(new GradeInfo
						{
							Id = dataRow["ID"].ToString(),
							Name = dataRow["GradeName"].ToString()
						});
					}
				}
				dictionary.Add("id", this.ClientID);
				dictionary.Add("data", list);
				this._result = JsonConvert.SerializeObject(dictionary);
			}
		}

		// Token: 0x060000C0 RID: 192 RVA: 0x000074C0 File Offset: 0x000056C0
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

		// Token: 0x060000C1 RID: 193 RVA: 0x000075A0 File Offset: 0x000057A0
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

		// Token: 0x060000C2 RID: 194 RVA: 0x00007664 File Offset: 0x00005864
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

		// Token: 0x060000C3 RID: 195 RVA: 0x00007750 File Offset: 0x00005950
		private void SetCurGradeId()
		{
			bool flag = !base.DesignMode;
			if (flag)
			{
				bool flag2 = this.RoleLevel != null && this.RoleLevel.Length != 0 && !string.IsNullOrEmpty(this.UserId) && string.IsNullOrEmpty(this.GradeId);
				if (flag2)
				{
					bool flag3 = this.RoleLevel.Contains(8.ToString());
					if (flag3)
					{
						DataSet listByParentsUserID = this.bllStudent.GetListByParentsUserID(this.UserId);
						bool flag4 = listByParentsUserID != null && listByParentsUserID.Tables.Count > 0 && listByParentsUserID.Tables[0].Rows.Count > 0;
						if (flag4)
						{
							this.GradeId = listByParentsUserID.Tables[0].Rows[0]["GradeId"].ToString();
						}
					}
					else
					{
						bool flag5 = this.RoleLevel.Contains(7.ToString());
						if (flag5)
						{
							YunEdu.Model.JC_StudentInfos model = this.bllStudent.GetModel(new Guid(this.UserId));
							YunEdu.Model.JC_GradeInfos model2 = this.bllGrade.GetModel(model.GradeID);
							this.GradeId = model2.ID.ToString();
						}
					}
				}
			}
		}

		// Token: 0x060000C4 RID: 196 RVA: 0x000078A0 File Offset: 0x00005AA0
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
								this.IsHistory = true;
								this.IsCurrentTerm = model.IsCurrentTerm;
								this.IsHistory = model.SchoolYear.Equals(curTerm.SchoolYear);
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

		// Token: 0x060000C5 RID: 197 RVA: 0x000079D4 File Offset: 0x00005BD4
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

		// Token: 0x14000006 RID: 6
		// (add) Token: 0x060000C6 RID: 198 RVA: 0x00007A44 File Offset: 0x00005C44
		// (remove) Token: 0x060000C7 RID: 199 RVA: 0x00007A59 File Offset: 0x00005C59
		[Browsable(true)]
		[Category("Action")]
		[Description("城市选择改变事件")]
		public event Area_Grade.CitySelectChangedEventHandler CitySelectChanged
		{
			add
			{
				base.Events.AddHandler(Area_Grade.EventCitySelectChanged, value);
			}
			remove
			{
				base.Events.RemoveHandler(Area_Grade.EventCitySelectChanged, value);
			}
		}

		// Token: 0x14000007 RID: 7
		// (add) Token: 0x060000C8 RID: 200 RVA: 0x00007A6E File Offset: 0x00005C6E
		// (remove) Token: 0x060000C9 RID: 201 RVA: 0x00007A83 File Offset: 0x00005C83
		[Browsable(true)]
		[Category("Action")]
		[Description("县区选择改变事件")]
		public event Area_Grade.DistrictSelectChangedEventHandler DistrictSelectChanged
		{
			add
			{
				base.Events.AddHandler(Area_Grade.EventDistrictSelectChanged, value);
			}
			remove
			{
				base.Events.RemoveHandler(Area_Grade.EventDistrictSelectChanged, value);
			}
		}

		// Token: 0x14000008 RID: 8
		// (add) Token: 0x060000CA RID: 202 RVA: 0x00007A98 File Offset: 0x00005C98
		// (remove) Token: 0x060000CB RID: 203 RVA: 0x00007AAD File Offset: 0x00005CAD
		[Browsable(true)]
		[Category("Action")]
		[Description("学校选择改变事件")]
		public event Area_Grade.SchoolSelectChangedEventHandler SchoolSelectChanged
		{
			add
			{
				base.Events.AddHandler(Area_Grade.EventSchoolSelectChanged, value);
			}
			remove
			{
				base.Events.RemoveHandler(Area_Grade.EventSchoolSelectChanged, value);
			}
		}

		// Token: 0x14000009 RID: 9
		// (add) Token: 0x060000CC RID: 204 RVA: 0x00007AC2 File Offset: 0x00005CC2
		// (remove) Token: 0x060000CD RID: 205 RVA: 0x00007AD7 File Offset: 0x00005CD7
		[Browsable(true)]
		[Category("Action")]
		[Description("选择改变事件")]
		public event Area_Grade.SelectChangedEventHandler SelectChanged
		{
			add
			{
				base.Events.AddHandler(Area_Grade.EventSelectChanged, value);
			}
			remove
			{
				base.Events.RemoveHandler(Area_Grade.EventSelectChanged, value);
			}
		}

		// Token: 0x1400000A RID: 10
		// (add) Token: 0x060000CE RID: 206 RVA: 0x00007AEC File Offset: 0x00005CEC
		// (remove) Token: 0x060000CF RID: 207 RVA: 0x00007B01 File Offset: 0x00005D01
		[Browsable(true)]
		[Category("Action")]
		[Description("年级选择改变事件")]
		public event Area_Grade.TermSelectChangedEventHandler TermSelectChanged
		{
			add
			{
				base.Events.AddHandler(Area_Grade.EventTermSelectChanged, value);
			}
			remove
			{
				base.Events.RemoveHandler(Area_Grade.EventTermSelectChanged, value);
			}
		}

		// Token: 0x1400000B RID: 11
		// (add) Token: 0x060000D0 RID: 208 RVA: 0x00007B16 File Offset: 0x00005D16
		// (remove) Token: 0x060000D1 RID: 209 RVA: 0x00007B2B File Offset: 0x00005D2B
		[Browsable(true)]
		[Category("Action")]
		[Description("年级选择改变事件")]
		public event Area_Grade.GradeSelectChangedEventHandler GradeSelectChanged
		{
			add
			{
				base.Events.AddHandler(Area_Grade.EventGradeSelectChanged, value);
			}
			remove
			{
				base.Events.RemoveHandler(Area_Grade.EventGradeSelectChanged, value);
			}
		}

		// Token: 0x060000D2 RID: 210 RVA: 0x00007B40 File Offset: 0x00005D40
		protected virtual void OnCitySelectChanged(EventArgs e)
		{
			Area_Grade.CitySelectChangedEventHandler citySelectChangedEventHandler = (Area_Grade.CitySelectChangedEventHandler)base.Events[Area_Grade.EventCitySelectChanged];
			bool flag = citySelectChangedEventHandler != null;
			if (flag)
			{
				citySelectChangedEventHandler(this, e);
			}
		}

		// Token: 0x060000D3 RID: 211 RVA: 0x00007B78 File Offset: 0x00005D78
		protected virtual void OnDistrictSelectChanged(EventArgs e)
		{
			Area_Grade.DistrictSelectChangedEventHandler districtSelectChangedEventHandler = (Area_Grade.DistrictSelectChangedEventHandler)base.Events[Area_Grade.EventDistrictSelectChanged];
			bool flag = districtSelectChangedEventHandler != null;
			if (flag)
			{
				districtSelectChangedEventHandler(this, e);
			}
		}

		// Token: 0x060000D4 RID: 212 RVA: 0x00007BB0 File Offset: 0x00005DB0
		protected virtual void OnSchoolSelectChanged(EventArgs e)
		{
			Area_Grade.SchoolSelectChangedEventHandler schoolSelectChangedEventHandler = (Area_Grade.SchoolSelectChangedEventHandler)base.Events[Area_Grade.EventSchoolSelectChanged];
			bool flag = schoolSelectChangedEventHandler != null;
			if (flag)
			{
				schoolSelectChangedEventHandler(this, e);
			}
		}

		// Token: 0x060000D5 RID: 213 RVA: 0x00007BE8 File Offset: 0x00005DE8
		protected virtual void OnSelectChanged(EventArgs e)
		{
			Area_Grade.SelectChangedEventHandler selectChangedEventHandler = (Area_Grade.SelectChangedEventHandler)base.Events[Area_Grade.EventSelectChanged];
			bool flag = selectChangedEventHandler != null;
			if (flag)
			{
				selectChangedEventHandler(this, e);
			}
		}

		// Token: 0x060000D6 RID: 214 RVA: 0x00007C20 File Offset: 0x00005E20
		protected virtual void OnTermSelectChanged(EventArgs e)
		{
			Area_Grade.TermSelectChangedEventHandler termSelectChangedEventHandler = (Area_Grade.TermSelectChangedEventHandler)base.Events[Area_Grade.EventTermSelectChanged];
			bool flag = termSelectChangedEventHandler != null;
			if (flag)
			{
				termSelectChangedEventHandler(this, e);
			}
		}

		// Token: 0x060000D7 RID: 215 RVA: 0x00007C58 File Offset: 0x00005E58
		protected virtual void OnGradeSelectChanged(EventArgs e)
		{
			Area_Grade.GradeSelectChangedEventHandler gradeSelectChangedEventHandler = (Area_Grade.GradeSelectChangedEventHandler)base.Events[Area_Grade.EventGradeSelectChanged];
			bool flag = gradeSelectChangedEventHandler != null;
			if (flag)
			{
				gradeSelectChangedEventHandler(this, e);
			}
		}

		// Token: 0x04000023 RID: 35
		private YunEdu.BLL.BM_Areas bllArea = new YunEdu.BLL.BM_Areas();

		// Token: 0x04000024 RID: 36
		private YunEdu.BLL.JC_GradeInfos bllGrade = new YunEdu.BLL.JC_GradeInfos();

		// Token: 0x04000025 RID: 37
		private YunEdu.BLL.JC_Subjects bllSubjects = new YunEdu.BLL.JC_Subjects();

		// Token: 0x04000026 RID: 38
		private YunEdu.BLL.JC_FamilyInfos bllFamily = new YunEdu.BLL.JC_FamilyInfos();

		// Token: 0x04000027 RID: 39
		private YunEdu.BLL.JC_StudentInfos bllStudent = new YunEdu.BLL.JC_StudentInfos();

		// Token: 0x04000028 RID: 40
		private YunEdu.BLL.JC_TermInfos bllTerm = new YunEdu.BLL.JC_TermInfos();

		// Token: 0x04000029 RID: 41
		private AdminCommonJC _ac = new AdminCommonJC();

		// Token: 0x0400002A RID: 42
		private List<string> _tabs = new List<string>();

		// Token: 0x0400002B RID: 43
		private bool _isHasChildSchool = false;

		// Token: 0x0400002C RID: 44
		private string _result = string.Empty;

		// Token: 0x0400002D RID: 45
		private const string IsRegistedCss = "IsRegistedCss";

		// Token: 0x0400002E RID: 46
		private const string IsRegistedGradeJs = "IsRegistedGradeJs";

		// Token: 0x0400002F RID: 47
		private bool _isPostProcess = false;

		// Token: 0x04000030 RID: 48
		protected static readonly object EventCitySelectChanged = new object();

		// Token: 0x04000031 RID: 49
		protected static readonly object EventDistrictSelectChanged = new object();

		// Token: 0x04000032 RID: 50
		protected static readonly object EventSchoolSelectChanged = new object();

		// Token: 0x04000033 RID: 51
		protected static readonly object EventSelectChanged = new object();

		// Token: 0x04000034 RID: 52
		private static readonly object EventTermSelectChanged = new object();

		// Token: 0x04000035 RID: 53
		protected static readonly object EventGradeSelectChanged = new object();

		// Token: 0x02000010 RID: 16
		// (Invoke) Token: 0x06000195 RID: 405
		public delegate void CitySelectChangedEventHandler(object sender, EventArgs e);

		// Token: 0x02000011 RID: 17
		// (Invoke) Token: 0x06000199 RID: 409
		public delegate void DistrictSelectChangedEventHandler(object sender, EventArgs e);

		// Token: 0x02000012 RID: 18
		// (Invoke) Token: 0x0600019D RID: 413
		public delegate void SchoolSelectChangedEventHandler(object sender, EventArgs e);

		// Token: 0x02000013 RID: 19
		// (Invoke) Token: 0x060001A1 RID: 417
		public delegate void SelectChangedEventHandler(object sender, EventArgs e);

		// Token: 0x02000014 RID: 20
		// (Invoke) Token: 0x060001A5 RID: 421
		public delegate void TermSelectChangedEventHandler(object sender, EventArgs e);

		// Token: 0x02000015 RID: 21
		// (Invoke) Token: 0x060001A9 RID: 425
		public delegate void GradeSelectChangedEventHandler(object sender, EventArgs e);
	}
}
