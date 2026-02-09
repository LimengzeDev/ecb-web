using System;

namespace OA.Model
{
	// Token: 0x02000038 RID: 56
	[Serializable]
	public class OA_Appointment
	{
		// Token: 0x1700025B RID: 603
		// (get) Token: 0x060004ED RID: 1261 RVA: 0x00004A76 File Offset: 0x00002C76
		// (set) Token: 0x060004EC RID: 1260 RVA: 0x00004A6D File Offset: 0x00002C6D
		public int AppointmentID
		{
			get
			{
				return this._appointmentid;
			}
			set
			{
				this._appointmentid = value;
			}
		}

		// Token: 0x1700025C RID: 604
		// (get) Token: 0x060004EF RID: 1263 RVA: 0x00004A87 File Offset: 0x00002C87
		// (set) Token: 0x060004EE RID: 1262 RVA: 0x00004A7E File Offset: 0x00002C7E
		public int? LabID
		{
			get
			{
				return this._labid;
			}
			set
			{
				this._labid = value;
			}
		}

		// Token: 0x1700025D RID: 605
		// (get) Token: 0x060004F1 RID: 1265 RVA: 0x00004A98 File Offset: 0x00002C98
		// (set) Token: 0x060004F0 RID: 1264 RVA: 0x00004A8F File Offset: 0x00002C8F
		public string AppointmentName
		{
			get
			{
				return this._appointmentname;
			}
			set
			{
				this._appointmentname = value;
			}
		}

		// Token: 0x1700025E RID: 606
		// (get) Token: 0x060004F3 RID: 1267 RVA: 0x00004AA9 File Offset: 0x00002CA9
		// (set) Token: 0x060004F2 RID: 1266 RVA: 0x00004AA0 File Offset: 0x00002CA0
		public DateTime? BeginTime
		{
			get
			{
				return this._begintime;
			}
			set
			{
				this._begintime = value;
			}
		}

		// Token: 0x1700025F RID: 607
		// (get) Token: 0x060004F5 RID: 1269 RVA: 0x00004ABA File Offset: 0x00002CBA
		// (set) Token: 0x060004F4 RID: 1268 RVA: 0x00004AB1 File Offset: 0x00002CB1
		public DateTime? EndTime
		{
			get
			{
				return this._endtime;
			}
			set
			{
				this._endtime = value;
			}
		}

		// Token: 0x17000260 RID: 608
		// (get) Token: 0x060004F7 RID: 1271 RVA: 0x00004ACB File Offset: 0x00002CCB
		// (set) Token: 0x060004F6 RID: 1270 RVA: 0x00004AC2 File Offset: 0x00002CC2
		public string AppointmentContent
		{
			get
			{
				return this._appointmentcontent;
			}
			set
			{
				this._appointmentcontent = value;
			}
		}

		// Token: 0x17000261 RID: 609
		// (get) Token: 0x060004F9 RID: 1273 RVA: 0x00004ADC File Offset: 0x00002CDC
		// (set) Token: 0x060004F8 RID: 1272 RVA: 0x00004AD3 File Offset: 0x00002CD3
		public Guid AppointmentUser
		{
			get
			{
				return this._appointmentuser;
			}
			set
			{
				this._appointmentuser = value;
			}
		}

		// Token: 0x17000262 RID: 610
		// (get) Token: 0x060004FB RID: 1275 RVA: 0x00004AED File Offset: 0x00002CED
		// (set) Token: 0x060004FA RID: 1274 RVA: 0x00004AE4 File Offset: 0x00002CE4
		public DateTime? AppointmentTime
		{
			get
			{
				return this._appointmenttime;
			}
			set
			{
				this._appointmenttime = value;
			}
		}

		// Token: 0x17000263 RID: 611
		// (get) Token: 0x060004FD RID: 1277 RVA: 0x00004AFE File Offset: 0x00002CFE
		// (set) Token: 0x060004FC RID: 1276 RVA: 0x00004AF5 File Offset: 0x00002CF5
		public bool IsCheck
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

		// Token: 0x17000264 RID: 612
		// (get) Token: 0x060004FF RID: 1279 RVA: 0x00004B0F File Offset: 0x00002D0F
		// (set) Token: 0x060004FE RID: 1278 RVA: 0x00004B06 File Offset: 0x00002D06
		public Guid CheckUser
		{
			get
			{
				return this._checkuser;
			}
			set
			{
				this._checkuser = value;
			}
		}

		// Token: 0x17000265 RID: 613
		// (get) Token: 0x06000501 RID: 1281 RVA: 0x00004B20 File Offset: 0x00002D20
		// (set) Token: 0x06000500 RID: 1280 RVA: 0x00004B17 File Offset: 0x00002D17
		public DateTime? CheckTime
		{
			get
			{
				return this._checktime;
			}
			set
			{
				this._checktime = value;
			}
		}

		// Token: 0x17000266 RID: 614
		// (get) Token: 0x06000503 RID: 1283 RVA: 0x00004B31 File Offset: 0x00002D31
		// (set) Token: 0x06000502 RID: 1282 RVA: 0x00004B28 File Offset: 0x00002D28
		public bool IsOver
		{
			get
			{
				return this._isover;
			}
			set
			{
				this._isover = value;
			}
		}

		// Token: 0x0400025B RID: 603
		private int _appointmentid;

		// Token: 0x0400025C RID: 604
		private int? _labid;

		// Token: 0x0400025D RID: 605
		private string _appointmentname;

		// Token: 0x0400025E RID: 606
		private DateTime? _begintime;

		// Token: 0x0400025F RID: 607
		private DateTime? _endtime;

		// Token: 0x04000260 RID: 608
		private string _appointmentcontent;

		// Token: 0x04000261 RID: 609
		private Guid _appointmentuser;

		// Token: 0x04000262 RID: 610
		private DateTime? _appointmenttime;

		// Token: 0x04000263 RID: 611
		private bool _ischeck;

		// Token: 0x04000264 RID: 612
		private Guid _checkuser;

		// Token: 0x04000265 RID: 613
		private DateTime? _checktime;

		// Token: 0x04000266 RID: 614
		private bool _isover;
	}
}
