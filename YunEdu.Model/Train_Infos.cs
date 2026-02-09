using System;

namespace YunEdu.Model
{
	// Token: 0x0200008B RID: 139
	[Serializable]
	public class Train_Infos
	{
		// Token: 0x17000764 RID: 1892
		// (get) Token: 0x06000F51 RID: 3921 RVA: 0x0000A2E1 File Offset: 0x000092E1
		// (set) Token: 0x06000F52 RID: 3922 RVA: 0x0000A2E9 File Offset: 0x000092E9
		public int AreaColumnID { get; set; }

		// Token: 0x17000765 RID: 1893
		// (get) Token: 0x06000F53 RID: 3923 RVA: 0x0000A2F2 File Offset: 0x000092F2
		// (set) Token: 0x06000F54 RID: 3924 RVA: 0x0000A2FA File Offset: 0x000092FA
		public Guid ProjectId { get; set; }

		// Token: 0x17000766 RID: 1894
		// (get) Token: 0x06000F55 RID: 3925 RVA: 0x0000A303 File Offset: 0x00009303
		// (set) Token: 0x06000F56 RID: 3926 RVA: 0x0000A30B File Offset: 0x0000930B
		public string ProjectBH { get; set; }

		// Token: 0x17000767 RID: 1895
		// (get) Token: 0x06000F57 RID: 3927 RVA: 0x0000A314 File Offset: 0x00009314
		// (set) Token: 0x06000F58 RID: 3928 RVA: 0x0000A31C File Offset: 0x0000931C
		public int ColumnOrderId { get; set; }

		// Token: 0x17000768 RID: 1896
		// (get) Token: 0x06000F59 RID: 3929 RVA: 0x0000A325 File Offset: 0x00009325
		// (set) Token: 0x06000F5A RID: 3930 RVA: 0x0000A32D File Offset: 0x0000932D
		public string ProjectUnit { get; set; }

		// Token: 0x17000769 RID: 1897
		// (get) Token: 0x06000F5B RID: 3931 RVA: 0x0000A336 File Offset: 0x00009336
		// (set) Token: 0x06000F5C RID: 3932 RVA: 0x0000A33E File Offset: 0x0000933E
		public int InfoColumnId { get; set; }

		// Token: 0x1700076A RID: 1898
		// (get) Token: 0x06000F5D RID: 3933 RVA: 0x0000A347 File Offset: 0x00009347
		// (set) Token: 0x06000F5E RID: 3934 RVA: 0x0000A34F File Offset: 0x0000934F
		public string FilePath { get; set; }

		// Token: 0x1700076B RID: 1899
		// (get) Token: 0x06000F5F RID: 3935 RVA: 0x0000A358 File Offset: 0x00009358
		// (set) Token: 0x06000F60 RID: 3936 RVA: 0x0000A360 File Offset: 0x00009360
		public int TiaoXunTypeId { get; set; }

		// Token: 0x1700076C RID: 1900
		// (get) Token: 0x06000F61 RID: 3937 RVA: 0x0000A369 File Offset: 0x00009369
		// (set) Token: 0x06000F62 RID: 3938 RVA: 0x0000A371 File Offset: 0x00009371
		public bool RenNumLimit { get; set; }

		// Token: 0x1700076D RID: 1901
		// (get) Token: 0x06000F63 RID: 3939 RVA: 0x0000A37A File Offset: 0x0000937A
		// (set) Token: 0x06000F64 RID: 3940 RVA: 0x0000A382 File Offset: 0x00009382
		public bool AchievementImport { get; set; }

		// Token: 0x1700076E RID: 1902
		// (get) Token: 0x06000F66 RID: 3942 RVA: 0x0000A394 File Offset: 0x00009394
		// (set) Token: 0x06000F65 RID: 3941 RVA: 0x0000A38B File Offset: 0x0000938B
		public int ColumnID
		{
			get
			{
				return this._columnid;
			}
			set
			{
				this._columnid = value;
			}
		}

		// Token: 0x1700076F RID: 1903
		// (get) Token: 0x06000F68 RID: 3944 RVA: 0x0000A3A5 File Offset: 0x000093A5
		// (set) Token: 0x06000F67 RID: 3943 RVA: 0x0000A39C File Offset: 0x0000939C
		public string ProjectTitle
		{
			get
			{
				return this._projecttitle;
			}
			set
			{
				this._projecttitle = value;
			}
		}

