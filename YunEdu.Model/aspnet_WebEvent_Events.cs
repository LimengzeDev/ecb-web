using System;

namespace YunEdu.Model
{
	// Token: 0x02000080 RID: 128
	[Serializable]
	public class aspnet_WebEvent_Events
	{
		// Token: 0x170006BC RID: 1724
		// (get) Token: 0x06000DF7 RID: 3575 RVA: 0x00009723 File Offset: 0x00008723
		// (set) Token: 0x06000DF6 RID: 3574 RVA: 0x0000971A File Offset: 0x0000871A
		public string EventId
		{
			get
			{
				return this._eventid;
			}
			set
			{
				this._eventid = value;
			}
		}

		// Token: 0x170006BD RID: 1725
		// (get) Token: 0x06000DF9 RID: 3577 RVA: 0x00009734 File Offset: 0x00008734
		// (set) Token: 0x06000DF8 RID: 3576 RVA: 0x0000972B File Offset: 0x0000872B
		public DateTime EventTimeUtc
		{
			get
			{
				return this._eventtimeutc;
			}
			set
			{
				this._eventtimeutc = value;
			}
		}

		// Token: 0x170006BE RID: 1726
		// (get) Token: 0x06000DFB RID: 3579 RVA: 0x00009745 File Offset: 0x00008745
		// (set) Token: 0x06000DFA RID: 3578 RVA: 0x0000973C File Offset: 0x0000873C
		public DateTime EventTime
		{
			get
			{
				return this._eventtime;
			}
			set
			{
				this._eventtime = value;
			}
		}

		// Token: 0x170006BF RID: 1727
		// (get) Token: 0x06000DFD RID: 3581 RVA: 0x00009756 File Offset: 0x00008756
		// (set) Token: 0x06000DFC RID: 3580 RVA: 0x0000974D File Offset: 0x0000874D
		public string EventType
		{
			get
			{
				return this._eventtype;
			}
			set
			{
				this._eventtype = value;
			}
		}

		// Token: 0x170006C0 RID: 1728
		// (get) Token: 0x06000DFF RID: 3583 RVA: 0x00009767 File Offset: 0x00008767
		// (set) Token: 0x06000DFE RID: 3582 RVA: 0x0000975E File Offset: 0x0000875E
		public decimal EventSequence
		{
			get
			{
				return this._eventsequence;
			}
			set
			{
				this._eventsequence = value;
			}
		}

		// Token: 0x170006C1 RID: 1729
		// (get) Token: 0x06000E01 RID: 3585 RVA: 0x00009778 File Offset: 0x00008778
		// (set) Token: 0x06000E00 RID: 3584 RVA: 0x0000976F File Offset: 0x0000876F
		public decimal EventOccurrence
		{
			get
			{
				return this._eventoccurrence;
			}
			set
			{
				this._eventoccurrence = value;
			}
		}

		// Token: 0x170006C2 RID: 1730
		// (get) Token: 0x06000E03 RID: 3587 RVA: 0x00009789 File Offset: 0x00008789
		// (set) Token: 0x06000E02 RID: 3586 RVA: 0x00009780 File Offset: 0x00008780
		public int EventCode
		{
			get
			{
				return this._eventcode;
			}
			set
			{
				this._eventcode = value;
			}
		}

		// Token: 0x170006C3 RID: 1731
		// (get) Token: 0x06000E05 RID: 3589 RVA: 0x0000979A File Offset: 0x0000879A
		// (set) Token: 0x06000E04 RID: 3588 RVA: 0x00009791 File Offset: 0x00008791
		public int EventDetailCode
		{
			get
			{
				return this._eventdetailcode;
			}
			set
			{
				this._eventdetailcode = value;
			}
		}

		// Token: 0x170006C4 RID: 1732
		// (get) Token: 0x06000E07 RID: 3591 RVA: 0x000097AB File Offset: 0x000087AB
		// (set) Token: 0x06000E06 RID: 3590 RVA: 0x000097A2 File Offset: 0x000087A2
		public string Message
		{
			get
			{
				return this._message;
			}
			set
			{
				this._message = value;
			}
		}

