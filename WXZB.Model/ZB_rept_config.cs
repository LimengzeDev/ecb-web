using System;

namespace WXZB.Model
{
	// Token: 0x02000019 RID: 25
	[Serializable]
	public class ZB_rept_config
	{
		// Token: 0x1700011C RID: 284
		// (get) Token: 0x06000250 RID: 592 RVA: 0x00004914 File Offset: 0x00002B14
		// (set) Token: 0x0600024F RID: 591 RVA: 0x00004909 File Offset: 0x00002B09
		public Guid Id
		{
			get
			{
				return this._id;
			}
			set
			{
				this._id = value;
			}
		}

		// Token: 0x1700011D RID: 285
		// (get) Token: 0x06000252 RID: 594 RVA: 0x00004938 File Offset: 0x00002B38
		// (set) Token: 0x06000251 RID: 593 RVA: 0x0000492C File Offset: 0x00002B2C
		public int? StudentAmount
		{
			get
			{
				return this._studentamount;
			}
			set
			{
				this._studentamount = value;
			}
		}

		// Token: 0x1700011E RID: 286
		// (get) Token: 0x06000254 RID: 596 RVA: 0x0000495C File Offset: 0x00002B5C
		// (set) Token: 0x06000253 RID: 595 RVA: 0x00004950 File Offset: 0x00002B50
		public int? MajorTeacherAmount
		{
			get
			{
				return this._majorteacheramount;
			}
			set
			{
				this._majorteacheramount = value;
			}
		}

		// Token: 0x1700011F RID: 287
		// (get) Token: 0x06000256 RID: 598 RVA: 0x00004980 File Offset: 0x00002B80
		// (set) Token: 0x06000255 RID: 597 RVA: 0x00004974 File Offset: 0x00002B74
		public int? ClassAmount
		{
			get
			{
				return this._classamount;
			}
			set
			{
				this._classamount = value;
			}
		}

		// Token: 0x17000120 RID: 288
		// (get) Token: 0x06000258 RID: 600 RVA: 0x000049A4 File Offset: 0x00002BA4
		// (set) Token: 0x06000257 RID: 599 RVA: 0x00004998 File Offset: 0x00002B98
		public int? ClassroomAmount
		{
			get
			{
				return this._classroomamount;
			}
			set
			{
				this._classroomamount = value;
			}
		}

		// Token: 0x17000121 RID: 289
		// (get) Token: 0x0600025A RID: 602 RVA: 0x000049C8 File Offset: 0x00002BC8
		// (set) Token: 0x06000259 RID: 601 RVA: 0x000049BC File Offset: 0x00002BBC
		public int? NetworkFacility
		{
			get
			{
				return this._networkfacility;
			}
			set
			{
				this._networkfacility = value;
			}
		}

		// Token: 0x17000122 RID: 290
		// (get) Token: 0x0600025C RID: 604 RVA: 0x000049EC File Offset: 0x00002BEC
		// (set) Token: 0x0600025B RID: 603 RVA: 0x000049E0 File Offset: 0x00002BE0
		public int? MultimediaFacility
		{
			get
			{
				return this._multimediafacility;
			}
			set
			{
				this._multimediafacility = value;
			}
		}

		// Token: 0x17000123 RID: 291
		// (get) Token: 0x0600025E RID: 606 RVA: 0x00004A10 File Offset: 0x00002C10
		// (set) Token: 0x0600025D RID: 605 RVA: 0x00004A04 File Offset: 0x00002C04
		public int? SubjectAmount
		{
			get
			{
				return this._subjectamount;
			}
			set
			{
				this._subjectamount = value;
			}
		}

		// Token: 0x17000124 RID: 292
		// (get) Token: 0x06000260 RID: 608 RVA: 0x00004A34 File Offset: 0x00002C34
		// (set) Token: 0x0600025F RID: 607 RVA: 0x00004A28 File Offset: 0x00002C28
		public int? GradeClassAmount
		{
			get
			{
				return this._gradeclassamount;
			}
			set
			{
				this._gradeclassamount = value;
			}
		}

		// Token: 0x17000125 RID: 293
		// (get) Token: 0x06000262 RID: 610 RVA: 0x00004A58 File Offset: 0x00002C58
		// (set) Token: 0x06000261 RID: 609 RVA: 0x00004A4C File Offset: 0x00002C4C
		public int? CEMTeacherAmount
		{
			get
			{
				return this._cemteacheramount;
			}
			set
			{
				this._cemteacheramount = value;
			}
		}

		// Token: 0x17000126 RID: 294
		// (get) Token: 0x06000264 RID: 612 RVA: 0x00004A7C File Offset: 0x00002C7C
		// (set) Token: 0x06000263 RID: 611 RVA: 0x00004A70 File Offset: 0x00002C70
		public int? TotalTeacherAmount
		{
			get
			{
				return this._totalteacheramount;
			}
			set
			{
				this._totalteacheramount = value;
			}
		}

		// Token: 0x17000127 RID: 295
		// (get) Token: 0x06000266 RID: 614 RVA: 0x00004AA0 File Offset: 0x00002CA0
		// (set) Token: 0x06000265 RID: 613 RVA: 0x00004A94 File Offset: 0x00002C94
		public int? ColumnId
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

		// Token: 0x17000128 RID: 296
		// (get) Token: 0x06000268 RID: 616 RVA: 0x00004AC4 File Offset: 0x00002CC4
		// (set) Token: 0x06000267 RID: 615 RVA: 0x00004AB8 File Offset: 0x00002CB8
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

		// Token: 0x17000129 RID: 297
		// (get) Token: 0x0600026A RID: 618 RVA: 0x00004AE8 File Offset: 0x00002CE8
		// (set) Token: 0x06000269 RID: 617 RVA: 0x00004ADC File Offset: 0x00002CDC
		public string EduStageCode
		{
			get
			{
				return this._EduStageCode;
			}
			set
			{
				this._EduStageCode = value;
			}
		}

		// Token: 0x0400011F RID: 287
		private Guid _id;

		// Token: 0x04000120 RID: 288
		private int? _studentamount;

		// Token: 0x04000121 RID: 289
		private int? _majorteacheramount;

		// Token: 0x04000122 RID: 290
		private int? _classamount;

		// Token: 0x04000123 RID: 291
		private int? _classroomamount;

		// Token: 0x04000124 RID: 292
		private int? _networkfacility;

		// Token: 0x04000125 RID: 293
		private int? _multimediafacility;

		// Token: 0x04000126 RID: 294
		private int? _subjectamount;

		// Token: 0x04000127 RID: 295
		private int? _gradeclassamount;

		// Token: 0x04000128 RID: 296
		private int? _cemteacheramount;

		// Token: 0x04000129 RID: 297
		private int? _totalteacheramount;

		// Token: 0x0400012A RID: 298
		private int? _columnid;

		// Token: 0x0400012B RID: 299
		private string _columnpath;

		// Token: 0x0400012C RID: 300
		private string _EduStageCode;
	}
}
