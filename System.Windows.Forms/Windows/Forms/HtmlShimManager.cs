using System;
using System.Collections.Generic;

namespace System.Windows.Forms
{
	// Token: 0x02000274 RID: 628
	internal sealed class HtmlShimManager : IDisposable
	{
		// Token: 0x060025ED RID: 9709 RVA: 0x000027DB File Offset: 0x000009DB
		internal HtmlShimManager()
		{
		}

		// Token: 0x060025EE RID: 9710 RVA: 0x000B4F7C File Offset: 0x000B317C
		public void AddDocumentShim(HtmlDocument doc)
		{
			HtmlDocument.HtmlDocumentShim htmlDocumentShim = null;
			if (this.htmlDocumentShims == null)
			{
				this.htmlDocumentShims = new Dictionary<HtmlDocument, HtmlDocument.HtmlDocumentShim>();
				htmlDocumentShim = new HtmlDocument.HtmlDocumentShim(doc);
				this.htmlDocumentShims[doc] = htmlDocumentShim;
			}
			else if (!this.htmlDocumentShims.ContainsKey(doc))
			{
				htmlDocumentShim = new HtmlDocument.HtmlDocumentShim(doc);
				this.htmlDocumentShims[doc] = htmlDocumentShim;
			}
			if (htmlDocumentShim != null)
			{
				this.OnShimAdded(htmlDocumentShim);
			}
		}

		// Token: 0x060025EF RID: 9711 RVA: 0x000B4FE0 File Offset: 0x000B31E0
		public void AddWindowShim(HtmlWindow window)
		{
			HtmlWindow.HtmlWindowShim htmlWindowShim = null;
			if (this.htmlWindowShims == null)
			{
				this.htmlWindowShims = new Dictionary<HtmlWindow, HtmlWindow.HtmlWindowShim>();
				htmlWindowShim = new HtmlWindow.HtmlWindowShim(window);
				this.htmlWindowShims[window] = htmlWindowShim;
			}
			else if (!this.htmlWindowShims.ContainsKey(window))
			{
				htmlWindowShim = new HtmlWindow.HtmlWindowShim(window);
				this.htmlWindowShims[window] = htmlWindowShim;
			}
			if (htmlWindowShim != null)
			{
				this.OnShimAdded(htmlWindowShim);
			}
		}

		// Token: 0x060025F0 RID: 9712 RVA: 0x000B5044 File Offset: 0x000B3244
		public void AddElementShim(HtmlElement element)
		{
			HtmlElement.HtmlElementShim htmlElementShim = null;
			if (this.htmlElementShims == null)
			{
				this.htmlElementShims = new Dictionary<HtmlElement, HtmlElement.HtmlElementShim>();
				htmlElementShim = new HtmlElement.HtmlElementShim(element);
				this.htmlElementShims[element] = htmlElementShim;
			}
			else if (!this.htmlElementShims.ContainsKey(element))
			{
				htmlElementShim = new HtmlElement.HtmlElementShim(element);
				this.htmlElementShims[element] = htmlElementShim;
			}
			if (htmlElementShim != null)
			{
				this.OnShimAdded(htmlElementShim);
			}
		}

		// Token: 0x060025F1 RID: 9713 RVA: 0x000B50A8 File Offset: 0x000B32A8
		internal HtmlDocument.HtmlDocumentShim GetDocumentShim(HtmlDocument document)
		{
			if (this.htmlDocumentShims == null)
			{
				return null;
			}
			if (this.htmlDocumentShims.ContainsKey(document))
			{
				return this.htmlDocumentShims[document];
			}
			return null;
		}

		// Token: 0x060025F2 RID: 9714 RVA: 0x000B50D0 File Offset: 0x000B32D0
		internal HtmlElement.HtmlElementShim GetElementShim(HtmlElement element)
		{
			if (this.htmlElementShims == null)
			{
				return null;
			}
			if (this.htmlElementShims.ContainsKey(element))
			{
				return this.htmlElementShims[element];
			}
			return null;
		}

		// Token: 0x060025F3 RID: 9715 RVA: 0x000B50F8 File Offset: 0x000B32F8
		internal HtmlWindow.HtmlWindowShim GetWindowShim(HtmlWindow window)
		{
			if (this.htmlWindowShims == null)
			{
				return null;
			}
			if (this.htmlWindowShims.ContainsKey(window))
			{
				return this.htmlWindowShims[window];
			}
			return null;
		}

