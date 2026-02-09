using System;
using System.ComponentModel;

namespace System.Web.UI.WebControls
{
	// Token: 0x020003C5 RID: 965
	public sealed class DataGridPagerStyle : TableItemStyle
	{
		// Token: 0x06002E7B RID: 11899 RVA: 0x00098197 File Offset: 0x00096397
		internal DataGridPagerStyle(DataGrid owner)
		{
			this.owner = owner;
		}

		// Token: 0x17000D43 RID: 3395
		// (get) Token: 0x06002E7C RID: 11900 RVA: 0x000981A8 File Offset: 0x000963A8
		internal bool IsPagerOnBottom
		{
			get
			{
				PagerPosition position = this.Position;
				return position == PagerPosition.Bottom || position == PagerPosition.TopAndBottom;
			}
		}

		// Token: 0x17000D44 RID: 3396
		// (get) Token: 0x06002E7D RID: 11901 RVA: 0x000981C8 File Offset: 0x000963C8
		internal bool IsPagerOnTop
		{
			get
			{
				PagerPosition position = this.Position;
				return position == PagerPosition.Top || position == PagerPosition.TopAndBottom;
			}
		}

		// Token: 0x17000D45 RID: 3397
		// (get) Token: 0x06002E7E RID: 11902 RVA: 0x000981E6 File Offset: 0x000963E6
		// (set) Token: 0x06002E7F RID: 11903 RVA: 0x0009820C File Offset: 0x0009640C
		[WebCategory("Appearance")]
		[DefaultValue(PagerMode.NextPrev)]
		[NotifyParentProperty(true)]
		[WebSysDescription("DataGridPagerStyle_Mode")]
		public PagerMode Mode
		{
			get
			{
				if (base.IsSet(524288))
				{
					return (PagerMode)base.ViewState["Mode"];
				}
				return PagerMode.NextPrev;
			}
			set
			{
				if (value < PagerMode.NextPrev || value > PagerMode.NumericPages)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				base.ViewState["Mode"] = value;
				this.SetBit(524288);
				this.owner.OnPagerChanged();
			}
		}

		// Token: 0x17000D46 RID: 3398
		// (get) Token: 0x06002E80 RID: 11904 RVA: 0x00098258 File Offset: 0x00096458
		// (set) Token: 0x06002E81 RID: 11905 RVA: 0x00098282 File Offset: 0x00096482
		[Localizable(true)]
		[WebCategory("Appearance")]
		[DefaultValue("&gt;")]
		[NotifyParentProperty(true)]
		[WebSysDescription("PagerSettings_NextPageText")]
		public string NextPageText
		{
			get
			{
				if (base.IsSet(1048576))
				{
					return (string)base.ViewState["NextPageText"];
				}
				return "&gt;";
			}
			set
			{
				base.ViewState["NextPageText"] = value;
				this.SetBit(1048576);
				this.owner.OnPagerChanged();
			}
		}

		// Token: 0x17000D47 RID: 3399
		// (get) Token: 0x06002E82 RID: 11906 RVA: 0x000982AB File Offset: 0x000964AB
		// (set) Token: 0x06002E83 RID: 11907 RVA: 0x000982D2 File Offset: 0x000964D2
		[WebCategory("Behavior")]
		[DefaultValue(10)]
		[NotifyParentProperty(true)]
		[WebSysDescription("DataGridPagerStyle_PageButtonCount")]
		public int PageButtonCount
		{
			get
			{
				if (base.IsSet(4194304))
				{
					return (int)base.ViewState["PageButtonCount"];
				}
				return 10;
			}
			set
			{
				if (value < 1)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				base.ViewState["PageButtonCount"] = value;
				this.SetBit(4194304);
				this.owner.OnPagerChanged();
			}
		}

		// Token: 0x17000D48 RID: 3400
		// (get) Token: 0x06002E84 RID: 11908 RVA: 0x0009830F File Offset: 0x0009650F
		// (set) Token: 0x06002E85 RID: 11909 RVA: 0x00098338 File Offset: 0x00096538
		[WebCategory("Layout")]
		[DefaultValue(PagerPosition.Bottom)]
		[NotifyParentProperty(true)]
		[WebSysDescription("DataGridPagerStyle_Position")]
		public PagerPosition Position
		{
			get
			{
				if (base.IsSet(8388608))
				{
					return (PagerPosition)base.ViewState["Position"];
				}
				return PagerPosition.Bottom;
			}
			set
			{
				if (value < PagerPosition.Bottom || value > PagerPosition.TopAndBottom)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				base.ViewState["Position"] = value;
				this.SetBit(8388608);
				this.owner.OnPagerChanged();
			}
		}

		// Token: 0x17000D49 RID: 3401
		// (get) Token: 0x06002E86 RID: 11910 RVA: 0x00098384 File Offset: 0x00096584
		// (set) Token: 0x06002E87 RID: 11911 RVA: 0x000983AE File Offset: 0x000965AE
		[Localizable(true)]
		[WebCategory("Appearance")]
		[DefaultValue("&lt;")]
		[NotifyParentProperty(true)]
		[WebSysDescription("PagerSettings_PreviousPageText")]
		public string PrevPageText
		{
			get
			{
				if (base.IsSet(2097152))
				{
					return (string)base.ViewState["PrevPageText"];
				}
				return "&lt;";
			}
			set
			{
				base.ViewState["PrevPageText"] = value;
				this.SetBit(2097152);
				this.owner.OnPagerChanged();
			}
		}

