using System;
using System.Runtime.InteropServices;

namespace System.CodeDom
{
	// Token: 0x0200064D RID: 1613
	[ClassInterface(ClassInterfaceType.AutoDispatch)]
	[ComVisible(true)]
	[Serializable]
	public class CodeRegionDirective : CodeDirective
	{
		// Token: 0x06003A9B RID: 15003 RVA: 0x000F3984 File Offset: 0x000F1B84
		public CodeRegionDirective()
		{
		}

		// Token: 0x06003A9C RID: 15004 RVA: 0x000F398C File Offset: 0x000F1B8C
		public CodeRegionDirective(CodeRegionMode regionMode, string regionText)
		{
			this.RegionText = regionText;
			this.regionMode = regionMode;
		}

		// Token: 0x17000E14 RID: 3604
		// (get) Token: 0x06003A9D RID: 15005 RVA: 0x000F39A2 File Offset: 0x000F1BA2
		// (set) Token: 0x06003A9E RID: 15006 RVA: 0x000F39B8 File Offset: 0x000F1BB8
		public string RegionText
		{
			get
			{
				if (this.regionText != null)
				{
					return this.regionText;
				}
				return string.Empty;
			}
			set
			{
				this.regionText = value;
			}
		}

		// Token: 0x17000E15 RID: 3605
		// (get) Token: 0x06003A9F RID: 15007 RVA: 0x000F39C1 File Offset: 0x000F1BC1
		// (set) Token: 0x06003AA0 RID: 15008 RVA: 0x000F39C9 File Offset: 0x000F1BC9
		public CodeRegionMode RegionMode
		{
			get
			{
				return this.regionMode;
			}
			set
			{
				this.regionMode = value;
			}
		}

		// Token: 0x04002BF0 RID: 11248
		private string regionText;

		// Token: 0x04002BF1 RID: 11249
		private CodeRegionMode regionMode;
	}
}
