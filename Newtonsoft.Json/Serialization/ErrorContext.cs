using System;

namespace Newtonsoft.Json.Serialization
{
	// Token: 0x02000091 RID: 145
	public class ErrorContext
	{
		// Token: 0x06000722 RID: 1826 RVA: 0x00018AB6 File Offset: 0x00016CB6
		internal ErrorContext(object originalObject, object member, string path, Exception error)
		{
			this.OriginalObject = originalObject;
			this.Member = member;
			this.Error = error;
			this.Path = path;
		}

		// Token: 0x17000162 RID: 354
		// (get) Token: 0x06000723 RID: 1827 RVA: 0x00018ADB File Offset: 0x00016CDB
		// (set) Token: 0x06000724 RID: 1828 RVA: 0x00018AE3 File Offset: 0x00016CE3
		internal bool Traced { get; set; }

		// Token: 0x17000163 RID: 355
		// (get) Token: 0x06000725 RID: 1829 RVA: 0x00018AEC File Offset: 0x00016CEC
		// (set) Token: 0x06000726 RID: 1830 RVA: 0x00018AF4 File Offset: 0x00016CF4
		public Exception Error { get; private set; }

		// Token: 0x17000164 RID: 356
		// (get) Token: 0x06000727 RID: 1831 RVA: 0x00018AFD File Offset: 0x00016CFD
		// (set) Token: 0x06000728 RID: 1832 RVA: 0x00018B05 File Offset: 0x00016D05
		public object OriginalObject { get; private set; }

		// Token: 0x17000165 RID: 357
		// (get) Token: 0x06000729 RID: 1833 RVA: 0x00018B0E File Offset: 0x00016D0E
		// (set) Token: 0x0600072A RID: 1834 RVA: 0x00018B16 File Offset: 0x00016D16
		public object Member { get; private set; }

		// Token: 0x17000166 RID: 358
		// (get) Token: 0x0600072B RID: 1835 RVA: 0x00018B1F File Offset: 0x00016D1F
		// (set) Token: 0x0600072C RID: 1836 RVA: 0x00018B27 File Offset: 0x00016D27
		public string Path { get; private set; }

		// Token: 0x17000167 RID: 359
		// (get) Token: 0x0600072D RID: 1837 RVA: 0x00018B30 File Offset: 0x00016D30
		// (set) Token: 0x0600072E RID: 1838 RVA: 0x00018B38 File Offset: 0x00016D38
		public bool Handled { get; set; }
	}
}
