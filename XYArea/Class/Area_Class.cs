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
using YunEdu.Common;
using YunEdu.Common.DEncrypt;
using YunEdu.Model;

namespace XYArea.Class
{
	// Token: 0x02000008 RID: 8
	[ToolboxData("<{0}:Area_Class runat=server></{0}:Area_Class>")]
	public class Area_Class : WebControl, IPostBackEventHandler, IPostBackDataHandler, ICallbackEventHandler
	{
		// Token: 0x060000D9 RID: 217 RVA: 0x00007CCC File Offset: 0x00005ECC
		public Area_Class()
		{
			this._tabs.Add("省份");
			this._tabs.Add("城市");
			this._tabs.Add("县区");
			this._tabs.Add("学校");
			this._tabs.Add("附属学校");
			this._tabs.Add("学期");
			this._tabs.Add("年级");
			this._tabs.Add("班级");
		}

		// Token: 0x17000043 RID: 67
		// (get) Token: 0x060000DA RID: 218 RVA: 0x00007DE8 File Offset: 0x00005FE8
		protected override HtmlTextWriterTag TagKey
		{
			get
			{
				return HtmlTextWriterTag.Div;
			}
		}

		// Token: 0x17000044 RID: 68
		// (get) Token: 0x060000DB RID: 219 RVA: 0x00007DFC File Offset: 0x00005FFC
		// (set) Token: 0x060000DC RID: 220 RVA: 0x000022BA File Offset: 0x000004BA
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

		// Token: 0x17000045 RID: 69
		// (get) Token: 0x060000DD RID: 221 RVA: 0x00007E54 File Offset: 0x00006054
		// (set) Token: 0x060000DE RID: 222 RVA: 0x0000232A File Offset: 0x0000052A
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

		// Token: 0x17000046 RID: 70
		// (get) Token: 0x060000DF RID: 223 RVA: 0x00007EAC File Offset: 0x000060AC
		// (set) Token: 0x060000E0 RID: 224 RVA: 0x0000239A File Offset: 0x0000059A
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

		// Token: 0x17000047 RID: 71
		// (get) Token: 0x060000E1 RID: 225 RVA: 0x00007F04 File Offset: 0x00006104
		// (set) Token: 0x060000E2 RID: 226 RVA: 0x00007F44 File Offset: 0x00006144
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

		// Token: 0x17000048 RID: 72
		// (get) Token: 0x060000E3 RID: 227 RVA: 0x00007F60 File Offset: 0x00006160
		// (set) Token: 0x060000E4 RID: 228 RVA: 0x00002450 File Offset: 0x00000650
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

		// Token: 0x17000049 RID: 73
		// (get) Token: 0x060000E5 RID: 229 RVA: 0x00007FA0 File Offset: 0x000061A0
		// (set) Token: 0x060000E6 RID: 230 RVA: 0x000024A8 File Offset: 0x000006A8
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

		// Token: 0x1700004A RID: 74
		// (get) Token: 0x060000E7 RID: 231 RVA: 0x00007FE0 File Offset: 0x000061E0
		// (set) Token: 0x060000E8 RID: 232 RVA: 0x000024FC File Offset: 0x000006FC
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

		// Token: 0x1700004B RID: 75
		// (get) Token: 0x060000E9 RID: 233 RVA: 0x0000801C File Offset: 0x0000621C
		// (set) Token: 0x060000EA RID: 234 RVA: 0x00002558 File Offset: 0x00000758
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

		// Token: 0x1700004C RID: 76
		// (get) Token: 0x060000EB RID: 235 RVA: 0x0000805C File Offset: 0x0000625C
		// (set) Token: 0x060000EC RID: 236 RVA: 0x000025AC File Offset: 0x000007AC
		[Browsable(true)]
		[Category("Action")]
		[DefaultValue(false)]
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

		// Token: 0x1700004D RID: 77
		// (get) Token: 0x060000ED RID: 237 RVA: 0x00008098 File Offset: 0x00006298
		// (set) Token: 0x060000EE RID: 238 RVA: 0x000080D8 File Offset: 0x000062D8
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

		// Token: 0x1700004E RID: 78
		// (get) Token: 0x060000EF RID: 239 RVA: 0x00008164 File Offset: 0x00006364
		// (set) Token: 0x060000F0 RID: 240 RVA: 0x000026D4 File Offset: 0x000008D4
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

		// Token: 0x1700004F RID: 79
		// (get) Token: 0x060000F1 RID: 241 RVA: 0x000081A4 File Offset: 0x000063A4
		// (set) Token: 0x060000F2 RID: 242 RVA: 0x0000272C File Offset: 0x0000092C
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

		// Token: 0x17000050 RID: 80
		// (get) Token: 0x060000F3 RID: 243 RVA: 0x000081E4 File Offset: 0x000063E4
		// (set) Token: 0x060000F4 RID: 244 RVA: 0x00002784 File Offset: 0x00000984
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

