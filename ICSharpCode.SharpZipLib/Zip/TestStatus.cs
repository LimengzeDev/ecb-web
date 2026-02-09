using System;

namespace ICSharpCode.SharpZipLib.Zip
{
	// Token: 0x02000062 RID: 98
	public class TestStatus
	{
		// Token: 0x060003B7 RID: 951 RVA: 0x000148E0 File Offset: 0x000138E0
		public TestStatus(ZipFile file)
		{
			this.file_ = file;
		}

		// Token: 0x170000DA RID: 218
		// (get) Token: 0x060003B8 RID: 952 RVA: 0x000148FC File Offset: 0x000138FC
		public TestOperation Operation
		{
			get
			{
				return this.operation_;
			}
		}

		// Token: 0x170000DB RID: 219
		// (get) Token: 0x060003B9 RID: 953 RVA: 0x00014910 File Offset: 0x00013910
		public ZipFile File
		{
			get
			{
				return this.file_;
			}
		}

		// Token: 0x170000DC RID: 220
		// (get) Token: 0x060003BA RID: 954 RVA: 0x00014924 File Offset: 0x00013924
		public ZipEntry Entry
		{
			get
			{
				return this.entry_;
			}
		}

		// Token: 0x170000DD RID: 221
		// (get) Token: 0x060003BB RID: 955 RVA: 0x00014938 File Offset: 0x00013938
		public int ErrorCount
		{
			get
			{
				return this.errorCount_;
			}
		}

		// Token: 0x170000DE RID: 222
		// (get) Token: 0x060003BC RID: 956 RVA: 0x0001494C File Offset: 0x0001394C
		public long BytesTested
		{
			get
			{
				return this.bytesTested_;
			}
		}

		// Token: 0x170000DF RID: 223
		// (get) Token: 0x060003BD RID: 957 RVA: 0x00014960 File Offset: 0x00013960
		public bool EntryValid
		{
			get
			{
				return this.entryValid_;
			}
		}

		// Token: 0x060003BE RID: 958 RVA: 0x00014974 File Offset: 0x00013974
		internal void AddError()
		{
			this.errorCount_++;
			this.entryValid_ = false;
		}

		// Token: 0x060003BF RID: 959 RVA: 0x00014998 File Offset: 0x00013998
		internal void SetOperation(TestOperation operation)
		{
			this.operation_ = operation;
		}

		// Token: 0x060003C0 RID: 960 RVA: 0x000149AC File Offset: 0x000139AC
		internal void SetEntry(ZipEntry entry)
		{
			this.entry_ = entry;
			this.entryValid_ = true;
			this.bytesTested_ = 0L;
		}

		// Token: 0x060003C1 RID: 961 RVA: 0x000149D0 File Offset: 0x000139D0
		internal void SetBytesTested(long value)
		{
			this.bytesTested_ = value;
		}

		// Token: 0x040002B6 RID: 694
		private ZipFile file_;

		// Token: 0x040002B7 RID: 695
		private ZipEntry entry_;

		// Token: 0x040002B8 RID: 696
		private bool entryValid_;

		// Token: 0x040002B9 RID: 697
		private int errorCount_;

		// Token: 0x040002BA RID: 698
		private long bytesTested_;

		// Token: 0x040002BB RID: 699
		private TestOperation operation_;
	}
}
