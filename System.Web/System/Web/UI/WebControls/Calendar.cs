using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing;
using System.Globalization;
using System.Text;
using System.Web.Util;

namespace System.Web.UI.WebControls
{
	// Token: 0x0200038C RID: 908
	[ControlValueProperty("SelectedDate", typeof(DateTime), "1/1/0001")]
	[DataBindingHandler("System.Web.UI.Design.WebControls.CalendarDataBindingHandler, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
	[DefaultEvent("SelectionChanged")]
	[DefaultProperty("SelectedDate")]
	[Designer("System.Web.UI.Design.WebControls.CalendarDesigner, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
	[SupportsEventValidation]
	public class Calendar : WebControl, IPostBackEventHandler
	{
		// Token: 0x06002A3F RID: 10815 RVA: 0x00088B72 File Offset: 0x00086D72
		public Calendar() : base(HtmlTextWriterTag.Table)
		{
		}

		// Token: 0x17000BC0 RID: 3008
		// (get) Token: 0x06002A40 RID: 10816 RVA: 0x00088B7C File Offset: 0x00086D7C
		// (set) Token: 0x06002A41 RID: 10817 RVA: 0x00085445 File Offset: 0x00083645
		[Localizable(true)]
		[DefaultValue("")]
		[WebCategory("Accessibility")]
		[WebSysDescription("Calendar_Caption")]
		public virtual string Caption
		{
			get
			{
				string text = (string)this.ViewState["Caption"];
				if (text == null)
				{
					return string.Empty;
				}
				return text;
			}
			set
			{
				this.ViewState["Caption"] = value;
			}
		}

		// Token: 0x17000BC1 RID: 3009
		// (get) Token: 0x06002A42 RID: 10818 RVA: 0x00088BAC File Offset: 0x00086DAC
		// (set) Token: 0x06002A43 RID: 10819 RVA: 0x00085481 File Offset: 0x00083681
		[DefaultValue(TableCaptionAlign.NotSet)]
		[WebCategory("Accessibility")]
		[WebSysDescription("WebControl_CaptionAlign")]
		public virtual TableCaptionAlign CaptionAlign
		{
			get
			{
				object obj = this.ViewState["CaptionAlign"];
				if (obj == null)
				{
					return TableCaptionAlign.NotSet;
				}
				return (TableCaptionAlign)obj;
			}
			set
			{
				if (value < TableCaptionAlign.NotSet || value > TableCaptionAlign.Right)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this.ViewState["CaptionAlign"] = value;
			}
		}

		// Token: 0x17000BC2 RID: 3010
		// (get) Token: 0x06002A44 RID: 10820 RVA: 0x00088BD8 File Offset: 0x00086DD8
		// (set) Token: 0x06002A45 RID: 10821 RVA: 0x00088C01 File Offset: 0x00086E01
		[WebCategory("Layout")]
		[DefaultValue(2)]
		[WebSysDescription("Calendar_CellPadding")]
		public int CellPadding
		{
			get
			{
				object obj = this.ViewState["CellPadding"];
				if (obj != null)
				{
					return (int)obj;
				}
				return 2;
			}
			set
			{
				if (value < -1)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this.ViewState["CellPadding"] = value;
			}
		}

		// Token: 0x17000BC3 RID: 3011
		// (get) Token: 0x06002A46 RID: 10822 RVA: 0x00088C28 File Offset: 0x00086E28
		// (set) Token: 0x06002A47 RID: 10823 RVA: 0x00088C51 File Offset: 0x00086E51
		[WebCategory("Layout")]
		[DefaultValue(0)]
		[WebSysDescription("Calendar_CellSpacing")]
		public int CellSpacing
		{
			get
			{
				object obj = this.ViewState["CellSpacing"];
				if (obj != null)
				{
					return (int)obj;
				}
				return 0;
			}
			set
			{
				if (value < -1)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this.ViewState["CellSpacing"] = value;
			}
		}

		// Token: 0x17000BC4 RID: 3012
		// (get) Token: 0x06002A48 RID: 10824 RVA: 0x00088C78 File Offset: 0x00086E78
		[WebCategory("Styles")]
		[WebSysDescription("Calendar_DayHeaderStyle")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[NotifyParentProperty(true)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		public TableItemStyle DayHeaderStyle
		{
			get
			{
				if (this.dayHeaderStyle == null)
				{
					this.dayHeaderStyle = new TableItemStyle();
					if (base.IsTrackingViewState)
					{
						((IStateManager)this.dayHeaderStyle).TrackViewState();
					}
				}
				return this.dayHeaderStyle;
			}
		}

		// Token: 0x17000BC5 RID: 3013
		// (get) Token: 0x06002A49 RID: 10825 RVA: 0x00088CA8 File Offset: 0x00086EA8
		// (set) Token: 0x06002A4A RID: 10826 RVA: 0x00088CD1 File Offset: 0x00086ED1
		[WebCategory("Appearance")]
		[DefaultValue(DayNameFormat.Short)]
		[WebSysDescription("Calendar_DayNameFormat")]
		public DayNameFormat DayNameFormat
		{
			get
			{
				object obj = this.ViewState["DayNameFormat"];
				if (obj != null)
				{
					return (DayNameFormat)obj;
				}
				return DayNameFormat.Short;
			}
			set
			{
				if (value < DayNameFormat.Full || value > DayNameFormat.Shortest)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this.ViewState["DayNameFormat"] = value;
			}
		}

		// Token: 0x17000BC6 RID: 3014
		// (get) Token: 0x06002A4B RID: 10827 RVA: 0x00088CFC File Offset: 0x00086EFC
		[WebCategory("Styles")]
		[DefaultValue(null)]
		[WebSysDescription("Calendar_DayStyle")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[NotifyParentProperty(true)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		public TableItemStyle DayStyle
		{
			get
			{
				if (this.dayStyle == null)
				{
					this.dayStyle = new TableItemStyle();
					if (base.IsTrackingViewState)
					{
						((IStateManager)this.dayStyle).TrackViewState();
					}
				}
				return this.dayStyle;
			}
		}

		// Token: 0x17000BC7 RID: 3015
		// (get) Token: 0x06002A4C RID: 10828 RVA: 0x00088D2C File Offset: 0x00086F2C
		// (set) Token: 0x06002A4D RID: 10829 RVA: 0x00088D55 File Offset: 0x00086F55
		[WebCategory("Appearance")]
		[DefaultValue(FirstDayOfWeek.Default)]
		[WebSysDescription("Calendar_FirstDayOfWeek")]
		public FirstDayOfWeek FirstDayOfWeek
		{
			get
			{
				object obj = this.ViewState["FirstDayOfWeek"];
				if (obj != null)
				{
					return (FirstDayOfWeek)obj;
				}
				return FirstDayOfWeek.Default;
			}
			set
			{
				if (value < FirstDayOfWeek.Sunday || value > FirstDayOfWeek.Default)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this.ViewState["FirstDayOfWeek"] = value;
			}
		}

		// Token: 0x17000BC8 RID: 3016
		// (get) Token: 0x06002A4E RID: 10830 RVA: 0x00088D80 File Offset: 0x00086F80
		// (set) Token: 0x06002A4F RID: 10831 RVA: 0x00088DAD File Offset: 0x00086FAD
		[Localizable(true)]
		[WebCategory("Appearance")]
		[DefaultValue("&gt;")]
		[WebSysDescription("Calendar_NextMonthText")]
		public string NextMonthText
		{
			get
			{
				object obj = this.ViewState["NextMonthText"];
				if (obj != null)
				{
					return (string)obj;
				}
				return "&gt;";
			}
			set
			{
				this.ViewState["NextMonthText"] = value;
			}
		}

		// Token: 0x17000BC9 RID: 3017
		// (get) Token: 0x06002A50 RID: 10832 RVA: 0x00088DC0 File Offset: 0x00086FC0
		// (set) Token: 0x06002A51 RID: 10833 RVA: 0x00088DE9 File Offset: 0x00086FE9
		[WebCategory("Appearance")]
		[DefaultValue(NextPrevFormat.CustomText)]
		[WebSysDescription("Calendar_NextPrevFormat")]
		public NextPrevFormat NextPrevFormat
		{
			get
			{
				object obj = this.ViewState["NextPrevFormat"];
				if (obj != null)
				{
					return (NextPrevFormat)obj;
				}
				return NextPrevFormat.CustomText;
			}
			set
			{
				if (value < NextPrevFormat.CustomText || value > NextPrevFormat.FullMonth)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this.ViewState["NextPrevFormat"] = value;
			}
		}

		// Token: 0x17000BCA RID: 3018
		// (get) Token: 0x06002A52 RID: 10834 RVA: 0x00088E14 File Offset: 0x00087014
		[WebCategory("Styles")]
		[WebSysDescription("Calendar_NextPrevStyle")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[NotifyParentProperty(true)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		public TableItemStyle NextPrevStyle
		{
			get
			{
				if (this.nextPrevStyle == null)
				{
					this.nextPrevStyle = new TableItemStyle();
					if (base.IsTrackingViewState)
					{
						((IStateManager)this.nextPrevStyle).TrackViewState();
					}
				}
				return this.nextPrevStyle;
			}
		}

		// Token: 0x17000BCB RID: 3019
		// (get) Token: 0x06002A53 RID: 10835 RVA: 0x00088E42 File Offset: 0x00087042
		[WebCategory("Styles")]
		[DefaultValue(null)]
		[WebSysDescription("Calendar_OtherMonthDayStyle")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[NotifyParentProperty(true)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		public TableItemStyle OtherMonthDayStyle
		{
			get
			{
				if (this.otherMonthDayStyle == null)
				{
					this.otherMonthDayStyle = new TableItemStyle();
					if (base.IsTrackingViewState)
					{
						((IStateManager)this.otherMonthDayStyle).TrackViewState();
					}
				}
				return this.otherMonthDayStyle;
			}
		}

		// Token: 0x17000BCC RID: 3020
		// (get) Token: 0x06002A54 RID: 10836 RVA: 0x00088E70 File Offset: 0x00087070
		// (set) Token: 0x06002A55 RID: 10837 RVA: 0x00088E9D File Offset: 0x0008709D
		[Localizable(true)]
		[WebCategory("Appearance")]
		[DefaultValue("&lt;")]
		[WebSysDescription("Calendar_PrevMonthText")]
		public string PrevMonthText
		{
			get
			{
				object obj = this.ViewState["PrevMonthText"];
				if (obj != null)
				{
					return (string)obj;
				}
				return "&lt;";
			}
			set
			{
				this.ViewState["PrevMonthText"] = value;
			}
		}

		// Token: 0x17000BCD RID: 3021
		// (get) Token: 0x06002A56 RID: 10838 RVA: 0x000851EC File Offset: 0x000833EC
		public override bool SupportsDisabledAttribute
		{
			get
			{
				return this.RenderingCompatibility < VersionUtil.Framework40;
			}
		}

		// Token: 0x17000BCE RID: 3022
		// (get) Token: 0x06002A57 RID: 10839 RVA: 0x00088EB0 File Offset: 0x000870B0
		// (set) Token: 0x06002A58 RID: 10840 RVA: 0x00088ED1 File Offset: 0x000870D1
		[Bindable(true, BindingDirection.TwoWay)]
		[DefaultValue(typeof(DateTime), "1/1/0001")]
		[WebSysDescription("Calendar_SelectedDate")]
		public DateTime SelectedDate
		{
			get
			{
				if (this.SelectedDates.Count == 0)
				{
					return DateTime.MinValue;
				}
				return this.SelectedDates[0];
			}
			set
			{
				if (value == DateTime.MinValue)
				{
					this.SelectedDates.Clear();
					return;
				}
				this.SelectedDates.SelectRange(value, value);
			}
		}

		// Token: 0x17000BCF RID: 3023
		// (get) Token: 0x06002A59 RID: 10841 RVA: 0x00088EF9 File Offset: 0x000870F9
		[Browsable(false)]
		[WebSysDescription("Calendar_SelectedDates")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public SelectedDatesCollection SelectedDates
		{
			get
			{
				if (this.selectedDates == null)
				{
					if (this.dateList == null)
					{
						this.dateList = new ArrayList();
					}
					this.selectedDates = new SelectedDatesCollection(this.dateList);
				}
				return this.selectedDates;
			}
		}

		// Token: 0x17000BD0 RID: 3024
		// (get) Token: 0x06002A5A RID: 10842 RVA: 0x00088F2D File Offset: 0x0008712D
		[WebCategory("Styles")]
		[DefaultValue(null)]
		[WebSysDescription("Calendar_SelectedDayStyle")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[NotifyParentProperty(true)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		public TableItemStyle SelectedDayStyle
		{
			get
			{
				if (this.selectedDayStyle == null)
				{
					this.selectedDayStyle = new TableItemStyle();
					if (base.IsTrackingViewState)
					{
						((IStateManager)this.selectedDayStyle).TrackViewState();
					}
				}
				return this.selectedDayStyle;
			}
		}

		// Token: 0x17000BD1 RID: 3025
		// (get) Token: 0x06002A5B RID: 10843 RVA: 0x00088F5C File Offset: 0x0008715C
		// (set) Token: 0x06002A5C RID: 10844 RVA: 0x00088F85 File Offset: 0x00087185
		[WebCategory("Behavior")]
		[DefaultValue(CalendarSelectionMode.Day)]
		[WebSysDescription("Calendar_SelectionMode")]
		public CalendarSelectionMode SelectionMode
		{
			get
			{
				object obj = this.ViewState["SelectionMode"];
				if (obj != null)
				{
					return (CalendarSelectionMode)obj;
				}
				return CalendarSelectionMode.Day;
			}
			set
			{
				if (value < CalendarSelectionMode.None || value > CalendarSelectionMode.DayWeekMonth)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this.ViewState["SelectionMode"] = value;
			}
		}

		// Token: 0x17000BD2 RID: 3026
		// (get) Token: 0x06002A5D RID: 10845 RVA: 0x00088FB0 File Offset: 0x000871B0
		// (set) Token: 0x06002A5E RID: 10846 RVA: 0x00088FDD File Offset: 0x000871DD
		[Localizable(true)]
		[WebCategory("Appearance")]
		[DefaultValue("&gt;&gt;")]
		[WebSysDescription("Calendar_SelectMonthText")]
		public string SelectMonthText
		{
			get
			{
				object obj = this.ViewState["SelectMonthText"];
				if (obj != null)
				{
					return (string)obj;
				}
				return "&gt;&gt;";
			}
			set
			{
				this.ViewState["SelectMonthText"] = value;
			}
		}

		// Token: 0x17000BD3 RID: 3027
		// (get) Token: 0x06002A5F RID: 10847 RVA: 0x00088FF0 File Offset: 0x000871F0
		[WebCategory("Styles")]
		[WebSysDescription("Calendar_SelectorStyle")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[NotifyParentProperty(true)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		public TableItemStyle SelectorStyle
		{
			get
			{
				if (this.selectorStyle == null)
				{
					this.selectorStyle = new TableItemStyle();
					if (base.IsTrackingViewState)
					{
						((IStateManager)this.selectorStyle).TrackViewState();
					}
				}
				return this.selectorStyle;
			}
		}

		// Token: 0x17000BD4 RID: 3028
		// (get) Token: 0x06002A60 RID: 10848 RVA: 0x00089020 File Offset: 0x00087220
		// (set) Token: 0x06002A61 RID: 10849 RVA: 0x0008904D File Offset: 0x0008724D
		[Localizable(true)]
		[WebCategory("Appearance")]
		[DefaultValue("&gt;")]
		[WebSysDescription("Calendar_SelectWeekText")]
		public string SelectWeekText
		{
			get
			{
				object obj = this.ViewState["SelectWeekText"];
				if (obj != null)
				{
					return (string)obj;
				}
				return "&gt;";
			}
			set
			{
				this.ViewState["SelectWeekText"] = value;
			}
		}

		// Token: 0x17000BD5 RID: 3029
		// (get) Token: 0x06002A62 RID: 10850 RVA: 0x00089060 File Offset: 0x00087260
		// (set) Token: 0x06002A63 RID: 10851 RVA: 0x00089089 File Offset: 0x00087289
		[WebCategory("Appearance")]
		[DefaultValue(true)]
		[WebSysDescription("Calendar_ShowDayHeader")]
		public bool ShowDayHeader
		{
			get
			{
				object obj = this.ViewState["ShowDayHeader"];
				return obj == null || (bool)obj;
			}
			set
			{
				this.ViewState["ShowDayHeader"] = value;
			}
		}

		// Token: 0x17000BD6 RID: 3030
		// (get) Token: 0x06002A64 RID: 10852 RVA: 0x000890A4 File Offset: 0x000872A4
		// (set) Token: 0x06002A65 RID: 10853 RVA: 0x000890CD File Offset: 0x000872CD
		[WebCategory("Appearance")]
		[DefaultValue(false)]
		[WebSysDescription("Calendar_ShowGridLines")]
		public bool ShowGridLines
		{
			get
			{
				object obj = this.ViewState["ShowGridLines"];
				return obj != null && (bool)obj;
			}
			set
			{
				this.ViewState["ShowGridLines"] = value;
			}
		}

		// Token: 0x17000BD7 RID: 3031
		// (get) Token: 0x06002A66 RID: 10854 RVA: 0x000890E8 File Offset: 0x000872E8
		// (set) Token: 0x06002A67 RID: 10855 RVA: 0x00089111 File Offset: 0x00087311
		[WebCategory("Appearance")]
		[DefaultValue(true)]
		[WebSysDescription("Calendar_ShowNextPrevMonth")]
		public bool ShowNextPrevMonth
		{
			get
			{
				object obj = this.ViewState["ShowNextPrevMonth"];
				return obj == null || (bool)obj;
			}
			set
			{
				this.ViewState["ShowNextPrevMonth"] = value;
			}
		}

		// Token: 0x17000BD8 RID: 3032
		// (get) Token: 0x06002A68 RID: 10856 RVA: 0x0008912C File Offset: 0x0008732C
		// (set) Token: 0x06002A69 RID: 10857 RVA: 0x00089155 File Offset: 0x00087355
		[WebCategory("Appearance")]
		[DefaultValue(true)]
		[WebSysDescription("Calendar_ShowTitle")]
		public bool ShowTitle
		{
			get
			{
				object obj = this.ViewState["ShowTitle"];
				return obj == null || (bool)obj;
			}
			set
			{
				this.ViewState["ShowTitle"] = value;
			}
		}

		// Token: 0x17000BD9 RID: 3033
		// (get) Token: 0x06002A6A RID: 10858 RVA: 0x00089170 File Offset: 0x00087370
		// (set) Token: 0x06002A6B RID: 10859 RVA: 0x00089199 File Offset: 0x00087399
		[WebCategory("Appearance")]
		[DefaultValue(TitleFormat.MonthYear)]
		[WebSysDescription("Calendar_TitleFormat")]
		public TitleFormat TitleFormat
		{
			get
			{
				object obj = this.ViewState["TitleFormat"];
				if (obj != null)
				{
					return (TitleFormat)obj;
				}
				return TitleFormat.MonthYear;
			}
			set
			{
				if (value < TitleFormat.Month || value > TitleFormat.MonthYear)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this.ViewState["TitleFormat"] = value;
			}
		}

		// Token: 0x17000BDA RID: 3034
		// (get) Token: 0x06002A6C RID: 10860 RVA: 0x000891C4 File Offset: 0x000873C4
		[WebCategory("Styles")]
		[WebSysDescription("Calendar_TitleStyle")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[NotifyParentProperty(true)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		public TableItemStyle TitleStyle
		{
			get
			{
				if (this.titleStyle == null)
				{
					this.titleStyle = new TableItemStyle();
					if (base.IsTrackingViewState)
					{
						((IStateManager)this.titleStyle).TrackViewState();
					}
				}
				return this.titleStyle;
			}
		}

		// Token: 0x17000BDB RID: 3035
		// (get) Token: 0x06002A6D RID: 10861 RVA: 0x000891F2 File Offset: 0x000873F2
		[WebCategory("Styles")]
		[DefaultValue(null)]
		[WebSysDescription("Calendar_TodayDayStyle")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[NotifyParentProperty(true)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		public TableItemStyle TodayDayStyle
		{
			get
			{
				if (this.todayDayStyle == null)
				{
					this.todayDayStyle = new TableItemStyle();
					if (base.IsTrackingViewState)
					{
						((IStateManager)this.todayDayStyle).TrackViewState();
					}
				}
				return this.todayDayStyle;
			}
		}

		// Token: 0x17000BDC RID: 3036
		// (get) Token: 0x06002A6E RID: 10862 RVA: 0x00089220 File Offset: 0x00087420
		// (set) Token: 0x06002A6F RID: 10863 RVA: 0x0008924D File Offset: 0x0008744D
		[Browsable(false)]
		[WebSysDescription("Calendar_TodaysDate")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public DateTime TodaysDate
		{
			get
			{
				object obj = this.ViewState["TodaysDate"];
				if (obj != null)
				{
					return (DateTime)obj;
				}
				return DateTime.Today;
			}
			set
			{
				this.ViewState["TodaysDate"] = value.Date;
			}
		}

		// Token: 0x17000BDD RID: 3037
		// (get) Token: 0x06002A70 RID: 10864 RVA: 0x0008926C File Offset: 0x0008746C
		// (set) Token: 0x06002A71 RID: 10865 RVA: 0x0008576D File Offset: 0x0008396D
		[DefaultValue(true)]
		[WebCategory("Accessibility")]
		[WebSysDescription("Table_UseAccessibleHeader")]
		public virtual bool UseAccessibleHeader
		{
			get
			{
				object obj = this.ViewState["UseAccessibleHeader"];
				return obj == null || (bool)obj;
			}
			set
			{
				this.ViewState["UseAccessibleHeader"] = value;
			}
		}

		// Token: 0x17000BDE RID: 3038
		// (get) Token: 0x06002A72 RID: 10866 RVA: 0x00089298 File Offset: 0x00087498
		// (set) Token: 0x06002A73 RID: 10867 RVA: 0x000892C5 File Offset: 0x000874C5
		[Bindable(true)]
		[DefaultValue(typeof(DateTime), "1/1/0001")]
		[WebSysDescription("Calendar_VisibleDate")]
		public DateTime VisibleDate
		{
			get
			{
				object obj = this.ViewState["VisibleDate"];
				if (obj != null)
				{
					return (DateTime)obj;
				}
				return DateTime.MinValue;
			}
			set
			{
				this.ViewState["VisibleDate"] = value.Date;
			}
		}

		// Token: 0x17000BDF RID: 3039
		// (get) Token: 0x06002A74 RID: 10868 RVA: 0x000892E3 File Offset: 0x000874E3
		[WebCategory("Styles")]
		[WebSysDescription("Calendar_WeekendDayStyle")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[NotifyParentProperty(true)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		public TableItemStyle WeekendDayStyle
		{
			get
			{
				if (this.weekendDayStyle == null)
				{
					this.weekendDayStyle = new TableItemStyle();
					if (base.IsTrackingViewState)
					{
						((IStateManager)this.weekendDayStyle).TrackViewState();
					}
				}
				return this.weekendDayStyle;
			}
		}

		// Token: 0x14000050 RID: 80
		// (add) Token: 0x06002A75 RID: 10869 RVA: 0x00089311 File Offset: 0x00087511
		// (remove) Token: 0x06002A76 RID: 10870 RVA: 0x00089324 File Offset: 0x00087524
		[WebCategory("Action")]
		[WebSysDescription("Calendar_OnDayRender")]
		public event DayRenderEventHandler DayRender
		{
			add
			{
				base.Events.AddHandler(Calendar.EventDayRender, value);
			}
			remove
			{
				base.Events.RemoveHandler(Calendar.EventDayRender, value);
			}
		}

		// Token: 0x14000051 RID: 81
		// (add) Token: 0x06002A77 RID: 10871 RVA: 0x00089337 File Offset: 0x00087537
		// (remove) Token: 0x06002A78 RID: 10872 RVA: 0x0008934A File Offset: 0x0008754A
		[WebCategory("Action")]
		[WebSysDescription("Calendar_OnSelectionChanged")]
		public event EventHandler SelectionChanged
		{
			add
			{
				base.Events.AddHandler(Calendar.EventSelectionChanged, value);
			}
			remove
			{
				base.Events.RemoveHandler(Calendar.EventSelectionChanged, value);
			}
		}

		// Token: 0x14000052 RID: 82
		// (add) Token: 0x06002A79 RID: 10873 RVA: 0x0008935D File Offset: 0x0008755D
		// (remove) Token: 0x06002A7A RID: 10874 RVA: 0x00089370 File Offset: 0x00087570
		[WebCategory("Action")]
		[WebSysDescription("Calendar_OnVisibleMonthChanged")]
		public event MonthChangedEventHandler VisibleMonthChanged
		{
			add
			{
				base.Events.AddHandler(Calendar.EventVisibleMonthChanged, value);
			}
			remove
			{
				base.Events.RemoveHandler(Calendar.EventVisibleMonthChanged, value);
			}
		}

		// Token: 0x06002A7B RID: 10875 RVA: 0x00089384 File Offset: 0x00087584
		private void ApplyTitleStyle(TableCell titleCell, Table titleTable, TableItemStyle titleStyle)
		{
			if (titleStyle.BackColor != Color.Empty)
			{
				titleCell.BackColor = titleStyle.BackColor;
			}
			if (titleStyle.BorderColor != Color.Empty)
			{
				titleCell.BorderColor = titleStyle.BorderColor;
			}
			if (titleStyle.BorderWidth != Unit.Empty)
			{
				titleCell.BorderWidth = titleStyle.BorderWidth;
			}
			if (titleStyle.BorderStyle != BorderStyle.NotSet)
			{
				titleCell.BorderStyle = titleStyle.BorderStyle;
			}
			if (titleStyle.Height != Unit.Empty)
			{
				titleCell.Height = titleStyle.Height;
			}
			if (titleStyle.VerticalAlign != VerticalAlign.NotSet)
			{
				titleCell.VerticalAlign = titleStyle.VerticalAlign;
			}
			if (titleStyle.CssClass.Length > 0)
			{
				titleTable.CssClass = titleStyle.CssClass;
			}
			else if (this.CssClass.Length > 0)
			{
				titleTable.CssClass = this.CssClass;
			}
			if (titleStyle.ForeColor != Color.Empty)
			{
				titleTable.ForeColor = titleStyle.ForeColor;
			}
			else if (this.ForeColor != Color.Empty)
			{
				titleTable.ForeColor = this.ForeColor;
			}
			titleTable.Font.CopyFrom(titleStyle.Font);
			titleTable.Font.MergeWith(this.Font);
		}

		// Token: 0x06002A7C RID: 10876 RVA: 0x000894C7 File Offset: 0x000876C7
		protected override ControlCollection CreateControlCollection()
		{
			return new InternalControlCollection(this);
		}

		// Token: 0x06002A7D RID: 10877 RVA: 0x000894D0 File Offset: 0x000876D0
		private DateTime EffectiveVisibleDate()
		{
			DateTime dateTime = this.VisibleDate;
			if (dateTime.Equals(DateTime.MinValue))
			{
				dateTime = this.TodaysDate;
			}
			if (this.IsMinSupportedYearMonth(dateTime))
			{
				return this.minSupportedDate;
			}
			return this.threadCalendar.AddDays(dateTime, -(this.threadCalendar.GetDayOfMonth(dateTime) - 1));
		}

		// Token: 0x06002A7E RID: 10878 RVA: 0x00089524 File Offset: 0x00087724
		private DateTime FirstCalendarDay(DateTime visibleDate)
		{
			if (this.IsMinSupportedYearMonth(visibleDate))
			{
				return visibleDate;
			}
			int num = this.threadCalendar.GetDayOfWeek(visibleDate) - (DayOfWeek)this.NumericFirstDayOfWeek();
			if (num <= 0)
			{
				num += 7;
			}
			return this.threadCalendar.AddDays(visibleDate, -num);
		}

		// Token: 0x06002A7F RID: 10879 RVA: 0x00089568 File Offset: 0x00087768
		private string GetCalendarButtonText(string eventArgument, string buttonText, string title, bool showLink, Color foreColor)
		{
			if (showLink)
			{
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append("<a href=\"");
				stringBuilder.Append(this.Page.ClientScript.GetPostBackClientHyperlink(this, eventArgument, true));
				stringBuilder.Append("\" style=\"color:");
				stringBuilder.Append(foreColor.IsEmpty ? this.defaultButtonColorText : ColorTranslator.ToHtml(foreColor));
				if (!string.IsNullOrEmpty(title))
				{
					stringBuilder.Append("\" title=\"");
					stringBuilder.Append(title);
				}
				stringBuilder.Append("\">");
				stringBuilder.Append(buttonText);
				stringBuilder.Append("</a>");
				return stringBuilder.ToString();
			}
			return buttonText;
		}

		// Token: 0x06002A80 RID: 10880 RVA: 0x00089618 File Offset: 0x00087818
		private int GetDefinedStyleMask()
		{
			int num = 8;
			if (this.dayStyle != null && !this.dayStyle.IsEmpty)
			{
				num |= 16;
			}
			if (this.todayDayStyle != null && !this.todayDayStyle.IsEmpty)
			{
				num |= 4;
			}
			if (this.otherMonthDayStyle != null && !this.otherMonthDayStyle.IsEmpty)
			{
				num |= 2;
			}
			if (this.weekendDayStyle != null && !this.weekendDayStyle.IsEmpty)
			{
				num |= 1;
			}
			return num;
		}

		// Token: 0x06002A81 RID: 10881 RVA: 0x0008968D File Offset: 0x0008788D
		private string GetMonthName(int m, bool bFull)
		{
			if (bFull)
			{
				return DateTimeFormatInfo.CurrentInfo.GetMonthName(m);
			}
			return DateTimeFormatInfo.CurrentInfo.GetAbbreviatedMonthName(m);
		}

		// Token: 0x06002A82 RID: 10882 RVA: 0x000896A9 File Offset: 0x000878A9
		protected bool HasWeekSelectors(CalendarSelectionMode selectionMode)
		{
			return selectionMode == CalendarSelectionMode.DayWeek || selectionMode == CalendarSelectionMode.DayWeekMonth;
		}

		// Token: 0x06002A83 RID: 10883 RVA: 0x000896B8 File Offset: 0x000878B8
		private bool IsTheSameYearMonth(DateTime date1, DateTime date2)
		{
			return this.threadCalendar.GetEra(date1) == this.threadCalendar.GetEra(date2) && this.threadCalendar.GetYear(date1) == this.threadCalendar.GetYear(date2) && this.threadCalendar.GetMonth(date1) == this.threadCalendar.GetMonth(date2);
		}

		// Token: 0x06002A84 RID: 10884 RVA: 0x00089715 File Offset: 0x00087915
		private bool IsMinSupportedYearMonth(DateTime date)
		{
			return this.IsTheSameYearMonth(this.minSupportedDate, date);
		}

		// Token: 0x06002A85 RID: 10885 RVA: 0x00089724 File Offset: 0x00087924
		private bool IsMaxSupportedYearMonth(DateTime date)
		{
			return this.IsTheSameYearMonth(this.maxSupportedDate, date);
		}

		// Token: 0x06002A86 RID: 10886 RVA: 0x00089734 File Offset: 0x00087934
		protected override void LoadViewState(object savedState)
		{
			if (savedState != null)
			{
				object[] array = (object[])savedState;
				if (array[0] != null)
				{
					base.LoadViewState(array[0]);
				}
				if (array[1] != null)
				{
					((IStateManager)this.TitleStyle).LoadViewState(array[1]);
				}
				if (array[2] != null)
				{
					((IStateManager)this.NextPrevStyle).LoadViewState(array[2]);
				}
				if (array[3] != null)
				{
					((IStateManager)this.DayStyle).LoadViewState(array[3]);
				}
				if (array[4] != null)
				{
					((IStateManager)this.DayHeaderStyle).LoadViewState(array[4]);
				}
				if (array[5] != null)
				{
					((IStateManager)this.TodayDayStyle).LoadViewState(array[5]);
				}
				if (array[6] != null)
				{
					((IStateManager)this.WeekendDayStyle).LoadViewState(array[6]);
				}
				if (array[7] != null)
				{
					((IStateManager)this.OtherMonthDayStyle).LoadViewState(array[7]);
				}
				if (array[8] != null)
				{
					((IStateManager)this.SelectedDayStyle).LoadViewState(array[8]);
				}
				if (array[9] != null)
				{
					((IStateManager)this.SelectorStyle).LoadViewState(array[9]);
				}
				ArrayList arrayList = (ArrayList)this.ViewState["SD"];
				if (arrayList != null)
				{
					this.dateList = arrayList;
					this.selectedDates = null;
				}
			}
		}

		// Token: 0x06002A87 RID: 10887 RVA: 0x00089830 File Offset: 0x00087A30
		protected override void TrackViewState()
		{
			base.TrackViewState();
			if (this.titleStyle != null)
			{
				((IStateManager)this.titleStyle).TrackViewState();
			}
			if (this.nextPrevStyle != null)
			{
				((IStateManager)this.nextPrevStyle).TrackViewState();
			}
			if (this.dayStyle != null)
			{
				((IStateManager)this.dayStyle).TrackViewState();
			}
			if (this.dayHeaderStyle != null)
			{
				((IStateManager)this.dayHeaderStyle).TrackViewState();
			}
			if (this.todayDayStyle != null)
			{
				((IStateManager)this.todayDayStyle).TrackViewState();
			}
			if (this.weekendDayStyle != null)
			{
				((IStateManager)this.weekendDayStyle).TrackViewState();
			}
			if (this.otherMonthDayStyle != null)
			{
				((IStateManager)this.otherMonthDayStyle).TrackViewState();
			}
			if (this.selectedDayStyle != null)
			{
				((IStateManager)this.selectedDayStyle).TrackViewState();
			}
			if (this.selectorStyle != null)
			{
				((IStateManager)this.selectorStyle).TrackViewState();
			}
		}

		// Token: 0x06002A88 RID: 10888 RVA: 0x000898EE File Offset: 0x00087AEE
		private int NumericFirstDayOfWeek()
		{
			if (this.FirstDayOfWeek != FirstDayOfWeek.Default)
			{
				return (int)this.FirstDayOfWeek;
			}
			return (int)DateTimeFormatInfo.CurrentInfo.FirstDayOfWeek;
		}

		// Token: 0x06002A89 RID: 10889 RVA: 0x0008990C File Offset: 0x00087B0C
		protected virtual void OnDayRender(TableCell cell, CalendarDay day)
		{
			DayRenderEventHandler dayRenderEventHandler = (DayRenderEventHandler)base.Events[Calendar.EventDayRender];
			if (dayRenderEventHandler != null)
			{
				int days = day.Date.Subtract(Calendar.baseDate).Days;
				string selectUrl = null;
				Page page = this.Page;
				if (page != null)
				{
					string argument = days.ToString(CultureInfo.InvariantCulture);
					selectUrl = this.Page.ClientScript.GetPostBackClientHyperlink(this, argument, true);
				}
				dayRenderEventHandler(this, new DayRenderEventArgs(cell, day, selectUrl));
			}
		}

		// Token: 0x06002A8A RID: 10890 RVA: 0x00089990 File Offset: 0x00087B90
		protected virtual void OnSelectionChanged()
		{
			EventHandler eventHandler = (EventHandler)base.Events[Calendar.EventSelectionChanged];
			if (eventHandler != null)
			{
				eventHandler(this, EventArgs.Empty);
			}
		}

		// Token: 0x06002A8B RID: 10891 RVA: 0x000899C4 File Offset: 0x00087BC4
		protected virtual void OnVisibleMonthChanged(DateTime newDate, DateTime previousDate)
		{
			MonthChangedEventHandler monthChangedEventHandler = (MonthChangedEventHandler)base.Events[Calendar.EventVisibleMonthChanged];
			if (monthChangedEventHandler != null)
			{
				monthChangedEventHandler(this, new MonthChangedEventArgs(newDate, previousDate));
			}
		}

		// Token: 0x06002A8C RID: 10892 RVA: 0x000899F8 File Offset: 0x00087BF8
		protected virtual void RaisePostBackEvent(string eventArgument)
		{
			base.ValidateEvent(this.UniqueID, eventArgument);
			if (base.AdapterInternal != null)
			{
				IPostBackEventHandler postBackEventHandler = base.AdapterInternal as IPostBackEventHandler;
				if (postBackEventHandler != null)
				{
					postBackEventHandler.RaisePostBackEvent(eventArgument);
					return;
				}
			}
			else
			{
				if (string.Compare(eventArgument, 0, "V", 0, "V".Length, StringComparison.Ordinal) == 0)
				{
					DateTime previousDate = this.VisibleDate;
					if (previousDate.Equals(DateTime.MinValue))
					{
						previousDate = this.TodaysDate;
					}
					int num = int.Parse(eventArgument.Substring("V".Length), CultureInfo.InvariantCulture);
					this.VisibleDate = Calendar.baseDate.AddDays((double)num);
					if (this.VisibleDate == DateTime.MinValue)
					{
						this.VisibleDate = DateTimeFormatInfo.CurrentInfo.Calendar.AddDays(this.VisibleDate, 1);
					}
					this.OnVisibleMonthChanged(this.VisibleDate, previousDate);
					return;
				}
				if (string.Compare(eventArgument, 0, "R", 0, "R".Length, StringComparison.Ordinal) == 0)
				{
					int num2 = int.Parse(eventArgument.Substring("R".Length), CultureInfo.InvariantCulture);
					int num3 = num2 / 100;
					int num4 = num2 % 100;
					if (num4 < 1)
					{
						num4 = 100 + num4;
						num3--;
					}
					DateTime dateFrom = Calendar.baseDate.AddDays((double)num3);
					this.SelectRange(dateFrom, dateFrom.AddDays((double)(num4 - 1)));
					return;
				}
				int num5 = int.Parse(eventArgument, CultureInfo.InvariantCulture);
				DateTime dateTime = Calendar.baseDate.AddDays((double)num5);
				this.SelectRange(dateTime, dateTime);
			}
		}

		// Token: 0x06002A8D RID: 10893 RVA: 0x00089B73 File Offset: 0x00087D73
		void IPostBackEventHandler.RaisePostBackEvent(string eventArgument)
		{
			this.RaisePostBackEvent(eventArgument);
		}

		// Token: 0x06002A8E RID: 10894 RVA: 0x00089B7C File Offset: 0x00087D7C
		protected internal override void OnPreRender(EventArgs e)
		{
			base.OnPreRender(e);
			if (this.Page != null)
			{
				this.Page.RegisterPostBackScript();
			}
		}

		// Token: 0x06002A8F RID: 10895 RVA: 0x00089B98 File Offset: 0x00087D98
		protected internal override void Render(HtmlTextWriter writer)
		{
			this.threadCalendar = DateTimeFormatInfo.CurrentInfo.Calendar;
			this.minSupportedDate = this.threadCalendar.MinSupportedDateTime;
			this.maxSupportedDate = this.threadCalendar.MaxSupportedDateTime;
			DateTime visibleDate = this.EffectiveVisibleDate();
			DateTime firstDay = this.FirstCalendarDay(visibleDate);
			CalendarSelectionMode selectionMode = this.SelectionMode;
			if (this.Page != null)
			{
				this.Page.VerifyRenderingInServerForm(this);
			}
			Page page = this.Page;
			bool buttonsActive = page != null && !base.DesignMode && base.IsEnabled;
			this.defaultForeColor = this.ForeColor;
			if (this.defaultForeColor == Color.Empty)
			{
				this.defaultForeColor = Calendar.DefaultForeColor;
			}
			this.defaultButtonColorText = ColorTranslator.ToHtml(this.defaultForeColor);
			Table table = new Table();
			if (this.ID != null)
			{
				table.ID = this.ClientID;
			}
			table.CopyBaseAttributes(this);
			if (base.ControlStyleCreated)
			{
				table.ApplyStyle(base.ControlStyle);
			}
			table.Width = this.Width;
			table.Height = this.Height;
			table.CellPadding = this.CellPadding;
			table.CellSpacing = this.CellSpacing;
			if (!base.ControlStyleCreated || !base.ControlStyle.IsSet(32) || this.BorderWidth.Equals(Unit.Empty))
			{
				table.BorderWidth = Unit.Pixel(1);
			}
			if (this.ShowGridLines)
			{
				table.GridLines = GridLines.Both;
			}
			else
			{
				table.GridLines = GridLines.None;
			}
			bool useAccessibleHeader = this.UseAccessibleHeader;
			if (useAccessibleHeader && table.Attributes["title"] == null)
			{
				table.Attributes["title"] = SR.GetString("Calendar_TitleText");
			}
			string caption = this.Caption;
			if (caption.Length > 0)
			{
				table.Caption = caption;
				table.CaptionAlign = this.CaptionAlign;
			}
			table.RenderBeginTag(writer);
			if (this.ShowTitle)
			{
				this.RenderTitle(writer, visibleDate, selectionMode, buttonsActive, useAccessibleHeader);
			}
			if (this.ShowDayHeader)
			{
				this.RenderDayHeader(writer, visibleDate, selectionMode, buttonsActive, useAccessibleHeader);
			}
			this.RenderDays(writer, firstDay, visibleDate, selectionMode, buttonsActive, useAccessibleHeader);
			table.RenderEndTag(writer);
		}

		// Token: 0x06002A90 RID: 10896 RVA: 0x00089DD0 File Offset: 0x00087FD0
		private void RenderCalendarCell(HtmlTextWriter writer, TableItemStyle style, string text, string title, bool hasButton, string eventArgument)
		{
			style.AddAttributesToRender(writer, this);
			writer.RenderBeginTag(HtmlTextWriterTag.Td);
			if (hasButton)
			{
				Color foreColor = style.ForeColor;
				writer.Write("<a href=\"");
				writer.Write(this.Page.ClientScript.GetPostBackClientHyperlink(this, eventArgument, true));
				writer.Write("\" style=\"color:");
				writer.Write(foreColor.IsEmpty ? this.defaultButtonColorText : ColorTranslator.ToHtml(foreColor));
				if (!string.IsNullOrEmpty(title))
				{
					writer.Write("\" title=\"");
					writer.Write(title);
				}
				writer.Write("\">");
				writer.Write(text);
				writer.Write("</a>");
			}
			else
			{
				writer.Write(text);
			}
			writer.RenderEndTag();
		}

		// Token: 0x06002A91 RID: 10897 RVA: 0x00089E90 File Offset: 0x00088090
		private void RenderCalendarHeaderCell(HtmlTextWriter writer, TableItemStyle style, string text, string abbrText)
		{
			style.AddAttributesToRender(writer, this);
			writer.AddAttribute("abbr", abbrText);
			writer.AddAttribute("scope", "col");
			writer.RenderBeginTag(HtmlTextWriterTag.Th);
			writer.Write(text);
			writer.RenderEndTag();
		}

		// Token: 0x06002A92 RID: 10898 RVA: 0x00089ECC File Offset: 0x000880CC
		private void RenderDayHeader(HtmlTextWriter writer, DateTime visibleDate, CalendarSelectionMode selectionMode, bool buttonsActive, bool useAccessibleHeader)
		{
			writer.Write("<tr>");
			DateTimeFormatInfo currentInfo = DateTimeFormatInfo.CurrentInfo;
			if (this.HasWeekSelectors(selectionMode))
			{
				TableItemStyle tableItemStyle = new TableItemStyle();
				tableItemStyle.HorizontalAlign = HorizontalAlign.Center;
				if (selectionMode == CalendarSelectionMode.DayWeekMonth)
				{
					int days = visibleDate.Subtract(Calendar.baseDate).Days;
					int num = this.threadCalendar.GetDaysInMonth(this.threadCalendar.GetYear(visibleDate), this.threadCalendar.GetMonth(visibleDate), this.threadCalendar.GetEra(visibleDate));
					if (this.IsMinSupportedYearMonth(visibleDate))
					{
						num = num - this.threadCalendar.GetDayOfMonth(visibleDate) + 1;
					}
					else if (this.IsMaxSupportedYearMonth(visibleDate))
					{
						num = this.threadCalendar.GetDayOfMonth(this.maxSupportedDate);
					}
					string eventArgument = "R" + (days * 100 + num).ToString(CultureInfo.InvariantCulture);
					tableItemStyle.CopyFrom(this.SelectorStyle);
					string title = null;
					if (useAccessibleHeader)
					{
						title = SR.GetString("Calendar_SelectMonthTitle");
					}
					this.RenderCalendarCell(writer, tableItemStyle, this.SelectMonthText, title, buttonsActive, eventArgument);
				}
				else
				{
					tableItemStyle.CopyFrom(this.DayHeaderStyle);
					this.RenderCalendarCell(writer, tableItemStyle, string.Empty, null, false, null);
				}
			}
			TableItemStyle tableItemStyle2 = new TableItemStyle();
			tableItemStyle2.HorizontalAlign = HorizontalAlign.Center;
			tableItemStyle2.CopyFrom(this.DayHeaderStyle);
			DayNameFormat dayNameFormat = this.DayNameFormat;
			int num2 = this.NumericFirstDayOfWeek();
			int i = num2;
			while (i < num2 + 7)
			{
				int num3 = i % 7;
				string text;
				switch (dayNameFormat)
				{
				case DayNameFormat.Full:
					text = currentInfo.GetDayName((DayOfWeek)num3);
					break;
				case DayNameFormat.Short:
					goto IL_1AF;
				case DayNameFormat.FirstLetter:
					text = currentInfo.GetDayName((DayOfWeek)num3).Substring(0, 1);
					break;
				case DayNameFormat.FirstTwoLetters:
					text = currentInfo.GetDayName((DayOfWeek)num3).Substring(0, 2);
					break;
				case DayNameFormat.Shortest:
					text = currentInfo.GetShortestDayName((DayOfWeek)num3);
					break;
				default:
					goto IL_1AF;
				}
				IL_1C5:
				if (useAccessibleHeader)
				{
					string dayName = currentInfo.GetDayName((DayOfWeek)num3);
					this.RenderCalendarHeaderCell(writer, tableItemStyle2, text, dayName);
				}
				else
				{
					this.RenderCalendarCell(writer, tableItemStyle2, text, null, false, null);
				}
				i++;
				continue;
				IL_1AF:
				text = currentInfo.GetAbbreviatedDayName((DayOfWeek)num3);
				goto IL_1C5;
			}
			writer.Write("</tr>");
		}

		// Token: 0x06002A93 RID: 10899 RVA: 0x0008A0E4 File Offset: 0x000882E4
		private void RenderDays(HtmlTextWriter writer, DateTime firstDay, DateTime visibleDate, CalendarSelectionMode selectionMode, bool buttonsActive, bool useAccessibleHeader)
		{
			DateTime dateTime = firstDay;
			TableItemStyle tableItemStyle = null;
			bool flag = this.HasWeekSelectors(selectionMode);
			Unit defaultWidth;
			if (flag)
			{
				tableItemStyle = new TableItemStyle();
				tableItemStyle.Width = Unit.Percentage(12.0);
				tableItemStyle.HorizontalAlign = HorizontalAlign.Center;
				tableItemStyle.CopyFrom(this.SelectorStyle);
				defaultWidth = Unit.Percentage(12.0);
			}
			else
			{
				defaultWidth = Unit.Percentage(14.0);
			}
			bool flag2 = !(this.threadCalendar is HebrewCalendar);
			bool flag3 = base.GetType() != typeof(Calendar) || base.Events[Calendar.EventDayRender] != null;
			TableItemStyle[] array = new TableItemStyle[16];
			int definedStyleMask = this.GetDefinedStyleMask();
			DateTime todaysDate = this.TodaysDate;
			string selectWeekText = this.SelectWeekText;
			bool flag4 = buttonsActive && selectionMode > CalendarSelectionMode.None;
			int month = this.threadCalendar.GetMonth(visibleDate);
			int num = firstDay.Subtract(Calendar.baseDate).Days;
			bool flag5 = base.DesignMode && this.SelectionMode > CalendarSelectionMode.None;
			int i = 0;
			if (this.IsMinSupportedYearMonth(visibleDate))
			{
				i = this.threadCalendar.GetDayOfWeek(firstDay) - (DayOfWeek)this.NumericFirstDayOfWeek();
				if (i < 0)
				{
					i += 7;
				}
			}
			bool flag6 = false;
			DateTime date = this.threadCalendar.AddMonths(this.maxSupportedDate, -1);
			bool flag7 = this.IsMaxSupportedYearMonth(visibleDate) || this.IsTheSameYearMonth(date, visibleDate);
			int num2 = 0;
			while (num2 < 6 && !flag6)
			{
				writer.Write("<tr>");
				if (flag)
				{
					int num3 = num * 100 + 7;
					if (i > 0)
					{
						num3 -= i;
					}
					else if (flag7)
					{
						int days = this.maxSupportedDate.Subtract(dateTime).Days;
						if (days < 6)
						{
							num3 -= 6 - days;
						}
					}
					string eventArgument = "R" + num3.ToString(CultureInfo.InvariantCulture);
					string title = null;
					if (useAccessibleHeader)
					{
						title = SR.GetString("Calendar_SelectWeekTitle", new object[]
						{
							(num2 + 1).ToString(CultureInfo.InvariantCulture)
						});
					}
					this.RenderCalendarCell(writer, tableItemStyle, selectWeekText, title, buttonsActive, eventArgument);
				}
				for (int j = 0; j < 7; j++)
				{
					if (i > 0)
					{
						j += i;
						while (i > 0)
						{
							writer.RenderBeginTag(HtmlTextWriterTag.Td);
							writer.RenderEndTag();
							i--;
						}
					}
					else if (flag6)
					{
						while (j < 7)
						{
							writer.RenderBeginTag(HtmlTextWriterTag.Td);
							writer.RenderEndTag();
							j++;
						}
						break;
					}
					int dayOfWeek = (int)this.threadCalendar.GetDayOfWeek(dateTime);
					int dayOfMonth = this.threadCalendar.GetDayOfMonth(dateTime);
					string text;
					if (dayOfMonth <= 31 && flag2)
					{
						text = Calendar.cachedNumbers[dayOfMonth];
					}
					else
					{
						text = dateTime.ToString("dd", CultureInfo.CurrentCulture);
					}
					CalendarDay calendarDay = new CalendarDay(dateTime, dayOfWeek == 0 || dayOfWeek == 6, dateTime.Equals(todaysDate), this.selectedDates != null && this.selectedDates.Contains(dateTime), this.threadCalendar.GetMonth(dateTime) != month, text);
					int num4 = 16;
					if (calendarDay.IsSelected)
					{
						num4 |= 8;
					}
					if (calendarDay.IsOtherMonth)
					{
						num4 |= 2;
					}
					if (calendarDay.IsToday)
					{
						num4 |= 4;
					}
					if (calendarDay.IsWeekend)
					{
						num4 |= 1;
					}
					int num5 = definedStyleMask & num4;
					int num6 = num5 & 15;
					TableItemStyle tableItemStyle2 = array[num6];
					if (tableItemStyle2 == null)
					{
						tableItemStyle2 = new TableItemStyle();
						this.SetDayStyles(tableItemStyle2, num5, defaultWidth);
						array[num6] = tableItemStyle2;
					}
					string title2 = null;
					if (useAccessibleHeader)
					{
						title2 = dateTime.ToString("m", CultureInfo.CurrentCulture);
					}
					if (flag3)
					{
						TableCell tableCell = new TableCell();
						tableCell.ApplyStyle(tableItemStyle2);
						LiteralControl literalControl = new LiteralControl(text);
						tableCell.Controls.Add(literalControl);
						calendarDay.IsSelectable = flag4;
						this.OnDayRender(tableCell, calendarDay);
						literalControl.Text = this.GetCalendarButtonText(num.ToString(CultureInfo.InvariantCulture), text, title2, buttonsActive && calendarDay.IsSelectable, tableCell.ForeColor);
						tableCell.RenderControl(writer);
					}
					else
					{
						if (flag5 && tableItemStyle2.ForeColor.IsEmpty)
						{
							tableItemStyle2.ForeColor = this.defaultForeColor;
						}
						this.RenderCalendarCell(writer, tableItemStyle2, text, title2, flag4, num.ToString(CultureInfo.InvariantCulture));
					}
					if (flag7 && dateTime.Month == this.maxSupportedDate.Month && dateTime.Day == this.maxSupportedDate.Day)
					{
						flag6 = true;
					}
					else
					{
						dateTime = this.threadCalendar.AddDays(dateTime, 1);
						num++;
					}
				}
				writer.Write("</tr>");
				num2++;
			}
		}

		// Token: 0x06002A94 RID: 10900 RVA: 0x0008A5A4 File Offset: 0x000887A4
		private void RenderTitle(HtmlTextWriter writer, DateTime visibleDate, CalendarSelectionMode selectionMode, bool buttonsActive, bool useAccessibleHeader)
		{
			writer.Write("<tr>");
			TableCell tableCell = new TableCell();
			Table table = new Table();
			tableCell.ColumnSpan = (this.HasWeekSelectors(selectionMode) ? 8 : 7);
			tableCell.BackColor = Color.Silver;
			table.GridLines = GridLines.None;
			table.Width = Unit.Percentage(100.0);
			table.CellSpacing = 0;
			TableItemStyle tableItemStyle = this.TitleStyle;
			this.ApplyTitleStyle(tableCell, table, tableItemStyle);
			tableCell.RenderBeginTag(writer);
			table.RenderBeginTag(writer);
			writer.Write("<tr>");
			NextPrevFormat nextPrevFormat = this.NextPrevFormat;
			TableItemStyle tableItemStyle2 = new TableItemStyle();
			tableItemStyle2.Width = Unit.Percentage(15.0);
			tableItemStyle2.CopyFrom(this.NextPrevStyle);
			if (this.ShowNextPrevMonth)
			{
				if (this.IsMinSupportedYearMonth(visibleDate))
				{
					writer.RenderBeginTag(HtmlTextWriterTag.Td);
					writer.RenderEndTag();
				}
				else
				{
					string text;
					if (nextPrevFormat == NextPrevFormat.ShortMonth || nextPrevFormat == NextPrevFormat.FullMonth)
					{
						int month = this.threadCalendar.GetMonth(this.threadCalendar.AddMonths(visibleDate, -1));
						text = this.GetMonthName(month, nextPrevFormat == NextPrevFormat.FullMonth);
					}
					else
					{
						text = this.PrevMonthText;
					}
					DateTime date = this.threadCalendar.AddMonths(this.minSupportedDate, 1);
					DateTime dateTime;
					if (this.IsTheSameYearMonth(date, visibleDate))
					{
						dateTime = this.minSupportedDate;
					}
					else
					{
						dateTime = this.threadCalendar.AddMonths(visibleDate, -1);
					}
					string eventArgument = "V" + dateTime.Subtract(Calendar.baseDate).Days.ToString(CultureInfo.InvariantCulture);
					string title = null;
					if (useAccessibleHeader)
					{
						title = SR.GetString("Calendar_PreviousMonthTitle");
					}
					this.RenderCalendarCell(writer, tableItemStyle2, text, title, buttonsActive, eventArgument);
				}
			}
			TableItemStyle tableItemStyle3 = new TableItemStyle();
			if (tableItemStyle.HorizontalAlign != HorizontalAlign.NotSet)
			{
				tableItemStyle3.HorizontalAlign = tableItemStyle.HorizontalAlign;
			}
			else
			{
				tableItemStyle3.HorizontalAlign = HorizontalAlign.Center;
			}
			tableItemStyle3.Wrap = tableItemStyle.Wrap;
			tableItemStyle3.Width = Unit.Percentage(70.0);
			TitleFormat titleFormat = this.TitleFormat;
			string text3;
			if (titleFormat != TitleFormat.Month)
			{
				if (titleFormat != TitleFormat.MonthYear)
				{
				}
				string text2 = DateTimeFormatInfo.CurrentInfo.YearMonthPattern;
				if (text2.IndexOf(',') >= 0)
				{
					text2 = "MMMM yyyy";
				}
				text3 = visibleDate.ToString(text2, CultureInfo.CurrentCulture);
			}
			else
			{
				text3 = visibleDate.ToString("MMMM", CultureInfo.CurrentCulture);
			}
			this.RenderCalendarCell(writer, tableItemStyle3, text3, null, false, null);
			if (this.ShowNextPrevMonth)
			{
				if (this.IsMaxSupportedYearMonth(visibleDate))
				{
					writer.RenderBeginTag(HtmlTextWriterTag.Td);
					writer.RenderEndTag();
				}
				else
				{
					tableItemStyle2.HorizontalAlign = HorizontalAlign.Right;
					string text4;
					if (nextPrevFormat == NextPrevFormat.ShortMonth || nextPrevFormat == NextPrevFormat.FullMonth)
					{
						int month2 = this.threadCalendar.GetMonth(this.threadCalendar.AddMonths(visibleDate, 1));
						text4 = this.GetMonthName(month2, nextPrevFormat == NextPrevFormat.FullMonth);
					}
					else
					{
						text4 = this.NextMonthText;
					}
					string eventArgument2 = "V" + this.threadCalendar.AddMonths(visibleDate, 1).Subtract(Calendar.baseDate).Days.ToString(CultureInfo.InvariantCulture);
					string title2 = null;
					if (useAccessibleHeader)
					{
						title2 = SR.GetString("Calendar_NextMonthTitle");
					}
					this.RenderCalendarCell(writer, tableItemStyle2, text4, title2, buttonsActive, eventArgument2);
				}
			}
			writer.Write("</tr>");
			table.RenderEndTag(writer);
			tableCell.RenderEndTag(writer);
			writer.Write("</tr>");
		}

		// Token: 0x06002A95 RID: 10901 RVA: 0x0008A8EC File Offset: 0x00088AEC
		protected override object SaveViewState()
		{
			if (this.SelectedDates.Count > 0)
			{
				this.ViewState["SD"] = this.dateList;
			}
			object[] array = new object[]
			{
				base.SaveViewState(),
				(this.titleStyle != null) ? ((IStateManager)this.titleStyle).SaveViewState() : null,
				(this.nextPrevStyle != null) ? ((IStateManager)this.nextPrevStyle).SaveViewState() : null,
				(this.dayStyle != null) ? ((IStateManager)this.dayStyle).SaveViewState() : null,
				(this.dayHeaderStyle != null) ? ((IStateManager)this.dayHeaderStyle).SaveViewState() : null,
				(this.todayDayStyle != null) ? ((IStateManager)this.todayDayStyle).SaveViewState() : null,
				(this.weekendDayStyle != null) ? ((IStateManager)this.weekendDayStyle).SaveViewState() : null,
				(this.otherMonthDayStyle != null) ? ((IStateManager)this.otherMonthDayStyle).SaveViewState() : null,
				(this.selectedDayStyle != null) ? ((IStateManager)this.selectedDayStyle).SaveViewState() : null,
				(this.selectorStyle != null) ? ((IStateManager)this.selectorStyle).SaveViewState() : null
			};
			for (int i = 0; i < array.Length; i++)
			{
				if (array[i] != null)
				{
					return array;
				}
			}
			return null;
		}

		// Token: 0x06002A96 RID: 10902 RVA: 0x0008AA28 File Offset: 0x00088C28
		private void SelectRange(DateTime dateFrom, DateTime dateTo)
		{
			TimeSpan timeSpan = dateTo - dateFrom;
			if (this.SelectedDates.Count != timeSpan.Days + 1 || this.SelectedDates[0] != dateFrom || this.SelectedDates[this.SelectedDates.Count - 1] != dateTo)
			{
				this.SelectedDates.SelectRange(dateFrom, dateTo);
				this.OnSelectionChanged();
			}
		}

		// Token: 0x06002A97 RID: 10903 RVA: 0x0008AA9C File Offset: 0x00088C9C
		private void SetDayStyles(TableItemStyle style, int styleMask, Unit defaultWidth)
		{
			style.Width = defaultWidth;
			style.HorizontalAlign = HorizontalAlign.Center;
			if ((styleMask & 16) != 0)
			{
				style.CopyFrom(this.DayStyle);
			}
			if ((styleMask & 1) != 0)
			{
				style.CopyFrom(this.WeekendDayStyle);
			}
			if ((styleMask & 2) != 0)
			{
				style.CopyFrom(this.OtherMonthDayStyle);
			}
			if ((styleMask & 4) != 0)
			{
				style.CopyFrom(this.TodayDayStyle);
			}
			if ((styleMask & 8) != 0)
			{
				style.ForeColor = Color.White;
				style.BackColor = Color.Silver;
				style.CopyFrom(this.SelectedDayStyle);
			}
		}

		// Token: 0x04001E9B RID: 7835
		private static readonly object EventDayRender = new object();

		// Token: 0x04001E9C RID: 7836
		private static readonly object EventSelectionChanged = new object();

		// Token: 0x04001E9D RID: 7837
		private static readonly object EventVisibleMonthChanged = new object();

		// Token: 0x04001E9E RID: 7838
		private TableItemStyle titleStyle;

		// Token: 0x04001E9F RID: 7839
		private TableItemStyle nextPrevStyle;

		// Token: 0x04001EA0 RID: 7840
		private TableItemStyle dayHeaderStyle;

		// Token: 0x04001EA1 RID: 7841
		private TableItemStyle selectorStyle;

		// Token: 0x04001EA2 RID: 7842
		private TableItemStyle dayStyle;

		// Token: 0x04001EA3 RID: 7843
		private TableItemStyle otherMonthDayStyle;

		// Token: 0x04001EA4 RID: 7844
		private TableItemStyle todayDayStyle;

		// Token: 0x04001EA5 RID: 7845
		private TableItemStyle selectedDayStyle;

		// Token: 0x04001EA6 RID: 7846
		private TableItemStyle weekendDayStyle;

		// Token: 0x04001EA7 RID: 7847
		private string defaultButtonColorText;

		// Token: 0x04001EA8 RID: 7848
		private static readonly Color DefaultForeColor = Color.Black;

		// Token: 0x04001EA9 RID: 7849
		private Color defaultForeColor;

		// Token: 0x04001EAA RID: 7850
		private ArrayList dateList;

		// Token: 0x04001EAB RID: 7851
		private SelectedDatesCollection selectedDates;

		// Token: 0x04001EAC RID: 7852
		private Calendar threadCalendar;

		// Token: 0x04001EAD RID: 7853
		private DateTime minSupportedDate;

		// Token: 0x04001EAE RID: 7854
		private DateTime maxSupportedDate;

		// Token: 0x04001EAF RID: 7855
		private const string SELECT_RANGE_COMMAND = "R";

		// Token: 0x04001EB0 RID: 7856
		private const string NAVIGATE_MONTH_COMMAND = "V";

		// Token: 0x04001EB1 RID: 7857
		private static DateTime baseDate = new DateTime(2000, 1, 1);

		// Token: 0x04001EB2 RID: 7858
		private const int STYLEMASK_DAY = 16;

		// Token: 0x04001EB3 RID: 7859
		private const int STYLEMASK_UNIQUE = 15;

		// Token: 0x04001EB4 RID: 7860
		private const int STYLEMASK_SELECTED = 8;

		// Token: 0x04001EB5 RID: 7861
		private const int STYLEMASK_TODAY = 4;

		// Token: 0x04001EB6 RID: 7862
		private const int STYLEMASK_OTHERMONTH = 2;

		// Token: 0x04001EB7 RID: 7863
		private const int STYLEMASK_WEEKEND = 1;

		// Token: 0x04001EB8 RID: 7864
		private const string ROWBEGINTAG = "<tr>";

		// Token: 0x04001EB9 RID: 7865
		private const string ROWENDTAG = "</tr>";

		// Token: 0x04001EBA RID: 7866
		private const int cachedNumberMax = 31;

		// Token: 0x04001EBB RID: 7867
		private static readonly string[] cachedNumbers = new string[]
		{
			"0",
			"1",
			"2",
			"3",
			"4",
			"5",
			"6",
			"7",
			"8",
			"9",
			"10",
			"11",
			"12",
			"13",
			"14",
			"15",
			"16",
			"17",
			"18",
			"19",
			"20",
			"21",
			"22",
			"23",
			"24",
			"25",
			"26",
			"27",
			"28",
			"29",
			"30",
			"31"
		};
	}
}
