using System;

namespace System.Windows.Forms
{
	// Token: 0x02000263 RID: 611
	internal class HelpInfo
	{
		// Token: 0x060024C6 RID: 9414 RVA: 0x000B274C File Offset: 0x000B094C
		public HelpInfo(string helpfilepath)
		{
			this.helpFilePath = helpfilepath;
			this.keyword = "";
			this.navigator = HelpNavigator.TableOfContents;
			this.param = null;
			this.option = 1;
		}

		// Token: 0x060024C7 RID: 9415 RVA: 0x000B277F File Offset: 0x000B097F
		public HelpInfo(string helpfilepath, string keyword)
		{
			this.helpFilePath = helpfilepath;
			this.keyword = keyword;
			this.navigator = HelpNavigator.TableOfContents;
			this.param = null;
			this.option = 2;
		}

		// Token: 0x060024C8 RID: 9416 RVA: 0x000B27AE File Offset: 0x000B09AE
		public HelpInfo(string helpfilepath, HelpNavigator navigator)
		{
			this.helpFilePath = helpfilepath;
			this.keyword = "";
			this.navigator = navigator;
			this.param = null;
			this.option = 3;
		}

		// Token: 0x060024C9 RID: 9417 RVA: 0x000B27DD File Offset: 0x000B09DD
		public HelpInfo(string helpfilepath, HelpNavigator navigator, object param)
		{
			this.helpFilePath = helpfilepath;
			this.keyword = "";
			this.navigator = navigator;
			this.param = param;
			this.option = 4;
		}

		// Token: 0x170008D4 RID: 2260
		// (get) Token: 0x060024CA RID: 9418 RVA: 0x000B280C File Offset: 0x000B0A0C
		public int Option
		{
			get
			{
				return this.option;
			}
		}

		// Token: 0x170008D5 RID: 2261
		// (get) Token: 0x060024CB RID: 9419 RVA: 0x000B2814 File Offset: 0x000B0A14
		public string HelpFilePath
		{
			get
			{
				return this.helpFilePath;
			}
		}

		// Token: 0x170008D6 RID: 2262
		// (get) Token: 0x060024CC RID: 9420 RVA: 0x000B281C File Offset: 0x000B0A1C
		public string Keyword
		{
			get
			{
				return this.keyword;
			}
		}

		// Token: 0x170008D7 RID: 2263
		// (get) Token: 0x060024CD RID: 9421 RVA: 0x000B2824 File Offset: 0x000B0A24
		public HelpNavigator Navigator
		{
			get
			{
				return this.navigator;
			}
		}

		// Token: 0x170008D8 RID: 2264
		// (get) Token: 0x060024CE RID: 9422 RVA: 0x000B282C File Offset: 0x000B0A2C
		public object Param
		{
			get
			{
				return this.param;
			}
		}

		// Token: 0x060024CF RID: 9423 RVA: 0x000B2834 File Offset: 0x000B0A34
		public override string ToString()
		{
			return string.Concat(new string[]
			{
				"{HelpFilePath=",
				this.helpFilePath,
				", keyword =",
				this.keyword,
				", navigator=",
				this.navigator.ToString(),
				"}"
			});
		}

		// Token: 0x04000FD5 RID: 4053
		private string helpFilePath;

		// Token: 0x04000FD6 RID: 4054
		private string keyword;

		// Token: 0x04000FD7 RID: 4055
		private HelpNavigator navigator;

		// Token: 0x04000FD8 RID: 4056
		private object param;

		// Token: 0x04000FD9 RID: 4057
		private int option;
	}
}
