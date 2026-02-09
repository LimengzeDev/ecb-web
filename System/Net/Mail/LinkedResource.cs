using System;
using System.IO;
using System.Net.Mime;
using System.Text;

namespace System.Net.Mail
{
	// Token: 0x02000268 RID: 616
	public class LinkedResource : AttachmentBase
	{
		// Token: 0x06001714 RID: 5908 RVA: 0x000762F0 File Offset: 0x000744F0
		internal LinkedResource()
		{
		}

		// Token: 0x06001715 RID: 5909 RVA: 0x000762F8 File Offset: 0x000744F8
		public LinkedResource(string fileName) : base(fileName)
		{
		}

		// Token: 0x06001716 RID: 5910 RVA: 0x00076301 File Offset: 0x00074501
		public LinkedResource(string fileName, string mediaType) : base(fileName, mediaType)
		{
		}

		// Token: 0x06001717 RID: 5911 RVA: 0x0007630B File Offset: 0x0007450B
		public LinkedResource(string fileName, ContentType contentType) : base(fileName, contentType)
		{
		}

		// Token: 0x06001718 RID: 5912 RVA: 0x00076315 File Offset: 0x00074515
		public LinkedResource(Stream contentStream) : base(contentStream)
		{
		}

		// Token: 0x06001719 RID: 5913 RVA: 0x0007631E File Offset: 0x0007451E
		public LinkedResource(Stream contentStream, string mediaType) : base(contentStream, mediaType)
		{
		}

		// Token: 0x0600171A RID: 5914 RVA: 0x00076328 File Offset: 0x00074528
		public LinkedResource(Stream contentStream, ContentType contentType) : base(contentStream, contentType)
		{
		}

		// Token: 0x170004C2 RID: 1218
		// (get) Token: 0x0600171B RID: 5915 RVA: 0x00076332 File Offset: 0x00074532
		// (set) Token: 0x0600171C RID: 5916 RVA: 0x0007633A File Offset: 0x0007453A
		public Uri ContentLink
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

		// Token: 0x0600171D RID: 5917 RVA: 0x00076344 File Offset: 0x00074544
		public static LinkedResource CreateLinkedResourceFromString(string content)
		{
			LinkedResource linkedResource = new LinkedResource();
			linkedResource.SetContentFromString(content, null, string.Empty);
			return linkedResource;
		}

		// Token: 0x0600171E RID: 5918 RVA: 0x00076368 File Offset: 0x00074568
		public static LinkedResource CreateLinkedResourceFromString(string content, Encoding contentEncoding, string mediaType)
		{
			LinkedResource linkedResource = new LinkedResource();
			linkedResource.SetContentFromString(content, contentEncoding, mediaType);
			return linkedResource;
		}

		// Token: 0x0600171F RID: 5919 RVA: 0x00076388 File Offset: 0x00074588
		public static LinkedResource CreateLinkedResourceFromString(string content, ContentType contentType)
		{
			LinkedResource linkedResource = new LinkedResource();
			linkedResource.SetContentFromString(content, contentType);
			return linkedResource;
		}
	}
}
