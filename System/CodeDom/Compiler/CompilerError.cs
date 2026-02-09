using System;
using System.Globalization;
using System.Security.Permissions;

namespace System.CodeDom.Compiler
{
	// Token: 0x02000673 RID: 1651
	[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
	[Serializable]
	public class CompilerError
	{
		// Token: 0x06003CB4 RID: 15540 RVA: 0x000FA10B File Offset: 0x000F830B
		public CompilerError()
		{
			this.line = 0;
			this.column = 0;
			this.errorNumber = string.Empty;
			this.errorText = string.Empty;
			this.fileName = string.Empty;
		}

		// Token: 0x06003CB5 RID: 15541 RVA: 0x000FA142 File Offset: 0x000F8342
		public CompilerError(string fileName, int line, int column, string errorNumber, string errorText)
		{
			this.line = line;
			this.column = column;
			this.errorNumber = errorNumber;
			this.errorText = errorText;
			this.fileName = fileName;
		}

		// Token: 0x17000E68 RID: 3688
		// (get) Token: 0x06003CB6 RID: 15542 RVA: 0x000FA16F File Offset: 0x000F836F
		// (set) Token: 0x06003CB7 RID: 15543 RVA: 0x000FA177 File Offset: 0x000F8377
		public int Line
		{
			get
			{
				return this.line;
			}
			set
			{
				this.line = value;
			}
		}

		// Token: 0x17000E69 RID: 3689
		// (get) Token: 0x06003CB8 RID: 15544 RVA: 0x000FA180 File Offset: 0x000F8380
		// (set) Token: 0x06003CB9 RID: 15545 RVA: 0x000FA188 File Offset: 0x000F8388
		public int Column
		{
			get
			{
				return this.column;
			}
			set
			{
				this.column = value;
			}
		}

		// Token: 0x17000E6A RID: 3690
		// (get) Token: 0x06003CBA RID: 15546 RVA: 0x000FA191 File Offset: 0x000F8391
		// (set) Token: 0x06003CBB RID: 15547 RVA: 0x000FA199 File Offset: 0x000F8399
		public string ErrorNumber
		{
			get
			{
				return this.errorNumber;
			}
			set
			{
				this.errorNumber = value;
			}
		}

		// Token: 0x17000E6B RID: 3691
		// (get) Token: 0x06003CBC RID: 15548 RVA: 0x000FA1A2 File Offset: 0x000F83A2
		// (set) Token: 0x06003CBD RID: 15549 RVA: 0x000FA1AA File Offset: 0x000F83AA
		public string ErrorText
		{
			get
			{
				return this.errorText;
			}
			set
			{
				this.errorText = value;
			}
		}

		// Token: 0x17000E6C RID: 3692
		// (get) Token: 0x06003CBE RID: 15550 RVA: 0x000FA1B3 File Offset: 0x000F83B3
		// (set) Token: 0x06003CBF RID: 15551 RVA: 0x000FA1BB File Offset: 0x000F83BB
		public bool IsWarning
		{
			get
			{
				return this.warning;
			}
			set
			{
				this.warning = value;
			}
		}

		// Token: 0x17000E6D RID: 3693
		// (get) Token: 0x06003CC0 RID: 15552 RVA: 0x000FA1C4 File Offset: 0x000F83C4
		// (set) Token: 0x06003CC1 RID: 15553 RVA: 0x000FA1CC File Offset: 0x000F83CC
		public string FileName
		{
			get
			{
				return this.fileName;
			}
			set
			{
				this.fileName = value;
			}
		}

		// Token: 0x06003CC2 RID: 15554 RVA: 0x000FA1D8 File Offset: 0x000F83D8
		public override string ToString()
		{
			if (this.FileName.Length > 0)
			{
				return string.Format(CultureInfo.InvariantCulture, "{0}({1},{2}) : {3} {4}: {5}", new object[]
				{
					this.FileName,
					this.Line,
					this.Column,
					this.IsWarning ? "warning" : "error",
					this.ErrorNumber,
					this.ErrorText
				});
			}
			return string.Format(CultureInfo.InvariantCulture, "{0} {1}: {2}", new object[]
			{
				this.IsWarning ? "warning" : "error",
				this.ErrorNumber,
				this.ErrorText
			});
		}

		// Token: 0x04002C51 RID: 11345
		private int line;

		// Token: 0x04002C52 RID: 11346
		private int column;

		// Token: 0x04002C53 RID: 11347
		private string errorNumber;

		// Token: 0x04002C54 RID: 11348
		private bool warning;

		// Token: 0x04002C55 RID: 11349
		private string errorText;

		// Token: 0x04002C56 RID: 11350
		private string fileName;
	}
}