		// Token: 0x170006C5 RID: 1733
		// (get) Token: 0x06000E09 RID: 3593 RVA: 0x000097BC File Offset: 0x000087BC
		// (set) Token: 0x06000E08 RID: 3592 RVA: 0x000097B3 File Offset: 0x000087B3
		public string ApplicationPath
		{
			get
			{
				return this._applicationpath;
			}
			set
			{
				this._applicationpath = value;
			}
		}

		// Token: 0x170006C6 RID: 1734
		// (get) Token: 0x06000E0B RID: 3595 RVA: 0x000097CD File Offset: 0x000087CD
		// (set) Token: 0x06000E0A RID: 3594 RVA: 0x000097C4 File Offset: 0x000087C4
		public string ApplicationVirtualPath
		{
			get
			{
				return this._applicationvirtualpath;
			}
			set
			{
				this._applicationvirtualpath = value;
			}
		}

		// Token: 0x170006C7 RID: 1735
		// (get) Token: 0x06000E0D RID: 3597 RVA: 0x000097DE File Offset: 0x000087DE
		// (set) Token: 0x06000E0C RID: 3596 RVA: 0x000097D5 File Offset: 0x000087D5
		public string MachineName
		{
			get
			{
				return this._machinename;
			}
			set
			{
				this._machinename = value;
			}
		}

		// Token: 0x170006C8 RID: 1736
		// (get) Token: 0x06000E0F RID: 3599 RVA: 0x000097EF File Offset: 0x000087EF
		// (set) Token: 0x06000E0E RID: 3598 RVA: 0x000097E6 File Offset: 0x000087E6
		public string RequestUrl
		{
			get
			{
				return this._requesturl;
			}
			set
			{
				this._requesturl = value;
			}
		}

		// Token: 0x170006C9 RID: 1737
		// (get) Token: 0x06000E11 RID: 3601 RVA: 0x00009800 File Offset: 0x00008800
		// (set) Token: 0x06000E10 RID: 3600 RVA: 0x000097F7 File Offset: 0x000087F7
		public string ExceptionType
		{
			get
			{
				return this._exceptiontype;
			}
			set
			{
				this._exceptiontype = value;
			}
		}

		// Token: 0x170006CA RID: 1738
		// (get) Token: 0x06000E13 RID: 3603 RVA: 0x00009811 File Offset: 0x00008811
		// (set) Token: 0x06000E12 RID: 3602 RVA: 0x00009808 File Offset: 0x00008808
		public string Details
		{
			get
			{
				return this._details;
			}
			set
			{
				this._details = value;
			}
		}

		// Token: 0x040006D0 RID: 1744
		private string _eventid;

		// Token: 0x040006D1 RID: 1745
		private DateTime _eventtimeutc;

		// Token: 0x040006D2 RID: 1746
		private DateTime _eventtime;

		// Token: 0x040006D3 RID: 1747
		private string _eventtype;

		// Token: 0x040006D4 RID: 1748
		private decimal _eventsequence;

		// Token: 0x040006D5 RID: 1749
		private decimal _eventoccurrence;

		// Token: 0x040006D6 RID: 1750
		private int _eventcode;

		// Token: 0x040006D7 RID: 1751
		private int _eventdetailcode;

		// Token: 0x040006D8 RID: 1752
		private string _message;

		// Token: 0x040006D9 RID: 1753
		private string _applicationpath;

		// Token: 0x040006DA RID: 1754
		private string _applicationvirtualpath;

		// Token: 0x040006DB RID: 1755
		private string _machinename;

		// Token: 0x040006DC RID: 1756
		private string _requesturl;

		// Token: 0x040006DD RID: 1757
		private string _exceptiontype;

		// Token: 0x040006DE RID: 1758
		private string _details;
	}
}