		// Token: 0x17000051 RID: 81
		// (get) Token: 0x060000F5 RID: 245 RVA: 0x00008224 File Offset: 0x00006424
		// (set) Token: 0x060000F6 RID: 246 RVA: 0x000027DC File Offset: 0x000009DC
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

		// Token: 0x17000052 RID: 82
		// (get) Token: 0x060000F7 RID: 247 RVA: 0x00008264 File Offset: 0x00006464
		// (set) Token: 0x060000F8 RID: 248 RVA: 0x00002834 File Offset: 0x00000A34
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

		// Token: 0x17000053 RID: 83
		// (get) Token: 0x060000F9 RID: 249 RVA: 0x000082A4 File Offset: 0x000064A4
		// (set) Token: 0x060000FA RID: 250 RVA: 0x0000288C File Offset: 0x00000A8C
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

		// Token: 0x17000054 RID: 84
		// (get) Token: 0x060000FB RID: 251 RVA: 0x000082E4 File Offset: 0x000064E4
		// (set) Token: 0x060000FC RID: 252 RVA: 0x00008324 File Offset: 0x00006524
		[Browsable(true)]
		[Category("Action")]
		[DefaultValue("")]
		[Description("脚本回调方法，班级选择改变时调用的方法名")]
		public string ClassChangeFun
		{
			get
			{
				return (this.ViewState["ClassChangeFun"] == null) ? string.Empty : ((string)this.ViewState["ClassChangeFun"]);
			}
			set
			{
				this.ViewState["ClassChangeFun"] = value;
			}
		}

		// Token: 0x17000055 RID: 85
		// (get) Token: 0x060000FD RID: 253 RVA: 0x0000833C File Offset: 0x0000653C
		// (set) Token: 0x060000FE RID: 254 RVA: 0x000028E4 File Offset: 0x00000AE4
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

		// Token: 0x17000056 RID: 86
		// (get) Token: 0x060000FF RID: 255 RVA: 0x0000837C File Offset: 0x0000657C
		// (set) Token: 0x06000100 RID: 256 RVA: 0x000083BC File Offset: 0x000065BC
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

		// Token: 0x17000057 RID: 87
		// (get) Token: 0x06000101 RID: 257 RVA: 0x000083DC File Offset: 0x000065DC
		// (set) Token: 0x06000102 RID: 258 RVA: 0x00002938 File Offset: 0x00000B38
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

		// Token: 0x17000058 RID: 88
		// (get) Token: 0x06000103 RID: 259 RVA: 0x00008418 File Offset: 0x00006618
		// (set) Token: 0x06000104 RID: 260 RVA: 0x00002990 File Offset: 0x00000B90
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

		// Token: 0x17000059 RID: 89
		// (get) Token: 0x06000105 RID: 261 RVA: 0x00008454 File Offset: 0x00006654
		// (set) Token: 0x06000106 RID: 262 RVA: 0x00002A4C File Offset: 0x00000C4C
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

		// Token: 0x1700005A RID: 90
		// (get) Token: 0x06000107 RID: 263 RVA: 0x00008494 File Offset: 0x00006694
		// (set) Token: 0x06000108 RID: 264 RVA: 0x00005528 File Offset: 0x00003728
		[Browsable(false)]
		[Category("Data")]
		[Description("选中年级Id")]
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

		// Token: 0x1700005B RID: 91
		// (get) Token: 0x06000109 RID: 265 RVA: 0x000084D4 File Offset: 0x000066D4
		// (set) Token: 0x0600010A RID: 266 RVA: 0x00008514 File Offset: 0x00006714
		[Browsable(false)]
		[Category("Data")]
		[Description("选中班级Id")]
		public string ClassId
		{
			get
			{
				return (this.ViewState["ClassId"] == null) ? string.Empty : ((string)this.ViewState["ClassId"]);
			}
			set
			{
				this.ViewState["ClassId"] = value;
			}
		}

		// Token: 0x1700005C RID: 92
		// (get) Token: 0x0600010B RID: 267 RVA: 0x0000852C File Offset: 0x0000672C
		// (set) Token: 0x0600010C RID: 268 RVA: 0x00002AA4 File Offset: 0x00000CA4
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

		// Token: 0x1700005D RID: 93
		// (get) Token: 0x0600010D RID: 269 RVA: 0x0000856C File Offset: 0x0000676C
		// (set) Token: 0x0600010E RID: 270 RVA: 0x00002AFC File Offset: 0x00000CFC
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

		// Token: 0x1700005E RID: 94
		// (get) Token: 0x0600010F RID: 271 RVA: 0x000085AC File Offset: 0x000067AC
		// (set) Token: 0x06000110 RID: 272 RVA: 0x00002B55 File Offset: 0x00000D55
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

