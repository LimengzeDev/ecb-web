using System;

namespace OA.Model
{
	// Token: 0x0200000F RID: 15
	[Serializable]
	public class aspnet_WebEvent_Events
	{
		// Token: 0x1700005F RID: 95
		// (get) Token: 0x060000CC RID: 204 RVA: 0x0000273E File Offset: 0x0000093E
		// (set) Token: 0x060000CB RID: 203 RVA: 0x00002735 File Offset: 0x00000935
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

		// Token: 0x17000060 RID: 96
		// (get) Token: 0x060000CE RID: 206 RVA: 0x0000274F File Offset: 0x0000094F
		// (set) Token: 0x060000CD RID: 205 RVA: 0x00002746 File Offset: 0x00000946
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

		// Token: 0x17000061 RID: 97
		// (get) Token: 0x060000D0 RID: 208 RVA: 0x00002760 File Offset: 0x00000960
		// (set) Token: 0x060000CF RID: 207 RVA: 0x00002757 File Offset: 0x00000957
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

		// Token: 0x17000062 RID: 98
		// (get) Token: 0x060000D2 RID: 210 RVA: 0x00002771 File Offset: 0x00000971
		// (set) Token: 0x060000D1 RID: 209 RVA: 0x00002768 File Offset: 0x00000968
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

		// Token: 0x17000063 RID: 99
		// (get) Token: 0x060000D4 RID: 212 RVA: 0x00002782 File Offset: 0x00000982
		// (set) Token: 0x060000D3 RID: 211 RVA: 0x00002779 File Offset: 0x00000979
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

		// Token: 0x17000064 RID: 100
		// (get) Token: 0x060000D6 RID: 214 RVA: 0x00002793 File Offset: 0x00000993
		// (set) Token: 0x060000D5 RID: 213 RVA: 0x0000278A File Offset: 0x0000098A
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

		// Token: 0x17000065 RID: 101
		// (get) Token: 0x060000D8 RID: 216 RVA: 0x000027A4 File Offset: 0x000009A4
		// (set) Token: 0x060000D7 RID: 215 RVA: 0x0000279B File Offset: 0x0000099B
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

		// Token: 0x17000066 RID: 102
		// (get) Token: 0x060000DA RID: 218 RVA: 0x000027B5 File Offset: 0x000009B5
		// (set) Token: 0x060000D9 RID: 217 RVA: 0x000027AC File Offset: 0x000009AC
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

		// Token: 0x17000067 RID: 103
		// (get) Token: 0x060000DC RID: 220 RVA: 0x000027C6 File Offset: 0x000009C6
		// (set) Token: 0x060000DB RID: 219 RVA: 0x000027BD File Offset: 0x000009BD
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

		// Token: 0x17000068 RID: 104
		// (get) Token: 0x060000DE RID: 222 RVA: 0x000027D7 File Offset: 0x000009D7
		// (set) Token: 0x060000DD RID: 221 RVA: 0x000027CE File Offset: 0x000009CE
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

		// Token: 0x17000069 RID: 105
		// (get) Token: 0x060000E0 RID: 224 RVA: 0x000027E8 File Offset: 0x000009E8
		// (set) Token: 0x060000DF RID: 223 RVA: 0x000027DF File Offset: 0x000009DF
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

		// Token: 0x1700006A RID: 106
		// (get) Token: 0x060000E2 RID: 226 RVA: 0x000027F9 File Offset: 0x000009F9
		// (set) Token: 0x060000E1 RID: 225 RVA: 0x000027F0 File Offset: 0x000009F0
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

		// Token: 0x1700006B RID: 107
		// (get) Token: 0x060000E4 RID: 228 RVA: 0x0000280A File Offset: 0x00000A0A
		// (set) Token: 0x060000E3 RID: 227 RVA: 0x00002801 File Offset: 0x00000A01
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

		// Token: 0x1700006C RID: 108
		// (get) Token: 0x060000E6 RID: 230 RVA: 0x0000281B File Offset: 0x00000A1B
		// (set) Token: 0x060000E5 RID: 229 RVA: 0x00002812 File Offset: 0x00000A12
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

		// Token: 0x1700006D RID: 109
		// (get) Token: 0x060000E8 RID: 232 RVA: 0x0000282C File Offset: 0x00000A2C
		// (set) Token: 0x060000E7 RID: 231 RVA: 0x00002823 File Offset: 0x00000A23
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

		// Token: 0x0400005F RID: 95
		private string _eventid;

		// Token: 0x04000060 RID: 96
		private DateTime _eventtimeutc;

		// Token: 0x04000061 RID: 97
		private DateTime _eventtime;

		// Token: 0x04000062 RID: 98
		private string _eventtype;

		// Token: 0x04000063 RID: 99
		private decimal _eventsequence;

		// Token: 0x04000064 RID: 100
		private decimal _eventoccurrence;

		// Token: 0x04000065 RID: 101
		private int _eventcode;

		// Token: 0x04000066 RID: 102
		private int _eventdetailcode;

		// Token: 0x04000067 RID: 103
		private string _message;

		// Token: 0x04000068 RID: 104
		private string _applicationpath;

		// Token: 0x04000069 RID: 105
		private string _applicationvirtualpath;

		// Token: 0x0400006A RID: 106
		private string _machinename;

		// Token: 0x0400006B RID: 107
		private string _requesturl;

		// Token: 0x0400006C RID: 108
		private string _exceptiontype;

		// Token: 0x0400006D RID: 109
		private string _details;
	}
}