		// Token: 0x17000770 RID: 1904
		// (get) Token: 0x06000F6A RID: 3946 RVA: 0x0000A3B6 File Offset: 0x000093B6
		// (set) Token: 0x06000F69 RID: 3945 RVA: 0x0000A3AD File Offset: 0x000093AD
		public string ProjectNo
		{
			get
			{
				return this._projectno;
			}
			set
			{
				this._projectno = value;
			}
		}

		// Token: 0x17000771 RID: 1905
		// (get) Token: 0x06000F6C RID: 3948 RVA: 0x0000A3C7 File Offset: 0x000093C7
		// (set) Token: 0x06000F6B RID: 3947 RVA: 0x0000A3BE File Offset: 0x000093BE
		public string ProjectXueShi
		{
			get
			{
				return this._projectxueshi;
			}
			set
			{
				this._projectxueshi = value;
			}
		}

		// Token: 0x17000772 RID: 1906
		// (get) Token: 0x06000F6E RID: 3950 RVA: 0x0000A3D8 File Offset: 0x000093D8
		// (set) Token: 0x06000F6D RID: 3949 RVA: 0x0000A3CF File Offset: 0x000093CF
		public string ProjectGoal
		{
			get
			{
				return this._projectgoal;
			}
			set
			{
				this._projectgoal = value;
			}
		}

		// Token: 0x17000773 RID: 1907
		// (get) Token: 0x06000F70 RID: 3952 RVA: 0x0000A3E9 File Offset: 0x000093E9
		// (set) Token: 0x06000F6F RID: 3951 RVA: 0x0000A3E0 File Offset: 0x000093E0
		public string ProjectSummay
		{
			get
			{
				return this._projectsummay;
			}
			set
			{
				this._projectsummay = value;
			}
		}

		// Token: 0x17000774 RID: 1908
		// (get) Token: 0x06000F72 RID: 3954 RVA: 0x0000A3FA File Offset: 0x000093FA
		// (set) Token: 0x06000F71 RID: 3953 RVA: 0x0000A3F1 File Offset: 0x000093F1
		public int? ParentID
		{
			get
			{
				return this._parentid;
			}
			set
			{
				this._parentid = value;
			}
		}

		// Token: 0x17000775 RID: 1909
		// (get) Token: 0x06000F74 RID: 3956 RVA: 0x0000A40B File Offset: 0x0000940B
		// (set) Token: 0x06000F73 RID: 3955 RVA: 0x0000A402 File Offset: 0x00009402
		public string ColumnPath
		{
			get
			{
				return this._columnpath;
			}
			set
			{
				this._columnpath = value;
			}
		}

		// Token: 0x17000776 RID: 1910
		// (get) Token: 0x06000F76 RID: 3958 RVA: 0x0000A41C File Offset: 0x0000941C
		// (set) Token: 0x06000F75 RID: 3957 RVA: 0x0000A413 File Offset: 0x00009413
		public int? ColumnDepth
		{
			get
			{
				return this._columndepth;
			}
			set
			{
				this._columndepth = value;
			}
		}

		// Token: 0x17000777 RID: 1911
		// (get) Token: 0x06000F78 RID: 3960 RVA: 0x0000A42D File Offset: 0x0000942D
		// (set) Token: 0x06000F77 RID: 3959 RVA: 0x0000A424 File Offset: 0x00009424
		public int? ColumnOrder
		{
			get
			{
				return this._columnorder;
			}
			set
			{
				this._columnorder = value;
			}
		}

		// Token: 0x17000778 RID: 1912
		// (get) Token: 0x06000F7A RID: 3962 RVA: 0x0000A43E File Offset: 0x0000943E
		// (set) Token: 0x06000F79 RID: 3961 RVA: 0x0000A435 File Offset: 0x00009435
		public int? ChildNum
		{
			get
			{
				return this._childnum;
			}
			set
			{
				this._childnum = value;
			}
		}

		// Token: 0x17000779 RID: 1913
		// (get) Token: 0x06000F7C RID: 3964 RVA: 0x0000A44F File Offset: 0x0000944F
		// (set) Token: 0x06000F7B RID: 3963 RVA: 0x0000A446 File Offset: 0x00009446
		public DateTime? CreateDate
		{
			get
			{
				return this._createdate;
			}
			set
			{
				this._createdate = value;
			}
		}

		// Token: 0x1700077A RID: 1914
		// (get) Token: 0x06000F7E RID: 3966 RVA: 0x0000A460 File Offset: 0x00009460
		// (set) Token: 0x06000F7D RID: 3965 RVA: 0x0000A457 File Offset: 0x00009457
		public Guid UserId
		{
			get
			{
				return this._userid;
			}
			set
			{
				this._userid = value;
			}
		}