		// Token: 0x06000111 RID: 273 RVA: 0x000085F0 File Offset: 0x000067F0
		protected override void OnLoad(EventArgs e)
		{
			base.OnLoad(e);
			this.Page.RegisterRequiresPostBack(this);
			this.Page.ClientScript.GetPostBackEventReference(new PostBackOptions(this));
			bool visible = this.Visible;
			if (visible)
			{
				bool flag = HttpContext.Current.Items["IsRegistedClassJs"] == null;
				if (flag)
				{
					this.Page.ClientScript.RegisterClientScriptInclude("Area_Class", this.Page.ClientScript.GetWebResourceUrl(base.GetType(), "XYArea.js.Area_Class.js"));
					HttpContext.Current.Items["IsRegistedClassJs"] = true;
				}
			}
		}

		// Token: 0x06000112 RID: 274 RVA: 0x000086A0 File Offset: 0x000068A0
		protected override void OnPreRender(EventArgs e)
		{
			base.OnPreRender(e);
			bool visible = this.Visible;
			if (visible)
			{
				this.CheckIsHistory(false);
				this.SetCurGradeId();
				this.SetCurClassId();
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
				Area_Class.CitySelectChangedEventHandler citySelectChangedEventHandler = (Area_Class.CitySelectChangedEventHandler)base.Events[Area_Class.EventCitySelectChanged];
				Area_Class.DistrictSelectChangedEventHandler districtSelectChangedEventHandler = (Area_Class.DistrictSelectChangedEventHandler)base.Events[Area_Class.EventDistrictSelectChanged];
				Area_Class.SchoolSelectChangedEventHandler schoolSelectChangedEventHandler = (Area_Class.SchoolSelectChangedEventHandler)base.Events[Area_Class.EventSchoolSelectChanged];
				Area_Class.SelectChangedEventHandler selectChangedEventHandler = (Area_Class.SelectChangedEventHandler)base.Events[Area_Class.EventSelectChanged];
				Area_Class.TermSelectChangedEventHandler termSelectChangedEventHandler = (Area_Class.TermSelectChangedEventHandler)base.Events[Area_Class.EventTermSelectChanged];
				Area_Class.GradeSelectChangedEventHandler gradeSelectChangedEventHandler = (Area_Class.GradeSelectChangedEventHandler)base.Events[Area_Class.EventGradeSelectChanged];
				Area_Class.ClassSelectChangedEventHandler classSelectChangedEventHandler = (Area_Class.ClassSelectChangedEventHandler)base.Events[Area_Class.EventClassSelectChanged];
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
				stringBuilder2.AppendFormat("curClassId:'{0}',", this.ClassId);
				stringBuilder2.AppendFormat("cityHandler:{0},", (citySelectChangedEventHandler != null).ToString().ToLower());
				stringBuilder2.AppendFormat("districtHandler:{0},", (districtSelectChangedEventHandler != null).ToString().ToLower());
				stringBuilder2.AppendFormat("schoolHandler:{0},", (schoolSelectChangedEventHandler != null).ToString().ToLower());
				stringBuilder2.AppendFormat("selectChangeHandler:{0},", (selectChangedEventHandler != null).ToString().ToLower());
				stringBuilder2.AppendFormat("gradeHandler:{0},", (gradeSelectChangedEventHandler != null).ToString().ToLower());
				stringBuilder2.AppendFormat("classHandler:{0},", (classSelectChangedEventHandler != null).ToString().ToLower());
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
				stringBuilder2.AppendFormat("onGradeChanged:{0},", (!string.IsNullOrEmpty(this.GradeChangeFun)) ? this.GradeChangeFun : "null");
				stringBuilder2.AppendFormat("onClassChanged:{0}", (!string.IsNullOrEmpty(this.ClassChangeFun)) ? this.ClassChangeFun : "null");
				stringBuilder2.Append("}");
				stringBuilder.AppendLine("$(function () {");
				stringBuilder.AppendFormat("$.fn.Class.init('" + this.ClientID + "',{{{0}}});", stringBuilder2.ToString());
				stringBuilder.AppendLine("});");
				string key = this.ClientID + "_init";
				string script = string.Format("<script>{0}</script>", stringBuilder.ToString());
				this.Page.ClientScript.RegisterClientScriptBlock(base.GetType(), key, script);
				this.CheckIsHistory(this.IsHistory);
			}
		}

		// Token: 0x06000113 RID: 275 RVA: 0x00008C6C File Offset: 0x00006E6C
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

		// Token: 0x06000114 RID: 276 RVA: 0x00008D04 File Offset: 0x00006F04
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

