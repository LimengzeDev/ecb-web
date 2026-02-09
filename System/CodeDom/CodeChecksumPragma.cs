using System;
using System.Runtime.InteropServices;

namespace System.CodeDom
{
	// Token: 0x02000623 RID: 1571
	[ClassInterface(ClassInterfaceType.AutoDispatch)]
	[ComVisible(true)]
	[Serializable]
	public class CodeChecksumPragma : CodeDirective
	{
		// Token: 0x06003961 RID: 14689 RVA: 0x000F2060 File Offset: 0x000F0260
		public CodeChecksumPragma()
		{
		}

		// Token: 0x06003962 RID: 14690 RVA: 0x000F2068 File Offset: 0x000F0268
		public CodeChecksumPragma(string fileName, Guid checksumAlgorithmId, byte[] checksumData)
		{
			this.fileName = fileName;
			this.checksumAlgorithmId = checksumAlgorithmId;
			this.checksumData = checksumData;
		}

		// Token: 0x17000DB5 RID: 3509
		// (get) Token: 0x06003963 RID: 14691 RVA: 0x000F2085 File Offset: 0x000F0285
		// (set) Token: 0x06003964 RID: 14692 RVA: 0x000F209B File Offset: 0x000F029B
		public string FileName
		{
			get
			{
				if (this.fileName != null)
				{
					return this.fileName;
				}
				return string.Empty;
			}
			set
			{
				this.fileName = value;
			}
		}

		// Token: 0x17000DB6 RID: 3510
		// (get) Token: 0x06003965 RID: 14693 RVA: 0x000F20A4 File Offset: 0x000F02A4
		// (set) Token: 0x06003966 RID: 14694 RVA: 0x000F20AC File Offset: 0x000F02AC
		public Guid ChecksumAlgorithmId
		{
			get
			{
				return this.checksumAlgorithmId;
			}
			set
			{
				this.checksumAlgorithmId = value;
			}
		}

		// Token: 0x17000DB7 RID: 3511
		// (get) Token: 0x06003967 RID: 14695 RVA: 0x000F20B5 File Offset: 0x000F02B5
		// (set) Token: 0x06003968 RID: 14696 RVA: 0x000F20BD File Offset: 0x000F02BD
		public byte[] ChecksumData
		{
			get
			{
				return this.checksumData;
			}
			set
			{
				this.checksumData = value;
			}
		}

		// Token: 0x04002B8C RID: 11148
		private string fileName;

		// Token: 0x04002B8D RID: 11149
		private byte[] checksumData;

		// Token: 0x04002B8E RID: 11150
		private Guid checksumAlgorithmId;
	}
}
