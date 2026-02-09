using System;
using System.Text;

namespace NPOI.POIFS.FileSystem
{
	// Token: 0x0200030C RID: 780
	public class DocumentDescriptor
	{
		// Token: 0x06001D96 RID: 7574 RVA: 0x000675A8 File Offset: 0x000657A8
		public DocumentDescriptor(POIFSDocumentPath path, string name)
		{
			if (path == null)
			{
				throw new NullReferenceException("path must not be null");
			}
			if (name == null)
			{
				throw new NullReferenceException("name must not be null");
			}
			if (name.Length == 0)
			{
				throw new ArgumentException("name cannot be empty");
			}
			this.path = path;
			this.name = name;
		}

		// Token: 0x1700089E RID: 2206
		// (get) Token: 0x06001D97 RID: 7575 RVA: 0x000675F8 File Offset: 0x000657F8
		public string Path
		{
			get
			{
				return this.path.ToString();
			}
		}

		// Token: 0x1700089F RID: 2207
		// (get) Token: 0x06001D98 RID: 7576 RVA: 0x00067605 File Offset: 0x00065805
		public string Name
		{
			get
			{
				return this.name;
			}
		}

		// Token: 0x06001D99 RID: 7577 RVA: 0x00067610 File Offset: 0x00065810
		public override bool Equals(object o)
		{
			bool result = false;
			if (o != null && o.GetType() == base.GetType())
			{
				if (this == o)
				{
					result = true;
				}
				else
				{
					DocumentDescriptor documentDescriptor = (DocumentDescriptor)o;
					result = (this.path.Equals(documentDescriptor.path) && this.name.Equals(documentDescriptor.name));
				}
			}
			return result;
		}

		// Token: 0x06001D9A RID: 7578 RVA: 0x0006766D File Offset: 0x0006586D
		public override int GetHashCode()
		{
			if (this.hashcode == 0)
			{
				this.hashcode = (this.path.GetHashCode() ^ this.name.GetHashCode());
			}
			return this.hashcode;
		}

		// Token: 0x06001D9B RID: 7579 RVA: 0x0006769C File Offset: 0x0006589C
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder(40 * (this.path.Length + 1));
			for (int i = 0; i < this.path.Length; i++)
			{
				stringBuilder.Append(this.path.GetComponent(i)).Append("/");
			}
			stringBuilder.Append(this.name);
			return stringBuilder.ToString();
		}

		// Token: 0x040010A6 RID: 4262
		private POIFSDocumentPath path;

		// Token: 0x040010A7 RID: 4263
		private string name;

		// Token: 0x040010A8 RID: 4264
		private int hashcode;
	}
}