		// Token: 0x06000115 RID: 277 RVA: 0x00008D3C File Offset: 0x00006F3C
		private void RenderHtmls(HtmlTextWriter writer)
		{
			string webResourceUrl = this.Page.ClientScript.GetWebResourceUrl(base.GetType(), "XYArea.image.up_down.png");
			writer.AddAttribute("default", this.DefaultColumnPath);
			writer.AddAttribute(HtmlTextWriterAttribute.Class, "addr-select addr-select-class");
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
			writer.AddAttribute(HtmlTextWriterAttribute.Type, "hidden");
			writer.AddAttribute(HtmlTextWriterAttribute.Value, this.ClassId);
			writer.AddAttribute(HtmlTextWriterAttribute.Id, this.ClientID + "_Classhid");
			writer.AddAttribute(HtmlTextWriterAttribute.Name, this.UniqueID + "_Classhid");
			writer.RenderBeginTag(HtmlTextWriterTag.Input);
			writer.RenderEndTag();
			writer.RenderEndTag();
		}

		// Token: 0x06000116 RID: 278 RVA: 0x000090AC File Offset: 0x000072AC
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
				bool flag9 = !string.IsNullOrEmpty(this.ClassId);
				if (flag9)
				{
					YunEdu.Model.JC_ClassInfos model4 = this.bllClass.GetModel(new Guid(this.ClassId));
					bool flag10 = model4 != null && model4.SchoolColumnPath.Equals(this.CurrentColumnPath);
					if (flag10)
					{
						writer.AddStyleAttribute(HtmlTextWriterStyle.Color, "#cfcfcf");
						writer.RenderBeginTag(HtmlTextWriterTag.Span);
						writer.Write("/" + model4.ClassName);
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

		// Token: 0x06000117 RID: 279 RVA: 0x000093F0 File Offset: 0x000075F0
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
			writer.AddAttribute("attr-cont", "city-class");
			writer.AddAttribute("attr-level", "8");
			writer.RenderBeginTag(HtmlTextWriterTag.A);
			writer.Write(this._tabs[7]);
			writer.RenderEndTag();
		}

		// Token: 0x06000118 RID: 280 RVA: 0x000098B4 File Offset: 0x00007AB4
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
			writer.AddAttribute(HtmlTextWriterAttribute.Class, "city-select city-class");
			writer.AddAttribute("aria-level", "8");
			writer.RenderBeginTag(HtmlTextWriterTag.Div);
			writer.RenderEndTag();
		}

		// Token: 0x06000119 RID: 281 RVA: 0x00009BD4 File Offset: 0x00007DD4
		public string GetCallbackResult()
		{
			return this._result;
		}

