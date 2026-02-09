using System;

namespace ICSharpCode.SharpZipLib.Core
{
	// Token: 0x0200000D RID: 13
	public class ProgressEventArgs : EventArgs
	{
		// Token: 0x06000085 RID: 133 RVA: 0x00006F00 File Offset: 0x00005F00
		public ProgressEventArgs(string name, long processed, long target)
		{
			this.name_ = name;
			this.processed_ = processed;
			this.target_ = target;
		}

		// Token: 0x17000014 RID: 20
		// (get) Token: 0x06000086 RID: 134 RVA: 0x00006F30 File Offset: 0x00005F30
		public string Name
		{
			get
			{
				return this.name_;
			}
		}

		// Token: 0x17000015 RID: 21
		// (get) Token: 0x06000087 RID: 135 RVA: 0x00006F44 File Offset: 0x00005F44
		// (set) Token: 0x06000088 RID: 136 RVA: 0x00006F58 File Offset: 0x00005F58
		public bool ContinueRunning
		{
			get
			{
				return this.continueRunning_;
			}
			set
			{
				this.continueRunning_ = value;
			}
		}

		// Token: 0x17000016 RID: 22
		// (get) Token: 0x06000089 RID: 137 RVA: 0x00006F6C File Offset: 0x00005F6C
		public float PercentComplete
		{
			get
			{
				float result;
				if (this.target_ <= 0L)
				{
					result = 0f;
				}
				else
				{
					result = (float)this.processed_ / (float)this.target_ * 100f;
				}
				return result;
			}
		}

		// Token: 0x17000017 RID: 23
		// (get) Token: 0x0600008A RID: 138 RVA: 0x00006FA4 File Offset: 0x00005FA4
		public long Processed
		{
			get
			{
				return this.processed_;
			}
		}

		// Token: 0x17000018 RID: 24
		// (get) Token: 0x0600008B RID: 139 RVA: 0x00006FB8 File Offset: 0x00005FB8
		public long Target
		{
			get
			{
				return this.target_;
			}
		}

		// Token: 0x0400006F RID: 111
		private string name_;

		// Token: 0x04000070 RID: 112
		private long processed_;

		// Token: 0x04000071 RID: 113
		private long target_;

		// Token: 0x04000072 RID: 114
		private bool continueRunning_ = true;
	}
}