		// Token: 0x17000D4A RID: 3402
		// (get) Token: 0x06002E88 RID: 11912 RVA: 0x000983D7 File Offset: 0x000965D7
		// (set) Token: 0x06002E89 RID: 11913 RVA: 0x000983FD File Offset: 0x000965FD
		[WebCategory("Appearance")]
		[DefaultValue(true)]
		[NotifyParentProperty(true)]
		[WebSysDescription("DataGridPagerStyle_Visible")]
		public bool Visible
		{
			get
			{
				return !base.IsSet(16777216) || (bool)base.ViewState["PagerVisible"];
			}
			set
			{
				base.ViewState["PagerVisible"] = value;
				this.SetBit(16777216);
				this.owner.OnPagerChanged();
			}
		}

		// Token: 0x06002E8A RID: 11914 RVA: 0x0009842C File Offset: 0x0009662C
		public override void CopyFrom(Style s)
		{
			if (s != null && !s.IsEmpty)
			{
				base.CopyFrom(s);
				if (s is DataGridPagerStyle)
				{
					DataGridPagerStyle dataGridPagerStyle = (DataGridPagerStyle)s;
					if (dataGridPagerStyle.IsSet(524288))
					{
						this.Mode = dataGridPagerStyle.Mode;
					}
					if (dataGridPagerStyle.IsSet(1048576))
					{
						this.NextPageText = dataGridPagerStyle.NextPageText;
					}
					if (dataGridPagerStyle.IsSet(2097152))
					{
						this.PrevPageText = dataGridPagerStyle.PrevPageText;
					}
					if (dataGridPagerStyle.IsSet(4194304))
					{
						this.PageButtonCount = dataGridPagerStyle.PageButtonCount;
					}
					if (dataGridPagerStyle.IsSet(8388608))
					{
						this.Position = dataGridPagerStyle.Position;
					}
					if (dataGridPagerStyle.IsSet(16777216))
					{
						this.Visible = dataGridPagerStyle.Visible;
					}
				}
			}
		}

		// Token: 0x06002E8B RID: 11915 RVA: 0x000984FC File Offset: 0x000966FC
		public override void MergeWith(Style s)
		{
			if (s != null && !s.IsEmpty)
			{
				if (this.IsEmpty)
				{
					this.CopyFrom(s);
					return;
				}
				base.MergeWith(s);
				if (s is DataGridPagerStyle)
				{
					DataGridPagerStyle dataGridPagerStyle = (DataGridPagerStyle)s;
					if (dataGridPagerStyle.IsSet(524288) && !base.IsSet(524288))
					{
						this.Mode = dataGridPagerStyle.Mode;
					}
					if (dataGridPagerStyle.IsSet(1048576) && !base.IsSet(1048576))
					{
						this.NextPageText = dataGridPagerStyle.NextPageText;
					}
					if (dataGridPagerStyle.IsSet(2097152) && !base.IsSet(2097152))
					{
						this.PrevPageText = dataGridPagerStyle.PrevPageText;
					}
					if (dataGridPagerStyle.IsSet(4194304) && !base.IsSet(4194304))
					{
						this.PageButtonCount = dataGridPagerStyle.PageButtonCount;
					}
					if (dataGridPagerStyle.IsSet(8388608) && !base.IsSet(8388608))
					{
						this.Position = dataGridPagerStyle.Position;
					}
					if (dataGridPagerStyle.IsSet(16777216) && !base.IsSet(16777216))
					{
						this.Visible = dataGridPagerStyle.Visible;
					}
				}
			}
		}

		// Token: 0x06002E8C RID: 11916 RVA: 0x00098628 File Offset: 0x00096828
		public override void Reset()
		{
			if (base.IsSet(524288))
			{
				base.ViewState.Remove("Mode");
			}
			if (base.IsSet(1048576))
			{
				base.ViewState.Remove("NextPageText");
			}
			if (base.IsSet(2097152))
			{
				base.ViewState.Remove("PrevPageText");
			}
			if (base.IsSet(4194304))
			{
				base.ViewState.Remove("PageButtonCount");
			}
			if (base.IsSet(8388608))
			{
				base.ViewState.Remove("Position");
			}
			if (base.IsSet(16777216))
			{
				base.ViewState.Remove("PagerVisible");
			}
			base.Reset();
		}

		// Token: 0x04001FF1 RID: 8177
		private const int PROP_MODE = 524288;

		// Token: 0x04001FF2 RID: 8178
		private const int PROP_NEXTPAGETEXT = 1048576;

		// Token: 0x04001FF3 RID: 8179
		private const int PROP_PREVPAGETEXT = 2097152;

		// Token: 0x04001FF4 RID: 8180
		private const int PROP_PAGEBUTTONCOUNT = 4194304;

		// Token: 0x04001FF5 RID: 8181
		private const int PROP_POSITION = 8388608;

		// Token: 0x04001FF6 RID: 8182
		private const int PROP_VISIBLE = 16777216;

		// Token: 0x04001FF7 RID: 8183
		private DataGrid owner;
	}
}
