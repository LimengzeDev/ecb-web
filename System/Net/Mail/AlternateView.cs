using System;
using System.IO;
using System.Net.Mime;
using System.Text;

namespace System.Net.Mail
{
	// Token: 0x02000254 RID: 596
	public class AlternateView : AttachmentBase
	{
		// Token: 0x0600169B RID: 5787 RVA: 0x00075085 File Offset: 0x00073285
		internal AlternateView()
		{
		}

		// Token: 0x0600169C RID: 5788 RVA: 0x0007508D File Offset: 0x0007328D
		public AlternateView(string fileName) : base(fileName)
		{
		}

		// Token: 0x0600169D RID: 5789 RVA: 0x00075096 File Offset: 0x00073296
		public AlternateView(string fileName, string mediaType) : base(fileName, mediaType)
		{
		}

		// Token: 0x0600169E RID: 5790 RVA: 0x000750A0 File Offset: 0x000732A0
		public AlternateView(string fileName, ContentType contentType) : base(fileName, contentType)
		{
		}

		// Token: 0x0600169F RID: 5791 RVA: 0x000750AA File Offset: 0x000732AA
		public AlternateView(Stream contentStream) : base(contentStream)
		{
		}

		// Token: 0x060016A0 RID: 5792 RVA: 0x000750B3 File Offset: 0x000732B3
		public AlternateView(Stream contentStream, string mediaType) : base(contentStream, mediaType)
		{
		}

		// Token: 0x060016A1 RID: 5793 RVA: 0x000750BD File Offset: 0x000732BD
		public AlternateView(Stream contentStream, ContentType contentType) : base(contentStream, contentType)
		{
		}

		// Token: 0x170004B5 RID: 1205
		// (get) Token: 0x060016A2 RID: 5794 RVA: 0x000750C7 File Offset: 0x000732C7
		public LinkedResourceCollection LinkedResources
		{
			get
			{
				if (this.disposed)
				{
					throw new ObjectDisposedException(base.GetType().FullName);
				}
				if (this.linkedResources == null)
				{
					this.linkedResources = new LinkedResourceCollection();
				}
				return this.linkedResources;
			}
		}

		// Token: 0x170004B6 RID: 1206
		// (get) Token: 0x060016A3 RID: 5795 RVA: 0x000750FB File Offset: 0x000732FB
		// (set) Token: 0x060016A4 RID: 5796 RVA: 0x00075103 File Offset: 0x00073303
		public Uri BaseUri
		{
			get
			{
				return base.ContentLocation;
			}
			set
			{
				base.ContentLocation = value;
			}
		}

		// Token: 0x060016A5 RID: 5797 RVA: 0x0007510C File Offset: 0x0007330C
		public static AlternateView CreateAlternateViewFromString(string content)
		{
			AlternateView alternateView = new AlternateView();
			alternateView.SetContentFromString(content, null, string.Empty);
			return alternateView;
		}

		// Token: 0x060016A6 RID: 5798 RVA: 0x00075130 File Offset: 0x00073330
		public static AlternateView CreateAlternateViewFromString(string content, Encoding contentEncoding, string mediaType)
		{
			AlternateView alternateView = new AlternateView();
			alternateView.SetContentFromString(content, contentEncoding, mediaType);
			return alternateView;
		}

		// Token: 0x060016A7 RID: 5799 RVA: 0x00075150 File Offset: 0x00073350
		public static AlternateView CreateAlternateViewFromString(string content, ContentType contentType)
		{
			AlternateView alternateView = new AlternateView();
			alternateView.SetContentFromString(content, contentType);
			return alternateView;
		}

		// Token: 0x060016A8 RID: 5800 RVA: 0x0007516C File Offset: 0x0007336C
		protected override void Dispose(bool disposing)
		{
			if (this.disposed)
			{
				return;
			}
			if (disposing && this.linkedResources != null)
			{
				this.linkedResources.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x04001750 RID: 5968
		private LinkedResourceCollection linkedResources;
	}
}
