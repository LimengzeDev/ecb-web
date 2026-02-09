using System;
using System.Text;

namespace NPOI.POIFS.FileSystem
{
	// Token: 0x02000165 RID: 357
	public class DocumentDescriptor
	{
		// Token: 0x06000D69 RID: 3433 RVA: 0x000219F0 File Offset: 0x0001FBF0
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

		// Token: 0x170003F0 RID: 1008
		// (get) Token: 0x06000D6A RID: 3434 RVA: 0x00021A40 File Offset: 0x0001FC40
		public string Path
		{
			get
			{
				return this.path.ToString();
			}
		}

		// Token: 0x170003F1 RID: 1009
		// (get) Token: 0x06000D6B RID: 3435 RVA: 0x00021A4D File Offset: 0x0001FC4D
		public string Name
		{
			get
			{
				return this.name;
			}
		}

		// Token: 0x06000D6C RID: 3436 RVA: 0x00021A58 File Offset: 0x0001FC58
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

		// Token: 0x06000D6D RID: 3437 RVA: 0x00021AB0 File Offset: 0x0001FCB0
		public override int GetHashCode()
		{
			if (this.hashcode == 0)
			{
				this.hashcode = (this.path.GetHashCode() ^ this.name.GetHashCode());
			}
			return this.hashcode;
		}

		// Token: 0x06000D6E RID: 3438 RVA: 0x00021AE0 File Offset: 0x0001FCE0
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

		// Token: 0x04000503 RID: 1283
		private POIFSDocumentPath path;

		// Token: 0x04000504 RID: 1284
		private string name;

		// Token: 0x04000505 RID: 1285
		private int hashcode;
	}
}