		// Token: 0x060025F4 RID: 9716 RVA: 0x000B5120 File Offset: 0x000B3320
		private void OnShimAdded(HtmlShim addedShim)
		{
			if (addedShim != null && !(addedShim is HtmlWindow.HtmlWindowShim))
			{
				this.AddWindowShim(new HtmlWindow(this, addedShim.AssociatedWindow));
			}
		}

		// Token: 0x060025F5 RID: 9717 RVA: 0x000B5140 File Offset: 0x000B3340
		internal void OnWindowUnloaded(HtmlWindow unloadedWindow)
		{
			if (unloadedWindow != null)
			{
				if (this.htmlDocumentShims != null)
				{
					HtmlDocument.HtmlDocumentShim[] array = new HtmlDocument.HtmlDocumentShim[this.htmlDocumentShims.Count];
					this.htmlDocumentShims.Values.CopyTo(array, 0);
					foreach (HtmlDocument.HtmlDocumentShim htmlDocumentShim in array)
					{
						if (htmlDocumentShim.AssociatedWindow == unloadedWindow.NativeHtmlWindow)
						{
							this.htmlDocumentShims.Remove(htmlDocumentShim.Document);
							htmlDocumentShim.Dispose();
						}
					}
				}
				if (this.htmlElementShims != null)
				{
					HtmlElement.HtmlElementShim[] array3 = new HtmlElement.HtmlElementShim[this.htmlElementShims.Count];
					this.htmlElementShims.Values.CopyTo(array3, 0);
					foreach (HtmlElement.HtmlElementShim htmlElementShim in array3)
					{
						if (htmlElementShim.AssociatedWindow == unloadedWindow.NativeHtmlWindow)
						{
							this.htmlElementShims.Remove(htmlElementShim.Element);
							htmlElementShim.Dispose();
						}
					}
				}
				if (this.htmlWindowShims != null && this.htmlWindowShims.ContainsKey(unloadedWindow))
				{
					HtmlWindow.HtmlWindowShim htmlWindowShim = this.htmlWindowShims[unloadedWindow];
					this.htmlWindowShims.Remove(unloadedWindow);
					htmlWindowShim.Dispose();
				}
			}
		}

		// Token: 0x060025F6 RID: 9718 RVA: 0x000B526A File Offset: 0x000B346A
		public void Dispose()
		{
			this.Dispose(true);
		}

		// Token: 0x060025F7 RID: 9719 RVA: 0x000B5274 File Offset: 0x000B3474
		private void Dispose(bool disposing)
		{
			if (disposing)
			{
				if (this.htmlElementShims != null)
				{
					foreach (HtmlElement.HtmlElementShim htmlElementShim in this.htmlElementShims.Values)
					{
						htmlElementShim.Dispose();
					}
				}
				if (this.htmlDocumentShims != null)
				{
					foreach (HtmlDocument.HtmlDocumentShim htmlDocumentShim in this.htmlDocumentShims.Values)
					{
						htmlDocumentShim.Dispose();
					}
				}
				if (this.htmlWindowShims != null)
				{
					foreach (HtmlWindow.HtmlWindowShim htmlWindowShim in this.htmlWindowShims.Values)
					{
						htmlWindowShim.Dispose();
					}
				}
				this.htmlWindowShims = null;
				this.htmlDocumentShims = null;
				this.htmlWindowShims = null;
			}
		}

		// Token: 0x060025F8 RID: 9720 RVA: 0x000B5390 File Offset: 0x000B3590
		~HtmlShimManager()
		{
			this.Dispose(false);
		}

		// Token: 0x04001027 RID: 4135
		private Dictionary<HtmlWindow, HtmlWindow.HtmlWindowShim> htmlWindowShims;

		// Token: 0x04001028 RID: 4136
		private Dictionary<HtmlElement, HtmlElement.HtmlElementShim> htmlElementShims;

		// Token: 0x04001029 RID: 4137
		private Dictionary<HtmlDocument, HtmlDocument.HtmlDocumentShim> htmlDocumentShims;
	}
}