		// Token: 0x1700077B RID: 1915
		// (get) Token: 0x06000F80 RID: 3968 RVA: 0x0000A471 File Offset: 0x00009471
		// (set) Token: 0x06000F7F RID: 3967 RVA: 0x0000A468 File Offset: 0x00009468
		public int? ProjectLevel
		{
			get
			{
				return this._projectlevel;
			}
			set
			{
				this._projectlevel = value;
			}
		}

		// Token: 0x1700077C RID: 1916
		// (get) Token: 0x06000F82 RID: 3970 RVA: 0x0000A482 File Offset: 0x00009482
		// (set) Token: 0x06000F81 RID: 3969 RVA: 0x0000A479 File Offset: 0x00009479
		public string AreaColumnPath
		{
			get
			{
				return this._areacolumnpath;
			}
			set
			{
				this._areacolumnpath = value;
			}
		}

		// Token: 0x1700077D RID: 1917
		// (get) Token: 0x06000F84 RID: 3972 RVA: 0x0000A493 File Offset: 0x00009493
		// (set) Token: 0x06000F83 RID: 3971 RVA: 0x0000A48A File Offset: 0x0000948A
		public int? TrainningStyle
		{
			get
			{
				return this._trainningstyle;
			}
			set
			{
				this._trainningstyle = value;
			}
		}

		// Token: 0x1700077E RID: 1918
		// (get) Token: 0x06000F86 RID: 3974 RVA: 0x0000A4A4 File Offset: 0x000094A4
		// (set) Token: 0x06000F85 RID: 3973 RVA: 0x0000A49B File Offset: 0x0000949B
		public string TrainningNote
		{
			get
			{
				return this._trainningnote;
			}
			set
			{
				this._trainningnote = value;
			}
		}

		// Token: 0x1700077F RID: 1919
		// (get) Token: 0x06000F88 RID: 3976 RVA: 0x0000A4B5 File Offset: 0x000094B5
		// (set) Token: 0x06000F87 RID: 3975 RVA: 0x0000A4AC File Offset: 0x000094AC
		public string Trainning
		{
			get
			{
				return this._trainning;
			}
			set
			{
				this._trainning = value;
			}
		}

		// Token: 0x17000780 RID: 1920
		// (get) Token: 0x06000F8A RID: 3978 RVA: 0x0000A4C6 File Offset: 0x000094C6
		// (set) Token: 0x06000F89 RID: 3977 RVA: 0x0000A4BD File Offset: 0x000094BD
		public string TrainningPlan
		{
			get
			{
				return this._trainningplan;
			}
			set
			{
				this._trainningplan = value;
			}
		}

		// Token: 0x17000781 RID: 1921
		// (get) Token: 0x06000F8C RID: 3980 RVA: 0x0000A4D7 File Offset: 0x000094D7
		// (set) Token: 0x06000F8B RID: 3979 RVA: 0x0000A4CE File Offset: 0x000094CE
		public int? TrainNum
		{
			get
			{
				return this._trainnum;
			}
			set
			{
				this._trainnum = value;
			}
		}

		// Token: 0x17000782 RID: 1922
		// (get) Token: 0x06000F8E RID: 3982 RVA: 0x0000A4E8 File Offset: 0x000094E8
		// (set) Token: 0x06000F8D RID: 3981 RVA: 0x0000A4DF File Offset: 0x000094DF
		public DateTime? TrainStartDate
		{
			get
			{
				return this._trainstartdate;
			}
			set
			{
				this._trainstartdate = value;
			}
		}

		// Token: 0x17000783 RID: 1923
		// (get) Token: 0x06000F90 RID: 3984 RVA: 0x0000A4F9 File Offset: 0x000094F9
		// (set) Token: 0x06000F8F RID: 3983 RVA: 0x0000A4F0 File Offset: 0x000094F0
		public DateTime? TrainEndDate
		{
			get
			{
				return this._trainenddate;
			}
			set
			{
				this._trainenddate = value;
			}
		}

		// Token: 0x17000784 RID: 1924
		// (get) Token: 0x06000F92 RID: 3986 RVA: 0x0000A50A File Offset: 0x0000950A
		// (set) Token: 0x06000F91 RID: 3985 RVA: 0x0000A501 File Offset: 0x00009501
		public bool? IsPublished
		{
			get
			{
				return this._ispublished;
			}
			set
			{
				this._ispublished = value;
			}
		}

		// Token: 0x17000785 RID: 1925
		// (get) Token: 0x06000F94 RID: 3988 RVA: 0x0000A51B File Offset: 0x0000951B
		// (set) Token: 0x06000F93 RID: 3987 RVA: 0x0000A512 File Offset: 0x00009512
		public DateTime? PublishDate
		{
			get
			{
				return this._publishdate;
			}
			set
			{
				this._publishdate = value;
			}
		}

