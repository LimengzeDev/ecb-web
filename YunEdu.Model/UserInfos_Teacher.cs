using System;

namespace YunEdu.Model
{
	// Token: 0x020000A0 RID: 160
	[Serializable]
	public class UserInfos_Teacher
	{
		// Token: 0x170008ED RID: 2285
		// (get) Token: 0x06001279 RID: 4729 RVA: 0x0000BE44 File Offset: 0x0000AE44
		// (set) Token: 0x06001278 RID: 4728 RVA: 0x0000BE3B File Offset: 0x0000AE3B
		public Guid UserID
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

		// Token: 0x170008EE RID: 2286
		// (get) Token: 0x0600127B RID: 4731 RVA: 0x0000BE55 File Offset: 0x0000AE55
		// (set) Token: 0x0600127A RID: 4730 RVA: 0x0000BE4C File Offset: 0x0000AE4C
		public bool IsGetZGZ
		{
			get
			{
				return this._isgetzgz;
			}
			set
			{
				this._isgetzgz = value;
			}
		}

		// Token: 0x170008EF RID: 2287
		// (get) Token: 0x0600127D RID: 4733 RVA: 0x0000BE66 File Offset: 0x0000AE66
		// (set) Token: 0x0600127C RID: 4732 RVA: 0x0000BE5D File Offset: 0x0000AE5D
		public string GetZGZTime
		{
			get
			{
				return this._getzgztime;
			}
			set
			{
				this._getzgztime = value;
			}
		}

		// Token: 0x170008F0 RID: 2288
		// (get) Token: 0x0600127F RID: 4735 RVA: 0x0000BE77 File Offset: 0x0000AE77
		// (set) Token: 0x0600127E RID: 4734 RVA: 0x0000BE6E File Offset: 0x0000AE6E
		public string ZGZNo
		{
			get
			{
				return this._zgzno;
			}
			set
			{
				this._zgzno = value;
			}
		}

		// Token: 0x170008F1 RID: 2289
		// (get) Token: 0x06001281 RID: 4737 RVA: 0x0000BE88 File Offset: 0x0000AE88
		// (set) Token: 0x06001280 RID: 4736 RVA: 0x0000BE7F File Offset: 0x0000AE7F
		public bool IsHeadteacher
		{
			get
			{
				return this._isheadteacher;
			}
			set
			{
				this._isheadteacher = value;
			}
		}

		// Token: 0x170008F2 RID: 2290
		// (get) Token: 0x06001283 RID: 4739 RVA: 0x0000BE99 File Offset: 0x0000AE99
		// (set) Token: 0x06001282 RID: 4738 RVA: 0x0000BE90 File Offset: 0x0000AE90
		public DateTime? AsHeadteacherTime
		{
			get
			{
				return this._asheadteachertime;
			}
			set
			{
				this._asheadteachertime = value;
			}
		}

		// Token: 0x170008F3 RID: 2291
		// (get) Token: 0x06001285 RID: 4741 RVA: 0x0000BEAA File Offset: 0x0000AEAA
		// (set) Token: 0x06001284 RID: 4740 RVA: 0x0000BEA1 File Offset: 0x0000AEA1
		public bool IsSuperTeacher
		{
			get
			{
				return this._issuperteacher;
			}
			set
			{
				this._issuperteacher = value;
			}
		}

		// Token: 0x170008F4 RID: 2292
		// (get) Token: 0x06001287 RID: 4743 RVA: 0x0000BEBB File Offset: 0x0000AEBB
		// (set) Token: 0x06001286 RID: 4742 RVA: 0x0000BEB2 File Offset: 0x0000AEB2
		public DateTime? AsSuperTeacherTime
		{
			get
			{
				return this._assuperteachertime;
			}
			set
			{
				this._assuperteachertime = value;
			}
		}

		// Token: 0x170008F5 RID: 2293
		// (get) Token: 0x06001289 RID: 4745 RVA: 0x0000BECC File Offset: 0x0000AECC
		// (set) Token: 0x06001288 RID: 4744 RVA: 0x0000BEC3 File Offset: 0x0000AEC3
		public string CurrentTeachingPeriod
		{
			get
			{
				return this._currentteachingperiod;
			}
			set
			{
				this._currentteachingperiod = value;
			}
		}

		// Token: 0x170008F6 RID: 2294
		// (get) Token: 0x0600128B RID: 4747 RVA: 0x0000BEDD File Offset: 0x0000AEDD
		// (set) Token: 0x0600128A RID: 4746 RVA: 0x0000BED4 File Offset: 0x0000AED4
		public string MainTeachingSubject
		{
			get
			{
				return this._mainteachingsubject;
			}
			set
			{
				this._mainteachingsubject = value;
			}
		}

		// Token: 0x170008F7 RID: 2295
		// (get) Token: 0x0600128D RID: 4749 RVA: 0x0000BEEE File Offset: 0x0000AEEE
		// (set) Token: 0x0600128C RID: 4748 RVA: 0x0000BEE5 File Offset: 0x0000AEE5
		public string OtherTeachingSubject
		{
			get
			{
				return this._otherteachingsubject;
			}
			set
			{
				this._otherteachingsubject = value;
			}
		}

		// Token: 0x170008F8 RID: 2296
		// (get) Token: 0x0600128F RID: 4751 RVA: 0x0000BEFF File Offset: 0x0000AEFF
		// (set) Token: 0x0600128E RID: 4750 RVA: 0x0000BEF6 File Offset: 0x0000AEF6
		public int JobTitleID
		{
			get
			{
				return this._jobtitleid;
			}
			set
			{
				this._jobtitleid = value;
			}
		}

