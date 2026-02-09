using System;

namespace YunEdu.Model
{
	// Token: 0x02000090 RID: 144
	[Serializable]
	public class Train_SiteUsers
	{
		// Token: 0x170007C1 RID: 1985
		// (get) Token: 0x06001010 RID: 4112 RVA: 0x0000A936 File Offset: 0x00009936
		// (set) Token: 0x06001011 RID: 4113 RVA: 0x0000A93E File Offset: 0x0000993E
		public int SiteYear { get; set; }

		// Token: 0x170007C2 RID: 1986
		// (get) Token: 0x06001013 RID: 4115 RVA: 0x0000A950 File Offset: 0x00009950
		// (set) Token: 0x06001012 RID: 4114 RVA: 0x0000A947 File Offset: 0x00009947
		public Guid SiteUserId
		{
			get
			{
				return this._siteuserid;
			}
			set
			{
				this._siteuserid = value;
			}
		}

		// Token: 0x170007C3 RID: 1987
		// (get) Token: 0x06001015 RID: 4117 RVA: 0x0000A961 File Offset: 0x00009961
		// (set) Token: 0x06001014 RID: 4116 RVA: 0x0000A958 File Offset: 0x00009958
		public Guid TeacherId
		{
			get
			{
				return this._teacherid;
			}
			set
			{
				this._teacherid = value;
			}
		}

		// Token: 0x170007C4 RID: 1988
		// (get) Token: 0x06001017 RID: 4119 RVA: 0x0000A972 File Offset: 0x00009972
		// (set) Token: 0x06001016 RID: 4118 RVA: 0x0000A969 File Offset: 0x00009969
		public Guid SiteId
		{
			get
			{
				return this._siteid;
			}
			set
			{
				this._siteid = value;
			}
		}

		// Token: 0x170007C5 RID: 1989
		// (get) Token: 0x06001019 RID: 4121 RVA: 0x0000A983 File Offset: 0x00009983
		// (set) Token: 0x06001018 RID: 4120 RVA: 0x0000A97A File Offset: 0x0000997A
		public int? JoinStyle
		{
			get
			{
				return this._joinstyle;
			}
			set
			{
				this._joinstyle = value;
			}
		}

		// Token: 0x170007C6 RID: 1990
		// (get) Token: 0x0600101B RID: 4123 RVA: 0x0000A994 File Offset: 0x00009994
		// (set) Token: 0x0600101A RID: 4122 RVA: 0x0000A98B File Offset: 0x0000998B
		public string Achievement
		{
			get
			{
				return this._achievement;
			}
			set
			{
				this._achievement = value;
			}
		}

		// Token: 0x170007C7 RID: 1991
		// (get) Token: 0x0600101D RID: 4125 RVA: 0x0000A9A5 File Offset: 0x000099A5
		// (set) Token: 0x0600101C RID: 4124 RVA: 0x0000A99C File Offset: 0x0000999C
		public DateTime? PostDate
		{
			get
			{
				return this._postdate;
			}
			set
			{
				this._postdate = value;
			}
		}

		// Token: 0x170007C8 RID: 1992
		// (get) Token: 0x0600101F RID: 4127 RVA: 0x0000A9B6 File Offset: 0x000099B6
		// (set) Token: 0x0600101E RID: 4126 RVA: 0x0000A9AD File Offset: 0x000099AD
		public DateTime? StudyDate
		{
			get
			{
				return this._studydate;
			}
			set
			{
				this._studydate = value;
			}
		}

		// Token: 0x170007C9 RID: 1993
		// (get) Token: 0x06001021 RID: 4129 RVA: 0x0000A9C7 File Offset: 0x000099C7
		// (set) Token: 0x06001020 RID: 4128 RVA: 0x0000A9BE File Offset: 0x000099BE
		public string DocPath
		{
			get
			{
				return this._docpath;
			}
			set
			{
				this._docpath = value;
			}
		}

		// Token: 0x170007CA RID: 1994
		// (get) Token: 0x06001023 RID: 4131 RVA: 0x0000A9D8 File Offset: 0x000099D8
		// (set) Token: 0x06001022 RID: 4130 RVA: 0x0000A9CF File Offset: 0x000099CF
		public bool? IsOK
		{
			get
			{
				return this._isok;
			}
			set
			{
				this._isok = value;
			}
		}

		// Token: 0x170007CB RID: 1995
		// (get) Token: 0x06001025 RID: 4133 RVA: 0x0000A9E9 File Offset: 0x000099E9
		// (set) Token: 0x06001024 RID: 4132 RVA: 0x0000A9E0 File Offset: 0x000099E0
		public bool? IsCheck
		{
			get
			{
				return this._ischeck;
			}
			set
			{
				this._ischeck = value;
			}
		}

		// Token: 0x170007CC RID: 1996
		// (get) Token: 0x06001027 RID: 4135 RVA: 0x0000A9FA File Offset: 0x000099FA
		// (set) Token: 0x06001026 RID: 4134 RVA: 0x0000A9F1 File Offset: 0x000099F1
		public Guid CheckUserId
		{
			get
			{
				return this._checkuserid;
			}
			set
			{
				this._checkuserid = value;
			}
		}

		// Token: 0x170007CD RID: 1997
		// (get) Token: 0x06001029 RID: 4137 RVA: 0x0000AA0B File Offset: 0x00009A0B
		// (set) Token: 0x06001028 RID: 4136 RVA: 0x0000AA02 File Offset: 0x00009A02
		public DateTime? CheckDate
		{
			get
			{
				return this._checkdate;
			}
			set
			{
				this._checkdate = value;
			}
		}

		// Token: 0x040007D5 RID: 2005
		private Guid _siteuserid;

		// Token: 0x040007D6 RID: 2006
		private Guid _teacherid;

		// Token: 0x040007D7 RID: 2007
		private Guid _siteid;

		// Token: 0x040007D8 RID: 2008
		private int? _joinstyle;

		// Token: 0x040007D9 RID: 2009
		private string _achievement;

		// Token: 0x040007DA RID: 2010
		private DateTime? _postdate;

		// Token: 0x040007DB RID: 2011
		private DateTime? _studydate;

		// Token: 0x040007DC RID: 2012
		private string _docpath;

		// Token: 0x040007DD RID: 2013
		private bool? _isok;

		// Token: 0x040007DE RID: 2014
		private bool? _ischeck;

		// Token: 0x040007DF RID: 2015
		private Guid _checkuserid;

		// Token: 0x040007E0 RID: 2016
		private DateTime? _checkdate;
	}
}