		// Token: 0x17000786 RID: 1926
		// (get) Token: 0x06000F96 RID: 3990 RVA: 0x0000A52C File Offset: 0x0000952C
		// (set) Token: 0x06000F95 RID: 3989 RVA: 0x0000A523 File Offset: 0x00009523
		public string TrainningObject
		{
			get
			{
				return this._trainningobject;
			}
			set
			{
				this._trainningobject = value;
			}
		}

		// Token: 0x17000787 RID: 1927
		// (get) Token: 0x06000F98 RID: 3992 RVA: 0x0000A53D File Offset: 0x0000953D
		// (set) Token: 0x06000F97 RID: 3991 RVA: 0x0000A534 File Offset: 0x00009534
		public Guid MananerUserId
		{
			get
			{
				return this._mananeruserid;
			}
			set
			{
				this._mananeruserid = value;
			}
		}

		// Token: 0x17000788 RID: 1928
		// (get) Token: 0x06000F9A RID: 3994 RVA: 0x0000A54E File Offset: 0x0000954E
		// (set) Token: 0x06000F99 RID: 3993 RVA: 0x0000A545 File Offset: 0x00009545
		public Guid TrainUnitId
		{
			get
			{
				return this._trainunitid;
			}
			set
			{
				this._trainunitid = value;
			}
		}

		// Token: 0x17000789 RID: 1929
		// (get) Token: 0x06000F9C RID: 3996 RVA: 0x0000A55F File Offset: 0x0000955F
		// (set) Token: 0x06000F9B RID: 3995 RVA: 0x0000A556 File Offset: 0x00009556
		public string XuDuanId
		{
			get
			{
				return this._xuduanid;
			}
			set
			{
				this._xuduanid = value;
			}
		}

		// Token: 0x1700078A RID: 1930
		// (get) Token: 0x06000F9E RID: 3998 RVA: 0x0000A570 File Offset: 0x00009570
		// (set) Token: 0x06000F9D RID: 3997 RVA: 0x0000A567 File Offset: 0x00009567
		public string XueKeID
		{
			get
			{
				return this._xuekeid;
			}
			set
			{
				this._xuekeid = value;
			}
		}

		// Token: 0x1700078B RID: 1931
		// (get) Token: 0x06000FA0 RID: 4000 RVA: 0x0000A581 File Offset: 0x00009581
		// (set) Token: 0x06000F9F RID: 3999 RVA: 0x0000A578 File Offset: 0x00009578
		public bool? IsPassed
		{
			get
			{
				return this._ispassed;
			}
			set
			{
				this._ispassed = value;
			}
		}

		// Token: 0x1700078C RID: 1932
		// (get) Token: 0x06000FA2 RID: 4002 RVA: 0x0000A592 File Offset: 0x00009592
		// (set) Token: 0x06000FA1 RID: 4001 RVA: 0x0000A589 File Offset: 0x00009589
		public Guid PassBy
		{
			get
			{
				return this._passby;
			}
			set
			{
				this._passby = value;
			}
		}

		// Token: 0x1700078D RID: 1933
		// (get) Token: 0x06000FA4 RID: 4004 RVA: 0x0000A5A3 File Offset: 0x000095A3
		// (set) Token: 0x06000FA3 RID: 4003 RVA: 0x0000A59A File Offset: 0x0000959A
		public DateTime? PassTime
		{
			get
			{
				return this._passtime;
			}
			set
			{
				this._passtime = value;
			}
		}

		// Token: 0x1700078E RID: 1934
		// (get) Token: 0x06000FA6 RID: 4006 RVA: 0x0000A5B4 File Offset: 0x000095B4
		// (set) Token: 0x06000FA5 RID: 4005 RVA: 0x0000A5AB File Offset: 0x000095AB
		public bool? IsBixuan
		{
			get
			{
				return this._isbixuan;
			}
			set
			{
				this._isbixuan = value;
			}
		}

		// Token: 0x1700078F RID: 1935
		// (get) Token: 0x06000FA8 RID: 4008 RVA: 0x0000A5C5 File Offset: 0x000095C5
		// (set) Token: 0x06000FA7 RID: 4007 RVA: 0x0000A5BC File Offset: 0x000095BC
		public bool IsDoing
		{
			get
			{
				return this._isdoing;
			}
			set
			{
				this._isdoing = value;
			}
		}

