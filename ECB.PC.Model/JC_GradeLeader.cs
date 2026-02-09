using System;

namespace ECB.PC.Model
{
	// Token: 0x02000042 RID: 66
	[Serializable]
	public class JC_GradeLeader
	{
		// Token: 0x17000263 RID: 611
		// (get) Token: 0x06000507 RID: 1287 RVA: 0x00007550 File Offset: 0x00005750
		// (set) Token: 0x06000506 RID: 1286 RVA: 0x00007546 File Offset: 0x00005746
		public Guid ID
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

		// Token: 0x17000264 RID: 612
		// (get) Token: 0x06000509 RID: 1289 RVA: 0x00007574 File Offset: 0x00005774
		// (set) Token: 0x06000508 RID: 1288 RVA: 0x00007568 File Offset: 0x00005768
		public Guid GradeID
		{
			get
			{
				return this._gradeid;
			}
			set
			{
				this._gradeid = value;
			}
		}

		// Token: 0x17000265 RID: 613
		// (get) Token: 0x0600050B RID: 1291 RVA: 0x00007598 File Offset: 0x00005798
		// (set) Token: 0x0600050A RID: 1290 RVA: 0x0000758C File Offset: 0x0000578C
		public Guid GradeLeaderId
		{
			get
			{
				return this._gradeleaderid;
			}
			set
			{
				this._gradeleaderid = value;
			}
		}

		// Token: 0x17000266 RID: 614
		// (get) Token: 0x0600050D RID: 1293 RVA: 0x000075BC File Offset: 0x000057BC
		// (set) Token: 0x0600050C RID: 1292 RVA: 0x000075B0 File Offset: 0x000057B0
		public string DutyTypeCode
		{
			get
			{
				return this._dutytypecode;
			}
			set
			{
				this._dutytypecode = value;
			}
		}

		// Token: 0x17000267 RID: 615
		// (get) Token: 0x0600050F RID: 1295 RVA: 0x000075E0 File Offset: 0x000057E0
		// (set) Token: 0x0600050E RID: 1294 RVA: 0x000075D4 File Offset: 0x000057D4
		public string StatusCode
		{
			get
			{
				return this._statuscode;
			}
			set
			{
				this._statuscode = value;
			}
		}

		// Token: 0x17000268 RID: 616
		// (get) Token: 0x06000510 RID: 1296 RVA: 0x000075F8 File Offset: 0x000057F8
		// (set) Token: 0x06000511 RID: 1297 RVA: 0x00007610 File Offset: 0x00005810
		public int? SchoolColumnID
		{
			get
			{
				return this._schoolColumnID;
			}
			set
			{
				this._schoolColumnID = value;
			}
		}

		// Token: 0x17000269 RID: 617
		// (get) Token: 0x06000512 RID: 1298 RVA: 0x0000761C File Offset: 0x0000581C
		// (set) Token: 0x06000513 RID: 1299 RVA: 0x00007634 File Offset: 0x00005834
		public string SchoolColumnPath
		{
			get
			{
				return this._schoolColumnPath;
			}
			set
			{
				this._schoolColumnPath = value;
			}
		}

		// Token: 0x0400026D RID: 621
		private Guid _id;

		// Token: 0x0400026E RID: 622
		private Guid _gradeid;

		// Token: 0x0400026F RID: 623
		private Guid _gradeleaderid;

		// Token: 0x04000270 RID: 624
		private string _dutytypecode;

		// Token: 0x04000271 RID: 625
		private string _statuscode;

		// Token: 0x04000272 RID: 626
		private int? _schoolColumnID;

		// Token: 0x04000273 RID: 627
		private string _schoolColumnPath;

		// Token: 0x04000274 RID: 628
		public string SchoolYear;
	}
}