		// Token: 0x0600011A RID: 282 RVA: 0x00009BEC File Offset: 0x00007DEC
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
							else
							{
								bool flag5 = array2[0].ToLower().Equals("classparentid");
								if (flag5)
								{
									this.GetClass(array2[1]);
								}
							}
						}
					}
				}
			}
			this.CheckIsHistory(this.IsHistory);
		}

		// Token: 0x0600011B RID: 283 RVA: 0x00009D04 File Offset: 0x00007F04
		public void RaisePostBackEvent(string eventArgument)
		{
			bool flag = !string.IsNullOrEmpty(eventArgument);
			if (flag)
			{
				bool flag2 = true;
				uint num = <PrivateImplementationDetails>.ComputeStringHash(eventArgument);
				if (num <= 2731417303U)
				{
					if (num != 230981954U)
					{
						if (num != 2672925897U)
						{
							if (num != 2731417303U)
							{
								goto IL_16E;
							}
							if (!(eventArgument == "term"))
							{
								goto IL_16E;
							}
							bool isTermEnable = this.IsTermEnable;
							if (isTermEnable)
							{
								this.OnTermSelectChanged(new EventArgs());
							}
							flag2 = false;
							goto IL_170;
						}
						else if (!(eventArgument == "school"))
						{
							goto IL_16E;
						}
					}
					else
					{
						if (!(eventArgument == "city"))
						{
							goto IL_16E;
						}
						this.OnCitySelectChanged(new EventArgs());
						goto IL_170;
					}
				}
				else if (num <= 3158732340U)
				{
					if (num != 2872970239U)
					{
						if (num != 3158732340U)
						{
							goto IL_16E;
						}
						if (!(eventArgument == "grade"))
						{
							goto IL_16E;
						}
						this.OnGradeSelectChanged(new EventArgs());
						flag2 = false;
						goto IL_170;
					}
					else
					{
						if (!(eventArgument == "class"))
						{
							goto IL_16E;
						}
						this.OnClassSelectChanged(new EventArgs());
						flag2 = false;
						goto IL_170;
					}
				}
				else if (num != 3209079471U)
				{
					if (num != 3238582721U)
					{
						goto IL_16E;
					}
					if (!(eventArgument == "childschool"))
					{
						goto IL_16E;
					}
				}
				else
				{
					if (!(eventArgument == "district"))
					{
						goto IL_16E;
					}
					this.OnDistrictSelectChanged(new EventArgs());
					goto IL_170;
				}
				this.OnSchoolSelectChanged(new EventArgs());
				IL_16E:
				IL_170:
				bool flag3 = flag2;
				if (flag3)
				{
					this.OnSelectChanged(new EventArgs());
				}
			}
		}

		// Token: 0x0600011C RID: 284 RVA: 0x00009E98 File Offset: 0x00008098
		public virtual bool LoadPostData(string postDataKey, NameValueCollection postCollection)
		{
			this._isPostProcess = true;
			string text = postCollection[postDataKey + "_Areahid"];
			string text2 = postCollection[postDataKey + "_Termhid"];
			string selectedSchoolYear = postCollection[postDataKey + "_SchoolYearhid"];
			string text3 = postCollection[postDataKey + "_Gradehid"];
			string text4 = postCollection[postDataKey + "_Classhid"];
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
			bool flag7 = !this.ClassId.Equals(text4);
			if (flag7)
			{
				this.ClassId = text4;
			}
			this._isPostProcess = false;
			return true;
		}

		// Token: 0x0600011D RID: 285 RVA: 0x00004191 File Offset: 0x00002391
		public void RaisePostDataChangedEvent()
		{
		}

		// Token: 0x0600011E RID: 286 RVA: 0x0000A094 File Offset: 0x00008294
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

		// Token: 0x0600011F RID: 287 RVA: 0x0000A1C4 File Offset: 0x000083C4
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

		// Token: 0x06000120 RID: 288 RVA: 0x0000A5E0 File Offset: 0x000087E0
		private void GetClass(string gradeId)
		{
			try
			{
				YunEdu.Model.JC_GradeInfos model = this.bllGrade.GetModel(new Guid(gradeId));
				int value = model.SchoolColumnId.Value;
				Dictionary<string, object> dictionary = new Dictionary<string, object>();
				List<ClassInfo> list = new List<ClassInfo>();
				DataSet dataSet = null;
				bool flag = this.RoleLevel != null && this.RoleLevel.Length != 0 && !string.IsNullOrEmpty(this.UserId);
				if (flag)
				{
					bool flag2 = this.RoleLevel.Contains(1.ToString()) || this.RoleLevel.Contains(2.ToString()) || this.RoleLevel.Contains(3.ToString()) || this.RoleLevel.Contains(4.ToString());
					if (flag2)
					{
						dataSet = this.bllClass.GetList("GradeId='" + DataSecurity.FilteSQLStr(gradeId) + "'", "*", "OrderId");
					}
					else
					{
						bool flag3 = this.RoleLevel.Contains(6.ToString());
						if (flag3)
						{
							dataSet = this.bllSubjects.GetTeachClass(value, this.UserName, gradeId);
						}
						else
						{
							bool flag4 = this.RoleLevel.Contains(8.ToString());
							if (flag4)
							{
								bool flag5 = this._ac.StudentId != Guid.Empty;
								if (flag5)
								{
									YunEdu.Model.JC_StudentInfos model2 = this.bllStudent.GetModel(this._ac.StudentId);
									bool flag6 = model2 != null;
									if (flag6)
									{
										YunEdu.Model.JC_ClassInfos model3 = this.bllClass.GetModel(model2.ClassID);
										bool flag7 = model3 != null;
										if (flag7)
										{
											list.Add(new ClassInfo
											{
												Id = model3.ID.ToString(),
												Name = model3.ClassName
											});
										}
									}
								}
							}
							else
							{
								bool flag8 = this.RoleLevel.Contains(7.ToString());
								if (flag8)
								{
									YunEdu.Model.JC_StudentInfos model4 = this.bllStudent.GetModel(new Guid(this.UserId));
									YunEdu.Model.JC_ClassInfos model5 = this.bllClass.GetModel(model4.ClassID);
									list.Add(new ClassInfo
									{
										Id = model5.ID.ToString(),
										Name = model5.ClassName
									});
								}
							}
						}
					}
				}
				else
				{
					dataSet = this.bllClass.GetList("GradeId='" + DataSecurity.FilteSQLStr(gradeId) + "'", "*", "OrderId");
				}
				bool flag9 = dataSet != null && dataSet.Tables.Count > 0 && dataSet.Tables[0].Rows.Count > 0;
				if (flag9)
				{
					foreach (object obj in dataSet.Tables[0].Rows)
					{
						DataRow dataRow = (DataRow)obj;
						list.Add(new ClassInfo
						{
							Id = dataRow["ID"].ToString(),
							Name = dataRow["ClassName"].ToString()
						});
					}
				}
				dictionary.Add("id", this.ClientID);
				dictionary.Add("data", list);
				this._result = JsonConvert.SerializeObject(dictionary);
			}
			catch (Exception)
			{
			}
		}

		// Token: 0x06000121 RID: 289 RVA: 0x0000A9CC File Offset: 0x00008BCC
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

		// Token: 0x06000122 RID: 290 RVA: 0x0000AB64 File Offset: 0x00008D64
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

		// Token: 0x06000123 RID: 291 RVA: 0x0000AC44 File Offset: 0x00008E44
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

		// Token: 0x06000124 RID: 292 RVA: 0x0000AD08 File Offset: 0x00008F08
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

		// Token: 0x06000125 RID: 293 RVA: 0x0000ADF4 File Offset: 0x00008FF4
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

		// Token: 0x06000126 RID: 294 RVA: 0x0000AF28 File Offset: 0x00009128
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

		// Token: 0x06000127 RID: 295 RVA: 0x0000B078 File Offset: 0x00009278
		private void SetCurClassId()
		{
			bool flag = !base.DesignMode;
			if (flag)
			{
				bool flag2 = this.RoleLevel != null && this.RoleLevel.Length != 0 && !string.IsNullOrEmpty(this.UserId) && string.IsNullOrEmpty(this.GradeId) && string.IsNullOrEmpty(this.ClassId);
				if (flag2)
				{
					try
					{
						bool flag3 = this.RoleLevel.Contains(8.ToString());
						if (flag3)
						{
							DataSet listByParentsUserID = this.bllStudent.GetListByParentsUserID(this.UserId);
							bool flag4 = listByParentsUserID != null && listByParentsUserID.Tables.Count > 0 && listByParentsUserID.Tables[0].Rows.Count > 0;
							if (flag4)
							{
								this.ClassId = listByParentsUserID.Tables[0].Rows[0]["ClassId"].ToString();
							}
						}
						else
						{
							bool flag5 = this.RoleLevel.Contains(7.ToString());
							if (flag5)
							{
								YunEdu.Model.JC_StudentInfos model = this.bllStudent.GetModel(new Guid(this.UserId));
								YunEdu.Model.JC_ClassInfos model2 = this.bllClass.GetModel(model.ClassID);
								this.ClassId = model2.ID.ToString();
							}
						}
					}
					catch (Exception)
					{
					}
				}
			}
		}

		// Token: 0x06000128 RID: 296 RVA: 0x0000B1F0 File Offset: 0x000093F0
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

		// Token: 0x1400000C RID: 12
		// (add) Token: 0x06000129 RID: 297 RVA: 0x0000B260 File Offset: 0x00009460
		// (remove) Token: 0x0600012A RID: 298 RVA: 0x0000B275 File Offset: 0x00009475
		[Browsable(true)]
		[Category("Action")]
		[Description("城市选择改变事件")]
		public event Area_Class.CitySelectChangedEventHandler CitySelectChanged
		{
			add
			{
				base.Events.AddHandler(Area_Class.EventCitySelectChanged, value);
			}
			remove
			{
				base.Events.RemoveHandler(Area_Class.EventCitySelectChanged, value);
			}
		}

		// Token: 0x1400000D RID: 13
		// (add) Token: 0x0600012B RID: 299 RVA: 0x0000B28A File Offset: 0x0000948A
		// (remove) Token: 0x0600012C RID: 300 RVA: 0x0000B29F File Offset: 0x0000949F
		[Browsable(true)]
		[Category("Action")]
		[Description("县区选择改变事件")]
		public event Area_Class.DistrictSelectChangedEventHandler DistrictSelectChanged
		{
			add
			{
				base.Events.AddHandler(Area_Class.EventDistrictSelectChanged, value);
			}
			remove
			{
				base.Events.RemoveHandler(Area_Class.EventDistrictSelectChanged, value);
			}
		}

		// Token: 0x1400000E RID: 14
		// (add) Token: 0x0600012D RID: 301 RVA: 0x0000B2B4 File Offset: 0x000094B4
		// (remove) Token: 0x0600012E RID: 302 RVA: 0x0000B2C9 File Offset: 0x000094C9
		[Browsable(true)]
		[Category("Action")]
		[Description("学校选择改变事件")]
		public event Area_Class.SchoolSelectChangedEventHandler SchoolSelectChanged
		{
			add
			{
				base.Events.AddHandler(Area_Class.EventSchoolSelectChanged, value);
			}
			remove
			{
				base.Events.RemoveHandler(Area_Class.EventSchoolSelectChanged, value);
			}
		}

		// Token: 0x1400000F RID: 15
		// (add) Token: 0x0600012F RID: 303 RVA: 0x0000B2DE File Offset: 0x000094DE
		// (remove) Token: 0x06000130 RID: 304 RVA: 0x0000B2F3 File Offset: 0x000094F3
		[Browsable(true)]
		[Category("Action")]
		[Description("选择改变事件")]
		public event Area_Class.SelectChangedEventHandler SelectChanged
		{
			add
			{
				base.Events.AddHandler(Area_Class.EventSelectChanged, value);
			}
			remove
			{
				base.Events.RemoveHandler(Area_Class.EventSelectChanged, value);
			}
		}

		// Token: 0x14000010 RID: 16
		// (add) Token: 0x06000131 RID: 305 RVA: 0x0000B308 File Offset: 0x00009508
		// (remove) Token: 0x06000132 RID: 306 RVA: 0x0000B31D File Offset: 0x0000951D
		[Browsable(true)]
		[Category("Action")]
		[Description("年级选择改变事件")]
		public event Area_Class.TermSelectChangedEventHandler TermSelectChanged
		{
			add
			{
				base.Events.AddHandler(Area_Class.EventTermSelectChanged, value);
			}
			remove
			{
				base.Events.RemoveHandler(Area_Class.EventTermSelectChanged, value);
			}
		}

		// Token: 0x14000011 RID: 17
		// (add) Token: 0x06000133 RID: 307 RVA: 0x0000B332 File Offset: 0x00009532
		// (remove) Token: 0x06000134 RID: 308 RVA: 0x0000B347 File Offset: 0x00009547
		[Browsable(true)]
		[Category("Action")]
		[Description("年级选择改变事件")]
		public event Area_Class.GradeSelectChangedEventHandler GradeSelectChanged
		{
			add
			{
				base.Events.AddHandler(Area_Class.EventGradeSelectChanged, value);
			}
			remove
			{
				base.Events.RemoveHandler(Area_Class.EventGradeSelectChanged, value);
			}
		}

		// Token: 0x14000012 RID: 18
		// (add) Token: 0x06000135 RID: 309 RVA: 0x0000B35C File Offset: 0x0000955C
		// (remove) Token: 0x06000136 RID: 310 RVA: 0x0000B371 File Offset: 0x00009571
		[Browsable(true)]
		[Category("Action")]
		[Description("班级选择改变事件")]
		public event Area_Class.ClassSelectChangedEventHandler ClassSelectChanged
		{
			add
			{
				base.Events.AddHandler(Area_Class.EventClassSelectChanged, value);
			}
			remove
			{
				base.Events.RemoveHandler(Area_Class.EventClassSelectChanged, value);
			}
		}

		// Token: 0x06000137 RID: 311 RVA: 0x0000B388 File Offset: 0x00009588
		protected virtual void OnCitySelectChanged(EventArgs e)
		{
			Area_Class.CitySelectChangedEventHandler citySelectChangedEventHandler = (Area_Class.CitySelectChangedEventHandler)base.Events[Area_Class.EventCitySelectChanged];
			bool flag = citySelectChangedEventHandler != null;
			if (flag)
			{
				citySelectChangedEventHandler(this, e);
			}
		}

		// Token: 0x06000138 RID: 312 RVA: 0x0000B3C0 File Offset: 0x000095C0
		protected virtual void OnDistrictSelectChanged(EventArgs e)
		{
			Area_Class.DistrictSelectChangedEventHandler districtSelectChangedEventHandler = (Area_Class.DistrictSelectChangedEventHandler)base.Events[Area_Class.EventDistrictSelectChanged];
			bool flag = districtSelectChangedEventHandler != null;
			if (flag)
			{
				districtSelectChangedEventHandler(this, e);
			}
		}

		// Token: 0x06000139 RID: 313 RVA: 0x0000B3F8 File Offset: 0x000095F8
		protected virtual void OnSchoolSelectChanged(EventArgs e)
		{
			Area_Class.SchoolSelectChangedEventHandler schoolSelectChangedEventHandler = (Area_Class.SchoolSelectChangedEventHandler)base.Events[Area_Class.EventSchoolSelectChanged];
			bool flag = schoolSelectChangedEventHandler != null;
			if (flag)
			{
				schoolSelectChangedEventHandler(this, e);
			}
		}

		// Token: 0x0600013A RID: 314 RVA: 0x0000B430 File Offset: 0x00009630
		protected virtual void OnSelectChanged(EventArgs e)
		{
			Area_Class.SelectChangedEventHandler selectChangedEventHandler = (Area_Class.SelectChangedEventHandler)base.Events[Area_Class.EventSelectChanged];
			bool flag = selectChangedEventHandler != null;
			if (flag)
			{
				selectChangedEventHandler(this, e);
			}
		}

		// Token: 0x0600013B RID: 315 RVA: 0x0000B468 File Offset: 0x00009668
		protected virtual void OnTermSelectChanged(EventArgs e)
		{
			Area_Class.TermSelectChangedEventHandler termSelectChangedEventHandler = (Area_Class.TermSelectChangedEventHandler)base.Events[Area_Class.EventTermSelectChanged];
			bool flag = termSelectChangedEventHandler != null;
			if (flag)
			{
				termSelectChangedEventHandler(this, e);
			}
		}

		// Token: 0x0600013C RID: 316 RVA: 0x0000B4A0 File Offset: 0x000096A0
		protected virtual void OnGradeSelectChanged(EventArgs e)
		{
			Area_Class.GradeSelectChangedEventHandler gradeSelectChangedEventHandler = (Area_Class.GradeSelectChangedEventHandler)base.Events[Area_Class.EventGradeSelectChanged];
			bool flag = gradeSelectChangedEventHandler != null;
			if (flag)
			{
				gradeSelectChangedEventHandler(this, e);
			}
		}

		// Token: 0x0600013D RID: 317 RVA: 0x0000B4D8 File Offset: 0x000096D8
		protected virtual void OnClassSelectChanged(EventArgs e)
		{
			Area_Class.ClassSelectChangedEventHandler classSelectChangedEventHandler = (Area_Class.ClassSelectChangedEventHandler)base.Events[Area_Class.EventClassSelectChanged];
			bool flag = classSelectChangedEventHandler != null;
			if (flag)
			{
				classSelectChangedEventHandler(this, e);
			}
		}

		// Token: 0x04000036 RID: 54
		private YunEdu.BLL.BM_Areas bllArea = new YunEdu.BLL.BM_Areas();

		// Token: 0x04000037 RID: 55
		private YunEdu.BLL.JC_GradeInfos bllGrade = new YunEdu.BLL.JC_GradeInfos();

		// Token: 0x04000038 RID: 56
		private YunEdu.BLL.JC_ClassInfos bllClass = new YunEdu.BLL.JC_ClassInfos();

		// Token: 0x04000039 RID: 57
		private YunEdu.BLL.JC_Subjects bllSubjects = new YunEdu.BLL.JC_Subjects();

		// Token: 0x0400003A RID: 58
		private YunEdu.BLL.JC_FamilyInfos bllFamily = new YunEdu.BLL.JC_FamilyInfos();

		// Token: 0x0400003B RID: 59
		private YunEdu.BLL.JC_StudentInfos bllStudent = new YunEdu.BLL.JC_StudentInfos();

		// Token: 0x0400003C RID: 60
		private YunEdu.BLL.JC_TermInfos bllTerm = new YunEdu.BLL.JC_TermInfos();

		// Token: 0x0400003D RID: 61
		private AdminCommonJC _ac = new AdminCommonJC();

		// Token: 0x0400003E RID: 62
		private List<string> _tabs = new List<string>();

		// Token: 0x0400003F RID: 63
		private bool _isHasChildSchool = false;

		// Token: 0x04000040 RID: 64
		private string _result = string.Empty;

		// Token: 0x04000041 RID: 65
		private const string IsRegistedCss = "IsRegistedCss";

		// Token: 0x04000042 RID: 66
		private const string IsRegistedClassJs = "IsRegistedClassJs";

		// Token: 0x04000043 RID: 67
		private bool _isPostProcess = false;

		// Token: 0x04000044 RID: 68
		private static readonly object EventCitySelectChanged = new object();

		// Token: 0x04000045 RID: 69
		private static readonly object EventDistrictSelectChanged = new object();

		// Token: 0x04000046 RID: 70
		private static readonly object EventSchoolSelectChanged = new object();

		// Token: 0x04000047 RID: 71
		private static readonly object EventSelectChanged = new object();

		// Token: 0x04000048 RID: 72
		private static readonly object EventTermSelectChanged = new object();

		// Token: 0x04000049 RID: 73
		protected static readonly object EventGradeSelectChanged = new object();

		// Token: 0x0400004A RID: 74
		protected static readonly object EventClassSelectChanged = new object();

		// Token: 0x02000016 RID: 22
		// (Invoke) Token: 0x060001AD RID: 429
		public delegate void CitySelectChangedEventHandler(object sender, EventArgs e);

		// Token: 0x02000017 RID: 23
		// (Invoke) Token: 0x060001B1 RID: 433
		public delegate void DistrictSelectChangedEventHandler(object sender, EventArgs e);

		// Token: 0x02000018 RID: 24
		// (Invoke) Token: 0x060001B5 RID: 437
		public delegate void SchoolSelectChangedEventHandler(object sender, EventArgs e);

		// Token: 0x02000019 RID: 25
		// (Invoke) Token: 0x060001B9 RID: 441
		public delegate void SelectChangedEventHandler(object sender, EventArgs e);

		// Token: 0x0200001A RID: 26
		// (Invoke) Token: 0x060001BD RID: 445
		public delegate void TermSelectChangedEventHandler(object sender, EventArgs e);

		// Token: 0x0200001B RID: 27
		// (Invoke) Token: 0x060001C1 RID: 449
		public delegate void GradeSelectChangedEventHandler(object sender, EventArgs e);

		// Token: 0x0200001C RID: 28
		// (Invoke) Token: 0x060001C5 RID: 453
		public delegate void ClassSelectChangedEventHandler(object sender, EventArgs e);
	}
}