		// Token: 0x17000790 RID: 1936
		// (get) Token: 0x06000FAA RID: 4010 RVA: 0x0000A5D6 File Offset: 0x000095D6
		// (set) Token: 0x06000FA9 RID: 4009 RVA: 0x0000A5CD File Offset: 0x000095CD
		public bool IsFinished
		{
			get
			{
				return this._isfinished;
			}
			set
			{
				this._isfinished = value;
			}
		}

		// Token: 0x17000791 RID: 1937
		// (get) Token: 0x06000FAC RID: 4012 RVA: 0x0000A5E7 File Offset: 0x000095E7
		// (set) Token: 0x06000FAB RID: 4011 RVA: 0x0000A5DE File Offset: 0x000095DE
		public string PictureUrl
		{
			get
			{
				return this._pictureurl;
			}
			set
			{
				this._pictureurl = value;
			}
		}

		// Token: 0x17000792 RID: 1938
		// (get) Token: 0x06000FAE RID: 4014 RVA: 0x0000A5F8 File Offset: 0x000095F8
		// (set) Token: 0x06000FAD RID: 4013 RVA: 0x0000A5EF File Offset: 0x000095EF
		public string ProjectContent
		{
			get
			{
				return this._projectcontent;
			}
			set
			{
				this._projectcontent = value;
			}
		}

		// Token: 0x17000793 RID: 1939
		// (get) Token: 0x06000FB0 RID: 4016 RVA: 0x0000A609 File Offset: 0x00009609
		// (set) Token: 0x06000FAF RID: 4015 RVA: 0x0000A600 File Offset: 0x00009600
		public string ProjectLink
		{
			get
			{
				return this._projectlink;
			}
			set
			{
				this._projectlink = value;
			}
		}

		// Token: 0x04000778 RID: 1912
		private int _columnid;

		// Token: 0x04000779 RID: 1913
		private string _projecttitle;

		// Token: 0x0400077A RID: 1914
		private string _projectno;

		// Token: 0x0400077B RID: 1915
		private string _projectxueshi;

		// Token: 0x0400077C RID: 1916
		private string _projectgoal;

		// Token: 0x0400077D RID: 1917
		private string _projectsummay;

		// Token: 0x0400077E RID: 1918
		private int? _parentid;

		// Token: 0x0400077F RID: 1919
		private string _columnpath;

		// Token: 0x04000780 RID: 1920
		private int? _columndepth;

		// Token: 0x04000781 RID: 1921
		private int? _columnorder;

		// Token: 0x04000782 RID: 1922
		private int? _childnum;

		// Token: 0x04000783 RID: 1923
		private DateTime? _createdate;

		// Token: 0x04000784 RID: 1924
		private Guid _userid;

		// Token: 0x04000785 RID: 1925
		private int? _projectlevel;

		// Token: 0x04000786 RID: 1926
		private string _areacolumnpath;

		// Token: 0x04000787 RID: 1927
		private int? _trainningstyle;

		// Token: 0x04000788 RID: 1928
		private string _trainningnote;

		// Token: 0x04000789 RID: 1929
		private string _trainning;

		// Token: 0x0400078A RID: 1930
		private string _trainningplan;

		// Token: 0x0400078B RID: 1931
		private int? _trainnum;

		// Token: 0x0400078C RID: 1932
		private DateTime? _trainstartdate;

		// Token: 0x0400078D RID: 1933
		private DateTime? _trainenddate;

		// Token: 0x0400078E RID: 1934
		private bool? _ispublished = new bool?(false);

		// Token: 0x0400078F RID: 1935
		private DateTime? _publishdate;

		// Token: 0x04000790 RID: 1936
		private string _trainningobject;

		// Token: 0x04000791 RID: 1937
		private Guid _mananeruserid;

		// Token: 0x04000792 RID: 1938
		private Guid _trainunitid;

		// Token: 0x04000793 RID: 1939
		private string _xuduanid;

		// Token: 0x04000794 RID: 1940
		private string _xuekeid;

		// Token: 0x04000795 RID: 1941
		private bool? _ispassed = new bool?(false);

		// Token: 0x04000796 RID: 1942
		private Guid _passby;

		// Token: 0x04000797 RID: 1943
		private DateTime? _passtime;

		// Token: 0x04000798 RID: 1944
		private bool? _isbixuan = new bool?(false);

		// Token: 0x04000799 RID: 1945
		private bool _isdoing;

		// Token: 0x0400079A RID: 1946
		private bool _isfinished;

		// Token: 0x0400079B RID: 1947
		private string _pictureurl;

		// Token: 0x0400079C RID: 1948
		private string _projectcontent;

		// Token: 0x0400079D RID: 1949
		private string _projectlink;
	}
}