		// Token: 0x170008F9 RID: 2297
		// (get) Token: 0x06001291 RID: 4753 RVA: 0x0000BF10 File Offset: 0x0000AF10
		// (set) Token: 0x06001290 RID: 4752 RVA: 0x0000BF07 File Offset: 0x0000AF07
		public DateTime? JobEmployTime
		{
			get
			{
				return this._jobemploytime;
			}
			set
			{
				this._jobemploytime = value;
			}
		}

		// Token: 0x170008FA RID: 2298
		// (get) Token: 0x06001293 RID: 4755 RVA: 0x0000BF21 File Offset: 0x0000AF21
		// (set) Token: 0x06001292 RID: 4754 RVA: 0x0000BF18 File Offset: 0x0000AF18
		public string ComputerRank
		{
			get
			{
				return this._computerrank;
			}
			set
			{
				this._computerrank = value;
			}
		}

		// Token: 0x170008FB RID: 2299
		// (get) Token: 0x06001295 RID: 4757 RVA: 0x0000BF32 File Offset: 0x0000AF32
		// (set) Token: 0x06001294 RID: 4756 RVA: 0x0000BF29 File Offset: 0x0000AF29
		public bool IsDelete
		{
			get
			{
				return this._isdelete;
			}
			set
			{
				this._isdelete = value;
			}
		}

		// Token: 0x170008FC RID: 2300
		// (get) Token: 0x06001297 RID: 4759 RVA: 0x0000BF43 File Offset: 0x0000AF43
		// (set) Token: 0x06001296 RID: 4758 RVA: 0x0000BF3A File Offset: 0x0000AF3A
		public Guid LastEditBy
		{
			get
			{
				return this._lasteditby;
			}
			set
			{
				this._lasteditby = value;
			}
		}

		// Token: 0x170008FD RID: 2301
		// (get) Token: 0x06001299 RID: 4761 RVA: 0x0000BF54 File Offset: 0x0000AF54
		// (set) Token: 0x06001298 RID: 4760 RVA: 0x0000BF4B File Offset: 0x0000AF4B
		public DateTime LastEditDate
		{
			get
			{
				return this._lasteditdate;
			}
			set
			{
				this._lasteditdate = value;
			}
		}

		// Token: 0x170008FE RID: 2302
		// (get) Token: 0x0600129B RID: 4763 RVA: 0x0000BF65 File Offset: 0x0000AF65
		// (set) Token: 0x0600129A RID: 4762 RVA: 0x0000BF5C File Offset: 0x0000AF5C
		public int? PinJobTtileId
		{
			get
			{
				return this._pinjobttileid;
			}
			set
			{
				this._pinjobttileid = value;
			}
		}

		// Token: 0x170008FF RID: 2303
		// (get) Token: 0x0600129D RID: 4765 RVA: 0x0000BF76 File Offset: 0x0000AF76
		// (set) Token: 0x0600129C RID: 4764 RVA: 0x0000BF6D File Offset: 0x0000AF6D
		public DateTime? JobTitleTime
		{
			get
			{
				return this._jobtitletime;
			}
			set
			{
				this._jobtitletime = value;
			}
		}

		// Token: 0x17000900 RID: 2304
		// (get) Token: 0x0600129F RID: 4767 RVA: 0x0000BF87 File Offset: 0x0000AF87
		// (set) Token: 0x0600129E RID: 4766 RVA: 0x0000BF7E File Offset: 0x0000AF7E
		public DateTime? PinJobTitleTime
		{
			get
			{
				return this._pinjobtitletime;
			}
			set
			{
				this._pinjobtitletime = value;
			}
		}

		// Token: 0x04000904 RID: 2308
		private Guid _userid;

		// Token: 0x04000905 RID: 2309
		private bool _isgetzgz;

		// Token: 0x04000906 RID: 2310
		private string _getzgztime;

		// Token: 0x04000907 RID: 2311
		private string _zgzno;

		// Token: 0x04000908 RID: 2312
		private bool _isheadteacher;

		// Token: 0x04000909 RID: 2313
		private DateTime? _asheadteachertime;

		// Token: 0x0400090A RID: 2314
		private bool _issuperteacher;

		// Token: 0x0400090B RID: 2315
		private DateTime? _assuperteachertime;

		// Token: 0x0400090C RID: 2316
		private string _currentteachingperiod;

		// Token: 0x0400090D RID: 2317
		private string _mainteachingsubject;

		// Token: 0x0400090E RID: 2318
		private string _otherteachingsubject;

		// Token: 0x0400090F RID: 2319
		private int _jobtitleid;

		// Token: 0x04000910 RID: 2320
		private DateTime? _jobemploytime;

		// Token: 0x04000911 RID: 2321
		private string _computerrank;

		// Token: 0x04000912 RID: 2322
		private bool _isdelete;

		// Token: 0x04000913 RID: 2323
		private Guid _lasteditby;

		// Token: 0x04000914 RID: 2324
		private DateTime _lasteditdate = DateTime.Now;

		// Token: 0x04000915 RID: 2325
		private int? _pinjobttileid;

		// Token: 0x04000916 RID: 2326
		private DateTime? _jobtitletime;

		// Token: 0x04000917 RID: 2327
		private DateTime? _pinjobtitletime;
	}
}
